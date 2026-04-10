using System;
using System.Windows.Forms;

namespace VisaCenter.Forms
{
    public partial class ManagerPasswordForm : Form
    {
        public ManagerPasswordForm(string managerName)
        {
            InitializeComponent();
            managerLabel.Text = "Менеджер: " + managerName;
        }

        public string PasswordValue
        {
            get { return passwordTextBox.Text.Trim(); }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PasswordValue))
            {
                MessageBox.Show(this, "Введите новый пароль.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
