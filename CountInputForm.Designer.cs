namespace KLReader
{
    partial class CountInputForm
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
        /// 控件在这里 new 出来并设置属性；数据相关逻辑（下拉项、默认轮数、提示文字）
        /// 留在构造函数里，避免设计器解析时执行运行时逻辑。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblDesc = new Label();
            this.lblRounds = new Label();
            this.txtRounds = new TextBox();
            this.lblUnit = new Label();
            this.lblRange = new Label();
            this.pnlTotal = new Panel();
            this.lblTotal = new Label();
            this.lblTotalSub = new Label();
            this.lblScope = new Label();
            this.cboScope = new ComboBox();
            this.lblNote = new Label();
            this.lblHint = new Label();
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.pnlTotal.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            this.lblTitle.Location = new Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(229, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "测试2 读写性能 · 循环轮数";
            // 
            // lblDesc
            // 
            this.lblDesc.ForeColor = Color.FromArgb(95, 101, 107);
            this.lblDesc.Location = new Point(24, 52);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new Size(596, 40);
            this.lblDesc.TabIndex = 1;
            // 
            // lblRounds
            // 
            this.lblRounds.AutoSize = true;
            this.lblRounds.ForeColor = Color.FromArgb(70, 76, 82);
            this.lblRounds.Location = new Point(24, 98);
            this.lblRounds.Name = "lblRounds";
            this.lblRounds.Size = new Size(60, 20);
            this.lblRounds.TabIndex = 2;
            this.lblRounds.Text = "循环轮数";
            // 
            // txtRounds
            // 
            this.txtRounds.Font = new Font("Consolas", 13F);
            this.txtRounds.Location = new Point(24, 120);
            this.txtRounds.Name = "txtRounds";
            this.txtRounds.Size = new Size(170, 34);
            this.txtRounds.TabIndex = 3;
            this.txtRounds.TextAlign = HorizontalAlignment.Center;
            this.txtRounds.TextChanged += this.TxtRounds_TextChanged;
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.ForeColor = Color.FromArgb(95, 101, 107);
            this.lblUnit.Location = new Point(202, 127);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new Size(20, 20);
            this.lblUnit.TabIndex = 4;
            this.lblUnit.Text = "轮";
            // 
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Font = new Font("Microsoft YaHei UI", 8.5F);
            this.lblRange.ForeColor = Color.FromArgb(150, 155, 160);
            this.lblRange.Location = new Point(236, 128);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new Size(151, 18);
            this.lblRange.TabIndex = 5;
            this.lblRange.Text = "取值范围 1 ~ 1,000,000";
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = Color.FromArgb(240, 247, 255);
            this.pnlTotal.Controls.Add(this.lblTotal);
            this.pnlTotal.Controls.Add(this.lblTotalSub);
            this.pnlTotal.Location = new Point(24, 166);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new Size(596, 62);
            this.pnlTotal.TabIndex = 6;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(11, 92, 173);
            this.lblTotal.Location = new Point(14, 8);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new Size(568, 26);
            this.lblTotal.TabIndex = 0;
            // 
            // lblTotalSub
            // 
            this.lblTotalSub.ForeColor = Color.FromArgb(95, 101, 107);
            this.lblTotalSub.Location = new Point(14, 34);
            this.lblTotalSub.Name = "lblTotalSub";
            this.lblTotalSub.Size = new Size(568, 20);
            this.lblTotalSub.TabIndex = 1;
            // 
            // lblScope
            // 
            this.lblScope.AutoSize = true;
            this.lblScope.ForeColor = Color.FromArgb(70, 76, 82);
            this.lblScope.Location = new Point(24, 246);
            this.lblScope.Name = "lblScope";
            this.lblScope.Size = new Size(60, 20);
            this.lblScope.TabIndex = 7;
            this.lblScope.Text = "测试范围";
            // 
            // cboScope
            // 
            this.cboScope.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboScope.Location = new Point(24, 268);
            this.cboScope.Name = "cboScope";
            this.cboScope.Size = new Size(596, 30);
            this.cboScope.TabIndex = 8;
            this.cboScope.SelectedIndexChanged += this.CboScope_SelectedIndexChanged;
            // 
            // lblNote
            // 
            this.lblNote.Font = new Font("Microsoft YaHei UI", 8.5F);
            this.lblNote.ForeColor = Color.FromArgb(120, 126, 132);
            this.lblNote.Location = new Point(24, 302);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new Size(596, 40);
            this.lblNote.TabIndex = 9;
            // 
            // lblHint
            // 
            this.lblHint.Font = new Font("Microsoft YaHei UI", 8.5F);
            this.lblHint.ForeColor = Color.FromArgb(150, 155, 160);
            this.lblHint.Location = new Point(24, 348);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(596, 20);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "点「确认」开始测试；点「取消」返回，不会开测，也不清上一轮结果。";
            // 
            // btnOk
            // 
            this.btnOk.BackColor = Color.FromArgb(0, 120, 212);
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatStyle = FlatStyle.Flat;
            this.btnOk.ForeColor = Color.White;
            this.btnOk.Location = new Point(510, 382);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new Size(110, 38);
            this.btnOk.TabIndex = 11;
            this.btnOk.Text = "确认";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += this.BtnOk_Click;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = Color.FromArgb(240, 242, 245);
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 215);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Location = new Point(390, 382);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(110, 38);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // CountInputForm
            // 
            this.AcceptButton = this.btnOk;
            this.BackColor = Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(648, 444);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.lblRounds);
            this.Controls.Add(this.txtRounds);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.lblRange);
            this.Controls.Add(this.pnlTotal);
            this.Controls.Add(this.lblScope);
            this.Controls.Add(this.cboScope);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CountInputForm";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "测试2 · 循环轮数";
            this.pnlTotal.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDesc;
        private Label lblRounds;
        private TextBox txtRounds;
        private Label lblUnit;
        private Label lblRange;
        private Panel pnlTotal;
        private Label lblTotal;
        private Label lblTotalSub;
        private Label lblScope;
        private ComboBox cboScope;
        private Label lblNote;
        private Label lblHint;
        private Button btnOk;
        private Button btnCancel;
    }
}
