namespace KLReader
{
    partial class RawFrameForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows 窗体设计器生成的代码
        private void InitializeComponent()
        {
            this.pnlTop = new Panel();
            this.lblHint = new Label();
            this.txtTx = new TextBox();
            this.btnSend = new Button();
            this.lblRepeat = new Label();
            this.numRepeat = new NumericUpDown();
            this.lblTpl = new Label();
            this.cboTpl = new ComboBox();
            this.chkTrace = new CheckBox();
            this.btnClearFrame = new Button();
            this.lblLog = new Label();
            this.txtLog = new TextBox();
            this.btnClear = new Button();
            this.btnSave = new Button();
            this.btnClose = new Button();
            this.lblStatus = new Label();
            this.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.numRepeat).BeginInit();
            // 
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 156;
            this.pnlTop.BackColor = Color.FromArgb(242, 243, 245);
            this.pnlTop.Controls.AddRange(new Control[] { this.lblHint, this.txtTx, this.btnSend, this.lblRepeat,
                this.numRepeat, this.lblTpl, this.cboTpl, this.chkTrace, this.btnClearFrame });
            // 
            this.lblHint.Text = "发送报文（HEX）：01 03 00 00 00 02（传统报文）｜ 03 00 00 00 02（纯 PDU）｜ 完整 ADU，自动补 MBAP";
            this.lblHint.Location = new Point(12, 8);
            this.lblHint.Size = new Size(790, 20);
            this.lblHint.ForeColor = Color.FromArgb(90, 96, 102);
            // 
            this.txtTx.Location = new Point(12, 32);
            this.txtTx.Size = new Size(650, 76);
            this.txtTx.Multiline = true;
            this.txtTx.ScrollBars = ScrollBars.Vertical;
            this.txtTx.Font = new Font("Consolas", 10F);
            this.txtTx.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtTx.Text = "01 03 00 00 00 02";
            // 
            this.btnSend.Text = "发送报文";
            this.btnSend.Location = new Point(674, 32);
            this.btnSend.Size = new Size(130, 34);
            this.btnSend.BackColor = Color.FromArgb(0, 120, 212);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.Click += OnSend;
            // 
            this.lblRepeat.Text = "重复次数:";
            this.lblRepeat.Location = new Point(674, 78);
            this.lblRepeat.AutoSize = true;
            this.lblRepeat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            this.numRepeat.Location = new Point(748, 74);
            this.numRepeat.Size = new Size(56, 27);
            this.numRepeat.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRepeat.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numRepeat.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRepeat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            this.lblTpl.Text = "模板:";
            this.lblTpl.Location = new Point(12, 120);
            this.lblTpl.AutoSize = true;
            // 
            this.cboTpl.Location = new Point(58, 116);
            this.cboTpl.Size = new Size(330, 28);
            this.cboTpl.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTpl.Items.AddRange(new object[] {
                "读保持寄存器 2 个（40001）","读设备型号 16 个（40051）","读输入寄存器 2 个（30001）",
                "写单寄存器 40001 = 1","写多寄存器 40001~40002","异常演示：一次读 125 个"});
            this.cboTpl.SelectedIndex = 0;
            this.cboTpl.SelectedIndexChanged += OnPickTemplate;
            // 
            this.chkTrace.Text = "实时回收全部收发报文";
            this.chkTrace.Location = new Point(404, 118);
            this.chkTrace.Size = new Size(190, 24);
            this.chkTrace.Checked = true;
            // 
            this.btnClearFrame.Text = "清空输入";
            this.btnClearFrame.Location = new Point(600, 115);
            this.btnClearFrame.Size = new Size(90, 30);
            this.btnClearFrame.BackColor = Color.White;
            this.btnClearFrame.FlatStyle = FlatStyle.Flat;
            this.btnClearFrame.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnClearFrame.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            this.btnClearFrame.Click += BtnClearFrame_Click;
            // 
            this.lblLog.Text = "收发记录 / 回收的原始报文";
            this.lblLog.Location = new Point(12, 164);
            this.lblLog.AutoSize = true;
            this.lblLog.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            // 
            this.txtLog.Location = new Point(12, 188);
            this.txtLog.Size = new Size(796, 396);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = ScrollBars.Both;
            this.txtLog.WordWrap = false;
            this.txtLog.Font = new Font("Consolas", 9F);
            this.txtLog.BackColor = Color.FromArgb(30, 32, 36);
            this.txtLog.ForeColor = Color.FromArgb(220, 223, 228);
            this.txtLog.BorderStyle = BorderStyle.FixedSingle;
            this.txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            this.btnClear.Text = "清空记录";
            this.btnClear.Location = new Point(12, 594);
            this.btnClear.Size = new Size(100, 32);
            this.btnClear.BackColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnClear.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            this.btnClear.Click += BtnClear_Click;
            // 
            this.btnSave.Text = "保存记录…";
            this.btnSave.Location = new Point(120, 594);
            this.btnSave.Size = new Size(120, 32);
            this.btnSave.BackColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnSave.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            this.btnSave.Click += OnSaveLog;
            // 
            this.btnClose.Text = "关闭";
            this.btnClose.Location = new Point(700, 594);
            this.btnClose.Size = new Size(108, 32);
            this.btnClose.BackColor = Color.White;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnClose.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 210);
            this.btnClose.Click += BtnClose_Click;
            // 
            this.lblStatus.Text = "就绪";
            this.lblStatus.Location = new Point(256, 601);
            this.lblStatus.Size = new Size(430, 20);
            this.lblStatus.ForeColor = Color.FromArgb(90, 96, 102);
            this.lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(820, 640);
            this.Controls.AddRange(new Control[] { this.pnlTop, this.lblLog, this.txtLog, this.btnClear,
                this.btnSave, this.lblStatus, this.btnClose });
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.BackColor = Color.FromArgb(250, 251, 252);
            this.MinimumSize = new Size(700, 520);
            this.ShowInTaskbar = false;
            this.Text = "原始报文调试（Modbus TCP）";
            this.Name = "RawFrameForm";
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.numRepeat).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private Panel pnlTop;
        private Label lblHint;
        private TextBox txtTx;
        private Button btnSend;
        private Label lblRepeat;
        private NumericUpDown numRepeat;
        private Label lblTpl;
        private ComboBox cboTpl;
        private CheckBox chkTrace;
        private Button btnClearFrame;
        private Label lblLog;
        private TextBox txtLog;
        private Button btnClear;
        private Button btnSave;
        private Button btnClose;
        private Label lblStatus;

    }
}
