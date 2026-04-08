using System.Drawing;
using System.Windows.Forms;
using VisaCenter.Styling;

namespace VisaCenter.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel cardPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private TextBox loginTextBox;
        private TextBox passwordTextBox;
        private CheckBox rememberCheckBox;
        private Button loginButton;
        private Button cancelButton;
        private RadioButton roleManagerRadio;
        private RadioButton roleAdminRadio;
        private RadioButton roleClientRadio;
        private Label loginLabel;
        private Label passwordLabel;
        private Panel logoPanel;
        private Label logoLabel;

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
            this.cardPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.logoLabel = new System.Windows.Forms.Label();
            this.loginLabel = new System.Windows.Forms.Label();
            this.loginTextBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.rememberCheckBox = new System.Windows.Forms.CheckBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.roleManagerRadio = new System.Windows.Forms.RadioButton();
            this.roleAdminRadio = new System.Windows.Forms.RadioButton();
            this.roleClientRadio = new System.Windows.Forms.RadioButton();
            this.logoPanel = new System.Windows.Forms.Panel();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.cardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPanel.Controls.Add(this.logoPanel);
            this.cardPanel.Controls.Add(this.titleLabel);
            this.cardPanel.Controls.Add(this.subtitleLabel);
            this.cardPanel.Controls.Add(this.logoLabel);
            this.cardPanel.Controls.Add(this.loginLabel);
            this.cardPanel.Controls.Add(this.loginTextBox);
            this.cardPanel.Controls.Add(this.passwordLabel);
            this.cardPanel.Controls.Add(this.passwordTextBox);
            this.cardPanel.Controls.Add(this.rememberCheckBox);
            this.cardPanel.Controls.Add(this.loginButton);
            this.cardPanel.Controls.Add(this.cancelButton);
            this.cardPanel.Controls.Add(this.roleManagerRadio);
            this.cardPanel.Controls.Add(this.roleAdminRadio);
            this.cardPanel.Controls.Add(this.roleClientRadio);
            this.cardPanel.Location = new System.Drawing.Point(210, 78);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(760, 560);
            this.cardPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.titleLabel.Location = new System.Drawing.Point(78, 18);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(260, 42);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Авторизация";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(124)))), ((int)(((byte)(144)))));
            this.subtitleLabel.Location = new System.Drawing.Point(78, 62);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(220, 48);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Войдите в CRM для работы с лидами, задачами и отчетами.";
            // 
            // logoLabel
            // 
            this.logoLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.logoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.logoLabel.Location = new System.Drawing.Point(257, 198);
            this.logoLabel.Name = "logoLabel";
            this.logoLabel.Size = new System.Drawing.Size(250, 36);
            this.logoLabel.TabIndex = 3;
            this.logoLabel.Text = "Visa Center CRM";
            this.logoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // loginLabel
            // 
            this.loginLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.loginLabel.Location = new System.Drawing.Point(124, 274);
            this.loginLabel.Name = "loginLabel";
            this.loginLabel.Size = new System.Drawing.Size(100, 28);
            this.loginLabel.TabIndex = 4;
            this.loginLabel.Text = "Логин";
            // 
            // loginTextBox
            // 
            this.loginTextBox.BackColor = System.Drawing.Color.White;
            this.loginTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.loginTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.loginTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.loginTextBox.Location = new System.Drawing.Point(240, 271);
            this.loginTextBox.Name = "loginTextBox";
            this.loginTextBox.Size = new System.Drawing.Size(324, 25);
            this.loginTextBox.TabIndex = 5;
            this.loginTextBox.Text = "manager@visacenter.local";
            // 
            // passwordLabel
            // 
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.Location = new System.Drawing.Point(124, 332);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(100, 28);
            this.passwordLabel.TabIndex = 6;
            this.passwordLabel.Text = "Пароль";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.BackColor = System.Drawing.Color.White;
            this.passwordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.passwordTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.passwordTextBox.Location = new System.Drawing.Point(240, 329);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(324, 25);
            this.passwordTextBox.TabIndex = 7;
            this.passwordTextBox.Text = "123456";
            this.passwordTextBox.UseSystemPasswordChar = true;
            // 
            // rememberCheckBox
            // 
            this.rememberCheckBox.Checked = true;
            this.rememberCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rememberCheckBox.Location = new System.Drawing.Point(240, 376);
            this.rememberCheckBox.Name = "rememberCheckBox";
            this.rememberCheckBox.Size = new System.Drawing.Size(160, 28);
            this.rememberCheckBox.TabIndex = 8;
            this.rememberCheckBox.Text = "Запомнить меня";
            // 
            // loginButton
            // 
            this.loginButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.loginButton.FlatAppearance.BorderSize = 0;
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.loginButton.ForeColor = System.Drawing.Color.White;
            this.loginButton.Location = new System.Drawing.Point(240, 428);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(154, 44);
            this.loginButton.TabIndex = 9;
            this.loginButton.Text = "Войти";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.Color.White;
            this.cancelButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.cancelButton.Location = new System.Drawing.Point(410, 428);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(154, 44);
            this.cancelButton.TabIndex = 10;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // roleManagerRadio
            // 
            this.roleManagerRadio.Checked = true;
            this.roleManagerRadio.Location = new System.Drawing.Point(168, 504);
            this.roleManagerRadio.Name = "roleManagerRadio";
            this.roleManagerRadio.Size = new System.Drawing.Size(130, 28);
            this.roleManagerRadio.TabIndex = 11;
            this.roleManagerRadio.TabStop = true;
            this.roleManagerRadio.Text = "Менеджер";
            // 
            // roleAdminRadio
            // 
            this.roleAdminRadio.Location = new System.Drawing.Point(328, 504);
            this.roleAdminRadio.Name = "roleAdminRadio";
            this.roleAdminRadio.Size = new System.Drawing.Size(160, 28);
            this.roleAdminRadio.TabIndex = 12;
            this.roleAdminRadio.Text = "Администратор";
            // 
            // roleClientRadio
            // 
            this.roleClientRadio.Location = new System.Drawing.Point(518, 504);
            this.roleClientRadio.Name = "roleClientRadio";
            this.roleClientRadio.Size = new System.Drawing.Size(100, 28);
            this.roleClientRadio.TabIndex = 13;
            this.roleClientRadio.Text = "Клиент";
            // 
            // logoPanel
            // 
            this.logoPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            this.logoPanel.Location = new System.Drawing.Point(311, 45);
            this.logoPanel.Name = "logoPanel";
            this.logoPanel.Size = new System.Drawing.Size(138, 138);
            this.logoPanel.TabIndex = 2;
            this.logoPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.logoPanel_Paint);
            // 
            // LoginForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(227)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.cardPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CRM Виза Центр - Вход";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
