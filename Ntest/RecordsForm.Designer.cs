using System.Drawing;
using System.Windows.Forms;
namespace KLReader.Ntest
{
    partial class RecordsForm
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
            this.grid = new DataGridView();
            this.panel = new Panel();
            this.count = new Label();
            this.export = new Button();
            this.clear = new Button();
            this.close = new Button();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
            // 
            this.grid.Dock = DockStyle.Fill;
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.BackgroundColor = Color.White;
            // 
            this.panel.Dock = DockStyle.Bottom;
            this.panel.Height = 52;
            this.panel.Controls.AddRange(new Control[] { this.count, this.export, this.clear, this.close });
            this.count.Location = new Point(12, 14);
            this.count.AutoSize = true;
            this.export.Location = new Point(780, 8);
            this.export.Size = new Size(100, 32);
            this.export.Text = "导出记录";
            this.export.Click += Export_Click;
            this.clear.Location = new Point(890, 8);
            this.clear.Size = new Size(100, 32);
            this.clear.Text = "清空记录";
            this.clear.Click += Clear_Click;
            this.close.Location = new Point(1000, 8);
            this.close.Size = new Size(80, 32);
            this.close.Text = "关闭";
            this.close.Click += Close_Click;
            // 
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1100, 520);
            this.Controls.AddRange(new Control[] { this.grid, this.panel });
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.close;
            this.Name = "RecordsForm";
            this.panel.SendToBack();
            ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private DataGridView grid;
        private Panel panel;
        private Label count;
        private Button export;
        private Button clear;
        private Button close;

    }
}
