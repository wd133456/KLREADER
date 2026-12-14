using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class AccessTestForm : Form
{
    private readonly List<IpEntry> _entries = [];
    private readonly List<ProbeResult> _comprehensive = [];
    private CancellationTokenSource? _cts;
    private CancellationTokenSource? _mdnsCts;
    private CancellationTokenSource? _neighborCts;
    private CancellationTokenSource? _comprehensiveCts;
    private bool _closed;
    private Process? _dhcpProcess;
    private DhcpServer? _dhcpBuiltin;
    private DhcpWebUi? _webUi;
    private Socket? _capture;
    private string _lastManualIp = "119.188.71.47";
    private string _comprehensiveIp = "";
    private string _comprehensiveHost = "";
    private string _comprehensiveMac = "";
    private bool _dhcpOn, _scanning, _listening, _pinging, _dhcpBusy;
    private readonly Dictionary<string, List<int>> _supportedPorts = new(StringComparer.OrdinalIgnoreCase);

    private static readonly string[] ProbeNames =
        ["Modbus TCP","Modbus UDP","PROFINET IO","HART-IP","Ethernet-IP","OPC UA","UA FX","HTTP","HTTPS","CoAP"];

    public AccessTestForm()
    {
        InitializeComponent();
        // 运行时初始化：tooltip、网格列、数据加载、DHCP 管理页
        tip.AutoPopDelay = 15000; tip.InitialDelay = 300; tip.ReshowDelay = 100; tip.ShowAlways = true;
        tip.SetToolTip(btnDhcp, "启动/停止 DHCP 服务。需要管理员权限和测试专用交换机。");
        tip.SetToolTip(btnWeb, "打开本机 DHCP 管理页 http://127.0.0.1:8866/");
        tip.SetToolTip(btnDhcpLeases, "读取 DHCP 租约表 leases.json。");
        tip.SetToolTip(btnScan, "自动扫描本机所有已连接网卡网段。");
        tip.SetToolTip(btnManual, "手动输入一个仪表 IPv4 地址。");
        tip.SetToolTip(btnListen, "被动抓包监听网络邻居（只收不发）。");
        tip.SetToolTip(btnPing, "对列表中每个 IP 做 ICMP PING。");
        tip.SetToolTip(btnMdns, "反向 mDNS 查询。");
        tip.SetToolTip(btnNeighbor, "多协议只读探测。");
        tip.SetToolTip(btnComprehensive, "20 项端口/协议探测。");
        lampDhcp.Tag = "DHCP 服务指示灯";
        lampListen.Tag = "监听指示灯";

        // 探测协议右键菜单：10 项固定协议，按 ProbeNames 顺序生成（索引与 _supportedPorts 对应）
        for (int i = 0; i < ProbeNames.Length; i++)
            menu.Items.Add(new ToolStripMenuItem(ProbeNames[i]) { Name = $"probe_{i}", Enabled = false });

        resultGrid.Columns[0].ToolTipText = "协议名称与端口号";
        resultGrid.Columns[1].ToolTipText = "本次主动探测实际发送的报文摘要";
        resultGrid.Columns[2].ToolTipText = "设备返回的报文摘要";
        resultGrid.Columns[3].ToolTipText = "支持 / 不支持 / 未探测";
        resultGrid.Columns[4].ToolTipText = "本次探测的状态说明";

        _webUi = new DhcpWebUi(() => _dhcpBuiltin, () => _dhcpOn);
        _webUi.Start(DhcpWebUi.DefaultPort);
        if (!_webUi.IsRunning) Log($"DHCP 管理页未能启动（8866 端口可能被占用）：{_webUi.LastError}");
        LoadList();
        FormClosing += (_, _) => StopAll();
        SetDhcpState(false);
        SetStatus("就绪");
    }

    private void BtnDhcp_Click(object? sender, EventArgs e) => ToggleDhcp();
    private void BtnWeb_Click(object? sender, EventArgs e) => OpenWebUi();
    private void BtnDhcpLeases_Click(object? sender, EventArgs e) => GetDhcpLeases();
    private void BtnScan_Click(object? sender, EventArgs e) => ToggleScan();
    private void BtnManual_Click(object? sender, EventArgs e) => ManualIp();
    private void BtnListen_Click(object? sender, EventArgs e) => ToggleListen();
    private void BtnPing_Click(object? sender, EventArgs e) => TogglePing();
    private void BtnMdns_Click(object? sender, EventArgs e) => RunMdns();
    private void BtnNeighbor_Click(object? sender, EventArgs e) => RunNeighborProbe();
    private void BtnComprehensive_Click(object? sender, EventArgs e) => RunComprehensive();
    private void BtnClearResults_Click(object? sender, EventArgs e) => ClearResults();
    private void BtnSaveResult_Click(object? sender, EventArgs e) => SaveResult();
    private void Tabs_DrawItem(object? sender, DrawItemEventArgs e)
    {
        var rect = tabs.GetTabRect(e.Index);
        bool selected = e.Index == tabs.SelectedIndex;
        using var brush = new SolidBrush(selected ? Color.FromArgb(226, 244, 230) : Color.FromArgb(238, 238, 238));
        e.Graphics.FillRectangle(brush, rect);
        TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, Font, rect,
            selected ? Color.FromArgb(22, 101, 52) : Color.DimGray,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
    private void Grid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e) => SortBy(e.ColumnIndex);
    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) RetestRow(e.RowIndex); }

    private void GridCellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;
        grid.CurrentCell = grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
        grid.Rows[e.RowIndex].Selected = true;
    }

    private void SetStatus(string text) => status.Text = text;
    private void Log(string text) => LogService.Info(text);

    private bool Alive => !_closed && !IsDisposed && IsHandleCreated;

    /// <summary>安全地把动作切回 UI 线程；窗口已关闭时静默丢弃。</summary>
    private void Ui(Action action)
    {
        if (!Alive) return;
        try
        {
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }
        catch (InvalidOperationException) { /* 窗口句柄已释放，含 ObjectDisposedException */ }
    }

    /// <summary>更新底部进度条；可在后台线程调用。</summary>
    private void Progress(int done, int total, string? text = null)
    {
        if (!Alive) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => Progress(done, total, text))); } catch { /* 窗口已关闭 */ }
            return;
        }
        progress.Style = ProgressBarStyle.Continuous;
        progress.Maximum = Math.Max(1, total);
        progress.Value = Math.Clamp(done, 0, progress.Maximum);
        progress.Visible = total > 0;
        if (text is not null) status.Text = text;
    }

    private void ProgressMarquee(string text)
    {
        if (!Alive) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => ProgressMarquee(text))); } catch { /* 窗口已关闭 */ }
            return;
        }
        progress.Style = ProgressBarStyle.Marquee;
        progress.MarqueeAnimationSpeed = 30;
        progress.Visible = true;
        status.Text = text;
    }

    private void ProgressDone()
    {
        if (!Alive) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(ProgressDone)); } catch { /* 窗口已关闭 */ }
            return;
        }
        progress.Visible = false;
        progress.Style = ProgressBarStyle.Continuous;
    }
    private string CurrentIp() => CurrentRow()?.Cells[0].Value?.ToString() ?? "";
    private DataGridViewRow? CurrentRow() => grid.CurrentRow is { IsNewRow: false } r ? r : null;

    private void LoadList()
    {
        grid.Rows.Clear();
        _entries.Clear();
        foreach (var e in IpListStore.Load())
        {
            _entries.Add(e);
            AddGridRow(e);
        }
    }

    private void AddGridRow(IpEntry e)
    {
        int n = grid.Rows.Add(e.Ip, e.Mac, e.Host, e.Info, e.Ping, e.Listen, e.Probe);
        if (e.Ping.Contains("成功")) grid.Rows[n].DefaultCellStyle.ForeColor = Color.FromArgb(22, 163, 74);
        else if (e.Ping == "离线") grid.Rows[n].DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
    }

    private void SortBy(int column)
    {
        var sorted = _entries.OrderBy(e => e[column]).ToList();
        _entries.Clear(); _entries.AddRange(sorted);
        grid.Rows.Clear();
        foreach (var e in _entries) AddGridRow(e);
        SetStatus($"已按「{IpEntry.Columns[column]}」升序排列");
    }

    private void RefreshEntry(IpEntry e)
    {
        var row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Cells[0].Value?.ToString() == e.Ip);
        if (row is null) return;
        for (int i = 0; i < IpEntry.Columns.Length; i++) row.Cells[i].Value = e[i];
        if (e.Ping.Contains("成功")) row.DefaultCellStyle.ForeColor = Color.FromArgb(22, 163, 74);
        else if (e.Ping == "离线") row.DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
    }

    private IpEntry? FindOrCreate(string ip)
    {
        var e = _entries.FirstOrDefault(x => x.Ip == ip);
        if (e is not null) return e;
        e = new IpEntry { Ip = ip };
        _entries.Add(e);
        AddGridRow(e);
        IpListStore.Save(_entries);
        return e;
    }

    private void StopAll()
    {
        _closed = true;
        _cts?.Cancel();
        _mdnsCts?.Cancel();
        _neighborCts?.Cancel();
        _comprehensiveCts?.Cancel();
        try { _capture?.Close(); } catch { /* ignore */ }
        if (_dhcpOn) StopDhcpProcess();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _closed = true;
            _cts?.Cancel();
            _mdnsCts?.Cancel();
            _neighborCts?.Cancel();
            _comprehensiveCts?.Cancel();
            try { _capture?.Close(); } catch { /* ignore */ }
            _webUi?.Dispose();
            _dhcpBuiltin?.Stop();
            try { if (_dhcpProcess is { HasExited: false }) _dhcpProcess.Kill(true); } catch { /* ignore */ }
            tip.Dispose();
        }
        base.Dispose(disposing);
    }

    // ------------------------------------------------------------ DHCP
    private async void ToggleDhcp()
    {
        if (_dhcpOn) { StopDhcpProcess(); SetStatus("DHCP 服务已停止"); return; }
        if (_dhcpBusy) return;

        string exe = Path.Combine(AppContext.BaseDirectory, "dhcpd.exe");
        if (!File.Exists(exe))
        {
            var nic = PickNic();
            if (nic is null) return;

            // 启动前冲突检测：必须先给个超时，否则界面会一直等回包
            int wait = Math.Clamp(DhcpConfig.Load().ConflictCheckSeconds, 0, 10);
            if (wait > 0)
            {
                _dhcpBusy = true; btnDhcp.Enabled = false;
                ProgressMarquee($"正在检测网段内是否有其他 DHCP 服务（最长 {wait} 秒）…");
                var (conflict, note) = await DhcpServer.CheckConflictAsync(nic, wait);
                ProgressDone();
                _dhcpBusy = false; btnDhcp.Enabled = true;
                Log("DHCP 冲突检测：" + note);
                if (conflict is not null)
                {
                    var answer = MessageBox.Show(this,
                        $"网段内已存在 DHCP 服务：{conflict.ServerIp}  {conflict.Host}\n\n" +
                        "两台 DHCP 同时工作会让仪表拿到重复/错误的地址，建议先停用对方。\n仍要启动本机 DHCP 吗？",
                        "DHCP 冲突检测", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                    if (answer != DialogResult.Yes)
                    {
                        SetStatus("已取消启动：网段内已有 DHCP 服务");
                        Log("用户取消启动 DHCP（网段内已有 DHCP 服务）");
                        return;
                    }
                }
            }

            _dhcpBuiltin = new DhcpServer(nic);
            if (!_dhcpBuiltin.Start())
            {
                _dhcpBuiltin = null;
                ProgressDone();
                MessageBox.Show(this, "内置 DHCP 服务启动失败：无法监听 67 端口。\n请确认以管理员权限运行，且网段内没有其它 DHCP 服务。",
                    "DHCP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ProgressDone();
            SetDhcpState(true);
            SetStatus($"内置 DHCP 服务已启动（{nic.Address}，池 {_dhcpBuiltin.PoolText}，{_dhcpBuiltin.ModeText}，NTP {_dhcpBuiltin.NtpText}）");
            Log("内置 DHCP 服务启动成功");
            return;
        }
        try
        {
            _dhcpProcess = Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false });
            for (int i = 0; i < 20; i++)
            {
                Thread.Sleep(500);
                if (UdpPortListening(67)) { ProgressDone(); SetDhcpState(true); SetStatus("DHCP 服务已启动，67 端口监听中"); Log("DHCP 服务启动成功"); return; }
                if (_dhcpProcess is not null && _dhcpProcess.HasExited) break;
            }
            ProgressDone();
            SetStatus("dhcpd.exe 已运行，但 67 端口未监听：请检查是否已有其它 DHCP 服务或多网卡选择");
            MessageBox.Show(this, "67 端口未监听，DHCP 服务尚未就绪。请按 dhcpd 控制台提示处理。", "DHCP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { ProgressDone(); SetStatus($"启动 DHCP 失败：{ex.Message}"); }
    }

    private void OpenWebUi()
    {
        if (_webUi is null) return;
        if (!_webUi.IsRunning && !_webUi.Start(DhcpWebUi.DefaultPort))
        {
            MessageBox.Show(this,
                $"管理页启动失败：{_webUi.LastError}\n\n8866 端口可能已被其它程序占用（例如 NTSET 的 dhcpd.exe）。",
                "DHCP 管理页", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try { Process.Start(new ProcessStartInfo(_webUi.Url) { UseShellExecute = true }); }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"打开浏览器失败：{ex.Message}", "DHCP 管理页",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static bool UdpPortListening(int port) =>
        IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners().Any(x => x.Port == port);

    private void StopDhcpProcess()
    {
        try { if (_dhcpProcess is { HasExited: false }) _dhcpProcess.Kill(true); } catch { /* ignore */ }
        _dhcpProcess = null;
        _dhcpBuiltin?.Stop();
        _dhcpBuiltin = null;
        SetDhcpState(false);
        Log("DHCP 服务已停止");
    }

    private void SetDhcpState(bool on)
    {
        _dhcpOn = on;
        lampDhcp.BackColor = on ? Color.FromArgb(22, 163, 74) : Color.Gray;
        btnDhcp.Text = on ? "停止DHCP服务" : "启动DHCP服务";
        btnDhcpLeases.Enabled = true;   // 租约表会保留，停服务后也能回看
    }

    private void GetDhcpLeases()
    {
        if (!_dhcpOn) SetStatus("DHCP 未启动：正在读取上一次保存的租约");
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "leases.json");
            if (!File.Exists(path)) { SetStatus("未找到 DHCP 租约表 leases.json"); return; }
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            int added = 0;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                string ip = GetJson(item, "ip", "ip_address", "address");
                if (!IPAddress.TryParse(ip, out _)) continue;
                var e = FindOrCreate(ip) ?? new IpEntry();
                e.Mac = string.IsNullOrEmpty(e.Mac) ? GetJson(item, "mac", "mac_address", "hwaddr") : e.Mac;
                e.Host = string.IsNullOrEmpty(e.Host) ? GetJson(item, "option61", "hostname", "host", "client_id") : e.Host;
                string desc = GetJson(item, "option60", "description", "vendor");
                if (desc.Length > 0) e.Info = IpEntry.Append(e.Info, desc);
                e.Listen = IpEntry.Append(e.Listen, "DHCP");
                RefreshEntry(e); added++;
            }
            IpListStore.Save(_entries);
            SetStatus($"已从 DHCP 租约读取 {added} 条记录");
            Log($"获取 DHCP IP 列表：{added} 条");
        }
        catch (Exception ex) { SetStatus($"读取租约失败：{ex.Message}"); }
    }

    private static string GetJson(JsonElement item, params string[] names)
    {
        foreach (string n in names)
            if (item.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String) return v.GetString() ?? "";
        return "";
    }

    // ------------------------------------------------------------ IP 来源
    private void ToggleScan()
    {
        if (_scanning) { _cts?.Cancel(); return; }
        var nic = PickNic();
        if (nic is null) return;
        // 自动扫描代表“本轮扫描结果”，先清空旧列表，避免旧 IP 与本次发现数对不上。
        grid.Rows.Clear(); _entries.Clear(); _supportedPorts.Clear(); IpListStore.Save(_entries);
        // 多网卡时把所选网卡排在前面，其余已连接网卡一并扫描，避免因选错网卡漏掉设备。
        var targets = new List<NicInfo> { nic };
        targets.AddRange(AvailableNics().Where(n => !ReferenceEquals(n.Nic, nic.Nic)));
        var ranges = targets.Select(SubnetOf).Distinct().ToList();
        var jobs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string range in ranges)
        {
            string[] parts = range.Split('~');
            if (!IPAddress.TryParse(parts[0], out var start) || !IPAddress.TryParse(parts[1], out var end)) continue;
            uint lo = ToUint(start), hi = ToUint(end);
            for (uint a = lo; a <= hi && a - lo < 1024; a++)
                jobs.Add(FromUint(a).ToString());
        }
        _cts = new CancellationTokenSource();
        _scanning = true;
        btnScan.Text = "停止扫描"; btnScan.BackColor = Color.FromArgb(220, 53, 69);
        SetStatus($"自动扫描IP进行中，扫描网段：{string.Join("、", ranges)}");
        Progress(0, jobs.Count, $"自动扫描中… 0/{jobs.Count}");
        var token = _cts.Token;
        Task.Run(() =>
        {
            int found = 0, noMac = 0, done = 0;
            var arp = ReadArp();
            var list = jobs.ToArray();
            void Tick()
            {
                int d = Interlocked.Increment(ref done);
                if (d % 8 == 0 || d == list.Length)
                    Progress(d, list.Length, $"自动扫描中… {d}/{list.Length}");
            }
            try
            {
                Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 24, CancellationToken = token }, ip =>
                {
                    bool alive = PingHost(ip, 800);
                    string source = "ICMP";
                    if (!alive && (TcpAlive(ip, 502, 200) || TcpAlive(ip, 80, 200) || TcpAlive(ip, 8080, 200)))
                    { alive = true; source = "TCP"; }
                    if (!alive) { Tick(); return; }
                    string mac = ResolveMac(ip, arp);
                    if (mac.Length == 0) Interlocked.Increment(ref noMac);
                    Interlocked.Increment(ref found);
                    Ui(() =>
                    {
                        var old = FindOrCreate(ip);
                        if (old is null) return;
                        if (mac.Length > 0) old.Mac = mac;
                        old.Probe = IpEntry.Append(old.Probe, source);
                        RefreshEntry(old);
                    });
                    Tick();
                });
            }
            catch (OperationCanceledException) { /* 用户点击停止扫描 */ }
            Ui(() =>
            {
                IpListStore.Save(_entries);
                string conclusion = token.IsCancellationRequested ? "已停止扫描" : $"发现 {found} 台设备（{noMac} 台未解析到 MAC）";
                SetStatus("自动扫描完成：" + conclusion);
                ProgressDone();
                MessageBox.Show(this, "扫描完成：" + conclusion + "。", "自动扫描IP",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetScan();
            });
        });
    }

    private void ResetScan()
    {
        _scanning = false;
        btnScan.Text = "自动扫描IP"; btnScan.BackColor = SystemColors.Control;
    }

    private void ManualIp()
    {
        using var dlg = new ManualIpForm(_lastManualIp);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _lastManualIp = dlg.Ip;
        var e = FindOrCreate(dlg.Ip);
        if (e is not null) { RefreshEntry(e); SetStatus($"已手动添加 IP：{dlg.Ip}"); Log($"手动输入 IP：{dlg.Ip}"); }
    }

    private void ToggleListen()
    {
        if (_listening) { StopListen(); return; }
        var nic = PickNic();
        if (nic is null) return;
        try
        {
            _capture = new Socket(AddressFamily.InterNetwork, SocketType.Raw, ProtocolType.IP);
            _capture.Bind(new IPEndPoint(nic.Address, 0));
            _capture.IOControl(IOControlCode.ReceiveAll, new byte[] { 1, 0, 0, 0 }, null);
        }
        catch (Exception ex)
        {
            _capture?.Dispose(); _capture = null;
            Log("被动监听初始化失败：" + ex.Message);
            SetStatus("被动监听不可用（需管理员权限/Npcap），已自动改用主动扫描");
            MessageBox.Show(this, "被动抓包不可用，程序已改用主动扫描发现邻居。\n原因：" + ex.Message,
                "监听网络邻居", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (!_scanning) ToggleScan();
            return;
        }
        grid.Rows.Clear(); _entries.Clear(); IpListStore.Save(_entries);
        _listening = true;
        lampListen.BackColor = Color.FromArgb(22, 163, 74);
        btnListen.Text = "停止监听"; btnListen.BackColor = Color.FromArgb(220, 53, 69);
        SetStatus($"正在被动监听 {nic.Address}（只抓包、不发包）");
        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        var capture = _capture;
        Task.Run(() =>
        {
            var buf = new byte[65535];
            while (!token.IsCancellationRequested)
            {
                int n;
                try { n = capture.Receive(buf); } catch { break; }
                if (n < 34) continue;
                byte proto = buf[9];
                string src = $"{buf[12]}.{buf[13]}.{buf[14]}.{buf[15]}";
                string tag = proto switch { 1 => "ICMP", 17 => "UDP", 6 => "TCP", _ => "" };
                if (tag.Length == 0) continue;
                string mac = $"{buf[26]:X2}-{buf[27]:X2}-{buf[28]:X2}-{buf[29]:X2}-{buf[30]:X2}-{buf[31]:X2}";
                Ui(() =>
                {
                    var e = FindOrCreate(src);
                    if (e is null) return;
                    if (e.Mac.Length == 0) e.Mac = mac;
                    e.Listen = IpEntry.Append(e.Listen, tag);
                    RefreshEntry(e);
                });
            }
        });
    }

    private void StopListen()
    {
        _listening = false;
        _cts?.Cancel();
        try { _capture?.Close(); } catch { /* ignore */ }
        _capture = null;
        lampListen.BackColor = Color.Gray;
        btnListen.Text = "监听网络邻居"; btnListen.BackColor = SystemColors.Control;
        SetStatus("已停止监听");
    }

    private static bool NpcapInstalled() =>
        File.Exists(@"C:\Windows\System32\npcap.dll") || File.Exists(@"C:\Windows\SysWOW64\npcap.dll")
        || Directory.Exists(@"C:\Program Files\Npcap") || Directory.Exists(@"C:\Program Files (x86)\Npcap");

    // ------------------------------------------------------------ 测试动作
    private void TogglePing()
    {
        if (_pinging) { _cts?.Cancel(); btnPing.Enabled = false; SetStatus("正在停止 PING 测试…"); return; }
        if (_entries.Count == 0) { SetStatus("结果列表里没有可测试的IP（请先获取IP或手动输入IP）"); return; }
        _cts = new CancellationTokenSource();
        _pinging = true;
        btnPing.Text = "停止测试"; btnPing.BackColor = Color.FromArgb(220, 53, 69); btnPing.ForeColor = Color.White;
        var token = _cts.Token;
        var snapshot = _entries.ToList();
        Progress(0, snapshot.Count, $"PING 测试中… 0/{snapshot.Count}");
        Task.Run(() =>
        {
            int ok = 0, done = 0;
            for (int i = 0; i < snapshot.Count; i += 24)
            {
                if (token.IsCancellationRequested) break;
                foreach (var e in snapshot.Skip(i).Take(24))
                {
                    if (token.IsCancellationRequested) break;
                    bool alive = PingHost(e.Ip, 800, out double ms);
                    if (alive) ok++;
                    int d = Interlocked.Increment(ref done);
                    Progress(d, snapshot.Count, $"PING 测试中… {d}/{snapshot.Count}");
                    Ui(() =>
                    {
                        e.Ping = alive ? $"测试成功（{ms:F2}ms）" : "离线";
                        RefreshEntry(e);
                    });
                }
            }
            Ui(() =>
            {
                _pinging = false;
                btnPing.Text = "PING测试"; btnPing.BackColor = SystemColors.Control; btnPing.ForeColor = Color.Black; btnPing.Enabled = true;
                ProgressDone();
                SetStatus(token.IsCancellationRequested ? "PING 测试已停止" : $"PING 测试完成：{ok}/{snapshot.Count} 在线");
                Log($"PING 测试：{ok}/{snapshot.Count} 在线");
                IpListStore.Save(_entries);
            });
        });
    }

    private void RetestRow(int rowIndex)
    {
        if (_pinging || rowIndex >= grid.Rows.Count) return;
        string ip = grid.Rows[rowIndex].Cells[0].Value?.ToString() ?? "";
        var e = _entries.FirstOrDefault(x => x.Ip == ip);
        if (e is null) return;
        bool alive = PingHost(ip, 800, out double ms);
        e.Ping = alive ? $"测试成功（{ms:F2}ms）" : "离线";
        RefreshEntry(e);
        IpListStore.Save(_entries);
        SetStatus($"复测 {ip}：{e.Ping}");
    }

    private static bool PingHost(string ip, int timeout) => PingHost(ip, timeout, out _);

    private static bool PingHost(string ip, int timeout, out double ms)
    {
        ms = 0;
        try
        {
            using var ping = new Ping();
            var reply = ping.Send(ip, timeout);
            ms = reply.RoundtripTime;
            return reply.Status == IPStatus.Success;
        }
        catch { return false; }
    }

    private void RunMdns()
    {
        if (_entries.Count == 0) { SetStatus("结果列表里没有可测试的IP"); return; }
        var list = _entries.ToList();
        btnMdns.Enabled = false;
        _mdnsCts = new CancellationTokenSource();
        var token = _mdnsCts.Token;
        Progress(0, list.Count, $"mDNS 测试中… 0/{list.Count}");
        Task.Run(() =>
        {
            int answered = 0, withInfo = 0, done = 0;
            foreach (var e in list)
            {
                if (token.IsCancellationRequested || !Alive) break;
                string name = "", txt = "";
                bool reply = MdnsReverse(e.Ip, out name, out txt);
                if (reply)
                {
                    answered++;
                    if (name.Length > 0) e.Host = name;
                    if (txt.Length > 0) { e.Info = IpEntry.Append(e.Info, txt); withInfo++; }
                    e.Probe = IpEntry.Append(e.Probe, "mDNS");
                    Ui(() => RefreshEntry(e));
                }
                int d = Interlocked.Increment(ref done);
                Progress(d, list.Count, $"mDNS 测试中… {d}/{list.Count}");
            }
            Ui(() =>
            {
                IpListStore.Save(_entries);
                btnMdns.Enabled = true;
                ProgressDone();
                SetStatus($"mDNS 测试：{answered}/{list.Count} 个 IP 有应答，{withInfo} 个带设备信息");
                Log($"mDNS 测试完成：{answered}/{list.Count}");
            });
        });
    }

    private static bool MdnsReverse(string ip, out string name, out string txt)
    {
        name = txt = "";
        try
        {
            string q = string.Join('.', ip.Split('.').Reverse()) + ".in-addr.arpa";
            var packet = new List<byte> { 0x12, 0x34, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0 };
            foreach (var label in q.Split('.')) { packet.Add((byte)label.Length); packet.AddRange(Encoding.ASCII.GetBytes(label)); }
            packet.AddRange([0, 0, 12, 0, 1]);
            using var udp = new UdpClient { Client = { ReceiveTimeout = 300 } };
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            var ep = new IPEndPoint(IPAddress.Parse("224.0.0.251"), 5353);
            udp.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership,
                new MulticastOption(IPAddress.Parse("224.0.0.251"), IPAddress.Any));
            udp.Send(packet.ToArray(), packet.Count, ep);
            bool answered = false;
            var deadline = DateTime.UtcNow.AddMilliseconds(900);
            while (DateTime.UtcNow < deadline)
            {
                byte[] resp;
                try { resp = udp.Receive(ref ep); } catch (SocketException) { continue; }
                if (!DnsQuestionMatches(resp, q)) continue;
                answered = true;
                ParseDns(resp, out string n, out string t);
                if (n.Length > 0) name = n;
                if (t.Length > 0) txt = t;
                if (name.Length > 0 || txt.Length > 0) break;
            }
            return answered;
        }
        catch { return false; }
    }

    private static bool DnsQuestionMatches(byte[] data, string question)
    {
        try { return ReadDnsName(data, 12).TrimEnd('.').Equals(question.TrimEnd('.'), StringComparison.OrdinalIgnoreCase); }
        catch { return false; }
    }

    private static void ParseDns(byte[] data, out string name, out string txt)
    {
        name = txt = "";
        try
        {
            int p = 12;
            int qd = (data[4] << 8) | data[5], an = (data[6] << 8) | data[7];
            for (int i = 0; i < qd; i++) p = SkipDnsName(data, p) + 4;
            for (int i = 0; i < an; i++)
            {
                p = SkipDnsName(data, p);
                if (p + 10 > data.Length) break;
                ushort type = (ushort)((data[p] << 8) | data[p + 1]);
                int len = (data[p + 8] << 8) | data[p + 9];
                p += 10;
                if (type == 12 && p < data.Length) name = ReadDnsName(data, p);
                else if (type == 16 && p < data.Length) txt = Encoding.UTF8.GetString(data, p + 1, Math.Max(0, Math.Min(len - 1, data.Length - p - 1)));
                p += len;
            }
        }
        catch { /* ignore */ }
    }

    private static int SkipDnsName(byte[] d, int p)
    {
        while (p < d.Length && d[p] != 0) { int n = d[p]; p += (n & 0xC0) == 0xC0 ? 2 : n + 1; }
        return Math.Min(p + 1, d.Length);
    }

    private static string ReadDnsName(byte[] d, int p)
    {
        var sb = new StringBuilder();
        while (p < d.Length && d[p] != 0)
        {
            int n = d[p++];
            if ((n & 0xC0) == 0xC0) break;
            sb.Append(Encoding.ASCII.GetString(d, p, n)).Append('.');
            p += n;
        }
        return sb.ToString().TrimEnd('.');
    }

    private void RunNeighborProbe()
    {
        if (_entries.Count == 0) { SetStatus("结果列表里没有可测试的IP"); return; }
        btnNeighbor.Enabled = false;
        SetStatus("正在探测网络邻居（只读探测）…");
        var list = _entries.ToList();
        _neighborCts = new CancellationTokenSource();
        var token = _neighborCts.Token;
        Progress(0, list.Count * ProbeEngine.TotalItems, "正在探测网络邻居…");
        Task.Run(() =>
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (token.IsCancellationRequested || !Alive) break;
                var e = list[i];
                try
                {
                    int index = i;
                    var results = ProbeEngine.RunAll(e.Ip, 350, default,
                        step => Progress(index * ProbeEngine.TotalItems + step,
                            list.Count * ProbeEngine.TotalItems, $"正在探测 {e.Ip}…（{step}/{ProbeEngine.TotalItems}）"));
                    foreach (var r in results.Where(x => x.Supported))
                    {
                        if (r.Name.StartsWith("Modbus TCP")) e.Probe = IpEntry.Append(e.Probe, $"MODBUS TCP({r.Port})");
                        else if (r.Name.StartsWith("Modbus UDP")) e.Probe = IpEntry.Append(e.Probe, $"MODBUS UDP({r.Port})");
                        else e.Probe = IpEntry.Append(e.Probe, r.Protocol.ToUpperInvariant());
                        if (r.Port.HasValue)
                        {
                            string key = r.Protocol;
                            if (!_supportedPorts.TryGetValue(key, out var ports)) _supportedPorts[key] = ports = [];
                            if (!ports.Contains(r.Port.Value)) ports.Add(r.Port.Value);
                        }
                    }
                    Ui(() => RefreshEntry(e));
                }
                catch { /* 单台失败不影响其它 */ }
            }
            Ui(() =>
            {
                IpListStore.Save(_entries);
                btnNeighbor.Enabled = true;
                ProgressDone();
                SetStatus(token.IsCancellationRequested ? "探测网络邻居已停止" : "探测网络邻居完成，仅列出支持的协议");
                UpdateMenuState();
            });
        });
    }

    private void RunComprehensive()
    {
        if (_entries.Count == 0) { MessageBox.Show(this, "IP列表为空，请先获取IP。", "综合测试", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var row = CurrentRow();
        if (row is null) { MessageBox.Show(this, "请先在「IP列表」中选中一条数据。", "综合测试", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        string ip = row.Cells[0].Value?.ToString() ?? "";
        if (!IPAddress.TryParse(ip, out var addr) || addr.AddressFamily != AddressFamily.InterNetwork)
        { MessageBox.Show(this, "请选择正确的 IPv4 地址。", "综合测试", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        _comprehensiveIp = ip;
        _comprehensiveHost = row.Cells[2].Value?.ToString() ?? "";
        _comprehensiveMac = row.Cells[1].Value?.ToString() ?? "";
        btnComprehensive.Enabled = false; btnComprehensive.Text = "测试中…";
        btnComprehensive.BackColor = Color.FromArgb(220, 53, 69); btnComprehensive.ForeColor = Color.White;
        _comprehensiveCts = new CancellationTokenSource();
        var token = _comprehensiveCts.Token;
        SetStatus($"综合测试中… {ip}（20 项协议探测）");
        Progress(0, ProbeEngine.TotalItems, $"综合测试中… 0/{ProbeEngine.TotalItems}");
        Task.Run(() =>
        {
            try
            {
                var results = ProbeEngine.RunAll(ip, 700, token,
                    step => Progress(step, ProbeEngine.TotalItems, $"综合测试中… {step}/{ProbeEngine.TotalItems}"));
                Ui(() =>
                {
                    ShowComprehensive(ip, results);
                    btnComprehensive.Enabled = true; btnComprehensive.Text = "综合测试";
                    btnComprehensive.BackColor = SystemColors.Control; btnComprehensive.ForeColor = Color.Black;
                    ProgressDone();
                    SetStatus($"综合测试完成：支持 {results.Count(r => r.Supported)}/{ProbeEngine.TotalItems} 项");
                    Log($"综合测试 {ip}：支持 {results.Count(r => r.Supported)}/20 项");
                });
            }
            catch (OperationCanceledException)
            {
                Ui(() =>
                {
                    btnComprehensive.Enabled = true; btnComprehensive.Text = "综合测试";
                    btnComprehensive.BackColor = SystemColors.Control; btnComprehensive.ForeColor = Color.Black;
                    ProgressDone();
                    SetStatus("综合测试已停止");
                });
            }
        });
    }

    private void ShowComprehensive(string ip, List<ProbeResult> results)
    {
        _comprehensive.Clear(); _comprehensive.AddRange(results);
        _supportedPorts.Clear();
        foreach (var r in results.Where(x => x.Supported && x.Port.HasValue))
        {
            string key = r.Protocol;
            if (!_supportedPorts.TryGetValue(key, out var ports)) _supportedPorts[key] = ports = [];
            ports.Add(r.Port!.Value);
        }
        tabs.SelectedIndex = 1;
        info.Text = $"主机名/位号：{_comprehensiveHost}     IP地址：{ip}     MAC：{_comprehensiveMac}";
        var supported = results.Where(r => r.Supported).Select(r => r.Title).ToList();
        summary.Text = $"综合测试完成：支持 {supported.Count}/{ProbeEngine.TotalItems} 项（耗时 {results.Sum(r => r.Ms):F0} ms）\n" +
                        "支持协议：" + (supported.Count == 0 ? "无" : string.Join("；", supported) + "；");
        resultGrid.Rows.Clear();
        foreach (var r in results)
        {
            int n = resultGrid.Rows.Add(r.Title, r.Sent, r.Received, r.Display, r.Status);
            resultGrid.Rows[n].Cells[3].Style.ForeColor = r.Skipped ? Color.DarkOrange
                : r.Supported ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
        }
        UpdateMenuState();
    }

    private void UpdateMenuState()
    {
        for (int i = 0; i < ProbeNames.Length; i++)
        {
            string key = ProbeNames[i] == "Ethernet-IP" ? "EtherNet-IP" : ProbeNames[i];
            menu.Items[i].Enabled = _supportedPorts.ContainsKey(key);
        }
    }

    private int PickPort(string ip, string protocol)
    {
        if (!_supportedPorts.TryGetValue(protocol, out var ports) || ports.Count == 0) return -1;
        if (ports.Count == 1) return ports[0];
        using var dlg = new PortSelectForm(ports);
        return dlg.ShowDialog(this) == DialogResult.OK ? dlg.Port : -1;
    }

    private void ClearResults()
    {
        grid.Rows.Clear(); _entries.Clear();
        resultGrid.Rows.Clear(); _comprehensive.Clear();
        info.Text = summary.Text = "";
        IpListStore.Save(_entries);
        SetStatus("结果已清空");
    }

    private void SaveResult()
    {
        if (_comprehensive.Count == 0)
        { MessageBox.Show(this, "请先进行综合测试，再保存结果。", "保存结果", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        using var dlg = new SaveFileDialog { Filter = "PDF 文件|*.pdf", FileName = "KLReader_仪表接入测试报告.pdf" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var pages = new List<Bitmap>();
        var supported = _comprehensive.Where(r => r.Supported).ToList();
        int perPage = 5;
        for (int p = 0; p < Math.Max(1, (supported.Count + perPage - 1) / perPage); p++)
        {
            var page = PdfReport.NewPage(false);
            PdfReport.DrawHeader(page, "KLReader 仪表接入测试报告", $"测试时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            int y = 110;
            if (p == 0)
            {
                PdfReport.DrawLines(page, ref y,
                [
                    $"主机名/位号：{_comprehensiveHost}",
                    $"IP地址：{_comprehensiveIp}",
                    $"MAC：{_comprehensiveMac}",
                    $"综合测试完成：支持 {supported.Count}/{ProbeEngine.TotalItems} 项",
                    "支持协议：" + string.Join("；", supported.Select(r => r.Title)) + "；"
                ]);
                y += 8;
            }
            PdfReport.DrawTable(page, ref y, ["协议/端口", "发送报文内容", "响应报文内容", "测试结果"],
                supported.Skip(p * perPage).Take(perPage).Select(r =>
                    new[] { r.Title, Short(r.Sent), Short(r.Received), r.Display }), [110, 220, 220, 70]);
            pages.Add(page);
        }
        for (int i = 0; i < pages.Count; i++) PdfReport.AddPageNumber(pages[i], i + 1, pages.Count);
        PdfReport.Save(dlg.FileName, pages);
        foreach (var page in pages) page.Dispose();
        SetStatus($"报告已保存：{dlg.FileName}");
        Log($"导出接入测试报告：{dlg.FileName}");
    }

    private static string Short(string s)
    {
        s = s.Replace('\n', ' ');
        return s.Length > 220 ? s[..220] + "…" : s;
    }

    // ------------------------------------------------------------ 网卡与工具
    private static List<NicInfo> AvailableNics() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
        .Select(n => new NicInfo
        {
            Nic = n,
            Address = n.GetIPProperties().UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)?.Address ?? IPAddress.Any,
            Mask = n.GetIPProperties().UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)?.IPv4Mask ?? IPAddress.Any
        }).Where(x => x.Address != IPAddress.Any && x.Address.GetAddressBytes().Length == 4).ToList();

    private NicInfo? PickNic()
    {
        var nics = AvailableNics();
        if (nics.Count == 0) { MessageBox.Show(this, "未找到已连接的有线/无线网卡。", "选择网卡", MessageBoxButtons.OK, MessageBoxIcon.Warning); return null; }
        if (nics.Count == 1) return nics[0];
        using var dlg = new NicSelectForm(nics);
        return dlg.ShowDialog(this) == DialogResult.OK ? dlg.Selected : null;
    }

    private static string SubnetOf(NicInfo nic)
    {
        uint ip = ToUint(nic.Address), mask = ToUint(nic.Mask);
        if (mask == 0) mask = 0xFFFFFF00;
        uint net = ip & mask;
        uint first = net + 1, last = net | ~mask;
        if (last == 0xFFFFFFFF || last - net > 65535) last = net + 254;
        return $"{UintIp(first)}~{UintIp(last)}";
    }

    private static bool IsLocalSubnet(string ip, NicInfo nic)
    {
        uint a = ToUint(IPAddress.Parse(ip)) & ToUint(nic.Mask);
        return a == (ToUint(nic.Address) & ToUint(nic.Mask));
    }

    private static uint ToUint(IPAddress ip)
    {
        var b = ip.GetAddressBytes();
        if (b.Length != 4) return 0;
        return (uint)((b[0] << 24) | (b[1] << 16) | (b[2] << 8) | b[3]);
    }

    private static IPAddress FromUint(uint v) => new([(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v]);
    private static string UintIp(uint v) => FromUint(v).ToString();

    [System.Runtime.InteropServices.DllImport("iphlpapi.dll", ExactSpelling = true)]
    private static extern int SendARP(uint destIp, uint srcIp, byte[] macAddr, ref int macAddrLen);

    private static string ResolveMac(string ip, Dictionary<string, string> arp)
    {
        try
        {
            byte[] mac = new byte[6];
            int len = mac.Length;
            if (SendARP(ToUint(IPAddress.Parse(ip)), 0, mac, ref len) == 0 && len >= 6)
                return string.Join('-', mac.Take(6).Select(b => b.ToString("X2")));
        }
        catch { /* 跨网段 ARP 不可达时回退到本地 ARP 表 */ }
        return arp.GetValueOrDefault(ip, "");
    }

    private static bool TcpAlive(string ip, int port, int timeout)
    {
        try
        {
            using var cts = new CancellationTokenSource(timeout);
            using var tcp = new TcpClient();
            tcp.ConnectAsync(ip, port, cts.Token).GetAwaiter().GetResult();
            return tcp.Connected;
        }
        catch { return false; }
    }

    private static Dictionary<string, string> ReadArp()
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var p = Process.Start(new ProcessStartInfo("arp", "-a") { RedirectStandardOutput = true,
                UseShellExecute = false, CreateNoWindow = true })!;
            string text = p.StandardOutput.ReadToEnd();
            p.WaitForExit(2000);
            foreach (var line in text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = line.Trim().Split([' '], StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && IPAddress.TryParse(parts[0], out _) &&
                    (parts[1].Contains('-') || parts[1].Contains(':')))
                    result[parts[0]] = parts[1].Replace(':', '-').ToUpperInvariant();
            }
        }
        catch { /* ignore */ }
        return result;
    }
}

/// <summary>候选网卡。</summary>
public sealed class NicInfo
{
    public NetworkInterface Nic { get; set; } = null!;
    public IPAddress Address { get; set; } = IPAddress.Any;
    public IPAddress Mask { get; set; } = IPAddress.Any;
    public override string ToString() => Nic.Name;
}
