namespace KLReader
{
    partial class MainForm
    {
        /// <summary>设计器所需的组件容器。</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            menuStrip = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuNew = new ToolStripMenuItem();
            menuOpenCfg = new ToolStripMenuItem();
            menuSaveCfg = new ToolStripMenuItem();
            menuSaveAs = new ToolStripMenuItem();
            menuRecords = new ToolStripMenuItem();
            menuRecord1 = new ToolStripMenuItem();
            menuRecord2 = new ToolStripMenuItem();
            menuRecord3 = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            menuModel = new ToolStripMenuItem();
            menuGenModel = new ToolStripMenuItem();
            menuValidateModel = new ToolStripMenuItem();
            menuVerifyModel = new ToolStripMenuItem();
            menuVerifySaveXml = new ToolStripMenuItem();
            menuTest = new ToolStripMenuItem();
            menuAccess = new ToolStripMenuItem();
            menuTest1 = new ToolStripMenuItem();
            menuTools = new ToolStripMenuItem();
            _backItem = new ToolStripMenuItem();
            menuRawFrame = new ToolStripMenuItem();
            menuClearLog = new ToolStripMenuItem();
            menuOpenReport = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuHelpDoc = new ToolStripMenuItem();
            menuAbout = new ToolStripMenuItem();
            pnlConfig = new Panel();
            cfgRow3 = new FlowLayoutPanel();
            lblModel = new Label();
            txtModel = new TextBox();
            btnBrowseModel = new Button();
            btnParseXml = new Button();
            btnSaveModel = new Button();
            lblCert = new Label();
            txtCert = new TextBox();
            btnBrowseCert = new Button();
            cfgRow2 = new FlowLayoutPanel();
            lblTimeout = new Label();
            txtTimeout = new TextBox();
            lblInterval = new Label();
            txtInterval = new TextBox();
            chkDeterministicCycle = new CheckBox();
            lblCycle = new Label();
            txtCycle = new TextBox();
            lblByteOrder = new Label();
            cboByteOrder = new ComboBox();
            lblWordOrder = new Label();
            cboWordOrder = new ComboBox();
            chkMergeRead = new CheckBox();
            cfgRow1 = new FlowLayoutPanel();
            lblCfgTitle = new Label();
            lblIp = new Label();
            cboIp = new ComboBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblProto = new Label();
            cboProto = new ComboBox();
            lblSlave = new Label();
            txtSlave = new TextBox();
            btnConnect = new Button();
            lblLink = new Label();
            textBox1 = new TextBox();
            lblAllow = new Label();
            numAllow = new NumericUpDown();
            pnlTest = new Panel();
            testFlow = new FlowLayoutPanel();
            lblTestTitle = new Label();
            btnTest1 = new Button();
            btnSave1 = new Button();
            btnTest2 = new Button();
            btnSave2 = new Button();
            btnTest3 = new Button();
            btnSave3 = new Button();
            btnWeb = new Button();
            pnlResult = new Panel();
            lblResultTitle = new Label();
            pnlTrack = new Panel();
            pnlFill = new Panel();
            lblTestStatus = new Label();
            splitMain = new SplitContainer();
            tabResult = new TabControl();
            tabPage1 = new TabPage();
            dgv = new BufferedDataGridView();
            colTag = new DataGridViewTextBoxColumn();
            colSet = new DataGridViewTextBoxColumn();
            colDesc = new DataGridViewTextBoxColumn();
            colAddr = new DataGridViewTextBoxColumn();
            colLen = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colRw = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colRaw = new DataGridViewTextBoxColumn();
            colResult = new DataGridViewTextBoxColumn();
            colDetail = new DataGridViewTextBoxColumn();
            tabPage2 = new TabPage();
            perfLayout = new TableLayoutPanel();
            pnlCards = new Panel();
            perfTlp = new TableLayoutPanel();
            pnlPerfCard1 = new Panel();
            lblPerfVal1 = new Label();
            lblPerfUnit1 = new Label();
            lblPerfHead1 = new Label();
            pnlPerfCard2 = new Panel();
            lblPerfVal2 = new Label();
            lblPerfUnit2 = new Label();
            lblPerfHead2 = new Label();
            pnlPerfCard3 = new Panel();
            lblPerfVal3 = new Label();
            lblPerfUnit3 = new Label();
            lblPerfHead3 = new Label();
            pnlPerfCard4 = new Panel();
            lblPerfVal4 = new Label();
            lblPerfUnit4 = new Label();
            lblPerfHead4 = new Label();
            pnlPerfCard5 = new Panel();
            lblPerfVal5 = new Label();
            lblPerfUnit5 = new Label();
            lblPerfHead5 = new Label();
            pnlPerfCard6 = new Panel();
            lblPerfVal6 = new Label();
            lblPerfUnit6 = new Label();
            lblPerfHead6 = new Label();
            pnlPerfCard7 = new Panel();
            lblPerfVal7 = new Label();
            lblPerfUnit7 = new Label();
            lblPerfHead7 = new Label();
            pnlPerfCard8 = new Panel();
            lblPerfVal8 = new Label();
            lblPerfUnit8 = new Label();
            lblPerfHead8 = new Label();
            pnlPerfCard9 = new Panel();
            lblPerfVal9 = new Label();
            lblPerfUnit9 = new Label();
            lblPerfHead9 = new Label();
            pnlPerfCard10 = new Panel();
            lblPerfVal10 = new Label();
            lblPerfUnit10 = new Label();
            lblPerfHead10 = new Label();
            pnlPerfCard11 = new Panel();
            lblPerfVal11 = new Label();
            lblPerfUnit11 = new Label();
            lblPerfHead11 = new Label();
            pnlPerfCard12 = new Panel();
            lblPerfVal12 = new Label();
            lblPerfUnit12 = new Label();
            lblPerfHead12 = new Label();
            pnlPerfBar = new Panel();
            lblPerfHint = new Label();
            chkAutoOpenReport = new CheckBox();
            btnReport = new Button();
            dgv2 = new DataGridView();
            colPerf1 = new DataGridViewTextBoxColumn();
            colPerf2 = new DataGridViewTextBoxColumn();
            colPerf3 = new DataGridViewTextBoxColumn();
            colPerf4 = new DataGridViewTextBoxColumn();
            colPerf5 = new DataGridViewTextBoxColumn();
            colPerf6 = new DataGridViewTextBoxColumn();
            colPerf7 = new DataGridViewTextBoxColumn();
            colPerf8 = new DataGridViewTextBoxColumn();
            colPerf9 = new DataGridViewTextBoxColumn();
            colPerf10 = new DataGridViewTextBoxColumn();
            tabPage3 = new TabPage();
            t3Layout = new TableLayoutPanel();
            pnlT3Cards = new Panel();
            t3Tlp = new TableLayoutPanel();
            pnlT3Card1 = new Panel();
            lblT3Val1 = new Label();
            lblT3Unit1 = new Label();
            lblT3Head1 = new Label();
            pnlT3Card2 = new Panel();
            lblT3Val2 = new Label();
            lblT3Unit2 = new Label();
            lblT3Head2 = new Label();
            pnlT3Card3 = new Panel();
            lblT3Val3 = new Label();
            lblT3Unit3 = new Label();
            lblT3Head3 = new Label();
            pnlT3Card4 = new Panel();
            lblT3Val4 = new Label();
            lblT3Unit4 = new Label();
            lblT3Head4 = new Label();
            pnlT3Card5 = new Panel();
            lblT3Val5 = new Label();
            lblT3Unit5 = new Label();
            lblT3Head5 = new Label();
            pnlT3Card6 = new Panel();
            lblT3Val6 = new Label();
            lblT3Unit6 = new Label();
            lblT3Head6 = new Label();
            pnlT3Card7 = new Panel();
            lblT3Val7 = new Label();
            lblT3Unit7 = new Label();
            lblT3Head7 = new Label();
            pnlT3Card8 = new Panel();
            lblT3Val8 = new Label();
            lblT3Unit8 = new Label();
            lblT3Head8 = new Label();
            lblT3Hint = new Label();
            dgv3 = new DataGridView();
            colT31 = new DataGridViewTextBoxColumn();
            colT32 = new DataGridViewTextBoxColumn();
            colT33 = new DataGridViewTextBoxColumn();
            colT34 = new DataGridViewTextBoxColumn();
            colT35 = new DataGridViewTextBoxColumn();
            colT36 = new DataGridViewTextBoxColumn();
            colT37 = new DataGridViewTextBoxColumn();
            colT38 = new DataGridViewTextBoxColumn();
            colT39 = new DataGridViewTextBoxColumn();
            colT310 = new DataGridViewTextBoxColumn();
            pnlLog = new Panel();
            lblLogTitle = new Label();
            txtLog = new TextBox();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusSpring = new ToolStripStatusLabel();
            statusRight = new ToolStripStatusLabel();
            viewNav = new ToolStrip();
            viewNavBack = new ToolStripButton();
            viewNavSep = new ToolStripSeparator();
            viewNavLabel = new ToolStripLabel();
            viewHost = new Panel();
            menuStrip.SuspendLayout();
            pnlConfig.SuspendLayout();
            cfgRow3.SuspendLayout();
            cfgRow2.SuspendLayout();
            cfgRow1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAllow).BeginInit();
            pnlTest.SuspendLayout();
            testFlow.SuspendLayout();
            pnlResult.SuspendLayout();
            pnlTrack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            tabResult.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            tabPage2.SuspendLayout();
            perfLayout.SuspendLayout();
            pnlCards.SuspendLayout();
            perfTlp.SuspendLayout();
            pnlPerfCard1.SuspendLayout();
            pnlPerfCard2.SuspendLayout();
            pnlPerfCard3.SuspendLayout();
            pnlPerfCard4.SuspendLayout();
            pnlPerfCard5.SuspendLayout();
            pnlPerfCard6.SuspendLayout();
            pnlPerfCard7.SuspendLayout();
            pnlPerfCard8.SuspendLayout();
            pnlPerfCard9.SuspendLayout();
            pnlPerfCard10.SuspendLayout();
            pnlPerfCard11.SuspendLayout();
            pnlPerfCard12.SuspendLayout();
            pnlPerfBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv2).BeginInit();
            tabPage3.SuspendLayout();
            t3Layout.SuspendLayout();
            pnlT3Cards.SuspendLayout();
            t3Tlp.SuspendLayout();
            pnlT3Card1.SuspendLayout();
            pnlT3Card2.SuspendLayout();
            pnlT3Card3.SuspendLayout();
            pnlT3Card4.SuspendLayout();
            pnlT3Card5.SuspendLayout();
            pnlT3Card6.SuspendLayout();
            pnlT3Card7.SuspendLayout();
            pnlT3Card8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv3).BeginInit();
            pnlLog.SuspendLayout();
            statusStrip.SuspendLayout();
            viewNav.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuModel, menuTest, menuTools, menuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(5, 2, 0, 2);
            menuStrip.Size = new Size(1232, 25);
            menuStrip.TabIndex = 0;
            menuStrip.ItemClicked += menuStrip_ItemClicked;
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuNew, menuOpenCfg, menuSaveCfg, menuSaveAs, menuRecords, menuExit });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(44, 21);
            menuFile.Text = "文件";
            // 
            // menuNew
            // 
            menuNew.Name = "menuNew";
            menuNew.Size = new Size(134, 22);
            menuNew.Text = "新建";
            menuNew.Click += MenuNew_Click;
            // 
            // menuOpenCfg
            // 
            menuOpenCfg.Name = "menuOpenCfg";
            menuOpenCfg.Size = new Size(134, 22);
            menuOpenCfg.Text = "打开配置…";
            menuOpenCfg.Click += MenuOpenCfg_Click;
            // 
            // menuSaveCfg
            // 
            menuSaveCfg.Name = "menuSaveCfg";
            menuSaveCfg.Size = new Size(134, 22);
            menuSaveCfg.Text = "保存配置";
            menuSaveCfg.Click += MenuSaveCfg_Click;
            // 
            // menuSaveAs
            // 
            menuSaveAs.Name = "menuSaveAs";
            menuSaveAs.Size = new Size(134, 22);
            menuSaveAs.Text = "另存为…";
            menuSaveAs.Click += MenuSaveAs_Click;
            // 
            // menuRecords
            // 
            menuRecords.DropDownItems.AddRange(new ToolStripItem[] { menuRecord1, menuRecord2, menuRecord3 });
            menuRecords.Name = "menuRecords";
            menuRecords.Size = new Size(134, 22);
            menuRecords.Text = "测试记录";
            // 
            // menuRecord1
            // 
            menuRecord1.Name = "menuRecord1";
            menuRecord1.Size = new Size(107, 22);
            menuRecord1.Text = "测试1";
            menuRecord1.Click += MenuRecord1_Click;
            // 
            // menuRecord2
            // 
            menuRecord2.Name = "menuRecord2";
            menuRecord2.Size = new Size(107, 22);
            menuRecord2.Text = "测试2";
            menuRecord2.Click += MenuRecord2_Click;
            // 
            // menuRecord3
            // 
            menuRecord3.Name = "menuRecord3";
            menuRecord3.Size = new Size(107, 22);
            menuRecord3.Text = "测试3";
            menuRecord3.Click += MenuRecord3_Click;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(134, 22);
            menuExit.Text = "退出";
            // 
            // menuModel
            // 
            menuModel.DropDownItems.AddRange(new ToolStripItem[] { menuGenModel, menuValidateModel, menuVerifyModel, menuVerifySaveXml });
            menuModel.Name = "menuModel";
            menuModel.Size = new Size(44, 21);
            menuModel.Text = "模型";
            // 
            // menuGenModel
            // 
            menuGenModel.Name = "menuGenModel";
            menuGenModel.Size = new Size(160, 22);
            menuGenModel.Text = "生成信息模型…";
            menuGenModel.Click += MenuGenModel_Click;
            // 
            // menuValidateModel
            // 
            menuValidateModel.Name = "menuValidateModel";
            menuValidateModel.Size = new Size(160, 22);
            menuValidateModel.Text = "校验信息模型…";
            menuValidateModel.Click += MenuValidateModel_Click;
            // 
            // menuVerifyModel
            // 
            menuVerifyModel.Name = "menuVerifyModel";
            menuVerifyModel.Size = new Size(160, 22);
            menuVerifyModel.Text = "解析模型文件";
            // 
            // menuVerifySaveXml
            // 
            menuVerifySaveXml.Name = "menuVerifySaveXml";
            menuVerifySaveXml.Size = new Size(160, 22);
            menuVerifySaveXml.Text = "校验保存XML…";
            menuVerifySaveXml.Click += MenuVerifySaveXml_Click;
            // 
            // menuTest
            // 
            menuTest.DropDownItems.AddRange(new ToolStripItem[] { menuAccess, menuTest1 });
            menuTest.Name = "menuTest";
            menuTest.Size = new Size(44, 21);
            menuTest.Text = "测试";
            menuTest.Click += menuTest_Click;
            // 
            // menuAccess
            // 
            menuAccess.Name = "menuAccess";
            menuAccess.Size = new Size(148, 22);
            menuAccess.Text = "仪表接入测试";
            menuAccess.Click += MenuAccess_Click;
            // 
            // menuTest1
            // 
            menuTest1.Name = "menuTest1";
            menuTest1.Size = new Size(148, 22);
            menuTest1.Text = "仪表性能测试";
            // 
            // menuTools
            // 
            menuTools.DropDownItems.AddRange(new ToolStripItem[] { _backItem, menuRawFrame, menuClearLog, menuOpenReport });
            menuTools.Name = "menuTools";
            menuTools.Size = new Size(44, 21);
            menuTools.Text = "工具";
            // 
            // _backItem
            // 
            _backItem.Enabled = false;
            _backItem.Name = "_backItem";
            _backItem.Size = new Size(172, 22);
            _backItem.Text = "返回性能测试";
            _backItem.Click += ViewNavBack_Click;
            // 
            // menuRawFrame
            // 
            menuRawFrame.Name = "menuRawFrame";
            menuRawFrame.Size = new Size(172, 22);
            menuRawFrame.Text = "原始报文调试…";
            // 
            // menuClearLog
            // 
            menuClearLog.Name = "menuClearLog";
            menuClearLog.Size = new Size(172, 22);
            menuClearLog.Text = "清空通信日志";
            // 
            // menuOpenReport
            // 
            menuOpenReport.Name = "menuOpenReport";
            menuOpenReport.Size = new Size(172, 22);
            menuOpenReport.Text = "打开最近测试报告";
            menuOpenReport.Click += MenuOpenReport_Click;
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpDoc, menuAbout });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(44, 21);
            menuHelp.Text = "帮助";
            // 
            // menuHelpDoc
            // 
            menuHelpDoc.Name = "menuHelpDoc";
            menuHelpDoc.Size = new Size(124, 22);
            menuHelpDoc.Text = "使用说明";
            menuHelpDoc.Click += MenuHelpDoc_Click;
            // 
            // menuAbout
            // 
            menuAbout.Name = "menuAbout";
            menuAbout.Size = new Size(124, 22);
            menuAbout.Text = "关于";
            menuAbout.Click += menuAbout_Click;
            // 
            // pnlConfig
            // 
            pnlConfig.BackColor = Color.FromArgb(242, 243, 245);
            pnlConfig.Controls.Add(cfgRow3);
            pnlConfig.Controls.Add(cfgRow2);
            pnlConfig.Controls.Add(cfgRow1);
            pnlConfig.Dock = DockStyle.Top;
            pnlConfig.Location = new Point(0, 25);
            pnlConfig.Margin = new Padding(2);
            pnlConfig.Name = "pnlConfig";
            pnlConfig.Size = new Size(1232, 126);
            pnlConfig.TabIndex = 1;
            // 
            // cfgRow3
            // 
            cfgRow3.Controls.Add(lblModel);
            cfgRow3.Controls.Add(txtModel);
            cfgRow3.Controls.Add(btnBrowseModel);
            cfgRow3.Controls.Add(btnParseXml);
            cfgRow3.Controls.Add(btnSaveModel);
            cfgRow3.Controls.Add(lblCert);
            cfgRow3.Controls.Add(txtCert);
            cfgRow3.Controls.Add(btnBrowseCert);
            cfgRow3.Dock = DockStyle.Top;
            cfgRow3.Location = new Point(0, 80);
            cfgRow3.Name = "cfgRow3";
            cfgRow3.Padding = new Padding(4, 4, 4, 0);
            cfgRow3.Size = new Size(1232, 40);
            cfgRow3.TabIndex = 0;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(6, 4);
            lblModel.Margin = new Padding(2, 0, 2, 0);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(83, 17);
            lblModel.TabIndex = 21;
            lblModel.Text = "设备描述文件:";
            // 
            // txtModel
            // 
            txtModel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtModel.Location = new Point(93, 6);
            txtModel.Margin = new Padding(2);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(404, 23);
            txtModel.TabIndex = 22;
            // 
            // btnBrowseModel
            // 
            btnBrowseModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseModel.BackColor = Color.White;
            btnBrowseModel.Cursor = Cursors.Hand;
            btnBrowseModel.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnBrowseModel.FlatStyle = FlatStyle.Flat;
            btnBrowseModel.Location = new Point(501, 6);
            btnBrowseModel.Margin = new Padding(2);
            btnBrowseModel.Name = "btnBrowseModel";
            btnBrowseModel.Size = new Size(80, 25);
            btnBrowseModel.TabIndex = 23;
            btnBrowseModel.Text = "浏览...";
            btnBrowseModel.UseVisualStyleBackColor = false;
            // 
            // btnParseXml
            // 
            btnParseXml.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnParseXml.BackColor = Color.White;
            btnParseXml.Cursor = Cursors.Hand;
            btnParseXml.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnParseXml.FlatStyle = FlatStyle.Flat;
            btnParseXml.Location = new Point(585, 6);
            btnParseXml.Margin = new Padding(2);
            btnParseXml.Name = "btnParseXml";
            btnParseXml.Size = new Size(100, 25);
            btnParseXml.TabIndex = 24;
            btnParseXml.Text = "解析XML";
            btnParseXml.UseVisualStyleBackColor = false;
            // 
            // btnSaveModel
            // 
            btnSaveModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveModel.BackColor = Color.White;
            btnSaveModel.Cursor = Cursors.Hand;
            btnSaveModel.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnSaveModel.FlatStyle = FlatStyle.Flat;
            btnSaveModel.Location = new Point(689, 6);
            btnSaveModel.Margin = new Padding(2);
            btnSaveModel.Name = "btnSaveModel";
            btnSaveModel.Size = new Size(120, 25);
            btnSaveModel.TabIndex = 25;
            btnSaveModel.Text = "校验保存XML";
            btnSaveModel.UseVisualStyleBackColor = false;
            // 
            // lblCert
            // 
            lblCert.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCert.AutoSize = true;
            lblCert.Location = new Point(813, 4);
            lblCert.Margin = new Padding(2, 0, 2, 0);
            lblCert.Name = "lblCert";
            lblCert.Size = new Size(59, 17);
            lblCert.TabIndex = 26;
            lblCert.Text = "证书目录:";
            // 
            // txtCert
            // 
            txtCert.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCert.Location = new Point(876, 6);
            txtCert.Margin = new Padding(2);
            txtCert.Name = "txtCert";
            txtCert.Size = new Size(58, 23);
            txtCert.TabIndex = 27;
            txtCert.Text = "certs";
            // 
            // btnBrowseCert
            // 
            btnBrowseCert.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseCert.BackColor = Color.White;
            btnBrowseCert.Cursor = Cursors.Hand;
            btnBrowseCert.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnBrowseCert.FlatStyle = FlatStyle.Flat;
            btnBrowseCert.Location = new Point(938, 6);
            btnBrowseCert.Margin = new Padding(2);
            btnBrowseCert.Name = "btnBrowseCert";
            btnBrowseCert.Size = new Size(80, 25);
            btnBrowseCert.TabIndex = 28;
            btnBrowseCert.Text = "浏览...";
            btnBrowseCert.UseVisualStyleBackColor = false;
            // 
            // cfgRow2
            // 
            cfgRow2.Controls.Add(lblTimeout);
            cfgRow2.Controls.Add(txtTimeout);
            cfgRow2.Controls.Add(lblInterval);
            cfgRow2.Controls.Add(txtInterval);
            cfgRow2.Controls.Add(chkDeterministicCycle);
            cfgRow2.Controls.Add(lblCycle);
            cfgRow2.Controls.Add(txtCycle);
            cfgRow2.Controls.Add(lblByteOrder);
            cfgRow2.Controls.Add(cboByteOrder);
            cfgRow2.Controls.Add(lblWordOrder);
            cfgRow2.Controls.Add(cboWordOrder);
            cfgRow2.Controls.Add(chkMergeRead);
            cfgRow2.Dock = DockStyle.Top;
            cfgRow2.Location = new Point(0, 40);
            cfgRow2.Name = "cfgRow2";
            cfgRow2.Padding = new Padding(4, 4, 4, 0);
            cfgRow2.Size = new Size(1232, 40);
            cfgRow2.TabIndex = 1;
            // 
            // lblTimeout
            // 
            lblTimeout.Location = new Point(6, 4);
            lblTimeout.Margin = new Padding(2, 0, 2, 0);
            lblTimeout.Name = "lblTimeout";
            lblTimeout.Size = new Size(82, 18);
            lblTimeout.TabIndex = 11;
            lblTimeout.Text = "超时时间 (s):";
            // 
            // txtTimeout
            // 
            txtTimeout.Location = new Point(92, 6);
            txtTimeout.Margin = new Padding(2);
            txtTimeout.Name = "txtTimeout";
            txtTimeout.Size = new Size(72, 23);
            txtTimeout.TabIndex = 12;
            txtTimeout.Text = "3";
            txtTimeout.TextAlign = HorizontalAlignment.Center;
            // 
            // lblInterval
            // 
            lblInterval.Location = new Point(168, 4);
            lblInterval.Margin = new Padding(2, 0, 2, 0);
            lblInterval.Name = "lblInterval";
            lblInterval.Size = new Size(100, 18);
            lblInterval.TabIndex = 13;
            lblInterval.Text = "读写间隔 (ms):";
            // 
            // txtInterval
            // 
            txtInterval.Location = new Point(272, 6);
            txtInterval.Margin = new Padding(2);
            txtInterval.Name = "txtInterval";
            txtInterval.Size = new Size(72, 23);
            txtInterval.TabIndex = 14;
            txtInterval.Text = "100";
            txtInterval.TextAlign = HorizontalAlignment.Center;
            // 
            // chkDeterministicCycle
            // 
            chkDeterministicCycle.BackgroundImageLayout = ImageLayout.Center;
            chkDeterministicCycle.Location = new Point(348, 6);
            chkDeterministicCycle.Margin = new Padding(2);
            chkDeterministicCycle.Name = "chkDeterministicCycle";
            chkDeterministicCycle.Size = new Size(123, 20);
            chkDeterministicCycle.TabIndex = 15;
            chkDeterministicCycle.Text = "确定性周期读写";
            chkDeterministicCycle.CheckedChanged += chkDeterministicCycle_CheckedChanged;
            // 
            // lblCycle
            // 
            lblCycle.AutoSize = true;
            lblCycle.Location = new Point(475, 4);
            lblCycle.Margin = new Padding(2, 0, 2, 0);
            lblCycle.Name = "lblCycle";
            lblCycle.Size = new Size(112, 17);
            lblCycle.TabIndex = 16;
            lblCycle.Text = "固定读写间隔 (ms):";
            // 
            // txtCycle
            // 
            txtCycle.Enabled = false;
            txtCycle.Location = new Point(591, 6);
            txtCycle.Margin = new Padding(2);
            txtCycle.Name = "txtCycle";
            txtCycle.Size = new Size(76, 23);
            txtCycle.TabIndex = 17;
            txtCycle.Text = "100";
            txtCycle.TextAlign = HorizontalAlignment.Center;
            // 
            // lblByteOrder
            // 
            lblByteOrder.AutoSize = true;
            lblByteOrder.Location = new Point(671, 4);
            lblByteOrder.Margin = new Padding(2, 0, 2, 0);
            lblByteOrder.Name = "lblByteOrder";
            lblByteOrder.Size = new Size(47, 17);
            lblByteOrder.TabIndex = 17;
            lblByteOrder.Text = "字节序:";
            // 
            // cboByteOrder
            // 
            cboByteOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cboByteOrder.FormattingEnabled = true;
            cboByteOrder.Location = new Point(722, 6);
            cboByteOrder.Margin = new Padding(2);
            cboByteOrder.Name = "cboByteOrder";
            cboByteOrder.Size = new Size(80, 25);
            cboByteOrder.TabIndex = 18;
            // 
            // lblWordOrder
            // 
            lblWordOrder.AutoSize = true;
            lblWordOrder.Location = new Point(806, 4);
            lblWordOrder.Margin = new Padding(2, 0, 2, 0);
            lblWordOrder.Name = "lblWordOrder";
            lblWordOrder.Size = new Size(35, 17);
            lblWordOrder.TabIndex = 19;
            lblWordOrder.Text = "字序:";
            // 
            // cboWordOrder
            // 
            cboWordOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWordOrder.FormattingEnabled = true;
            cboWordOrder.Location = new Point(845, 6);
            cboWordOrder.Margin = new Padding(2);
            cboWordOrder.Name = "cboWordOrder";
            cboWordOrder.Size = new Size(80, 25);
            cboWordOrder.TabIndex = 20;
            // 
            // chkMergeRead
            // 
            chkMergeRead.AutoSize = true;
            chkMergeRead.Location = new Point(927, 9);
            chkMergeRead.Margin = new Padding(0, 5, 8, 0);
            chkMergeRead.Name = "chkMergeRead";
            chkMergeRead.Size = new Size(75, 21);
            chkMergeRead.TabIndex = 21;
            chkMergeRead.Text = "合并读取";
            // 
            // cfgRow1
            // 
            cfgRow1.Controls.Add(lblCfgTitle);
            cfgRow1.Controls.Add(lblIp);
            cfgRow1.Controls.Add(cboIp);
            cfgRow1.Controls.Add(lblPort);
            cfgRow1.Controls.Add(txtPort);
            cfgRow1.Controls.Add(lblProto);
            cfgRow1.Controls.Add(cboProto);
            cfgRow1.Controls.Add(lblSlave);
            cfgRow1.Controls.Add(txtSlave);
            cfgRow1.Controls.Add(btnConnect);
            cfgRow1.Controls.Add(lblLink);
            cfgRow1.Dock = DockStyle.Top;
            cfgRow1.Location = new Point(0, 0);
            cfgRow1.Name = "cfgRow1";
            cfgRow1.Padding = new Padding(4, 4, 4, 0);
            cfgRow1.Size = new Size(1232, 40);
            cfgRow1.TabIndex = 2;
            // 
            // lblCfgTitle
            // 
            lblCfgTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            lblCfgTitle.Location = new Point(6, 4);
            lblCfgTitle.Margin = new Padding(2, 0, 2, 0);
            lblCfgTitle.Name = "lblCfgTitle";
            lblCfgTitle.Size = new Size(38, 16);
            lblCfgTitle.TabIndex = 0;
            lblCfgTitle.Text = "配置";
            // 
            // lblIp
            // 
            lblIp.Location = new Point(48, 4);
            lblIp.Margin = new Padding(2, 0, 2, 0);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(54, 18);
            lblIp.TabIndex = 1;
            lblIp.Text = "IP 地址:";
            // 
            // cboIp
            // 
            cboIp.FormattingEnabled = true;
            cboIp.Location = new Point(106, 6);
            cboIp.Margin = new Padding(2);
            cboIp.Name = "cboIp";
            cboIp.Size = new Size(130, 25);
            cboIp.TabIndex = 2;
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(240, 4);
            lblPort.Margin = new Padding(2, 0, 2, 0);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(35, 17);
            lblPort.TabIndex = 3;
            lblPort.Text = "端口:";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(279, 6);
            txtPort.Margin = new Padding(2);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(70, 23);
            txtPort.TabIndex = 4;
            txtPort.Text = "502";
            // 
            // lblProto
            // 
            lblProto.AutoSize = true;
            lblProto.Location = new Point(353, 4);
            lblProto.Margin = new Padding(2, 0, 2, 0);
            lblProto.Name = "lblProto";
            lblProto.Size = new Size(35, 17);
            lblProto.TabIndex = 5;
            lblProto.Text = "协议:";
            // 
            // cboProto
            // 
            cboProto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProto.FormattingEnabled = true;
            cboProto.Location = new Point(392, 6);
            cboProto.Margin = new Padding(2);
            cboProto.Name = "cboProto";
            cboProto.Size = new Size(140, 25);
            cboProto.TabIndex = 6;
            // 
            // lblSlave
            // 
            lblSlave.Location = new Point(536, 4);
            lblSlave.Margin = new Padding(2, 0, 2, 0);
            lblSlave.Name = "lblSlave";
            lblSlave.Size = new Size(70, 18);
            lblSlave.TabIndex = 7;
            lblSlave.Text = "从站 ID:";
            // 
            // txtSlave
            // 
            txtSlave.Location = new Point(610, 6);
            txtSlave.Margin = new Padding(2);
            txtSlave.Name = "txtSlave";
            txtSlave.Size = new Size(70, 23);
            txtSlave.TabIndex = 8;
            txtSlave.Text = "1";
            txtSlave.TextAlign = HorizontalAlignment.Center;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.FromArgb(0, 120, 212);
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(684, 6);
            btnConnect.Margin = new Padding(2);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(100, 30);
            btnConnect.TabIndex = 9;
            btnConnect.Text = "连接仪表";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // lblLink
            // 
            lblLink.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lblLink.ForeColor = Color.FromArgb(170, 175, 180);
            lblLink.Location = new Point(788, 4);
            lblLink.Margin = new Padding(2, 0, 2, 0);
            lblLink.Name = "lblLink";
            lblLink.Size = new Size(22, 21);
            lblLink.TabIndex = 10;
            lblLink.Text = "●";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(276, 13);
            textBox1.Margin = new Padding(2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(46, 23);
            textBox1.TabIndex = 4;
            textBox1.Text = "502";
            // 
            // lblAllow
            // 
            lblAllow.AutoSize = true;
            lblAllow.Location = new Point(2000, 49);
            lblAllow.Margin = new Padding(2, 0, 2, 0);
            lblAllow.Name = "lblAllow";
            lblAllow.Size = new Size(88, 17);
            lblAllow.TabIndex = 15;
            lblAllow.Text = "允许超时 (ms):";
            lblAllow.Visible = false;
            // 
            // numAllow
            // 
            numAllow.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numAllow.Location = new Point(2100, 46);
            numAllow.Margin = new Padding(2);
            numAllow.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numAllow.Name = "numAllow";
            numAllow.Size = new Size(56, 23);
            numAllow.TabIndex = 16;
            numAllow.Value = new decimal(new int[] { 500, 0, 0, 0 });
            numAllow.Visible = false;
            // 
            // pnlTest
            // 
            pnlTest.Controls.Add(testFlow);
            pnlTest.Dock = DockStyle.Top;
            pnlTest.Location = new Point(0, 151);
            pnlTest.Margin = new Padding(2);
            pnlTest.Name = "pnlTest";
            pnlTest.Size = new Size(1232, 78);
            pnlTest.TabIndex = 2;
            // 
            // testFlow
            // 
            testFlow.Controls.Add(lblTestTitle);
            testFlow.Controls.Add(btnTest1);
            testFlow.Controls.Add(btnSave1);
            testFlow.Controls.Add(btnTest2);
            testFlow.Controls.Add(btnSave2);
            testFlow.Controls.Add(btnTest3);
            testFlow.Controls.Add(btnSave3);
            testFlow.Controls.Add(btnWeb);
            testFlow.Dock = DockStyle.Fill;
            testFlow.Location = new Point(0, 0);
            testFlow.Name = "testFlow";
            testFlow.Padding = new Padding(10, 6, 10, 6);
            testFlow.Size = new Size(1232, 78);
            testFlow.TabIndex = 0;
            // 
            // lblTestTitle
            // 
            lblTestTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            lblTestTitle.Location = new Point(12, 6);
            lblTestTitle.Margin = new Padding(2, 0, 2, 0);
            lblTestTitle.Name = "lblTestTitle";
            lblTestTitle.Size = new Size(38, 16);
            lblTestTitle.TabIndex = 0;
            lblTestTitle.Text = "测试";
            // 
            // btnTest1
            // 
            btnTest1.BackColor = Color.FromArgb(228, 231, 235);
            btnTest1.Cursor = Cursors.Hand;
            btnTest1.Enabled = false;
            btnTest1.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 218);
            btnTest1.FlatAppearance.BorderSize = 0;
            btnTest1.FlatStyle = FlatStyle.Flat;
            btnTest1.ForeColor = Color.FromArgb(150, 155, 160);
            btnTest1.Location = new Point(54, 8);
            btnTest1.Margin = new Padding(2);
            btnTest1.Name = "btnTest1";
            btnTest1.Size = new Size(150, 36);
            btnTest1.TabIndex = 1;
            btnTest1.Text = "测试1(数据遍历)";
            btnTest1.UseVisualStyleBackColor = false;
            btnTest1.Click += btnTest1_Click;
            // 
            // btnSave1
            // 
            btnSave1.BackColor = Color.White;
            btnSave1.Cursor = Cursors.Hand;
            btnSave1.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnSave1.FlatStyle = FlatStyle.Flat;
            btnSave1.ForeColor = Color.FromArgb(36, 48, 63);
            btnSave1.Location = new Point(208, 8);
            btnSave1.Margin = new Padding(2);
            btnSave1.Name = "btnSave1";
            btnSave1.Size = new Size(130, 36);
            btnSave1.TabIndex = 2;
            btnSave1.Text = "保存测试1结果";
            btnSave1.UseVisualStyleBackColor = false;
            btnSave1.Click += btnSave1_Click;
            // 
            // btnTest2
            // 
            btnTest2.BackColor = Color.FromArgb(228, 231, 235);
            btnTest2.Cursor = Cursors.Hand;
            btnTest2.Enabled = false;
            btnTest2.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnTest2.FlatStyle = FlatStyle.Flat;
            btnTest2.ForeColor = Color.FromArgb(150, 155, 160);
            btnTest2.Location = new Point(342, 8);
            btnTest2.Margin = new Padding(2);
            btnTest2.Name = "btnTest2";
            btnTest2.Size = new Size(150, 36);
            btnTest2.TabIndex = 3;
            btnTest2.Text = "测试2(读写性能)";
            btnTest2.UseVisualStyleBackColor = false;
            btnTest2.Click += btnTest2_Click;
            // 
            // btnSave2
            // 
            btnSave2.BackColor = Color.White;
            btnSave2.Cursor = Cursors.Hand;
            btnSave2.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnSave2.FlatStyle = FlatStyle.Flat;
            btnSave2.ForeColor = Color.FromArgb(36, 48, 63);
            btnSave2.Location = new Point(496, 8);
            btnSave2.Margin = new Padding(2);
            btnSave2.Name = "btnSave2";
            btnSave2.Size = new Size(130, 36);
            btnSave2.TabIndex = 4;
            btnSave2.Text = "保存测试2结果";
            btnSave2.UseVisualStyleBackColor = false;
            // 
            // btnTest3
            // 
            btnTest3.BackColor = Color.FromArgb(228, 231, 235);
            btnTest3.Cursor = Cursors.Hand;
            btnTest3.Enabled = false;
            btnTest3.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnTest3.FlatStyle = FlatStyle.Flat;
            btnTest3.ForeColor = Color.FromArgb(150, 155, 160);
            btnTest3.Location = new Point(630, 8);
            btnTest3.Margin = new Padding(2);
            btnTest3.Name = "btnTest3";
            btnTest3.Size = new Size(150, 36);
            btnTest3.TabIndex = 5;
            btnTest3.Text = "测试3(物理性能)";
            btnTest3.UseVisualStyleBackColor = false;
            // 
            // btnSave3
            // 
            btnSave3.BackColor = Color.White;
            btnSave3.Cursor = Cursors.Hand;
            btnSave3.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnSave3.FlatStyle = FlatStyle.Flat;
            btnSave3.ForeColor = Color.FromArgb(36, 48, 63);
            btnSave3.Location = new Point(784, 8);
            btnSave3.Margin = new Padding(2);
            btnSave3.Name = "btnSave3";
            btnSave3.Size = new Size(130, 36);
            btnSave3.TabIndex = 6;
            btnSave3.Text = "保存测试3结果";
            btnSave3.UseVisualStyleBackColor = false;
            // 
            // btnWeb
            // 
            btnWeb.BackColor = Color.White;
            btnWeb.Cursor = Cursors.Hand;
            btnWeb.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            btnWeb.FlatStyle = FlatStyle.Flat;
            btnWeb.ForeColor = Color.FromArgb(36, 48, 63);
            btnWeb.Location = new Point(918, 8);
            btnWeb.Margin = new Padding(2);
            btnWeb.Name = "btnWeb";
            btnWeb.Size = new Size(70, 36);
            btnWeb.TabIndex = 7;
            btnWeb.Text = "WEB";
            btnWeb.UseVisualStyleBackColor = false;
            btnWeb.Click += btnWeb_Click;
            // 
            // pnlResult
            // 
            pnlResult.Controls.Add(lblResultTitle);
            pnlResult.Controls.Add(pnlTrack);
            pnlResult.Controls.Add(lblTestStatus);
            pnlResult.Dock = DockStyle.Top;
            pnlResult.Location = new Point(0, 229);
            pnlResult.Margin = new Padding(2);
            pnlResult.Name = "pnlResult";
            pnlResult.Size = new Size(1232, 51);
            pnlResult.TabIndex = 3;
            // 
            // lblResultTitle
            // 
            lblResultTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            lblResultTitle.Location = new Point(10, 5);
            lblResultTitle.Margin = new Padding(2, 0, 2, 0);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(64, 16);
            lblResultTitle.TabIndex = 0;
            lblResultTitle.Text = "测试结果";
            // 
            // pnlTrack
            // 
            pnlTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTrack.BackColor = Color.FromArgb(227, 230, 234);
            pnlTrack.Controls.Add(pnlFill);
            pnlTrack.Location = new Point(10, 24);
            pnlTrack.Margin = new Padding(2);
            pnlTrack.Name = "pnlTrack";
            pnlTrack.Size = new Size(1212, 8);
            pnlTrack.TabIndex = 1;
            // 
            // pnlFill
            // 
            pnlFill.BackColor = Color.FromArgb(34, 197, 94);
            pnlFill.Location = new Point(0, 0);
            pnlFill.Margin = new Padding(2);
            pnlFill.Name = "pnlFill";
            pnlFill.Size = new Size(0, 8);
            pnlFill.TabIndex = 0;
            // 
            // lblTestStatus
            // 
            lblTestStatus.AutoSize = true;
            lblTestStatus.ForeColor = Color.FromArgb(60, 65, 70);
            lblTestStatus.Location = new Point(10, 35);
            lblTestStatus.Margin = new Padding(2, 0, 2, 0);
            lblTestStatus.Name = "lblTestStatus";
            lblTestStatus.Size = new Size(298, 17);
            lblTestStatus.TabIndex = 2;
            lblTestStatus.Text = "测试1: 数据遍历    测试2: 读写性能    测试3: 物理性能";
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.Location = new Point(0, 280);
            splitMain.Margin = new Padding(2);
            splitMain.Name = "splitMain";
            splitMain.Orientation = Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(tabResult);
            splitMain.Panel1MinSize = 120;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlLog);
            splitMain.Panel2MinSize = 48;
            splitMain.Size = new Size(1232, 374);
            splitMain.SplitterDistance = 294;
            splitMain.SplitterWidth = 5;
            splitMain.TabIndex = 4;
            // 
            // tabResult
            // 
            tabResult.Controls.Add(tabPage1);
            tabResult.Controls.Add(tabPage2);
            tabResult.Controls.Add(tabPage3);
            tabResult.Dock = DockStyle.Fill;
            tabResult.Font = new Font("Microsoft YaHei UI", 10F);
            tabResult.ItemSize = new Size(180, 34);
            tabResult.Location = new Point(0, 0);
            tabResult.Margin = new Padding(2);
            tabResult.Name = "tabResult";
            tabResult.Padding = new Point(14, 6);
            tabResult.SelectedIndex = 0;
            tabResult.Size = new Size(1232, 294);
            tabResult.SizeMode = TabSizeMode.Fixed;
            tabResult.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(dgv);
            tabPage1.Location = new Point(4, 38);
            tabPage1.Margin = new Padding(2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2);
            tabPage1.Size = new Size(1224, 252);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "测试1: 数据遍历";
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 251, 253);
            dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(238, 242, 247);
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 242, 247);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.Columns.AddRange(new DataGridViewColumn[] { colTag, colSet, colDesc, colAddr, colLen, colType, colRw, colUnit, colValue, colRaw, colResult, colDetail });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle = dataGridViewCellStyle3;
            dgv.Dock = DockStyle.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(232, 237, 242);
            dgv.Location = new Point(2, 2);
            dgv.Margin = new Padding(2);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 26;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(1220, 248);
            dgv.TabIndex = 0;
            // 
            // colTag
            // 
            colTag.HeaderText = "TAG";
            colTag.MinimumWidth = 6;
            colTag.Name = "colTag";
            colTag.ReadOnly = true;
            colTag.Width = 180;
            // 
            // colSet
            // 
            colSet.HeaderText = "集合";
            colSet.MinimumWidth = 6;
            colSet.Name = "colSet";
            colSet.ReadOnly = true;
            colSet.Width = 90;
            // 
            // colDesc
            // 
            colDesc.HeaderText = "数据内容";
            colDesc.MinimumWidth = 6;
            colDesc.Name = "colDesc";
            colDesc.ReadOnly = true;
            colDesc.Width = 130;
            // 
            // colAddr
            // 
            colAddr.HeaderText = "寄存器地址";
            colAddr.MinimumWidth = 6;
            colAddr.Name = "colAddr";
            colAddr.ReadOnly = true;
            colAddr.Width = 125;
            // 
            // colLen
            // 
            colLen.HeaderText = "长度";
            colLen.MinimumWidth = 6;
            colLen.Name = "colLen";
            colLen.ReadOnly = true;
            colLen.Width = 60;
            // 
            // colType
            // 
            colType.HeaderText = "类型";
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            colType.ReadOnly = true;
            colType.Width = 90;
            // 
            // colRw
            // 
            colRw.HeaderText = "RW";
            colRw.MinimumWidth = 6;
            colRw.Name = "colRw";
            colRw.ReadOnly = true;
            colRw.Width = 60;
            // 
            // colUnit
            // 
            colUnit.HeaderText = "单位";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            colUnit.Width = 60;
            // 
            // colValue
            // 
            colValue.HeaderText = "解析值";
            colValue.MinimumWidth = 6;
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            colValue.Width = 110;
            // 
            // colRaw
            // 
            colRaw.HeaderText = "原始值(HEX)";
            colRaw.MinimumWidth = 6;
            colRaw.Name = "colRaw";
            colRaw.ReadOnly = true;
            colRaw.Width = 180;
            // 
            // colResult
            // 
            colResult.HeaderText = "结果";
            colResult.MinimumWidth = 6;
            colResult.Name = "colResult";
            colResult.ReadOnly = true;
            colResult.Width = 70;
            // 
            // colDetail
            // 
            colDetail.HeaderText = "详情";
            colDetail.MinimumWidth = 6;
            colDetail.Name = "colDetail";
            colDetail.ReadOnly = true;
            colDetail.Width = 120;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(246, 247, 249);
            tabPage2.Controls.Add(perfLayout);
            tabPage2.Location = new Point(4, 38);
            tabPage2.Margin = new Padding(2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(2);
            tabPage2.Size = new Size(1418, 297);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "测试2: 读写性能";
            // 
            // perfLayout
            // 
            perfLayout.BackColor = Color.FromArgb(246, 247, 249);
            perfLayout.ColumnCount = 1;
            perfLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            perfLayout.Controls.Add(pnlCards, 0, 0);
            perfLayout.Controls.Add(pnlPerfBar, 0, 1);
            perfLayout.Controls.Add(dgv2, 0, 2);
            perfLayout.Dock = DockStyle.Fill;
            perfLayout.Location = new Point(2, 2);
            perfLayout.Margin = new Padding(0);
            perfLayout.Name = "perfLayout";
            perfLayout.RowCount = 3;
            perfLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 149F));
            perfLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            perfLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            perfLayout.Size = new Size(1414, 293);
            perfLayout.TabIndex = 0;
            // 
            // pnlCards
            // 
            pnlCards.BackColor = Color.FromArgb(246, 247, 249);
            pnlCards.Controls.Add(perfTlp);
            pnlCards.Dock = DockStyle.Fill;
            pnlCards.Location = new Point(0, 0);
            pnlCards.Margin = new Padding(0);
            pnlCards.Name = "pnlCards";
            pnlCards.Size = new Size(1414, 149);
            pnlCards.TabIndex = 2;
            // 
            // perfTlp
            // 
            perfTlp.BackColor = Color.Transparent;
            perfTlp.ColumnCount = 6;
            perfTlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            perfTlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            perfTlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            perfTlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            perfTlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            perfTlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            perfTlp.Controls.Add(pnlPerfCard1, 0, 0);
            perfTlp.Controls.Add(pnlPerfCard2, 1, 0);
            perfTlp.Controls.Add(pnlPerfCard3, 2, 0);
            perfTlp.Controls.Add(pnlPerfCard4, 3, 0);
            perfTlp.Controls.Add(pnlPerfCard5, 4, 0);
            perfTlp.Controls.Add(pnlPerfCard6, 5, 0);
            perfTlp.Controls.Add(pnlPerfCard7, 0, 1);
            perfTlp.Controls.Add(pnlPerfCard8, 1, 1);
            perfTlp.Controls.Add(pnlPerfCard9, 2, 1);
            perfTlp.Controls.Add(pnlPerfCard10, 3, 1);
            perfTlp.Controls.Add(pnlPerfCard11, 4, 1);
            perfTlp.Controls.Add(pnlPerfCard12, 5, 1);
            perfTlp.Dock = DockStyle.Fill;
            perfTlp.Location = new Point(0, 0);
            perfTlp.Margin = new Padding(0);
            perfTlp.Name = "perfTlp";
            perfTlp.Padding = new Padding(2);
            perfTlp.RowCount = 2;
            perfTlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            perfTlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            perfTlp.Size = new Size(1414, 149);
            perfTlp.TabIndex = 0;
            // 
            // pnlPerfCard1
            // 
            pnlPerfCard1.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard1.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard1.Controls.Add(lblPerfVal1);
            pnlPerfCard1.Controls.Add(lblPerfUnit1);
            pnlPerfCard1.Controls.Add(lblPerfHead1);
            pnlPerfCard1.Dock = DockStyle.Fill;
            pnlPerfCard1.Location = new Point(5, 5);
            pnlPerfCard1.Name = "pnlPerfCard1";
            pnlPerfCard1.Size = new Size(229, 66);
            pnlPerfCard1.TabIndex = 0;
            // 
            // lblPerfVal1
            // 
            lblPerfVal1.Dock = DockStyle.Fill;
            lblPerfVal1.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal1.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal1.Location = new Point(0, 22);
            lblPerfVal1.Name = "lblPerfVal1";
            lblPerfVal1.Size = new Size(227, 24);
            lblPerfVal1.TabIndex = 0;
            lblPerfVal1.Text = "—";
            lblPerfVal1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit1
            // 
            lblPerfUnit1.Dock = DockStyle.Bottom;
            lblPerfUnit1.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit1.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit1.Location = new Point(0, 46);
            lblPerfUnit1.Name = "lblPerfUnit1";
            lblPerfUnit1.Size = new Size(227, 18);
            lblPerfUnit1.TabIndex = 1;
            lblPerfUnit1.Text = "轮";
            lblPerfUnit1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead1
            // 
            lblPerfHead1.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead1.Dock = DockStyle.Top;
            lblPerfHead1.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead1.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead1.Location = new Point(0, 0);
            lblPerfHead1.Name = "lblPerfHead1";
            lblPerfHead1.Size = new Size(227, 22);
            lblPerfHead1.TabIndex = 2;
            lblPerfHead1.Text = "读写轮次";
            lblPerfHead1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard2
            // 
            pnlPerfCard2.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard2.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard2.Controls.Add(lblPerfVal2);
            pnlPerfCard2.Controls.Add(lblPerfUnit2);
            pnlPerfCard2.Controls.Add(lblPerfHead2);
            pnlPerfCard2.Dock = DockStyle.Fill;
            pnlPerfCard2.Location = new Point(240, 5);
            pnlPerfCard2.Name = "pnlPerfCard2";
            pnlPerfCard2.Size = new Size(229, 66);
            pnlPerfCard2.TabIndex = 1;
            // 
            // lblPerfVal2
            // 
            lblPerfVal2.Dock = DockStyle.Fill;
            lblPerfVal2.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal2.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal2.Location = new Point(0, 22);
            lblPerfVal2.Name = "lblPerfVal2";
            lblPerfVal2.Size = new Size(227, 24);
            lblPerfVal2.TabIndex = 0;
            lblPerfVal2.Text = "—";
            lblPerfVal2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit2
            // 
            lblPerfUnit2.Dock = DockStyle.Bottom;
            lblPerfUnit2.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit2.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit2.Location = new Point(0, 46);
            lblPerfUnit2.Name = "lblPerfUnit2";
            lblPerfUnit2.Size = new Size(227, 18);
            lblPerfUnit2.TabIndex = 1;
            lblPerfUnit2.Text = "次";
            lblPerfUnit2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead2
            // 
            lblPerfHead2.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead2.Dock = DockStyle.Top;
            lblPerfHead2.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead2.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead2.Location = new Point(0, 0);
            lblPerfHead2.Name = "lblPerfHead2";
            lblPerfHead2.Size = new Size(227, 22);
            lblPerfHead2.TabIndex = 2;
            lblPerfHead2.Text = "已读写寄存器";
            lblPerfHead2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard3
            // 
            pnlPerfCard3.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard3.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard3.Controls.Add(lblPerfVal3);
            pnlPerfCard3.Controls.Add(lblPerfUnit3);
            pnlPerfCard3.Controls.Add(lblPerfHead3);
            pnlPerfCard3.Dock = DockStyle.Fill;
            pnlPerfCard3.Location = new Point(475, 5);
            pnlPerfCard3.Name = "pnlPerfCard3";
            pnlPerfCard3.Size = new Size(229, 66);
            pnlPerfCard3.TabIndex = 2;
            // 
            // lblPerfVal3
            // 
            lblPerfVal3.Dock = DockStyle.Fill;
            lblPerfVal3.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal3.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal3.Location = new Point(0, 22);
            lblPerfVal3.Name = "lblPerfVal3";
            lblPerfVal3.Size = new Size(227, 24);
            lblPerfVal3.TabIndex = 0;
            lblPerfVal3.Text = "—";
            lblPerfVal3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit3
            // 
            lblPerfUnit3.Dock = DockStyle.Bottom;
            lblPerfUnit3.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit3.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit3.Location = new Point(0, 46);
            lblPerfUnit3.Name = "lblPerfUnit3";
            lblPerfUnit3.Size = new Size(227, 18);
            lblPerfUnit3.TabIndex = 1;
            lblPerfUnit3.Text = "次";
            lblPerfUnit3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead3
            // 
            lblPerfHead3.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead3.Dock = DockStyle.Top;
            lblPerfHead3.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead3.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead3.Location = new Point(0, 0);
            lblPerfHead3.Name = "lblPerfHead3";
            lblPerfHead3.Size = new Size(227, 22);
            lblPerfHead3.TabIndex = 2;
            lblPerfHead3.Text = "成功次数";
            lblPerfHead3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard4
            // 
            pnlPerfCard4.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard4.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard4.Controls.Add(lblPerfVal4);
            pnlPerfCard4.Controls.Add(lblPerfUnit4);
            pnlPerfCard4.Controls.Add(lblPerfHead4);
            pnlPerfCard4.Dock = DockStyle.Fill;
            pnlPerfCard4.Location = new Point(710, 5);
            pnlPerfCard4.Name = "pnlPerfCard4";
            pnlPerfCard4.Size = new Size(229, 66);
            pnlPerfCard4.TabIndex = 3;
            // 
            // lblPerfVal4
            // 
            lblPerfVal4.Dock = DockStyle.Fill;
            lblPerfVal4.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal4.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal4.Location = new Point(0, 22);
            lblPerfVal4.Name = "lblPerfVal4";
            lblPerfVal4.Size = new Size(227, 24);
            lblPerfVal4.TabIndex = 0;
            lblPerfVal4.Text = "—";
            lblPerfVal4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit4
            // 
            lblPerfUnit4.Dock = DockStyle.Bottom;
            lblPerfUnit4.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit4.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit4.Location = new Point(0, 46);
            lblPerfUnit4.Name = "lblPerfUnit4";
            lblPerfUnit4.Size = new Size(227, 18);
            lblPerfUnit4.TabIndex = 1;
            lblPerfUnit4.Text = "次";
            lblPerfUnit4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead4
            // 
            lblPerfHead4.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead4.Dock = DockStyle.Top;
            lblPerfHead4.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead4.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead4.Location = new Point(0, 0);
            lblPerfHead4.Name = "lblPerfHead4";
            lblPerfHead4.Size = new Size(227, 22);
            lblPerfHead4.TabIndex = 2;
            lblPerfHead4.Text = "失败次数";
            lblPerfHead4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard5
            // 
            pnlPerfCard5.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard5.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard5.Controls.Add(lblPerfVal5);
            pnlPerfCard5.Controls.Add(lblPerfUnit5);
            pnlPerfCard5.Controls.Add(lblPerfHead5);
            pnlPerfCard5.Dock = DockStyle.Fill;
            pnlPerfCard5.Location = new Point(945, 5);
            pnlPerfCard5.Name = "pnlPerfCard5";
            pnlPerfCard5.Size = new Size(229, 66);
            pnlPerfCard5.TabIndex = 4;
            // 
            // lblPerfVal5
            // 
            lblPerfVal5.Dock = DockStyle.Fill;
            lblPerfVal5.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal5.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal5.Location = new Point(0, 22);
            lblPerfVal5.Name = "lblPerfVal5";
            lblPerfVal5.Size = new Size(227, 24);
            lblPerfVal5.TabIndex = 0;
            lblPerfVal5.Text = "—";
            lblPerfVal5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit5
            // 
            lblPerfUnit5.Dock = DockStyle.Bottom;
            lblPerfUnit5.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit5.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit5.Location = new Point(0, 46);
            lblPerfUnit5.Name = "lblPerfUnit5";
            lblPerfUnit5.Size = new Size(227, 18);
            lblPerfUnit5.TabIndex = 1;
            lblPerfUnit5.Text = "次";
            lblPerfUnit5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead5
            // 
            lblPerfHead5.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead5.Dock = DockStyle.Top;
            lblPerfHead5.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead5.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead5.Location = new Point(0, 0);
            lblPerfHead5.Name = "lblPerfHead5";
            lblPerfHead5.Size = new Size(227, 22);
            lblPerfHead5.TabIndex = 2;
            lblPerfHead5.Text = "超时次数";
            lblPerfHead5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard6
            // 
            pnlPerfCard6.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard6.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard6.Controls.Add(lblPerfVal6);
            pnlPerfCard6.Controls.Add(lblPerfUnit6);
            pnlPerfCard6.Controls.Add(lblPerfHead6);
            pnlPerfCard6.Dock = DockStyle.Fill;
            pnlPerfCard6.Location = new Point(1180, 5);
            pnlPerfCard6.Name = "pnlPerfCard6";
            pnlPerfCard6.Size = new Size(229, 66);
            pnlPerfCard6.TabIndex = 5;
            // 
            // lblPerfVal6
            // 
            lblPerfVal6.Dock = DockStyle.Fill;
            lblPerfVal6.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal6.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal6.Location = new Point(0, 22);
            lblPerfVal6.Name = "lblPerfVal6";
            lblPerfVal6.Size = new Size(227, 24);
            lblPerfVal6.TabIndex = 0;
            lblPerfVal6.Text = "—";
            lblPerfVal6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit6
            // 
            lblPerfUnit6.Dock = DockStyle.Bottom;
            lblPerfUnit6.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit6.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit6.Location = new Point(0, 46);
            lblPerfUnit6.Name = "lblPerfUnit6";
            lblPerfUnit6.Size = new Size(227, 18);
            lblPerfUnit6.TabIndex = 1;
            lblPerfUnit6.Text = "%";
            lblPerfUnit6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead6
            // 
            lblPerfHead6.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead6.Dock = DockStyle.Top;
            lblPerfHead6.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead6.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead6.Location = new Point(0, 0);
            lblPerfHead6.Name = "lblPerfHead6";
            lblPerfHead6.Size = new Size(227, 22);
            lblPerfHead6.TabIndex = 2;
            lblPerfHead6.Text = "成功率";
            lblPerfHead6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard7
            // 
            pnlPerfCard7.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard7.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard7.Controls.Add(lblPerfVal7);
            pnlPerfCard7.Controls.Add(lblPerfUnit7);
            pnlPerfCard7.Controls.Add(lblPerfHead7);
            pnlPerfCard7.Dock = DockStyle.Fill;
            pnlPerfCard7.Location = new Point(5, 77);
            pnlPerfCard7.Name = "pnlPerfCard7";
            pnlPerfCard7.Size = new Size(229, 67);
            pnlPerfCard7.TabIndex = 6;
            // 
            // lblPerfVal7
            // 
            lblPerfVal7.Dock = DockStyle.Fill;
            lblPerfVal7.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal7.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal7.Location = new Point(0, 22);
            lblPerfVal7.Name = "lblPerfVal7";
            lblPerfVal7.Size = new Size(227, 25);
            lblPerfVal7.TabIndex = 0;
            lblPerfVal7.Text = "—";
            lblPerfVal7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit7
            // 
            lblPerfUnit7.Dock = DockStyle.Bottom;
            lblPerfUnit7.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit7.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit7.Location = new Point(0, 47);
            lblPerfUnit7.Name = "lblPerfUnit7";
            lblPerfUnit7.Size = new Size(227, 18);
            lblPerfUnit7.TabIndex = 1;
            lblPerfUnit7.Text = "ms";
            lblPerfUnit7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead7
            // 
            lblPerfHead7.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead7.Dock = DockStyle.Top;
            lblPerfHead7.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead7.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead7.Location = new Point(0, 0);
            lblPerfHead7.Name = "lblPerfHead7";
            lblPerfHead7.Size = new Size(227, 22);
            lblPerfHead7.TabIndex = 2;
            lblPerfHead7.Text = "平均读写周期";
            lblPerfHead7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard8
            // 
            pnlPerfCard8.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard8.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard8.Controls.Add(lblPerfVal8);
            pnlPerfCard8.Controls.Add(lblPerfUnit8);
            pnlPerfCard8.Controls.Add(lblPerfHead8);
            pnlPerfCard8.Dock = DockStyle.Fill;
            pnlPerfCard8.Location = new Point(240, 77);
            pnlPerfCard8.Name = "pnlPerfCard8";
            pnlPerfCard8.Size = new Size(229, 67);
            pnlPerfCard8.TabIndex = 7;
            // 
            // lblPerfVal8
            // 
            lblPerfVal8.Dock = DockStyle.Fill;
            lblPerfVal8.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal8.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal8.Location = new Point(0, 22);
            lblPerfVal8.Name = "lblPerfVal8";
            lblPerfVal8.Size = new Size(227, 25);
            lblPerfVal8.TabIndex = 0;
            lblPerfVal8.Text = "—";
            lblPerfVal8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit8
            // 
            lblPerfUnit8.Dock = DockStyle.Bottom;
            lblPerfUnit8.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit8.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit8.Location = new Point(0, 47);
            lblPerfUnit8.Name = "lblPerfUnit8";
            lblPerfUnit8.Size = new Size(227, 18);
            lblPerfUnit8.TabIndex = 1;
            lblPerfUnit8.Text = "时:分:秒";
            lblPerfUnit8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead8
            // 
            lblPerfHead8.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead8.Dock = DockStyle.Top;
            lblPerfHead8.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead8.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead8.Location = new Point(0, 0);
            lblPerfHead8.Name = "lblPerfHead8";
            lblPerfHead8.Size = new Size(227, 22);
            lblPerfHead8.TabIndex = 2;
            lblPerfHead8.Text = "用时";
            lblPerfHead8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard9
            // 
            pnlPerfCard9.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard9.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard9.Controls.Add(lblPerfVal9);
            pnlPerfCard9.Controls.Add(lblPerfUnit9);
            pnlPerfCard9.Controls.Add(lblPerfHead9);
            pnlPerfCard9.Dock = DockStyle.Fill;
            pnlPerfCard9.Location = new Point(475, 77);
            pnlPerfCard9.Name = "pnlPerfCard9";
            pnlPerfCard9.Size = new Size(229, 67);
            pnlPerfCard9.TabIndex = 8;
            // 
            // lblPerfVal9
            // 
            lblPerfVal9.Dock = DockStyle.Fill;
            lblPerfVal9.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal9.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal9.Location = new Point(0, 22);
            lblPerfVal9.Name = "lblPerfVal9";
            lblPerfVal9.Size = new Size(227, 25);
            lblPerfVal9.TabIndex = 0;
            lblPerfVal9.Text = "—";
            lblPerfVal9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit9
            // 
            lblPerfUnit9.Dock = DockStyle.Bottom;
            lblPerfUnit9.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit9.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit9.Location = new Point(0, 47);
            lblPerfUnit9.Name = "lblPerfUnit9";
            lblPerfUnit9.Size = new Size(227, 18);
            lblPerfUnit9.TabIndex = 1;
            lblPerfUnit9.Text = "时:分:秒";
            lblPerfUnit9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead9
            // 
            lblPerfHead9.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead9.Dock = DockStyle.Top;
            lblPerfHead9.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead9.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead9.Location = new Point(0, 0);
            lblPerfHead9.Name = "lblPerfHead9";
            lblPerfHead9.Size = new Size(227, 22);
            lblPerfHead9.TabIndex = 2;
            lblPerfHead9.Text = "剩余时间";
            lblPerfHead9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard10
            // 
            pnlPerfCard10.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard10.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard10.Controls.Add(lblPerfVal10);
            pnlPerfCard10.Controls.Add(lblPerfUnit10);
            pnlPerfCard10.Controls.Add(lblPerfHead10);
            pnlPerfCard10.Dock = DockStyle.Fill;
            pnlPerfCard10.Location = new Point(710, 77);
            pnlPerfCard10.Name = "pnlPerfCard10";
            pnlPerfCard10.Size = new Size(229, 67);
            pnlPerfCard10.TabIndex = 9;
            // 
            // lblPerfVal10
            // 
            lblPerfVal10.Dock = DockStyle.Fill;
            lblPerfVal10.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal10.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal10.Location = new Point(0, 22);
            lblPerfVal10.Name = "lblPerfVal10";
            lblPerfVal10.Size = new Size(227, 25);
            lblPerfVal10.TabIndex = 0;
            lblPerfVal10.Text = "—";
            lblPerfVal10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit10
            // 
            lblPerfUnit10.Dock = DockStyle.Bottom;
            lblPerfUnit10.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit10.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit10.Location = new Point(0, 47);
            lblPerfUnit10.Name = "lblPerfUnit10";
            lblPerfUnit10.Size = new Size(227, 18);
            lblPerfUnit10.TabIndex = 1;
            lblPerfUnit10.Text = "ms";
            lblPerfUnit10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead10
            // 
            lblPerfHead10.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead10.Dock = DockStyle.Top;
            lblPerfHead10.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead10.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead10.Location = new Point(0, 0);
            lblPerfHead10.Name = "lblPerfHead10";
            lblPerfHead10.Size = new Size(227, 22);
            lblPerfHead10.TabIndex = 2;
            lblPerfHead10.Text = "成功读写时延平均值";
            lblPerfHead10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard11
            // 
            pnlPerfCard11.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard11.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard11.Controls.Add(lblPerfVal11);
            pnlPerfCard11.Controls.Add(lblPerfUnit11);
            pnlPerfCard11.Controls.Add(lblPerfHead11);
            pnlPerfCard11.Dock = DockStyle.Fill;
            pnlPerfCard11.Location = new Point(945, 77);
            pnlPerfCard11.Name = "pnlPerfCard11";
            pnlPerfCard11.Size = new Size(229, 67);
            pnlPerfCard11.TabIndex = 10;
            // 
            // lblPerfVal11
            // 
            lblPerfVal11.Dock = DockStyle.Fill;
            lblPerfVal11.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblPerfVal11.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal11.Location = new Point(0, 22);
            lblPerfVal11.Name = "lblPerfVal11";
            lblPerfVal11.Size = new Size(227, 25);
            lblPerfVal11.TabIndex = 0;
            lblPerfVal11.Text = "—";
            lblPerfVal11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit11
            // 
            lblPerfUnit11.Dock = DockStyle.Bottom;
            lblPerfUnit11.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit11.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit11.Location = new Point(0, 47);
            lblPerfUnit11.Name = "lblPerfUnit11";
            lblPerfUnit11.Size = new Size(227, 18);
            lblPerfUnit11.TabIndex = 1;
            lblPerfUnit11.Text = "ms";
            lblPerfUnit11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead11
            // 
            lblPerfHead11.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead11.Dock = DockStyle.Top;
            lblPerfHead11.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead11.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead11.Location = new Point(0, 0);
            lblPerfHead11.Name = "lblPerfHead11";
            lblPerfHead11.Size = new Size(227, 22);
            lblPerfHead11.TabIndex = 2;
            lblPerfHead11.Text = "成功读写时延标准差";
            lblPerfHead11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfCard12
            // 
            pnlPerfCard12.BackColor = Color.FromArgb(255, 255, 255);
            pnlPerfCard12.BorderStyle = BorderStyle.FixedSingle;
            pnlPerfCard12.Controls.Add(lblPerfVal12);
            pnlPerfCard12.Controls.Add(lblPerfUnit12);
            pnlPerfCard12.Controls.Add(lblPerfHead12);
            pnlPerfCard12.Dock = DockStyle.Fill;
            pnlPerfCard12.Location = new Point(1180, 77);
            pnlPerfCard12.Name = "pnlPerfCard12";
            pnlPerfCard12.Size = new Size(229, 67);
            pnlPerfCard12.TabIndex = 11;
            // 
            // lblPerfVal12
            // 
            lblPerfVal12.Dock = DockStyle.Fill;
            lblPerfVal12.Font = new Font("Microsoft YaHei UI", 12.5F, FontStyle.Bold);
            lblPerfVal12.ForeColor = Color.FromArgb(33, 37, 41);
            lblPerfVal12.Location = new Point(0, 22);
            lblPerfVal12.Name = "lblPerfVal12";
            lblPerfVal12.Size = new Size(227, 25);
            lblPerfVal12.TabIndex = 0;
            lblPerfVal12.Text = "—";
            lblPerfVal12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfUnit12
            // 
            lblPerfUnit12.Dock = DockStyle.Bottom;
            lblPerfUnit12.Font = new Font("Microsoft YaHei UI", 8F);
            lblPerfUnit12.ForeColor = Color.FromArgb(140, 146, 152);
            lblPerfUnit12.Location = new Point(0, 47);
            lblPerfUnit12.Name = "lblPerfUnit12";
            lblPerfUnit12.Size = new Size(227, 18);
            lblPerfUnit12.TabIndex = 1;
            lblPerfUnit12.Text = "ms";
            lblPerfUnit12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPerfHead12
            // 
            lblPerfHead12.BackColor = Color.FromArgb(76, 175, 80);
            lblPerfHead12.Dock = DockStyle.Top;
            lblPerfHead12.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHead12.ForeColor = Color.FromArgb(255, 255, 255);
            lblPerfHead12.Location = new Point(0, 0);
            lblPerfHead12.Name = "lblPerfHead12";
            lblPerfHead12.Size = new Size(227, 22);
            lblPerfHead12.TabIndex = 2;
            lblPerfHead12.Text = "时延最大 / 最小";
            lblPerfHead12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPerfBar
            // 
            pnlPerfBar.BackColor = Color.FromArgb(246, 247, 249);
            pnlPerfBar.Controls.Add(lblPerfHint);
            pnlPerfBar.Controls.Add(chkAutoOpenReport);
            pnlPerfBar.Controls.Add(btnReport);
            pnlPerfBar.Dock = DockStyle.Fill;
            pnlPerfBar.Location = new Point(0, 149);
            pnlPerfBar.Margin = new Padding(0);
            pnlPerfBar.Name = "pnlPerfBar";
            pnlPerfBar.Size = new Size(1414, 30);
            pnlPerfBar.TabIndex = 1;
            // 
            // lblPerfHint
            // 
            lblPerfHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPerfHint.AutoEllipsis = true;
            lblPerfHint.Font = new Font("Microsoft YaHei UI", 9F);
            lblPerfHint.ForeColor = Color.FromArgb(120, 126, 132);
            lblPerfHint.Location = new Point(6, 6);
            lblPerfHint.Name = "lblPerfHint";
            lblPerfHint.Size = new Size(1106, 20);
            lblPerfHint.TabIndex = 0;
            lblPerfHint.Text = "明细仅保留最近 400 条；完整记录见报告与 CSV。";
            // 
            // chkAutoOpenReport
            // 
            chkAutoOpenReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkAutoOpenReport.Checked = true;
            chkAutoOpenReport.CheckState = CheckState.Checked;
            chkAutoOpenReport.Cursor = Cursors.Hand;
            chkAutoOpenReport.ForeColor = Color.FromArgb(95, 101, 107);
            chkAutoOpenReport.Location = new Point(1122, 3);
            chkAutoOpenReport.Name = "chkAutoOpenReport";
            chkAutoOpenReport.Size = new Size(152, 24);
            chkAutoOpenReport.TabIndex = 1;
            chkAutoOpenReport.Text = "完成后自动打开";
            // 
            // btnReport
            // 
            btnReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReport.BackColor = Color.FromArgb(255, 255, 255);
            btnReport.Cursor = Cursors.Hand;
            btnReport.Enabled = false;
            btnReport.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 215);
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.ForeColor = Color.FromArgb(40, 45, 50);
            btnReport.Location = new Point(1284, 2);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(124, 28);
            btnReport.TabIndex = 2;
            btnReport.Text = "查看测试报告";
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += BtnReport_Click;
            // 
            // dgv2
            // 
            dgv2.AllowUserToAddRows = false;
            dgv2.AllowUserToDeleteRows = false;
            dgv2.AllowUserToResizeRows = false;
            dgv2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgv2.BackgroundColor = Color.White;
            dgv2.BorderStyle = BorderStyle.None;
            dgv2.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv2.ColumnHeadersHeight = 34;
            dgv2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv2.Columns.AddRange(new DataGridViewColumn[] { colPerf1, colPerf2, colPerf3, colPerf4, colPerf5, colPerf6, colPerf7, colPerf8, colPerf9, colPerf10 });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Microsoft YaHei UI", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgv2.DefaultCellStyle = dataGridViewCellStyle4;
            dgv2.Dock = DockStyle.Fill;
            dgv2.EnableHeadersVisualStyles = false;
            dgv2.GridColor = Color.FromArgb(232, 237, 242);
            dgv2.Location = new Point(0, 179);
            dgv2.Margin = new Padding(0);
            dgv2.MultiSelect = false;
            dgv2.Name = "dgv2";
            dgv2.ReadOnly = true;
            dgv2.RowHeadersVisible = false;
            dgv2.RowHeadersWidth = 51;
            dgv2.RowTemplate.Height = 26;
            dgv2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv2.Size = new Size(1414, 114);
            dgv2.TabIndex = 0;
            // 
            // colPerf1
            // 
            colPerf1.HeaderText = "轮次";
            colPerf1.MinimumWidth = 6;
            colPerf1.Name = "colPerf1";
            colPerf1.ReadOnly = true;
            colPerf1.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf1.Width = 56;
            // 
            // colPerf2
            // 
            colPerf2.HeaderText = "TAG";
            colPerf2.MinimumWidth = 6;
            colPerf2.Name = "colPerf2";
            colPerf2.ReadOnly = true;
            colPerf2.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf2.Width = 210;
            // 
            // colPerf3
            // 
            colPerf3.HeaderText = "数据内容";
            colPerf3.MinimumWidth = 6;
            colPerf3.Name = "colPerf3";
            colPerf3.ReadOnly = true;
            colPerf3.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf3.Width = 118;
            // 
            // colPerf4
            // 
            colPerf4.HeaderText = "单位";
            colPerf4.MinimumWidth = 6;
            colPerf4.Name = "colPerf4";
            colPerf4.ReadOnly = true;
            colPerf4.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf4.Width = 72;
            // 
            // colPerf5
            // 
            colPerf5.HeaderText = "解析值";
            colPerf5.MinimumWidth = 6;
            colPerf5.Name = "colPerf5";
            colPerf5.ReadOnly = true;
            colPerf5.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf5.Width = 96;
            // 
            // colPerf6
            // 
            colPerf6.HeaderText = "原始值(HEX)";
            colPerf6.MinimumWidth = 6;
            colPerf6.Name = "colPerf6";
            colPerf6.ReadOnly = true;
            colPerf6.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf6.Width = 168;
            // 
            // colPerf7
            // 
            colPerf7.HeaderText = "操作";
            colPerf7.MinimumWidth = 6;
            colPerf7.Name = "colPerf7";
            colPerf7.ReadOnly = true;
            colPerf7.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf7.Width = 60;
            // 
            // colPerf8
            // 
            colPerf8.HeaderText = "时延(ms)";
            colPerf8.MinimumWidth = 6;
            colPerf8.Name = "colPerf8";
            colPerf8.ReadOnly = true;
            colPerf8.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf8.Width = 104;
            // 
            // colPerf9
            // 
            colPerf9.HeaderText = "状态";
            colPerf9.MinimumWidth = 6;
            colPerf9.Name = "colPerf9";
            colPerf9.ReadOnly = true;
            colPerf9.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPerf9.Width = 96;
            // 
            // colPerf10
            // 
            colPerf10.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPerf10.HeaderText = "详情";
            colPerf10.MinimumWidth = 6;
            colPerf10.Name = "colPerf10";
            colPerf10.ReadOnly = true;
            colPerf10.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.White;
            tabPage3.Controls.Add(t3Layout);
            tabPage3.Location = new Point(4, 38);
            tabPage3.Margin = new Padding(2);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(2);
            tabPage3.Size = new Size(1418, 297);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "测试3: 物理性能";
            // 
            // t3Layout
            // 
            t3Layout.BackColor = Color.FromArgb(246, 247, 249);
            t3Layout.ColumnCount = 1;
            t3Layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            t3Layout.Controls.Add(pnlT3Cards, 0, 0);
            t3Layout.Controls.Add(lblT3Hint, 0, 1);
            t3Layout.Controls.Add(dgv3, 0, 2);
            t3Layout.Dock = DockStyle.Fill;
            t3Layout.Location = new Point(2, 2);
            t3Layout.Margin = new Padding(0);
            t3Layout.Name = "t3Layout";
            t3Layout.RowCount = 3;
            t3Layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 149F));
            t3Layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            t3Layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            t3Layout.Size = new Size(1414, 293);
            t3Layout.TabIndex = 0;
            // 
            // pnlT3Cards
            // 
            pnlT3Cards.BackColor = Color.FromArgb(246, 247, 249);
            pnlT3Cards.Controls.Add(t3Tlp);
            pnlT3Cards.Dock = DockStyle.Fill;
            pnlT3Cards.Location = new Point(0, 0);
            pnlT3Cards.Margin = new Padding(0);
            pnlT3Cards.Name = "pnlT3Cards";
            pnlT3Cards.Size = new Size(1414, 149);
            pnlT3Cards.TabIndex = 2;
            // 
            // t3Tlp
            // 
            t3Tlp.BackColor = Color.Transparent;
            t3Tlp.ColumnCount = 4;
            t3Tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            t3Tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            t3Tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            t3Tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            t3Tlp.Controls.Add(pnlT3Card1, 0, 0);
            t3Tlp.Controls.Add(pnlT3Card2, 1, 0);
            t3Tlp.Controls.Add(pnlT3Card3, 2, 0);
            t3Tlp.Controls.Add(pnlT3Card4, 3, 0);
            t3Tlp.Controls.Add(pnlT3Card5, 0, 1);
            t3Tlp.Controls.Add(pnlT3Card6, 1, 1);
            t3Tlp.Controls.Add(pnlT3Card7, 2, 1);
            t3Tlp.Controls.Add(pnlT3Card8, 3, 1);
            t3Tlp.Dock = DockStyle.Fill;
            t3Tlp.Location = new Point(0, 0);
            t3Tlp.Margin = new Padding(0);
            t3Tlp.Name = "t3Tlp";
            t3Tlp.Padding = new Padding(2);
            t3Tlp.RowCount = 2;
            t3Tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            t3Tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            t3Tlp.Size = new Size(1414, 149);
            t3Tlp.TabIndex = 0;
            // 
            // pnlT3Card1
            // 
            pnlT3Card1.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card1.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card1.Controls.Add(lblT3Val1);
            pnlT3Card1.Controls.Add(lblT3Unit1);
            pnlT3Card1.Controls.Add(lblT3Head1);
            pnlT3Card1.Dock = DockStyle.Fill;
            pnlT3Card1.Location = new Point(5, 5);
            pnlT3Card1.Name = "pnlT3Card1";
            pnlT3Card1.Size = new Size(346, 66);
            pnlT3Card1.TabIndex = 0;
            // 
            // lblT3Val1
            // 
            lblT3Val1.Dock = DockStyle.Fill;
            lblT3Val1.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val1.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val1.Location = new Point(0, 22);
            lblT3Val1.Name = "lblT3Val1";
            lblT3Val1.Size = new Size(344, 24);
            lblT3Val1.TabIndex = 0;
            lblT3Val1.Text = "—";
            lblT3Val1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit1
            // 
            lblT3Unit1.Dock = DockStyle.Bottom;
            lblT3Unit1.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit1.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit1.Location = new Point(0, 46);
            lblT3Unit1.Name = "lblT3Unit1";
            lblT3Unit1.Size = new Size(344, 18);
            lblT3Unit1.TabIndex = 1;
            lblT3Unit1.Text = "mV";
            lblT3Unit1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head1
            // 
            lblT3Head1.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head1.Dock = DockStyle.Top;
            lblT3Head1.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head1.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head1.Location = new Point(0, 0);
            lblT3Head1.Name = "lblT3Head1";
            lblT3Head1.Size = new Size(344, 22);
            lblT3Head1.TabIndex = 2;
            lblT3Head1.Text = "输出电压";
            lblT3Head1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card2
            // 
            pnlT3Card2.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card2.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card2.Controls.Add(lblT3Val2);
            pnlT3Card2.Controls.Add(lblT3Unit2);
            pnlT3Card2.Controls.Add(lblT3Head2);
            pnlT3Card2.Dock = DockStyle.Fill;
            pnlT3Card2.Location = new Point(357, 5);
            pnlT3Card2.Name = "pnlT3Card2";
            pnlT3Card2.Size = new Size(346, 66);
            pnlT3Card2.TabIndex = 1;
            // 
            // lblT3Val2
            // 
            lblT3Val2.Dock = DockStyle.Fill;
            lblT3Val2.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val2.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val2.Location = new Point(0, 22);
            lblT3Val2.Name = "lblT3Val2";
            lblT3Val2.Size = new Size(344, 24);
            lblT3Val2.TabIndex = 0;
            lblT3Val2.Text = "—";
            lblT3Val2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit2
            // 
            lblT3Unit2.Dock = DockStyle.Bottom;
            lblT3Unit2.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit2.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit2.Location = new Point(0, 46);
            lblT3Unit2.Name = "lblT3Unit2";
            lblT3Unit2.Size = new Size(344, 18);
            lblT3Unit2.TabIndex = 1;
            lblT3Unit2.Text = "mA";
            lblT3Unit2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head2
            // 
            lblT3Head2.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head2.Dock = DockStyle.Top;
            lblT3Head2.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head2.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head2.Location = new Point(0, 0);
            lblT3Head2.Name = "lblT3Head2";
            lblT3Head2.Size = new Size(344, 22);
            lblT3Head2.TabIndex = 2;
            lblT3Head2.Text = "负载电流";
            lblT3Head2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card3
            // 
            pnlT3Card3.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card3.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card3.Controls.Add(lblT3Val3);
            pnlT3Card3.Controls.Add(lblT3Unit3);
            pnlT3Card3.Controls.Add(lblT3Head3);
            pnlT3Card3.Dock = DockStyle.Fill;
            pnlT3Card3.Location = new Point(709, 5);
            pnlT3Card3.Name = "pnlT3Card3";
            pnlT3Card3.Size = new Size(346, 66);
            pnlT3Card3.TabIndex = 2;
            // 
            // lblT3Val3
            // 
            lblT3Val3.Dock = DockStyle.Fill;
            lblT3Val3.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val3.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val3.Location = new Point(0, 22);
            lblT3Val3.Name = "lblT3Val3";
            lblT3Val3.Size = new Size(344, 24);
            lblT3Val3.TabIndex = 0;
            lblT3Val3.Text = "—";
            lblT3Val3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit3
            // 
            lblT3Unit3.Dock = DockStyle.Bottom;
            lblT3Unit3.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit3.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit3.Location = new Point(0, 46);
            lblT3Unit3.Name = "lblT3Unit3";
            lblT3Unit3.Size = new Size(344, 18);
            lblT3Unit3.TabIndex = 1;
            lblT3Unit3.Text = "mW";
            lblT3Unit3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head3
            // 
            lblT3Head3.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head3.Dock = DockStyle.Top;
            lblT3Head3.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head3.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head3.Location = new Point(0, 0);
            lblT3Head3.Name = "lblT3Head3";
            lblT3Head3.Size = new Size(344, 22);
            lblT3Head3.TabIndex = 2;
            lblT3Head3.Text = "负载功耗";
            lblT3Head3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card4
            // 
            pnlT3Card4.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card4.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card4.Controls.Add(lblT3Val4);
            pnlT3Card4.Controls.Add(lblT3Unit4);
            pnlT3Card4.Controls.Add(lblT3Head4);
            pnlT3Card4.Dock = DockStyle.Fill;
            pnlT3Card4.Location = new Point(1061, 5);
            pnlT3Card4.Name = "pnlT3Card4";
            pnlT3Card4.Size = new Size(348, 66);
            pnlT3Card4.TabIndex = 3;
            // 
            // lblT3Val4
            // 
            lblT3Val4.Dock = DockStyle.Fill;
            lblT3Val4.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val4.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val4.Location = new Point(0, 22);
            lblT3Val4.Name = "lblT3Val4";
            lblT3Val4.Size = new Size(346, 24);
            lblT3Val4.TabIndex = 0;
            lblT3Val4.Text = "—";
            lblT3Val4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit4
            // 
            lblT3Unit4.Dock = DockStyle.Bottom;
            lblT3Unit4.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit4.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit4.Location = new Point(0, 46);
            lblT3Unit4.Name = "lblT3Unit4";
            lblT3Unit4.Size = new Size(346, 18);
            lblT3Unit4.TabIndex = 1;
            lblT3Unit4.Text = "dB";
            lblT3Unit4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head4
            // 
            lblT3Head4.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head4.Dock = DockStyle.Top;
            lblT3Head4.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head4.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head4.Location = new Point(0, 0);
            lblT3Head4.Name = "lblT3Head4";
            lblT3Head4.Size = new Size(346, 22);
            lblT3Head4.TabIndex = 2;
            lblT3Head4.Text = "信噪比";
            lblT3Head4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card5
            // 
            pnlT3Card5.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card5.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card5.Controls.Add(lblT3Val5);
            pnlT3Card5.Controls.Add(lblT3Unit5);
            pnlT3Card5.Controls.Add(lblT3Head5);
            pnlT3Card5.Dock = DockStyle.Fill;
            pnlT3Card5.Location = new Point(5, 77);
            pnlT3Card5.Name = "pnlT3Card5";
            pnlT3Card5.Size = new Size(346, 67);
            pnlT3Card5.TabIndex = 4;
            // 
            // lblT3Val5
            // 
            lblT3Val5.Dock = DockStyle.Fill;
            lblT3Val5.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val5.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val5.Location = new Point(0, 22);
            lblT3Val5.Name = "lblT3Val5";
            lblT3Val5.Size = new Size(344, 25);
            lblT3Val5.TabIndex = 0;
            lblT3Val5.Text = "—";
            lblT3Val5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit5
            // 
            lblT3Unit5.Dock = DockStyle.Bottom;
            lblT3Unit5.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit5.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit5.Location = new Point(0, 47);
            lblT3Unit5.Name = "lblT3Unit5";
            lblT3Unit5.Size = new Size(344, 18);
            lblT3Unit5.TabIndex = 1;
            lblT3Unit5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head5
            // 
            lblT3Head5.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head5.Dock = DockStyle.Top;
            lblT3Head5.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head5.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head5.Location = new Point(0, 0);
            lblT3Head5.Name = "lblT3Head5";
            lblT3Head5.Size = new Size(344, 22);
            lblT3Head5.TabIndex = 2;
            lblT3Head5.Text = "信号电平";
            lblT3Head5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card6
            // 
            pnlT3Card6.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card6.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card6.Controls.Add(lblT3Val6);
            pnlT3Card6.Controls.Add(lblT3Unit6);
            pnlT3Card6.Controls.Add(lblT3Head6);
            pnlT3Card6.Dock = DockStyle.Fill;
            pnlT3Card6.Location = new Point(357, 77);
            pnlT3Card6.Name = "pnlT3Card6";
            pnlT3Card6.Size = new Size(346, 67);
            pnlT3Card6.TabIndex = 5;
            // 
            // lblT3Val6
            // 
            lblT3Val6.Dock = DockStyle.Fill;
            lblT3Val6.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val6.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val6.Location = new Point(0, 22);
            lblT3Val6.Name = "lblT3Val6";
            lblT3Val6.Size = new Size(344, 25);
            lblT3Val6.TabIndex = 0;
            lblT3Val6.Text = "—";
            lblT3Val6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit6
            // 
            lblT3Unit6.Dock = DockStyle.Bottom;
            lblT3Unit6.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit6.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit6.Location = new Point(0, 47);
            lblT3Unit6.Name = "lblT3Unit6";
            lblT3Unit6.Size = new Size(344, 18);
            lblT3Unit6.TabIndex = 1;
            lblT3Unit6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head6
            // 
            lblT3Head6.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head6.Dock = DockStyle.Top;
            lblT3Head6.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head6.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head6.Location = new Point(0, 0);
            lblT3Head6.Name = "lblT3Head6";
            lblT3Head6.Size = new Size(344, 22);
            lblT3Head6.TabIndex = 2;
            lblT3Head6.Text = "时钟主从";
            lblT3Head6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card7
            // 
            pnlT3Card7.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card7.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card7.Controls.Add(lblT3Val7);
            pnlT3Card7.Controls.Add(lblT3Unit7);
            pnlT3Card7.Controls.Add(lblT3Head7);
            pnlT3Card7.Dock = DockStyle.Fill;
            pnlT3Card7.Location = new Point(709, 77);
            pnlT3Card7.Name = "pnlT3Card7";
            pnlT3Card7.Size = new Size(346, 67);
            pnlT3Card7.TabIndex = 6;
            // 
            // lblT3Val7
            // 
            lblT3Val7.Dock = DockStyle.Fill;
            lblT3Val7.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val7.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val7.Location = new Point(0, 22);
            lblT3Val7.Name = "lblT3Val7";
            lblT3Val7.Size = new Size(344, 25);
            lblT3Val7.TabIndex = 0;
            lblT3Val7.Text = "—";
            lblT3Val7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit7
            // 
            lblT3Unit7.Dock = DockStyle.Bottom;
            lblT3Unit7.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit7.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit7.Location = new Point(0, 47);
            lblT3Unit7.Name = "lblT3Unit7";
            lblT3Unit7.Size = new Size(344, 18);
            lblT3Unit7.TabIndex = 1;
            lblT3Unit7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head7
            // 
            lblT3Head7.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head7.Dock = DockStyle.Top;
            lblT3Head7.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head7.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head7.Location = new Point(0, 0);
            lblT3Head7.Name = "lblT3Head7";
            lblT3Head7.Size = new Size(344, 22);
            lblT3Head7.TabIndex = 2;
            lblT3Head7.Text = "仪表连接状态";
            lblT3Head7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlT3Card8
            // 
            pnlT3Card8.BackColor = Color.FromArgb(255, 255, 255);
            pnlT3Card8.BorderStyle = BorderStyle.FixedSingle;
            pnlT3Card8.Controls.Add(lblT3Val8);
            pnlT3Card8.Controls.Add(lblT3Unit8);
            pnlT3Card8.Controls.Add(lblT3Head8);
            pnlT3Card8.Dock = DockStyle.Fill;
            pnlT3Card8.Location = new Point(1061, 77);
            pnlT3Card8.Name = "pnlT3Card8";
            pnlT3Card8.Size = new Size(348, 67);
            pnlT3Card8.TabIndex = 7;
            // 
            // lblT3Val8
            // 
            lblT3Val8.Dock = DockStyle.Fill;
            lblT3Val8.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            lblT3Val8.ForeColor = Color.FromArgb(33, 37, 41);
            lblT3Val8.Location = new Point(0, 22);
            lblT3Val8.Name = "lblT3Val8";
            lblT3Val8.Size = new Size(346, 25);
            lblT3Val8.TabIndex = 0;
            lblT3Val8.Text = "—";
            lblT3Val8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Unit8
            // 
            lblT3Unit8.Dock = DockStyle.Bottom;
            lblT3Unit8.Font = new Font("Microsoft YaHei UI", 8F);
            lblT3Unit8.ForeColor = Color.FromArgb(140, 146, 152);
            lblT3Unit8.Location = new Point(0, 47);
            lblT3Unit8.Name = "lblT3Unit8";
            lblT3Unit8.Size = new Size(346, 18);
            lblT3Unit8.TabIndex = 1;
            lblT3Unit8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Head8
            // 
            lblT3Head8.BackColor = Color.FromArgb(76, 175, 80);
            lblT3Head8.Dock = DockStyle.Top;
            lblT3Head8.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Head8.ForeColor = Color.FromArgb(255, 255, 255);
            lblT3Head8.Location = new Point(0, 0);
            lblT3Head8.Name = "lblT3Head8";
            lblT3Head8.Size = new Size(346, 22);
            lblT3Head8.TabIndex = 2;
            lblT3Head8.Text = "网络连接状态";
            lblT3Head8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblT3Hint
            // 
            lblT3Hint.AutoEllipsis = true;
            lblT3Hint.Dock = DockStyle.Fill;
            lblT3Hint.Font = new Font("Microsoft YaHei UI", 9F);
            lblT3Hint.ForeColor = Color.FromArgb(120, 126, 132);
            lblT3Hint.Location = new Point(0, 149);
            lblT3Hint.Margin = new Padding(0);
            lblT3Hint.Name = "lblT3Hint";
            lblT3Hint.Padding = new Padding(6, 0, 0, 0);
            lblT3Hint.Size = new Size(1414, 30);
            lblT3Hint.TabIndex = 1;
            lblT3Hint.Text = "测试3 一次性读取物理性能（电压/电流/功耗/信噪比/信号电平/时钟）并显示连接状态；未配置地址的卡片显示 —。";
            lblT3Hint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgv3
            // 
            dgv3.AllowUserToAddRows = false;
            dgv3.AllowUserToDeleteRows = false;
            dgv3.AllowUserToResizeRows = false;
            dgv3.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgv3.BackgroundColor = Color.White;
            dgv3.BorderStyle = BorderStyle.None;
            dgv3.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv3.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv3.ColumnHeadersHeight = 34;
            dgv3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv3.Columns.AddRange(new DataGridViewColumn[] { colT31, colT32, colT33, colT34, colT35, colT36, colT37, colT38, colT39, colT310 });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft YaHei UI", 10F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgv3.DefaultCellStyle = dataGridViewCellStyle5;
            dgv3.Dock = DockStyle.Fill;
            dgv3.EnableHeadersVisualStyles = false;
            dgv3.GridColor = Color.FromArgb(232, 237, 242);
            dgv3.Location = new Point(0, 179);
            dgv3.Margin = new Padding(0);
            dgv3.MultiSelect = false;
            dgv3.Name = "dgv3";
            dgv3.ReadOnly = true;
            dgv3.RowHeadersVisible = false;
            dgv3.RowHeadersWidth = 51;
            dgv3.RowTemplate.Height = 26;
            dgv3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv3.Size = new Size(1414, 114);
            dgv3.TabIndex = 0;
            // 
            // colT31
            // 
            colT31.HeaderText = "序号";
            colT31.MinimumWidth = 6;
            colT31.Name = "colT31";
            colT31.ReadOnly = true;
            colT31.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT31.Width = 64;
            // 
            // colT32
            // 
            colT32.HeaderText = "TAG";
            colT32.MinimumWidth = 6;
            colT32.Name = "colT32";
            colT32.ReadOnly = true;
            colT32.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT32.Width = 200;
            // 
            // colT33
            // 
            colT33.HeaderText = "数据内容";
            colT33.MinimumWidth = 6;
            colT33.Name = "colT33";
            colT33.ReadOnly = true;
            colT33.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT33.Width = 150;
            // 
            // colT34
            // 
            colT34.HeaderText = "类型";
            colT34.MinimumWidth = 6;
            colT34.Name = "colT34";
            colT34.ReadOnly = true;
            colT34.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT34.Width = 90;
            // 
            // colT35
            // 
            colT35.HeaderText = "单位";
            colT35.MinimumWidth = 6;
            colT35.Name = "colT35";
            colT35.ReadOnly = true;
            colT35.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT35.Width = 80;
            // 
            // colT36
            // 
            colT36.HeaderText = "解析值";
            colT36.MinimumWidth = 6;
            colT36.Name = "colT36";
            colT36.ReadOnly = true;
            colT36.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT36.Width = 120;
            // 
            // colT37
            // 
            colT37.HeaderText = "原始值(HEX)";
            colT37.MinimumWidth = 6;
            colT37.Name = "colT37";
            colT37.ReadOnly = true;
            colT37.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT37.Width = 190;
            // 
            // colT38
            // 
            colT38.HeaderText = "操作";
            colT38.MinimumWidth = 6;
            colT38.Name = "colT38";
            colT38.ReadOnly = true;
            colT38.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT38.Width = 66;
            // 
            // colT39
            // 
            colT39.HeaderText = "时延(ms)";
            colT39.MinimumWidth = 6;
            colT39.Name = "colT39";
            colT39.ReadOnly = true;
            colT39.SortMode = DataGridViewColumnSortMode.NotSortable;
            colT39.Width = 125;
            // 
            // colT310
            // 
            colT310.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colT310.HeaderText = "状态";
            colT310.MinimumWidth = 6;
            colT310.Name = "colT310";
            colT310.ReadOnly = true;
            colT310.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlLog
            // 
            pnlLog.Controls.Add(lblLogTitle);
            pnlLog.Controls.Add(txtLog);
            pnlLog.Dock = DockStyle.Fill;
            pnlLog.Location = new Point(0, 0);
            pnlLog.Margin = new Padding(2);
            pnlLog.Name = "pnlLog";
            pnlLog.Size = new Size(1232, 75);
            pnlLog.TabIndex = 0;
            // 
            // lblLogTitle
            // 
            lblLogTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            lblLogTitle.Location = new Point(10, 5);
            lblLogTitle.Margin = new Padding(2, 0, 2, 0);
            lblLogTitle.Name = "lblLogTitle";
            lblLogTitle.Size = new Size(336, 16);
            lblLogTitle.TabIndex = 0;
            lblLogTitle.Text = "通信日志（发送/回收原始报文请用「工具」菜单）";
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.BackColor = Color.FromArgb(30, 32, 36);
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.FromArgb(220, 223, 228);
            txtLog.Location = new Point(5, 26);
            txtLog.Margin = new Padding(2);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(1225, 48);
            txtLog.TabIndex = 1;
            txtLog.WordWrap = false;
            // 
            // statusStrip
            // 
            statusStrip.AutoSize = false;
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, statusSpring, statusRight });
            statusStrip.Location = new Point(0, 654);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 11, 0);
            statusStrip.Size = new Size(1232, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 5;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(32, 17);
            statusLabel.Text = "就绪";
            // 
            // statusSpring
            // 
            statusSpring.Name = "statusSpring";
            statusSpring.Size = new Size(1048, 17);
            statusSpring.Spring = true;
            // 
            // statusRight
            // 
            statusRight.Name = "statusRight";
            statusRight.Size = new Size(140, 17);
            statusRight.Text = "KLReader 仪表测试工具";
            statusRight.Click += statusRight_Click;
            // 
            // viewNav
            // 
            viewNav.BackColor = Color.FromArgb(236, 242, 248);
            viewNav.GripStyle = ToolStripGripStyle.Hidden;
            viewNav.ImageScalingSize = new Size(20, 20);
            viewNav.Items.AddRange(new ToolStripItem[] { viewNavBack, viewNavSep, viewNavLabel });
            viewNav.Location = new Point(0, 0);
            viewNav.Name = "viewNav";
            viewNav.Size = new Size(100, 25);
            viewNav.TabIndex = 0;
            // 
            // viewNavBack
            // 
            viewNavBack.Name = "viewNavBack";
            viewNavBack.Size = new Size(100, 21);
            viewNavBack.Text = "← 返回性能测试";
            viewNavBack.Click += ViewNavBack_Click;
            // 
            // viewNavSep
            // 
            viewNavSep.Name = "viewNavSep";
            viewNavSep.Size = new Size(6, 6);
            // 
            // viewNavLabel
            // 
            viewNavLabel.Name = "viewNavLabel";
            viewNavLabel.Size = new Size(116, 17);
            viewNavLabel.Text = "KLReader 功能视图";
            // 
            // viewHost
            // 
            viewHost.BackColor = Color.FromArgb(248, 250, 252);
            viewHost.Dock = DockStyle.Fill;
            viewHost.Location = new Point(0, 0);
            viewHost.Name = "viewHost";
            viewHost.Size = new Size(200, 100);
            viewHost.TabIndex = 0;
            viewHost.Visible = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 251, 252);
            ClientSize = new Size(1232, 676);
            Controls.Add(splitMain);
            Controls.Add(statusStrip);
            Controls.Add(pnlResult);
            Controls.Add(pnlTest);
            Controls.Add(pnlConfig);
            Controls.Add(menuStrip);
            Font = new Font("Microsoft YaHei UI", 9F);
            MainMenuStrip = menuStrip;
            Margin = new Padding(2);
            MinimumSize = new Size(866, 550);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KLReader - 仪表测试工具";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlConfig.ResumeLayout(false);
            cfgRow3.ResumeLayout(false);
            cfgRow3.PerformLayout();
            cfgRow2.ResumeLayout(false);
            cfgRow2.PerformLayout();
            cfgRow1.ResumeLayout(false);
            cfgRow1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAllow).EndInit();
            pnlTest.ResumeLayout(false);
            testFlow.ResumeLayout(false);
            pnlResult.ResumeLayout(false);
            pnlResult.PerformLayout();
            pnlTrack.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            tabResult.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            tabPage2.ResumeLayout(false);
            perfLayout.ResumeLayout(false);
            pnlCards.ResumeLayout(false);
            perfTlp.ResumeLayout(false);
            pnlPerfCard1.ResumeLayout(false);
            pnlPerfCard2.ResumeLayout(false);
            pnlPerfCard3.ResumeLayout(false);
            pnlPerfCard4.ResumeLayout(false);
            pnlPerfCard5.ResumeLayout(false);
            pnlPerfCard6.ResumeLayout(false);
            pnlPerfCard7.ResumeLayout(false);
            pnlPerfCard8.ResumeLayout(false);
            pnlPerfCard9.ResumeLayout(false);
            pnlPerfCard10.ResumeLayout(false);
            pnlPerfCard11.ResumeLayout(false);
            pnlPerfCard12.ResumeLayout(false);
            pnlPerfBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv2).EndInit();
            tabPage3.ResumeLayout(false);
            t3Layout.ResumeLayout(false);
            pnlT3Cards.ResumeLayout(false);
            t3Tlp.ResumeLayout(false);
            pnlT3Card1.ResumeLayout(false);
            pnlT3Card2.ResumeLayout(false);
            pnlT3Card3.ResumeLayout(false);
            pnlT3Card4.ResumeLayout(false);
            pnlT3Card5.ResumeLayout(false);
            pnlT3Card6.ResumeLayout(false);
            pnlT3Card7.ResumeLayout(false);
            pnlT3Card8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv3).EndInit();
            pnlLog.ResumeLayout(false);
            pnlLog.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            viewNav.ResumeLayout(false);
            viewNav.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuModel;
        private ToolStripMenuItem menuVerifyModel;
        private ToolStripMenuItem menuTest;
        private ToolStripMenuItem menuTest1;
        private ToolStripMenuItem menuTools;
        private ToolStripMenuItem menuRawFrame;
        private ToolStripMenuItem menuClearLog;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuAbout;
        private Panel pnlConfig;
        private Label lblCfgTitle;
        private Label lblIp;
        private ComboBox cboIp;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblProto;
        private ComboBox cboProto;
        private Label lblSlave;
        private TextBox txtSlave;
        private Button btnConnect;
        private Label lblLink;
        private Label lblTimeout;
        private TextBox txtTimeout;
        private Label lblInterval;
        private TextBox txtInterval;
        private CheckBox chkDeterministicCycle;
        private Label lblCycle;
        private TextBox txtCycle;
        private Label lblAllow;
        private NumericUpDown numAllow;
        private Label lblByteOrder;
        private ComboBox cboByteOrder;
        private Label lblWordOrder;
        private ComboBox cboWordOrder;
        private Label lblModel;
        private TextBox txtModel;
        private Button btnBrowseModel;
        private Button btnParseXml;
        private Button btnSaveModel;
        private Label lblCert;
        private TextBox txtCert;
        private Button btnBrowseCert;
        private Panel pnlTest;
        private Label lblTestTitle;
        private Button btnTest1;
        private Button btnSave1;
        private Button btnTest2;
        private Button btnSave2;
        private Button btnTest3;
        private Button btnSave3;
        private Button btnWeb;
        private Panel pnlResult;
        private Label lblResultTitle;
        private Panel pnlTrack;
        private Panel pnlFill;
        private Label lblTestStatus;
        private SplitContainer splitMain;
        private TabControl tabResult;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private BufferedDataGridView dgv;
        private DataGridViewTextBoxColumn colTag;
        private DataGridViewTextBoxColumn colSet;
        private DataGridViewTextBoxColumn colDesc;
        private DataGridViewTextBoxColumn colAddr;
        private DataGridViewTextBoxColumn colLen;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colRw;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colRaw;
        private DataGridViewTextBoxColumn colResult;
        private DataGridViewTextBoxColumn colDetail;
        private Panel pnlLog;
        private Label lblLogTitle;
        private TextBox txtLog;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel statusSpring;
        private ToolStripStatusLabel statusRight;
        private TextBox textBox1;
        private FlowLayoutPanel cfgRow1;
        private FlowLayoutPanel cfgRow2;
        private FlowLayoutPanel cfgRow3;
        private FlowLayoutPanel testFlow;
        private CheckBox chkMergeRead;
        private Panel pnlPerfCard1;
        private Label lblPerfHead1;
        private Label lblPerfVal1;
        private Label lblPerfUnit1;
        private Panel pnlPerfCard2;
        private Label lblPerfHead2;
        private Label lblPerfVal2;
        private Label lblPerfUnit2;
        private Panel pnlPerfCard3;
        private Label lblPerfHead3;
        private Label lblPerfVal3;
        private Label lblPerfUnit3;
        private Panel pnlPerfCard4;
        private Label lblPerfHead4;
        private Label lblPerfVal4;
        private Label lblPerfUnit4;
        private Panel pnlPerfCard5;
        private Label lblPerfHead5;
        private Label lblPerfVal5;
        private Label lblPerfUnit5;
        private Panel pnlPerfCard6;
        private Label lblPerfHead6;
        private Label lblPerfVal6;
        private Label lblPerfUnit6;
        private Panel pnlPerfCard7;
        private Label lblPerfHead7;
        private Label lblPerfVal7;
        private Label lblPerfUnit7;
        private Panel pnlPerfCard8;
        private Label lblPerfHead8;
        private Label lblPerfVal8;
        private Label lblPerfUnit8;
        private Panel pnlPerfCard9;
        private Label lblPerfHead9;
        private Label lblPerfVal9;
        private Label lblPerfUnit9;
        private Panel pnlPerfCard10;
        private Label lblPerfHead10;
        private Label lblPerfVal10;
        private Label lblPerfUnit10;
        private Panel pnlPerfCard11;
        private Label lblPerfHead11;
        private Label lblPerfVal11;
        private Label lblPerfUnit11;
        private Panel pnlPerfCard12;
        private Label lblPerfHead12;
        private Label lblPerfVal12;
        private Label lblPerfUnit12;
        private Panel pnlT3Card1;
        private Label lblT3Head1;
        private Label lblT3Val1;
        private Label lblT3Unit1;
        private Panel pnlT3Card2;
        private Label lblT3Head2;
        private Label lblT3Val2;
        private Label lblT3Unit2;
        private Panel pnlT3Card3;
        private Label lblT3Head3;
        private Label lblT3Val3;
        private Label lblT3Unit3;
        private Panel pnlT3Card4;
        private Label lblT3Head4;
        private Label lblT3Val4;
        private Label lblT3Unit4;
        private Panel pnlT3Card5;
        private Label lblT3Head5;
        private Label lblT3Val5;
        private Label lblT3Unit5;
        private Panel pnlT3Card6;
        private Label lblT3Head6;
        private Label lblT3Val6;
        private Label lblT3Unit6;
        private Panel pnlT3Card7;
        private Label lblT3Head7;
        private Label lblT3Val7;
        private Label lblT3Unit7;
        private Panel pnlT3Card8;
        private Label lblT3Head8;
        private Label lblT3Val8;
        private Label lblT3Unit8;
        private TableLayoutPanel perfLayout;
        private Panel pnlCards;
        private TableLayoutPanel perfTlp;
        private DataGridView dgv2;
        private DataGridViewTextBoxColumn colPerf1;
        private DataGridViewTextBoxColumn colPerf2;
        private DataGridViewTextBoxColumn colPerf3;
        private DataGridViewTextBoxColumn colPerf4;
        private DataGridViewTextBoxColumn colPerf5;
        private DataGridViewTextBoxColumn colPerf6;
        private DataGridViewTextBoxColumn colPerf7;
        private DataGridViewTextBoxColumn colPerf8;
        private DataGridViewTextBoxColumn colPerf9;
        private DataGridViewTextBoxColumn colPerf10;
        private Panel pnlPerfBar;
        private Label lblPerfHint;
        private CheckBox chkAutoOpenReport;
        private Button btnReport;
        private TableLayoutPanel t3Layout;
        private Panel pnlT3Cards;
        private TableLayoutPanel t3Tlp;
        private DataGridView dgv3;
        private DataGridViewTextBoxColumn colT31;
        private DataGridViewTextBoxColumn colT32;
        private DataGridViewTextBoxColumn colT33;
        private DataGridViewTextBoxColumn colT34;
        private DataGridViewTextBoxColumn colT35;
        private DataGridViewTextBoxColumn colT36;
        private DataGridViewTextBoxColumn colT37;
        private DataGridViewTextBoxColumn colT38;
        private DataGridViewTextBoxColumn colT39;
        private DataGridViewTextBoxColumn colT310;
        private Label lblT3Hint;

        private ToolStripMenuItem menuNew;
        private ToolStripMenuItem menuOpenCfg;
        private ToolStripMenuItem menuSaveCfg;
        private ToolStripMenuItem menuSaveAs;
        private ToolStripMenuItem menuRecords;
        private ToolStripMenuItem menuRecord1;
        private ToolStripMenuItem menuRecord2;
        private ToolStripMenuItem menuRecord3;
        private ToolStripMenuItem menuGenModel;
        private ToolStripMenuItem menuValidateModel;
        private ToolStripMenuItem menuVerifySaveXml;
        private ToolStripMenuItem menuAccess;
        private ToolStripMenuItem menuHelpDoc;
        private ToolStripMenuItem menuOpenReport;
        private ToolStripMenuItem _backItem;
        private ToolStrip viewNav;
        private ToolStripButton viewNavBack;
        private ToolStripSeparator viewNavSep;
        private ToolStripLabel viewNavLabel;
        private Panel viewHost;

    }
}







