using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class NicSelectForm : Form
{
    public NicInfo? Selected { get; private set; }
    private readonly List<NicInfo> _nics;

    /// <summary>设计器实例化用无参构造。</summary>
    public NicSelectForm()
    {
        InitializeComponent();
        _nics = [];
    }

    public NicSelectForm(IEnumerable<NicInfo> nics)
    {
        InitializeComponent();
        _nics = nics.ToList();
        foreach (var n in nics) grid.Rows.Add(n.Nic.Name, n.Address, n.Mask, "本地网段");
        if (grid.Rows.Count > 0) grid.Rows[0].Selected = true;
    }

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) Accept(); }
    private void Ok_Click(object? sender, EventArgs e) => Accept();

    private void Accept()
    {
        int i = grid.CurrentRow?.Index ?? -1;
        if (i < 0) return;
        string name = grid.Rows[i].Cells[0].Value?.ToString() ?? "";
        Selected = _nics.FirstOrDefault(n => n.Nic.Name == name);
    }
}
