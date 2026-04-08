using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VisaCenter.Controls;
using VisaCenter.Models;
using VisaCenter.Services;

namespace VisaCenter.Forms
{
    public partial class MainForm : Form
    {
        private readonly LeadBoardService _service;
        private readonly string _actor;
        private readonly string _role;
        private readonly List<KanbanColumnControl> _columns;
        private readonly Manager _currentManager;
        private Panel _activeNavigationPanel;

        private Panel dashboardPanel;
        private Panel clientsPanel;
        private Panel documentsPanel;
        private Panel reportsPanel;
        private Panel settingsPanel;
        private Label dashboardGreetingLabel;
        private Label dashboardHintLabel;
        private Label clientsHintLabel;
        private Label documentsHintLabel;
        private Label reportsHintLabel;
        private Label settingsHintLabel;
        private Label settingsSystemLabel;
        private Label settingsUserLabel;
        private Label settingsRoleLabel;
        private DataGridView recentActivityGrid;
        private DataGridView upcomingTasksGrid;
        private DataGridView clientsGrid;
        private DataGridView documentsGrid;
        private DataGridView stageReportGrid;
        private DataGridView managerReportGrid;
        private DataGridView sourceReportGrid;
        private DataGridView settingsManagersGrid;

        private bool IsAdmin
        {
            get
            {
                return !string.IsNullOrWhiteSpace(_role) &&
                    (_role.IndexOf("\u0410\u0434\u043c\u0438\u043d\u0438\u0441\u0442\u0440\u0430\u0442\u043e\u0440", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     _role.IndexOf("admin", StringComparison.OrdinalIgnoreCase) >= 0);
            }
        }

        public MainForm()
        {
            _currentManager = null;
            _columns = new List<KanbanColumnControl>();
            InitializeComponent();
            InitializeSections();
            InitializeVisualState();
            ApplyRolePermissions();
            ActivateNavigation(homeNavPanel);
        }

        public MainForm(LeadBoardService service, string actor, string role)
        {
            _service = service;
            _actor = string.IsNullOrWhiteSpace(actor) ? "manager@visacenter.local" : actor;
            _role = role;
            _currentManager = _service != null ? _service.GetManagerByActor(_actor) : null;
            _columns = new List<KanbanColumnControl>();
            InitializeComponent();
            InitializeSections();
            InitializeVisualState();
            BuildBoard();
            FillFilters();
            ApplyRolePermissions();
            ActivateNavigation(homeNavPanel);
            RefreshAllSections();
        }

        private void ApplyRolePermissions()
        {
            settingsNavPanel.Visible = IsAdmin;
            if (!IsAdmin)
            {
                settingsPanel.Visible = false;
                managerFilterComboBox.Visible = false;
            }

            LayoutSidebarActions();
        }

        private void InitializeVisualState()
        {
            ConfigureActionButton(addLeadButton, true);
            ConfigureActionButton(refreshButton, false);

            HookNavigationHover(homeNavPanel, homeNavLabel);
            HookNavigationHover(funnelNavPanel, funnelNavLabel);
            HookNavigationHover(clientsNavPanel, clientsNavLabel);
            HookNavigationHover(docsNavPanel, docsNavLabel);
            HookNavigationHover(reportsNavPanel, reportsNavLabel);
            HookNavigationHover(settingsNavPanel, settingsNavLabel);
            HookNavigationHover(exitNavPanel, exitNavLabel);

            sidebarPanel.Resize += sidebarPanel_Resize;
            upcomingTasksGrid.DataBindingComplete += upcomingTasksGrid_DataBindingComplete;
        }

        private void ConfigureActionButton(Button button, bool primary)
        {
            if (button == null)
            {
                return;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(205, 215, 230);
            button.Font = new Font("Segoe UI Semibold", primary ? 11F : 10.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            if (primary)
            {
                button.BackColor = Color.FromArgb(24, 119, 242);
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(12, 96, 210);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(9, 79, 176);
            }
            else
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.FromArgb(34, 43, 69);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 245, 255);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 236, 252);
            }
        }

        private void HookNavigationHover(Panel panel, Label label)
        {
            if (panel == null)
            {
                return;
            }

            panel.MouseEnter += navigation_MouseEnter;
            panel.MouseLeave += navigation_MouseLeave;

            if (label != null)
            {
                label.MouseEnter += navigation_MouseEnter;
                label.MouseLeave += navigation_MouseLeave;
            }
        }

        private void LayoutSidebarActions()
        {
            var bottomMargin = 28;
            var gap = 14;

            exitNavPanel.Location = new Point(exitNavPanel.Location.X, sidebarPanel.ClientSize.Height - exitNavPanel.Height - bottomMargin);

            if (settingsNavPanel.Visible)
            {
                settingsNavPanel.Location = new Point(settingsNavPanel.Location.X, exitNavPanel.Top - settingsNavPanel.Height - gap);
            }
        }

        private void InitializeSections()
        {
            boardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            dashboardPanel = CreateSectionPanel();
            clientsPanel = CreateSectionPanel();
            documentsPanel = CreateSectionPanel();
            reportsPanel = CreateSectionPanel();
            settingsPanel = CreateSectionPanel();

            BuildDashboardSection();
            BuildClientsSection();
            BuildDocumentsSection();
            BuildReportsSection();
            BuildSettingsSection();
        }

        private Panel CreateSectionPanel()
        {
            var panel = new Panel
            {
                BackColor = Color.Transparent,
                Location = boardPanel.Location,
                Size = boardPanel.Size,
                Anchor = boardPanel.Anchor,
                Visible = false
            };

            Controls.Add(panel);
            panel.BringToFront();
            return panel;
        }

        private DataGridView CreateReadOnlyGrid(Point location, Size size)
        {
            var grid = new DataGridView
            {
                Location = location,
                Size = size,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(232, 236, 242)
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(34, 43, 69);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 38;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(34, 43, 69);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 239, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 43, 69);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.RowTemplate.Height = 34;
            return grid;
        }

        private Panel CreateInfoCard(Point location, Size size, string title, out Label valueLabel)
        {
            var panel = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.White
            };

            var titleLabel = new Label
            {
                Location = new Point(18, 16),
                Size = new Size(size.Width - 36, 22),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(111, 124, 144),
                Text = title
            };

            valueLabel = new Label
            {
                Location = new Point(18, 46),
                Size = new Size(size.Width - 36, 38),
                Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 43, 69),
                Text = "0"
            };

            panel.Controls.Add(titleLabel);
            panel.Controls.Add(valueLabel);
            return panel;
        }

        private void BuildDashboardSection()
        {
            dashboardGreetingLabel = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(600, 34),
                Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 43, 69),
                Text = "Обзор CRM"
            };

            dashboardHintLabel = new Label
            {
                Location = new Point(0, 38),
                Size = new Size(760, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(111, 124, 144),
                Text = "Здесь отображаются последние действия и ближайшие задачи по клиентам."
            };

            var activityTitle = CreateSectionLabel("Последние действия", new Point(0, 94), 300);
            recentActivityGrid = CreateReadOnlyGrid(new Point(0, 128), new Size(640, 520));
            recentActivityGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            var taskTitle = CreateSectionLabel("Ближайшие задачи", new Point(676, 94), 300);
            upcomingTasksGrid = CreateReadOnlyGrid(new Point(676, 128), new Size(640, 520));
            upcomingTasksGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            dashboardPanel.Controls.Add(dashboardGreetingLabel);
            dashboardPanel.Controls.Add(dashboardHintLabel);
            dashboardPanel.Controls.Add(activityTitle);
            dashboardPanel.Controls.Add(recentActivityGrid);
            dashboardPanel.Controls.Add(taskTitle);
            dashboardPanel.Controls.Add(upcomingTasksGrid);
        }

        private void BuildClientsSection()
        {
            clientsHintLabel = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(820, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(111, 124, 144),
                Text = "Единый список клиентов с основными данными, этапом и ответственным менеджером."
            };

            clientsGrid = CreateReadOnlyGrid(new Point(0, 38), new Size(1316, 610));
            clientsGrid.CellDoubleClick += clientsGrid_CellDoubleClick;

            clientsPanel.Controls.Add(clientsHintLabel);
            clientsPanel.Controls.Add(clientsGrid);
        }

        private void BuildDocumentsSection()
        {
            documentsHintLabel = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(820, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(111, 124, 144),
                Text = "\u0420\u0435\u0435\u0441\u0442\u0440 \u043f\u0440\u0438\u043a\u0440\u0435\u043f\u043b\u0435\u043d\u043d\u044b\u0445 \u0444\u0430\u0439\u043b\u043e\u0432 \u043f\u043e \u0432\u0441\u0435\u043c \u043a\u043b\u0438\u0435\u043d\u0442\u0430\u043c \u0441 \u0432\u043e\u0437\u043c\u043e\u0436\u043d\u043e\u0441\u0442\u044c\u044e \u043d\u0430\u0439\u0442\u0438 \u0438 \u043e\u0442\u043a\u0440\u044b\u0442\u044c \u043d\u0443\u0436\u043d\u044b\u0439 \u0434\u043e\u043a\u0443\u043c\u0435\u043d\u0442."
            };

            documentsGrid = CreateReadOnlyGrid(new Point(0, 38), new Size(1316, 610));

            documentsPanel.Controls.Add(documentsHintLabel);
            documentsPanel.Controls.Add(documentsGrid);
        }

        private void BuildReportsSection()
        {
            reportsHintLabel = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(900, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(111, 124, 144),
                Text = "\u0421\u0432\u043e\u0434 \u043f\u043e\u043a\u0430\u0437\u0430\u0442\u0435\u043b\u0435\u0439 \u043f\u043e \u044d\u0442\u0430\u043f\u0430\u043c \u0432\u043e\u0440\u043e\u043d\u043a\u0438, \u044d\u0444\u0444\u0435\u043a\u0442\u0438\u0432\u043d\u043e\u0441\u0442\u0438 \u043c\u0435\u043d\u0435\u0434\u0436\u0435\u0440\u043e\u0432 \u0438 \u0438\u0441\u0442\u043e\u0447\u043d\u0438\u043a\u0430\u043c \u043b\u0438\u0434\u043e\u0432."
            };

            stageReportGrid = CreateReadOnlyGrid(new Point(0, 72), new Size(420, 216));
            stageReportGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            managerReportGrid = CreateReadOnlyGrid(new Point(448, 72), new Size(868, 216));
            managerReportGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            sourceReportGrid = CreateReadOnlyGrid(new Point(0, 354), new Size(1316, 294));
            sourceReportGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            reportsPanel.Controls.Add(reportsHintLabel);
            reportsPanel.Controls.Add(CreateSectionLabel("\u041a\u043e\u043d\u0432\u0435\u0440\u0441\u0438\u044f \u043f\u043e \u044d\u0442\u0430\u043f\u0430\u043c", new Point(0, 38), 300));
            reportsPanel.Controls.Add(stageReportGrid);
            reportsPanel.Controls.Add(CreateSectionLabel("\u042d\u0444\u0444\u0435\u043a\u0442\u0438\u0432\u043d\u043e\u0441\u0442\u044c \u043c\u0435\u043d\u0435\u0434\u0436\u0435\u0440\u043e\u0432", new Point(448, 38), 340));
            reportsPanel.Controls.Add(managerReportGrid);
            reportsPanel.Controls.Add(CreateSectionLabel("\u0418\u0441\u0442\u043e\u0447\u043d\u0438\u043a\u0438 \u043b\u0438\u0434\u043e\u0432", new Point(0, 320), 300));
            reportsPanel.Controls.Add(sourceReportGrid);
        }

        private void BuildSettingsSection()
        {
            settingsHintLabel = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(900, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(111, 124, 144),
                Text = "\u041f\u0430\u0440\u0430\u043c\u0435\u0442\u0440\u044b \u043f\u0440\u0438\u043b\u043e\u0436\u0435\u043d\u0438\u044f \u0438 \u0441\u0432\u0435\u0434\u0435\u043d\u0438\u044f \u043e \u0442\u0435\u043a\u0443\u0449\u0435\u043c \u0441\u0435\u0430\u043d\u0441\u0435 \u0430\u0434\u043c\u0438\u043d\u0438\u0441\u0442\u0440\u0430\u0442\u043e\u0440\u0430 CRM."
            };

            settingsSystemLabel = new Label
            {
                Location = new Point(0, 44),
                Size = new Size(500, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(34, 43, 69),
                Text = "\u0421\u0438\u0441\u0442\u0435\u043c\u0430: Visa Center CRM / WinForms + MSSQL"
            };

            settingsUserLabel = new Label
            {
                Location = new Point(0, 76),
                Size = new Size(500, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(34, 43, 69)
            };

            settingsRoleLabel = new Label
            {
                Location = new Point(0, 108),
                Size = new Size(500, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(34, 43, 69)
            };

            settingsManagersGrid = CreateReadOnlyGrid(new Point(0, 190), new Size(1316, 458));

            settingsPanel.Controls.Add(settingsHintLabel);
            settingsPanel.Controls.Add(settingsSystemLabel);
            settingsPanel.Controls.Add(settingsUserLabel);
            settingsPanel.Controls.Add(settingsRoleLabel);
            settingsPanel.Controls.Add(CreateSectionLabel("\u0410\u043a\u0442\u0438\u0432\u043d\u044b\u0435 \u043c\u0435\u043d\u0435\u0434\u0436\u0435\u0440\u044b", new Point(0, 156), 260));
            settingsPanel.Controls.Add(settingsManagersGrid);
        }

        private Label CreateSectionLabel(string text, Point location, int width)
        {
            return new Label
            {
                Location = location,
                Size = new Size(width, 24),
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 43, 69),
                Text = text
            };
        }

        private void BuildBoard()
        {
            CreateColumn(LeadStage.Unsorted);
            CreateColumn(LeadStage.FirstContact);
            CreateColumn(LeadStage.Consultation);
            CreateColumn(LeadStage.Documents);
            CreateColumn(LeadStage.Submission);
            CreateColumn(LeadStage.Won);
            CreateColumn(LeadStage.Lost);
        }

        private void CreateColumn(LeadStage stage)
        {
            var column = new KanbanColumnControl
            {
                Stage = stage,
                ColumnTitle = _service.GetStageTitle(stage)
            };

            column.LeadDropped += OnLeadDropped;
            boardPanel.Controls.Add(column);
            _columns.Add(column);
        }

        private void FillFilters()
        {
            if (_service == null)
            {
                return;
            }

            sourceFilterComboBox.Items.Clear();
            sourceFilterComboBox.Items.Add("\u0412\u0441\u0435 \u0438\u0441\u0442\u043e\u0447\u043d\u0438\u043a\u0438");
            foreach (var item in _service.GetLeadSources())
            {
                sourceFilterComboBox.Items.Add(item);
            }
            sourceFilterComboBox.SelectedIndex = 0;

            visaFilterComboBox.Items.Clear();
            visaFilterComboBox.Items.Add("\u0412\u0441\u0435 \u0432\u0438\u0437\u044b");
            foreach (var item in _service.GetVisaTypes())
            {
                visaFilterComboBox.Items.Add(item);
            }
            visaFilterComboBox.SelectedIndex = 0;

            managerFilterComboBox.Items.Clear();
            if (IsAdmin)
            {
                managerFilterComboBox.Items.Add("\u0412\u0441\u0435 \u043c\u0435\u043d\u0435\u0434\u0436\u0435\u0440\u044b");
                foreach (var item in _service.GetManagers())
                {
                    managerFilterComboBox.Items.Add(item.FullName);
                }
                managerFilterComboBox.SelectedIndex = 0;
            }
            else
            {
                managerFilterComboBox.Items.Add(_currentManager != null ? _currentManager.FullName : _actor);
                managerFilterComboBox.SelectedIndex = 0;
                managerFilterComboBox.Enabled = false;
            }
        }

        private LeadQuery BuildCurrentQuery()
        {
            return new LeadQuery
            {
                SearchText = searchTextBox.Text,
                Source = sourceFilterComboBox.SelectedIndex > 0 ? sourceFilterComboBox.Text : null,
                VisaType = visaFilterComboBox.SelectedIndex > 0 ? visaFilterComboBox.Text : null,
                ManagerName = IsAdmin && managerFilterComboBox.SelectedIndex > 0 ? managerFilterComboBox.Text : null,
                ManagerId = IsAdmin ? (int?)null : (_currentManager != null ? (int?)_currentManager.Id : null)
            };
        }

        private void RefreshAllSections()
        {
            if (_service == null)
            {
                userLabel.Text = string.IsNullOrWhiteSpace(_role) ? "Designer mode" : _actor;
                return;
            }

            RefreshBoard();
            RefreshDashboardSection();
            RefreshClientsSection();
            RefreshDocumentsSection();
            RefreshReportsSection();
            RefreshSettingsSection();
        }

        private void RefreshBoard()
        {
            if (_service == null)
            {
                return;
            }

            var leads = _service.GetLeads(BuildCurrentQuery());
            foreach (var column in _columns)
            {
                column.BindLeads(leads.Where(item => item.Stage == column.Stage), HandleCardOpenRequested);
            }

            var summary = _service.GetSummary(IsAdmin ? (int?)null : (_currentManager != null ? (int?)_currentManager.Id : null));
            incomingStatLabel.Text = summary[LeadStage.Unsorted].ToString();
            activeStatLabel.Text = (summary[LeadStage.FirstContact] + summary[LeadStage.Consultation] + summary[LeadStage.Documents] + summary[LeadStage.Submission]).ToString();
            wonStatLabel.Text = summary[LeadStage.Won].ToString();
            lostStatLabel.Text = summary[LeadStage.Lost].ToString();
            userLabel.Text = string.Format("{0} ({1})", _actor, _role);
        }

        private void RefreshDashboardSection()
        {
            if (_service == null)
            {
                return;
            }

            dashboardGreetingLabel.Text = string.Format("\u0414\u043e\u0431\u0440\u043e \u043f\u043e\u0436\u0430\u043b\u043e\u0432\u0430\u0442\u044c, {0}", _actor);
            var managerId = IsAdmin ? (int?)null : (_currentManager != null ? (int?)_currentManager.Id : null);
            recentActivityGrid.DataSource = _service.GetRecentActivityTable(managerId);
            upcomingTasksGrid.DataSource = _service.GetUpcomingTasksTable(managerId);
            PaintUpcomingTasksGrid();
        }

        private void RefreshClientsSection()
        {
            if (_service == null)
            {
                return;
            }

            clientsGrid.DataSource = _service.GetClientsTable(BuildCurrentQuery());
            if (clientsGrid.Columns.Contains("ID"))
            {
                clientsGrid.Columns["ID"].Visible = false;
            }
        }

        private void RefreshDocumentsSection()
        {
            if (_service == null)
            {
                return;
            }

            documentsGrid.DataSource = _service.GetDocumentsTable(IsAdmin ? (int?)null : (_currentManager != null ? (int?)_currentManager.Id : null));
        }

        private void RefreshReportsSection()
        {
            if (_service == null)
            {
                return;
            }

            var managerId = IsAdmin ? (int?)null : (_currentManager != null ? (int?)_currentManager.Id : null);
            stageReportGrid.DataSource = _service.GetStageReportTable(managerId);
            managerReportGrid.DataSource = _service.GetManagerReportTable(managerId, IsAdmin);
            sourceReportGrid.DataSource = _service.GetSourceReportTable(managerId);
        }

        private void RefreshSettingsSection()
        {
            if (_service == null)
            {
                return;
            }

            settingsUserLabel.Text = "\u0422\u0435\u043a\u0443\u0449\u0438\u0439 \u043f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044c: " + (_currentManager != null ? _currentManager.FullName : _actor);
            settingsRoleLabel.Text = "\u0420\u043e\u043b\u044c: " + _role;
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("\u0424\u0418\u041e");
            table.Columns.Add("Email");

            foreach (var manager in _service.GetManagers())
            {
                table.Rows.Add(manager.Id, manager.FullName, manager.Email);
            }

            settingsManagersGrid.DataSource = table;
            if (settingsManagersGrid.Columns.Contains("ID"))
            {
                settingsManagersGrid.Columns["ID"].Visible = false;
            }
        }

        private void HandleCardOpenRequested(object sender, EventArgs e)
        {
            var card = sender as LeadCardControl;
            if (card == null || card.Lead == null)
            {
                return;
            }

            using (var form = new LeadDetailsForm(_service, _service.GetLead(card.Lead.Id), _actor, _role))
            {
                form.ShowDialog(this);
            }

            RefreshAllSections();
        }

        private void OpenLeadById(int leadId)
        {
            if (_service == null || leadId <= 0)
            {
                return;
            }

            using (var form = new LeadDetailsForm(_service, _service.GetLead(leadId), _actor, _role))
            {
                form.ShowDialog(this);
            }

            RefreshAllSections();
        }

        private void OnLeadDropped(LeadStage stage, Lead lead)
        {
            if (_service == null)
            {
                return;
            }

            _service.MoveLead(lead.Id, stage, _actor);
            RefreshAllSections();
        }

        private void addLeadButton_Click(object sender, EventArgs e)
        {
            if (_service == null)
            {
                return;
            }

            using (var dialog = new LeadDialogForm(
                _service.GetManagers(),
                null,
                IsAdmin,
                IsAdmin ? (int?)null : (_currentManager != null ? (int?)_currentManager.Id : null)))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _service.AddLead(dialog.Lead, _actor);
                    FillFilters();
                    RefreshAllSections();
                }
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            RefreshAllSections();
        }

        private void filterChanged(object sender, EventArgs e)
        {
            RefreshBoard();
            RefreshClientsSection();
        }

        private void sidebarPanel_Click(object sender, EventArgs e)
        {
            ActivateNavigation(sender as Panel);
        }

        private void sidebarLabel_Click(object sender, EventArgs e)
        {
            var label = sender as Label;
            if (label == null)
            {
                return;
            }

            ActivateNavigation(label.Parent as Panel);
        }

        private void ActivateNavigation(Panel activePanel)
        {
            if (activePanel == null)
            {
                return;
            }

            if (activePanel == exitNavPanel)
            {
                Close();
                return;
            }

            if (activePanel == settingsNavPanel && !IsAdmin)
            {
                MessageBox.Show(this, "\u0420\u0430\u0437\u0434\u0435\u043b \u043d\u0430\u0441\u0442\u0440\u043e\u0435\u043a \u0434\u043e\u0441\u0442\u0443\u043f\u0435\u043d \u0442\u043e\u043b\u044c\u043a\u043e \u0430\u0434\u043c\u0438\u043d\u0438\u0441\u0442\u0440\u0430\u0442\u043e\u0440\u0443.", "\u041e\u0433\u0440\u0430\u043d\u0438\u0447\u0435\u043d\u0438\u0435 \u0434\u043e\u0441\u0442\u0443\u043f\u0430", MessageBoxButtons.OK, MessageBoxIcon.Information);
                activePanel = homeNavPanel;
            }

            foreach (var panel in new[]
            {
                homeNavPanel,
                funnelNavPanel,
                clientsNavPanel,
                docsNavPanel,
                reportsNavPanel,
                settingsNavPanel,
                exitNavPanel
            })
            {
                if (panel == null)
                {
                    continue;
                }

                panel.BackColor = panel == activePanel
                    ? Color.FromArgb(231, 239, 255)
                    : Color.Transparent;
                panel.Invalidate();
            }

            _activeNavigationPanel = activePanel;
            sectionTitleLabel.Text = Convert.ToString(activePanel.Tag);
            UpdateVisibleSection(activePanel);
        }

        private void UpdateVisibleSection(Panel activePanel)
        {
            boardPanel.Visible = activePanel == funnelNavPanel;
            dashboardPanel.Visible = activePanel == homeNavPanel;
            clientsPanel.Visible = activePanel == clientsNavPanel;
            documentsPanel.Visible = activePanel == docsNavPanel;
            reportsPanel.Visible = activePanel == reportsNavPanel;
            settingsPanel.Visible = activePanel == settingsNavPanel;

            searchTextBox.Visible = activePanel == funnelNavPanel || activePanel == clientsNavPanel;
            sourceFilterComboBox.Visible = activePanel == funnelNavPanel || activePanel == clientsNavPanel;
            visaFilterComboBox.Visible = activePanel == funnelNavPanel || activePanel == clientsNavPanel;
            managerFilterComboBox.Visible = IsAdmin && (activePanel == funnelNavPanel || activePanel == clientsNavPanel);
            addLeadButton.Visible = activePanel == funnelNavPanel || activePanel == clientsNavPanel;

            incomingStatPanel.Visible = activePanel == homeNavPanel || activePanel == funnelNavPanel || activePanel == clientsNavPanel;
            activeStatPanel.Visible = incomingStatPanel.Visible;
            wonStatPanel.Visible = incomingStatPanel.Visible;
            lostStatPanel.Visible = incomingStatPanel.Visible;

            if (boardPanel.Visible)
            {
                boardPanel.BringToFront();
            }
            else if (dashboardPanel.Visible)
            {
                dashboardPanel.BringToFront();
            }
            else if (clientsPanel.Visible)
            {
                clientsPanel.BringToFront();
            }
            else if (documentsPanel.Visible)
            {
                documentsPanel.BringToFront();
            }
            else if (reportsPanel.Visible)
            {
                reportsPanel.BringToFront();
            }
            else if (settingsPanel.Visible)
            {
                settingsPanel.BringToFront();
            }
        }

        private void clientsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || clientsGrid.CurrentRow == null)
            {
                return;
            }

            var value = clientsGrid.CurrentRow.Cells["ID"].Value;
            OpenLeadById(Convert.ToInt32(value));
        }

        private void activeNavPanel_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null)
            {
                return;
            }

            if (panel.BackColor == Color.FromArgb(231, 239, 255))
            {
                using (var brush = new SolidBrush(Styling.AppTheme.Primary))
                {
                    e.Graphics.FillRectangle(brush, 0, 5, 4, panel.Height - 10);
                }
            }
        }

        private void navigation_MouseEnter(object sender, EventArgs e)
        {
            var panel = sender as Panel ?? (sender as Control)?.Parent as Panel;
            if (panel == null || panel == _activeNavigationPanel)
            {
                return;
            }

            panel.BackColor = Color.FromArgb(241, 246, 255);
            panel.Invalidate();
        }

        private void navigation_MouseLeave(object sender, EventArgs e)
        {
            var panel = sender as Panel ?? (sender as Control)?.Parent as Panel;
            if (panel == null || panel == _activeNavigationPanel)
            {
                return;
            }

            panel.BackColor = Color.Transparent;
            panel.Invalidate();
        }

        private void sidebarPanel_Resize(object sender, EventArgs e)
        {
            LayoutSidebarActions();
        }

        private void upcomingTasksGrid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            PaintUpcomingTasksGrid();
        }

        private void PaintUpcomingTasksGrid()
        {
            if (upcomingTasksGrid == null || upcomingTasksGrid.Columns.Count == 0 || !upcomingTasksGrid.Columns.Contains("Статус"))
            {
                return;
            }

            foreach (DataGridViewRow row in upcomingTasksGrid.Rows)
            {
                var status = Convert.ToString(row.Cells["Статус"].Value);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(34, 43, 69);
                row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 43, 69);

                if (string.Equals(status, "Выполнено", StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(232, 247, 237);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 238, 219);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(32, 105, 60);
                    row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 105, 60);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 239, 255);
                }
            }
        }
    }
}
