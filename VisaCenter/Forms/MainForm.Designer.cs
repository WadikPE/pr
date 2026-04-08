using System.Drawing;
using System.Windows.Forms;

namespace VisaCenter.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel headerPanel;
        private FlowLayoutPanel boardPanel;
        private Label logoLabel;
        private Label sectionTitleLabel;
        private Label userLabel;
        private TextBox searchTextBox;
        private ComboBox sourceFilterComboBox;
        private ComboBox visaFilterComboBox;
        private ComboBox managerFilterComboBox;
        private Button refreshButton;
        private Button addLeadButton;
        private Panel incomingStatPanel;
        private Panel activeStatPanel;
        private Panel wonStatPanel;
        private Panel lostStatPanel;
        private Label incomingStatLabel;
        private Label activeStatLabel;
        private Label wonStatLabel;
        private Label lostStatLabel;
        private Label incomingStatCaptionLabel;
        private Label activeStatCaptionLabel;
        private Label wonStatCaptionLabel;
        private Label lostStatCaptionLabel;
        private Panel homeNavPanel;
        private Panel funnelNavPanel;
        private Panel clientsNavPanel;
        private Panel docsNavPanel;
        private Panel reportsNavPanel;
        private Panel settingsNavPanel;
        private Panel exitNavPanel;
        private Label homeNavLabel;
        private Label funnelNavLabel;
        private Label clientsNavLabel;
        private Label docsNavLabel;
        private Label reportsNavLabel;
        private Label settingsNavLabel;
        private Label exitNavLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.logoLabel = new System.Windows.Forms.Label();
            this.homeNavPanel = new System.Windows.Forms.Panel();
            this.homeNavLabel = new System.Windows.Forms.Label();
            this.funnelNavPanel = new System.Windows.Forms.Panel();
            this.funnelNavLabel = new System.Windows.Forms.Label();
            this.clientsNavPanel = new System.Windows.Forms.Panel();
            this.clientsNavLabel = new System.Windows.Forms.Label();
            this.docsNavPanel = new System.Windows.Forms.Panel();
            this.docsNavLabel = new System.Windows.Forms.Label();
            this.reportsNavPanel = new System.Windows.Forms.Panel();
            this.reportsNavLabel = new System.Windows.Forms.Label();
            this.settingsNavPanel = new System.Windows.Forms.Panel();
            this.settingsNavLabel = new System.Windows.Forms.Label();
            this.exitNavPanel = new System.Windows.Forms.Panel();
            this.exitNavLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.sectionTitleLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.sourceFilterComboBox = new System.Windows.Forms.ComboBox();
            this.visaFilterComboBox = new System.Windows.Forms.ComboBox();
            this.managerFilterComboBox = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.addLeadButton = new System.Windows.Forms.Button();
            this.incomingStatPanel = new System.Windows.Forms.Panel();
            this.incomingStatLabel = new System.Windows.Forms.Label();
            this.incomingStatCaptionLabel = new System.Windows.Forms.Label();
            this.activeStatPanel = new System.Windows.Forms.Panel();
            this.activeStatLabel = new System.Windows.Forms.Label();
            this.activeStatCaptionLabel = new System.Windows.Forms.Label();
            this.wonStatPanel = new System.Windows.Forms.Panel();
            this.wonStatLabel = new System.Windows.Forms.Label();
            this.wonStatCaptionLabel = new System.Windows.Forms.Label();
            this.lostStatPanel = new System.Windows.Forms.Panel();
            this.lostStatLabel = new System.Windows.Forms.Label();
            this.lostStatCaptionLabel = new System.Windows.Forms.Label();
            this.boardPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.sidebarPanel.SuspendLayout();
            this.homeNavPanel.SuspendLayout();
            this.funnelNavPanel.SuspendLayout();
            this.clientsNavPanel.SuspendLayout();
            this.docsNavPanel.SuspendLayout();
            this.reportsNavPanel.SuspendLayout();
            this.settingsNavPanel.SuspendLayout();
            this.exitNavPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.incomingStatPanel.SuspendLayout();
            this.activeStatPanel.SuspendLayout();
            this.wonStatPanel.SuspendLayout();
            this.lostStatPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.sidebarPanel.Controls.Add(this.logoLabel);
            this.sidebarPanel.Controls.Add(this.homeNavPanel);
            this.sidebarPanel.Controls.Add(this.funnelNavPanel);
            this.sidebarPanel.Controls.Add(this.clientsNavPanel);
            this.sidebarPanel.Controls.Add(this.docsNavPanel);
            this.sidebarPanel.Controls.Add(this.reportsNavPanel);
            this.sidebarPanel.Controls.Add(this.settingsNavPanel);
            this.sidebarPanel.Controls.Add(this.exitNavPanel);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(250, 921);
            this.sidebarPanel.TabIndex = 0;
            // 
            // logoLabel
            // 
            this.logoLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.logoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.logoLabel.Location = new System.Drawing.Point(28, 26);
            this.logoLabel.Name = "logoLabel";
            this.logoLabel.Size = new System.Drawing.Size(190, 36);
            this.logoLabel.TabIndex = 0;
            this.logoLabel.Text = "ВизаЦентр";
            this.logoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // homeNavPanel
            // 
            this.homeNavPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.homeNavPanel.Controls.Add(this.homeNavLabel);
            this.homeNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.homeNavPanel.Location = new System.Drawing.Point(0, 110);
            this.homeNavPanel.Name = "homeNavPanel";
            this.homeNavPanel.Size = new System.Drawing.Size(220, 46);
            this.homeNavPanel.TabIndex = 1;
            this.homeNavPanel.Tag = "Главная";
            this.homeNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.homeNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // homeNavLabel
            // 
            this.homeNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.homeNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.homeNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.homeNavLabel.Location = new System.Drawing.Point(26, 0);
            this.homeNavLabel.Name = "homeNavLabel";
            this.homeNavLabel.Size = new System.Drawing.Size(170, 46);
            this.homeNavLabel.TabIndex = 0;
            this.homeNavLabel.Text = "Главная";
            this.homeNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // funnelNavPanel
            // 
            this.funnelNavPanel.BackColor = System.Drawing.Color.Transparent;
            this.funnelNavPanel.Controls.Add(this.funnelNavLabel);
            this.funnelNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.funnelNavPanel.Location = new System.Drawing.Point(0, 160);
            this.funnelNavPanel.Name = "funnelNavPanel";
            this.funnelNavPanel.Size = new System.Drawing.Size(220, 46);
            this.funnelNavPanel.TabIndex = 2;
            this.funnelNavPanel.Tag = "Воронка продаж";
            this.funnelNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.funnelNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // funnelNavLabel
            // 
            this.funnelNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.funnelNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.funnelNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.funnelNavLabel.Location = new System.Drawing.Point(26, 0);
            this.funnelNavLabel.Name = "funnelNavLabel";
            this.funnelNavLabel.Size = new System.Drawing.Size(170, 46);
            this.funnelNavLabel.TabIndex = 0;
            this.funnelNavLabel.Text = "Воронка продаж";
            this.funnelNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.funnelNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // clientsNavPanel
            // 
            this.clientsNavPanel.BackColor = System.Drawing.Color.Transparent;
            this.clientsNavPanel.Controls.Add(this.clientsNavLabel);
            this.clientsNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clientsNavPanel.Location = new System.Drawing.Point(0, 210);
            this.clientsNavPanel.Name = "clientsNavPanel";
            this.clientsNavPanel.Size = new System.Drawing.Size(220, 46);
            this.clientsNavPanel.TabIndex = 3;
            this.clientsNavPanel.Tag = "Клиенты";
            this.clientsNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.clientsNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // clientsNavLabel
            // 
            this.clientsNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clientsNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clientsNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.clientsNavLabel.Location = new System.Drawing.Point(26, 0);
            this.clientsNavLabel.Name = "clientsNavLabel";
            this.clientsNavLabel.Size = new System.Drawing.Size(170, 46);
            this.clientsNavLabel.TabIndex = 0;
            this.clientsNavLabel.Text = "Клиенты";
            this.clientsNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.clientsNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // docsNavPanel
            // 
            this.docsNavPanel.BackColor = System.Drawing.Color.Transparent;
            this.docsNavPanel.Controls.Add(this.docsNavLabel);
            this.docsNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.docsNavPanel.Location = new System.Drawing.Point(0, 260);
            this.docsNavPanel.Name = "docsNavPanel";
            this.docsNavPanel.Size = new System.Drawing.Size(220, 46);
            this.docsNavPanel.TabIndex = 4;
            this.docsNavPanel.Tag = "Документы";
            this.docsNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.docsNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // docsNavLabel
            // 
            this.docsNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.docsNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.docsNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.docsNavLabel.Location = new System.Drawing.Point(26, 0);
            this.docsNavLabel.Name = "docsNavLabel";
            this.docsNavLabel.Size = new System.Drawing.Size(170, 46);
            this.docsNavLabel.TabIndex = 0;
            this.docsNavLabel.Text = "Документы";
            this.docsNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.docsNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // reportsNavPanel
            // 
            this.reportsNavPanel.BackColor = System.Drawing.Color.Transparent;
            this.reportsNavPanel.Controls.Add(this.reportsNavLabel);
            this.reportsNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.reportsNavPanel.Location = new System.Drawing.Point(0, 310);
            this.reportsNavPanel.Name = "reportsNavPanel";
            this.reportsNavPanel.Size = new System.Drawing.Size(220, 46);
            this.reportsNavPanel.TabIndex = 5;
            this.reportsNavPanel.Tag = "Отчеты";
            this.reportsNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.reportsNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // reportsNavLabel
            // 
            this.reportsNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.reportsNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.reportsNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.reportsNavLabel.Location = new System.Drawing.Point(26, 0);
            this.reportsNavLabel.Name = "reportsNavLabel";
            this.reportsNavLabel.Size = new System.Drawing.Size(170, 46);
            this.reportsNavLabel.TabIndex = 0;
            this.reportsNavLabel.Text = "Отчеты";
            this.reportsNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.reportsNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // settingsNavPanel
            // 
            this.settingsNavPanel.BackColor = System.Drawing.Color.Transparent;
            this.settingsNavPanel.Controls.Add(this.settingsNavLabel);
            this.settingsNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.settingsNavPanel.Location = new System.Drawing.Point(0, 826);
            this.settingsNavPanel.Name = "settingsNavPanel";
            this.settingsNavPanel.Size = new System.Drawing.Size(220, 46);
            this.settingsNavPanel.TabIndex = 6;
            this.settingsNavPanel.Tag = "Настройки";
            this.settingsNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.settingsNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // settingsNavLabel
            // 
            this.settingsNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.settingsNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.settingsNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.settingsNavLabel.Location = new System.Drawing.Point(26, 0);
            this.settingsNavLabel.Name = "settingsNavLabel";
            this.settingsNavLabel.Size = new System.Drawing.Size(170, 46);
            this.settingsNavLabel.TabIndex = 0;
            this.settingsNavLabel.Text = "Настройки";
            this.settingsNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.settingsNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // exitNavPanel
            // 
            this.exitNavPanel.BackColor = System.Drawing.Color.Transparent;
            this.exitNavPanel.Controls.Add(this.exitNavLabel);
            this.exitNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitNavPanel.Location = new System.Drawing.Point(0, 876);
            this.exitNavPanel.Name = "exitNavPanel";
            this.exitNavPanel.Size = new System.Drawing.Size(220, 46);
            this.exitNavPanel.TabIndex = 7;
            this.exitNavPanel.Tag = "Выход";
            this.exitNavPanel.Click += new System.EventHandler(this.sidebarPanel_Click);
            this.exitNavPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.activeNavPanel_Paint);
            // 
            // exitNavLabel
            // 
            this.exitNavLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitNavLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.exitNavLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.exitNavLabel.Location = new System.Drawing.Point(26, 0);
            this.exitNavLabel.Name = "exitNavLabel";
            this.exitNavLabel.Size = new System.Drawing.Size(170, 46);
            this.exitNavLabel.TabIndex = 0;
            this.exitNavLabel.Text = "Выход";
            this.exitNavLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.exitNavLabel.Click += new System.EventHandler(this.sidebarLabel_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.sectionTitleLabel);
            this.headerPanel.Controls.Add(this.userLabel);
            this.headerPanel.Controls.Add(this.searchTextBox);
            this.headerPanel.Controls.Add(this.sourceFilterComboBox);
            this.headerPanel.Controls.Add(this.visaFilterComboBox);
            this.headerPanel.Controls.Add(this.managerFilterComboBox);
            this.headerPanel.Controls.Add(this.refreshButton);
            this.headerPanel.Controls.Add(this.addLeadButton);
            this.headerPanel.Controls.Add(this.incomingStatPanel);
            this.headerPanel.Controls.Add(this.activeStatPanel);
            this.headerPanel.Controls.Add(this.wonStatPanel);
            this.headerPanel.Controls.Add(this.lostStatPanel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(250, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1430, 180);
            this.headerPanel.TabIndex = 1;
            // 
            // sectionTitleLabel
            // 
            this.sectionTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.sectionTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.sectionTitleLabel.Location = new System.Drawing.Point(40, 24);
            this.sectionTitleLabel.Name = "sectionTitleLabel";
            this.sectionTitleLabel.Size = new System.Drawing.Size(320, 40);
            this.sectionTitleLabel.TabIndex = 0;
            this.sectionTitleLabel.Text = "Главная";
            this.sectionTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userLabel
            // 
            this.userLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.userLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(124)))), ((int)(((byte)(144)))));
            this.userLabel.Location = new System.Drawing.Point(1040, 30);
            this.userLabel.Name = "userLabel";
            this.userLabel.Size = new System.Drawing.Size(340, 28);
            this.userLabel.TabIndex = 1;
            this.userLabel.Text = "manager@visacenter.local";
            this.userLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // searchTextBox
            // 
            this.searchTextBox.BackColor = System.Drawing.Color.White;
            this.searchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchTextBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.searchTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.searchTextBox.Location = new System.Drawing.Point(42, 82);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(220, 25);
            this.searchTextBox.TabIndex = 2;
            this.searchTextBox.TextChanged += new System.EventHandler(this.filterChanged);
            // 
            // sourceFilterComboBox
            // 
            this.sourceFilterComboBox.BackColor = System.Drawing.Color.White;
            this.sourceFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sourceFilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sourceFilterComboBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.sourceFilterComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.sourceFilterComboBox.FormattingEnabled = true;
            this.sourceFilterComboBox.Location = new System.Drawing.Point(278, 82);
            this.sourceFilterComboBox.Name = "sourceFilterComboBox";
            this.sourceFilterComboBox.Size = new System.Drawing.Size(180, 25);
            this.sourceFilterComboBox.TabIndex = 3;
            this.sourceFilterComboBox.SelectedIndexChanged += new System.EventHandler(this.filterChanged);
            // 
            // visaFilterComboBox
            // 
            this.visaFilterComboBox.BackColor = System.Drawing.Color.White;
            this.visaFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visaFilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.visaFilterComboBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.visaFilterComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.visaFilterComboBox.FormattingEnabled = true;
            this.visaFilterComboBox.Location = new System.Drawing.Point(474, 82);
            this.visaFilterComboBox.Name = "visaFilterComboBox";
            this.visaFilterComboBox.Size = new System.Drawing.Size(170, 25);
            this.visaFilterComboBox.TabIndex = 4;
            this.visaFilterComboBox.SelectedIndexChanged += new System.EventHandler(this.filterChanged);
            // 
            // managerFilterComboBox
            // 
            this.managerFilterComboBox.BackColor = System.Drawing.Color.White;
            this.managerFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.managerFilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.managerFilterComboBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.managerFilterComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.managerFilterComboBox.FormattingEnabled = true;
            this.managerFilterComboBox.Location = new System.Drawing.Point(660, 82);
            this.managerFilterComboBox.Name = "managerFilterComboBox";
            this.managerFilterComboBox.Size = new System.Drawing.Size(170, 25);
            this.managerFilterComboBox.TabIndex = 5;
            this.managerFilterComboBox.SelectedIndexChanged += new System.EventHandler(this.filterChanged);
            // 
            // refreshButton
            // 
            this.refreshButton.BackColor = System.Drawing.Color.White;
            this.refreshButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.refreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.refreshButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.refreshButton.Location = new System.Drawing.Point(846, 80);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(128, 34);
            this.refreshButton.TabIndex = 6;
            this.refreshButton.Text = "Обновить";
            this.refreshButton.UseVisualStyleBackColor = false;
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            // 
            // addLeadButton
            // 
            this.addLeadButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.addLeadButton.FlatAppearance.BorderSize = 0;
            this.addLeadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addLeadButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.addLeadButton.ForeColor = System.Drawing.Color.White;
            this.addLeadButton.Location = new System.Drawing.Point(990, 76);
            this.addLeadButton.Name = "addLeadButton";
            this.addLeadButton.Size = new System.Drawing.Size(180, 42);
            this.addLeadButton.TabIndex = 7;
            this.addLeadButton.Text = "+ Добавить лида";
            this.addLeadButton.UseVisualStyleBackColor = false;
            this.addLeadButton.Click += new System.EventHandler(this.addLeadButton_Click);
            // 
            // incomingStatPanel
            // 
            this.incomingStatPanel.BackColor = System.Drawing.Color.White;
            this.incomingStatPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.incomingStatPanel.Controls.Add(this.incomingStatLabel);
            this.incomingStatPanel.Controls.Add(this.incomingStatCaptionLabel);
            this.incomingStatPanel.Location = new System.Drawing.Point(42, 128);
            this.incomingStatPanel.Name = "incomingStatPanel";
            this.incomingStatPanel.Size = new System.Drawing.Size(220, 44);
            this.incomingStatPanel.TabIndex = 8;
            // 
            // incomingStatLabel
            // 
            this.incomingStatLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.incomingStatLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.incomingStatLabel.Location = new System.Drawing.Point(16, 8);
            this.incomingStatLabel.Name = "incomingStatLabel";
            this.incomingStatLabel.Size = new System.Drawing.Size(50, 28);
            this.incomingStatLabel.TabIndex = 0;
            this.incomingStatLabel.Text = "0";
            this.incomingStatLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // incomingStatCaptionLabel
            // 
            this.incomingStatCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.incomingStatCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(124)))), ((int)(((byte)(144)))));
            this.incomingStatCaptionLabel.Location = new System.Drawing.Point(76, 11);
            this.incomingStatCaptionLabel.Name = "incomingStatCaptionLabel";
            this.incomingStatCaptionLabel.Size = new System.Drawing.Size(128, 24);
            this.incomingStatCaptionLabel.TabIndex = 1;
            this.incomingStatCaptionLabel.Text = "Новых лидов";
            this.incomingStatCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // activeStatPanel
            // 
            this.activeStatPanel.BackColor = System.Drawing.Color.White;
            this.activeStatPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.activeStatPanel.Controls.Add(this.activeStatLabel);
            this.activeStatPanel.Controls.Add(this.activeStatCaptionLabel);
            this.activeStatPanel.Location = new System.Drawing.Point(282, 128);
            this.activeStatPanel.Name = "activeStatPanel";
            this.activeStatPanel.Size = new System.Drawing.Size(220, 44);
            this.activeStatPanel.TabIndex = 9;
            // 
            // activeStatLabel
            // 
            this.activeStatLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.activeStatLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.activeStatLabel.Location = new System.Drawing.Point(16, 8);
            this.activeStatLabel.Name = "activeStatLabel";
            this.activeStatLabel.Size = new System.Drawing.Size(50, 28);
            this.activeStatLabel.TabIndex = 0;
            this.activeStatLabel.Text = "0";
            this.activeStatLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // activeStatCaptionLabel
            // 
            this.activeStatCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.activeStatCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(124)))), ((int)(((byte)(144)))));
            this.activeStatCaptionLabel.Location = new System.Drawing.Point(76, 11);
            this.activeStatCaptionLabel.Name = "activeStatCaptionLabel";
            this.activeStatCaptionLabel.Size = new System.Drawing.Size(128, 24);
            this.activeStatCaptionLabel.TabIndex = 1;
            this.activeStatCaptionLabel.Text = "В работе";
            this.activeStatCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // wonStatPanel
            // 
            this.wonStatPanel.BackColor = System.Drawing.Color.White;
            this.wonStatPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.wonStatPanel.Controls.Add(this.wonStatLabel);
            this.wonStatPanel.Controls.Add(this.wonStatCaptionLabel);
            this.wonStatPanel.Location = new System.Drawing.Point(522, 128);
            this.wonStatPanel.Name = "wonStatPanel";
            this.wonStatPanel.Size = new System.Drawing.Size(220, 44);
            this.wonStatPanel.TabIndex = 10;
            // 
            // wonStatLabel
            // 
            this.wonStatLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.wonStatLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.wonStatLabel.Location = new System.Drawing.Point(16, 8);
            this.wonStatLabel.Name = "wonStatLabel";
            this.wonStatLabel.Size = new System.Drawing.Size(50, 28);
            this.wonStatLabel.TabIndex = 0;
            this.wonStatLabel.Text = "0";
            this.wonStatLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // wonStatCaptionLabel
            // 
            this.wonStatCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.wonStatCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(124)))), ((int)(((byte)(144)))));
            this.wonStatCaptionLabel.Location = new System.Drawing.Point(76, 11);
            this.wonStatCaptionLabel.Name = "wonStatCaptionLabel";
            this.wonStatCaptionLabel.Size = new System.Drawing.Size(128, 24);
            this.wonStatCaptionLabel.TabIndex = 1;
            this.wonStatCaptionLabel.Text = "Успешно";
            this.wonStatCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lostStatPanel
            // 
            this.lostStatPanel.BackColor = System.Drawing.Color.White;
            this.lostStatPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lostStatPanel.Controls.Add(this.lostStatLabel);
            this.lostStatPanel.Controls.Add(this.lostStatCaptionLabel);
            this.lostStatPanel.Location = new System.Drawing.Point(762, 128);
            this.lostStatPanel.Name = "lostStatPanel";
            this.lostStatPanel.Size = new System.Drawing.Size(220, 44);
            this.lostStatPanel.TabIndex = 11;
            // 
            // lostStatLabel
            // 
            this.lostStatLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lostStatLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.lostStatLabel.Location = new System.Drawing.Point(16, 8);
            this.lostStatLabel.Name = "lostStatLabel";
            this.lostStatLabel.Size = new System.Drawing.Size(50, 28);
            this.lostStatLabel.TabIndex = 0;
            this.lostStatLabel.Text = "0";
            this.lostStatLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lostStatCaptionLabel
            // 
            this.lostStatCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lostStatCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(124)))), ((int)(((byte)(144)))));
            this.lostStatCaptionLabel.Location = new System.Drawing.Point(76, 11);
            this.lostStatCaptionLabel.Name = "lostStatCaptionLabel";
            this.lostStatCaptionLabel.Size = new System.Drawing.Size(128, 24);
            this.lostStatCaptionLabel.TabIndex = 1;
            this.lostStatCaptionLabel.Text = "Потеряно";
            this.lostStatCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // boardPanel
            // 
            this.boardPanel.AutoScroll = true;
            this.boardPanel.BackColor = System.Drawing.Color.Transparent;
            this.boardPanel.Location = new System.Drawing.Point(292, 202);
            this.boardPanel.Name = "boardPanel";
            this.boardPanel.Size = new System.Drawing.Size(1360, 710);
            this.boardPanel.TabIndex = 2;
            this.boardPanel.WrapContents = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1680, 921);
            this.Controls.Add(this.boardPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Виза Центр CRM";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.sidebarPanel.ResumeLayout(false);
            this.homeNavPanel.ResumeLayout(false);
            this.funnelNavPanel.ResumeLayout(false);
            this.clientsNavPanel.ResumeLayout(false);
            this.docsNavPanel.ResumeLayout(false);
            this.reportsNavPanel.ResumeLayout(false);
            this.settingsNavPanel.ResumeLayout(false);
            this.exitNavPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.incomingStatPanel.ResumeLayout(false);
            this.activeStatPanel.ResumeLayout(false);
            this.wonStatPanel.ResumeLayout(false);
            this.lostStatPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
