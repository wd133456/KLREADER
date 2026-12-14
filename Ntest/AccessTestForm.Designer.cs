using System.Drawing;
using System.Windows.Forms;

namespace KLReader.Ntest
{
    partial class AccessTestForm
    {
        /// <summary>设计器所需容器。</summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改此方法的内容。
        /// 按钮统一用 AutoSize，宽度跟随文字，125% 缩放或换字体都不会截断标题。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.top = new Panel();
            this.groups = new FlowLayoutPanel();
            this.grpDhcp = new TableLayoutPanel();
            this.grpDhcpFlow = new FlowLayoutPanel();
            this.btnDhcp = new Button();
            this.btnWeb = new Button();
            this.lampDhcp = new Label();
            this.grpDhcpCap = new Label();
            this.grpIp = new TableLayoutPanel();
            this.grpIpFlow = new FlowLayoutPanel();
            this.btnDhcpLeases = new Button();
            this.btnScan = new Button();
            this.btnManual = new Button();
            this.btnListen = new Button();
            this.lampListen = new Label();
            this.grpIpCap = new Label();
            this.grpDiscover = new TableLayoutPanel();
            this.grpDiscoverFlow = new FlowLayoutPanel();
            this.btnPing = new Button();
            this.btnMdns = new Button();
            this.btnNeighbor = new Button();
            this.btnComprehensive = new Button();
            this.grpDiscoverCap = new Label();
            this.grpResult = new TableLayoutPanel();
            this.grpResultFlow = new FlowLayoutPanel();
            this.btnClearResults = new Button();
            this.btnSaveResult = new Button();
            this.grpResultCap = new Label();
            this.tabs = new TabControl();
            this.pageIp = new TabPage();
            this.grid = new DataGridView();
            this.colIp = new DataGridViewTextBoxColumn();
            this.colMac = new DataGridViewTextBoxColumn();
            this.colHost = new DataGridViewTextBoxColumn();
            this.colInfo = new DataGridViewTextBoxColumn();
            this.colPing = new DataGridViewTextBoxColumn();
            this.colListen = new DataGridViewTextBoxColumn();
            this.colProbe = new DataGridViewTextBoxColumn();
            this.pageResult = new TabPage();
            this.resultLayout = new TableLayoutPanel();
            this.info = new Label();
            this.summary = new Label();
            this.resultGrid = new DataGridView();
            this.colProto = new DataGridViewTextBoxColumn();
            this.colSent = new DataGridViewTextBoxColumn();
            this.colRecv = new DataGridViewTextBoxColumn();
            this.colResult = new DataGridViewTextBoxColumn();
            this.colState = new DataGridViewTextBoxColumn();
            this.status = new StatusStrip();
            this.statusLabel = new ToolStripStatusLabel();
            this.progress = new ToolStripProgressBar();
            this.statusSpring = new ToolStripStatusLabel();
            this.statusText = new ToolStripStatusLabel();
            this.menu = new ContextMenuStrip(this.components);
            this.tip = new ToolTip(this.components);
            this.top.SuspendLayout();
            this.groups.SuspendLayout();
            this.grpDhcp.SuspendLayout();
            this.grpDhcpFlow.SuspendLayout();
            this.grpIp.SuspendLayout();
            this.grpIpFlow.SuspendLayout();
            this.grpDiscover.SuspendLayout();
            this.grpDiscoverFlow.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.grpResultFlow.SuspendLayout();
            this.tabs.SuspendLayout();
            this.pageIp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.pageResult.SuspendLayout();
            this.resultLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultGrid)).BeginInit();
            this.status.SuspendLayout();
            this.SuspendLayout();
            // 
            // top
            // 
            this.top.BackColor = Color.FromArgb(238, 241, 245);
            this.top.Controls.Add(this.groups);
            this.top.Dock = DockStyle.Top;
            this.top.Location = new Point(0, 0);
            this.top.Name = "top";
            this.top.Padding = new Padding(6, 6, 6, 2);
            this.top.Size = new Size(1360, 196);
            this.top.TabIndex = 2;
            // 
            // groups
            // 
            this.groups.BackColor = Color.FromArgb(238, 241, 245);
            this.groups.Controls.Add(this.grpDhcp);
            this.groups.Controls.Add(this.grpIp);
            this.groups.Controls.Add(this.grpDiscover);
            this.groups.Controls.Add(this.grpResult);
            this.groups.Dock = DockStyle.Fill;
            this.groups.FlowDirection = FlowDirection.LeftToRight;
            this.groups.Location = new Point(6, 6);
            this.groups.Name = "groups";
            this.groups.Padding = new Padding(0);
            this.groups.Size = new Size(1348, 188);
            this.groups.TabIndex = 0;
            this.groups.WrapContents = true;
            // 
            // grpDhcp
            // 
            this.grpDhcp.AutoSize = true;
            this.grpDhcp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpDhcp.MinimumSize = new Size(0, 92);
            this.grpDhcp.BackColor = Color.White;
            this.grpDhcp.ColumnCount = 1;
            this.grpDhcp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.grpDhcp.Controls.Add(this.grpDhcpFlow, 0, 0);
            this.grpDhcp.Controls.Add(this.grpDhcpCap, 0, 1);
            this.grpDhcp.Location = new Point(0, 0);
            this.grpDhcp.Margin = new Padding(0, 0, 10, 0);
            this.grpDhcp.Name = "grpDhcp";
            this.grpDhcp.RowCount = 2;
            this.grpDhcp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.grpDhcp.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.grpDhcp.Size = new Size(196, 92);
            this.grpDhcp.TabIndex = 0;
            // 
            // grpDhcpFlow
            // 
            this.grpDhcpFlow.AutoSize = true;
            this.grpDhcpFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpDhcpFlow.Controls.Add(this.btnDhcp);
            this.grpDhcpFlow.Controls.Add(this.btnWeb);
            this.grpDhcpFlow.Controls.Add(this.lampDhcp);
            this.grpDhcpFlow.Dock = DockStyle.Fill;
            this.grpDhcpFlow.FlowDirection = FlowDirection.LeftToRight;
            this.grpDhcpFlow.Location = new Point(0, 0);
            this.grpDhcpFlow.Margin = new Padding(0);
            this.grpDhcpFlow.Name = "grpDhcpFlow";
            this.grpDhcpFlow.Padding = new Padding(6, 8, 4, 0);
            this.grpDhcpFlow.Size = new Size(196, 68);
            this.grpDhcpFlow.TabIndex = 0;
            this.grpDhcpFlow.WrapContents = false;
            // 
            // btnDhcp
            // 
            this.btnDhcp.AutoSize = true;
            this.btnDhcp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnDhcp.BackColor = Color.FromArgb(244, 248, 252);
            this.btnDhcp.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnDhcp.FlatStyle = FlatStyle.Flat;
            this.btnDhcp.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnDhcp.Location = new Point(6, 8);
            this.btnDhcp.Margin = new Padding(0, 0, 6, 0);
            this.btnDhcp.MinimumSize = new Size(0, 34);
            this.btnDhcp.Name = "btnDhcp";
            this.btnDhcp.Padding = new Padding(10, 0, 10, 0);
            this.btnDhcp.Size = new Size(120, 34);
            this.btnDhcp.TabIndex = 0;
            this.btnDhcp.Text = "启动DHCP服务";
            this.btnDhcp.UseVisualStyleBackColor = false;
            this.btnDhcp.Click += this.BtnDhcp_Click;
            // 
            // btnWeb
            // 
            this.btnWeb.AutoSize = true;
            this.btnWeb.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnWeb.BackColor = Color.FromArgb(244, 248, 252);
            this.btnWeb.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnWeb.FlatStyle = FlatStyle.Flat;
            this.btnWeb.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnWeb.Location = new Point(132, 8);
            this.btnWeb.Margin = new Padding(0, 0, 6, 0);
            this.btnWeb.MinimumSize = new Size(0, 34);
            this.btnWeb.Name = "btnWeb";
            this.btnWeb.Padding = new Padding(10, 0, 10, 0);
            this.btnWeb.Size = new Size(88, 34);
            this.btnWeb.TabIndex = 1;
            this.btnWeb.Text = "管理页面";
            this.btnWeb.UseVisualStyleBackColor = false;
            this.btnWeb.Click += this.BtnWeb_Click;
            // 
            // lampDhcp
            // 
            this.lampDhcp.BackColor = Color.Gray;
            this.lampDhcp.Location = new Point(226, 20);
            this.lampDhcp.Margin = new Padding(6, 12, 2, 0);
            this.lampDhcp.Name = "lampDhcp";
            this.lampDhcp.Size = new Size(12, 12);
            this.lampDhcp.TabIndex = 2;
            // 
            // grpDhcpCap
            // 
            this.grpDhcpCap.BackColor = Color.FromArgb(232, 238, 246);
            this.grpDhcpCap.Dock = DockStyle.Fill;
            this.grpDhcpCap.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.grpDhcpCap.ForeColor = Color.FromArgb(36, 80, 140);
            this.grpDhcpCap.Location = new Point(0, 68);
            this.grpDhcpCap.Margin = new Padding(0);
            this.grpDhcpCap.Name = "grpDhcpCap";
            this.grpDhcpCap.Size = new Size(196, 24);
            this.grpDhcpCap.TabIndex = 1;
            this.grpDhcpCap.Text = "DHCP 服务";
            this.grpDhcpCap.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpIp
            // 
            this.grpIp.AutoSize = true;
            this.grpIp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpIp.MinimumSize = new Size(0, 92);
            this.grpIp.BackColor = Color.White;
            this.grpIp.ColumnCount = 1;
            this.grpIp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.grpIp.Controls.Add(this.grpIpFlow, 0, 0);
            this.grpIp.Controls.Add(this.grpIpCap, 0, 1);
            this.grpIp.Location = new Point(206, 0);
            this.grpIp.Margin = new Padding(0, 0, 10, 0);
            this.grpIp.Name = "grpIp";
            this.grpIp.RowCount = 2;
            this.grpIp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.grpIp.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.grpIp.Size = new Size(470, 92);
            this.grpIp.TabIndex = 1;
            // 
            // grpIpFlow
            // 
            this.grpIpFlow.AutoSize = true;
            this.grpIpFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpIpFlow.Controls.Add(this.btnDhcpLeases);
            this.grpIpFlow.Controls.Add(this.btnScan);
            this.grpIpFlow.Controls.Add(this.btnManual);
            this.grpIpFlow.Controls.Add(this.btnListen);
            this.grpIpFlow.Controls.Add(this.lampListen);
            this.grpIpFlow.Dock = DockStyle.Fill;
            this.grpIpFlow.FlowDirection = FlowDirection.LeftToRight;
            this.grpIpFlow.Location = new Point(0, 0);
            this.grpIpFlow.Margin = new Padding(0);
            this.grpIpFlow.Name = "grpIpFlow";
            this.grpIpFlow.Padding = new Padding(6, 8, 4, 0);
            this.grpIpFlow.Size = new Size(470, 68);
            this.grpIpFlow.TabIndex = 0;
            this.grpIpFlow.WrapContents = false;
            // 
            // btnDhcpLeases
            // 
            this.btnDhcpLeases.AutoSize = true;
            this.btnDhcpLeases.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnDhcpLeases.BackColor = Color.FromArgb(244, 248, 252);
            this.btnDhcpLeases.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnDhcpLeases.FlatStyle = FlatStyle.Flat;
            this.btnDhcpLeases.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnDhcpLeases.Location = new Point(6, 8);
            this.btnDhcpLeases.Margin = new Padding(0, 0, 6, 0);
            this.btnDhcpLeases.MinimumSize = new Size(0, 34);
            this.btnDhcpLeases.Name = "btnDhcpLeases";
            this.btnDhcpLeases.Padding = new Padding(10, 0, 10, 0);
            this.btnDhcpLeases.Size = new Size(140, 34);
            this.btnDhcpLeases.TabIndex = 0;
            this.btnDhcpLeases.Text = "获取IP列表(DHCP)";
            this.btnDhcpLeases.UseVisualStyleBackColor = false;
            this.btnDhcpLeases.Click += this.BtnDhcpLeases_Click;
            // 
            // btnScan
            // 
            this.btnScan.AutoSize = true;
            this.btnScan.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnScan.BackColor = Color.FromArgb(244, 248, 252);
            this.btnScan.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnScan.FlatStyle = FlatStyle.Flat;
            this.btnScan.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnScan.Location = new Point(152, 8);
            this.btnScan.Margin = new Padding(0, 0, 6, 0);
            this.btnScan.MinimumSize = new Size(0, 34);
            this.btnScan.Name = "btnScan";
            this.btnScan.Padding = new Padding(10, 0, 10, 0);
            this.btnScan.Size = new Size(112, 34);
            this.btnScan.TabIndex = 1;
            this.btnScan.Text = "自动扫描IP";
            this.btnScan.UseVisualStyleBackColor = false;
            this.btnScan.Click += this.BtnScan_Click;
            // 
            // btnManual
            // 
            this.btnManual.AutoSize = true;
            this.btnManual.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnManual.BackColor = Color.FromArgb(244, 248, 252);
            this.btnManual.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnManual.FlatStyle = FlatStyle.Flat;
            this.btnManual.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnManual.Location = new Point(270, 8);
            this.btnManual.Margin = new Padding(0, 0, 6, 0);
            this.btnManual.MinimumSize = new Size(0, 34);
            this.btnManual.Name = "btnManual";
            this.btnManual.Padding = new Padding(10, 0, 10, 0);
            this.btnManual.Size = new Size(100, 34);
            this.btnManual.TabIndex = 2;
            this.btnManual.Text = "手动输入IP";
            this.btnManual.UseVisualStyleBackColor = false;
            this.btnManual.Click += this.BtnManual_Click;
            // 
            // btnListen
            // 
            this.btnListen.AutoSize = true;
            this.btnListen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnListen.BackColor = Color.FromArgb(244, 248, 252);
            this.btnListen.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnListen.FlatStyle = FlatStyle.Flat;
            this.btnListen.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnListen.Location = new Point(376, 8);
            this.btnListen.Margin = new Padding(0, 0, 6, 0);
            this.btnListen.MinimumSize = new Size(0, 34);
            this.btnListen.Name = "btnListen";
            this.btnListen.Padding = new Padding(10, 0, 10, 0);
            this.btnListen.Size = new Size(118, 34);
            this.btnListen.TabIndex = 3;
            this.btnListen.Text = "监听网络邻居";
            this.btnListen.UseVisualStyleBackColor = false;
            this.btnListen.Click += this.BtnListen_Click;
            // 
            // lampListen
            // 
            this.lampListen.BackColor = Color.Gray;
            this.lampListen.Location = new Point(500, 20);
            this.lampListen.Margin = new Padding(6, 12, 2, 0);
            this.lampListen.Name = "lampListen";
            this.lampListen.Size = new Size(12, 12);
            this.lampListen.TabIndex = 4;
            // 
            // grpIpCap
            // 
            this.grpIpCap.BackColor = Color.FromArgb(232, 238, 246);
            this.grpIpCap.Dock = DockStyle.Fill;
            this.grpIpCap.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.grpIpCap.ForeColor = Color.FromArgb(36, 80, 140);
            this.grpIpCap.Location = new Point(0, 68);
            this.grpIpCap.Margin = new Padding(0);
            this.grpIpCap.Name = "grpIpCap";
            this.grpIpCap.Size = new Size(470, 24);
            this.grpIpCap.TabIndex = 1;
            this.grpIpCap.Text = "IP 获取";
            this.grpIpCap.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDiscover
            // 
            this.grpDiscover.AutoSize = true;
            this.grpDiscover.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpDiscover.MinimumSize = new Size(0, 92);
            this.grpDiscover.BackColor = Color.White;
            this.grpDiscover.ColumnCount = 1;
            this.grpDiscover.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.grpDiscover.Controls.Add(this.grpDiscoverFlow, 0, 0);
            this.grpDiscover.Controls.Add(this.grpDiscoverCap, 0, 1);
            this.grpDiscover.Location = new Point(686, 0);
            this.grpDiscover.Margin = new Padding(0, 0, 10, 0);
            this.grpDiscover.Name = "grpDiscover";
            this.grpDiscover.RowCount = 2;
            this.grpDiscover.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.grpDiscover.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.grpDiscover.Size = new Size(394, 92);
            this.grpDiscover.TabIndex = 2;
            // 
            // grpDiscoverFlow
            // 
            this.grpDiscoverFlow.AutoSize = true;
            this.grpDiscoverFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpDiscoverFlow.Controls.Add(this.btnPing);
            this.grpDiscoverFlow.Controls.Add(this.btnMdns);
            this.grpDiscoverFlow.Controls.Add(this.btnNeighbor);
            this.grpDiscoverFlow.Controls.Add(this.btnComprehensive);
            this.grpDiscoverFlow.Dock = DockStyle.Fill;
            this.grpDiscoverFlow.FlowDirection = FlowDirection.LeftToRight;
            this.grpDiscoverFlow.Location = new Point(0, 0);
            this.grpDiscoverFlow.Margin = new Padding(0);
            this.grpDiscoverFlow.Name = "grpDiscoverFlow";
            this.grpDiscoverFlow.Padding = new Padding(6, 8, 4, 0);
            this.grpDiscoverFlow.Size = new Size(394, 68);
            this.grpDiscoverFlow.TabIndex = 0;
            this.grpDiscoverFlow.WrapContents = false;
            // 
            // btnPing
            // 
            this.btnPing.AutoSize = true;
            this.btnPing.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnPing.BackColor = Color.FromArgb(244, 248, 252);
            this.btnPing.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnPing.FlatStyle = FlatStyle.Flat;
            this.btnPing.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnPing.Location = new Point(6, 8);
            this.btnPing.Margin = new Padding(0, 0, 6, 0);
            this.btnPing.MinimumSize = new Size(0, 34);
            this.btnPing.Name = "btnPing";
            this.btnPing.Padding = new Padding(10, 0, 10, 0);
            this.btnPing.Size = new Size(92, 34);
            this.btnPing.TabIndex = 0;
            this.btnPing.Text = "PING测试";
            this.btnPing.UseVisualStyleBackColor = false;
            this.btnPing.Click += this.BtnPing_Click;
            // 
            // btnMdns
            // 
            this.btnMdns.AutoSize = true;
            this.btnMdns.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnMdns.BackColor = Color.FromArgb(244, 248, 252);
            this.btnMdns.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnMdns.FlatStyle = FlatStyle.Flat;
            this.btnMdns.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnMdns.Location = new Point(104, 8);
            this.btnMdns.Margin = new Padding(0, 0, 6, 0);
            this.btnMdns.MinimumSize = new Size(0, 34);
            this.btnMdns.Name = "btnMdns";
            this.btnMdns.Padding = new Padding(10, 0, 10, 0);
            this.btnMdns.Size = new Size(100, 34);
            this.btnMdns.TabIndex = 1;
            this.btnMdns.Text = "mDNS测试";
            this.btnMdns.UseVisualStyleBackColor = false;
            this.btnMdns.Click += this.BtnMdns_Click;
            // 
            // btnNeighbor
            // 
            this.btnNeighbor.AutoSize = true;
            this.btnNeighbor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnNeighbor.BackColor = Color.FromArgb(244, 248, 252);
            this.btnNeighbor.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnNeighbor.FlatStyle = FlatStyle.Flat;
            this.btnNeighbor.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnNeighbor.Location = new Point(210, 8);
            this.btnNeighbor.Margin = new Padding(0, 0, 6, 0);
            this.btnNeighbor.MinimumSize = new Size(0, 34);
            this.btnNeighbor.Name = "btnNeighbor";
            this.btnNeighbor.Padding = new Padding(10, 0, 10, 0);
            this.btnNeighbor.Size = new Size(118, 34);
            this.btnNeighbor.TabIndex = 2;
            this.btnNeighbor.Text = "探测网络邻居";
            this.btnNeighbor.UseVisualStyleBackColor = false;
            this.btnNeighbor.Click += this.BtnNeighbor_Click;
            // 
            // btnComprehensive
            // 
            this.btnComprehensive.AutoSize = true;
            this.btnComprehensive.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnComprehensive.BackColor = Color.FromArgb(244, 248, 252);
            this.btnComprehensive.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnComprehensive.FlatStyle = FlatStyle.Flat;
            this.btnComprehensive.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnComprehensive.Location = new Point(334, 8);
            this.btnComprehensive.Margin = new Padding(0, 0, 6, 0);
            this.btnComprehensive.MinimumSize = new Size(0, 34);
            this.btnComprehensive.Name = "btnComprehensive";
            this.btnComprehensive.Padding = new Padding(10, 0, 10, 0);
            this.btnComprehensive.Size = new Size(92, 34);
            this.btnComprehensive.TabIndex = 3;
            this.btnComprehensive.Text = "综合测试";
            this.btnComprehensive.UseVisualStyleBackColor = false;
            this.btnComprehensive.Click += this.BtnComprehensive_Click;
            // 
            // grpDiscoverCap
            // 
            this.grpDiscoverCap.BackColor = Color.FromArgb(232, 238, 246);
            this.grpDiscoverCap.Dock = DockStyle.Fill;
            this.grpDiscoverCap.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.grpDiscoverCap.ForeColor = Color.FromArgb(36, 80, 140);
            this.grpDiscoverCap.Location = new Point(0, 68);
            this.grpDiscoverCap.Margin = new Padding(0);
            this.grpDiscoverCap.Name = "grpDiscoverCap";
            this.grpDiscoverCap.Size = new Size(394, 24);
            this.grpDiscoverCap.TabIndex = 1;
            this.grpDiscoverCap.Text = "发现和测试";
            this.grpDiscoverCap.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpResult
            // 
            this.grpResult.AutoSize = true;
            this.grpResult.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpResult.MinimumSize = new Size(0, 92);
            this.grpResult.BackColor = Color.White;
            this.grpResult.ColumnCount = 1;
            this.grpResult.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.grpResult.Controls.Add(this.grpResultFlow, 0, 0);
            this.grpResult.Controls.Add(this.grpResultCap, 0, 1);
            this.grpResult.Location = new Point(1090, 0);
            this.grpResult.Margin = new Padding(0, 0, 10, 0);
            this.grpResult.Name = "grpResult";
            this.grpResult.RowCount = 2;
            this.grpResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.grpResult.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.grpResult.Size = new Size(196, 92);
            this.grpResult.TabIndex = 3;
            // 
            // grpResultFlow
            // 
            this.grpResultFlow.AutoSize = true;
            this.grpResultFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.grpResultFlow.Controls.Add(this.btnClearResults);
            this.grpResultFlow.Controls.Add(this.btnSaveResult);
            this.grpResultFlow.Dock = DockStyle.Fill;
            this.grpResultFlow.FlowDirection = FlowDirection.LeftToRight;
            this.grpResultFlow.Location = new Point(0, 0);
            this.grpResultFlow.Margin = new Padding(0);
            this.grpResultFlow.Name = "grpResultFlow";
            this.grpResultFlow.Padding = new Padding(6, 8, 4, 0);
            this.grpResultFlow.Size = new Size(196, 68);
            this.grpResultFlow.TabIndex = 0;
            this.grpResultFlow.WrapContents = false;
            // 
            // btnClearResults
            // 
            this.btnClearResults.AutoSize = true;
            this.btnClearResults.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnClearResults.BackColor = Color.FromArgb(244, 248, 252);
            this.btnClearResults.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnClearResults.FlatStyle = FlatStyle.Flat;
            this.btnClearResults.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnClearResults.Location = new Point(6, 8);
            this.btnClearResults.Margin = new Padding(0, 0, 6, 0);
            this.btnClearResults.MinimumSize = new Size(0, 34);
            this.btnClearResults.Name = "btnClearResults";
            this.btnClearResults.Padding = new Padding(10, 0, 10, 0);
            this.btnClearResults.Size = new Size(88, 34);
            this.btnClearResults.TabIndex = 0;
            this.btnClearResults.Text = "清空结果";
            this.btnClearResults.UseVisualStyleBackColor = false;
            this.btnClearResults.Click += this.BtnClearResults_Click;
            // 
            // btnSaveResult
            // 
            this.btnSaveResult.AutoSize = true;
            this.btnSaveResult.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnSaveResult.BackColor = Color.FromArgb(244, 248, 252);
            this.btnSaveResult.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 212);
            this.btnSaveResult.FlatStyle = FlatStyle.Flat;
            this.btnSaveResult.ForeColor = Color.FromArgb(36, 48, 63);
            this.btnSaveResult.Location = new Point(100, 8);
            this.btnSaveResult.Margin = new Padding(0, 0, 6, 0);
            this.btnSaveResult.MinimumSize = new Size(0, 34);
            this.btnSaveResult.Name = "btnSaveResult";
            this.btnSaveResult.Padding = new Padding(10, 0, 10, 0);
            this.btnSaveResult.Size = new Size(88, 34);
            this.btnSaveResult.TabIndex = 1;
            this.btnSaveResult.Text = "保存结果";
            this.btnSaveResult.UseVisualStyleBackColor = false;
            this.btnSaveResult.Click += this.BtnSaveResult_Click;
            // 
            // grpResultCap
            // 
            this.grpResultCap.BackColor = Color.FromArgb(232, 238, 246);
            this.grpResultCap.Dock = DockStyle.Fill;
            this.grpResultCap.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.grpResultCap.ForeColor = Color.FromArgb(36, 80, 140);
            this.grpResultCap.Location = new Point(0, 68);
            this.grpResultCap.Margin = new Padding(0);
            this.grpResultCap.Name = "grpResultCap";
            this.grpResultCap.Size = new Size(196, 24);
            this.grpResultCap.TabIndex = 1;
            this.grpResultCap.Text = "结果";
            this.grpResultCap.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.pageIp);
            this.tabs.Controls.Add(this.pageResult);
            this.tabs.Dock = DockStyle.Fill;
            this.tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            this.tabs.Location = new Point(0, 112);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new Size(1360, 686);
            this.tabs.TabIndex = 0;
            this.tabs.DrawItem += this.Tabs_DrawItem;
            // 
            // pageIp
            // 
            this.pageIp.BackColor = Color.White;
            this.pageIp.Controls.Add(this.grid);
            this.pageIp.Location = new Point(4, 26);
            this.pageIp.Name = "pageIp";
            this.pageIp.Padding = new Padding(3);
            this.pageIp.Size = new Size(1352, 656);
            this.pageIp.TabIndex = 0;
            this.pageIp.Text = "IP列表";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = Color.White;
            this.grid.ColumnHeadersHeight = 30;
            this.grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new DataGridViewColumn[] {
            this.colIp,
            this.colMac,
            this.colHost,
            this.colInfo,
            this.colPing,
            this.colListen,
            this.colProbe});
            this.grid.ContextMenuStrip = this.menu;
            this.grid.Dock = DockStyle.Fill;
            this.grid.Location = new Point(3, 3);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 26;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new Size(1346, 650);
            this.grid.TabIndex = 0;
            this.grid.CellDoubleClick += this.Grid_CellDoubleClick;
            this.grid.CellMouseDown += this.GridCellMouseDown;
            this.grid.ColumnHeaderMouseClick += this.Grid_ColumnHeaderMouseClick;
            // 
            // colIp
            // 
            this.colIp.HeaderText = "IP地址";
            this.colIp.MinimumWidth = 8;
            this.colIp.Name = "colIp";
            this.colIp.ReadOnly = true;
            this.colIp.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colIp.Width = 180;
            // 
            // colMac
            // 
            this.colMac.HeaderText = "MAC地址";
            this.colMac.MinimumWidth = 8;
            this.colMac.Name = "colMac";
            this.colMac.ReadOnly = true;
            this.colMac.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colMac.Width = 180;
            // 
            // colHost
            // 
            this.colHost.HeaderText = "主机名·位号";
            this.colHost.MinimumWidth = 8;
            this.colHost.Name = "colHost";
            this.colHost.ReadOnly = true;
            this.colHost.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colHost.Width = 180;
            // 
            // colInfo
            // 
            this.colInfo.HeaderText = "设备信息";
            this.colInfo.MinimumWidth = 8;
            this.colInfo.Name = "colInfo";
            this.colInfo.ReadOnly = true;
            this.colInfo.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colInfo.Width = 180;
            // 
            // colPing
            // 
            this.colPing.HeaderText = "PING测试结果";
            this.colPing.MinimumWidth = 8;
            this.colPing.Name = "colPing";
            this.colPing.ReadOnly = true;
            this.colPing.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colPing.Width = 180;
            // 
            // colListen
            // 
            this.colListen.HeaderText = "监听结果";
            this.colListen.MinimumWidth = 8;
            this.colListen.Name = "colListen";
            this.colListen.ReadOnly = true;
            this.colListen.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colListen.Width = 180;
            // 
            // colProbe
            // 
            this.colProbe.HeaderText = "探测结果";
            this.colProbe.MinimumWidth = 8;
            this.colProbe.Name = "colProbe";
            this.colProbe.ReadOnly = true;
            this.colProbe.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colProbe.Width = 180;
            // 
            // pageResult
            // 
            this.pageResult.BackColor = Color.White;
            this.pageResult.Controls.Add(this.resultLayout);
            this.pageResult.Location = new Point(4, 26);
            this.pageResult.Name = "pageResult";
            this.pageResult.Padding = new Padding(3);
            this.pageResult.Size = new Size(1352, 656);
            this.pageResult.TabIndex = 1;
            this.pageResult.Text = "综合测试结果";
            // 
            // resultLayout
            // 
            this.resultLayout.ColumnCount = 1;
            this.resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.resultLayout.Controls.Add(this.info, 0, 0);
            this.resultLayout.Controls.Add(this.summary, 0, 1);
            this.resultLayout.Controls.Add(this.resultGrid, 0, 2);
            this.resultLayout.Dock = DockStyle.Fill;
            this.resultLayout.Location = new Point(3, 3);
            this.resultLayout.Name = "resultLayout";
            this.resultLayout.Padding = new Padding(9, 7, 9, 9);
            this.resultLayout.RowCount = 3;
            this.resultLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.resultLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.resultLayout.Size = new Size(1346, 650);
            this.resultLayout.TabIndex = 0;
            // 
            // info
            // 
            this.info.Dock = DockStyle.Fill;
            this.info.Location = new Point(12, 10);
            this.info.Name = "info";
            this.info.Size = new Size(1325, 22);
            this.info.TabIndex = 0;
            this.info.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // summary
            // 
            this.summary.Dock = DockStyle.Fill;
            this.summary.Location = new Point(12, 38);
            this.summary.Name = "summary";
            this.summary.Size = new Size(1325, 42);
            this.summary.TabIndex = 1;
            // 
            // resultGrid
            // 
            this.resultGrid.AllowUserToAddRows = false;
            this.resultGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.resultGrid.BackgroundColor = Color.White;
            this.resultGrid.ColumnHeadersHeight = 30;
            this.resultGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.resultGrid.Columns.AddRange(new DataGridViewColumn[] {
            this.colProto,
            this.colSent,
            this.colRecv,
            this.colResult,
            this.colState});
            this.resultGrid.Dock = DockStyle.Fill;
            this.resultGrid.Location = new Point(12, 86);
            this.resultGrid.MultiSelect = false;
            this.resultGrid.Name = "resultGrid";
            this.resultGrid.ReadOnly = true;
            this.resultGrid.RowHeadersVisible = false;
            this.resultGrid.RowTemplate.Height = 26;
            this.resultGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.resultGrid.Size = new Size(1325, 552);
            this.resultGrid.TabIndex = 2;
            // 
            // colProto
            // 
            this.colProto.HeaderText = "协议/端口";
            this.colProto.MinimumWidth = 8;
            this.colProto.Name = "colProto";
            this.colProto.ReadOnly = true;
            this.colProto.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colProto.Width = 180;
            // 
            // colSent
            // 
            this.colSent.HeaderText = "发送报文内容";
            this.colSent.MinimumWidth = 8;
            this.colSent.Name = "colSent";
            this.colSent.ReadOnly = true;
            this.colSent.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colSent.Width = 220;
            // 
            // colRecv
            // 
            this.colRecv.HeaderText = "响应报文内容";
            this.colRecv.MinimumWidth = 8;
            this.colRecv.Name = "colRecv";
            this.colRecv.ReadOnly = true;
            this.colRecv.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colRecv.Width = 220;
            // 
            // colResult
            // 
            this.colResult.HeaderText = "测试结果";
            this.colResult.MinimumWidth = 8;
            this.colResult.Name = "colResult";
            this.colResult.ReadOnly = true;
            this.colResult.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colResult.Width = 140;
            // 
            // colState
            // 
            this.colState.HeaderText = "状态";
            this.colState.MinimumWidth = 8;
            this.colState.Name = "colState";
            this.colState.ReadOnly = true;
            this.colState.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colState.Width = 140;
            // 
            // status
            // 
            this.status.Items.AddRange(new ToolStripItem[] { this.statusLabel, this.progress, this.statusSpring, this.statusText });
            this.status.Location = new Point(0, 798);
            this.status.Name = "status";
            this.status.Size = new Size(1360, 22);
            this.status.TabIndex = 1;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new Size(32, 17);
            this.statusLabel.Text = "就绪";
            // 
            // progress
            // 
            this.progress.AutoSize = false;
            this.progress.Name = "progress";
            this.progress.Size = new Size(240, 16);
            this.progress.Visible = false;
            // 
            // statusSpring
            // 
            this.statusSpring.Name = "statusSpring";
            this.statusSpring.Size = new Size(1147, 17);
            this.statusSpring.Spring = true;
            // 
            // statusText
            // 
            this.statusText.Name = "statusText";
            this.statusText.Size = new Size(153, 17);
            this.statusText.Text = "KLReader 仪表接入测试";
            // 
            // menu
            // 
            this.menu.Name = "menu";
            this.menu.Size = new Size(181, 26);
            // 
            // AccessTestForm
            // 
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1360, 820);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.status);
            this.Controls.Add(this.top);
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.MinimumSize = new Size(1320, 700);
            this.Name = "AccessTestForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "仪表接入测试 - KLReader";
            this.top.ResumeLayout(false);
            this.groups.ResumeLayout(false);
            this.groups.PerformLayout();
            this.grpDhcp.ResumeLayout(false);
            this.grpDhcp.PerformLayout();
            this.grpDhcpFlow.ResumeLayout(false);
            this.grpDhcpFlow.PerformLayout();
            this.grpIp.ResumeLayout(false);
            this.grpIp.PerformLayout();
            this.grpIpFlow.ResumeLayout(false);
            this.grpIpFlow.PerformLayout();
            this.grpDiscover.ResumeLayout(false);
            this.grpDiscover.PerformLayout();
            this.grpDiscoverFlow.ResumeLayout(false);
            this.grpDiscoverFlow.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.grpResultFlow.ResumeLayout(false);
            this.grpResultFlow.PerformLayout();
            this.tabs.ResumeLayout(false);
            this.pageIp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.pageResult.ResumeLayout(false);
            this.resultLayout.ResumeLayout(false);
            this.resultLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultGrid)).EndInit();
            this.status.ResumeLayout(false);
            this.status.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel top;
        private FlowLayoutPanel groups;
        private TableLayoutPanel grpDhcp;
        private FlowLayoutPanel grpDhcpFlow;
        private Label grpDhcpCap;
        private Button btnDhcp;
        private Button btnWeb;
        private Label lampDhcp;
        private TableLayoutPanel grpIp;
        private FlowLayoutPanel grpIpFlow;
        private Label grpIpCap;
        private Button btnDhcpLeases;
        private Button btnScan;
        private Button btnManual;
        private Button btnListen;
        private Label lampListen;
        private TableLayoutPanel grpDiscover;
        private FlowLayoutPanel grpDiscoverFlow;
        private Label grpDiscoverCap;
        private Button btnPing;
        private Button btnMdns;
        private Button btnNeighbor;
        private Button btnComprehensive;
        private TableLayoutPanel grpResult;
        private FlowLayoutPanel grpResultFlow;
        private Label grpResultCap;
        private Button btnClearResults;
        private Button btnSaveResult;
        private TabControl tabs;
        private TabPage pageIp;
        private TabPage pageResult;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colIp;
        private DataGridViewTextBoxColumn colMac;
        private DataGridViewTextBoxColumn colHost;
        private DataGridViewTextBoxColumn colInfo;
        private DataGridViewTextBoxColumn colPing;
        private DataGridViewTextBoxColumn colListen;
        private DataGridViewTextBoxColumn colProbe;
        private TableLayoutPanel resultLayout;
        private Label info;
        private Label summary;
        private DataGridView resultGrid;
        private DataGridViewTextBoxColumn colProto;
        private DataGridViewTextBoxColumn colSent;
        private DataGridViewTextBoxColumn colRecv;
        private DataGridViewTextBoxColumn colResult;
        private DataGridViewTextBoxColumn colState;
        private StatusStrip status;
        private ToolStripStatusLabel statusLabel;
        private ToolStripProgressBar progress;
        private ToolStripStatusLabel statusSpring;
        private ToolStripStatusLabel statusText;
        private ContextMenuStrip menu;
        private ToolTip tip;
    }
}
