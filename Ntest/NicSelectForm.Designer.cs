namespace KLReader.Ntest
{
    partial class NicSelectForm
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
            this.ok = new Button();
            this.cancel = new Button();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
            this.grid.Dock = DockStyle.Top;
            this.grid.Height = 220;
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.Columns.AddRange(new DataGridViewColumn[] { this.colName, this.colIp, this.colMask, this.colSubnet });
            this.grid.CellDoubleClick += Grid_CellDoubleClick;
            this.ok.Location = new Point(560, 240);
            this.ok.Size = new Size(80, 30);
            this.ok.Text = "确定";
            this.ok.DialogResult = DialogResult.OK;
            this.ok.Click += Ok_Click;
            this.cancel.Location = new Point(652, 240);
            this.cancel.Size = new Size(80, 30);
            this.cancel.Text = "取消";
            this.cancel.DialogResult = DialogResult.Cancel;
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(760, 320);
            this.Controls.AddRange(new Control[] { this.grid, this.ok, this.cancel });
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.ok;
            this.CancelButton = this.cancel;
            this.Text = "选择网卡";
            this.Name = "NicSelectForm";
            ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private DataGridView grid;
        private DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn { Name = "name", HeaderText = "网卡名" };
        private DataGridViewTextBoxColumn colIp = new DataGridViewTextBoxColumn { Name = "ip", HeaderText = "本机IP" };
        private DataGridViewTextBoxColumn colMask = new DataGridViewTextBoxColumn { Name = "mask", HeaderText = "子网掩码" };
        private DataGridViewTextBoxColumn colSubnet = new DataGridViewTextBoxColumn { Name = "subnet", HeaderText = "网段" };
        private Button ok;
        private Button cancel;

    }
}
