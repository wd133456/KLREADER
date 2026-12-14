namespace KLReader.Ntest
{
    partial class NtpConfigForm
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
            this.tip = new Label();
            this.lbl1 = new Label();
            this.first = new TextBox();
            this.lbl2 = new Label();
            this.second = new TextBox();
            this.ok = new Button();
            this.cancel = new Button();
            this.SuspendLayout();
            // 
            // tip
            // 
            this.tip.Location = new Point(18, 14);
            this.tip.Size = new Size(380, 36);
            this.tip.Text = "仪表通过 DHCP 拿到时间服务器地址（可填 1~2 个 IPv4）。\n留空表示不下发 Option 42。";
            // 
            // lbl1
            // 
            this.lbl1.Location = new Point(18, 62);
            this.lbl1.Size = new Size(80, 20);
            this.lbl1.Text = "NTP 服务器 1";
            // 
            // first
            // 
            this.first.Location = new Point(104, 58);
            this.first.Size = new Size(290, 26);
            // 
            // lbl2
            // 
            this.lbl2.Location = new Point(18, 100);
            this.lbl2.Size = new Size(80, 20);
            this.lbl2.Text = "NTP 服务器 2";
            // 
            // second
            // 
            this.second.Location = new Point(104, 96);
            this.second.Size = new Size(290, 26);
            // 
            // ok
            // 
            this.ok.Location = new Point(200, 145);
            this.ok.Size = new Size(90, 32);
            this.ok.Text = "保存";
            this.ok.Click += Ok_Click;
            // 
            // cancel
            // 
            this.cancel.Location = new Point(304, 145);
            this.cancel.Size = new Size(90, 32);
            this.cancel.Text = "取消";
            this.cancel.DialogResult = DialogResult.Cancel;
            // 
            // NtpConfigForm
            // 
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(430, 230);
            this.Controls.AddRange(new Control[] { this.tip, this.lbl1, this.first, this.lbl2, this.second, this.ok, this.cancel });
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.ok;
            this.CancelButton = this.cancel;
            this.Text = "NTP 服务器设置（Option 42）";
            this.Name = "NtpConfigForm";
            this.Load += NtpConfigForm_Load;
            this.ResumeLayout(false);
        }
        #endregion

        private Label tip;
        private Label lbl1;
        private TextBox first;
        private Label lbl2;
        private TextBox second;
        private Button ok;
        private Button cancel;

    }
}
