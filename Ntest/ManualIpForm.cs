using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class ManualIpForm : Form
{
    public string Ip { get; private set; } = "";

    /// <summary>设计器实例化用无参构造。</summary>
    public ManualIpForm()
    {
        InitializeComponent();
        box.Text = "119.188.71.47";
    }

    public ManualIpForm(string last)
    {
        InitializeComponent();
        box.Text = string.IsNullOrEmpty(last) ? "119.188.71.47" : last;
        Ip = last;
    }

    private void Ok_Click(object? sender, EventArgs e)
    {
        if (!IPAddress.TryParse(box.Text, out var ip) || ip.AddressFamily != AddressFamily.InterNetwork)
        { MessageBox.Show(this, "请输入合法的 IPv4 地址。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); DialogResult = DialogResult.None; return; }
        Ip = ip.ToString();
    }
}
