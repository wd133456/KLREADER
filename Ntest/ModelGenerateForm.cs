using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using KLReader.Ntest;

namespace KLReader.Ntest;

public partial class ModelGenerateForm : Form
{
    private IReadOnlyList<XlsxSheet> _loaded = [];
    private string _xml = "";
    private byte[]? _ndd;

    public ModelGenerateForm()
    {
        InitializeComponent();
        sheets.Items.Add("请先选择 Excel 文件");
        sheets.SelectedIndex = 0;
        LoadSample();
    }

    private void BtnBrowse_Click(object? sender, EventArgs e) => Browse();
    private void BtnTemplate_Click(object? sender, EventArgs e) => SaveTemplate();
    private void BtnGenXml_Click(object? sender, EventArgs e) => GenerateXml();
    private void BtnSaveXml_Click(object? sender, EventArgs e) => SaveXml();
    private void BtnGenNdd_Click(object? sender, EventArgs e) => GenerateNdd();
    private void BtnSaveNdd_Click(object? sender, EventArgs e) => SaveNdd();

    private void SetStatus(string text, Color color) { statusLabel.Text = text; statusLabel.ForeColor = color; }

    private void SaveTemplate()
    {
        using var dlg = new SaveFileDialog { Filter = "Excel 工作簿|*.xlsx", FileName = "附件1-仪表信息模型模板.xlsx" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        ModelBuilder.GenerateTemplateExcel(dlg.FileName);
        SetStatus($"模板已生成：{dlg.FileName}", Color.FromArgb(22, 163, 74));
    }

    private void LoadSample()
    {
        try
        {
            string path = ModelUi.SampleExcelPath();
            ModelBuilder.GenerateTemplateExcel(path);
            _loaded = XlsxReader.Read(path);
            source.Text = path + "（内置示例）";
            sheets.Items.Clear();
            sheets.Items.AddRange(_loaded.Select(s => (object)s.Name).ToArray());
            sheets.SelectedIndex = 0;
            GenerateXml();
            SetStatus("已载入内置示例模板，可直接生成/保存 XML 与 NDD", Color.FromArgb(22, 163, 74));
        }
        catch (Exception ex) { SetStatus("载入示例失败：" + ex.Message, Color.FromArgb(200, 100, 0)); }
    }

    private void Browse()
    {
        using var dlg = new OpenFileDialog { Filter = "Excel 工作簿|*.xlsx;*.xlsm|所有文件|*.*" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _loaded = XlsxReader.Read(dlg.FileName);
            source.Text = dlg.FileName;
            sheets.Items.Clear();
            sheets.Items.AddRange(_loaded.Select(s => (object)s.Name).ToArray());
            sheets.SelectedIndex = 0;
            SetStatus($"已加载 {_loaded.Count} 张工作表", Color.FromArgb(22, 163, 74));
            LogService.Info($"加载 Excel 模型源：{dlg.FileName}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "加载Excel文件失败：" + ex.Message, "生成信息模型", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("加载Excel文件失败", Color.FromArgb(200, 100, 0));
        }
    }

    private ModelDocument? CurrentDocument()
    {
        if (_loaded.Count == 0 || sheets.SelectedIndex < 0 || sheets.SelectedIndex >= _loaded.Count)
        { SetStatus("请先选择 Excel 文件与工作表", Color.FromArgb(200, 100, 0)); return null; }
        return ModelBuilder.FromSheet(_loaded[sheets.SelectedIndex]);
    }

    private void GenerateXml()
    {
        var doc = CurrentDocument();
        if (doc is null) return;
        if (doc.Points.Count == 0) { SetStatus("生成失败：未识别到有效数据点", Color.FromArgb(200, 100, 0)); return; }
        _xml = ModelBuilder.GenerateXml(doc);
        preview.Text = _xml;
        SetStatus($"XML 已生成，共 {doc.Points.Count} 个数据点，点击「保存XML」保存", Color.FromArgb(22, 163, 74));
    }

    private void SaveXml()
    {
        if (_xml.Length == 0) { SetStatus("请先生成 XML", Color.FromArgb(200, 100, 0)); return; }
        using var dlg = new SaveFileDialog { Filter = "XML 文件|*.xml", FileName = "model.xml" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dlg.FileName, _xml, new System.Text.UTF8Encoding(false));
        SetStatus($"XML 已保存：{dlg.FileName}", Color.FromArgb(22, 163, 74));
    }

    private void GenerateNdd()
    {
        if (_xml.Length == 0) GenerateXml();
        if (_xml.Length == 0) return;
        _ndd = ModelBuilder.CompileNdd(_xml);
        preview.Text = $"NDD 已生成，长度 {_ndd.Length} 字节（magic: NDD1）。点击「保存NDD」保存。";
        SetStatus("NDD 已生成，点击「保存NDD」保存", Color.FromArgb(22, 163, 74));
    }

    private void SaveNdd()
    {
        if (_ndd is null) { SetStatus("请先生成 NDD", Color.FromArgb(200, 100, 0)); return; }
        using var dlg = new SaveFileDialog { Filter = "NDD 文件|*.ndd", FileName = "model.ndd" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllBytes(dlg.FileName, _ndd);
        SetStatus($"NDD 已保存：{dlg.FileName}", Color.FromArgb(22, 163, 74));
    }
}


