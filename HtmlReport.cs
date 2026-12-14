using System.Globalization;
using System.Text;

namespace KLReader;

/// <summary>测试2 报告所需的全部数据（测试结束时一次性快照，之后不再受界面影响）。</summary>
public sealed class Test2ReportData
{
    public required PerfRunSummary Summary { get; init; }
    public required PerfStats Stats { get; init; }
    public required IReadOnlyList<PerfItemStat> Items { get; init; }
    public required IReadOnlyList<RoundTrend> Rounds { get; init; }
    public required IReadOnlyList<PerfRow> Failures { get; init; }

    public string Device { get; init; } = "";
    public string ModelFile { get; init; } = "";
    public string Scope { get; init; } = "";
    public string ByteOrder { get; init; } = "BIG";
    public string WordOrder { get; init; } = "BIG";
    public int IntervalMs { get; init; }
    public int AllowMs { get; init; }
    public int TimeoutSec { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime FinishedAt { get; init; }
    /// <summary>失败明细是否因数量过多被截断。</summary>
    public bool FailuresTruncated { get; init; }

    public double DurationSec => Summary.ElapsedMs / 1000.0;
}

/// <summary>
/// 生成自包含的 HTML 测试报告（单文件、无外部依赖，可直接双击打开或打印成 PDF）。
/// </summary>
public static class HtmlReport
{
    private const string Style = """
<style>
:root{
  --ink:#1f2937; --muted:#6b7280; --line:#e5e7eb; --bg:#f4f6f9; --card:#fff;
  --ok:#15803d; --bad:#b91c1c; --warn:#b45309; --accent:#0b5cad;
}
*{box-sizing:border-box}
body{margin:0;background:var(--bg);color:var(--ink);
     font:14px/1.65 "Microsoft YaHei UI","Segoe UI",system-ui,sans-serif}
.wrap{max-width:1100px;margin:0 auto;padding:28px 22px 60px}
h1{font-size:24px;margin:0 0 6px}
h2{font-size:17px;margin:34px 0 12px;padding-left:10px;border-left:4px solid var(--accent)}
.sub{color:var(--muted);font-size:13px}
.card{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:18px 20px;
      box-shadow:0 1px 2px rgba(16,24,40,.04)}
.banner{display:flex;align-items:center;gap:14px;margin:18px 0 0;
        border-radius:10px;padding:16px 20px;color:#fff;font-size:15px}
.banner b{font-size:19px;letter-spacing:.5px}
.banner.pass{background:linear-gradient(90deg,#15803d,#22c55e)}
.banner.fail{background:linear-gradient(90deg,#b91c1c,#ef4444)}
.banner.warn{background:linear-gradient(90deg,#b45309,#f59e0b)}
.banner.stop{background:linear-gradient(90deg,#475569,#94a3b8)}
.meta{display:grid;grid-template-columns:repeat(4,1fr);gap:10px 18px;margin-top:16px}
.meta div{font-size:13px}
.meta span{display:block;color:var(--muted);font-size:12px}
.kpis{display:grid;grid-template-columns:repeat(4,1fr);gap:12px}
.kpi{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:14px 16px}
.kpi span{display:block;color:var(--muted);font-size:12px;margin-bottom:4px}
.kpi b{font-size:22px;font-variant-numeric:tabular-nums}
.kpi small{color:var(--muted);font-size:12px;margin-left:4px}
.kpi.ok b{color:var(--ok)} .kpi.bad b{color:var(--bad)} .kpi.warn b{color:var(--warn)}
table{width:100%;border-collapse:collapse;background:var(--card);font-size:13px}
th,td{padding:8px 10px;border-bottom:1px solid var(--line);text-align:left;white-space:nowrap}
th{background:#eef2f7;color:#334155;font-weight:600;position:sticky;top:0}
tbody tr:nth-child(even){background:#fafbfd}
tbody tr:hover{background:#eef6ff}
td.num,th.num{text-align:right;font-variant-numeric:tabular-nums}
td.mono{font-family:Consolas,"Cascadia Mono",monospace;font-size:12px}
.tag-ok{color:var(--ok);font-weight:600}
.tag-bad{color:var(--bad);font-weight:600}
.tag-warn{color:var(--warn);font-weight:600}
.tablebox{border:1px solid var(--line);border-radius:10px;overflow:auto;max-height:520px;background:#fff}
.chart{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:10px 12px}
.note{color:var(--muted);font-size:12.5px;margin-top:10px}
ul.plain{margin:8px 0 0 18px;padding:0;color:#374151}
ul.plain li{margin:4px 0;font-size:13px}
footer{margin-top:38px;color:var(--muted);font-size:12px;text-align:center}
@media print{
  body{background:#fff}
  .wrap{max-width:none;padding:0}
  .tablebox{max-height:none;overflow:visible}
  h2{page-break-after:avoid}
}
</style>
""";

    /// <summary>
    /// 把报告写到指定目录，返回完整文件路径。
    /// 文件名：KL_测试2报告_yyyyMMdd_HHmmss.html
    /// </summary>
    public static string Write(string folder, Test2ReportData d)
    {
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, $"KL_测试2报告_{DateTime.Now:yyyyMMdd_HHmmss}.html");
        File.WriteAllText(path, Build(d), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        return path;
    }

    public static string Build(Test2ReportData d)
    {
        var s = d.Summary;
        var sb = new StringBuilder(64 * 1024);

        string verdict, verdictClass, verdictText;
        if (s.Interrupted)
        {
            verdict = "测试中断";
            verdictClass = "stop";
            verdictText = $"本次未跑完设定轮次（{s.DoneRounds}/{s.PlannedRounds} 轮），以下统计仅覆盖已执行部分。" +
                          (string.IsNullOrEmpty(s.InterruptReason) ? "" : $" 中断原因：{s.InterruptReason}");
        }
        else if (s.Fail > 0)
        {
            verdict = "存在失败项";
            verdictClass = "fail";
            verdictText = $"共 {s.Fail} 次寄存器读写判定为失败，详见「失败明细」。";
        }
        else if (s.Timeout > 0)
        {
            verdict = "存在超时项";
            verdictClass = "warn";
            verdictText = $"共 {s.Timeout} 次寄存器读写判定为超时（无失败项），建议复核「允许超时」阈值与链路负载。";
        }
        else
        {
            verdict = "全部通过";
            verdictClass = "pass";
            verdictText = $"全部 {s.DoneRegisters} 次寄存器读写均正常，无失败、无超时。";
        }

        sb.Append("<!DOCTYPE html>\n<html lang=\"zh-CN\">\n<head>\n<meta charset=\"utf-8\">\n");
        sb.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n");
        sb.Append("<title>KL 仪表 测试2 读写性能测试报告</title>\n");
        sb.Append(Style);
        sb.Append("</head>\n<body>\n<div class=\"wrap\">\n");

        // ---------------------------------------------------------------- 抬头
        sb.Append("<h1>KL 仪表 · 测试2 读写性能测试报告</h1>\n");
        sb.Append($"<div class=\"sub\">设备 {E(d.Device)}　·　模型 {E(d.ModelFile)}　·　")
          .Append($"报告生成于 {DateTime.Now:yyyy-MM-dd HH:mm:ss}</div>\n");

        sb.Append($"<div class=\"banner {verdictClass}\"><b>{E(verdict)}</b><div>{E(verdictText)}</div></div>\n");

        // ---------------------------------------------------------------- 基本信息
        sb.Append("<div class=\"card meta\">\n");
        Meta(sb, "设备地址", d.Device);
        Meta(sb, "设备描述文件", d.ModelFile);
        Meta(sb, "测试范围", d.Scope);
        Meta(sb, "字节序 / 字序", $"{d.ByteOrder} / {d.WordOrder}");
        Meta(sb, "开始时间", d.StartedAt.ToString("yyyy-MM-dd HH:mm:ss"));
        Meta(sb, "结束时间", d.FinishedAt.ToString("yyyy-MM-dd HH:mm:ss"));
        Meta(sb, "读写间隔", $"{d.IntervalMs} ms");
        Meta(sb, "允许超时 / 链路超时", $"{d.AllowMs} ms / {d.TimeoutSec} s");
        sb.Append("</div>\n");

        // ---------------------------------------------------------------- KPI
        sb.Append("<h2>关键指标</h2>\n<div class=\"kpis\">\n");
        Kpi(sb, "完成轮次", $"{s.DoneRounds}", $" / {s.PlannedRounds} 轮", "");
        Kpi(sb, "寄存器读写次数", $"{s.DoneRegisters:N0}", $" / {s.TotalRegisters:N0} 次", "");
        Kpi(sb, "成功率", $"{s.SuccessRate:F3}", "%", s.SuccessRate >= 99.999 ? "ok" : s.SuccessRate >= 99 ? "warn" : "bad");
        Kpi(sb, "平均读写周期", $"{s.AvgCycleMs:F3}", "ms/条", "");
        Kpi(sb, "成功次数", $"{s.Ok:N0}", "次", "ok");
        Kpi(sb, "失败次数", $"{s.Fail:N0}", "次", s.Fail > 0 ? "bad" : "");
        Kpi(sb, "超时次数", $"{s.Timeout:N0}", "次", s.Timeout > 0 ? "warn" : "");
        Kpi(sb, "总用时", FormatDuration(s.ElapsedMs), "", "");
        Kpi(sb, "平均时延", $"{d.Stats.Average:F3}", "ms", "");
        Kpi(sb, "时延标准差", $"{d.Stats.StdDev:F3}", "ms", "");
        Kpi(sb, "时延最大", $"{d.Stats.Max:F3}", "ms", "");
        Kpi(sb, "时延最小", $"{d.Stats.Min:F3}", "ms", "");
        sb.Append("</div>\n");
        sb.Append("<div class=\"note\">时延 = 单次 Modbus 事务（发一帧 + 收一帧）的耗时；")
          .Append("周期 = 一条寄存器完成「读 → 原值回写 → 回读校验」的总耗时（含读写间隔）。")
          .Append($"时延样本数 {d.Stats.Count:N0}（仅统计成功事务）。</div>\n");

        // ---------------------------------------------------------------- 时延分布
        sb.Append("<h2>时延分布</h2>\n<div class=\"chart\">\n");
        sb.Append(BuildHistogram(d.Stats));
        sb.Append("</div>\n");

        // ---------------------------------------------------------------- 轮次趋势
        if (d.Rounds.Count > 1)
        {
            sb.Append("<h2>轮次时延趋势</h2>\n<div class=\"chart\">\n");
            sb.Append(BuildTrend(d.Rounds));
            sb.Append("</div>\n");
        }

        // ---------------------------------------------------------------- 逐条寄存器
        sb.Append("<h2>逐条寄存器统计</h2>\n<div class=\"tablebox\"><table>\n<thead><tr>");
        sb.Append("<th>地址</th><th>区域</th><th>TAG</th><th>描述</th><th>单位</th>")
          .Append("<th class=\"num\">读写次数</th><th class=\"num\">成功</th><th class=\"num\">失败</th>")
          .Append("<th class=\"num\">超时</th><th class=\"num\">成功率</th>")
          .Append("<th class=\"num\">平均时延</th><th class=\"num\">最大时延</th></tr></thead>\n<tbody>\n");
        foreach (var it in d.Items.OrderByDescending(x => x.Fail + x.Timeout).ThenBy(x => x.Item.Address))
        {
            sb.Append("<tr>")
              .Append($"<td>{it.Item.Address}</td>")
              .Append($"<td>{E(it.Item.Area)}</td>")
              .Append($"<td class=\"mono\">{E(it.Item.Name)}</td>")
              .Append($"<td>{E(it.Item.Description)}</td>")
              .Append($"<td>{E(it.Item.Unit)}</td>")
              .Append($"<td class=\"num\">{it.Cycles:N0}</td>")
              .Append($"<td class=\"num\">{it.Ok:N0}</td>")
              .Append($"<td class=\"num {(it.Fail > 0 ? "tag-bad" : "")}\">{it.Fail:N0}</td>")
              .Append($"<td class=\"num {(it.Timeout > 0 ? "tag-warn" : "")}\">{it.Timeout:N0}</td>")
              .Append($"<td class=\"num\">{it.SuccessRate:F2}%</td>")
              .Append($"<td class=\"num\">{it.Latency.Average:F3}</td>")
              .Append($"<td class=\"num\">{it.Latency.Max:F3}</td>")
              .Append("</tr>\n");
        }
        sb.Append("</tbody>\n</table></div>\n");
        sb.Append("<div class=\"note\">读写次数按「条·轮」计（一条寄存器跑完一轮算 1 次），与总体成功率同口径；")
          .Append("平均/最大时延按该条寄存器的单次 Modbus 事务统计。默认按异常次数降序排列。</div>\n");

        // ---------------------------------------------------------------- 失败明细
        sb.Append("<h2>失败 / 超时明细</h2>\n");
        if (d.Failures.Count == 0)
        {
            sb.Append("<div class=\"card\">本次测试没有失败或超时的记录。</div>\n");
        }
        else
        {
            sb.Append("<div class=\"tablebox\"><table>\n<thead><tr>")
              .Append("<th class=\"num\">轮次</th><th>TAG</th><th>描述</th><th>操作</th>")
              .Append("<th class=\"num\">时延(ms)</th><th>状态</th><th>详情</th></tr></thead>\n<tbody>\n");

            foreach (var r in d.Failures)
            {
                string cls = r.Status == OpStatus.Timeout ? "tag-warn" : "tag-bad";
                sb.Append("<tr>")
                  .Append($"<td class=\"num\">{r.Seq}</td>")
                  .Append($"<td class=\"mono\">{E(r.Tag)}</td>")
                  .Append($"<td>{E(r.Description)}</td>")
                  .Append($"<td>{E(r.Operation)}</td>")
                  .Append($"<td class=\"num\">{r.LatencyMs:F3}</td>")
                  .Append($"<td class=\"{cls}\">{E(r.StatusText)}</td>")
                  .Append($"<td>{E(r.Detail)}</td>")
                  .Append("</tr>\n");
            }
            sb.Append("</tbody>\n</table></div>\n");
            if (d.FailuresTruncated)
                sb.Append("<div class=\"note\">失败明细仅列出前 ")
                  .Append(d.Failures.Count)
                  .Append(" 条，完整记录请见同批次导出的 CSV 明细。</div>\n");
        }

        // ---------------------------------------------------------------- 口径
        sb.Append("""
<h2>判定口径</h2>
<div class="card">
<ul class="plain">
  <li><b>1 轮</b> = 当前模型里的每一条参与测试的寄存器各读写一遍；寄存器读写次数 = 轮数 × 条数。</li>
  <li><b>单条流程</b>：读（按属性长度）→ 可写寄存器把原值回写（FC 06/10）→ 再读一次回读校验；只读属性仅做读取。</li>
  <li><b>成功</b>：正常响应且单次时延 ≤ 允许超时；写还要求响应回显一致；校验还要求回读值与写入值一致。</li>
  <li><b>超时</b>：等待回包超过链路超时，或回包正常但时延 &gt; 允许超时。</li>
  <li><b>失败</b>：设备返回异常码、写回显不一致、回读值与写入值不一致、链路异常。</li>
  <li><b>计数优先级</b>：同一条寄存器既有失败又有超时时计入失败；只有全部为超时才计入超时。成功 + 失败 + 超时 = 已读写次数。</li>
  <li><b>稳定性</b>：写操作采用「读出的原值回写」，不改变设备参数；但反复写配置类属性仍可能触发设备内部存储写入，长跑前请确认可写属性范围。</li>
</ul>
</div>
""");

        sb.Append("<footer>KL 仪表测试工具　·　")
          .Append($"报告生成时间 {DateTime.Now:yyyy-MM-dd HH:mm:ss}　·　单文件 HTML，可用浏览器打印为 PDF")
          .Append("</footer>\n</div>\n</body>\n</html>\n");

        return sb.ToString();
    }

    private static void Meta(StringBuilder sb, string label, string value)
    {
        sb.Append($"<div><span>{E(label)}</span>{(value.Length == 0 ? "—" : E(value))}</div>\n");
    }

    private static void Kpi(StringBuilder sb, string label, string value, string unit, string cls)
    {
        sb.Append($"<div class=\"kpi {cls}\"><span>{E(label)}</span><b>{E(value)}</b>")
          .Append($"<small>{E(unit)}</small></div>\n");
    }

    /// <summary>横向条形图：各时延区间的样本数（只列出实际出现过的区间）。</summary>
    private static string BuildHistogram(PerfStats s)
    {
        var buckets = s.Buckets;
        long total = buckets.Sum();

        // 只保留有样本的区间，避免空区间把图拉得很长
        var rows = new List<(string Label, long N, bool Slow)>();
        for (int i = 0; i < buckets.Count; i++)
            if (buckets[i] > 0)
                rows.Add((PerfStats.BucketLabel(i), buckets[i], i >= PerfStats.BucketBounds.Length));

        if (rows.Count == 0)
            rows.Add((PerfStats.BucketLabel(0), 0, false));

        long max = rows.Max(r => r.N);

        const int labelW = 92, barW = 470, countW = 70, rowH = 26, padTop = 8;
        int width = labelW + barW + countW;
        int height = padTop + rows.Count * rowH + 22;

        var sb = new StringBuilder();
        sb.Append($"<svg viewBox=\"0 0 {width} {height}\" width=\"100%\" role=\"img\" ")
          .Append("aria-label=\"时延分布\">\n");

        for (int i = 0; i < rows.Count; i++)
        {
            var (label, n, slow) = rows[i];
            double ratio = max == 0 ? 0 : (double)n / max;
            int w = (int)(barW * ratio);
            int y = padTop + i * rowH;
            string fill = slow ? "#dc2626" : "#3b82f6";
            double pct = total == 0 ? 0 : n * 100.0 / total;

            sb.Append($"<text x=\"{labelW - 8}\" y=\"{y + 16}\" text-anchor=\"end\" ")
              .Append("font-size=\"11\" fill=\"#4b5563\">")
              .Append(E(label))
              .Append("</text>\n");

            sb.Append($"<rect x=\"{labelW}\" y=\"{y + 5}\" width=\"{barW}\" height=\"14\" fill=\"#f1f5f9\" rx=\"3\"/>\n");
            if (w > 0)
                sb.Append($"<rect x=\"{labelW}\" y=\"{y + 5}\" width=\"{w}\" height=\"14\" fill=\"{fill}\" rx=\"3\"/>\n");

            sb.Append($"<text x=\"{labelW + barW + 8}\" y=\"{y + 16}\" font-size=\"11\" fill=\"#374151\">")
              .Append($"{n:N0} ({pct:F1}%)")
              .Append("</text>\n");
        }

        sb.Append($"<text x=\"{labelW}\" y=\"{height - 4}\" font-size=\"11\" fill=\"#6b7280\">")
          .Append($"样本 {total:N0} 次成功事务；仅列出出现过的区间")
          .Append("</text>\n</svg>\n");
        return sb.ToString();
    }

    /// <summary>折线图：每一轮的平均事务时延。</summary>
    private static string BuildTrend(IReadOnlyList<RoundTrend> rounds)
    {
        const int w = 640, h = 190, left = 52, right = 16, top = 16, bottom = 30;
        int plotW = w - left - right, plotH = h - top - bottom;

        double max = rounds.Max(r => r.AvgMs);
        double min = rounds.Min(r => r.AvgMs);
        double hi = max <= 0 ? 1 : max * 1.1;
        double lo = Math.Max(0, min * 0.9);
        if (hi - lo < 0.001) { hi = lo + 1; }

        double X(int i) => rounds.Count == 1
            ? left + plotW / 2.0
            : left + 8 + (plotW - 16) * i / (double)(rounds.Count - 1);
        double Y(double v) => top + plotH * (1 - (v - lo) / (hi - lo));

        var sb = new StringBuilder();
        sb.Append($"<svg viewBox=\"0 0 {w} {h}\" width=\"100%\" role=\"img\" aria-label=\"轮次时延趋势\">\n");

        // 横向网格与刻度
        for (int g = 0; g <= 3; g++)
        {
            double v = lo + (hi - lo) * g / 3.0;
            double y = Y(v);
            sb.Append($"<line x1=\"{left}\" y1=\"{y:F1}\" x2=\"{w - right}\" y2=\"{y:F1}\" stroke=\"#e5e7eb\"/>\n");
            sb.Append($"<text x=\"{left - 8}\" y=\"{y + 4:F1}\" text-anchor=\"end\" font-size=\"10\" fill=\"#6b7280\">")
              .Append(v.ToString("F2", CultureInfo.InvariantCulture)).Append("</text>\n");
        }

        var pts = new StringBuilder();
        for (int i = 0; i < rounds.Count; i++)
            pts.Append($"{X(i):F1},{Y(rounds[i].AvgMs):F1} ");

        sb.Append($"<polyline fill=\"none\" stroke=\"#0b5cad\" stroke-width=\"2\" points=\"{pts}\"/>\n");
        for (int i = 0; i < rounds.Count; i++)
        {
            string color = rounds[i].Fail + rounds[i].Timeout > 0 ? "#dc2626" : "#0b5cad";
            sb.Append($"<circle cx=\"{X(i):F1}\" cy=\"{Y(rounds[i].AvgMs):F1}\" r=\"2.6\" fill=\"{color}\"/>\n");
        }

        // 首末轮标注
        sb.Append($"<text x=\"{left}\" y=\"{h - 8}\" font-size=\"10\" fill=\"#6b7280\">第 1 轮</text>\n");
        sb.Append($"<text x=\"{w - right}\" y=\"{h - 8}\" text-anchor=\"end\" font-size=\"10\" fill=\"#6b7280\">")
          .Append($"第 {rounds.Count} 轮</text>\n");
        sb.Append("</svg>\n");
        return sb.ToString();
    }

    private static string FormatDuration(double ms)
    {
        var ts = TimeSpan.FromMilliseconds(Math.Max(0, ms));
        if (ts.TotalHours >= 1) return $"{(int)ts.TotalHours}h{ts.Minutes:D2}m{ts.Seconds:D2}s";
        if (ts.TotalMinutes >= 1) return $"{ts.Minutes}m{ts.Seconds:D2}s";
        return $"{ts.TotalSeconds:F1}s";
    }

    private static string E(string? s) => string.IsNullOrEmpty(s)
        ? ""
        : s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
           .Replace("\"", "&quot;");
}
