using System;
using System.IO;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class HelpForm : Form
{
    private readonly string _file = "";

    /// <summary>设计器实例化用无参构造。</summary>
    public HelpForm()
    {
        InitializeComponent();
        web.DocumentText = "<html><body><h3>帮助文档预览</h3></body></html>";
    }

    public HelpForm(string file, string title)
    {
        InitializeComponent();
        _file = file;
        Text = title;
        if (File.Exists(file)) web.Url = new Uri(file);
        else web.DocumentText = "<html><body><h3>说明文件不存在</h3></body></html>";
    }
}
