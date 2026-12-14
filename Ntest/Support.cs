using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace KLReader.Ntest;

/// <summary>历史测试记录（存储文件仍沿用 test_records.db 名称，内容为 JSON）。</summary>
public enum TestKind { Test1, Test2, Test3 }

public sealed class TestRecord
{
    public string Time { get; set; } = "";
    public string Kind { get; set; } = "";
    public Dictionary<string, string> Fields { get; set; } = [];
}

public static class TestRecordStore
{
    public static string Path => System.IO.Path.Combine(AppContext.BaseDirectory, "test_records.db");

    private static List<TestRecord> ReadAll()
    {
        try
        {
            return File.Exists(Path)
                ? JsonSerializer.Deserialize<List<TestRecord>>(File.ReadAllText(Path)) ?? []
                : [];
        }
        catch { return []; }
    }

    private static void WriteAll(List<TestRecord> records)
    {
        try { File.WriteAllText(Path, JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true })); }
        catch { /* ignore */ }
    }

    public static void Add(TestKind kind, Dictionary<string, string> fields)
    {
        var all = ReadAll();
        all.Add(new TestRecord { Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Kind = kind.ToString(), Fields = fields });
        WriteAll(all);
    }

    public static List<TestRecord> List(TestKind kind) => ReadAll()
        .Where(r => r.Kind == kind.ToString())
        .OrderByDescending(r => r.Time).ToList();

    public static void Clear(TestKind kind) => WriteAll(ReadAll().Where(r => r.Kind != kind.ToString()).ToList());

    public static string ToCsv(TestKind kind)
    {
        var rows = List(kind);
        var sb = new StringBuilder("\uFEFF");
        string[] keys = kind switch
        {
            TestKind.Test1 => ["测试时间", "仪表IP", "端口", "协议", "模型条目", "读写条目", "成功", "失败"],
            TestKind.Test2 => ["测试时间", "仪表IP", "端口", "协议", "允许时延(ms)", "读写总次数", "测试用时(s)", "成功", "失败", "超时次数", "成功率(%)", "超时率(%)", "时延均值(ms)", "时延标准差(ms)", "时延最小(ms)", "时延最大(ms)"],
            _ => ["测试时间", "仪表IP", "端口", "协议", "输出电压均值", "负载电流均值", "负载功耗均值", "信噪比均值", "测试次数"]
        };
        sb.AppendLine(string.Join(',', keys));
        foreach (var r in rows)
            sb.AppendLine(string.Join(',', keys.Select(k => Csv(r.Fields.GetValueOrDefault(k, r.Time == k ? r.Time : "")))));
        return sb.ToString();
    }

    private static string Csv(string s) => s.Contains(',') || s.Contains('"') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
}

/// <summary>.ncg 仪表测试配置。</summary>
public sealed class NcgConfig
{
    public string Ip { get; set; } = "127.0.0.1";
    public string Port { get; set; } = "502";
    public string Protocol { get; set; } = "Modbus TCP";
    public string Slave { get; set; } = "1";
    public string Timeout { get; set; } = "3";
    public string Interval { get; set; } = "100";
    public string ByteOrder { get; set; } = "BIG";
    public string WordOrder { get; set; } = "BIG";
    public string ModelPath { get; set; } = "";
    public string CertDir { get; set; } = "";
    public string ModelXml { get; set; } = "";

    public static NcgConfig Load(string path) =>
        JsonSerializer.Deserialize<NcgConfig>(File.ReadAllText(path)) ?? new NcgConfig();

    public void Save(string path) =>
        File.WriteAllText(path, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
}

/// <summary>运行日志与用户操作日志。</summary>
public static class LogService
{
    public static void Info(string message)
    {
        try
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "log");
            Directory.CreateDirectory(dir);
            string day = DateTime.Now.ToString("yyyyMMdd");
            File.AppendAllText(Path.Combine(dir, $"test{day}.log"),
                $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            File.AppendAllText(Path.Combine(dir, $"user_activity_{day}.log"),
                $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch { /* ignore */ }
    }

    public static string LogDirectory => Path.Combine(AppContext.BaseDirectory, "log");
}

/// <summary>用 GDI+ 排版页面、再封装为 PDF（纯 BCL，中文由系统字体渲染）。</summary>
public static class PdfReport
{
    private static readonly Font TitleFont = new("Microsoft YaHei UI", 18F, FontStyle.Bold);
    private static readonly Font HeadFont = new("Microsoft YaHei UI", 10F, FontStyle.Bold);
    private static readonly Font BodyFont = new("Microsoft YaHei UI", 9F);

    public static Bitmap NewPage(bool landscape)
    {
        var bmp = new Bitmap(landscape ? 1123 : 794, landscape ? 794 : 1123);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        return bmp;
    }

    public static void DrawHeader(Bitmap page, string title, string subtitle, string? logoPath = null)
    {
        using var g = Graphics.FromImage(page);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.DrawString("KLReader", new Font("Arial", 13F, FontStyle.Bold), Brushes.RoyalBlue, page.Width - 112, 14);
        if (!string.IsNullOrEmpty(logoPath) && File.Exists(logoPath))
        {
            try { using var img = Image.FromFile(logoPath); g.DrawImage(img, page.Width - 90, 12, 70, 40); } catch { /* ignore */ }
        }
        g.DrawString(title, TitleFont, Brushes.Black, 40, 30);
        g.DrawString(subtitle, BodyFont, Brushes.DimGray, 42, 70);
        g.DrawLine(Pens.Silver, 40, 94, page.Width - 40, 94);
    }

    public static void DrawLines(Bitmap page, ref int y, IEnumerable<string> lines)
    {
        using var g = Graphics.FromImage(page);
        foreach (string line in lines)
        {
            if (y > page.Height - 70) break;
            g.DrawString(line, BodyFont, Brushes.Black, 42, y);
            y += 22;
        }
    }

    public static void DrawTable(Bitmap page, ref int y, string[] headers, IEnumerable<string[]> rows,
                                 int[]? widths = null)
    {
        using var g = Graphics.FromImage(page);
        widths ??= Enumerable.Repeat((page.Width - 84) / Math.Max(1, headers.Length), headers.Length).ToArray();
        int x = 42;
        for (int i = 0; i < headers.Length; i++)
        {
            g.FillRectangle(Brushes.WhiteSmoke, x, y, widths[i], 26);
            g.DrawRectangle(Pens.Gray, x, y, widths[i], 26);
            g.DrawString(headers[i], HeadFont, Brushes.Black, x + 3, y + 6);
            x += widths[i];
        }
        y += 26;
        foreach (var row in rows)
        {
            if (y > page.Height - 90) break;
            x = 42;
            int h = 24;
            for (int i = 0; i < headers.Length; i++)
            {
                string text = i < row.Length ? row[i] : "";
                g.DrawRectangle(Pens.LightGray, x, y, widths[i], h);
                g.DrawString(Wrap(g, text, BodyFont, widths[i] - 6).ToString(), BodyFont, Brushes.Black, x + 3, y + 3);
                x += widths[i];
            }
            y += h;
        }
    }

    private static string Wrap(Graphics g, string text, Font font, float maxWidth)
    {
        if (string.IsNullOrEmpty(text)) return "";
        var sb = new StringBuilder();
        var line = new StringBuilder();
        foreach (char c in text)
        {
            if (c == '\n') { sb.AppendLine(line.ToString()); line.Clear(); continue; }
            if (g.MeasureString(line.ToString() + c, font).Width > maxWidth && line.Length > 0)
            { sb.AppendLine(line.ToString()); line.Clear(); }
            line.Append(c);
        }
        sb.Append(line);
        return sb.ToString();
    }

    /// <summary>把位图页写成 PDF；每页底部居中写“页码/总页数”。</summary>
    public static void Save(string path, IReadOnlyList<Bitmap> pages)
    {
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms, Encoding.ASCII, true);
        w.Write(Encoding.ASCII.GetBytes("%PDF-1.4\n"));
        var offsets = new List<int>();
        int objId = 1;
        int pagesId = 2;
        int contentStartId = 3;
        int imageStartId = contentStartId + pages.Count;
        int fontId = imageStartId + pages.Count;

        void Begin(int id) { offsets.Add((int)ms.Position); w.Write(Encoding.ASCII.GetBytes($"{id} 0 obj\n")); }
        void End() => w.Write(Encoding.ASCII.GetBytes("endobj\n"));

        Begin(objId++); w.Write(Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>\n")); End();
        Begin(pagesId);
        var kids = string.Join(' ', Enumerable.Range(0, pages.Count).Select(i => $"{contentStartId + i * 2} 0 R"));
        w.Write(Encoding.ASCII.GetBytes($"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>\n")); End();

        for (int i = 0; i < pages.Count; i++)
        {
            int pageObj = contentStartId + i * 2;
            int contentObj = pageObj + 1;
            int imageObj = imageStartId + i;
            Begin(pageObj);
            w.Write(Encoding.ASCII.GetBytes(
                $"<< /Type /Page /Parent {pagesId} 0 R /MediaBox [0 0 595 842] " +
                $"/Resources << /XObject << /Im0 {imageObj} 0 R >> >> /Contents {contentObj} 0 R >>\n"));
            End();

            byte[] jpeg;
            using (var jms = new MemoryStream())
            {
                pages[i].Save(jms, ImageFormat.Jpeg);
                jpeg = jms.ToArray();
            }
            Begin(imageObj);
            w.Write(Encoding.ASCII.GetBytes(
                $"<< /Type /XObject /Subtype /Image /Width {pages[i].Width} /Height {pages[i].Height} " +
                $"/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\nstream\n"));
            w.Write(jpeg);
            w.Write(Encoding.ASCII.GetBytes("\nendstream\n")); End();

            string content = "q 595 0 0 842 0 0 cm /Im0 Do Q\n";
            Begin(contentObj);
            w.Write(Encoding.ASCII.GetBytes($"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}endstream\n"));
            End();
        }

        Begin(fontId); w.Write(Encoding.ASCII.GetBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\n")); End();
        int xref = (int)ms.Position;
        w.Write(Encoding.ASCII.GetBytes($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n"));
        foreach (int off in offsets) w.Write(Encoding.ASCII.GetBytes($"{off:0000000000} 00000 n \n"));
        w.Write(Encoding.ASCII.GetBytes($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n"));
        w.Flush();
        File.WriteAllBytes(path, ms.ToArray());
    }

    public static void AddPageNumber(Bitmap page, int index, int total)
    {
        using var g = Graphics.FromImage(page);
        string text = $"{index}/{total}";
        var size = g.MeasureString(text, BodyFont);
        g.DrawString(text, BodyFont, Brushes.DimGray, (page.Width - size.Width) / 2, page.Height - 28);
    }
}

/// <summary>通用次数输入对话框（测试2/测试3）。</summary>
public static class CountDialog
{
    public static int? Ask(Form owner, int defaultValue, int min, int max, string title)
    {
        using var form = new Form
        {
            Text = title, Size = new Size(360, 150), StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false
        };
        var label = new Label { Location = new Point(20, 22), AutoSize = true, Text = $"读取次数（{min}~{max}）：" };
        var box = new NumericUpDown { Location = new Point(150, 18), Size = new Size(170, 28),
            Minimum = min, Maximum = max, Value = Math.Clamp(defaultValue, min, max) };
        var ok = new Button { Text = "确定", DialogResult = DialogResult.OK, Location = new Point(100, 70), Size = new Size(90, 30) };
        var cancel = new Button { Text = "取消", DialogResult = DialogResult.Cancel, Location = new Point(200, 70), Size = new Size(90, 30) };
        ok.Click += (_, _) =>
        {
            if (box.Value < min || box.Value > max)
            { MessageBox.Show(form, $"请输入 {min}~{max} 之间的次数。", "输入无效", MessageBoxButtons.OK, MessageBoxIcon.Warning); form.DialogResult = DialogResult.None; }
        };
        form.Controls.AddRange([label, box, ok, cancel]);
        form.AcceptButton = ok; form.CancelButton = cancel;
        return form.ShowDialog(owner) == DialogResult.OK ? (int)box.Value : null;
    }
}
