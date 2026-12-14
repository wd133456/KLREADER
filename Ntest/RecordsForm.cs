using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace KLReader.Ntest;

/// <summary>测试记录查看窗口：导出 CSV、清空、关闭。</summary>
public partial class RecordsForm : Form
{
    private readonly TestKind _kind;

    /// <summary>设计器实例化用无参构造。</summary>
    public RecordsForm()
    {
        InitializeComponent();
        _kind = TestKind.Test1;
        Text = "测试记录 - Test1";
    }

    public RecordsForm(TestKind kind)
    {
        InitializeComponent();
        _kind = kind;
        Text = $"测试记录 - {kind}";
        var records = TestRecordStore.List(kind);
        string[] keys = records.SelectMany(r => r.Fields.Keys).Distinct().ToArray();
        foreach (string k in keys) grid.Columns.Add(k, k);
        foreach (var r in records)
        {
            int n = grid.Rows.Add();
            for (int i = 0; i < keys.Length; i++) grid.Rows[n].Cells[i].Value = r.Fields.GetValueOrDefault(keys[i], r.Time);
        }
        if (records.Count > 0) grid.Rows[0].HeaderCell.Value = "最新";
        count.Text = $"记录数：{records.Count}";
    }

    private void Export_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = $"{_kind}_records.csv" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dlg.FileName, TestRecordStore.ToCsv(_kind), new UTF8Encoding(true));
        MessageBox.Show(this, "记录已导出。", "导出记录", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Clear_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "确定清空该类记录？清空后不可恢复。", "清空记录",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        TestRecordStore.Clear(_kind);
        grid.Rows.Clear(); count.Text = "记录数：0";
    }

    private void Close_Click(object? sender, EventArgs e) => Close();
}
