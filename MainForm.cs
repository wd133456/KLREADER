using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using KLReader.Ntest;

namespace KLReader;

public partial class MainForm : Form
{
    private readonly ModbusTcpClient _client = new();

    /// <summary>当前寄存器表（来自选中的 XML，或内置默认地图）。</summary>
    private List<RegisterItem> _model = new(RegisterMap.All);
    private string _modelSource = "内置默认地图";

    /// <summary>最近一次测试结果，供「保存」使用。</summary>
    private List<RegisterRow> _lastRows = new();

    private bool _busy;

    // 测试2 确定性周期读写参数与计数
    private bool _deterministic;
    private int _detCycleMs = 100, _detTimeoutMs = 80, _detDebounce = 5, _detTimeouts, _detSlips;

    // ---------------------------------------------------------------- 测试2（读写性能）
    private readonly List<(Label Value, Label Unit)> _cards = new();

    private CancellationTokenSource? _perfCts;
    private bool _perfRunning;
    private int _lastPerfCount = 10;
    private RegisterItem? _perfTarget;
    private PerfRunSummary? _perfSummary;
    private PerfStats _perfStats = new();
    private readonly List<PerfRow> _perfRows = new();
    private readonly List<PerfRow> _perfPending = new();
    private bool _perfByteLittle;
    private bool _perfWordLittle;
    private int _perfAllowMs = 500;
    private DataGridViewColumn colPerfStatus = null!;

    // 报告用的过程数据
    private readonly Dictionary<RegisterItem, PerfItemStat> _perfItemStats = new();
    private readonly List<RoundTrend> _perfRounds = new();
    private readonly List<PerfRow> _perfFailures = new();
    private const int MaxReportFailures = 500;
    private bool _perfFailuresTruncated;
    private DateTime _perfStartedAt;
    private string _perfReportPath = "";

    // ---------------------------------------------------------------- 测试3（物理性能）

    /// <summary>测试3 的 8 张物理性能卡片（控件对：数值 + 单位）。</summary>
    private readonly List<(Label Value, Label Unit)> _physCards = new();

    /// <summary>卡片 ID → 卡片下标，用于按配置顺序填值。</summary>
    private readonly Dictionary<string, int> _physCardIndex = new();
    private DataGridViewColumn colT3Status = null!;

    /// <summary>测试3 的明细行（独立于测试2，避免互相覆盖）。</summary>
    private readonly List<PhysRow> _physRows = new();

    /// <summary>测试3 最近一次的物理性能结果，供「保存测试3」使用。</summary>
    private PhysRunResult? _physResult;

    /// <summary>物理性能卡片配置（来自 t3_physical.json，启动时载入，可编辑后重读）。</summary>
    private PhysicalMetricsFile _physConfig = PhysicalMetricsLoader.Load();

    /// <summary>测试3 正在进行中时置位，防止重复点击。</summary>
    private bool _t3Running;
    private CancellationTokenSource? _t3Cts;

    /// <summary>最近一次测试3 的 Modbus 事务是否成功（供「网络连接状态」卡）。</summary>
    private bool _t3LastTxOk;

    /// <summary>通信日志区默认高度（约三行日志）。</summary>

    private readonly bool _isChild;

    private Panel _viewHost => viewHost;
    private ToolStrip _viewNav => viewNav;
    private Control? _activeView;

    /// <summary>
    /// 默认构造：必须走完整初始化，否则窗体只有控件外壳——事件没挂、卡片引用为空、
    /// viewHost 没挂到窗体上，表现为「测试2/测试3 布局错乱、菜单点了没反应」。
    /// </summary>
    public MainForm() : this(false) { }

    public MainForm(bool isChild)
    {
        _isChild = isChild;
        InitializeComponent();
        MinimumSize = new Size(1250, 660);   // 再窄“测试”按钮会换行、配置行会被裁，这里兜住

        // 设计器里只呈现 InitializeComponent 画好的静态控件：
        // 不挂 viewHost（它会以 Dock=Fill 盖住整块设计画布），也不注册运行时事件。
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        InitUi();
        if (_isChild)
        {
            Text = "KLReader - 仪表测试工具 - 仪表#2";
            btnTest3.Enabled = false;
        }
    }

    // ================================================================ 初始化
    private void InitUi()
    {
        // 功能视图宿主在运行时挂载（避免设计器中被 Dock=Fill 的它遮挡整个设计画布）
        Controls.Add(viewHost);
        viewHost.BringToFront();

        // 静态设计器控件 → 运行时卡片/状态列引用映射
        _cards.Clear();
        for (int i = 1; i <= 12; i++)
        {
            var val = Controls.Find($"lblPerfVal{i}", true).FirstOrDefault() as Label;
            var unit = Controls.Find($"lblPerfUnit{i}", true).FirstOrDefault() as Label;
            if (val is not null && unit is not null) _cards.Add((val, unit));
        }
        _physCards.Clear();
        for (int i = 1; i <= 8; i++)
        {
            var val = Controls.Find($"lblT3Val{i}", true).FirstOrDefault() as Label;
            var unit = Controls.Find($"lblT3Unit{i}", true).FirstOrDefault() as Label;
            if (val is not null && unit is not null) _physCards.Add((val, unit));
        }
        for (int i = 0; i < _physConfig.Cards.Count && i < _physCards.Count; i++)
            _physCardIndex[_physConfig.Cards[i].Id] = i;
        colPerfStatus = colPerf9;
        colT3Status = colT310;

        cboIp.Items.AddRange(["10.8.1.158", "192.168.1.10"]);
        cboIp.Text = "10.8.1.158";

        cboProto.Items.AddRange(["Modbus TCP", "Modbus TCP Security"]);
        cboProto.SelectedIndex = 0;

        cboByteOrder.Items.AddRange(["BIG", "LITTLE"]);
        cboByteOrder.SelectedIndex = 0;

        cboWordOrder.Items.AddRange(["BIG", "LITTLE"]);
        cboWordOrder.SelectedIndex = 0;

        chkDeterministicCycle.CheckedChanged += (_, _) => txtCycle.Enabled = chkDeterministicCycle.Checked;
        btnConnect.Click += OnConnectClick;
        btnBrowseModel.Click += OnBrowseModel;
        btnParseXml.Click += OnParseModel;
        btnSaveModel.Click += OnSaveModelXml;
        btnBrowseCert.Click += OnBrowseCert;

        btnTest1.Click += OnTest1;
        btnSave1.Click += (_, _) => SavePdf(1);
        btnTest2.Click += OnTest2Click;
        btnTest3.Click += OnTest3;
        btnSave2.Click += (_, _) => SavePdf(2);
        btnSave3.Click += (_, _) => SavePdf(3);
        btnWeb.Click += OnOpenWeb;

        menuVerifyModel.Click += OnParseModel;
        menuTest1.Click += (_, _) => RestoreMainView();   // “仪表性能测试”=回到主窗口性能测试页
        menuRawFrame.Click += OnOpenRawFrame;
        menuClearLog.Click += (_, _) => txtLog.Clear();
        menuExit.Click += (_, _) => Close();
        menuAbout.Click += OnAbout;

        cboIp.DropDown += (_, _) =>
        {
            string current = cboIp.Text;
            cboIp.Items.Clear();
            cboIp.Items.AddRange(IpListStore.PublishedItems().ToArray());
            if (!cboIp.Items.Contains(current)) cboIp.Items.Insert(0, current);
        };

        HookNumberBoxes();

        pnlTrack.SizeChanged += (_, _) => SetProgress(0);

        // 恢复原 Build* 方法中的行为逻辑（控件本身已静态化在 Designer）
        chkMergeRead.Text = "合并连续地址读取";
        var tip = new ToolTip();
        tip.SetToolTip(chkMergeRead, "勾选后合并同段寄存器为一次读取，减少 Modbus 事务次数。");
        tip.SetToolTip(chkDeterministicCycle, "固定周期读写：周期 T、超时 0.8×T、5 次防抖，单事务在途。");
        tip.SetToolTip(lblInterval, "读写间隔 (ms)：普通模式下两条寄存器读写之间等待的时间。");
        tip.SetToolTip(lblCycle, "固定读写间隔 (ms)：勾选确定性周期读写后每次读写严格按此间隔发起（10~2000 ms）。");

        dgv2.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv2.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv2.Columns[5].DefaultCellStyle.Font = new Font("Consolas", 9F);
        dgv2.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv2.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgv2.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv3.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv3.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv3.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv3.Columns[6].DefaultCellStyle.Font = new Font("Consolas", 9F);
        dgv3.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv3.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgv3.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        if (_isChild)
        {
            menuNew.Enabled = menuOpenCfg.Enabled = menuSaveCfg.Enabled = menuSaveAs.Enabled = false;
            menuModel.Enabled = false;
            menuAccess.Enabled = false;
            menuExit.Enabled = false;
        }

        StyleResultGrid();
    }

    private void BtnReport_Click(object? sender, EventArgs e) => OpenLastReport();

    private void MenuNew_Click(object? sender, EventArgs e) => new MainForm(true).Show();
    private void MenuOpenCfg_Click(object? sender, EventArgs e) => OpenConfig();
    private void MenuSaveCfg_Click(object? sender, EventArgs e) => SaveConfig(false);
    private void MenuSaveAs_Click(object? sender, EventArgs e) => SaveConfig(true);
    private void MenuRecord1_Click(object? sender, EventArgs e) => new RecordsForm(TestKind.Test1).Show(this);
    private void MenuRecord2_Click(object? sender, EventArgs e) => new RecordsForm(TestKind.Test2).Show(this);
    private void MenuRecord3_Click(object? sender, EventArgs e) => new RecordsForm(TestKind.Test3).Show(this);
    private void MenuGenModel_Click(object? sender, EventArgs e) => ShowFeatureView(new ModelGenerateForm(), "生成信息模型");
    private void MenuValidateModel_Click(object? sender, EventArgs e) => ShowFeatureView(new ModelValidateForm(), "校验信息模型");
    private void MenuVerifySaveXml_Click(object? sender, EventArgs e) => VerifyAndSaveXml();
    private void MenuAccess_Click(object? sender, EventArgs e)
    {
        if (!_isChild) ShowFeatureView(new AccessTestForm(), "仪表接入测试");
    }
    private void MenuHelpDoc_Click(object? sender, EventArgs e) => OpenHelp();
    private void MenuOpenReport_Click(object? sender, EventArgs e) => OpenLastReport();
    private void ViewNavBack_Click(object? sender, EventArgs e) => RestoreMainView();

    private void SetMainControlsVisible(bool visible)
    {
        pnlConfig.Visible = visible;
        pnlTest.Visible = visible;
        pnlResult.Visible = visible;
        splitMain.Visible = visible;
    }

    private void ShowFeatureView(Control view, string title)
    {
        SetMainControlsVisible(false);
        if (_activeView is not null) _activeView.Dispose();
        _viewHost.Controls.Clear();
        _activeView = view;
        view.Dock = DockStyle.Fill;
        if (view is Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.StartPosition = FormStartPosition.Manual;
            form.ShowInTaskbar = false;
        }
        _viewHost.Controls.Add(view);
        _viewHost.Controls.Add(_viewNav);
        _viewHost.Visible = true;
        if (view is Form embedded) { embedded.Show(); embedded.PerformLayout(); }
        _viewHost.PerformLayout();
        Text = $"KLReader - {title}";
        if (_backItem is not null) _backItem.Enabled = true;
        SetStatus($"已进入：{title}");
    }

    private void RestoreMainView()
    {
        if (_activeView is null) return;
        _activeView.Dispose();
        _activeView = null;
        _viewHost.Controls.Clear();
        _viewHost.Visible = false;
        SetMainControlsVisible(true);
        Text = _isChild ? "KLReader - 仪表测试工具 - 仪表#2" : "KLReader - 仪表测试工具";
        if (_backItem is not null) _backItem.Enabled = false;
        SetStatus("就绪");
    }

    private static FlowLayoutPanel NewRow(int height) => new()
    {
        Dock = DockStyle.Top,
        Height = height,
        WrapContents = false,
        Padding = new Padding(10, 4, 10, 0),
        Margin = Padding.Empty
    };

    /// <summary>
    /// 往行里放控件：标签/复选框按文字实际宽度排（不留空白），输入类控件用给定宽度。
    /// 所有控件右间距统一 8px，标签加一点上边距，与 23/25 高的输入框视觉对齐。
    /// </summary>
    private void Place(FlowLayoutPanel row, Control control, int width)
    {
        if (control == lblLink || control is not (Label or CheckBox))
        {
            control.AutoSize = false;
            control.Width = width;
            control.Margin = new Padding(0, 0, 8, 0);
        }
        else
        {
            control.AutoSize = true;
            control.Margin = new Padding(0, control is CheckBox ? 5 : 6, 8, 0);
        }
        row.Controls.Add(control);
    }

    private void SavePdf(int testNo)
    {
        string name = testNo switch { 1 => "测试1", 2 => "测试2", _ => "测试3" };
        using var dlg = new SaveFileDialog { Filter = "PDF 文件|*.pdf", FileName = $"KLReader_{name}_报告.pdf" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        string ip = cboIp.Text.Trim(), port = txtPort.Text.Trim(), proto = cboProto.Text;
        try
        {
            if (testNo == 1)
            {
                if (_lastRows.Count == 0) { MessageBox.Show(this, "请先运行测试1。", "保存报告", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                ReportExporter.SaveTest1(dlg.FileName, _lastRows, cboIp.Text, ip, port, proto);
            }
            else if (testNo == 2)
            {
                if (_perfSummary is null) { MessageBox.Show(this, "请先运行测试2。", "保存报告", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                ReportExporter.SaveTest2(dlg.FileName, _perfSummary, _perfStats, _perfRows, ip, port, proto,
                    _deterministic, _detCycleMs, _detTimeoutMs, _detDebounce, _detTimeouts, _detSlips);
            }
            else
            {
                if (_physResult is null) { MessageBox.Show(this, "请先运行测试3。", "保存报告", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                ReportExporter.SaveTest3(dlg.FileName, _physResult, ip, port, proto);
            }
            SetStatus($"{name} 报告已保存：{dlg.FileName}");
            LogService.Info($"保存{name} PDF 报告：{dlg.FileName}");
            Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
        catch (Exception ex) { MessageBox.Show(this, "保存报告失败：" + ex.Message, "保存报告", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void OpenHelp()
    {
        string local = Path.Combine(AppContext.BaseDirectory, "resource", "help.html");
        if (!File.Exists(local)) local = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "help.html"));
        if (!File.Exists(local))
        {
            MessageBox.Show(this, "未找到本地帮助文件 help.html。", "帮助", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Process.Start(new ProcessStartInfo(local) { UseShellExecute = true });
        LogService.Info("打开使用说明：" + local);
    }

    private void OpenConfig()
    {
        using var dlg = new OpenFileDialog { Filter = "仪表配置|*.ncg|所有文件|*.*" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var cfg = NcgConfig.Load(dlg.FileName);
        cboIp.Text = cfg.Ip; txtPort.Text = cfg.Port;
        cboProto.SelectedItem = cfg.Protocol;
        txtSlave.Text = NormalizeNumberText(cfg.Slave, 1, 255, 1);
        txtTimeout.Text = NormalizeNumberText(cfg.Timeout, 1, 60, 3);
        txtInterval.Text = NormalizeNumberText(cfg.Interval, 1, 5000, 100);
        cboByteOrder.SelectedItem = cfg.ByteOrder;
        cboWordOrder.SelectedItem = cfg.WordOrder;
        txtCert.Text = cfg.CertDir;
        txtModel.Text = cfg.ModelPath;
        if (File.Exists(cfg.ModelPath)) OnParseModel(null, EventArgs.Empty);
        SetStatus($"已载入配置：{dlg.FileName}");
    }

    /// <summary>文本框取整数：非法/为空时用 fallback，再夹到 [min,max]。</summary>
    private static int Number(TextBox box, int min, int max, int fallback)
    {
        int value = int.TryParse(box.Text.Trim(), out int parsed) ? parsed : fallback;
        return Math.Clamp(value, min, max);
    }

    /// <summary>把字符串规整成合法的整数字面（用于载入配置）。</summary>
    private static string NormalizeNumberText(string text, int min, int max, int fallback) =>
        Math.Clamp(int.TryParse(text, out int parsed) ? parsed : fallback, min, max).ToString();

    /// <summary>只允许输入数字，粘贴非数字会被忽略。</summary>
    private static void DigitsOnly(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
    }

    /// <summary>四个数字框挂在 TextBox 上：键盘只收数字，失焦时把非法内容规整回去。</summary>
    private void HookNumberBoxes()
    {
        (TextBox Box, int Min, int Max, int Default)[] boxes =
        [
            (txtSlave, 1, 255, 1),
            (txtTimeout, 1, 60, 3),
            (txtInterval, 1, 5000, 100),
            (txtCycle, 10, 2000, 100)
        ];
        foreach (var item in boxes)
        {
            item.Box.KeyPress -= DigitsOnly;
            item.Box.KeyPress += DigitsOnly;
            item.Box.Leave -= NormalizeBox;
            item.Box.Leave += NormalizeBox;
        }
        void NormalizeBox(object? sender, EventArgs e)
        {
            if (sender is not TextBox box) return;
            var match = boxes.FirstOrDefault(x => ReferenceEquals(x.Box, box));
            if (match.Box is null) return;
            box.Text = Number(box, match.Min, match.Max, match.Default).ToString();
        }
    }

    private void SaveConfig(bool saveAs)
    {
        string path = saveAs ? "" : (_configPath ?? "");
        if (path.Length == 0)
        {
            using var dlg = new SaveFileDialog { Filter = "仪表配置|*.ncg", FileName = "仪表配置.ncg" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            path = dlg.FileName;
        }
        var cfg = new NcgConfig
        {
            Ip = cboIp.Text.Trim(),
            Port = txtPort.Text.Trim(),
            Protocol = cboProto.Text,
            Slave = Number(txtSlave, 1, 255, 1).ToString(),
            Timeout = Number(txtTimeout, 1, 60, 3).ToString(),
            Interval = Number(txtInterval, 1, 5000, 100).ToString(),
            ByteOrder = cboByteOrder.Text,
            WordOrder = cboWordOrder.Text,
            ModelPath = txtModel.Text.Trim(),
            CertDir = txtCert.Text.Trim()
        };
        cfg.Save(path);
        _configPath = path;
        SetStatus($"配置已保存：{path}");
    }

    private string? _configPath;

    private void VerifyAndSaveXml()
    {
        string path = txtModel.Text.Trim();
        if (!File.Exists(path)) { MessageBox.Show(this, "请先选择设备描述文件。", "校验保存XML", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var report = NiicaValidator.Validate(path);
        using var dlg = new SaveFileDialog { Filter = "XML 文件|*.xml", FileName = Path.GetFileName(path) };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        string xml = File.ReadAllText(path);
        File.WriteAllText(dlg.FileName, NiicaValidator.InjectComment(xml, report), new UTF8Encoding(false));
        MessageBox.Show(this, $"已保存带校验注释的 XML。校验结果：{(report.XsdOk && report.DeepOk ? "通过" : "未通过")}",
            "校验保存XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LogService.Info($"校验保存XML：{dlg.FileName}，{report.Summary}");
    }

    /// <summary>测试1 结果表的外观与列对齐。</summary>
    private void StyleResultGrid()
    {
        dgv.RowTemplate.Height = 28;
        dgv.ColumnHeadersHeight = 36;

        // 收窄固定列，让最右「详情」列真正吃掉剩余宽度（默认 1280 宽下不出横向滚动条）
        dgv.Columns[colTag.Index].Width = 170;
        dgv.Columns[colSet.Index].Width = 80;
        dgv.Columns[colDesc.Index].Width = 120;
        dgv.Columns[colAddr.Index].Width = 110;
        dgv.Columns[colLen.Index].Width = 55;
        dgv.Columns[colType.Index].Width = 80;
        dgv.Columns[colRw.Index].Width = 60;
        dgv.Columns[colUnit.Index].Width = 55;
        dgv.Columns[colValue.Index].Width = 100;
        dgv.Columns[colRaw.Index].Width = 170;
        dgv.Columns[colResult.Index].Width = 64;

        dgv.Columns[colAddr.Index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgv.Columns[colLen.Index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.Columns[colRw.Index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.Columns[colUnit.Index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.Columns[colResult.Index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.Columns[colRaw.Index].DefaultCellStyle.Font = new Font("Consolas", 9F);

        dgv.Columns[colDetail.Index].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dgv.Columns[colDetail.Index].MinimumWidth = 120;
    }

    /// <summary>结果/状态列的加粗字体（共享实例，避免每行 new Font 累积 GDI 句柄）。</summary>
    private static readonly Font BoldCellFont = new("Microsoft YaHei UI", 9F, FontStyle.Bold);

    private static double AverageOf(IEnumerable<PhysRow> rows, string tag)
    {
        var values = rows.Where(r => (r.Description.Contains(tag) || r.Tag.Contains(tag)) &&
                                     double.TryParse(r.Value, out _))
                         .Select(r => double.Parse(r.Value)).ToList();
        return values.Count == 0 ? 0 : values.Average();
    }

    private static ushort[]? ParseHexRegs(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var parts = raw.Trim('[', ']').Split([',', ' ', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var list = new List<ushort>();
        foreach (string p in parts)
            if (ushort.TryParse(p, System.Globalization.NumberStyles.HexNumber, null, out ushort v)) list.Add(v);
        return list.Count == 0 ? null : list.ToArray();
    }

    /// <summary>CSV 字段转义：含逗号、引号或换行时用双引号包起来，内部引号翻倍。</summary>
    private static string CsvEscape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        if (s.IndexOfAny([',', '"', '\r', '\n']) < 0) return s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    /// <summary>创建设计器之外的补充控件：合并读取开关、报告入口。</summary>
    private async void OnTest3(object? sender, EventArgs e)
    {
        if (_t3Running || _busy || _isChild) return;
        if (!_client.IsConnected)
        { MessageBox.Show(this, "请先连接仪表。", "未连接", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        string? port = TestDeviceDetector.FindPort();
        if (port is null)
        { MessageBox.Show(this, "找不到测试设备（VID:PID 0483:5740），请检查测试交换机与驱动。", "测试3", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        int? rounds = CountDialog.Ask(this, 100, 1, 10000, "测试3(物理性能) - 读取次数");
        if (rounds is null) return;

        _t3Running = true;
        btnTest3.Enabled = false;
        ShowTab(2);
        var samples = new Dictionary<string, List<double>>();
        try
        {
            for (int i = 1; i <= rounds.Value; i++)
            {
                await RunTest3Async();
                btnTest3.Enabled = false;
                if (_physResult is not null)
                {
                    foreach (var row in _physResult.Rows)
                    {
                        if (double.TryParse(row.Value, out double v))
                        {
                            if (!samples.TryGetValue(row.Tag, out var values)) samples[row.Tag] = values = [];
                            values.Add(v);
                        }
                    }
                }
                SetProgress(i / (double)rounds.Value);
                SetStatus($"测试3 进行中…（{i}/{rounds.Value}）");
                if (i < rounds.Value) await Task.Delay(500);
            }
            ShowTest3Statistics(samples);
        }
        finally
        {
            _t3Running = false;
            SetLinkState(_client.IsConnected);
        }
    }

    private void ShowTest3Statistics(Dictionary<string, List<double>> samples)
    {
        if (samples.Count == 0) { SetStatus("测试3 完成（无有效数值样本）"); return; }
        var sb = new StringBuilder("测试3 统计结果（成功率样本：仅计成功读数）\n\n");
        foreach (var (tag, values) in samples)
        {
            double avg = values.Average();
            double sd = values.Count > 1
                ? Math.Sqrt(values.Sum(v => (v - avg) * (v - avg)) / values.Count) : 0;
            sb.AppendLine($"{tag}：平均 {avg:F3}，最大 {values.Max():F3}，最小 {values.Min():F3}，标准差 {sd:F3}，样本数 {values.Count}");
        }
        MessageBox.Show(this, sb.ToString(), "测试3 统计结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
        SetStatus($"测试3 完成：{samples.Count} 个参数已统计");
    }

    private void OnAbout(object? sender, EventArgs e) => new AboutForm().ShowDialog(this);

    private async void OnConnectClick(object? sender, EventArgs e)
    {
        if (_busy) return;

        if (_client.IsConnected)
        {
            _client.Disconnect();
            SetLinkState(false);
            Log("已断开连接。");
            return;
        }

        string ip = cboIp.Text.Trim();
        if (!int.TryParse(txtPort.Text.Trim(), out int port) || port is < 1 or > 65535)
        {
            MessageBox.Show(this, "端口号必须是 1~65535 之间的整数。", "参数错误",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (ip.Length == 0)
        {
            MessageBox.Show(this, "请填写仪表 IP 地址。", "参数错误",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetBusy(true);
        SetStatus($"正在连接 {ip}:{port} …");
        Log($"正在连接 {ip}:{port} …");

        int timeoutMs = Number(txtTimeout, 1, 60, 3) * 1000;
        var sw = Stopwatch.StartNew();
        try
        {
            _client.UnitId = (byte)Number(txtSlave, 1, 255, 1);
            await _client.ConnectAsync(ip, port, timeoutMs);
            _client.TimeoutMs = (int)numAllow.Value;

            // 协议自检：用精确长度读 40001（TAG_NAME，16 个寄存器）
            await _client.ReadHoldingAsync(0, 16);
            sw.Stop();

            SetLinkState(true);
            SetStatus($"已连接 {ip}:{port}");
            Log($"连接成功（{sw.ElapsedMilliseconds} ms），协议自检通过。");
            Log($"设备 {ip}:{port}，从站 ID {Number(txtSlave, 1, 255, 1)}；可直接点「测试1(数据遍历)」读取实际值。");
        }
        catch (Exception ex)
        {
            sw.Stop();
            _client.Disconnect();
            SetLinkState(false);
            SetStatus("连接失败");
            Log($"连接失败：{ex.Message}");

            MessageBox.Show(this,
                $"连接失败！\n\n设备：{ip}:{port}\n原因：{ex.Message}\n\n" +
                "排查建议：\n" +
                "  1. 确认网线/APL 转接板已接好，ping 得通\n" +
                "  2. 确认端口号（明文 502，安全版 802）\n" +
                "  3. 确认本机与设备在同一网段，防火墙未拦截",
                "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetLinkState(bool connected)
    {
        btnConnect.Text = connected ? "断开连接" : "连接仪表";
        btnConnect.BackColor = connected
            ? Color.FromArgb(220, 53, 69)
            : Color.FromArgb(0, 120, 212);
        lblLink.ForeColor = connected
            ? Color.FromArgb(34, 197, 94)
            : Color.FromArgb(170, 175, 180);

        // 测试按钮：未连接时置灰（平铺按钮不会自动变灰，需手动设色）
        bool test3Ready = connected && !_isChild && TestDeviceDetector.FindPort() is not null;
        foreach (var b in new[] { btnTest1, btnTest2 })
        {
            if (b == btnTest2 && _perfRunning) continue;   // 测试2 运行中要保留「停止测试2」
            b.Enabled = connected;
            b.BackColor = connected ? Color.FromArgb(0, 120, 212) : Color.FromArgb(228, 231, 235);
            b.ForeColor = connected ? Color.White : Color.FromArgb(150, 155, 160);
        }
        btnTest3.Enabled = test3Ready;
        btnTest3.BackColor = test3Ready ? Color.FromArgb(0, 120, 212) : Color.FromArgb(228, 231, 235);
        btnTest3.ForeColor = test3Ready ? Color.White : Color.FromArgb(150, 155, 160);

        cboIp.Enabled = !connected;
        txtPort.Enabled = !connected;
        txtSlave.Enabled = !connected;
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        btnConnect.Enabled = !busy;
    }

    // ================================================================ 模型文件
    private void OnBrowseModel(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "选择仪表设备描述文件（KL XML / NDD）",
            Filter = "KL 模型文件 (*.xml;*.ndd)|*.xml;*.ndd|所有文件 (*.*)|*.*",
            CheckFileExists = true
        };

        string current = txtModel.Text.Trim();
        if (current.Length > 0)
        {
            try { dlg.InitialDirectory = Path.GetDirectoryName(current); } catch { /* ignore */ }
        }
        else
        {
            dlg.InitialDirectory = AppContext.BaseDirectory;
        }

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            txtModel.Text = dlg.FileName;
            OnParseModel(null, EventArgs.Empty);
        }
    }

    /// <summary>解析模型文件，并把属性表铺到表格里（不连设备）。</summary>
    private void OnParseModel(object? sender, EventArgs e)
    {
        if (!TryParseModel(out int count, out string error))
        {
            SetStatus("模型解析失败");
            Log($"模型解析失败：{error}");
            MessageBox.Show(this,
                $"解析失败：\n{txtModel.Text.Trim()}\n\n{error}",
                "解析XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        FillGridFromModel();

        SetStatus($"解析成功：{count} 组属性");
        Log($"解析成功，获取到 {count} 组属性数据（{_modelSource}）");
        lblTestStatus.Text = $"已解析 {count} 组属性，待测试";
    }

    /// <summary>把模型属性铺进表格，结果列显示「待测试」。</summary>
    private void FillGridFromModel()
    {
        dgv.SuspendLayout();
        dgv.Rows.Clear();
        foreach (var it in _model)
        {
            dgv.Rows.Add(
                it.Name,
                it.Set,
                it.Description,
                it.Address,
                it.Length,
                it.DataType.ToUpperInvariant(),
                it.Access,
                it.Unit,
                "",          // 解析值
                "",          // 原始值
                "待测试",     // 结果
                "");         // 详情
        }
        dgv.ResumeLayout();
    }

    /// <summary>把解析结果规范化后另存为 XML，便于确认解析是否正确。</summary>
    private void OnSaveModelXml(object? sender, EventArgs e)
    {
        string path = txtModel.Text.Trim();
        if (path.Length == 0 || !File.Exists(path))
        {
            MessageBox.Show(this, "请先选择有效的设备描述文件。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var items = DeviceModel.Load(path);
            var doc = new XDocument(
                new XElement("KLModel",
                    new XAttribute("Source", Path.GetFileName(path)),
                    new XAttribute("GeneratedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                    new XAttribute("Count", items.Count),
                    items.Select(it => new XElement("Attribute",
                        new XAttribute("TAG", it.Name),
                        new XAttribute("Set", it.Set),
                        new XAttribute("Description", it.Description),
                        new XAttribute("Address", it.Address),
                        new XAttribute("Length", it.Length),
                        new XAttribute("DataType", it.DataType),
                        new XAttribute("Access", it.Access),
                        new XAttribute("Unit", it.Unit)))));

            string outPath = Path.Combine(
                Path.GetDirectoryName(path) ?? AppContext.BaseDirectory,
                Path.GetFileNameWithoutExtension(path) + "_解析结果.xml");

            doc.Save(outPath);
            Log($"已保存规范化模型：{outPath}（共 {items.Count} 条属性）");
            SetStatus("已保存规范化模型");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"保存失败：\n{ex.Message}", "校验保存XML",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnBrowseCert(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "选择证书目录（Modbus TCP Security 用）",
            UseDescriptionForTitle = true
        };
        if (Directory.Exists(txtCert.Text)) dlg.SelectedPath = txtCert.Text;
        if (dlg.ShowDialog(this) == DialogResult.OK) txtCert.Text = dlg.SelectedPath;
    }

    // ================================================================ 测试1：数据遍历
    private async void OnTest1(object? sender, EventArgs e)
    {
        if (_busy) return;
        if (!_client.IsConnected)
        {
            MessageBox.Show(this, "请先连接仪表。", "未连接",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryParseModel(out int count, out string error))
        {
            SetStatus("模型解析失败");
            Log($"模型解析失败：{error}");
            MessageBox.Show(this,
                $"模型文件解析失败，已中止测试。\n\n文件：{txtModel.Text.Trim()}\n原因：{error}",
                "模型文件", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (count == 0)
        {
            MessageBox.Show(this, "当前没有可读取的寄存器。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var items = _model.Where(x => x.Length > 0).ToList();
        if (items.Count == 0)
        {
            MessageBox.Show(this, "当前没有可读取的寄存器。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool byteLittle = cboByteOrder.SelectedIndex == 1;
        bool wordLittle = cboWordOrder.SelectedIndex == 1;
        int interval = Number(txtInterval, 1, 5000, 100);
        bool mergeRead = chkMergeRead?.Checked == true;

        // 合并读取：把地址首尾相连的属性并成一次请求（单次 ≤125 个寄存器），
        // 读回后按各属性长度切片；不合并时每条属性各一次请求。
        var units = BuildReadUnits(items, mergeRead);

        ShowTab(0);

        SetBusy(true);
        btnTest1.Enabled = false;
        dgv.Rows.Clear();

        // 切换 TabPage 后控件的可见性/布局是延迟生效的。
        // 若在 DataGridView 尚未完成布局时就开始追加行，其行矩形与滚动范围
        // 会停留在旧值，表现为表格中间出现空白带（需等待下一次重绘才恢复）。
        // 这里强制建立句柄并同步一次布局，保证后续逐行追加的基准是正确的。
        dgv.CreateControl();
        dgv.PerformLayout();

        SetProgress(0);
        SetStatus($"数据遍历中…（0/{items.Count}）");

        var rows = new List<RegisterRow>(items.Count);
        int ok = 0, fail = 0, nonzero = 0, done = 0;
        var sw = Stopwatch.StartNew();

        Log($"开始数据遍历：{items.Count} 条寄存器，{units.Count} 次请求" +
            $"（合并读取：{(mergeRead ? "开" : "关")}，模型：{_modelSource}，间隔 {interval} ms）");

        // 单条读取，供合并读取被拒时回退使用
        async Task ReadSingleAsync(RegisterItem it)
        {
            try
            {
                ushort[] regs = it.FunctionCode == 0x04
                    ? await _client.ReadInputAsync(it.Offset, (ushort)it.Length)
                    : await _client.ReadHoldingAsync(it.Offset, (ushort)it.Length);

                var row = RegisterRow.From(it, regs, byteLittle, wordLittle);
                rows.Add(row);
                AddRow(row);
                ok++;
                if (row.HasData) nonzero++;
            }
            catch (ModbusException ex)
            {
                var row = RegisterRow.Failed(it, $"异常码 {ex.ExceptionCode}");
                rows.Add(row);
                AddRow(row);
                fail++;
                Log($"  [{it.Address}] {ex.Message}");
            }
            done++;
        }

        try
        {
            for (int u = 0; u < units.Count; u++)
            {
                var unit = units[u];
                try
                {
                    ushort[] regs = unit.Fc == 0x04
                        ? await _client.ReadInputAsync(unit.Start, (ushort)unit.Count)
                        : await _client.ReadHoldingAsync(unit.Start, (ushort)unit.Count);

                    string? mergeNote = unit.Items.Count > 1
                        ? $"合并读 {unit.Count} 字 / {unit.Items.Count} 条"
                        : null;

                    foreach (var it in unit.Items)
                    {
                        int skip = it.Offset - unit.Start;
                        var slice = new ushort[it.Length];
                        Array.Copy(regs, skip, slice, 0, Math.Min(it.Length, regs.Length - skip));

                        var row = RegisterRow.From(it, slice, byteLittle, wordLittle, mergeNote);
                        rows.Add(row);
                        AddRow(row);
                        ok++;
                        if (row.HasData) nonzero++;
                        done++;
                    }
                }
                catch (ModbusException ex) when (unit.Items.Count > 1)
                {
                    // 设备按属性长度校验读长度时，合并读取会被拒（异常码 2）：
                    // 该块自动回退为逐条读取，结果与不合并时一致。
                    Log($"  [合并块 起始 {(unit.Fc == 0x04 ? 30001 : 40001) + unit.Start} / {unit.Count} 字] " +
                        $"{ex.Message} → 回退逐条读取");
                    try
                    {
                        foreach (var it in unit.Items) await ReadSingleAsync(it);
                    }
                    catch (Exception ex2)
                    {
                        // 回退过程中链路断了（ReadSingleAsync 只处理异常码，其他异常会抛上来）
                        _client.Disconnect();
                        SetLinkState(false);
                        Log($"通信中断：{ex2.Message}");
                        MessageBox.Show(this, $"测试过程中连接中断：\n{ex2.Message}", "通信中断",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                }
                catch (ModbusException ex)
                {
                    var it = unit.Items[0];
                    var row = RegisterRow.Failed(it, $"异常码 {ex.ExceptionCode}");
                    rows.Add(row);
                    AddRow(row);
                    fail++;
                    done++;
                    Log($"  [{it.Address}] {ex.Message}");
                }
                catch (Exception ex)
                {
                    _client.Disconnect();
                    SetLinkState(false);
                    Log($"通信中断：{ex.Message}");
                    MessageBox.Show(this, $"测试过程中连接中断：\n{ex.Message}", "通信中断",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }

                SetProgress(done / (double)items.Count);
                if (u % 5 == 0 || u + 1 == units.Count)
                    SetStatus($"数据遍历中…（{done}/{items.Count} 条，{u + 1}/{units.Count} 次请求）");

                if (interval > 0) await Task.Delay(interval);
            }
        }
        finally
        {
            // 遍历结束后强制执行一次完整布局与重绘：
            // 行高等内部缓存此时才与真实行数对齐，可消除残留的空白带。
            dgv.PerformLayout();
            dgv.Invalidate();
            sw.Stop();
            SetBusy(false);
            btnTest1.Enabled = _client.IsConnected;
        }

        _lastRows = rows;
        TestRecordStore.Add(TestKind.Test1, new Dictionary<string, string>
        {
            ["仪表IP"] = cboIp.Text.Trim(),
            ["端口"] = txtPort.Text.Trim(),
            ["协议"] = cboProto.Text,
            ["模型条目"] = items.Count.ToString(),
            ["读写条目"] = units.Count.ToString(),
            ["成功"] = ok.ToString(),
            ["失败"] = fail.ToString()
        });
        SetProgress(1);

        string mergeText = mergeRead
            ? $"请求 {units.Count} 次（合并自 {items.Count} 条）"
            : $"请求 {items.Count} 次（逐条读取）";
        string summary = $"完成：成功 {ok} / 失败 {fail}，非零 {nonzero} 条，" +
                         $"{mergeText}，耗时 {sw.Elapsed.TotalSeconds:F2}s";
        SetStatus("测试1 完成");
        lblTestStatus.Text = $"测试1 数据遍历（{summary}）";
        Log(summary);
    }

    /// <summary>一次 Modbus 读请求所覆盖的寄存器区间（可能包含多条属性）。</summary>
    private sealed class ReadUnit
    {
        public byte Fc;
        public ushort Start;
        public int Count;
        public readonly List<RegisterItem> Items = new();
    }

    /// <summary>
    /// 把属性列表切分成读请求：
    /// merge=false 时一条属性一个请求；merge=true 时把地址首尾相连、功能码相同的
    /// 属性合并成一个请求（单次最多 125 个寄存器，Modbus 上限）。
    /// </summary>
    private static List<ReadUnit> BuildReadUnits(List<RegisterItem> items, bool merge)
    {
        var units = new List<ReadUnit>();

        if (!merge)
        {
            foreach (var it in items)
            {
                var u = new ReadUnit { Fc = it.FunctionCode, Start = it.Offset, Count = it.Length };
                u.Items.Add(it);
                units.Add(u);
            }
            return units;
        }

        ReadUnit? cur = null;
        foreach (var it in items)
        {
            if (cur is not null
                && cur.Fc == it.FunctionCode
                && it.Offset == cur.Start + cur.Count
                && cur.Count + it.Length <= 125)
            {
                cur.Count += it.Length;
                cur.Items.Add(it);
                continue;
            }

            cur = new ReadUnit { Fc = it.FunctionCode, Start = it.Offset, Count = it.Length };
            cur.Items.Add(it);
            units.Add(cur);
        }
        return units;
    }

    private void AddRow(RegisterRow r)
    {
        dgv.Rows.Add(
            r.Name, r.Set, r.Description, r.Address, r.Length,
            r.DataType, r.Access, r.Unit, r.Value, r.RawHex, r.Result, r.Detail);

        var row = dgv.Rows[dgv.Rows.Count - 1];

        // 结果列：成功绿、失败红（加粗，一眼能看出来）
        var resultCell = row.Cells[colResult.Index];
        resultCell.Style.ForeColor = r.Success
            ? Color.FromArgb(22, 163, 74)
            : Color.FromArgb(220, 38, 38);
        resultCell.Style.Font = BoldCellFont;

        if (!r.Success)
            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 244);
        else if (r.HasData)
            row.Cells[colValue.Index].Style.ForeColor = Color.FromArgb(0, 100, 200);
    }

    // ================================================================ 工具：原始报文调试
    private RawFrameForm? _rawFrameForm;

    private void OnOpenRawFrame(object? sender, EventArgs e)
    {
        if (_rawFrameForm is { IsDisposed: false })
        {
            if (_rawFrameForm.WindowState == FormWindowState.Minimized)
                _rawFrameForm.WindowState = FormWindowState.Normal;
            _rawFrameForm.Show();
            _rawFrameForm.BringToFront();
            return;
        }

        _rawFrameForm = new RawFrameForm(_client);
        _rawFrameForm.FormClosed += (_, _) => _rawFrameForm = null;
        _rawFrameForm.Show(this);
        Log("已打开「原始报文调试」窗口：可手工发送报文，并回收全部收发帧。");
    }

    // ================================================================ 测试2：读写性能

    /// <summary>一次读 / 写操作的结果（含时延与失败原因）。</summary>
    private readonly record struct OpOutcome(OpStatus Status, double Ms, ushort[]? Regs, string Detail);

    private async void OnTest2Click(object? sender, EventArgs e)
    {
        // 已在跑 → 这个按钮就是「停止测试2」
        if (_perfRunning)
        {
            btnTest2.Enabled = false;
            SetStatus("正在停止测试2…");
            Log("用户请求停止测试2，等待当前这一条寄存器读写结束…");
            _perfCts?.Cancel();
            return;
        }

        if (_busy) return;

        if (!_client.IsConnected)
        {
            MessageBox.Show(this, "请先连接仪表。", "未连接",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryParseModel(out int count, out string error) || count == 0)
        {
            MessageBox.Show(this, $"模型文件解析失败，无法开始测试2。\n\n{error}", "模型文件",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // 确定性周期读写：T_TIMEOUT=0.8×T_CYCLE（向下取整），N_debounce=5
        bool deterministic = chkDeterministicCycle.Checked;
        int cycleMs = deterministic ? Number(txtCycle, 10, 2000, 100) : Number(txtInterval, 1, 5000, 100);
        if (deterministic && (cycleMs < 10 || cycleMs > 2000))
        {
            MessageBox.Show(this, "读写周期 T_CYCLE 必须在 10~2000 ms 之间。", "参数错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        int timeoutMs = deterministic ? (int)(cycleMs * 0.8) : Number(txtTimeout, 1, 60, 3);
        int debounce = deterministic ? 5 : 0;
        _deterministic = deterministic;
        _detCycleMs = cycleMs; _detTimeoutMs = timeoutMs; _detDebounce = debounce;
        _detTimeouts = _detSlips = 0;

        using var dlg = new CountInputForm(_model, 0, _lastPerfCount);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        _lastPerfCount = dlg.Rounds;
        ShowTab(1);
        await RunPerfAsync(dlg.Rounds, dlg.Target, deterministic, cycleMs, timeoutMs, debounce);
    }

    /// <summary>
    /// 测试2 主循环。
    /// 1 轮 = 把参与测试的全部寄存器各读写一遍（读 → 原值回写 → 回读校验）。
    /// 轮数达到、用户点「停止测试2」、或链路断开时结束，结果保留可保存。
    /// </summary>
    private async Task RunPerfAsync(int rounds, RegisterItem? onlyTarget,
                                    bool deterministic = false, int cycleMs = 100,
                                    int timeoutMs = 0, int debounce = 5)
    {
        var items = onlyTarget is null
            ? _model.Where(x => x.Length > 0).ToList()
            : [onlyTarget];

        if (items.Count == 0)
        {
            MessageBox.Show(this, "当前没有可读写的寄存器。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _perfByteLittle = cboByteOrder.SelectedIndex == 1;
        _perfWordLittle = cboWordOrder.SelectedIndex == 1;
        _perfAllowMs = deterministic ? timeoutMs : (int)numAllow.Value;
        int interval = deterministic ? cycleMs : Number(txtInterval, 1, 5000, 100);

        long totalRegs = (long)rounds * items.Count;

        _perfRunning = true;
        _perfCts = new CancellationTokenSource();
        CancellationToken ct = _perfCts.Token;
        _perfTarget = onlyTarget;
        _perfStats = new PerfStats();
        _perfRows.Clear();
        _perfPending.Clear();
        _perfItemStats.Clear();
        _perfRounds.Clear();
        _perfFailures.Clear();
        _perfFailuresTruncated = false;
        _perfStartedAt = DateTime.Now;
        dgv2!.Rows.Clear();
        _perfSummary = new PerfRunSummary
        {
            PlannedRounds = rounds,
            TotalRegisters = totalRegs
        };

        ShowTab(1);
        ResetPerfCards();
        SetProgress(0);

        _busy = true;
        btnConnect.Enabled = false;
        btnTest1.Enabled = false;
        btnTest3.Enabled = false;
        btnSave1.Enabled = false;
        btnSave2.Enabled = false;
        btnTest2.Text = "停止测试2";
        btnTest2.BackColor = Color.FromArgb(220, 53, 69);
        btnTest2.ForeColor = Color.White;
        btnTest2.Enabled = true;

        var swTotal = Stopwatch.StartNew();
        int doneRounds = 0;
        long doneRegs = 0, ok = 0, fail = 0, timeout = 0;
        bool interrupted = false;
        string reason = "";
        long lastUi = 0;

        // 按轮求时延均值（用累计值做差分，不额外保存样本）
        double prevSum = 0;
        long prevCount = 0, prevRegs = 0, prevFail = 0, prevTimeout = 0;

        string scope = onlyTarget is null ? $"全部寄存器 {items.Count} 条" : $"{onlyTarget.Address} {onlyTarget.Name}";
        Log($"测试2 开始：{rounds} 轮 × {items.Count} 条寄存器 = {totalRegs} 次读写" +
            $"（{scope}，间隔 {interval} ms，允许超时 {_perfAllowMs} ms）");
        SetStatus($"测试2 运行中…（0/{totalRegs}）");
        long nextTick = Stopwatch.GetTimestamp();

        try
        {
            for (int round = 1; round <= rounds; round++)
            {
                foreach (var it in items)
                {
                    ct.ThrowIfCancellationRequested();

                    if (deterministic)
                    {
                        long tickNow = Stopwatch.GetTimestamp();
                        double waitMs = (nextTick - tickNow) * 1000.0 / Stopwatch.Frequency;
                        if (waitMs > 1) await Task.Delay((int)waitMs, ct);
                        else if (waitMs < -1) _detSlips++;
                        nextTick += (long)(cycleMs * (double)Stopwatch.Frequency / 1000.0);
                    }

                    bool writable = it.FunctionCode == 0x03 && it.Access.Contains("RW");
                    bool sawFail = false, sawTimeout = false;
                    ushort[]? baseline = null;

                    // ---- 1) 读
                    var read = await ReadOpAsync(it, ct);
                    if (deterministic && read.Ms > timeoutMs)
                    {
                        _detTimeouts++;
                        if (debounce > 0 && _detTimeouts % debounce == 0)
                            Log($"确定性周期：连续应答超时已累计 {_detTimeouts} 次");
                    }
                    RecordOp(read, round, "读取", it);
                    if (read.Status == OpStatus.Success) baseline = read.Regs;
                    else if (read.Status == OpStatus.Timeout) sawTimeout = true;
                    else sawFail = true;

                    // ---- 2) 原值回写 + 3) 回读校验（仅可写寄存器）
                    if (baseline is not null && writable)
                    {
                        if (deterministic)
                        {
                            var saved = _lastRows.FirstOrDefault(r => r.Address == it.Address);
                            if (saved is not null && ParseHexRegs(saved.RawHex) is { Length: > 0 } regs)
                                baseline = regs;
                        }
                        var write = await WriteOpAsync(it, baseline, ct);
                        RecordOp(write, round, "写入", it);
                        if (write.Status == OpStatus.Timeout) sawTimeout = true;
                        else if (write.Status != OpStatus.Success) sawFail = true;

                        if (write.Status == OpStatus.Success)
                        {
                            var verify = await ReadOpAsync(it, ct);
                            if (verify.Status == OpStatus.Success && verify.Regs is not null &&
                                !verify.Regs.SequenceEqual(baseline))
                            {
                                verify = new OpOutcome(OpStatus.Fail, verify.Ms, verify.Regs,
                                    "回读值与写入值不一致");
                            }
                            RecordOp(verify, round, "校验", it);
                            if (verify.Status == OpStatus.Timeout) sawTimeout = true;
                            else if (verify.Status != OpStatus.Success) sawFail = true;
                        }
                    }

                    doneRegs++;
                    if (sawFail) fail++;
                    else if (sawTimeout) timeout++;
                    else ok++;

                    RecordItemCycle(it, sawFail ? OpStatus.Fail
                                              : sawTimeout ? OpStatus.Timeout
                                                           : OpStatus.Success);

                    // 界面刷新做节流：最快 5 次/秒，避免拖慢收发
                    long now = swTotal.ElapsedMilliseconds;
                    if (now - lastUi >= 200)
                    {
                        lastUi = now;
                        FlushPerfRows();
                        PublishPerfCounters(doneRounds, doneRegs, ok, fail, timeout, now);
                        SetProgress(doneRegs / (double)totalRegs);
                        SetStatus($"测试2 运行中…（{doneRounds}/{rounds} 轮，寄存器 {doneRegs}/{totalRegs}）");
                    }

                    if (interval > 0) await Task.Delay(interval, ct);
                }

                doneRounds++;

                // 记录本轮的时延均值与异常数，供报告的「轮次时延趋势」使用
                long cntDelta = _perfStats.Count - prevCount;
                _perfRounds.Add(new RoundTrend(doneRounds,
                    cntDelta <= 0 ? 0 : (_perfStats.SumMs - prevSum) / cntDelta,
                    doneRegs - prevRegs, fail - prevFail, timeout - prevTimeout));
                prevSum = _perfStats.SumMs;
                prevCount = _perfStats.Count;
                prevRegs = doneRegs;
                prevFail = fail;
                prevTimeout = timeout;

                FlushPerfRows();
                PublishPerfCounters(doneRounds, doneRegs, ok, fail, timeout, swTotal.ElapsedMilliseconds);
                SetProgress(doneRegs / (double)totalRegs);
                SetStatus($"测试2 运行中…（{doneRounds}/{rounds} 轮，寄存器 {doneRegs}/{totalRegs}）");
            }
        }
        catch (OperationCanceledException)
        {
            interrupted = true;
            reason = "已手动停止（点了「停止测试2」）";
        }
        catch (Exception ex)
        {
            interrupted = true;
            reason = ex.Message;
        }
        finally
        {
            swTotal.Stop();
            _perfRunning = false;
            _perfCts?.Dispose();
            _perfCts = null;

            FlushPerfRows();
            PublishPerfCounters(doneRounds, doneRegs, ok, fail, timeout, swTotal.ElapsedMilliseconds);

            // 中断发生在某一轮中途时，把这一段也记进趋势，避免图上丢掉最后一段
            if (doneRegs > prevRegs)
            {
                long cntDelta = _perfStats.Count - prevCount;
                _perfRounds.Add(new RoundTrend(doneRounds + 1,
                    cntDelta <= 0 ? 0 : (_perfStats.SumMs - prevSum) / cntDelta,
                    doneRegs - prevRegs, fail - prevFail, timeout - prevTimeout));
            }

            _perfSummary.ElapsedMs = swTotal.ElapsedMilliseconds;
            _perfSummary.Interrupted = interrupted;
            _perfSummary.InterruptReason = reason;
            TestRecordStore.Add(TestKind.Test2, new Dictionary<string, string>
            {
                ["仪表IP"] = cboIp.Text.Trim(),
                ["端口"] = txtPort.Text.Trim(),
                ["协议"] = cboProto.Text,
                ["允许时延(ms)"] = _perfAllowMs.ToString(),
                ["读写总次数"] = doneRegs.ToString(),
                ["测试用时(s)"] = (_perfSummary.ElapsedMs / 1000.0).ToString("F2"),
                ["成功"] = _perfSummary.Ok.ToString(),
                ["失败"] = _perfSummary.Fail.ToString(),
                ["超时次数"] = _detTimeouts.ToString(),
                ["成功率(%)"] = _perfSummary.SuccessRate.ToString("F2"),
                ["超时率(%)"] = (doneRegs == 0 ? 0 : _detTimeouts * 100.0 / doneRegs).ToString("F2"),
                ["时延均值(ms)"] = _perfStats.Average.ToString("F3"),
                ["时延标准差(ms)"] = _perfStats.StdDev.ToString("F3"),
                ["时延最小(ms)"] = _perfStats.Min.ToString("F3"),
                ["时延最大(ms)"] = _perfStats.Max.ToString("F3")
            });
            UpdatePerfCards(_perfSummary);
            SetProgress(totalRegs == 0 ? 0 : doneRegs / (double)totalRegs);

            _busy = false;
            btnConnect.Enabled = true;
            btnTest2.Text = "测试2(读写性能)";
            btnSave1.Enabled = true;
            btnSave2.Enabled = _perfRows.Count > 0;
            SetLinkState(_client.IsConnected);
        }

        var s = _perfSummary;
        string scopeText = onlyTarget is null
            ? $"全部寄存器（{items.Count} 条，其中可写 {items.Count(x => x.FunctionCode == 0x03 && x.Access.Contains("RW"))} 条）"
            : $"{onlyTarget.Address} {onlyTarget.Name}（单条）";

        if (interrupted)
        {
            Log($"测试2 中断（{reason}）：{doneRounds}/{rounds} 轮，寄存器 {doneRegs}/{totalRegs}，" +
                $"成功 {ok}，失败 {fail}，超时 {timeout}；已完成的结果保留。");
            SetStatus($"测试2 已中断（{doneRounds}/{rounds} 轮）");
        }
        else
        {
            Log($"测试2 完成：{doneRounds} 轮 / {doneRegs} 次读写，成功 {ok}，失败 {fail}，超时 {timeout}，" +
                $"成功率 {s.SuccessRate:F3}%，用时 {PerfRunSummary.FormatDuration(s.ElapsedMs)}");
            SetStatus("测试2 完成");
        }

        lblTestStatus.Text = $"测试2 读写性能：{doneRounds}/{rounds} 轮，寄存器 {doneRegs}/{totalRegs}，" +
                             $"成功率 {s.SuccessRate:F3}%";

        // ---- 自动生成 HTML 测试报告（完成与中断都生成，报告里会标注中断原因）
        string? reportPath = WriteTest2Report(scopeText);
        if (reportPath is not null)
        {
            _perfReportPath = reportPath;
            if (btnReport is not null) btnReport.Enabled = true;
            Log($"测试报告已生成：{reportPath}");
            if (chkAutoOpenReport?.Checked != false) TryOpenFile(reportPath);
        }
    }

    /// <summary>把本次测试2 的汇总、逐条统计与异常明细写成单文件 HTML 报告。</summary>
    private string? WriteTest2Report(string scopeText)
    {
        if (_perfSummary is null) return null;

        try
        {
            var data = new Test2ReportData
            {
                Summary = _perfSummary,
                Stats = _perfStats,
                Items = _perfItemStats.Values.OrderBy(x => x.Item.Address).ToList(),
                Rounds = _perfRounds.ToList(),
                Failures = _perfFailures.ToList(),
                Device = $"{cboIp.Text.Trim()}:{txtPort.Text.Trim()}",
                ModelFile = _modelSource,
                Scope = scopeText,
                ByteOrder = cboByteOrder.SelectedItem?.ToString() ?? "BIG",
                WordOrder = cboWordOrder.SelectedItem?.ToString() ?? "BIG",
                IntervalMs = Number(txtInterval, 1, 5000, 100),
                AllowMs = _perfAllowMs,
                TimeoutSec = Number(txtTimeout, 1, 60, 3),
                StartedAt = _perfStartedAt,
                FinishedAt = DateTime.Now,
                FailuresTruncated = _perfFailuresTruncated
            };

            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KL读数");
            return HtmlReport.Write(folder, data);
        }
        catch (Exception ex)
        {
            Log($"生成测试报告失败：{ex.Message}");
            return null;
        }
    }

    private string? ReportFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KL读数");

    /// <summary>打开最近一次报告；没有则到默认目录里找最新的一个。</summary>
    private void OpenLastReport()
    {
        string? path = _perfReportPath;
        if (path.Length == 0 || !File.Exists(path))
        {
            try
            {
                path = Directory.Exists(ReportFolder)
                    ? Directory.GetFiles(ReportFolder, "KL_测试2报告_*.html")
                               .OrderByDescending(File.GetLastWriteTime)
                               .FirstOrDefault()
                    : null;
            }
            catch { path = null; }
        }

        if (path is null || !File.Exists(path))
        {
            MessageBox.Show(this, "还没有生成测试报告。请先执行「测试2(读写性能)」。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _perfReportPath = path;
        TryOpenFile(path);
    }

    private void TryOpenFile(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Log($"打开文件失败：{ex.Message}（文件位置：{path}）");
        }
    }

    /// <summary>把计数器写进汇总对象（界面刷新与最终结果共用）。</summary>
    private void PublishPerfCounters(int rounds, long regs, long ok, long fail, long timeout, double elapsedMs)
    {
        if (_perfSummary is null) return;
        _perfSummary.DoneRounds = rounds;
        _perfSummary.DoneRegisters = regs;
        _perfSummary.Ok = ok;
        _perfSummary.Fail = fail;
        _perfSummary.Timeout = timeout;
        _perfSummary.ElapsedMs = elapsedMs;
        UpdatePerfCards(_perfSummary);
    }

    private static double ElapsedMs(long startTimestamp) =>
        (Stopwatch.GetTimestamp() - startTimestamp) * 1000.0 / Stopwatch.Frequency;

    /// <summary>一次读取：成功 / 异常码 / 超时（含「时延超出允许值」）。</summary>
    private async Task<OpOutcome> ReadOpAsync(RegisterItem it, CancellationToken ct)
    {
        long t0 = Stopwatch.GetTimestamp();
        try
        {
            ushort[] regs = it.FunctionCode == 0x04
                ? await _client.ReadInputAsync(it.Offset, (ushort)it.Length, ct)
                : await _client.ReadHoldingAsync(it.Offset, (ushort)it.Length, ct);

            double ms = ElapsedMs(t0);
            return ms > _perfAllowMs
                ? new OpOutcome(OpStatus.Timeout, ms, regs, $"时延 {ms:F1} ms 超出允许超时 {_perfAllowMs} ms")
                : new OpOutcome(OpStatus.Success, ms, regs, "");
        }
        catch (OperationCanceledException)
        {
            throw;   // 用户点了停止，交给外层结束循环
        }
        catch (TimeoutException ex)
        {
            return new OpOutcome(OpStatus.Timeout, ElapsedMs(t0), null, ex.Message);
        }
        catch (ModbusException ex)
        {
            return new OpOutcome(OpStatus.Fail, ElapsedMs(t0), null,
                $"异常码 {ex.ExceptionCode}（{FrameCodec.ExceptionText(ex.ExceptionCode)}）");
        }
        catch (Exception ex)
        {
            return new OpOutcome(OpStatus.Fail, ElapsedMs(t0), null, ex.Message);
        }
    }

    /// <summary>一次写入（单个用 06，多个用 10）。</summary>
    private async Task<OpOutcome> WriteOpAsync(RegisterItem it, ushort[] values, CancellationToken ct)
    {
        long t0 = Stopwatch.GetTimestamp();
        try
        {
            await _client.WriteRegistersAsync(it.Offset, values, ct);
            double ms = ElapsedMs(t0);
            return ms > _perfAllowMs
                ? new OpOutcome(OpStatus.Timeout, ms, values, $"时延 {ms:F1} ms 超出允许超时 {_perfAllowMs} ms")
                : new OpOutcome(OpStatus.Success, ms, values, "");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (TimeoutException ex)
        {
            return new OpOutcome(OpStatus.Timeout, ElapsedMs(t0), null, ex.Message);
        }
        catch (ModbusException ex)
        {
            return new OpOutcome(OpStatus.Fail, ElapsedMs(t0), null,
                $"异常码 {ex.ExceptionCode}（{FrameCodec.ExceptionText(ex.ExceptionCode)}）");
        }
        catch (Exception ex)
        {
            return new OpOutcome(OpStatus.Fail, ElapsedMs(t0), null, ex.Message);
        }
    }

    /// <summary>把一次操作记进明细表（先入队，界面刷新时再批量贴进表格）。</summary>
    private void RecordOp(OpOutcome op, int round, string opName, RegisterItem it)
    {
        string value = op.Regs is null
            ? ""
            : ModbusTcpClient.FormatValue(op.Regs, it.DataType, _perfByteLittle, _perfWordLittle);
        string raw = op.Regs is null
            ? ""
            : "[" + string.Join(",", op.Regs.Select(r => r.ToString("X4"))) + "]";

        if (op.Status == OpStatus.Success)
        {
            _perfStats.Add(op.Ms);
            GetItemStat(it).Latency.Add(op.Ms);   // 逐条寄存器的时延样本
        }

        var row = new PerfRow
        {
            Seq = round,
            Tag = it.Name,
            Description = it.Description,
            Unit = it.Unit,
            Value = value,
            RawHex = raw,
            Operation = opName,
            LatencyMs = op.Ms,
            Status = op.Status,
            Detail = op.Detail
        };

        // 失败 / 超时明细单独留一份，报告里直接列出来（限量，避免长跑吃内存）
        if (op.Status != OpStatus.Success)
        {
            if (_perfFailures.Count < MaxReportFailures) _perfFailures.Add(row);
            else _perfFailuresTruncated = true;
        }

        // 明细全量留给 CSV；内存里最多留 50 万行，避免超长测试吃爆内存
        if (_perfRows.Count < 500_000) _perfRows.Add(row);
        _perfPending.Add(row);
    }

    /// <summary>取（或创建）单条寄存器的累计统计。</summary>
    private PerfItemStat GetItemStat(RegisterItem it)
    {
        if (!_perfItemStats.TryGetValue(it, out var stat))
        {
            stat = new PerfItemStat { Item = it };
            _perfItemStats[it] = stat;
        }
        return stat;
    }

    /// <summary>记一次「条·轮」结果，与总成功率的统计口径保持一致。</summary>
    private void RecordItemCycle(RegisterItem it, OpStatus status)
    {
        var stat = GetItemStat(it);
        stat.Cycles++;
        switch (status)
        {
            case OpStatus.Success: stat.Ok++; break;
            case OpStatus.Timeout: stat.Timeout++; break;
            default: stat.Fail++; break;
        }
    }

    private void FlushPerfRows()
    {
        if (dgv2 is null || _perfPending.Count == 0) return;

        int inserted = 0;
        try
        {
            dgv2.SuspendLayout();
            // 正序插入 0 行：最新的记录最后插入，显示在最上面
            for (int i = 0; i < _perfPending.Count; i++)
            {
                var r = _perfPending[i];
                dgv2.Rows.Insert(0,
                    r.Seq, r.Tag, r.Description, r.Unit, r.Value, r.RawHex,
                    r.Operation, r.LatencyMs.ToString("F1"), r.StatusText, r.Detail);

                var row = dgv2.Rows[0];
                var statusCell = row.Cells[colPerfStatus.Index];
                statusCell.Style.ForeColor = StatusColor(r.Status);
                statusCell.Style.Font = BoldCellFont;
                if (r.Status == OpStatus.Fail)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 244);
                else if (r.Status == OpStatus.Timeout)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 251, 240);

                inserted++;
            }

            // 表格里只保留最近 400 条，完整数据在 CSV 里
            while (dgv2.Rows.Count > 400)
                dgv2.Rows.RemoveAt(dgv2.Rows.Count - 1);
        }
        catch (Exception)
        {
            // 用户正在操作表格时，插入行可能触发 DataGridView 的
            // SetCurrentCellAddressCore 重入异常：丢掉这一拍，下一拍再贴
        }
        finally
        {
            dgv2.ResumeLayout();
            if (inserted > 0)
                _perfPending.RemoveRange(0, inserted);
        }
    }

    /// <summary>状态配色：成功绿、超时橙、失败红。</summary>
    private static Color StatusColor(OpStatus s) => s switch
    {
        OpStatus.Success => Color.FromArgb(22, 163, 74),
        OpStatus.Timeout => Color.FromArgb(217, 119, 6),
        _ => Color.FromArgb(220, 38, 38)
    };

    // ---------------------------------------------------------------- 测试2 界面

    // ---------------------------------------------------------------- 测试3 界面（物理性能）

    /// <summary>把所有物理卡片重置为占位 “—”。</summary>
    private void ResetT3Cards()
    {
        for (int i = 0; i < _physCards.Count; i++) SetT3Card(i, "—");
    }

    /// <summary>设置卡片数值与配色：good=绿、bad=红、null=默认深灰。</summary>
    private void SetT3Card(int index, string text, bool? good = null)
    {
        if (index < 0 || index >= _physCards.Count) return;
        var (value, _) = _physCards[index];
        value.Text = text;
        value.ForeColor = good switch
        {
            true => Color.FromArgb(22, 163, 74),
            false => Color.FromArgb(220, 38, 38),
            null => Color.FromArgb(33, 37, 41)
        };
    }

    /// <summary>按卡片 id 设置数值（找不到 id 时忽略）。</summary>
    private void SetT3CardById(string id, string text, bool? good = null)
    {
        if (_physCardIndex.TryGetValue(id, out int idx)) SetT3Card(idx, text, good);
    }

    private static DataGridViewTextBoxColumn MakeCol(string header, int width) => new()
    {
        HeaderText = header,
        Width = width,
        ReadOnly = true,
        SortMode = DataGridViewColumnSortMode.NotSortable
    };

    /// <summary>
    /// 统一表格外观：浅灰表头 + 斑马纹 + 单横线分隔。
    /// WinForms 默认的立体表头和数据区在高密度明细里辨识度偏低，这里统一成扁平风格。
    /// </summary>

    /// <summary>切换到某个测试页（0=测试1，1=测试2，2=测试3）。</summary>
    private void ShowTab(int index)
    {
        if (index < 0 || index >= tabResult.TabCount) return;
        if (tabResult.SelectedIndex != index) tabResult.SelectedIndex = index;
    }

    private void ResetPerfCards()
    {
        for (int i = 0; i < _cards.Count; i++) SetCard(i, "—", false);
    }

    private void SetCard(int index, string text, bool warn = false)
    {
        if (index < 0 || index >= _cards.Count) return;
        var (value, _) = _cards[index];
        value.Text = text;
        value.ForeColor = warn ? Color.FromArgb(220, 38, 38) : Color.FromArgb(33, 37, 41);
    }

    private void UpdatePerfCards(PerfRunSummary s)
    {
        SetCard(0, $"{s.DoneRounds}/{s.PlannedRounds}");
        SetCard(1, $"{s.DoneRegisters}/{s.TotalRegisters}");
        SetCard(2, s.Ok.ToString());
        SetCard(3, s.Fail.ToString(), s.Fail > 0);
        SetCard(4, s.Timeout.ToString(), s.Timeout > 0);
        SetCard(5, s.SuccessRate.ToString("F3"));
        SetCard(6, s.AvgCycleMs.ToString("F3"));
        SetCard(7, PerfRunSummary.FormatDuration(s.ElapsedMs));
        SetCard(8, PerfRunSummary.FormatDuration(s.RemainingMs));
        SetCard(9, _perfStats.Average.ToString("F3"));
        SetCard(10, _perfStats.StdDev.ToString("F3"));
        SetCard(11, $"{_perfStats.Max:F3} / {_perfStats.Min:F3}");
    }

    // ================================================================ 保存结果

    private void OnSaveResult(object? sender, EventArgs e)
    {
        if (_lastRows.Count == 0)
        {
            MessageBox.Show(this, "还没有测试结果，请先执行「测试1(数据遍历)」。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KL读数");
        Directory.CreateDirectory(dir);

        using var dlg = new SaveFileDialog
        {
            Title = "保存测试1结果",
            Filter = "CSV 文件 (*.csv)|*.csv",
            FileName = $"KL_数据遍历_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            InitialDirectory = dir
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            CsvExporter.Write(dlg.FileName, _lastRows,
                $"{cboIp.Text.Trim()}:{txtPort.Text.Trim()}", _modelSource);
            SetStatus($"已保存：{Path.GetFileName(dlg.FileName)}");
            Log($"已保存测试结果：{dlg.FileName}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"保存失败：\n{ex.Message}", "保存失败",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>保存测试2 结果：汇总指标 + 每一条读写明细。</summary>
    private void OnSaveTest2(object? sender, EventArgs e)
    {
        if (_perfSummary is null || _perfRows.Count == 0)
        {
            MessageBox.Show(this, "还没有测试2的结果，请先执行「测试2(读写性能)」。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KL读数");
        Directory.CreateDirectory(dir);

        using var dlg = new SaveFileDialog
        {
            Title = "保存测试2结果",
            Filter = "CSV 文件 (*.csv)|*.csv",
            FileName = $"KL_读写性能_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            InitialDirectory = dir
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            string regText = _perfTarget is null
                ? $"全部寄存器（{_model.Count} 条）"
                : $"{_perfTarget.Address} {_perfTarget.Name}";
            CsvExporter.WritePerf(dlg.FileName, _perfSummary, _perfStats, _perfRows,
                $"{cboIp.Text.Trim()}:{txtPort.Text.Trim()}", _modelSource, regText);

            SetStatus($"已保存：{Path.GetFileName(dlg.FileName)}");
            Log($"已保存测试2结果：{dlg.FileName}（明细 {_perfRows.Count} 条）");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"保存失败：\n{ex.Message}", "保存失败",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================================================================ 测试3结果保存
    private void SaveTest3Results()
    {
        if (_physResult is null || _physRows.Count == 0)
        {
            MessageBox.Show(this, "还没有测试3的结果，请先执行「测试3(物理性能)」。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KL读数");
        Directory.CreateDirectory(dir);

        using var dlg = new SaveFileDialog
        {
            Title = "保存测试3结果",
            Filter = "CSV 文件 (*.csv)|*.csv",
            FileName = $"KL_物理性能_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            InitialDirectory = dir
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var csvSw = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true));
            var r = _physResult;
            csvSw.WriteLine("指标, 数值");
            csvSw.WriteLine($"设备, {r.Device}");
            csvSw.WriteLine($"采集时间, {r.StartedAt:yyyy-MM-dd HH:mm:ss}");
            csvSw.WriteLine($"总用时(ms), {r.ElapsedMs:F0}");
            csvSw.WriteLine($"成功次数, {r.Ok}");
            csvSw.WriteLine($"失败次数, {r.Fail}");
            csvSw.WriteLine($"超时次数, {r.Timeout}");
            csvSw.WriteLine($"未配置, {r.NotConfigured}");
            csvSw.WriteLine($"仪表连接状态, {r.InstrumentConn}");
            csvSw.WriteLine($"网络连接状态, {r.NetworkConn}");
            csvSw.WriteLine($"卡片配置, t3_physical.json");

            // 明细：每个物理参数一行
            csvSw.WriteLine();
            csvSw.WriteLine("序号, TAG, 数据内容, 类型, 单位, 解析值, 原始值(HEX), 操作, 时延(ms), 状态, 详情");
            foreach (var row in r.Rows)
            {
                csvSw.WriteLine($"{row.Seq}, {CsvEscape(row.Tag)}, {CsvEscape(row.Description)}, {CsvEscape(row.Type)}, " +
                                $"{CsvEscape(row.Unit)}, {CsvEscape(row.Value)}, {CsvEscape(row.RawHex)}, {row.Operation}, " +
                                $"{(row.LatencyMs == 0 ? "—" : row.LatencyMs.ToString("F1"))}, {row.Status}, {CsvEscape(row.Detail)}");
            }

            SetStatus($"已保存：{Path.GetFileName(dlg.FileName)}");
            Log($"已保存测试3结果：{dlg.FileName}（明细 {r.Rows.Count} 条）");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"保存失败：\n{ex.Message}", "保存失败",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================================================================ 其它
    private void OnOpenWeb(object? sender, EventArgs e)
    {
        string ip = cboIp.Text.Trim();
        if (ip.Length == 0)
        {
            MessageBox.Show(this, "请先填写仪表 IP 地址。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo($"http://{ip}/") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"打开浏览器失败：{ex.Message}", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool TryParseModel(out int count, out string error)
    {
        count = 0;
        error = "";

        string path = txtModel.Text.Trim();

        if (path.Length == 0)
        {
            _model = new List<RegisterItem>(RegisterMap.All);
            _modelSource = "内置默认地图";
            count = _model.Count;
            Log($"未选择模型文件，使用内置默认地图（{count} 条）。");
            return true;
        }

        if (!File.Exists(path))
        {
            error = "文件不存在，请重新选择模型文件。";
            return false;
        }

        try
        {
            var items = DeviceModel.Load(path);
            if (items.Count == 0)
                throw new InvalidOperationException("文件里没有解析到任何带地址的属性。");

            _model = items;
            _modelSource = Path.GetFileName(path);
            count = items.Count;

            int n4x = items.Count(x => x.FunctionCode == 0x03);
            int n3x = items.Count(x => x.FunctionCode == 0x04);
            Log($"模型解析完成：{_modelSource}，共 {count} 条（4x {n4x}，3x {n3x}）。");
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private void SetProgress(double ratio)
    {
        ratio = Math.Clamp(ratio, 0, 1);
        pnlFill.Width = (int)(pnlTrack.Width * ratio);
    }

    private void SetStatus(string text)
    {
        statusLabel.Text = text;
    }

    /// <summary>写日志到界面下方的通信日志区，同时更新状态栏。</summary>
    private void Log(string text)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action<string>(Log), text);
            return;
        }

        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
        txtLog.SelectionStart = txtLog.TextLength;
        txtLog.ScrollToCaret();
        SetStatus(text);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // 测试2 / 测试3 还在跑就先让它们停，避免窗体释放后回调打到已销毁的控件
        try { _perfCts?.Cancel(); } catch { /* ignore */ }
        try { _t3Cts?.Cancel(); } catch { /* ignore */ }
        _client.Dispose();
        base.OnFormClosing(e);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        // 启动时自动填入随程序发布的示例模型文件（优先 KL.xml，兼容旧的 NIICA.xml）
        string? defaultXml = null;
        foreach (var name in new[] { "KL.xml", "NIICA.xml" })
        {
            string candidate = Path.Combine(AppContext.BaseDirectory, name);
            if (File.Exists(candidate)) { defaultXml = candidate; break; }
        }
        if (txtModel.Text.Length == 0 && defaultXml is not null)
            txtModel.Text = defaultXml;

        SetLinkState(false);
        SetProgress(0);
        SetStatus("就绪");
        lblTestStatus.Text = "就绪";

        Log("程序就绪。填写 IP 后点「连接仪表」；可先点「解析XML」查看属性表。");
        Log("测试1：遍历全部寄存器；测试2：按次数循环读写并统计时延（可随时停止）。");
        Log("原始报文：菜单「工具 → 原始报文调试…」发送报文并回收收发帧。");
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }

    private void statusRight_Click(object sender, EventArgs e)
    {

    }

    private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
    {

    }

    private void btnTest2_Click(object sender, EventArgs e)
    {

    }

    private void btnWeb_Click(object sender, EventArgs e)
    {

    }

    private void btnTest1_Click(object sender, EventArgs e)
    {

    }

    private void btnSave1_Click(object sender, EventArgs e)
    {

    }

    // ================================================================ 测试3：物理性能（一次性读取）

    /// <summary>
    /// 测试3 主流程：一次性读取 8 张物理性能卡片对应的参数，填入卡片与明细表。
    /// · 6 张物理量卡：按 t3_physical.json 配置的寄存器各读一次（不回写、不循环）。
    /// · 仪表连接状态 / 网络连接状态：取客户端连接与链路状态，不读寄存器。
    /// · 未配置地址的物理量卡：卡片显示 —，明细行状态为「未配置」。
    /// </summary>
    private async Task RunTest3Async()
    {
        if (!_client.IsConnected)
        {
            MessageBox.Show(this, "请先连接仪表。", "未连接",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 重新载入配置（允许用户不改代码、直接编辑 t3_physical.json 后重跑）
        _physConfig = PhysicalMetricsLoader.Load();
        _physRows.Clear();
        dgv3?.Rows.Clear();
        ResetT3Cards();

        _perfAllowMs = (int)numAllow.Value;   // 测试3 也用它做「时延是否超出允许超时」的判定

        _t3Cts?.Dispose();
        _t3Cts = new CancellationTokenSource();
        CancellationToken ct = _t3Cts.Token;
        _t3LastTxOk = false;

        var stopwatch = Stopwatch.StartNew();
        int ok = 0, fail = 0, timeout = 0, notConfigured = 0;

        Log($"测试3 开始：一次性读取 {_physConfig.Cards.Count} 张物理性能卡片" +
            $"（允许超时 {(int)numAllow.Value} ms）");
        SetStatus("测试3 读取中…");
        SetProgress(0);

        int seq = 0;
        foreach (var m in _physConfig.Cards)
        {
            ct.ThrowIfCancellationRequested();
            seq++;

            if (m.IsConnection)
            {
                bool online = _client.IsConnected;
                var row = new PhysRow
                {
                    Seq = seq,
                    Tag = m.Tag,
                    Description = m.Desc,
                    Type = "状态",
                    Unit = m.Unit,
                    Value = online ? "在线" : "离线",
                    RawHex = "—",
                    Operation = "状态",
                    LatencyMs = 0,
                    Status = online ? "在线" : "离线"
                };
                AddPhysRow(row);
                SetT3CardById(m.Id, online ? "在线" : "离线", online);
                if (online) ok++; else fail++;
                continue;
            }

            if (m.IsNetwork)
            {
                // 网络连接状态：TCP 链路是否连通。已连接即「通」；若本轮有寄存器读取失败，
                // 在详情里提示「有读取失败」，方便定位是链路还是单个地址的问题。
                bool linkOk = _client.IsConnected;
                string detail = _t3LastTxOk
                    ? "链路连通，本轮寄存器读取成功"
                    : "链路连通，但本轮未捕获到成功的寄存器读取（可能有地址未配置或读取失败）";
                var row = new PhysRow
                {
                    Seq = seq,
                    Tag = m.Tag,
                    Description = m.Desc,
                    Type = "状态",
                    Unit = m.Unit,
                    Value = linkOk ? "通" : "断",
                    RawHex = "—",
                    Operation = "状态",
                    LatencyMs = 0,
                    Status = linkOk ? "通" : "断",
                    Detail = detail
                };
                AddPhysRow(row);
                SetT3CardById(m.Id, linkOk ? "通" : "断", linkOk);
                if (linkOk) ok++; else fail++;
                continue;
            }

            // ---- 物理量卡（register）----
            if (!m.NeedsRead)
            {
                notConfigured++;
                var row = new PhysRow
                {
                    Seq = seq,
                    Tag = m.Tag,
                    Description = m.Desc,
                    Type = m.DataType,
                    Unit = m.Unit,
                    Value = "—",
                    RawHex = "—",
                    Operation = "读取",
                    LatencyMs = 0,
                    Status = "未配置",
                    Detail = "请在 t3_physical.json 填写该卡片的 address/length"
                };
                AddPhysRow(row);
                SetT3CardById(m.Id, "—");
                continue;
            }

            var read = await ReadPhysicalAsync(m, ct);
            read.Row.Seq = seq;
            AddPhysRow(read.Row);

            if (read.Row.Status == "Success") { ok++; _t3LastTxOk = true; SetT3CardById(m.Id, read.Row.Value, true); }
            else if (read.Row.Status == "Timeout") { timeout++; SetT3CardById(m.Id, "超时", false); }
            else { fail++; SetT3CardById(m.Id, "失败", false); }

            SetProgress(seq / (double)_physConfig.Cards.Count);
            SetStatus($"测试3 读取中…（{seq}/{_physConfig.Cards.Count}）");
        }

        stopwatch.Stop();
        double elapsed = stopwatch.ElapsedMilliseconds;

        string instrument = _client.IsConnected ? "在线" : "离线";
        _physResult = new PhysRunResult
        {
            StartedAt = DateTime.Now,
            ElapsedMs = elapsed,
            Ok = ok,
            Fail = fail,
            Timeout = timeout,
            NotConfigured = notConfigured,
            InstrumentConn = instrument,
            NetworkConn = _client.IsConnected ? "通" : "断",
            Device = $"{cboIp.Text.Trim()}:{txtPort.Text.Trim()}",
            Rows = _physRows.ToList()
        };

        TestRecordStore.Add(TestKind.Test3, new Dictionary<string, string>
        {
            ["仪表IP"] = cboIp.Text.Trim(),
            ["端口"] = txtPort.Text.Trim(),
            ["协议"] = cboProto.Text,
            ["输出电压均值"] = AverageOf(_physRows, "输出电压").ToString("F3"),
            ["负载电流均值"] = AverageOf(_physRows, "负载电流").ToString("F3"),
            ["负载功耗均值"] = AverageOf(_physRows, "负载功耗").ToString("F3"),
            ["信噪比均值"] = AverageOf(_physRows, "信噪比").ToString("F3"),
            ["测试次数"] = "1"
        });
        _t3Cts?.Dispose();
        _t3Cts = null;
        SetProgress(1);
        SetBusy(false);
        btnTest3.Enabled = _client.IsConnected;
        btnSave3.Enabled = _physRows.Count > 0;

        Log($"测试3 完成：读取 {_physRows.Count} 项，成功 {ok}，失败 {fail}，超时 {timeout}，" +
            $"未配置 {notConfigured}，用时 {elapsed:F0} ms");
        SetStatus("测试3 完成");
        lblTestStatus.Text = $"测试3 物理性能：成功 {ok} / 失败 {fail} / 未配置 {notConfigured}，用时 {elapsed:F0} ms";
    }

    /// <summary>一次性读一张物理量卡对应的寄存器，返回该行与解析值。</summary>
    private async Task<(PhysRow Row, ushort[]? Regs)> ReadPhysicalAsync(PhysicalMetric m, CancellationToken ct)
    {
        long t0 = Stopwatch.GetTimestamp();
        string raw = "—", value = "—";
        string status = "未配置";
        string detail = "";
        ushort[]? regs = null;

        try
        {
            regs = m.FunctionCode == 0x04
                ? await _client.ReadInputAsync(m.Offset, (ushort)m.Length, ct)
                : await _client.ReadHoldingAsync(m.Offset, (ushort)m.Length, ct);

            raw = "[" + string.Join(",", regs.Select(r => r.ToString("X4"))) + "]";
            value = ApplyScale(ModbusTcpClient.FormatValue(regs, m.DataType, m.ByteLittle, m.WordLittle), m);

            double ms = ElapsedMs(t0);
            if (ms > _perfAllowMs) { status = "Timeout"; detail = $"时延 {ms:F1} ms 超出允许 {_perfAllowMs} ms"; }
            else status = "Success";
            _t3LastTxOk = true;
        }
        catch (OperationCanceledException)
        {
            throw;   // 取消：交给外层
        }
        catch (TimeoutException)
        {
            status = "Timeout";
            detail = $"等待响应超时（>{_client.TimeoutMs} ms）";
        }
        catch (ModbusException ex)
        {
            status = "Fail";
            detail = $"异常码 {ex.ExceptionCode}（{FrameCodec.ExceptionText(ex.ExceptionCode)}）";
        }
        catch (Exception ex)
        {
            status = "Fail";
            detail = ex.Message;
        }

        var row = new PhysRow
        {
            Seq = 0,
            Tag = m.Tag,
            Description = m.Desc,
            Type = m.DataType,
            Unit = m.Unit,
            Value = status == "Success" ? value : "—",
            RawHex = status == "Success" ? raw : "—",
            Operation = "读取",
            LatencyMs = status == "Success" ? ElapsedMs(t0) : 0,
            Status = status,
            Detail = detail
        };
        return (row, regs);
    }

    /// <summary>把解析值乘以可选换算系数（scaleFactor≠0 时）。</summary>
    private static string ApplyScale(string raw, PhysicalMetric m)
    {
        if (m.ScaleFactor != 0 && double.TryParse(raw, out double v))
            return (v * m.ScaleFactor).ToString("G7");
        return raw;
    }

    /// <summary>把一行物理参数贴进明细表（顺序追加，保留 400 行上限）。</summary>
    private void AddPhysRow(PhysRow row)
    {
        _physRows.Add(row);

        if (dgv3 is null) return;
        try
        {
            dgv3.SuspendLayout();
            int seq = _physRows.Count;
            dgv3.Rows.Add(
                seq.ToString(), row.Tag, row.Description, row.Type, row.Unit,
                row.Value, row.RawHex, row.Operation,
                row.LatencyMs == 0 ? "—" : row.LatencyMs.ToString("F1"),
                row.Status);

            var gridRow = dgv3.Rows[dgv3.Rows.Count - 1];
            var statusCell = gridRow.Cells[colT3Status.Index];
            statusCell.Style.ForeColor = PhysStatusColor(row.Status);
            statusCell.Style.Font = BoldCellFont;
            if (row.IsBad)
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 244);

            while (dgv3.Rows.Count > 400)
                dgv3.Rows.RemoveAt(dgv3.Rows.Count - 1);
        }
        catch (Exception)
        {
            // 用户正在操作表格时忽略这一拍的插入
        }
        finally
        {
            dgv3.ResumeLayout();
        }
    }

    /// <summary>物理性能明细状态配色：成功/在线/通=绿，失败/超时/离线/断=红，未配置=灰。</summary>
    private static Color PhysStatusColor(string s) => s switch
    {
        "Success" or "在线" or "通" => Color.FromArgb(22, 163, 74),
        "Fail" or "失败" or "离线" or "断" => Color.FromArgb(220, 38, 38),
        "Timeout" or "超时" => Color.FromArgb(217, 119, 6),
        _ => Color.FromArgb(140, 146, 152)
    };

    private void menuAbout_Click(object sender, EventArgs e)
    {

    }

    private void numCycle_ValueChanged(object sender, EventArgs e)
    {

    }

    private void btnConnect_Click(object sender, EventArgs e)
    {

    }

    private void menuTest_Click(object sender, EventArgs e)
    {

    }

    private void chkDeterministicCycle_CheckedChanged(object sender, EventArgs e)
    {

    }
}




