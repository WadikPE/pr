using System.Drawing;
using System.Windows.Forms;
using VisaCenter.Styling;

namespace VisaCenter.Forms
{
    partial class LeadDialogForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label headerLabel;
        private Label fullNameLabel;
        private Label phoneLabel;
        private Label sourceLabel;
        private Label visaTypeLabel;
        private Label countryLabel;
        private Label managerLabel;
        private Label notesLabel;
        private TextBox fullNameTextBox;
        private TextBox phoneTextBox;
        private ComboBox sourceComboBox;
        private ComboBox visaTypeComboBox;
        private TextBox countryTextBox;
        private ComboBox managerComboBox;
        private TextBox notesTextBox;
        private Button saveButton;
        private Button cancelButton;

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
            this.headerLabel = new System.Windows.Forms.Label();
            this.fullNameLabel = new System.Windows.Forms.Label();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.sourceLabel = new System.Windows.Forms.Label();
            this.visaTypeLabel = new System.Windows.Forms.Label();
            this.countryLabel = new System.Windows.Forms.Label();
            this.managerLabel = new System.Windows.Forms.Label();
            this.notesLabel = new System.Windows.Forms.Label();
            this.fullNameTextBox = new System.Windows.Forms.TextBox();
            this.phoneTextBox = new System.Windows.Forms.TextBox();
            this.sourceComboBox = new System.Windows.Forms.ComboBox();
            this.visaTypeComboBox = new System.Windows.Forms.ComboBox();
            this.countryTextBox = new System.Windows.Forms.TextBox();
            this.managerComboBox = new System.Windows.Forms.ComboBox();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // headerLabel
            // 
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.headerLabel.Location = new System.Drawing.Point(32, 24);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(260, 36);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Карточка лида";
            // 
            // fullNameLabel
            // 
            this.fullNameLabel.Location = new System.Drawing.Point(34, 86);
            this.fullNameLabel.Name = "fullNameLabel";
            this.fullNameLabel.Size = new System.Drawing.Size(120, 24);
            this.fullNameLabel.TabIndex = 1;
            this.fullNameLabel.Text = "ФИО";
            // 
            // phoneLabel
            // 
            this.phoneLabel.Location = new System.Drawing.Point(34, 154);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Size = new System.Drawing.Size(120, 24);
            this.phoneLabel.TabIndex = 3;
            this.phoneLabel.Text = "Телефон";
            // 
            // sourceLabel
            // 
            this.sourceLabel.Location = new System.Drawing.Point(304, 154);
            this.sourceLabel.Name = "sourceLabel";
            this.sourceLabel.Size = new System.Drawing.Size(120, 24);
            this.sourceLabel.TabIndex = 5;
            this.sourceLabel.Text = "Источник";
            // 
            // visaTypeLabel
            // 
            this.visaTypeLabel.Location = new System.Drawing.Point(34, 222);
            this.visaTypeLabel.Name = "visaTypeLabel";
            this.visaTypeLabel.Size = new System.Drawing.Size(120, 24);
            this.visaTypeLabel.TabIndex = 7;
            this.visaTypeLabel.Text = "Тип визы";
            // 
            // countryLabel
            // 
            this.countryLabel.Location = new System.Drawing.Point(304, 222);
            this.countryLabel.Name = "countryLabel";
            this.countryLabel.Size = new System.Drawing.Size(120, 24);
            this.countryLabel.TabIndex = 9;
            this.countryLabel.Text = "Страна";
            // 
            // managerLabel
            // 
            this.managerLabel.Location = new System.Drawing.Point(34, 290);
            this.managerLabel.Name = "managerLabel";
            this.managerLabel.Size = new System.Drawing.Size(120, 24);
            this.managerLabel.TabIndex = 11;
            this.managerLabel.Text = "Менеджер";
            // 
            // notesLabel
            // 
            this.notesLabel.Location = new System.Drawing.Point(34, 358);
            this.notesLabel.Name = "notesLabel";
            this.notesLabel.Size = new System.Drawing.Size(120, 24);
            this.notesLabel.TabIndex = 13;
            this.notesLabel.Text = "Заметки";
            // 
            // fullNameTextBox
            // 
            this.fullNameTextBox.BackColor = System.Drawing.Color.White;
            this.fullNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fullNameTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fullNameTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.fullNameTextBox.Location = new System.Drawing.Point(34, 112);
            this.fullNameTextBox.Name = "fullNameTextBox";
            this.fullNameTextBox.Size = new System.Drawing.Size(512, 25);
            this.fullNameTextBox.TabIndex = 2;
            // 
            // phoneTextBox
            // 
            this.phoneTextBox.BackColor = System.Drawing.Color.White;
            this.phoneTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phoneTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.phoneTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.phoneTextBox.Location = new System.Drawing.Point(34, 180);
            this.phoneTextBox.Name = "phoneTextBox";
            this.phoneTextBox.Size = new System.Drawing.Size(242, 25);
            this.phoneTextBox.TabIndex = 4;
            // 
            // sourceComboBox
            // 
            this.sourceComboBox.BackColor = System.Drawing.Color.White;
            this.sourceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sourceComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sourceComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.sourceComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.sourceComboBox.Items.AddRange(new object[] {
            "Форма записи",
            "Интернет-портал",
            "ВКонтакте",
            "Рекомендация",
            "WIX"});
            this.sourceComboBox.Location = new System.Drawing.Point(304, 180);
            this.sourceComboBox.Name = "sourceComboBox";
            this.sourceComboBox.Size = new System.Drawing.Size(242, 25);
            this.sourceComboBox.TabIndex = 6;
            // 
            // visaTypeComboBox
            // 
            this.visaTypeComboBox.BackColor = System.Drawing.Color.White;
            this.visaTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visaTypeComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.visaTypeComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.visaTypeComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.visaTypeComboBox.Items.AddRange(new object[] {
            "Туристическая",
            "Гостевая",
            "Студенческая",
            "Рабочая",
            "Бизнес"});
            this.visaTypeComboBox.Location = new System.Drawing.Point(34, 248);
            this.visaTypeComboBox.Name = "visaTypeComboBox";
            this.visaTypeComboBox.Size = new System.Drawing.Size(242, 25);
            this.visaTypeComboBox.TabIndex = 8;
            // 
            // countryTextBox
            // 
            this.countryTextBox.BackColor = System.Drawing.Color.White;
            this.countryTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.countryTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.countryTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.countryTextBox.Location = new System.Drawing.Point(304, 248);
            this.countryTextBox.Name = "countryTextBox";
            this.countryTextBox.Size = new System.Drawing.Size(242, 25);
            this.countryTextBox.TabIndex = 10;
            // 
            // managerComboBox
            // 
            this.managerComboBox.BackColor = System.Drawing.Color.White;
            this.managerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.managerComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.managerComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.managerComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.managerComboBox.Location = new System.Drawing.Point(34, 316);
            this.managerComboBox.Name = "managerComboBox";
            this.managerComboBox.Size = new System.Drawing.Size(512, 25);
            this.managerComboBox.TabIndex = 12;
            // 
            // notesTextBox
            // 
            this.notesTextBox.BackColor = System.Drawing.Color.White;
            this.notesTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.notesTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.notesTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.notesTextBox.Location = new System.Drawing.Point(34, 384);
            this.notesTextBox.Multiline = true;
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.Size = new System.Drawing.Size(512, 86);
            this.notesTextBox.TabIndex = 14;
            // 
            // saveButton
            // 
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.saveButton.FlatAppearance.BorderSize = 0;
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.Location = new System.Drawing.Point(286, 486);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(126, 40);
            this.saveButton.TabIndex = 15;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.Color.White;
            this.cancelButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.cancelButton.Location = new System.Drawing.Point(420, 486);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(126, 40);
            this.cancelButton.TabIndex = 16;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // LeadDialogForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(580, 540);
            this.Controls.Add(this.headerLabel);
            this.Controls.Add(this.fullNameLabel);
            this.Controls.Add(this.fullNameTextBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.phoneTextBox);
            this.Controls.Add(this.sourceLabel);
            this.Controls.Add(this.sourceComboBox);
            this.Controls.Add(this.visaTypeLabel);
            this.Controls.Add(this.visaTypeComboBox);
            this.Controls.Add(this.countryLabel);
            this.Controls.Add(this.countryTextBox);
            this.Controls.Add(this.managerLabel);
            this.Controls.Add(this.managerComboBox);
            this.Controls.Add(this.notesLabel);
            this.Controls.Add(this.notesTextBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.cancelButton);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LeadDialogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Новый лид";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
