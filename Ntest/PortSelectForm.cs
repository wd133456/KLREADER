using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class PortSelectForm : Form
{
    public int Port { get; private set; }

    /// <summary>设计器实例化用无参构造。</summary>
    public PortSelectForm()
    {
        InitializeComponent();
        combo.Items.Add("502");
        combo.SelectedIndex = 0;
    }

    public PortSelectForm(IEnumerable<int> ports)
    {
        InitializeComponent();
        var list = ports.ToList();
        combo.Items.AddRange(list.Select(x => x.ToString()).ToArray());
        if (list.Count > 0) combo.SelectedIndex = 0;
    }

    private void Ok_Click(object? sender, EventArgs e) => Port = int.TryParse(combo.Text, out int p) ? p : -1;
}
