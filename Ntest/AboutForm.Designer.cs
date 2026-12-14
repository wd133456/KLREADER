namespace KLReader.Ntest
{
    partial class AboutForm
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
            this.info = new Label();
            this.open = new Button();
            this.ok = new Button();
            this.SuspendLayout();
            // 
            // info
            // 
            this.info.Location = new Point(20, 20);
            this.info.Size = new Size(470, 160);
            this.info.Text = "KLReader - 仪表测试工具\n版本：2.5.0\n\n当前日志文件目录：";
            // 
            // open
            // 
            this.open.Location = new Point(20, 200);
            this.open.Size = new Size(150, 32);
            this.open.Text = "打开日志目录";
            this.open.Click += Open_Click;
            // 
            // ok
            // 
            this.ok.Location = new Point(380, 200);
            this.ok.Size = new Size(90, 32);
            this.ok.Text = "确定";
            this.ok.DialogResult = DialogResult.OK;
            this.ok.Click += Ok_Click;
            // 
            // AboutForm
            // 
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(520, 280);
            this.Controls.AddRange(new Control[] { this.info, this.open, this.ok });
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "关于 KLReader";
            this.AcceptButton = this.ok;
            this.Name = "AboutForm";
            this.ResumeLayout(false);
        }
        #endregion

        private Label info;
        private Button open;
        private Button ok;

    }
}
