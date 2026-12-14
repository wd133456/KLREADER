using System.Buffers.Binary;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

namespace KLReader;

/// <summary>一次原始报文的收发记录（ADU 完整帧 + 耗时）。</summary>
public sealed record FrameTrace(string Direction, byte[] Adu, double ElapsedMs);

/// <summary>Modbus 异常响应（功能码最高位置 1）。</summary>
public sealed class ModbusException : Exception
{
    public byte FunctionCode { get; }
    public byte ExceptionCode { get; }

    public ModbusException(byte fc, byte code)
        : base($"功能码 {fc} 异常，异常码 {code}：{Describe(code)}")
    {
        FunctionCode = fc;
        ExceptionCode = code;
    }

    private static string Describe(byte code) => code switch
    {
        1 => "非法功能码（该从站不支持此功能码）",
        2 => "非法数据地址（地址越界，或读取长度与该属性定义长度不一致）",
        3 => "非法数据值（数量或取值不合法）",
        4 => "从站设备故障",
        5 => "已确认，但处理需要较长时间",
        6 => "从站忙",
        8 => "存储奇偶校验错误",
        10 => "网关路径不可用",
        11 => "网关目标设备无响应",
        _ => "未知异常"
    };
}

/// <summary>
/// 最小实现的 Modbus TCP 主站（纯 Socket，无第三方依赖）。
/// 针对 KL 仪表的关键约束：读取长度必须精确等于该属性定义的长度，
/// 否则从站返回异常码 2。因此调用方必须按寄存器地图里的长度逐条读取。
/// </summary>
public sealed class ModbusTcpClient : IDisposable
{
    private TcpClient? _tcp;
    private NetworkStream? _stream;
    private ushort _transactionId;
    /// <summary>单次请求超时（毫秒），连接后仍可调整。</summary>
    public int TimeoutMs { get; set; } = 3000;

    public bool IsConnected => _tcp is { Connected: true } && _stream is not null;
    public string Host { get; private set; } = "";
    public int Port { get; private set; }
    public byte UnitId { get; set; } = 1;

    /// <summary>每收发一帧原始报文触发一次（「工具 → 原始报文调试」用来回收报文）。</summary>
    public event Action<FrameTrace>? FrameTraced;

    public async Task ConnectAsync(string host, int port, int timeoutMs = 3000,
                                   CancellationToken ct = default)
    {
        Disconnect();
        TimeoutMs = timeoutMs;
        Host = host;
        Port = port;

        var tcp = new TcpClient { NoDelay = true };
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(timeoutMs);
            await tcp.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);

            tcp.ReceiveTimeout = timeoutMs;
            tcp.SendTimeout = timeoutMs;

            _tcp = tcp;
            _stream = tcp.GetStream();
            _transactionId = 0;
        }
        catch
        {
            tcp.Dispose();
            throw;
        }
    }

    public void Disconnect()
    {
        try { _stream?.Dispose(); } catch { /* ignore */ }
        try { _tcp?.Dispose(); } catch { /* ignore */ }
        _stream = null;
        _tcp = null;
    }

    public void Dispose() => Disconnect();

    /// <summary>读保持寄存器（4x，功能码 03）。start 为 0 基偏移。</summary>
    public Task<ushort[]> ReadHoldingAsync(ushort start, ushort count, CancellationToken ct = default)
        => ReadAsync(0x03, start, count, ct);

    /// <summary>读输入寄存器（3x，功能码 04）。start 为 0 基偏移。</summary>
    public Task<ushort[]> ReadInputAsync(ushort start, ushort count, CancellationToken ct = default)
        => ReadAsync(0x04, start, count, ct);

    public async Task<ushort[]> ReadAsync(byte functionCode, ushort start, ushort count,
                                          CancellationToken ct = default)
    {
        if (count is < 1 or > 125)
            throw new ArgumentOutOfRangeException(nameof(count), "单次读取寄存器数必须在 1~125 之间。");

        var pdu = new byte[5];
        pdu[0] = functionCode;
        pdu[1] = (byte)(start >> 8);
        pdu[2] = (byte)(start & 0xFF);
        pdu[3] = (byte)(count >> 8);
        pdu[4] = (byte)(count & 0xFF);

        byte[] body = await TransactAsync(pdu, ct).ConfigureAwait(false);
        ThrowIfException(body);

        int byteCount = body[1];
        if (byteCount < count * 2)
            throw new IOException($"返回数据不足：期望 {count * 2} 字节，实际 {byteCount} 字节。");

        var result = new ushort[count];
        for (int i = 0; i < count; i++)
            result[i] = (ushort)((body[2 + i * 2] << 8) | body[3 + i * 2]);
        return result;
    }

    /// <summary>写单个保持寄存器（功能码 06）。offset 为 0 基偏移。</summary>
    public async Task WriteSingleAsync(ushort offset, ushort value, CancellationToken ct = default)
    {
        var pdu = new byte[5];
        pdu[0] = 0x06;
        pdu[1] = (byte)(offset >> 8);
        pdu[2] = (byte)(offset & 0xFF);
        pdu[3] = (byte)(value >> 8);
        pdu[4] = (byte)(value & 0xFF);

        byte[] body = await TransactAsync(pdu, ct).ConfigureAwait(false);
        ThrowIfException(body);

        // 正常响应原样回显「地址 + 值」，回显不一致说明链路/设备有问题
        if (body.Length >= 5)
        {
            ushort echoAddr = (ushort)((body[1] << 8) | body[2]);
            ushort echoValue = (ushort)((body[3] << 8) | body[4]);
            if (echoAddr != offset || echoValue != value)
                throw new IOException(
                    $"写单寄存器回显不一致：写入 {offset}/{value}，回显 {echoAddr}/{echoValue}");
        }
    }

    /// <summary>写多个保持寄存器（功能码 16 / 0x10）。offset 为 0 基偏移。</summary>
    public async Task WriteMultipleAsync(ushort offset, ushort[] values, CancellationToken ct = default)
    {
        if (values.Length is < 1 or > 123)
            throw new ArgumentOutOfRangeException(nameof(values), "单次写入寄存器数必须在 1~123 之间。");

        var pdu = new byte[6 + values.Length * 2];
        pdu[0] = 0x10;
        pdu[1] = (byte)(offset >> 8);
        pdu[2] = (byte)(offset & 0xFF);
        pdu[3] = (byte)(values.Length >> 8);
        pdu[4] = (byte)(values.Length & 0xFF);
        pdu[5] = (byte)(values.Length * 2);
        for (int i = 0; i < values.Length; i++)
        {
            pdu[6 + i * 2] = (byte)(values[i] >> 8);
            pdu[7 + i * 2] = (byte)(values[i] & 0xFF);
        }

        byte[] body = await TransactAsync(pdu, ct).ConfigureAwait(false);
        ThrowIfException(body);

        if (body.Length >= 5)
        {
            ushort echoAddr = (ushort)((body[1] << 8) | body[2]);
            ushort echoCount = (ushort)((body[3] << 8) | body[4]);
            if (echoAddr != offset || echoCount != values.Length)
                throw new IOException(
                    $"写多寄存器回显不一致：写入 {offset}/{values.Length}，回显 {echoAddr}/{echoCount}");
        }
    }

    /// <summary>按长度自动选择 06（单个）或 10（多个）写入。</summary>
    public Task WriteRegistersAsync(ushort offset, ushort[] values, CancellationToken ct = default)
        => values.Length == 1
            ? WriteSingleAsync(offset, values[0], ct)
            : WriteMultipleAsync(offset, values, ct);

    /// <summary>异常响应（功能码最高位为 1）转成 ModbusException 抛出。</summary>
    private static void ThrowIfException(byte[] body)
    {
        if (body.Length > 0 && (body[0] & 0x80) != 0)
            throw new ModbusException((byte)(body[0] & 0x7F), body.Length > 1 ? body[1] : (byte)0);
    }

    /// <summary>
    /// 统一的一次「请求-响应」事务：拼 MBAP、发 PDU、读回包，返回 PDU 部分（不含 MBAP）。
    /// 单次收发耗时通过 FrameTraced 事件抛出，供「工具 → 原始报文调试」实时回收。
    /// </summary>
    private async Task<byte[]> TransactAsync(byte[] pdu, CancellationToken ct)
    {
        if (_stream is null) throw new InvalidOperationException("尚未连接到设备。");

        _transactionId++;
        var request = new byte[7 + pdu.Length];
        request[0] = (byte)(_transactionId >> 8);
        request[1] = (byte)(_transactionId & 0xFF);
        request[2] = 0;                       // 协议标识
        request[3] = 0;
        request[4] = (byte)((pdu.Length + 1) >> 8);
        request[5] = (byte)((pdu.Length + 1) & 0xFF);
        request[6] = UnitId;
        pdu.CopyTo(request, 7);

        long t0 = Stopwatch.GetTimestamp();
        await _stream.WriteAsync(request, ct).ConfigureAwait(false);
        await _stream.FlushAsync(ct).ConfigureAwait(false);
        Trace("TX", request, 0);

        var head = new byte[7];
        await ReadExactlyAsync(head, ct).ConfigureAwait(false);

        int length = (head[4] << 8) | head[5];
        if (length < 2 || length > 260)
            throw new IOException($"响应帧长度异常：{length}");

        var body = new byte[length - 1];
        await ReadExactlyAsync(body, ct).ConfigureAwait(false);

        double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
        var adu = new byte[7 + body.Length];
        head.CopyTo(adu, 0);
        body.CopyTo(adu, 7);
        Trace("RX", adu, ms);

        return body;
    }

    private void Trace(string dir, byte[] adu, double ms)
    {
        var handler = FrameTraced;
        if (handler is null) return;
        try { handler(new FrameTrace(dir, adu, ms)); } catch { /* 监听方异常不影响通信 */ }
    }

    /// <summary>
    /// 发送一帧原始报文（完整 ADU，含 MBAP），原样返回从站回包。
    /// 用于报文级调试：手工构造功能码/地址/数量，观察设备真实响应。
    /// </summary>
    public async Task<byte[]> SendRawAsync(byte[] adu, CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("尚未连接到设备。");
        if (adu.Length < 2) throw new ArgumentException("报文过短。", nameof(adu));

        long t0 = Stopwatch.GetTimestamp();
        await _stream.WriteAsync(adu, ct).ConfigureAwait(false);
        await _stream.FlushAsync(ct).ConfigureAwait(false);
        Trace("TX", adu, 0);

        var head = new byte[7];
        await ReadExactlyAsync(head, ct).ConfigureAwait(false);

        int length = (head[4] << 8) | head[5];
        if (length < 2 || length > 260)
            throw new IOException($"响应帧长度异常：{length}");

        var body = new byte[length - 1];
        await ReadExactlyAsync(body, ct).ConfigureAwait(false);

        var response = new byte[7 + body.Length];
        head.CopyTo(response, 0);
        body.CopyTo(response, 7);

        Trace("RX", response, (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency);
        return response;
    }

    /// <summary>把 PDU 包装成完整 ADU（自动填 MBAP）。unitId 省略时用当前从站号。</summary>
    public byte[] WrapPdu(byte[] pdu, byte? unitId = null)
    {
        _transactionId++;
        var adu = new byte[7 + pdu.Length];
        adu[0] = (byte)(_transactionId >> 8);
        adu[1] = (byte)(_transactionId & 0xFF);
        adu[2] = 0;
        adu[3] = 0;
        adu[4] = (byte)((pdu.Length + 1) >> 8);
        adu[5] = (byte)((pdu.Length + 1) & 0xFF);
        adu[6] = unitId ?? UnitId;
        pdu.CopyTo(adu, 7);
        return adu;
    }

    private async Task ReadExactlyAsync(byte[] buffer, CancellationToken ct)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeoutMs);

            int n;
            try
            {
                n = await _stream!.ReadAsync(buffer.AsMemory(offset), cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                // 用户没有取消，只是等回包等超了 —— 单独分类，便于统计「超时次数」
                throw new TimeoutException($"等待响应超时（>{TimeoutMs} ms）");
            }

            if (n == 0) throw new IOException("对端已关闭连接。");
            offset += n;
        }
    }

    // ---------------------------------------------------------------- 解码（默认大端字节序 + 大端字序）

    /// <summary>
    /// 把寄存器转成字节流。
    /// byteLittle=true 时每个 16 位寄存器内部高低字节互换；
    /// wordLittle=true 时 32/64 位数据的字顺序颠倒（仅对 2 或 4 个寄存器生效）。
    /// </summary>
    public static byte[] ToBytes(ushort[] registers, bool byteLittle = false, bool wordLittle = false)
    {
        var bytes = new byte[registers.Length * 2];
        for (int i = 0; i < registers.Length; i++)
        {
            bytes[i * 2] = (byte)(registers[i] >> 8);
            bytes[i * 2 + 1] = (byte)(registers[i] & 0xFF);
        }

        if (byteLittle)
        {
            for (int i = 0; i < bytes.Length; i += 2)
                (bytes[i], bytes[i + 1]) = (bytes[i + 1], bytes[i]);
        }

        if (wordLittle && (registers.Length == 2 || registers.Length == 4))
        {
            for (int i = 0; i < registers.Length / 2; i++)
            {
                int a = i * 2, b = bytes.Length - 2 - i * 2;
                for (int k = 0; k < 2; k++)
                    (bytes[a + k], bytes[b + k]) = (bytes[b + k], bytes[a + k]);
            }
        }

        return bytes;
    }

    public static float ToFloat32(ushort[] r, bool byteLittle = false, bool wordLittle = false)
    {
        if (r.Length < 2) return float.NaN;
        return BinaryPrimitives.ReadSingleBigEndian(ToBytes(r, byteLittle, wordLittle));
    }

    public static double ToFloat64(ushort[] r, bool byteLittle = false, bool wordLittle = false)
    {
        if (r.Length < 4) return double.NaN;
        return BinaryPrimitives.ReadDoubleBigEndian(ToBytes(r, byteLittle, wordLittle));
    }

    public static uint ToUInt32(ushort[] r, bool byteLittle = false, bool wordLittle = false)
    {
        if (r.Length < 2) return 0;
        return BinaryPrimitives.ReadUInt32BigEndian(ToBytes(r, byteLittle, wordLittle));
    }

    public static int ToInt32(ushort[] r, bool byteLittle = false, bool wordLittle = false)
    {
        if (r.Length < 2) return 0;
        return BinaryPrimitives.ReadInt32BigEndian(ToBytes(r, byteLittle, wordLittle));
    }

    public static string ToUtf8String(ushort[] r, bool byteLittle = false, bool wordLittle = false)
    {
        var bytes = ToBytes(r, byteLittle, wordLittle);
        int len = Array.IndexOf(bytes, (byte)0);
        if (len < 0) len = bytes.Length;
        return Encoding.UTF8.GetString(bytes, 0, len).Trim();
    }

    /// <summary>按 XML 里声明的数据类型解析成可读字符串。</summary>
    public static string FormatValue(ushort[] regs, string dataType,
                                     bool byteLittle = false, bool wordLittle = false)
    {
        if (regs.Length == 0) return "";

        string t = (dataType ?? "").ToUpperInvariant();

        if (t.Contains("STRING"))
            return ToUtf8String(regs, byteLittle, wordLittle);

        if (t.Contains("FLOAT64"))
            return regs.Length >= 4
                ? ToFloat64(regs, byteLittle, wordLittle).ToString("G7")
                : "";

        if (t.Contains("FLOAT32"))
            return regs.Length >= 2
                ? ToFloat32(regs, byteLittle, wordLittle).ToString("G7")
                : "";

        if (t.Contains("INT32"))
            return regs.Length >= 2 ? ToInt32(regs, byteLittle, wordLittle).ToString() : "";

        if (t.Contains("UINT32"))
            return regs.Length >= 2 ? ToUInt32(regs, byteLittle, wordLittle).ToString() : "";

        if (t.Contains("UINT16") || t.Contains("ENUM") || t.Contains("BIT"))
            return regs[0].ToString();

        // 类型未知：2 个寄存器优先按 float32 展示，否则按 uint16
        if (regs.Length >= 2)
        {
            float f = ToFloat32(regs, byteLittle, wordLittle);
            if (!float.IsNaN(f) && Math.Abs(f) < 1e12f)
                return f.ToString("G7");
        }
        return regs[0].ToString();
    }

    /// <summary>是否是"看起来像文本"的数据（用于 CSV 里给出参考解读）。</summary>
    public static bool LooksLikeText(ushort[] r)
    {
        var bytes = ToBytes(r);
        foreach (var b in bytes)
            if (b != 0 && (b < 0x20 || b > 0x7E)) return false;
        return true;
    }
}
