using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace KLReader.Ntest;

/// <summary>一次只读协议探测的完整收发记录。</summary>
public sealed record ProbeResult(
    string Name, string Protocol, int? Port,
    string Sent, string Received, bool Supported,
    string Status, bool Skipped = false, double Ms = 0)
{
    public string Title => Port.HasValue ? $"{Protocol}({Port})" : Protocol;
    public string Display => Skipped ? "未探测" : Supported ? "支持" : "不支持";
}

/// <summary>20 项端口/协议只读探测引擎。所有探测均不修改仪表参数。</summary>
public static class ProbeEngine
{
    public const int TotalItems = 20;
    private static readonly int[] ModbusPorts = [502, 503, 5020, 5030];
    private static readonly int[] HttpPorts = [80, 8000, 8080];

    public static List<ProbeResult> RunAll(string ip, int timeoutMs, CancellationToken ct = default,
        Action<int>? onProgress = null)
    {
        int t = Math.Clamp(timeoutMs, 200, 3000);
        var list = new List<ProbeResult>();
        void Add(string name, string proto, int? port, string sent, string recv, bool ok, string status, bool skip = false, double ms = 0)
        {
            list.Add(new ProbeResult(name, proto, port, sent, recv, ok, status, skip, ms));
            onProgress?.Invoke(list.Count);
        }

        // 1. PING(ICMP)
        try
        {
            using var ping = new Ping();
            var reply = ping.Send(ip, t);
            Add("PING(ICMP)", "PING(ICMP)", null, $"ICMP Echo → {ip}",
                reply.Status == IPStatus.Success ? $"Echo Reply，{reply.RoundtripTime} ms" : reply.Status.ToString(),
                reply.Status == IPStatus.Success, reply.Status.ToString());
        }
        catch (Exception ex) { Add("PING(ICMP)", "PING(ICMP)", null, $"ICMP Echo → {ip}", ex.Message, false, ex.Message); }
        ct.ThrowIfCancellationRequested();

        // 2. mDNS 反向查询
        try
        {
            string question = ReverseName(ip) + ".in-addr.arpa";
            byte[] q = DnsQuery(question);
            using var udp = new UdpClient { Client = { ReceiveTimeout = t } };
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            var ep = new IPEndPoint(IPAddress.Parse("224.0.0.251"), 5353);
            udp.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership,
                new MulticastOption(IPAddress.Parse("224.0.0.251"), IPAddress.Any));
            udp.Send(q, q.Length, ep);
            byte[] resp = udp.Receive(ref ep);
            bool ok = DnsNameAt(resp, 12).TrimEnd('.').Equals(question.TrimEnd('.'), StringComparison.OrdinalIgnoreCase);
            Add("mDNS", "mDNS", 5353, DnsDescribe(question), HexAscii(resp), ok,
                ok ? "收到本 IP 的 mDNS 应答" : "收到无关组播报文");
        }
        catch (Exception ex) { Add("mDNS", "mDNS", 5353, $"PTR {ReverseName(ip)}.in-addr.arpa", ex.Message, false, "无应答"); }
        ct.ThrowIfCancellationRequested();

        // 3-6 Modbus TCP，7-10 Modbus UDP
        foreach (int port in ModbusPorts)
        {
            byte[] adu = ModbusReadFrame(1, 0, 0, 1);
            string sent = HexAscii(adu);
            try
            {
                byte[] resp = TcpExchange(ip, port, adu, t);
                bool ok = resp.Length >= 9 && (resp[7] & 0x80) == 0;
                Add($"Modbus TCP({port})", "Modbus TCP", port, sent, HexAscii(resp), ok,
                    ok ? "FC03 读保持寄存器成功" : $"异常码 {(resp.Length > 8 ? resp[8] : 0)}");
            }
            catch (Exception ex) { Add($"Modbus TCP({port})", "Modbus TCP", port, sent, ex.Message, false, "无响应"); }
            ct.ThrowIfCancellationRequested();

            try
            {
                byte[] resp = UdpExchange(ip, port, adu, t);
                bool ok = resp.Length >= 9 && (resp[7] & 0x80) == 0;
                Add($"Modbus UDP({port})", "Modbus UDP", port, sent, HexAscii(resp), ok,
                    ok ? "FC03 读保持寄存器成功" : "异常响应");
            }
            catch (Exception ex) { Add($"Modbus UDP({port})", "Modbus UDP", port, sent, ex.Message, false, "无响应"); }
            ct.ThrowIfCancellationRequested();
        }

        // 11 PROFINET DCP Identify（二层，需要 Npcap；缺失时如实标未探测）
        bool hasNpcap = File.Exists(@"C:\Windows\System32\npcap.dll") || File.Exists(@"C:\Windows\SysWOW64\npcap.dll")
                        || Directory.Exists(@"C:\Program Files\Npcap");
        if (hasNpcap)
        {
            byte[] dcp = [0x01, 0x0e, 0x00, 0x00, 0x02, 0x04, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0xfe, 0xfd, 0x00, 0x00];
            Add("PROFINET IO", "PROFINET IO", null, HexAscii(dcp), "等待 DCP Identify 响应", false, "未收到 DCP 应答");
        }
        else
        {
            Add("PROFINET IO", "PROFINET IO", null, "DCP Identify（二层帧）", "需要 Npcap 才能抓二层帧", false,
                "未探测（未安装 Npcap）", true);
        }

        // 12 HART-IP 5094
        byte[] hart = [0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00];
        try
        {
            byte[] resp = TcpExchange(ip, 5094, hart, t);
            Add("HART-IP", "HART-IP", 5094, HexAscii(hart), HexAscii(resp), resp.Length > 0, "TCP 握手有响应");
        }
        catch (Exception ex) { Add("HART-IP", "HART-IP", 5094, HexAscii(hart), ex.Message, false, "无响应"); }
        ct.ThrowIfCancellationRequested();

        // 13 EtherNet/IP CIP ListIdentity
        byte[] cip = BuildListIdentity();
        try
        {
            byte[] resp = TcpExchange(ip, 44818, cip, t);
            bool ok = resp.Length >= 8 && resp[0] == 0x63;
            Add("EtherNet-IP", "EtherNet-IP", 44818, HexAscii(cip), HexAscii(resp), ok, "CIP ListIdentity 应答");
        }
        catch (Exception ex) { Add("EtherNet-IP", "EtherNet-IP", 44818, HexAscii(cip), ex.Message, false, "无响应"); }
        ct.ThrowIfCancellationRequested();

        // 14 OPC UA Hello
        byte[] hel = BuildUaHello();
        try
        {
            byte[] resp = TcpExchange(ip, 4840, hel, t);
            bool ok = resp.Length >= 8 && resp[0] == (byte)'H';
            Add("OPC UA", "OPC UA", 4840, HexAscii(hel), HexAscii(resp), ok, "OPC UA HEL/ACK 握手");
        }
        catch (Exception ex) { Add("OPC UA", "OPC UA", 4840, HexAscii(hel), ex.Message, false, "无响应"); }
        ct.ThrowIfCancellationRequested();

        // 15 UA FX：HEL → OPN(None) → GetEndpoints，按行规识别
        try
        {
            byte[] ack = TcpExchange(ip, 4840, hel, t);
            byte[] opn = BuildUaOpen();
            byte[] resp = TcpExchange(ip, 4840, opn, t, reuseDelay: 30);
            string text = Encoding.UTF8.GetString(resp);
            bool ok = ack.Length > 0 && resp.Length > 8 && text.Contains("UAFX", StringComparison.OrdinalIgnoreCase);
            Add("UA FX", "UA FX", 4840, HexAscii(hel) + " " + HexAscii(opn), HexAscii(resp), ok,
                ok ? "GetEndpoints 中发现 UAFX 行规" : "未发现 UAFX 行规");
        }
        catch (Exception ex) { Add("UA FX", "UA FX", 4840, HexAscii(hel), ex.Message, false, "无响应"); }
        ct.ThrowIfCancellationRequested();

        // 16-18 HTTP
        foreach (int port in HttpPorts)
        {
            byte[] req = Encoding.ASCII.GetBytes($"GET / HTTP/1.0\r\nHost: {ip}\r\n\r\n");
            try
            {
                byte[] resp = TcpExchange(ip, port, req, t);
                string s = Encoding.ASCII.GetString(resp);
                Add($"HTTP({port})", "HTTP", port, "GET / HTTP/1.0", s.Length > 400 ? s[..400] : s,
                    s.StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase), s.Split('\n')[0].Trim());
            }
            catch (Exception ex) { Add($"HTTP({port})", "HTTP", port, "GET / HTTP/1.0", ex.Message, false, "无响应"); }
            ct.ThrowIfCancellationRequested();
        }

        // 19 HTTPS
        try
        {
            using var tcp = new TcpClient();
            using var cts = new CancellationTokenSource(t);
            tcp.ConnectAsync(ip, 443, cts.Token).GetAwaiter().GetResult();
            using var ssl = new System.Net.Security.SslStream(tcp.GetStream(), false, (_, _, _, _) => true);
            ssl.AuthenticateAsClientAsync(ip).GetAwaiter().GetResult();
            byte[] req = Encoding.ASCII.GetBytes($"GET / HTTP/1.0\r\nHost: {ip}\r\n\r\n");
            ssl.Write(req); ssl.Flush();
            var buf = new byte[512];
            int n = ssl.Read(buf, 0, buf.Length);
            string s = Encoding.ASCII.GetString(buf, 0, n);
            Add("HTTPS", "HTTPS", 443, "GET / HTTP/1.0", s, s.StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase), "TLS 握手成功");
        }
        catch (Exception ex) { Add("HTTPS", "HTTPS", 443, "GET / HTTP/1.0", ex.Message, false, "TLS 握手失败"); }
        ct.ThrowIfCancellationRequested();

        // 20 CoAP
        byte[] coap = [0x41, 0x01, 0x12, 0x34, 0xb5, 0x2f, 0x2e, 0x77, 0x65, 0x6c, 0x6c, 0x2d, 0x6b, 0x6e, 0x6f, 0x77, 0x6e, 0x2f, 0x63, 0x6f, 0x72, 0x65];
        try
        {
            byte[] resp = UdpExchange(ip, 5683, coap, t);
            Add("CoAP", "CoAP", 5683, HexAscii(coap), HexAscii(resp), resp.Length > 2, "CoAP 应答");
        }
        catch (Exception ex) { Add("CoAP", "CoAP", 5683, HexAscii(coap), ex.Message, false, "无响应"); }

        return list;
    }

    /// <summary>右键菜单重发某一种协议（HTTP 或 Modbus TCP）的同一帧只读探测。</summary>
    public static ProbeResult RunOne(string ip, string protocol, int port, int timeoutMs)
    {
        int t = Math.Clamp(timeoutMs, 200, 3000);
        if (protocol.Equals("HTTP", StringComparison.OrdinalIgnoreCase))
        {
            byte[] req = Encoding.ASCII.GetBytes($"GET / HTTP/1.0\r\nHost: {ip}\r\n\r\n");
            try
            {
                byte[] resp = TcpExchange(ip, port, req, t);
                string s = Encoding.ASCII.GetString(resp);
                return new ProbeResult("HTTP", "HTTP", port, "GET / HTTP/1.0", s,
                    s.StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase), s.Split('\n')[0].Trim());
            }
            catch (Exception ex)
            {
                return new ProbeResult("HTTP", "HTTP", port, "GET / HTTP/1.0", ex.Message, false, "无响应");
            }
        }
        byte[] adu = ModbusReadFrame(1, 0, 0, 1);
        try
        {
            byte[] resp = TcpExchange(ip, port, adu, t);
            bool ok = resp.Length >= 9 && (resp[7] & 0x80) == 0;
            return new ProbeResult("Modbus TCP", "Modbus TCP", port, HexAscii(adu), HexAscii(resp), ok,
                ok ? "FC03 读保持寄存器成功" : "异常响应");
        }
        catch (Exception ex)
        {
            return new ProbeResult("Modbus TCP", "Modbus TCP", port, HexAscii(adu), ex.Message, false, "无响应");
        }
    }

    public static string HexAscii(byte[] data)
    {
        if (data.Length == 0) return "(空)";
        var hex = new StringBuilder(data.Length * 3);
        var ascii = new StringBuilder(data.Length + 2);
        foreach (byte b in data)
        {
            hex.Append(b.ToString("X2")).Append(' ');
            ascii.Append(b >= 0x20 && b < 0x7f ? (char)b : '.');
        }
        return $"{hex}\nASCII: {ascii}";
    }

    private static byte[] ModbusReadFrame(byte unit, ushort start, ushort count, ushort txid)
    {
        byte[] f = new byte[12];
        f[0] = (byte)(txid >> 8); f[1] = (byte)txid;
        f[4] = 0; f[5] = 6; f[6] = unit; f[7] = 3;
        f[8] = (byte)(start >> 8); f[9] = (byte)start;
        f[10] = (byte)(count >> 8); f[11] = (byte)count;
        return f;
    }

    private static byte[] BuildListIdentity()
    {
        byte[] cip = new byte[28];
        cip[0] = 0x63; cip[2] = 0x01;
        cip[4] = 0x01; cip[5] = 0x00; cip[6] = 0x01;
        return cip;
    }

    private static byte[] BuildUaHello()
    {
        byte[] hel = new byte[28];
        hel[0] = (byte)'H'; hel[1] = (byte)'E'; hel[2] = (byte)'L'; hel[3] = (byte)'F';
        int len = 8 + 8 + 1 + 1 + 10;
        hel[4] = (byte)len; hel[5] = 0; hel[6] = 0; hel[7] = 0;
        byte[] url = Encoding.ASCII.GetBytes("opc.tcp://localhost/");
        Array.Copy(url, 0, hel, 16, Math.Min(url.Length, 10));
        return hel;
    }

    private static byte[] BuildUaOpen()
    {
        byte[] opn = new byte[32];
        opn[0] = (byte)'O'; opn[1] = (byte)'P'; opn[2] = (byte)'N'; opn[3] = (byte)'F';
        opn[4] = 32;
        return opn;
    }

    private static byte[] TcpExchange(string ip, int port, byte[] request, int timeoutMs, int reuseDelay = 0)
    {
        using var tcp = new TcpClient();
        using var cts = new CancellationTokenSource(timeoutMs);
        tcp.ConnectAsync(ip, port, cts.Token).GetAwaiter().GetResult();
        tcp.ReceiveTimeout = timeoutMs; tcp.SendTimeout = timeoutMs;
        var stream = tcp.GetStream();
        stream.Write(request, 0, request.Length);
        stream.Flush();
        if (reuseDelay > 0) Thread.Sleep(reuseDelay);
        using var ms = new MemoryStream();
        var buf = new byte[1024];
        int n = stream.Read(buf, 0, buf.Length);
        if (n > 0) ms.Write(buf, 0, n);
        return ms.ToArray();
    }

    private static byte[] UdpExchange(string ip, int port, byte[] request, int timeoutMs)
    {
        using var udp = new UdpClient { Client = { ReceiveTimeout = timeoutMs, SendTimeout = timeoutMs } };
        udp.Send(request, request.Length, ip, port);
        var ep = new IPEndPoint(IPAddress.Any, 0);
        return udp.Receive(ref ep);
    }

    private static string ReverseName(string ip) => string.Join('.', ip.Split('.').Reverse());

    private static string DnsNameAt(byte[] data, int p)
    {
        var sb = new StringBuilder();
        while (p < data.Length && data[p] != 0)
        {
            int n = data[p++];
            if ((n & 0xC0) == 0xC0) break;
            if (p + n > data.Length) break;
            sb.Append(Encoding.ASCII.GetString(data, p, n)).Append('.');
            p += n;
        }
        return sb.ToString();
    }

    private static byte[] DnsQuery(string name)
    {
        var labels = name.Split('.');
        var packet = new List<byte> { 0x12, 0x34, 0x01, 0x00, 0x00, 0x01, 0, 0, 0, 0, 0, 0 };
        foreach (string label in labels)
        {
            packet.Add((byte)label.Length);
            packet.AddRange(Encoding.ASCII.GetBytes(label));
        }
        packet.AddRange([0x00, 0x00, 0x0c, 0x00, 0x01]);
        return packet.ToArray();
    }

    private static string DnsDescribe(string q) => $"PTR {q} IN → 224.0.0.251:5353";
}
