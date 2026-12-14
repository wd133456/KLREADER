namespace KLReader.Ntest
{
    partial class HelpForm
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
            this.web = new WebBrowser();
            this.SuspendLayout();
            // 
            // web
            // 
            this.web.Dock = DockStyle.Fill;
            // 
            // HelpForm
            // 
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1000, 700);
            this.Controls.Add(this.web);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "HelpForm";
            this.ResumeLayout(false);
        }
        #endregion

        private WebBrowser web;

    }
}
