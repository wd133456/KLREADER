using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();
        info.Text = "KLReader - 仪表测试工具\n版本：2.5.0\n\n当前日志文件目录：\n" + LogService.LogDirectory;
    }

    private void Open_Click(object? sender, EventArgs e)
    {
        Directory.CreateDirectory(LogService.LogDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", LogService.LogDirectory) { UseShellExecute = true });
    }

    private void Ok_Click(object? sender, EventArgs e) => Close();
}
