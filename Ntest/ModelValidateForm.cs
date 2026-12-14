using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using KLReader.Ntest;

namespace KLReader.Ntest;

public partial class ModelValidateForm : Form
{
    public ModelValidateForm()
    {
        InitializeComponent();
        LoadSample();
    }

    private void BtnBrowse_Click(object? sender, EventArgs e) => Browse();
    private void BtnSample_Click(object? sender, EventArgs e) => LoadSample();
    private void BtnValidate_Click(object? sender, EventArgs e) => RunValidation();
    private void Content_KeyUp(object? sender, KeyEventArgs e) => UpdateCursor();
    private void Content_MouseUp(object? sender, MouseEventArgs e) => UpdateCursor();

    private void SetStatus(string text, Color color) { statusLabel.Text = text; statusLabel.ForeColor = color; }

    private void UpdateCursor()
    {
        int line = content.GetLineFromCharIndex(content.SelectionStart) + 1;
        int col = content.SelectionStart - content.GetFirstCharIndexOfCurrentLine() + 1;
        cursor.Text = $"行 {line} / 列 {col}";
    }

    private void LoadSample()
    {
        try
        {
            string sampleExcel = ModelUi.SampleExcelPath();
            ModelBuilder.GenerateTemplateExcel(sampleExcel);
            var doc = ModelBuilder.FromSheet(XlsxReader.Read(sampleExcel)[0]);
            string path = ModelUi.SampleXmlPath();
            File.WriteAllText(path, ModelBuilder.GenerateXml(doc), new System.Text.UTF8Encoding(false));
            file.Text = path + "（内置示例）";
            LoadFileContent(path);
            RunValidation();
            SetStatus("已载入内置示例并完成校验", Color.FromArgb(22, 163, 74));
        }
        catch (Exception ex) { SetStatus("载入示例失败：" + ex.Message, Color.FromArgb(200, 100, 0)); }
    }

    private void LoadFileContent(string path)
    {
        content.Text = path.EndsWith(".ndd", StringComparison.OrdinalIgnoreCase)
            ? "(NDD 二进制文件，内容不直接显示)" : File.ReadAllText(path);
    }

    private void Browse()
    {
        using var dlg = new OpenFileDialog { Filter = "模型文件|*.xml;*.ndd|所有文件|*.*" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        file.Text = dlg.FileName;
        LoadFileContent(dlg.FileName);
        SetStatus("已选择待校验文件，点击「校验XML/NDD」开始", Color.DimGray);
    }

    private void RunValidation()
    {
        string path = file.Text.Replace("（内置示例）", "");
        if (!File.Exists(path)) { SetStatus("请先选择文件", Color.FromArgb(200, 100, 0)); return; }
        var report = NiicaValidator.Validate(path);
        tabs.SelectedIndex = 0;
        Color c = !report.XsdOk || !report.DeepOk ? Color.FromArgb(220, 38, 38)
            : report.Warnings.Count > 0 ? Color.FromArgb(200, 130, 0) : Color.FromArgb(22, 163, 74);
        overall.ForeColor = c;
        overall.Text = "总体结果：" + report.Summary;
        SetStatus(report.Summary, c);
        detail.Rows.Clear();
        detail.Rows.Add("XSD校验", report.XsdOk ? "通过" : "未通过");
        detail.Rows.Add("深度校验", !report.DeepExecuted ? "未执行" : report.DeepOk ? "通过" : "未通过");
        detail.Rows.Add("警告", report.Warnings.Count == 0 ? "无" : $"{report.Warnings.Count} 条");
        detail.Rows.Add("通用信息模型", !report.GenericModelChecked ? "未比对"
            : report.GenericModelOk ? "符合（T0）" : report.XsdOk ? "不符合" : "未比对");
        if (report.Errors.Count > 0)
        {
            detail.Rows.Add("【错误】", "");
            int i = 1;
            foreach (string e in report.Errors) detail.Rows.Add($"{i++}.", e);
        }
        if (report.Warnings.Count > 0)
        {
            detail.Rows.Add("【警告】", "");
            int i = 1;
            foreach (string w in report.Warnings) detail.Rows.Add($"{i++}.", w);
        }
        LogService.Info($"校验信息模型 {path}：{report.Summary}");
    }
}
