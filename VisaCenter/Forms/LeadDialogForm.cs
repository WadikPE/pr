using System;
using System.Linq;
using System.Windows.Forms;
using VisaCenter.Models;

namespace VisaCenter.Forms
{
    public partial class LeadDialogForm : Form
    {
        private readonly bool _allowManagerSelection;

        public LeadDialogForm()
        {
            InitializeComponent();
            Lead = new Lead();
            _allowManagerSelection = true;
        }

        public LeadDialogForm(System.Collections.Generic.IList<Manager> managers, Lead lead = null, bool allowManagerSelection = true, int? forcedManagerId = null)
        {
            InitializeComponent();
            _allowManagerSelection = allowManagerSelection;
            managerComboBox.DataSource = managers.ToList();
            managerComboBox.DisplayMember = "FullName";
            managerComboBox.ValueMember = "Id";
            managerComboBox.Enabled = allowManagerSelection;

            if (lead != null)
            {
                Text = "Редактирование лида";
                fullNameTextBox.Text = lead.FullName;
                phoneTextBox.Text = lead.PhoneNumber;
                sourceComboBox.Text = lead.LeadSource;
                visaTypeComboBox.Text = lead.VisaType;
                countryTextBox.Text = lead.Country;
                notesTextBox.Text = lead.Notes;
                Lead = lead;
            }
            else
            {
                Lead = new Lead();
            }

            if (forcedManagerId.HasValue)
            {
                managerComboBox.SelectedValue = forcedManagerId.Value;
                Lead.ManagerId = forcedManagerId.Value;
                var forcedManager = managers.FirstOrDefault(item => item.Id == forcedManagerId.Value);
                if (forcedManager != null)
                {
                    Lead.ManagerName = forcedManager.FullName;
                }
            }
            else if (Lead.ManagerId > 0)
            {
                managerComboBox.SelectedValue = Lead.ManagerId;
            }
        }

        public Lead Lead { get; private set; }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (Lead == null)
            {
                Lead = new Lead();
            }

            var manager = managerComboBox.SelectedItem as Manager;
            Lead.FullName = fullNameTextBox.Text.Trim();
            Lead.PhoneNumber = phoneTextBox.Text.Trim();
            Lead.LeadSource = sourceComboBox.Text.Trim();
            Lead.VisaType = visaTypeComboBox.Text.Trim();
            Lead.Country = countryTextBox.Text.Trim();
            Lead.Notes = notesTextBox.Text.Trim();
            Lead.ManagerId = manager != null ? manager.Id : Lead.ManagerId;
            Lead.ManagerName = manager != null ? manager.FullName : Lead.ManagerName;

            if (string.IsNullOrWhiteSpace(Lead.FullName) || string.IsNullOrWhiteSpace(Lead.PhoneNumber))
            {
                MessageBox.Show(this, "Заполните ФИО и телефон.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_allowManagerSelection && Lead.ManagerId <= 0)
            {
                MessageBox.Show(this, "Для лида должен быть указан ответственный менеджер.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
