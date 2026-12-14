using System.Diagnostics;
using System.Text;

namespace KLReader;

public partial class RawFrameForm : Form
{
    private readonly ModbusTcpClient _client;
    private bool _busy;
    private bool _suppressTrace;
    private int _lines;

    /// <summary>设计器实例化用无参构造。</summary>
    public RawFrameForm()
    {
        InitializeComponent();
        _client = new ModbusTcpClient();
        Append("设计器预览：原始报文调试窗口。");
    }


    public RawFrameForm(ModbusTcpClient client)
    {
        InitializeComponent();
        _client = client;
        _client.FrameTraced += OnFrameTraced;
        string dev = string.IsNullOrEmpty(_client.Host) ? "（未连接）" : $"{_client.Host}:{_client.Port}";
        Append($"设备：{dev}　从站：{_client.UnitId}　" + $"连接状态：{(_client.IsConnected ? "已连接" : "未连接")}");
        Append("提示：勾选「实时回收全部收发报文」后，测试1/测试2 的每一帧原始报文都会出现在下面。");
        Append(new string('─', 96));
    }

    private void BtnClearFrame_Click(object? sender, EventArgs e) => txtTx.Clear();
    private void BtnClear_Click(object? sender, EventArgs e) { txtLog.Clear(); _lines = 0; }
    private void BtnClose_Click(object? sender, EventArgs e) => Close();

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _client.FrameTraced -= OnFrameTraced;
        base.OnFormClosed(e);
    }

    // ================================================================ 发送
    private void OnPickTemplate(object? sender, EventArgs e)
    {
        txtTx.Text = cboTpl.SelectedIndex switch
        {
            0 => "01 03 00 00 00 02",
            1 => "01 03 00 32 00 10",
            2 => "01 04 00 00 00 02",
            3 => "01 06 00 00 00 01",
            4 => "01 10 00 00 00 02 04 00 01 00 02",
            5 => "01 03 00 00 00 7D",
            _ => txtTx.Text
        };
    }

    private async void OnSend(object? sender, EventArgs e)
    {
        if (_busy) return;

        if (!_client.IsConnected)
        {
            MessageBox.Show(this, "请先在主界面连接仪表。", "未连接",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        byte[]? bytes = FrameCodec.ParseHex(txtTx.Text);
        if (bytes is null || bytes.Length == 0)
        {
            MessageBox.Show(this,
                "报文格式不正确。请输入十六进制字节，支持三种写法：\n\n" +
                "  ① 传统报文（首字节为从站地址）：01 03 00 00 00 02\n" +
                "  ② 纯 PDU（不含从站地址）：      03 00 00 00 02\n" +
                "  ③ 完整 ADU（含 MBAP）：          00 01 00 00 00 06 01 03 00 00 00 02",
                "报文格式", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int repeat = (int)numRepeat.Value;
        _busy = true;
        btnSend.Enabled = false;
        Cursor = Cursors.WaitCursor;

        try
        {
            for (int i = 1; i <= repeat; i++)
            {
                if (!FrameCodec.TryBuildAdu(bytes, _client, out byte[] adu, out string form))
                {
                    Append("报文无法解析，已中止。");
                    break;
                }

                Append(new string('─', 96));
                Append($"手工发送 {i}/{repeat}　[{form}]");

                _suppressTrace = true;
                try
                {
                    Append($"TX → {FrameCodec.ToHex(adu)}");
                    string req = FrameCodec.DescribeRequest(adu);
                    if (req.Length > 0) Append($"       {req}");

                    var sw = Stopwatch.StartNew();
                    byte[] resp = await _client.SendRawAsync(adu);
                    sw.Stop();

                    Append($"RX ← {FrameCodec.ToHex(resp)}　({sw.Elapsed.TotalMilliseconds:F1} ms)");
                    string note = FrameCodec.DescribeResponse(resp);
                    if (note.Length > 0) Append($"       {note}");

                    lblStatus.Text = $"第 {i}/{repeat} 次发送完成，回包 {resp.Length} 字节，{sw.Elapsed.TotalMilliseconds:F1} ms";
                }
                catch (Exception ex)
                {
                    Append($"RX ✗ 无响应：{ex.Message}");
                    lblStatus.Text = "发送失败";
                    break;
                }
                finally
                {
                    _suppressTrace = false;
                }

                if (i < repeat) await Task.Delay(50);
            }
        }
        finally
        {
            _busy = false;
            btnSend.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    // ================================================================ 回收
    private void OnFrameTraced(FrameTrace t)
    {
        if (_suppressTrace || !chkTrace.Checked) return;

        if (IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action<FrameTrace>(OnFrameTraced), t); } catch { /* 窗口已关 */ }
            return;
        }

        string arrow = t.Direction == "TX" ? "→" : "←";
        string time = t.ElapsedMs > 0 ? $"　({t.ElapsedMs:F1} ms)" : "";
        Append($"{t.Direction} {arrow} {FrameCodec.ToHex(t.Adu)}{time}");

        string note = t.Direction == "TX"
            ? FrameCodec.DescribeRequest(t.Adu)
            : FrameCodec.DescribeResponse(t.Adu);
        if (note.Length > 0) Append($"       {note}");
    }

    // ================================================================ 日志
    private void Append(string text)
    {
        if (_lines > 6000)
        {
            // 只保留后半段，避免长时间测试把内存吃满
            var keep = txtLog.Lines;
            int start = keep.Length / 2;
            txtLog.Text = string.Join(Environment.NewLine, keep[start..]) + Environment.NewLine;
            _lines = keep.Length - start;
        }

        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {text}{Environment.NewLine}");
        _lines++;
        txtLog.SelectionStart = txtLog.TextLength;
        txtLog.ScrollToCaret();
    }

    private void OnSaveLog(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Title = "保存报文记录",
            Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
            FileName = $"KL_报文记录_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dlg.FileName, txtLog.Text, new UTF8Encoding(true));
            lblStatus.Text = $"已保存：{dlg.FileName}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"保存失败：{ex.Message}", "保存",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
