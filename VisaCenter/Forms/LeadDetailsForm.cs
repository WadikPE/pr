using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using VisaCenter.Models;
using VisaCenter.Services;

namespace VisaCenter.Forms
{
    public partial class LeadDetailsForm : Form
    {
        private readonly LeadBoardService _service;
        private readonly string _actor;
        private readonly string _role;
        private readonly int? _currentManagerId;
        private Lead _lead;

        private bool IsAdmin
        {
            get
            {
                return !string.IsNullOrWhiteSpace(_role) &&
                    (_role.IndexOf("Администратор", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     _role.IndexOf("admin", StringComparison.OrdinalIgnoreCase) >= 0);
            }
        }

        private bool CanEditLead
        {
            get
            {
                return IsAdmin || (_lead != null && _currentManagerId.HasValue && _lead.ManagerId == _currentManagerId.Value);
            }
        }

        public LeadDetailsForm()
        {
            InitializeComponent();
            InitializeVisualState();
        }

        public LeadDetailsForm(LeadBoardService service, Lead lead, string actor, string role)
        {
            _service = service;
            _actor = actor;
            _role = role;
            _currentManagerId = _service != null ? _service.GetManagerByActor(actor)?.Id : null;
            _lead = lead;
            InitializeComponent();
            InitializeVisualState();
            BindStageComboBox();
            ApplyRolePermissions();
            ReloadLead();
        }

        private void InitializeVisualState()
        {
            ConfigureButton(refreshButton, true);
            ConfigureButton(addCommentButton, true);
            ConfigureButton(addTaskButton, true);
            ConfigureButton(saveNotesButton, false);
            ConfigureButton(completeTaskButton, false, Color.FromArgb(232, 247, 237), Color.FromArgb(32, 105, 60), Color.FromArgb(182, 225, 196));
            ConfigureButton(attachButton, false);
            ConfigureButton(openAttachmentButton, false);
            ConfigureButton(moveStageButton, false);
            ConfigureButton(editLeadButton, false);

            tasksListBox.DrawMode = DrawMode.OwnerDrawFixed;
            tasksListBox.DrawItem += tasksListBox_DrawItem;
            tasksListBox.ItemHeight = 24;
        }

        private void ConfigureButton(Button button, bool primary)
        {
            ConfigureButton(
                button,
                primary,
                primary ? Color.FromArgb(24, 119, 242) : Color.White,
                primary ? Color.White : Color.FromArgb(34, 43, 69),
                primary ? Color.FromArgb(205, 215, 230) : Color.FromArgb(205, 215, 230));
        }

        private void ConfigureButton(Button button, bool primary, Color backColor, Color foreColor, Color borderColor)
        {
            if (button == null)
            {
                return;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = borderColor;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Cursor = Cursors.Hand;

            if (primary)
            {
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(12, 96, 210);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(9, 79, 176);
            }
            else if (backColor == Color.White)
            {
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 245, 255);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 236, 252);
            }
            else
            {
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(backColor, 0.04f);
                button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.08f);
            }
        }

        private void ApplyRolePermissions()
        {
            editLeadButton.Visible = CanEditLead;
            editLeadButton.Enabled = CanEditLead;
        }

        private void BindStageComboBox()
        {
            if (_service == null)
            {
                return;
            }

            stageComboBox.Items.Clear();
            foreach (LeadStage stage in Enum.GetValues(typeof(LeadStage)))
            {
                stageComboBox.Items.Add(new StageItem(stage, _service.GetStageTitle(stage)));
            }
        }

        private void ReloadLead()
        {
            if (_service == null || _lead == null)
            {
                return;
            }

            _lead = _service.GetLead(_lead.Id);
            FillLead();
            ApplyRolePermissions();
        }

        private void FillLead()
        {
            if (_lead == null)
            {
                return;
            }

            nameValueLabel.Text = _lead.FullName;
            phoneValueLabel.Text = _lead.PhoneNumber;
            visaValueLabel.Text = _lead.VisaType;
            countryValueLabel.Text = _lead.Country;
            sourceValueLabel.Text = _lead.LeadSource;
            managerValueLabel.Text = _lead.ManagerName;
            notesTextBox.Text = _lead.Notes;

            var selectedStage = stageComboBox.Items
                .OfType<StageItem>()
                .FirstOrDefault(item => item.Stage == _lead.Stage);
            stageComboBox.SelectedItem = selectedStage;

            commentsListBox.Items.Clear();
            foreach (var item in _lead.Comments)
            {
                commentsListBox.Items.Add(item);
            }

            tasksListBox.Items.Clear();
            foreach (var item in _lead.Tasks)
            {
                tasksListBox.Items.Add(item);
            }

            attachmentsListBox.Items.Clear();
            foreach (var item in _lead.Attachments)
            {
                attachmentsListBox.Items.Add(item);
            }

            activityListBox.Items.Clear();
            foreach (var item in _lead.ActivityLog)
            {
                activityListBox.Items.Add(item);
            }
        }

        private void addCommentButton_Click(object sender, EventArgs e)
        {
            if (_service == null || _lead == null || string.IsNullOrWhiteSpace(commentTextBox.Text))
            {
                return;
            }

            _service.AddComment(_lead.Id, _actor, commentTextBox.Text.Trim());
            commentTextBox.Clear();
            ReloadLead();
        }

        private void addTaskButton_Click(object sender, EventArgs e)
        {
            if (_service == null || _lead == null || string.IsNullOrWhiteSpace(taskTextBox.Text))
            {
                return;
            }

            _service.AddTask(_lead.Id, _actor, taskTextBox.Text.Trim(), taskDatePicker.Value);
            taskTextBox.Clear();
            ReloadLead();
        }

        private void attachButton_Click(object sender, EventArgs e)
        {
            if (_service == null || _lead == null)
            {
                return;
            }

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите документ";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _service.AddAttachment(_lead.Id, _actor, Path.GetFileName(dialog.FileName), dialog.FileName);
                    ReloadLead();
                }
            }
        }

        private void moveStageButton_Click(object sender, EventArgs e)
        {
            var selectedStage = stageComboBox.SelectedItem as StageItem;
            if (_service == null || _lead == null || selectedStage == null || selectedStage.Stage == _lead.Stage)
            {
                return;
            }

            _service.MoveLead(_lead.Id, selectedStage.Stage, _actor);
            ReloadLead();
        }

        private void editLeadButton_Click(object sender, EventArgs e)
        {
            if (_service == null || _lead == null || !CanEditLead)
            {
                return;
            }

            using (var dialog = new LeadDialogForm(
                _service.GetManagers(),
                CloneLead(_lead),
                IsAdmin,
                IsAdmin ? (int?)null : _currentManagerId))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    dialog.Lead.Id = _lead.Id;
                    dialog.Lead.Stage = _lead.Stage;
                    _service.UpdateLead(dialog.Lead, _actor);
                    ReloadLead();
                }
            }
        }

        private void saveNotesButton_Click(object sender, EventArgs e)
        {
            if (_service == null || _lead == null)
            {
                return;
            }

            _lead.Notes = notesTextBox.Text.Trim();
            _service.UpdateLead(_lead, _actor);
            ReloadLead();
        }

        private void completeTaskButton_Click(object sender, EventArgs e)
        {
            var task = tasksListBox.SelectedItem as LeadTask;
            if (_service == null || task == null)
            {
                return;
            }

            if (task.IsCompleted)
            {
                MessageBox.Show(this, "Эта задача уже отмечена как выполненная.", "Задачи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _service.CompleteTask(task.Id, _actor);
            ReloadLead();
        }

        private void openAttachmentButton_Click(object sender, EventArgs e)
        {
            OpenSelectedAttachment();
        }

        private void attachmentsListBox_DoubleClick(object sender, EventArgs e)
        {
            OpenSelectedAttachment();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            ReloadLead();
        }

        private void OpenSelectedAttachment()
        {
            var attachment = attachmentsListBox.SelectedItem as LeadAttachment;
            if (attachment == null)
            {
                return;
            }

            if (!File.Exists(attachment.FilePath))
            {
                MessageBox.Show(this, "Файл не найден по указанному пути.", "Документы", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = attachment.FilePath,
                UseShellExecute = true
            });
        }

        private void tasksListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index < 0 || e.Index >= tasksListBox.Items.Count)
            {
                return;
            }

            var task = tasksListBox.Items[e.Index] as LeadTask;
            var isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var bounds = e.Bounds;

            var backColor = Color.White;
            var foreColor = Color.FromArgb(34, 43, 69);

            if (task != null && task.IsCompleted)
            {
                backColor = isSelected ? Color.FromArgb(210, 238, 219) : Color.FromArgb(232, 247, 237);
                foreColor = Color.FromArgb(32, 105, 60);
            }
            else if (task != null && task.DueAt < DateTime.Now)
            {
                backColor = isSelected ? Color.FromArgb(255, 234, 214) : Color.FromArgb(255, 244, 232);
                foreColor = Color.FromArgb(168, 91, 25);
            }
            else if (isSelected)
            {
                backColor = Color.FromArgb(231, 239, 255);
            }

            using (var backgroundBrush = new SolidBrush(backColor))
            using (var textBrush = new SolidBrush(foreColor))
            {
                e.Graphics.FillRectangle(backgroundBrush, bounds);
                e.Graphics.DrawString(Convert.ToString(tasksListBox.Items[e.Index]), e.Font, textBrush, bounds.Left + 6, bounds.Top + 3);
            }

            e.DrawFocusRectangle();
        }

        private static Lead CloneLead(Lead source)
        {
            return new Lead
            {
                Id = source.Id,
                FullName = source.FullName,
                PhoneNumber = source.PhoneNumber,
                LeadSource = source.LeadSource,
                VisaType = source.VisaType,
                Country = source.Country,
                Notes = source.Notes,
                Stage = source.Stage,
                ManagerId = source.ManagerId,
                ManagerName = source.ManagerName,
                CreatedAt = source.CreatedAt,
                UpdatedAt = source.UpdatedAt
            };
        }

        private sealed class StageItem
        {
            public StageItem(LeadStage stage, string title)
            {
                Stage = stage;
                Title = title;
            }

            public LeadStage Stage { get; private set; }

            public string Title { get; private set; }

            public override string ToString()
            {
                return Title;
            }
        }
    }
}
