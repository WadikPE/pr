using System;
using System.Drawing;
using System.Windows.Forms;
using VisaCenter.Models;
using VisaCenter.Services;
using VisaCenter.Styling;

namespace VisaCenter.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        public LoginForm()
        {
            _authService = new AuthService();
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            var selectedRole = roleManagerRadio.Checked ? "Менеджер" : roleAdminRadio.Checked ? "Администратор" : "Клиент";
            if (selectedRole == "Клиент")
            {
                MessageBox.Show(this, "Роль 'Клиент' пока не поддерживается, потому что для клиентов нет отдельной таблицы в БД.", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Manager manager;
            try
            {
                manager = _authService.Authenticate(loginTextBox.Text.Trim(), passwordTextBox.Text, selectedRole);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось выполнить вход в БД:\n" + ex.Message, "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (manager == null)
            {
                MessageBox.Show(this, "Неверный логин, пароль или роль.", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hide();
            using (var form = new MainForm(new LeadBoardService(), manager.Email, manager.RoleName))
            {
                form.ShowDialog(this);
            }

            Show();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void logoPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(AppTheme.Primary))
            {
                e.Graphics.FillEllipse(brush, 18, 18, 102, 102);
            }

            TextRenderer.DrawText(
                e.Graphics,
                "VC",
                new Font("Segoe UI", 28F, FontStyle.Bold),
                new Rectangle(0, 0, 138, 138),
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
