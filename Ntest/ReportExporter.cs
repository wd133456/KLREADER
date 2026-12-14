using System.Drawing;
using KLReader.Ntest;

namespace KLReader;

/// <summary>测试 1 / 2 / 3 的 PDF 报告导出（A4、页眉标志、重复表头、页脚页码）。</summary>
public static class ReportExporter
{
    public static void SaveTest1(string path, IReadOnlyList<RegisterRow> rows, string instrument, string ip, string port, string protocol)
    {
        string[] headers = ["TAG", "集合", "数据内容", "寄存器地址", "长度", "类型", "RW", "单位", "解析值", "原始值(HEX)", "结果", "详情"];
        var data = rows.Select(r => new[]
        {
            r.Name, r.Set, r.Description, r.AddressText, r.Length.ToString(), r.DataType,
            r.Access, r.Unit, r.Value, r.RawHex, r.Result, r.Detail
        }).ToList();
        string meta = $"测试时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}    仪表位号：{instrument}    IP地址：{ip}    端口：{port}    协议：{protocol}    测试工具：KLReader";
        WritePaged(path, "KLReader 仪表信息模型测试（测试1）报告", meta, headers, data, landscape: true, 18);
    }

    public static void SaveTest2(string path, PerfRunSummary s, PerfStats stats,
                                 IReadOnlyList<PerfRow> rows, string ip, string port, string protocol,
                                 bool deterministic, int cycleMs, int timeoutMs, int debounce,
                                 int timeoutEvents, int slipEvents)
    {
        string[] headers = ["序号", "TAG", "数据内容", "单位", "解析值", "原始值(HEX)", "操作", "时延(ms)", "读写周期(ms)", "状态"];
        var data = rows.Select((r, i) => new[]
        {
            (i + 1).ToString(), r.Tag, r.Description, r.Unit, r.Value, r.RawHex,
            r.Operation, r.LatencyMs.ToString("F3"), "—", r.StatusText
        }).ToList();
        string meta = $"测试时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}    IP地址：{ip}    端口：{port}    协议：{protocol}\n" +
                      $"读写超时时间：{timeoutMs} ms    读写间隔：{cycleMs} ms    读写总次数：{s.DoneRegisters}\n" +
                      $"成功率：{s.SuccessRate:F2}%    时延均值：{stats.Average:F3} ms    标准差：{stats.StdDev:F3} ms    " +
                      $"最小：{stats.Min:F3} ms    最大：{stats.Max:F3} ms    超时次数：{timeoutEvents}\n" +
                      (deterministic
                          ? $"确定性周期：T_CYCLE={cycleMs} / T_TIMEOUT={timeoutMs} / N_debounce={debounce}；应答超时 {timeoutEvents} 次 / 周期失步 {slipEvents} 次"
                          : "");
        WritePaged(path, "KLReader 仪表读写性能测试（测试2）报告", meta, headers, data, landscape: false, 24);
    }

    public static void SaveTest3(string path, PhysRunResult result, string ip, string port, string protocol)
    {
        string[] headers = ["序号", "TAG", "数据内容", "类型", "单位", "解析值", "原始值", "操作", "时延", "状态"];
        var data = result.Rows.Select((r, i) => new[]
        {
            (i + 1).ToString(), r.Tag, r.Description, r.Type, r.Unit, r.Value,
            r.RawHex, r.Operation, r.LatencyMs.ToString("F1"), r.Status
        }).ToList();
        string meta = $"测试时间：{result.StartedAt:yyyy-MM-dd HH:mm:ss}    仪表IP：{ip}    端口：{port}    协议：{protocol}    测试工具：KLReader";
        WritePaged(path, "KLReader 仪表物理性能测试（测试3）报告", meta, headers, data, landscape: false, 26);
    }

    private static void WritePaged(string path, string title, string meta,
                                   string[] headers, IReadOnlyList<string[]> rows, bool landscape, int perPage)
    {
        var pages = new List<Bitmap>();
        string[] metaLines = meta.Split('\n');
        int pagesNeeded = Math.Max(1, (rows.Count + perPage - 1) / perPage);
        for (int p = 0; p < pagesNeeded; p++)
        {
            var page = PdfReport.NewPage(landscape);
            PdfReport.DrawHeader(page, title, p == 0 ? metaLines[0] : $"{title}（续）");
            int y = 110;
            if (p == 0) PdfReport.DrawLines(page, ref y, metaLines.Skip(1));
            int[] widths = Enumerable.Repeat((page.Width - 84) / headers.Length, headers.Length).ToArray();
            PdfReport.DrawTable(page, ref y, headers, rows.Skip(p * perPage).Take(perPage), widths);
            pages.Add(page);
        }
        for (int i = 0; i < pages.Count; i++) PdfReport.AddPageNumber(pages[i], i + 1, pages.Count);
        PdfReport.Save(path, pages);
        foreach (var page in pages) page.Dispose();
    }
}
