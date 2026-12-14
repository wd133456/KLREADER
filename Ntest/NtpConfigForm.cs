using System;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Windows.Forms;

namespace KLReader.Ntest;

public partial class NtpConfigForm : Form
{
    private static string ConfigPath => Path.Combine(AppContext.BaseDirectory, "ntp_server.json");
    public string Servers { get; private set; } = "";

    public NtpConfigForm()
    {
        InitializeComponent();
    }

    private void NtpConfigForm_Load(object? sender, EventArgs e) => LoadCurrent();

    private void Ok_Click(object? sender, EventArgs e)
    {
        string a = first.Text.Trim(), b = second.Text.Trim();
        if (!Valid(a) || !Valid(b))
        {
            MessageBox.Show(this, "请填写合法的 IPv4 地址，或留空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }
        Servers = string.Join(", ", new[] { a, b }.Where(x => x.Length > 0));
        try
        {
            File.WriteAllText(ConfigPath, JsonSerializer.Serialize(new[] { a, b }.Where(x => x.Length > 0).ToArray(),
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) { MessageBox.Show(this, "写入 ntp_server.json 失败：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void LoadCurrent()
    {
        try
        {
            if (!File.Exists(ConfigPath)) return;
            using var doc = JsonDocument.Parse(File.ReadAllText(ConfigPath));
            var items = doc.RootElement.ValueKind == JsonValueKind.Array
                ? doc.RootElement.EnumerateArray().ToList()
                : doc.RootElement.TryGetProperty("servers", out var arr) && arr.ValueKind == JsonValueKind.Array
                    ? arr.EnumerateArray().ToList()
                    : [];
            var texts = items.Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToList();
            if (texts.Count > 0) first.Text = texts[0];
            if (texts.Count > 1) second.Text = texts[1];
        }
        catch { }
    }

    private static bool Valid(string text) =>
        text.Length == 0 || (IPAddress.TryParse(text, out var ip) && ip.AddressFamily == AddressFamily.InterNetwork);
}
