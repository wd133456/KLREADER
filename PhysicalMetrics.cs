using System.Text.Json;
using System.Text.Json.Serialization;

namespace KLReader;

/// <summary>
/// 测试3「物理性能」卡片配置。来自 t3_physical.json（随程序发布，可编辑）。
/// 6 张物理量卡片 source=register（填地址/长度/类型/单位）；
/// 仪表连接状态 source=connection、网络连接状态 source=network（自动取客户端状态）。
/// </summary>
public sealed class PhysicalMetric
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("unit")]
    public string Unit { get; set; } = "";

    [JsonPropertyName("tag")]
    public string Tag { get; set; } = "";

    [JsonPropertyName("desc")]
    public string Desc { get; set; } = "";

    /// <summary>register / connection / network。</summary>
    [JsonPropertyName("source")]
    public string Source { get; set; } = "register";

    /// <summary>绝对寄存器地址（40001 起为 4x，30001 起为 3x）；0 表示未配置。</summary>
    [JsonPropertyName("address")]
    public int Address { get; set; }

    [JsonPropertyName("length")]
    public int Length { get; set; }

    [JsonPropertyName("dataType")]
    public string DataType { get; set; } = "UINT16";

    [JsonPropertyName("byteOrder")]
    public string ByteOrder { get; set; } = "big";

    [JsonPropertyName("wordOrder")]
    public string WordOrder { get; set; } = "big";

    [JsonPropertyName("scaleFactor")]
    public double ScaleFactor { get; set; }

    [JsonPropertyName("scaleNote")]
    public string ScaleNote { get; set; } = "";

    // ---- 派生属性 ----

    /// <summary>0 基偏移（40001/30001 对应 0）。</summary>
    public ushort Offset => Address >= 30001 && Address < 40001
        ? (ushort)(Address - 30001)
        : (ushort)(Math.Max(0, Address - 40001));

    public bool IsRegister => string.Equals(Source, "register", StringComparison.OrdinalIgnoreCase);
    public bool IsConnection => string.Equals(Source, "connection", StringComparison.OrdinalIgnoreCase);
    public bool IsNetwork => string.Equals(Source, "network", StringComparison.OrdinalIgnoreCase);

    /// <summary>该卡是否需要读寄存器（register 且地址已配置）。</summary>
    public bool NeedsRead => IsRegister && Address > 0 && Length > 0;

    /// <summary>功能码：3x 区用 04，否则 03。</summary>
    public byte FunctionCode => (Address >= 30001 && Address < 40001) ? (byte)0x04 : (byte)0x03;

    /// <summary>未配置地址的 register 卡片。</summary>
    public bool NotConfigured => IsRegister && (Address == 0 || Length == 0);

    public bool ByteLittle => string.Equals(ByteOrder, "little", StringComparison.OrdinalIgnoreCase);
    public bool WordLittle => string.Equals(WordOrder, "little", StringComparison.OrdinalIgnoreCase);
}

/// <summary>t3_physical.json 根节点。</summary>
public sealed class PhysicalMetricsFile
{
    [JsonPropertyName("cards")]
    public List<PhysicalMetric> Cards { get; set; } = new();
}

/// <summary>从程序目录读取 t3_physical.json；不存在或解析失败时返回内置默认。</summary>
public static class PhysicalMetricsLoader
{
    /// <summary>内置默认（8 张卡），保证配置文件缺失时界面板子仍在。</summary>
    public static PhysicalMetricsFile Load()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "t3_physical.json");
            if (File.Exists(path))
            {
                var doc = JsonSerializer.Deserialize<PhysicalMetricsFile>(File.ReadAllText(path));
                if (doc is not null && doc.Cards.Count > 0)
                    return doc;
            }
        }
        catch { /* 配置损坏时回退内置默认，不崩 */ }
        return Defaults();
    }

    private static PhysicalMetricsFile Defaults()
    {
        return new PhysicalMetricsFile
        {
            Cards = new List<PhysicalMetric>
            {
                new() { Id="output_voltage", Title="输出电压", Unit="mV", Tag="OUT_VOLTAGE", Desc="输出电压", Source="register", Address=0, Length=2, DataType="UINT16" },
                new() { Id="load_current", Title="负载电流", Unit="mA", Tag="LOAD_CURRENT", Desc="负载电流", Source="register", Address=0, Length=2, DataType="UINT16" },
                new() { Id="load_power", Title="负载功耗", Unit="mW", Tag="LOAD_POWER", Desc="负载功耗", Source="register", Address=0, Length=2, DataType="UINT16" },
                new() { Id="snr", Title="信噪比", Unit="dB", Tag="SNR", Desc="信噪比", Source="register", Address=0, Length=2, DataType="UINT16" },
                new() { Id="signal_level", Title="信号电平", Unit="", Tag="SIGNAL_LEVEL", Desc="信号电平", Source="register", Address=0, Length=2, DataType="UINT16" },
                new() { Id="clock_mode", Title="时钟主从", Unit="", Tag="CLOCK_MODE", Desc="时钟主从", Source="register", Address=0, Length=1, DataType="ENUM", ScaleNote="0=主,1=从" },
                new() { Id="inst_conn", Title="仪表连接状态", Unit="", Tag="INST_CONN", Desc="仪表连接状态", Source="connection" },
                new() { Id="net_conn", Title="网络连接状态", Unit="", Tag="NET_CONN", Desc="网络连接状态", Source="network" },
            }
        };
    }
}

/// <summary>测试3 明细表的一行（一次物理参数读取 / 一次状态判定）。</summary>
public sealed class PhysRow
{
    public int Seq { get; set; }
    public string Tag { get; set; } = "";
    public string Description { get; set; } = "";
    public string Type { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Value { get; set; } = "";
    public string RawHex { get; set; } = "";
    public string Operation { get; set; } = "";
    /// <summary>读取时延（毫秒）；状态类卡片为 0 且显示 “—”。</summary>
    public double LatencyMs { get; set; }
    /// <summary>成功 / 超时 / 失败 / 未配置 / 在线 / 离线。</summary>
    public string Status { get; set; } = "";
    public string Detail { get; set; } = "";

    /// <summary>是否“好”的状态（用于配色与卡片高亮）。</summary>
    public bool IsGood => Status is "Success" or "在线";
    public bool IsBad => Status is "Fail" or "Timeout" or "离线";
}

/// <summary>测试3 一次物理性能读取的汇总结果，供界面与 CSV 使用。</summary>
public sealed class PhysRunResult
{
    public DateTime StartedAt { get; init; }
    public double ElapsedMs { get; set; }

    /// <summary>已配置且读取成功的物理量数。</summary>
    public int Ok { get; set; }
    /// <summary>读取失败（异常码/校验不一致）的数。</summary>
    public int Fail { get; set; }
    /// <summary>读取超时的数。</summary>
    public int Timeout { get; set; }
    /// <summary>未配置地址、无法读取的数。</summary>
    public int NotConfigured { get; set; }

    /// <summary>仪表连接状态（在线/离线）。</summary>
    public string InstrumentConn { get; set; } = "";
    /// <summary>网络连接状态（通/断）。</summary>
    public string NetworkConn { get; set; } = "";

    /// <summary>设备地址（ip:port）。</summary>
    public string Device { get; set; } = "";

    public IReadOnlyList<PhysRow> Rows { get; init; } = Array.Empty<PhysRow>();
}

