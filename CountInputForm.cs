namespace KLReader;

/// <summary>测试2 开始前的「轮数」弹窗。</summary>
public partial class CountInputForm : Form
{
    private readonly List<RegisterItem> _all;
    private readonly List<RegisterItem> _writable;
    public int Rounds { get; private set; }
    public RegisterItem? Target { get; private set; }

    /// <summary>设计器实例化用无参构造。</summary>
    public CountInputForm()
    {
        _all = [];
        _writable = [];
        InitializeComponent();
        lblDesc.Text = "1 轮 = 把当前模型里的寄存器各读写一遍。";
        txtRounds.Text = "10";
        cboScope.Items.Add("全部寄存器");
        cboScope.SelectedIndex = 0;
        lblNote.Text = "设计器预览。";
        UpdateTotal();
    }


    public CountInputForm(IReadOnlyList<RegisterItem> all, int writableCount, int defaultRounds)
    {
        InitializeComponent();
        _all = all.Where(x => x.Length > 0).ToList();
        _writable = _all.Where(x => x.FunctionCode == 0x03 && x.Access.Contains("RW")).ToList();

        lblDesc.Text = $"1 轮 = 把当前模型里的 {_all.Count} 条寄存器各读写一遍；" +
                       "按读写间隔持续循环，跑到设定轮数为止，过程中可随时点「停止测试2」。";
        txtRounds.Text = defaultRounds.ToString();
        cboScope.Items.Add($"全部寄存器（{_all.Count} 条，其中 {_writable.Count} 条可写）");
        foreach (var it in _writable)
        {
            string len = it.Length > 1 ? $"{it.Length} 字" : "1 字";
            string type = string.IsNullOrEmpty(it.DataType) ? "" : " " + it.DataType.ToUpperInvariant();
            cboScope.Items.Add($"仅 {it.Address}  {it.Name}  [{type.Trim()} RW {len}]");
        }
        cboScope.SelectedIndex = 0;
        lblNote.Text = _writable.Count > 0
            ? "可写寄存器按「原值回写 + 回读校验」测试，设备参数不变；不可写寄存器仅读取。"
            : "当前模型里没有可写寄存器（ACCESS=RW），本轮只做读取性能测试。";
        UpdateTotal();
        ActiveControl = txtRounds;
        txtRounds.SelectAll();
    }

    private int ScopeCount => cboScope.SelectedIndex <= 0 ? _all.Count : 1;
    private void TxtRounds_TextChanged(object? sender, EventArgs e) => UpdateTotal();
    private void CboScope_SelectedIndexChanged(object? sender, EventArgs e) => UpdateTotal();
    private void BtnOk_Click(object? sender, EventArgs e) => Confirm();

    private void UpdateTotal()
    {
        bool valid = int.TryParse(txtRounds.Text.Trim().Replace(",", ""), out int n) && n is > 0 and <= 1_000_000;
        if (valid)
        {
            lblTotal.Text = $"{n:N0} 轮 × {ScopeCount:N0} 条 = {n * (long)ScopeCount:N0} 次寄存器读写";
            lblTotalSub.Text = ScopeCount > 1
                ? "每轮把上述寄存器各读写一遍；可写寄存器另做「回写 + 回读校验」两个事务。"
                : "每轮只读写这 1 条寄存器，用于盯住单条反复压测。";
            lblTotal.ForeColor = Color.FromArgb(11, 92, 173);
        }
        else
        {
            lblTotal.Text = "请输入 1 ~ 1,000,000 之间的整数";
            lblTotalSub.Text = "轮数不合法时无法开始测试。";
            lblTotal.ForeColor = Color.FromArgb(185, 28, 28);
        }
    }

    private void Confirm()
    {
        string s = txtRounds.Text.Trim().Replace(",", "").Replace("，", "");
        if (!int.TryParse(s, out int n) || n < 1 || n > 1_000_000)
        {
            MessageBox.Show(this, "循环轮数必须是 1 ~ 1000000 之间的整数。", "轮数无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtRounds.Focus(); txtRounds.SelectAll(); return;
        }
        Rounds = n;
        Target = cboScope.SelectedIndex <= 0 ? null : _writable[cboScope.SelectedIndex - 1];
        DialogResult = DialogResult.OK;
        Close();
    }
}
