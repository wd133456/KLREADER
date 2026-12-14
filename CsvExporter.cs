using System.Text;

namespace KLReader;

/// <summary>把读取结果写成 CSV（UTF-8 带 BOM，Excel 可直接打开）。</summary>
public static class CsvExporter
{
    public static string BuildFileName(string folder, string prefix = "KL_数据遍历") =>
        Path.Combine(folder, $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

    public static void Write(string path, IReadOnlyList<RegisterRow> rows, string device,
                             string modelFile = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine("TAG,集合,数据内容,寄存器地址,长度,类型,RW,单位,解析值,原始值(HEX),结果,详情");

        foreach (var r in rows)
        {
            sb.Append(Escape(r.Name)).Append(',')
              .Append(Escape(r.Set)).Append(',')
              .Append(Escape(r.Description)).Append(',')
              .Append(r.Address).Append(',')
              .Append(r.Length).Append(',')
              .Append(Escape(r.DataType)).Append(',')
              .Append(Escape(r.Access)).Append(',')
              .Append(Escape(r.Unit)).Append(',')
              .Append(Escape(r.Value)).Append(',')
              .Append(Escape(r.RawHex)).Append(',')
              .Append(Escape(r.Result)).Append(',')
              .Append(Escape(r.Detail))
              .AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine($"# 采集时间,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"# 设备,{Escape(device)}");
        if (!string.IsNullOrEmpty(modelFile))
            sb.AppendLine($"# 模型文件,{Escape(modelFile)}");
        sb.AppendLine("# 说明,读取长度必须精确等于属性定义长度；多一个少一个从站都会返回异常码 2");
        sb.AppendLine("# 生成工具,KL 仪表测试工具");

        File.WriteAllText(path, sb.ToString(),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        if (s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }

    /// <summary>测试2（读写性能）结果：明细在前，汇总指标附在文件末尾。</summary>
    public static void WritePerf(string path, PerfRunSummary s, PerfStats stats,
                                 IReadOnlyList<PerfRow> rows, string device,
                                 string modelFile = "", string register = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine("轮次,TAG,数据内容,单位,解析值,原始值(HEX),操作,时延(ms),状态,详情");

        foreach (var r in rows)
        {
            sb.Append(r.Seq).Append(',')
              .Append(Escape(r.Tag)).Append(',')
              .Append(Escape(r.Description)).Append(',')
              .Append(Escape(r.Unit)).Append(',')
              .Append(Escape(r.Value)).Append(',')
              .Append(Escape(r.RawHex)).Append(',')
              .Append(Escape(r.Operation)).Append(',')
              .Append(r.LatencyMs.ToString("F3")).Append(',')
              .Append(Escape(r.StatusText)).Append(',')
              .Append(Escape(r.Detail))
              .AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine("# ===== 测试2：读写性能 汇总 =====");
        sb.AppendLine($"# 采集时间,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"# 设备,{Escape(device)}");
        if (!string.IsNullOrEmpty(modelFile))
            sb.AppendLine($"# 模型文件,{Escape(modelFile)}");
        if (!string.IsNullOrEmpty(register))
            sb.AppendLine($"# 测试寄存器,{Escape(register)}");
        sb.AppendLine($"# 目标轮次,{s.PlannedRounds}");
        sb.AppendLine($"# 完成轮次,{s.DoneRounds}");
        sb.AppendLine($"# 目标寄存器读写次数,{s.TotalRegisters}");
        sb.AppendLine($"# 已读写寄存器次数,{s.DoneRegisters}");
        sb.AppendLine($"# 成功次数,{s.Ok}");
        sb.AppendLine($"# 失败次数,{s.Fail}");
        sb.AppendLine($"# 超时次数,{s.Timeout}");
        sb.AppendLine($"# 成功率(%),{s.SuccessRate:F3}");
        sb.AppendLine($"# 平均读写周期(ms),{s.AvgCycleMs:F3}");
        sb.AppendLine($"# 用时,{PerfRunSummary.FormatDuration(s.ElapsedMs)}");
        sb.AppendLine($"# 用时(ms),{s.ElapsedMs:F0}");
        sb.AppendLine($"# 剩余时间,{PerfRunSummary.FormatDuration(s.RemainingMs)}");
        sb.AppendLine($"# 是否中断,{(s.Interrupted ? "是" : "否")}");
        if (s.Interrupted && !string.IsNullOrEmpty(s.InterruptReason))
            sb.AppendLine($"# 中断原因,{Escape(s.InterruptReason)}");
        sb.AppendLine($"# 时延平均(ms),{stats.Average:F3}");
        sb.AppendLine($"# 时延标准差(ms),{stats.StdDev:F3}");
        sb.AppendLine($"# 时延最大(ms),{stats.Max:F3}");
        sb.AppendLine($"# 时延最小(ms),{stats.Min:F3}");
        sb.AppendLine("# 口径,1 轮 = 全部参与测试的寄存器各读写一遍；次数按单条寄存器的读写计数");
        sb.AppendLine("# 判定,成功=正常响应且时延≤允许超时；超时=等回包超时或时延超阈值；失败=异常码/回读不一致/链路异常");
        sb.AppendLine("# 生成工具,KL 仪表测试工具");

        File.WriteAllText(path, sb.ToString(),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
}
