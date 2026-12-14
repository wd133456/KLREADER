using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace KLReader.Ntest;

/// <summary>
/// DHCP 管理页（对标 NTSET DHCP61 的 http://127.0.0.1:8866）：
/// 租约表（位号-IP 映射）、DHCP 报文、NTP(Option 42)、地址池、RESET 离线清理。
/// 只绑 127.0.0.1，用自建的最小 HTTP 服务（TcpListener），不依赖 http.sys，无需 URL 预留。
/// </summary>
public sealed class DhcpWebUi : IDisposable
{
    public const int DefaultPort = 8866;

    private readonly Func<DhcpServer?> _server;
    private readonly Func<bool>? _externalRunning;
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _loop;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public DhcpWebUi(Func<DhcpServer?> server, Func<bool>? externalRunning = null) { _server = server; _externalRunning = externalRunning; }

    public int Port { get; private set; } = DefaultPort;
    public string Url => $"http://127.0.0.1:{Port}/";
    public bool IsRunning => _listener is not null;
    public string LastError { get; private set; } = "";

    public bool Start(int port = DefaultPort)
    {
        if (_listener is not null) return true;
        try
        {
            var listener = new TcpListener(IPAddress.Loopback, port);
            listener.Start();
            _listener = listener;
            Port = port;
            _cts = new CancellationTokenSource();
            _loop = Task.Run(() => AcceptLoop(listener, _cts.Token));
            LogService.Info($"DHCP 管理页已启动：{Url}（仅本机可访问）");
            return true;
        }
        catch (Exception ex) when (ex is SocketException or ArgumentException)
        {
            LastError = ex.Message;
            _listener = null;
            LogService.Info("DHCP 管理页启动失败：" + ex.Message);
            return false;
        }
    }

    public void Dispose()
    {
        try { _cts?.Cancel(); } catch { /* ignore */ }
        try { _listener?.Stop(); } catch { /* ignore */ }
        _listener = null;
        _cts = null;
        _loop = null;
    }

    // ------------------------------------------------------------ HTTP 骨架

    private async Task AcceptLoop(TcpListener listener, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            TcpClient client;
            try { client = await listener.AcceptTcpClientAsync(token); }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) { break; }
            _ = Task.Run(() => HandleClient(client, token), token);
        }
    }

    private async Task HandleClient(TcpClient client, CancellationToken token)
    {
        try
        {
            using (client)
            {
                client.ReceiveTimeout = 5000;
                var stream = client.GetStream();
                var raw = await ReadRequestAsync(stream, token);
                if (raw is null) return;
                string[] lines = Encoding.UTF8.GetString(raw.Head).Split("\r\n");
                if (lines.Length == 0) return;
                string[] request = lines[0].Split(' ');
                if (request.Length < 2) return;
                string method = request[0].ToUpperInvariant();
                string path = request[1].Split('?')[0];

                int contentLength = 0;
                foreach (string line in lines.Skip(1))
                {
                    int colon = line.IndexOf(':');
                    if (colon <= 0) continue;
                    if (line[..colon].Trim().Equals("Content-Length", StringComparison.OrdinalIgnoreCase))
                        int.TryParse(line[(colon + 1)..].Trim(), out contentLength);
                }
                byte[] bodyBytes = raw.Body;
                if (bodyBytes.Length < contentLength)
                {
                    var rest = new byte[contentLength - bodyBytes.Length];
                    int read = 0;
                    while (read < rest.Length)
                    {
                        int n = await stream.ReadAsync(rest.AsMemory(read), token);
                        if (n <= 0) break;
                        read += n;
                    }
                    bodyBytes = bodyBytes.Concat(rest[..read]).ToArray();
                }
                string body = Encoding.UTF8.GetString(bodyBytes);

                (int status, string contentType, string payload) = await RouteAsync(method, path, body);
                await WriteResponseAsync(stream, status, contentType, payload, token);
            }
        }
        catch { /* 单个请求失败不影响页面 */ }
    }

    private sealed record RawRequest(byte[] Head, byte[] Body);

    /// <summary>读到空行为止；多读进来的字节留作 body 开头（POST 的 body 常和头在同一个报文段里）。</summary>
    private static async Task<RawRequest?> ReadRequestAsync(NetworkStream stream, CancellationToken token)
    {
        var buffer = new byte[4096];
        var all = new List<byte>(8192);
        int headerEnd = -1;
        while (all.Count < 32 * 1024)
        {
            int n = await stream.ReadAsync(buffer, token);
            if (n <= 0) return null;
            for (int i = 0; i < n; i++) all.Add(buffer[i]);
            for (int i = 3; i < all.Count; i++)
                if (all[i - 3] == 13 && all[i - 2] == 10 && all[i - 1] == 13 && all[i] == 10) { headerEnd = i + 1; break; }
            if (headerEnd > 0) break;
        }
        if (headerEnd <= 0) return null;
        var head = all.Take(headerEnd).ToArray();
        var body = all.Skip(headerEnd).ToArray();
        return new RawRequest(head, body);
    }

    private static async Task WriteResponseAsync(NetworkStream stream, int status, string contentType, string payload, CancellationToken token)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(payload);
        string reason = status switch { 200 => "OK", 400 => "Bad Request", 404 => "Not Found", _ => "OK" };
        var head = new StringBuilder()
            .Append($"HTTP/1.1 {status} {reason}\r\n")
            .Append($"Content-Type: {contentType}; charset=utf-8\r\n")
            .Append($"Content-Length: {bytes.Length}\r\n")
            .Append("Cache-Control: no-store\r\n")
            .Append("Connection: close\r\n\r\n");
        await stream.WriteAsync(Encoding.UTF8.GetBytes(head.ToString()), token);
        await stream.WriteAsync(bytes, token);
    }

    // ------------------------------------------------------------ 路由

    private async Task<(int Status, string ContentType, string Payload)> RouteAsync(string method, string path, string body)
    {
        var server = _server();
        switch (path)
        {
            case "/":
            case "/index.html":
                return (200, "text/html", PageHtml);

            case "/api/state":
                return (200, "application/json", JsonSerializer.Serialize(BuildState(server), JsonOptions));

            case "/api/reset":
                if (method != "POST") return BadRequest("RESET 需要 POST");
                if (server is null || !server.IsRunning) return BadRequest("DHCP 服务未启动，无法复核在线状态");
                var (removed, kept, details) = await server.ClearOfflineAsync();
                return (200, "application/json", JsonSerializer.Serialize(new { ok = true, removed, kept, details }, JsonOptions));

            case "/api/ntp":
                return SaveNtp(body);

            case "/api/pool":
                return SavePool(server, body);

            case "/api/messages/clear":
                server?.ClearMessages();
                return (200, "application/json", """{"ok":true}""");

            default:
                return (404, "text/plain", "Not Found");
        }
    }

    private static (int, string, string) BadRequest(string message) =>
        (400, "application/json", JsonSerializer.Serialize(new { ok = false, error = message }, JsonOptions));

    private static (int, string, string) SaveNtp(string body)
    {
        try
        {
            var root = JsonNode.Parse(body) as JsonObject ?? new JsonObject();
            var servers = new List<string>();
            if (root["servers"] is JsonArray array)
                foreach (var item in array)
                {
                    string text = item?.GetValue<string>().Trim() ?? "";
                    if (text.Length == 0) continue;
                    if (!IPAddress.TryParse(text, out var addr) || addr.AddressFamily != AddressFamily.InterNetwork)
                        return BadRequest($"「{text}」不是合法 IPv4 地址");
                    if (!servers.Contains(addr.ToString())) servers.Add(addr.ToString());
                }
            if (servers.Count > 2) return BadRequest("最多只能配两个 NTP 服务器（Option 42 最多下发两个 IPv4）");
            string file = Path.Combine(AppContext.BaseDirectory, "ntp_server.json");
            File.WriteAllText(file, JsonSerializer.Serialize(servers, new JsonSerializerOptions { WriteIndented = true }));
            LogService.Info("DHCP 管理页：NTP 服务器改为 " + (servers.Count == 0 ? "（空）" : string.Join(", ", servers)));
            return (200, "application/json", JsonSerializer.Serialize(new { ok = true, servers }, JsonOptions));
        }
        catch (Exception ex)
        {
            return BadRequest("保存失败：" + ex.Message);
        }
    }

    private static (int, string, string) SavePool(DhcpServer? server, string body)
    {
        try
        {
            var root = JsonNode.Parse(body) as JsonObject ?? new JsonObject();
            string start = root["start"]?.GetValue<string>()?.Trim() ?? "";
            string end = root["end"]?.GetValue<string>()?.Trim() ?? "";
            int lease = root["leaseSeconds"]?.GetValue<int>() ?? 3600;
            if (server is not null && server.IsRunning)
            {
                if (!server.UpdatePool(start, end, lease, out string error)) return BadRequest(error);
                return (200, "application/json", """{"ok":true}""");
            }
            // 服务未启动：只校验格式后写 dhcp_config.json，下次启动生效
            if (start.Length > 0 && (!IPAddress.TryParse(start, out var s) || s.AddressFamily != AddressFamily.InterNetwork))
                return BadRequest("起始地址不是合法 IPv4");
            if (end.Length > 0 && (!IPAddress.TryParse(end, out var e) || e.AddressFamily != AddressFamily.InterNetwork))
                return BadRequest("结束地址不是合法 IPv4");
            if (lease < 60 || lease > 604800) return BadRequest("租期必须在 60~604800 秒之间");
            var config = DhcpConfig.Load();
            config.PoolStart = start;
            config.PoolEnd = end;
            config.LeaseSeconds = lease;
            config.Save();
            return (200, "application/json", """{"ok":true,"note":"服务未启动，下次启动生效"}""");
        }
        catch (Exception ex)
        {
            return BadRequest("保存失败：" + ex.Message);
        }
    }

    // ------------------------------------------------------------ 状态数据

    private object BuildState(DhcpServer? server)
    {
        string poolStart, poolEnd;
        int leaseSeconds;
        List<string> ntp;
        List<object> leases;
        List<object> messages;
        string nic, serverIp;

        if (server is not null)
        {
            poolStart = server.PoolStartText;
            poolEnd = server.PoolEndText;
            leaseSeconds = server.LeaseSeconds;
            ntp = server.NtpServers.Select(x => x.ToString()).ToList();
            nic = server.NicName;
            serverIp = server.ServerIpText;
            leases = server.Leases.Select(x => (object)new
            {
                ip = x.Ip, mac = x.Mac, tag = x.Tag, vendor = x.Vendor,
                start = x.Start.ToString("yyyy-MM-dd HH:mm:ss"),
                expires = x.Until.ToString("yyyy-MM-dd HH:mm:ss")
            }).ToList();
            messages = server.Messages.Select(x => (object)new
            {
                seq = x.Seq, time = x.Time.ToString("HH:mm:ss"), type = x.Type,
                mac = x.Mac, tag = x.Tag, vendor = x.Vendor, ip = x.Ip, note = x.Note
            }).ToList();
        }
        else
        {
            var config = DhcpConfig.Load();
            poolStart = config.PoolStart;
            poolEnd = config.PoolEnd;
            leaseSeconds = config.LeaseSeconds;
            ntp = ReadNtpFile();
            nic = "";
            serverIp = "";
            leases = ReadLeaseFile();
            messages = [];
        }

        int withTag = leases.Count(x => !string.IsNullOrWhiteSpace(GetAnonymous(x, "tag")));
        int nDiscover = 0, nOffer = 0, nRequest = 0, nAck = 0;
        foreach (var m in messages)
        {
            switch (GetAnonymous(m, "type"))
            {
                case "DISCOVER": nDiscover++; break;
                case "OFFER": nOffer++; break;
                case "REQUEST": nRequest++; break;
                case "ACK": nAck++; break;
            }
        }

        return new
        {
            running = server is not null ? server.IsRunning : (_externalRunning?.Invoke() ?? false),
            nic,
            serverIp,
            pool = new
            {
                start = poolStart,
                end = poolEnd,
                leaseSeconds,
                text = poolStart.Length > 0 && poolEnd.Length > 0 ? $"{poolStart} - {poolEnd}" : "默认（本网段 .100 - .200）"
            },
            ntp,
            counts = new { total = leases.Count, withTag, withoutTag = leases.Count - withTag },
            leases,
            messages,
            msgCounts = new { discover = nDiscover, offer = nOffer, request = nRequest, ack = nAck },
            hint = server is null && !(_externalRunning?.Invoke() ?? false)
                ? "DHCP 服务未启动：现在显示的是上一次保存的租约，启动后自动刷新"
                : ""
        };
    }

    private static string GetAnonymous(object item, string name)
    {
        try
        {
            var prop = item.GetType().GetProperty(name);
            return prop?.GetValue(item) as string ?? "";
        }
        catch { return ""; }
    }

    private static List<string> ReadNtpFile()
    {
        var result = new List<string>();
        string file = Path.Combine(AppContext.BaseDirectory, "ntp_server.json");
        try
        {
            if (!File.Exists(file)) return result;
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return result;
            foreach (var item in doc.RootElement.EnumerateArray())
                if (item.ValueKind == JsonValueKind.String && IPAddress.TryParse(item.GetString() ?? "", out var addr))
                    result.Add(addr.ToString());
        }
        catch { /* 损坏时返回空 */ }
        return result;
    }

    private static List<object> ReadLeaseFile()
    {
        var result = new List<object>();
        string file = Path.Combine(AppContext.BaseDirectory, "leases.json");
        try
        {
            if (!File.Exists(file)) file = Path.Combine(AppContext.BaseDirectory, "ipleasememo.json");
            if (!File.Exists(file)) return result;
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return result;
            foreach (var item in doc.RootElement.EnumerateArray())
                result.Add(new
                {
                    ip = Str(item, "ip"),
                    mac = Str(item, "mac"),
                    tag = Str(item, "option61", "hostname"),
                    vendor = Str(item, "option60"),
                    start = Str(item, "start"),
                    expires = Str(item, "expires")
                });
        }
        catch { /* 损坏时返回空 */ }
        return result;
    }

    private static string Str(JsonElement item, params string[] names)
    {
        foreach (string name in names)
            if (item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                return (value.GetString() ?? "").Trim();
        return "";
    }

    // ------------------------------------------------------------ 页面

    private const string PageHtml = """
<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>DHCP Server — 位号-IP 映射</title>
<style>
  :root{--fg:#1f2937;--muted:#6b7280;--line:#e5e7eb;--bg:#f3f4f6;--blue:#1e6fd9;--red:#e5484d;--green:#16a34a}
  *{box-sizing:border-box}
  body{margin:0;background:#fff;color:var(--fg);font:14px/1.6 "Microsoft YaHei UI","Segoe UI",system-ui,sans-serif}
  .wrap{max-width:1180px;margin:0 auto;padding:0 32px 40px}
  header{padding:22px 32px 14px;border-bottom:1px solid var(--line)}
  header h1{margin:0;font-size:20px;font-weight:600}
  header p{margin:4px 0 0;color:var(--muted);font-size:13px}
  .pill{display:inline-flex;align-items:center;gap:6px;margin-top:8px;font-size:12px;color:var(--muted)}
  .dot{width:8px;height:8px;border-radius:50%;background:#9ca3af}
  .dot.on{background:var(--green)}
  .cards{display:grid;grid-template-columns:repeat(3,1fr);gap:20px;margin:22px 0 18px}
  .card{border:1px solid var(--line);border-radius:8px;background:#fff;padding:14px 18px}
  .card b{display:block;color:var(--blue);font-size:26px;font-weight:600;line-height:1.2}
  .card span{color:var(--muted);font-size:12px}
  .row{display:flex;align-items:center;gap:12px;margin:0 0 16px}
  .sub{color:var(--muted);font-size:12px}
  button{font:inherit;border-radius:6px;border:1px solid var(--line);background:#fff;padding:7px 14px;cursor:pointer}
  button:hover{background:#f9fafb}
  button.primary{background:var(--blue);border-color:var(--blue);color:#fff}
  button.primary:hover{background:#1a60bd}
  button.danger{background:var(--red);border-color:var(--red);color:#fff}
  button.danger:hover{background:#cf3a3f}
  button:disabled{opacity:.5;cursor:not-allowed}
  .panel{border:1px solid var(--line);border-radius:8px;overflow:hidden;background:#fff}
  .panel-head{padding:10px 16px;background:#f9fafb;color:var(--muted);font-size:12px;border-bottom:1px solid var(--line)}
  table{width:100%;border-collapse:collapse;font-size:13px}
  thead th{color:var(--muted);font-weight:500;text-align:left;padding:10px 16px;border-bottom:1px solid var(--line);background:#fff}
  tbody td{padding:9px 16px;border-bottom:1px solid #f3f4f6}
  tbody tr:last-child td{border-bottom:none}
  .empty{padding:34px;text-align:center;color:#9ca3af}
  .block{margin-top:20px}
  .block-head{display:flex;align-items:center;gap:12px;margin-bottom:10px}
  .box{border:1px solid var(--line);border-radius:8px;padding:16px;margin-top:12px;background:#fff}
  .box h3{margin:0 0 4px;font-size:14px;font-weight:600}
  .box .hint{margin:0 0 14px;color:var(--muted);font-size:12px}
  .chips{display:flex;gap:10px;flex-wrap:wrap;margin:12px 0}
  .chip{border:1px solid var(--line);border-radius:6px;padding:4px 12px;font-size:12px;color:#374151;background:#fff}
  .chip b{color:var(--blue);margin-left:4px}
  .log{border:1px solid var(--line);border-radius:6px;height:240px;overflow:auto;background:#fff}
  .log div{padding:6px 12px;border-bottom:1px solid #f3f4f6;font-size:12px;font-family:Consolas,monospace}
  .log .t{color:var(--muted)}
  .log .ty{display:inline-block;min-width:70px;font-weight:600}
  .field{display:flex;align-items:center;gap:12px;margin:8px 0}
  .field label{width:96px;color:#374151;font-size:13px}
  input{font:inherit;border:1px solid #d1d5db;border-radius:6px;padding:6px 10px;width:240px}
  .actions{display:flex;gap:10px;margin-top:14px}
  footer{margin-top:26px;color:var(--muted);font-size:12px}
  .toast{position:fixed;right:24px;bottom:24px;background:#111827;color:#fff;border-radius:6px;padding:10px 16px;font-size:13px;opacity:0;transition:opacity .2s}
  .toast.show{opacity:1}
</style>
</head>
<body>
<header>
  <h1>DHCP Server — 位号-IP 映射</h1>
  <p>仪表设备 Option 61（位号）与 IP 地址对应关系</p>
  <div class="pill"><span class="dot" id="dot"></span><span id="status">正在读取状态…</span></div>
</header>
<div class="wrap">
  <div class="cards">
    <div class="card"><b id="c-all">0</b><span>已分配设备</span></div>
    <div class="card"><b id="c-tag">0</b><span>有位号设备</span></div>
    <div class="card"><b id="c-notag">0</b><span>无位号设备</span></div>
  </div>

  <div class="row">
    <button class="danger" id="btn-reset">RESET</button>
    <span class="sub">检查在线状态并清除离线记录（ICMP + ARP，只有确认无响应的设备才会被移除）</span>
  </div>

  <div class="panel">
    <div class="panel-head">租约表（新的租约排在前面，服务停止后仍可查看上次保存的记录）</div>
    <table>
      <thead><tr><th style="width:22%">位号 (Option 61)</th><th style="width:22%">设备信息 (Option 60)</th><th>IP 地址</th><th>MAC 地址</th><th>分配时间</th></tr></thead>
      <tbody id="leases"></tbody>
    </table>
    <div class="empty" id="lease-empty">暂无设备分配记录</div>
  </div>

  <div class="block">
    <div class="block-head">
      <button class="primary" id="btn-msgs">显示DHCP报文内容</button>
      <span class="sub">DISCOVER / OFFER / REQUEST / ACK 报文字段，最近 200 条</span>
    </div>
    <div class="box" id="panel-msgs" style="display:none">
      <h3>DHCP 报文内容</h3>
      <p class="hint">按到达顺序显示最近的报文，内容与服务器日志一致；新的报文显示在最上方。</p>
      <div class="chips">
        <span class="chip">DISCOVER<b id="m-d">0</b></span>
        <span class="chip">OFFER<b id="m-o">0</b></span>
        <span class="chip">REQUEST<b id="m-r">0</b></span>
        <span class="chip">ACK<b id="m-a">0</b></span>
      </div>
      <div class="log" id="log"></div>
      <div class="actions">
        <button id="btn-clear-msgs">清空</button>
        <label class="sub" style="display:flex;align-items:center;gap:6px"><input type="checkbox" id="auto" checked style="width:auto"> 自动刷新（每 2 秒）</label>
      </div>
    </div>
  </div>

  <div class="block">
    <div class="block-head">
      <button class="primary" id="btn-ntp">配置NTP服务器地址</button>
      <span class="sub">配置 DHCP Option 42 下发的 NTP 服务器地址</span>
    </div>
    <div class="box" id="panel-ntp" style="display:none">
      <h3>NTP 服务器地址配置</h3>
      <p class="hint">请输入 255.255.255.255 形式的 IPv4 地址，最多两个；留空表示不下发。确认后立即写入 ntp_server.json 并生效。</p>
      <div class="field"><label>NTP 服务器 1</label><input id="ntp1" placeholder="例如 192.168.0.11"></div>
      <div class="field"><label>NTP 服务器 2</label><input id="ntp2" placeholder="可留空"></div>
      <div class="actions">
        <button class="primary" id="btn-save-ntp">确认</button>
        <button id="btn-cancel-ntp">取消</button>
      </div>
    </div>
  </div>

  <div class="block">
    <div class="block-head">
      <button class="primary" id="btn-pool">配置地址池</button>
      <span class="sub">动态分配使用的地址范围与租期，保存到 dhcp_config.json</span>
    </div>
    <div class="box" id="panel-pool" style="display:none">
      <h3>地址池配置</h3>
      <p class="hint">留空按默认（本网段 .100 - .200）。服务器自身 IP 和网关会自动预留，不参与分配。租期范围 60~604800 秒。</p>
      <div class="field"><label>起始地址</label><input id="pool-start" placeholder="留空 = .100"></div>
      <div class="field"><label>结束地址</label><input id="pool-end" placeholder="留空 = .200"></div>
      <div class="field"><label>租期（秒）</label><input id="pool-lease" placeholder="3600" inputmode="numeric"></div>
      <div class="actions">
        <button class="primary" id="btn-save-pool">确认</button>
        <button id="btn-cancel-pool">取消</button>
      </div>
    </div>
  </div>

  <footer>
    <div id="hint"></div>
    <div>页面每 2 秒自动刷新（报文面板内可关闭）· KLReader DHCP 管理页，字段兼容 DHCP61 1.7.2</div>
  </footer>
</div>
<div class="toast" id="toast"></div>

<script>
let state = null;
let ntpLoaded = false, poolLoaded = false;

function $(id){ return document.getElementById(id); }
function esc(v){ return String(v ?? '').replace(/[&<>"]/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c])); }

function toast(text, ok){
  const t = $('toast');
  t.textContent = text;
  t.style.background = ok === false ? '#b91c1c' : '#111827';
  t.classList.add('show');
  clearTimeout(t._timer);
  t._timer = setTimeout(() => t.classList.remove('show'), 2600);
}

async function loadState(){
  try{
    const r = await fetch('/api/state', { cache: 'no-store' });
    if(!r.ok) throw new Error('HTTP ' + r.status);
    state = await r.json();
    render();
  }catch(e){
    $('status').textContent = '无法读取状态：' + e.message;
    $('dot').classList.remove('on');
  }
}

function render(){
  const s = state; if(!s) return;
  $('dot').classList.toggle('on', !!s.running);
  $('status').textContent = s.running
    ? `服务运行中 · 网卡 ${s.nic || '-'} · ${s.serverIp || ''}`
    : '服务未启动（显示上次保存的租约）';
  $('hint').textContent = s.hint || '';

  $('c-all').textContent = s.counts.total;
  $('c-tag').textContent = s.counts.withTag;
  $('c-notag').textContent = s.counts.withoutTag;

  const rows = s.leases.map(l => `<tr>
      <td>${esc(l.tag) || '<span class="sub">—</span>'}</td>
      <td>${esc(l.vendor) || '<span class="sub">—</span>'}</td>
      <td>${esc(l.ip)}</td>
      <td>${esc(l.mac)}</td>
      <td>${esc(l.start)}</td>
    </tr>`).join('');
  $('leases').innerHTML = rows;
  $('lease-empty').style.display = s.leases.length ? 'none' : '';

  $('m-d').textContent = s.msgCounts.discover || 0;
  $('m-o').textContent = s.msgCounts.offer || 0;
  $('m-r').textContent = s.msgCounts.request || 0;
  $('m-a').textContent = s.msgCounts.ack || 0;

  $('log').innerHTML = s.messages.length
    ? s.messages.map(m => `<div><span class="t">${esc(m.time)}</span> <span class="ty">${esc(m.type)}</span>
        ${esc(m.tag)} ${esc(m.ip)} ${esc(m.mac)} <span class="t">${esc(m.note)}</span></div>`).join('')
    : '<div class="empty" style="border:none">暂无报文</div>';

  $('btn-reset').disabled = !s.running;
  $('btn-reset').title = s.running ? '' : 'DHCP 服务未启动，无法复核在线状态';

  if(!ntpLoaded){
    $('ntp1').value = s.ntp[0] || '';
    $('ntp2').value = s.ntp[1] || '';
    ntpLoaded = true;
  }
  if(!poolLoaded){
    $('pool-start').value = s.pool.start || '';
    $('pool-end').value = s.pool.end || '';
    $('pool-lease').value = s.pool.leaseSeconds || 3600;
    poolLoaded = true;
  }
}

function toggle(id){ const el = $(id); el.style.display = el.style.display === 'none' ? '' : 'none'; }

$('btn-msgs').onclick = () => toggle('panel-msgs');
$('btn-ntp').onclick = () => { ntpLoaded = false; toggle('panel-ntp'); };
$('btn-pool').onclick = () => { poolLoaded = false; toggle('panel-pool'); };
$('btn-cancel-ntp').onclick = () => { $('panel-ntp').style.display = 'none'; };
$('btn-cancel-pool').onclick = () => { $('panel-pool').style.display = 'none'; };

$('btn-clear-msgs').onclick = async () => {
  await fetch('/api/messages/clear', { method: 'POST' });
  toast('报文记录已清空'); loadState();
};

$('btn-save-ntp').onclick = async () => {
  const servers = [$('ntp1').value.trim(), $('ntp2').value.trim()].filter(Boolean);
  const r = await fetch('/api/ntp', { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify({ servers }) });
  const j = await r.json();
  if(!r.ok || j.ok === false){ toast(j.error || '保存失败', false); return; }
  toast('NTP 服务器已保存并生效'); ntpLoaded = false; loadState();
};

$('btn-save-pool').onclick = async () => {
  const body = { start: $('pool-start').value.trim(), end: $('pool-end').value.trim(), leaseSeconds: parseInt($('pool-lease').value || '3600', 10) };
  const r = await fetch('/api/pool', { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(body) });
  const j = await r.json();
  if(!r.ok || j.ok === false){ toast(j.error || '保存失败', false); return; }
  toast(j.note || '地址池已更新'); poolLoaded = false; loadState();
};

$('btn-reset').onclick = async () => {
  if(!confirm('将逐条复核租约在线状态（ICMP + ARP），确认无响应的记录会被清除。继续？')) return;
  $('btn-reset').disabled = true;
  try{
    const r = await fetch('/api/reset', { method:'POST' });
    const j = await r.json();
    if(!r.ok || j.ok === false){ toast(j.error || 'RESET 失败', false); return; }
    toast(`清除 ${j.removed} 条，保留 ${j.kept} 条`);
    if(j.details && j.details.length) console.log(j.details.join('\n'));
    loadState();
  }finally{ $('btn-reset').disabled = !(state && state.running); }
};

setInterval(() => { if($('auto').checked) loadState(); }, 2000);
loadState();
</script>
</body>
</html>
""";
}


