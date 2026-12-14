namespace KLReader.Ntest
{
    partial class PortSelectForm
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
            this.combo = new ComboBox();
            this.ok = new Button();
            this.cancel = new Button();
            this.SuspendLayout();
            this.combo.Location = new Point(20, 22);
            this.combo.Size = new Size(240, 28);
            this.ok.Location = new Point(40, 70);
            this.ok.Size = new Size(90, 30);
            this.ok.Text = "确定";
            this.ok.DialogResult = DialogResult.OK;
            this.ok.Click += Ok_Click;
            this.cancel.Location = new Point(160, 70);
            this.cancel.Size = new Size(90, 30);
            this.cancel.Text = "取消";
            this.cancel.DialogResult = DialogResult.Cancel;
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(300, 150);
            this.Controls.AddRange(new Control[] { this.combo, this.ok, this.cancel });
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.ok;
            this.CancelButton = this.cancel;
            this.Text = "选择探测端口";
            this.Name = "PortSelectForm";
            this.ResumeLayout(false);
        }
        #endregion

        private ComboBox combo;
        private Button ok;
        private Button cancel;

    }
}
