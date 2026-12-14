namespace KLReader;

/// <summary>单次操作的判定结果。</summary>
public enum OpStatus
{
    /// <summary>正常响应，且时延在「允许超时」阈值内。</summary>
    Success,
    /// <summary>设备返回异常码，或数据校验不一致，或链路异常。</summary>
    Fail,
    /// <summary>等回包超时，或时延超过「允许超时」阈值。</summary>
    Timeout
}

/// <summary>测试2 明细表里的一行（对应一次读 / 一次写）。</summary>
public sealed class PerfRow
{
    /// <summary>第几次循环（1 起）。</summary>
    public int Seq { get; init; }
    public string Tag { get; init; } = "";
    public string Description { get; init; } = "";
    public string Unit { get; init; } = "";
    public string Value { get; init; } = "";
    public string RawHex { get; init; } = "";
    /// <summary>读取 / 写入 / 校验。</summary>
    public string Operation { get; init; } = "";
    public double LatencyMs { get; init; }
    public OpStatus Status { get; init; }
    public string Detail { get; init; } = "";

    public string StatusText => Status switch
    {
        OpStatus.Success => "Success",
        OpStatus.Timeout => "Timeout",
        _ => "Fail"
    };
}

/// <summary>时延统计（增量累加，百万级样本也不会占内存）。</summary>
public sealed class PerfStats
{
    /// <summary>直方图分桶上界（毫秒）。最后一个桶为「≥ 500 ms」。</summary>
    public static readonly double[] BucketBounds = [1, 2, 3, 5, 10, 20, 50, 100, 200, 500];

    private double _sum;
    private double _sumSq;
    private double _min = double.MaxValue;
    private double _max = double.MinValue;
    private readonly long[] _buckets = new long[BucketBounds.Length + 1];

    public long Count { get; private set; }

    /// <summary>样本时延总和，供「按轮求均值」时做差分。</summary>
    public double SumMs => _sum;

    /// <summary>各分桶的样本数（用于报告里的时延分布图）。</summary>
    public IReadOnlyList<long> Buckets => _buckets;

    public static string BucketLabel(int index)
    {
        if (index <= 0) return $"< {BucketBounds[0]:0} ms";
        if (index >= BucketBounds.Length) return $"≥ {BucketBounds[^1]:0} ms";
        return $"{BucketBounds[index - 1]:0}–{BucketBounds[index]:0} ms";
    }

    private static int BucketOf(double ms)
    {
        for (int i = 0; i < BucketBounds.Length; i++)
            if (ms < BucketBounds[i]) return i;
        return BucketBounds.Length;
    }

    public void Add(double ms)
    {
        if (double.IsNaN(ms) || double.IsInfinity(ms)) return;
        Count++;
        _sum += ms;
        _sumSq += ms * ms;
        if (ms < _min) _min = ms;
        if (ms > _max) _max = ms;
        _buckets[BucketOf(ms)]++;
    }

    public double Average => Count == 0 ? 0 : _sum / Count;

    /// <summary>总体标准差（按 N 计算）。</summary>
    public double StdDev
    {
        get
        {
            if (Count < 2) return 0;
            double avg = Average;
            double variance = _sumSq / Count - avg * avg;
            return variance <= 0 ? 0 : Math.Sqrt(variance);
        }
    }

    public double Max => Count == 0 ? 0 : _max;
    public double Min => Count == 0 ? 0 : _min;

    public void Reset()
    {
        Count = 0;
        _sum = _sumSq = 0;
        _min = double.MaxValue;
        _max = double.MinValue;
        Array.Clear(_buckets);
    }
}

/// <summary>单条寄存器在整个测试过程中的汇总（报告里的「逐条寄存器」表）。</summary>
public sealed class PerfItemStat
{
    public required RegisterItem Item { get; init; }

    /// <summary>该条寄存器被读写的次数（按「条·轮」计，与总成功率同口径）。</summary>
    public long Cycles { get; set; }
    public long Ok { get; set; }
    public long Fail { get; set; }
    public long Timeout { get; set; }

    /// <summary>成功事务的时延样本（一条寄存器一轮可能有 1~3 个事务）。</summary>
    public PerfStats Latency { get; } = new();

    public double SuccessRate => Cycles == 0 ? 0 : Ok * 100.0 / Cycles;
}

/// <summary>每一轮的时延均值（报告里的「轮次时延趋势」）。</summary>
public sealed record RoundTrend(int Round, double AvgMs, long Ops, long Fail, long Timeout);

/// <summary>测试2 的汇总结果，供界面卡片与 CSV 使用。</summary>
/// <remarks>
/// 一轮 = 把参与测试的全部寄存器各读写一遍；因此：
/// 目标寄存器读写次数 = 轮数 × 寄存器条数。
/// </remarks>
public sealed class PerfRunSummary
{
    /// <summary>目标轮数。</summary>
    public int PlannedRounds { get; init; }
    /// <summary>已完成轮数。</summary>
    public int DoneRounds { get; set; }

    /// <summary>目标寄存器读写次数 = 轮数 × 寄存器条数。</summary>
    public long TotalRegisters { get; init; }
    /// <summary>已完成寄存器读写次数。</summary>
    public long DoneRegisters { get; set; }

    /// <summary>成功的寄存器读写次数。</summary>
    public long Ok { get; set; }
    public long Fail { get; set; }
    public long Timeout { get; set; }

    /// <summary>总用时（毫秒，含读写间隔）。</summary>
    public double ElapsedMs { get; set; }
    /// <summary>是否被用户手动中断。</summary>
    public bool Interrupted { get; set; }
    public string InterruptReason { get; set; } = "";

    public double SuccessRate => DoneRegisters == 0 ? 0 : Ok * 100.0 / DoneRegisters;

    /// <summary>平均读写周期：一条寄存器读写一遍的平均耗时（含间隔），毫秒。</summary>
    public double AvgCycleMs => DoneRegisters == 0 ? 0 : ElapsedMs / DoneRegisters;

    /// <summary>预计剩余时间，毫秒。</summary>
    public double RemainingMs =>
        DoneRegisters == 0 || DoneRegisters >= TotalRegisters
            ? 0
            : AvgCycleMs * (TotalRegisters - DoneRegisters);

    /// <summary>格式化成 00h00m11s。</summary>
    public static string FormatDuration(double ms)
    {
        if (ms < 0 || double.IsNaN(ms) || double.IsInfinity(ms)) ms = 0;
        var ts = TimeSpan.FromMilliseconds(ms);
        return $"{(int)ts.TotalHours:D2}h{ts.Minutes:D2}m{ts.Seconds:D2}s";
    }
}
