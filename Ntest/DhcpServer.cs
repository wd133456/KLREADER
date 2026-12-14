using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace KLReader.Ntest;

/// <summary>网段内已存在的 DHCP 服务（冲突检测结果）。</summary>
public sealed record DhcpConflict(string ServerIp, string Host, string Mac);

/// <summary>一条租约快照（页面「位号-IP 映射」用）。</summary>
public sealed record DhcpLeaseView(string Ip, string Mac, string Tag, string Vendor, DateTime Start, DateTime Until);

/// <summary>一条 DHCP 报文记录（页面「显示DHCP报文内容」用）。</summary>
public sealed record DhcpMessageView(int Seq, DateTime Time, string Type, string Mac, string Tag, string Vendor, string Ip, string Note);

/// <summary>DHCP 配置：程序目录 dhcp_config.json，缺失时按默认值生成。</summary>
public sealed class DhcpConfig
{
    /// <summary>地址池起始，留空=服务器网段 .100。</summary>
    public string PoolStart { get; set; } = "";
    /// <summary>地址池结束，留空=服务器网段 .200。</summary>
    public string PoolEnd { get; set; } = "";
    /// <summary>租约时长（秒）。</summary>
    public int LeaseSeconds { get; set; } = 3600;
    /// <summary>启动前的冲突检测等待秒数，0=不检测。</summary>
    public int ConflictCheckSeconds { get; set; } = 3;

    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "dhcp_config.json");

    public static DhcpConfig Load()
    {
        var readOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<DhcpConfig>(File.ReadAllText(FilePath), readOptions) ?? new DhcpConfig();
        }
        catch { /* 配置损坏时用默认值 */ }
        var config = new DhcpConfig();
        try { File.WriteAllText(FilePath, JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true })); }
        catch { /* ignore */ }
        return config;
    }

    public void Save()
    {
        try { File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true })); }
        catch { /* ignore */ }
    }
}

/// <summary>
/// 内置 DHCP 服务器：按位号绑定 + 动态池、租约记忆、
/// 启动前网段冲突检测、Option 42 NTP、收发绑定所选网卡。
/// </summary>
public sealed class DhcpServer : IDisposable
{
    private sealed record Lease(string Mac, string Tag, string Vendor, DateTime Start, DateTime Until);

    private readonly NicInfo _nic;
    private readonly IPAddress _serverIp;
    private readonly IPAddress _mask;
    private readonly uint _ifIndex;
    private readonly Dictionary<uint, Lease> _leases = [];
    private readonly Dictionary<string, uint> _bindings = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<uint> _reserved = [];
    private readonly List<IPAddress> _ntp = [];
    private readonly List<DhcpMessageView> _messages = [];
    private int _msgSeq;
    private readonly object _sync = new();
    private readonly DhcpConfig _config;

    private Socket? _recv;
    private bool _filterByNic;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    private uint _poolStart;
    private uint _poolEnd;
    private int _leaseSeconds = 3600;

    public DhcpServer(NicInfo nic)
    {
        _nic = nic;
        _serverIp = nic.Address;
        _mask = nic.Mask;
        _config = DhcpConfig.Load();
        _ifIndex = (uint)(nic.Nic.GetIPProperties().GetIPv4Properties()?.Index ?? 0);
        ConfigurePool();
        LoadBindings();
        LoadNtp();
        LoadLeases();
    }

    public bool IsRunning => _recv is not null && _cts is not null && !_cts.IsCancellationRequested;
    public int BindingCount => _bindings.Count;
    public int LeaseCount { get { lock (_sync) return _leases.Count; } }
    public string PoolText => $"{UintIp(_poolStart)} - {UintIp(_poolEnd)}";
    public string ModeText => _bindings.Count > 0 ? $"按位号绑定 {_bindings.Count} 台" : "动态地址池";
    public string NtpText => _ntp.Count == 0 ? "未配置" : string.Join(", ", _ntp.Select(x => x.ToString()));
    public IReadOnlyList<IPAddress> NtpServers => _ntp;

    public string NicName => _nic.Nic.Name;
    public string ServerIpText => $"{_serverIp}/{MaskBits(_mask)}";
    public int LeaseSeconds => _leaseSeconds;
    public string PoolStartText => UintIp(_poolStart);
    public string PoolEndText => UintIp(_poolEnd);

    /// <summary>当前租约快照（按 IP 排序）。</summary>
    public IReadOnlyList<DhcpLeaseView> Leases
    {
        get
        {
            lock (_sync)
                return _leases.OrderBy(x => x.Key).Select(x => new DhcpLeaseView(
                    UintIp(x.Key), x.Value.Mac, x.Value.Tag, x.Value.Vendor,
                    x.Value.Start, x.Value.Until)).ToList();
        }
    }

    /// <summary>最近的 DHCP 报文（新的在前，最多 200 条）。</summary>
    public IReadOnlyList<DhcpMessageView> Messages { get { lock (_sync) return _messages.ToList(); } }

    public void ClearMessages() { lock (_sync) _messages.Clear(); }

    private void AddMessage(string type, string mac, string tag, string vendor, string ip, string note = "")
    {
        lock (_sync)
        {
            _messages.Insert(0, new DhcpMessageView(++_msgSeq, DateTime.Now, type, mac, tag, vendor, ip, note));
            if (_messages.Count > 200) _messages.RemoveRange(200, _messages.Count - 200);
        }
    }

    /// <summary>页面上改地址池 / 租期：改完立即生效并落盘 dhcp_config.json。</summary>
    public bool UpdatePool(string startIp, string endIp, int leaseSeconds, out string error)
    {
        error = "";
        uint ip = ToUint(_serverIp);
        uint mask = ToUint(_mask);
        if (mask == 0) mask = 0xFFFFFF00;
        uint net = ip & mask;
        uint last = net | ~mask;

        uint start = net + 100;
        uint end = Math.Min(last - 1, net + 200);
        if (startIp.Trim().Length > 0)
        {
            if (!IPAddress.TryParse(startIp.Trim(), out var s) || s.AddressFamily != AddressFamily.InterNetwork)
            { error = "起始地址不是合法 IPv4"; return false; }
            start = ToUint(s);
        }
        if (endIp.Trim().Length > 0)
        {
            if (!IPAddress.TryParse(endIp.Trim(), out var e) || e.AddressFamily != AddressFamily.InterNetwork)
            { error = "结束地址不是合法 IPv4"; return false; }
            end = ToUint(e);
        }
        if (leaseSeconds < 60 || leaseSeconds > 604800) { error = "租期必须在 60~604800 秒之间"; return false; }
        if (start <= net || start >= last || end <= net || end >= last) { error = "地址池必须落在本网段内（不含网络地址和广播地址）"; return false; }
        if (end < start) { error = "结束地址不能小于起始地址"; return false; }

        _poolStart = start;
        _poolEnd = end;
        _leaseSeconds = leaseSeconds;
        _config.PoolStart = UintIp(start);
        _config.PoolEnd = UintIp(end);
        _config.LeaseSeconds = leaseSeconds;
        _config.Save();
        LogService.Info($"DHCP: 地址池已更新为 {PoolText}，租期 {_leaseSeconds} 秒");
        AddMessage("CONFIG", "", "", "", PoolText, $"租期 {leaseSeconds} 秒");
        return true;
    }

    /// <summary>
    /// 页面 RESET：逐条复核在线状态（ICMP 优先，ICMP 不通再看 ARP 表里有没有同 MAC 的解析记录），
    /// 只有确认无响应的才清除租约。
    /// </summary>
    public async Task<(int Removed, int Kept, List<string> Details)> ClearOfflineAsync()
    {
        var details = new List<string>();
        int removed = 0, kept = 0;
        var arp = ReadArpTable();
        foreach (var lease in Leases)
        {
            bool alive = await PingAsync(lease.Ip);
            string how = alive ? "ICMP 有应答" : "";
            if (!alive)
            {
                var macs = arp.TryGetValue(lease.Ip, out var list) ? list : [];
                alive = macs.Any(m => SameMac(m, lease.Mac));
                if (alive) how = "ICMP 无应答，但 ARP 解析到同一 MAC";
            }
            if (alive)
            {
                kept++;
                details.Add($"{lease.Ip}  {lease.Tag}  保留（{how}）");
                continue;
            }
            lock (_sync) _leases.Remove(ToUint(IPAddress.Parse(lease.Ip)));
            removed++;
            details.Add($"{lease.Ip}  {lease.Tag}  已清除（ICMP/ARP 均无响应）");
        }
        if (removed > 0) SaveLeases();
        AddMessage("RESET", "", "", "", "", $"清除 {removed} 条，保留 {kept} 条");
        LogService.Info($"DHCP: RESET 复核租约，清除 {removed} 条离线记录，保留 {kept} 条");
        return (removed, kept, details);
    }

    private static async Task<bool> PingAsync(string ip)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(ip, 800);
            return reply.Status == IPStatus.Success;
        }
        catch { return false; }
    }

    /// <summary>读本机 ARP 缓存（arp -a 输出），返回 IP → MAC 列表。</summary>
    private static Dictionary<string, List<string>> ReadArpTable()
    {
        var table = new Dictionary<string, List<string>>();
        try
        {
            using var proc = Process.Start(new ProcessStartInfo("arp", "-a")
            { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true });
            if (proc is null) return table;
            string output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(2000);
            foreach (var line in output.Split('\n'))
            {
                var parts = line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                if (!IPAddress.TryParse(parts[0], out var addr) || addr.AddressFamily != AddressFamily.InterNetwork) continue;
                string mac = parts[1];
                if (mac.Length != 17) continue;
                table.TryAdd(parts[0], []);
                table[parts[0]].Add(mac);
            }
        }
        catch { /* 读不到 ARP 就只按 ICMP 判断 */ }
        return table;
    }

    private static bool SameMac(string a, string b)
    {
        static string Norm(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        string x = Norm(a), y = Norm(b);
        return x.Length > 0 && x == y;
    }

    private static int MaskBits(IPAddress mask)
    {
        uint m = ToUint(mask);
        int bits = 0;
        while (m != 0) { bits += (int)(m & 1); m >>= 1; }
        return bits;
    }


    /// <summary>重新读取 ntp_server.json（服务运行中也能生效）。</summary>
    public void ReloadNtp()
    {
        _ntp.Clear();
        LoadNtp();
    }

    // ------------------------------------------------------------ 地址池 / 配置

    private void ConfigurePool()
    {
        uint ip = ToUint(_serverIp);
        uint mask = ToUint(_mask);
        if (mask == 0) mask = 0xFFFFFF00;
        uint net = ip & mask;
        uint last = net | ~mask;

        _leaseSeconds = Math.Clamp(_config.LeaseSeconds, 60, 86400 * 7);

        uint start = IPAddress.TryParse(_config.PoolStart, out var s) ? ToUint(s) : net + 100;
        uint end = IPAddress.TryParse(_config.PoolEnd, out var e) ? ToUint(e) : Math.Min(last - 1, net + 200);
        if (start <= net || start >= last) start = net + 100;
        if (end >= last || end <= net) end = Math.Min(last - 1, net + 200);
        if (end < start) { start = net + 100; end = Math.Min(last - 1, net + 200); }
        _poolStart = start;
        _poolEnd = end;

        // 预留：服务器自身 + 网关，不参与分配
        _reserved.Add(ip);
        foreach (var gw in _nic.Nic.GetIPProperties().GatewayAddresses)
            if (gw.Address.AddressFamily == AddressFamily.InterNetwork && ToUint(gw.Address) != 0)
                _reserved.Add(ToUint(gw.Address));
    }

    private void LoadNtp()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "ntp_server.json");
        try
        {
            if (!File.Exists(file))
            {
                File.WriteAllText(file, "[]");
                return;
            }
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            var items = doc.RootElement.ValueKind == JsonValueKind.Array
                ? doc.RootElement.EnumerateArray().ToList()
                : doc.RootElement.TryGetProperty("servers", out var arr) && arr.ValueKind == JsonValueKind.Array
                    ? arr.EnumerateArray().ToList()
                    : [];
            foreach (var item in items)
            {
                string text = item.ValueKind == JsonValueKind.String ? item.GetString() ?? "" : "";
                if (IPAddress.TryParse(text.Trim(), out var addr) && addr.AddressFamily == AddressFamily.InterNetwork && _ntp.Count < 2)
                    _ntp.Add(addr);
            }
        }
        catch { /* 配置损坏时不下发 NTP */ }
    }

    private void LoadBindings()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "dhcp_bindings.json");
        if (!File.Exists(file)) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                string tag = GetString(item, "tag", "位号", "hostname", "option61");
                string ip = GetString(item, "ip", "address", "ip_address");
                if (tag.Length == 0 || !IPAddress.TryParse(ip, out var addr)) continue;
                _bindings[tag] = ToUint(addr);
            }
        }
        catch { /* 配置损坏时回退动态分配 */ }
    }

    // ------------------------------------------------------------ 启动前冲突检测

    /// <summary>
    /// 发一个 DHCPDISCOVER，最多等 timeoutSeconds，收到 OFFER 说明网段里已经有 DHCP 服务。
    /// 返回 null 表示未检测到（或无法检测）。timeout 必须存在，否则界面会一直卡在等回包。
    /// </summary>
    public static async Task<(DhcpConflict? Conflict, string Note)> CheckConflictAsync(NicInfo nic, int timeoutSeconds)
    {
        if (timeoutSeconds <= 0) return (null, "已跳过检测");
        int timeoutMs = Math.Clamp(timeoutSeconds, 1, 10) * 1000;
        Socket? sock = null;
        try
        {
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            sock.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            sock.EnableBroadcast = true;
            bool canWaitReply = true;
            try { sock.Bind(new IPEndPoint(nic.Address, 68)); }
            catch
            {
                sock.Bind(new IPEndPoint(IPAddress.Any, 0));   // 68 被系统 DHCP 客户端占用时退让
                canWaitReply = false;
            }
            if (!canWaitReply)
                return (null, "无法检测：本机 68 端口已被占用，收不到应答（可直接启动，但请自行确认网段内没有第二个 DHCP）");

            byte[] mac = nic.Nic.GetPhysicalAddress().GetAddressBytes();
            if (mac.Length != 6) mac = [0x02, 0x00, 0x00, 0x00, 0x00, 0x01];
            int xid = Random.Shared.Next(1, int.MaxValue);
            byte[] probe = BuildDiscover(xid, mac);
            sock.SendTo(probe, new IPEndPoint(IPAddress.Broadcast, 67));

            var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            var buffer = new byte[2048];
            while (DateTime.UtcNow < deadline)
            {
                int wait = (int)Math.Max(30, (deadline - DateTime.UtcNow).TotalMilliseconds);
                sock.ReceiveTimeout = wait;
                byte[] data;
                IPEndPoint from;
                try
                {
                    EndPoint ep = new IPEndPoint(IPAddress.Any, 0);
                    int n = sock.ReceiveFrom(buffer, 0, buffer.Length, SocketFlags.None, ref ep);
                    data = buffer[..n];
                    from = (IPEndPoint)ep;
                }
                catch (SocketException) { break; }   // 超时
                if (data.Length < 240) continue;
                if (data[0] != 2) continue;
                if (((data[4] << 24) | (data[5] << 16) | (data[6] << 8) | data[7]) != xid) continue;
                var options = ParseOptions(data, 240);
                if (!options.TryGetValue(53, out var t) || t.Length == 0 || t[0] != 2) continue;  // OFFER

                string serverIp = options.TryGetValue(54, out var sid) && sid.Length == 4 ? ReadIp(sid, 0).ToString() : from.Address.ToString();
                string host = options.TryGetValue(12, out var h) ? Clean(h) : "";
                string serverMac = options.TryGetValue(61, out var cid) ? Clean(cid) : "";
                return (new DhcpConflict(serverIp, host, serverMac), $"等待 {timeoutSeconds} 秒后收到应答");
            }
            return (null, $"等待 {timeoutSeconds} 秒无应答");
        }
        catch (Exception ex)
        {
            return (null, "无法检测：" + ex.Message);
        }
        finally
        {
            try { sock?.Dispose(); } catch { /* ignore */ }
        }
    }

    private static byte[] BuildDiscover(int xid, byte[] mac)
    {
        byte[] p = new byte[300];
        p[0] = 1; p[1] = 1; p[2] = 6; p[3] = 0;
        p[4] = (byte)(xid >> 24); p[5] = (byte)(xid >> 16); p[6] = (byte)(xid >> 8); p[7] = (byte)xid;
        p[10] = 0x80;   // 广播标志：要求服务器用广播回 OFFER
        Array.Copy(mac, 0, p, 28, 6);
        p[236] = 0x63; p[237] = 0x82; p[238] = 0x53; p[239] = 0x63;
        int i = 240;
        i = Put(p, i, 53, [1]);
        i = Put(p, i, 55, [1, 3, 6, 42, 54]);
        i = Put(p, i, 61, Encoding.UTF8.GetBytes("KLReader-DHCP-Probe"));
        p[i++] = 255;
        return p[..i];
    }

    // ------------------------------------------------------------ 启动 / 停止

    public bool Start()
    {
        try
        {
            _recv = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _recv.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            _recv.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, true);
            try
            {
                _recv.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.PacketInformation, true);  // 取到达网卡索引
                _filterByNic = true;
            }
            catch { _filterByNic = false; }   // 少数系统不支持时退化为不按网卡过滤，仍可正常收发
            _recv.Bind(new IPEndPoint(IPAddress.Any, 67));
            _recv.ReceiveTimeout = 2000;
            // 说明：收发共用这一个 67 端口套接字。Windows 上再绑一个 (网卡IP,67) 会抢走广播报文，
            // 因此只做“按网卡索引过滤收到的报文”，发送仍走系统路由（与仪表在测试网段时等价）。

            _cts = new CancellationTokenSource();
            _loop = Task.Run(() => ListenLoop(_cts.Token));
            LogService.Info($"DHCP: 监听 0.0.0.0:67，绑定网卡 {_nic.Nic.Name}（索引 {_ifIndex}，{_serverIp}），池 {PoolText}，{ModeText}，NTP {NtpText}");
            return true;
        }
        catch (Exception ex)
        {
            LogService.Info("DHCP 启动失败：" + ex.Message);
            DisposeSockets();
            return false;
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        DisposeSockets();
        _cts = null;
        _loop = null;
        SweepExpired();
        SaveLeases();   // 只保存，不清空：租约记忆要留到下次启动
        LogService.Info($"DHCP: 已停止，租约表保留 {LeaseCount} 条");
    }

    private void DisposeSockets()
    {
        try { _recv?.Close(); } catch { /* ignore */ }
        _recv = null;
    }

    public void Dispose() => Stop();

    private void ListenLoop(CancellationToken token)
    {
        var buffer = new byte[2048];
        while (!token.IsCancellationRequested)
        {
            try
            {
                var flags = SocketFlags.None;
                EndPoint remote = new IPEndPoint(IPAddress.Any, 0);
                int n = _recv!.ReceiveMessageFrom(buffer, 0, buffer.Length, ref flags, ref remote, out var info);
                if (_filterByNic && _ifIndex != 0 && info.Interface != 0 && info.Interface != _ifIndex) continue;  // 只处理本网卡到达的报文
                if (n >= 240) Handle(buffer[..n], token);
                SweepExpired();
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut) { continue; }
            catch (SocketException) when (token.IsCancellationRequested) { break; }
            catch (ObjectDisposedException) { break; }
            catch { /* 单帧异常不影响服务 */ }
        }
    }

    private void Handle(byte[] request, CancellationToken token)
    {
        if (token.IsCancellationRequested || request[0] != 1) return;
        if (request[236] != 0x63 || request[237] != 0x82 || request[238] != 0x53 || request[239] != 0x63) return;
        var options = ParseOptions(request, 240);
        if (!options.TryGetValue(53, out var typeBytes) || typeBytes.Length == 0) return;
        byte type = typeBytes[0];

        if (type == 0 || type > 8) return;
        string mac = string.Join('-', request[28..34].Select(b => b.ToString("X2")));
        string host = options.TryGetValue(12, out var h) ? Clean(h) : "";
        string option61 = options.TryGetValue(61, out var id) ? Clean(id) : "";
        string vendor = options.TryGetValue(60, out var v) ? Clean(v) : "";
        string tag = option61.Length > 0 ? option61 : host;

        switch (type)
        {
            case 7:   // DHCPRELEASE
                AddMessage("RELEASE", mac, tag, vendor, "", "客户端主动释放");
                ReleaseByMac(mac);
                return;
            case 8:   // DHCPINFORM：不回地址，只回配置（NTP/掩码），不写租约
                AddMessage("INFORM", mac, tag, vendor, "", "只取配置，不占地址");
                SendReply(request, 0, (byte)5, mac, tag, vendor, info: true);
                return;
            case 4:   // DHCPDECLINE：客户端声明地址冲突
                AddMessage("DECLINE", mac, tag, vendor, "", "客户端声明地址冲突");
                DeclineByMac(mac);
                return;
            case 1:
            case 3:
                break;
            default:
                return;
        }

        uint wanted = options.TryGetValue(50, out var req) && req.Length == 4 ? ReadU32(req, 0) : 0;
        AddMessage(type == 1 ? "DISCOVER" : "REQUEST", mac, tag, vendor,
            wanted != 0 ? UintIp(wanted) : "", type == 1 ? "请求分配（未指定地址）" : "确认地址");
        uint offered;

        if (_bindings.Count > 0)
        {
            // 有 dhcp_bindings.json：严格按位号（Option 61 / hostname）分配，未登记的位号不分配
            if (!_bindings.TryGetValue(tag, out offered))
            {
                AddMessage(type == 1 ? "DISCOVER" : "REQUEST", mac, tag, vendor, "", "位号未在 dhcp_bindings.json 中登记，不分配");
                return;
            }
            if (_reserved.Contains(offered)) return;
            lock (_sync)
                if (_leases.TryGetValue(offered, out var existing) && !existing.Mac.Equals(mac, StringComparison.OrdinalIgnoreCase)) return;
            if (type == 3 && wanted != 0 && wanted != offered)
            {
                SendNak(request, "位号绑定的地址与请求地址不一致", mac, tag);
                return;
            }
        }
        else
        {
            offered = IsAvailable(wanted, mac) ? wanted : FirstFree();
            if (offered == 0)
            {
                AddMessage(type == 1 ? "DISCOVER" : "REQUEST", mac, tag, vendor, "", "地址池已满，未分配");
                LogService.Info($"DHCP: 地址池已满，{mac}({tag}) 未分配");
                return;
            }
        }

        SendReply(request, offered, type == 1 ? (byte)2 : (byte)5, mac, tag, vendor);
        if (type == 3)
        {
            var now = DateTime.Now;
            lock (_sync) _leases[offered] = new Lease(mac, tag.Length > 0 ? tag : host, vendor, now, now.AddSeconds(_leaseSeconds));
            SaveLeases();
            LogService.Info($"DHCP: ACK {UintIp(offered)} → {mac} 位号={tag} 厂商={vendor}");
        }
    }

    private void ReleaseByMac(string mac)
    {
        bool removed = false;
        lock (_sync)
            foreach (var key in _leases.Where(x => x.Value.Mac.Equals(mac, StringComparison.OrdinalIgnoreCase)).Select(x => x.Key).ToList())
                removed |= _leases.Remove(key);
        if (removed) { SaveLeases(); LogService.Info($"DHCP: RELEASE {mac}，已回收地址"); }
    }

    private void DeclineByMac(string mac)
    {
        bool removed = false;
        lock (_sync)
            foreach (var key in _leases.Where(x => x.Value.Mac.Equals(mac, StringComparison.OrdinalIgnoreCase)).Select(x => x.Key).ToList())
                removed |= _leases.Remove(key);
        if (removed) { SaveLeases(); LogService.Info($"DHCP: DECLINE {mac}，地址已标记不可用"); }
    }

    private void SweepExpired()
    {
        var now = DateTime.Now;
        bool changed = false;
        lock (_sync)
            foreach (var key in _leases.Where(x => x.Value.Until <= now).Select(x => x.Key).ToList())
                changed |= _leases.Remove(key);
        if (changed) SaveLeases();
    }

    // ------------------------------------------------------------ 报文组装

    private void SendReply(byte[] request, uint offer, byte replyType, string mac = "", string tag = "", string vendor = "", bool info = false)
    {
        byte[] reply = new byte[600];
        Array.Copy(request, 0, reply, 0, Math.Min(request.Length, 240));
        reply[0] = 2;
        reply[3] = 0;
        Array.Clear(reply, 12, 4);   // ciaddr
        if (info) WriteU32(reply, 16, 0); else WriteU32(reply, 16, offer);
        WriteU32(reply, 20, ToUint(_serverIp));
        Array.Clear(reply, 24, 4);

        int p = 240;
        p = Put(reply, p, 53, [replyType]);
        p = Put(reply, p, 1, _mask.GetAddressBytes());
        p = Put(reply, p, 3, _serverIp.GetAddressBytes());
        p = Put(reply, p, 51, U32Bytes((uint)_leaseSeconds));
        p = Put(reply, p, 54, _serverIp.GetAddressBytes());
        p = Put(reply, p, 6, _serverIp.GetAddressBytes());
        if (_ntp.Count > 0)
        {
            var ntpBytes = new List<byte>();
            foreach (var server in _ntp) ntpBytes.AddRange(server.GetAddressBytes());
            p = Put(reply, p, 42, ntpBytes.ToArray());
        }
        reply[p++] = 255;

        var target = new IPEndPoint(IPAddress.Broadcast, 68);
        _recv?.SendTo(reply, 0, p, SocketFlags.None, target);

        if (replyType == 2) AddMessage("OFFER", mac, tag, vendor, info ? "" : UintIp(offer), "已发 OFFER");
        else if (replyType == 5) AddMessage("ACK", mac, tag, vendor, info ? "" : UintIp(offer), info ? "INFORM 应答（仅配置）" : "租约生效");
    }

    private void SendNak(byte[] request, string reason, string mac = "", string tag = "")
    {
        byte[] reply = new byte[600];
        Array.Copy(request, 0, reply, 0, Math.Min(request.Length, 240));
        reply[0] = 2;
        reply[3] = 0;
        WriteU32(reply, 16, 0);
        int p = 240;
        p = Put(reply, p, 53, [6]);
        p = Put(reply, p, 54, _serverIp.GetAddressBytes());
        p = Put(reply, p, 56, Encoding.UTF8.GetBytes(reason.Length > 64 ? reason[..64] : reason));
        reply[p++] = 255;
        _recv?.SendTo(reply, 0, p, SocketFlags.None, new IPEndPoint(IPAddress.Broadcast, 68));
        AddMessage("NAK", mac, tag, "", "", reason);
    }

    // ------------------------------------------------------------ 租约读写

    private void SaveLeases()
    {
        try
        {
            List<object> items;
            lock (_sync)
            {
                items = _leases.Select(x => (object)new
                {
                    ip = UintIp(x.Key),
                    mac = x.Value.Mac,
                    hostname = x.Value.Tag,
                    option61 = x.Value.Tag,
                    option60 = x.Value.Vendor.Length > 0 ? x.Value.Vendor : "NIICA",
                    start = x.Value.Start.ToString("yyyy-MM-dd HH:mm:ss"),
                    expires = x.Value.Until.ToString("yyyy-MM-dd HH:mm:ss")
                }).ToList();
            }
            string text = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "leases.json"), text);
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "ipleasememo.json"), text);  // 与 NTSET 同名的租约记忆
        }
        catch { /* 租约表写失败不影响服务 */ }
    }

    private void LoadLeases()
    {
        string primary = Path.Combine(AppContext.BaseDirectory, "leases.json");
        string fallback = Path.Combine(AppContext.BaseDirectory, "ipleasememo.json");
        string file = File.Exists(primary) ? primary : fallback;
        if (!File.Exists(file)) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return;
            var now = DateTime.Now;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                string ip = GetString(item, "ip", "ip_address", "address");
                if (!IPAddress.TryParse(ip, out var addr)) continue;
                string expires = GetString(item, "expires", "until", "lease_end");
                DateTime until = DateTime.TryParse(expires, out var t) ? t : now.AddSeconds(_leaseSeconds);
                if (until <= now) continue;   // 过期租约不再恢复
                string mac = GetString(item, "mac", "mac_address", "hwaddr");
                string tag = GetString(item, "option61", "hostname", "host", "client_id");
                string vendor = GetString(item, "option60", "description", "vendor");
                string start = GetString(item, "start", "since");
                _leases[ToUint(addr)] = new Lease(mac, tag, vendor,
                    DateTime.TryParse(start, out var st) ? st : until.AddSeconds(-_leaseSeconds), until);
            }
            LogService.Info($"DHCP: 已恢复租约记忆 {LeaseCount} 条（{Path.GetFileName(file)}）");
        }
        catch { /* 记录损坏时按空表启动 */ }
    }

    // ------------------------------------------------------------ 地址判定

    private bool IsAvailable(uint ip, string mac)
    {
        if (ip == 0 || ip < _poolStart || ip > _poolEnd || _reserved.Contains(ip)) return false;
        lock (_sync)
            return !_leases.TryGetValue(ip, out var lease) || lease.Mac.Equals(mac, StringComparison.OrdinalIgnoreCase);
    }

    private uint FirstFree()
    {
        lock (_sync)
        {
            for (uint ip = _poolStart; ip <= _poolEnd; ip++)
                if (!_reserved.Contains(ip) && !_leases.ContainsKey(ip)) return ip;
        }
        return 0;
    }

    // ------------------------------------------------------------ 工具

    private static int Put(byte[] buffer, int p, byte code, byte[] value)
    {
        buffer[p++] = code;
        buffer[p++] = (byte)value.Length;
        value.CopyTo(buffer, p);
        return p + value.Length;
    }

    private static Dictionary<byte, byte[]> ParseOptions(byte[] data, int start)
    {
        var result = new Dictionary<byte, byte[]>();
        int p = start;
        while (p + 1 < data.Length)
        {
            byte code = data[p++];
            if (code == 255) break;
            if (code == 0) continue;
            int len = data[p++];
            if (p + len > data.Length) break;
            result[code] = data[p..(p + len)];
            p += len;
        }
        return result;
    }

    private static string GetString(JsonElement item, params string[] names)
    {
        foreach (string name in names)
            if (item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                return (value.GetString() ?? "").Trim();
        return "";
    }

    private static string Clean(byte[] bytes)
    {
        string s = Encoding.UTF8.GetString(bytes).Trim('\0', ' ', '\r', '\n');
        return new string(s.Where(c => c >= 0x20 && c != 0x7f).ToArray());
    }

    private static uint ToUint(IPAddress ip)
    {
        byte[] b = ip.GetAddressBytes();
        return (uint)((b[0] << 24) | (b[1] << 16) | (b[2] << 8) | b[3]);
    }

    private static IPAddress ReadIp(byte[] data, int p) =>
        new([data[p], data[p + 1], data[p + 2], data[p + 3]]);

    private static string UintIp(uint v) => new IPAddress([(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v]).ToString();

    private static void WriteU32(byte[] data, int p, uint value)
    {
        data[p] = (byte)(value >> 24);
        data[p + 1] = (byte)(value >> 16);
        data[p + 2] = (byte)(value >> 8);
        data[p + 3] = (byte)value;
    }

    private static uint ReadU32(byte[] data, int p) =>
        (uint)((data[p] << 24) | (data[p + 1] << 16) | (data[p + 2] << 8) | data[p + 3]);

    private static byte[] U32Bytes(uint value) => [(byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value];
}

