namespace KLReader.Ntest
{
    partial class ManualIpForm
    {
        /// <summary>设计器所需容器。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理正在使用的资源。</summary>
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
            this.label = new Label();
            this.box = new TextBox();
            this.ok = new Button();
            this.cancel = new Button();
            this.SuspendLayout();
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new Point(20, 28);
            this.label.Name = "label";
            this.label.Size = new Size(104, 20);
            this.label.TabIndex = 0;
            this.label.Text = "仪表 IP 地址：";
            // 
            // box
            // 
            this.box.Location = new Point(148, 24);
            this.box.Name = "box";
            this.box.Size = new Size(240, 28);
            this.box.TabIndex = 1;
            // 
            // ok
            // 
            this.ok.DialogResult = DialogResult.OK;
            this.ok.Location = new Point(148, 76);
            this.ok.Name = "ok";
            this.ok.Size = new Size(104, 34);
            this.ok.TabIndex = 2;
            this.ok.Text = "确定";
            this.ok.Click += this.Ok_Click;
            // 
            // cancel
            // 
            this.cancel.DialogResult = DialogResult.Cancel;
            this.cancel.Location = new Point(264, 76);
            this.cancel.Name = "cancel";
            this.cancel.Size = new Size(104, 34);
            this.cancel.TabIndex = 3;
            this.cancel.Text = "取消";
            // 
            // ManualIpForm
            // 
            this.AcceptButton = this.ok;
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.CancelButton = this.cancel;
            this.ClientSize = new Size(412, 140);
            this.Controls.Add(this.label);
            this.Controls.Add(this.box);
            this.Controls.Add(this.ok);
            this.Controls.Add(this.cancel);
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ManualIpForm";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "手动输入 IP";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label label;
        private TextBox box;
        private Button ok;
        private Button cancel;
    }
}
