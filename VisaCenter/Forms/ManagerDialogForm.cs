using System;
using System.Windows.Forms;
using VisaCenter.Models;

namespace VisaCenter.Forms
{
    public partial class ManagerDialogForm : Form
    {
        private readonly bool _requirePassword;

        public ManagerDialogForm()
            : this(null, true)
        {
        }

        public ManagerDialogForm(Manager manager, bool requirePassword)
        {
            InitializeComponent();
            _requirePassword = requirePassword;

            roleComboBox.Items.Add("Менеджер");
            roleComboBox.Items.Add("Администратор");
            roleComboBox.SelectedIndex = 0;

            if (manager != null)
            {
                Text = "Редактирование менеджера";
                titleLabel.Text = "Редактирование менеджера";
                fullNameTextBox.Text = manager.FullName;
                emailTextBox.Text = manager.Email;
                roleComboBox.SelectedItem = manager.RoleName;
            }

            if (!_requirePassword)
            {
                passwordLabel.Visible = false;
                passwordTextBox.Visible = false;
                roleLabel.Top = passwordLabel.Top;
                roleComboBox.Top = passwordTextBox.Top;
                saveButton.Top = 278;
                cancelButton.Top = 278;
                Height = 370;
            }
        }

        public string ManagerFullName
        {
            get { return fullNameTextBox.Text.Trim(); }
        }

        public string ManagerEmail
        {
            get { return emailTextBox.Text.Trim(); }
        }

        public string ManagerPassword
        {
            get { return passwordTextBox.Text.Trim(); }
        }

        public string ManagerRole
        {
            get { return Convert.ToString(roleComboBox.SelectedItem); }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ManagerFullName) ||
                string.IsNullOrWhiteSpace(ManagerEmail) ||
                string.IsNullOrWhiteSpace(ManagerRole) ||
                (_requirePassword && string.IsNullOrWhiteSpace(ManagerPassword)))
            {
                MessageBox.Show(this, "Заполните обязательные поля менеджера.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
