using System.Drawing;
using System.Windows.Forms;

namespace VisaCenter.Forms
{
    partial class LeadDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label nameCaptionLabel;
        private Label phoneCaptionLabel;
        private Label visaCaptionLabel;
        private Label countryCaptionLabel;
        private Label sourceCaptionLabel;
        private Label managerCaptionLabel;
        private Label stageLabel;
        private Label nameValueLabel;
        private Label phoneValueLabel;
        private Label visaValueLabel;
        private Label countryValueLabel;
        private Label sourceValueLabel;
        private Label managerValueLabel;
        private TextBox notesTextBox;
        private TextBox commentTextBox;
        private TextBox taskTextBox;
        private DateTimePicker taskDatePicker;
        private ComboBox stageComboBox;
        private ListBox commentsListBox;
        private ListBox tasksListBox;
        private ListBox attachmentsListBox;
        private ListBox activityListBox;
        private Button addCommentButton;
        private Button addTaskButton;
        private Button attachButton;
        private Button moveStageButton;
        private Button editLeadButton;
        private Button saveNotesButton;
        private Button completeTaskButton;
        private Button openAttachmentButton;
        private Button refreshButton;
        private Label notesLabel;
        private Label commentsLabel;
        private Label tasksLabel;
        private Label filesLabel;
        private Label activityLabel;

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
            this.nameCaptionLabel = new System.Windows.Forms.Label();
            this.phoneCaptionLabel = new System.Windows.Forms.Label();
            this.visaCaptionLabel = new System.Windows.Forms.Label();
            this.countryCaptionLabel = new System.Windows.Forms.Label();
            this.sourceCaptionLabel = new System.Windows.Forms.Label();
            this.managerCaptionLabel = new System.Windows.Forms.Label();
            this.stageLabel = new System.Windows.Forms.Label();
            this.nameValueLabel = new System.Windows.Forms.Label();
            this.phoneValueLabel = new System.Windows.Forms.Label();
            this.visaValueLabel = new System.Windows.Forms.Label();
            this.countryValueLabel = new System.Windows.Forms.Label();
            this.sourceValueLabel = new System.Windows.Forms.Label();
            this.managerValueLabel = new System.Windows.Forms.Label();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.commentTextBox = new System.Windows.Forms.TextBox();
            this.taskTextBox = new System.Windows.Forms.TextBox();
            this.taskDatePicker = new System.Windows.Forms.DateTimePicker();
            this.stageComboBox = new System.Windows.Forms.ComboBox();
            this.commentsListBox = new System.Windows.Forms.ListBox();
            this.tasksListBox = new System.Windows.Forms.ListBox();
            this.attachmentsListBox = new System.Windows.Forms.ListBox();
            this.activityListBox = new System.Windows.Forms.ListBox();
            this.addCommentButton = new System.Windows.Forms.Button();
            this.addTaskButton = new System.Windows.Forms.Button();
            this.attachButton = new System.Windows.Forms.Button();
            this.moveStageButton = new System.Windows.Forms.Button();
            this.editLeadButton = new System.Windows.Forms.Button();
            this.saveNotesButton = new System.Windows.Forms.Button();
            this.completeTaskButton = new System.Windows.Forms.Button();
            this.openAttachmentButton = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.notesLabel = new System.Windows.Forms.Label();
            this.commentsLabel = new System.Windows.Forms.Label();
            this.tasksLabel = new System.Windows.Forms.Label();
            this.filesLabel = new System.Windows.Forms.Label();
            this.activityLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nameCaptionLabel
            // 
            this.nameCaptionLabel.Location = new System.Drawing.Point(32, 52);
            this.nameCaptionLabel.Name = "nameCaptionLabel";
            this.nameCaptionLabel.Size = new System.Drawing.Size(120, 25);
            this.nameCaptionLabel.TabIndex = 0;
            this.nameCaptionLabel.Text = "ФИО";
            // 
            // phoneCaptionLabel
            // 
            this.phoneCaptionLabel.Location = new System.Drawing.Point(352, 52);
            this.phoneCaptionLabel.Name = "phoneCaptionLabel";
            this.phoneCaptionLabel.Size = new System.Drawing.Size(120, 25);
            this.phoneCaptionLabel.TabIndex = 1;
            this.phoneCaptionLabel.Text = "Телефон";
            // 
            // visaCaptionLabel
            // 
            this.visaCaptionLabel.Location = new System.Drawing.Point(32, 116);
            this.visaCaptionLabel.Name = "visaCaptionLabel";
            this.visaCaptionLabel.Size = new System.Drawing.Size(120, 25);
            this.visaCaptionLabel.TabIndex = 2;
            this.visaCaptionLabel.Text = "Тип визы";
            // 
            // countryCaptionLabel
            // 
            this.countryCaptionLabel.Location = new System.Drawing.Point(352, 116);
            this.countryCaptionLabel.Name = "countryCaptionLabel";
            this.countryCaptionLabel.Size = new System.Drawing.Size(120, 25);
            this.countryCaptionLabel.TabIndex = 3;
            this.countryCaptionLabel.Text = "Страна";
            // 
            // sourceCaptionLabel
            // 
            this.sourceCaptionLabel.Location = new System.Drawing.Point(672, 52);
            this.sourceCaptionLabel.Name = "sourceCaptionLabel";
            this.sourceCaptionLabel.Size = new System.Drawing.Size(120, 25);
            this.sourceCaptionLabel.TabIndex = 4;
            this.sourceCaptionLabel.Text = "Источник";
            // 
            // managerCaptionLabel
            // 
            this.managerCaptionLabel.Location = new System.Drawing.Point(672, 116);
            this.managerCaptionLabel.Name = "managerCaptionLabel";
            this.managerCaptionLabel.Size = new System.Drawing.Size(120, 25);
            this.managerCaptionLabel.TabIndex = 5;
            this.managerCaptionLabel.Text = "Менеджер";
            // 
            // stageLabel
            // 
            this.stageLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.stageLabel.Location = new System.Drawing.Point(32, 174);
            this.stageLabel.Name = "stageLabel";
            this.stageLabel.Size = new System.Drawing.Size(120, 25);
            this.stageLabel.TabIndex = 6;
            this.stageLabel.Text = "Этап";
            // 
            // nameValueLabel
            // 
            this.nameValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.nameValueLabel.Location = new System.Drawing.Point(32, 76);
            this.nameValueLabel.Name = "nameValueLabel";
            this.nameValueLabel.Size = new System.Drawing.Size(280, 25);
            this.nameValueLabel.TabIndex = 7;
            // 
            // phoneValueLabel
            // 
            this.phoneValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.phoneValueLabel.Location = new System.Drawing.Point(352, 76);
            this.phoneValueLabel.Name = "phoneValueLabel";
            this.phoneValueLabel.Size = new System.Drawing.Size(280, 25);
            this.phoneValueLabel.TabIndex = 8;
            // 
            // visaValueLabel
            // 
            this.visaValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.visaValueLabel.Location = new System.Drawing.Point(32, 140);
            this.visaValueLabel.Name = "visaValueLabel";
            this.visaValueLabel.Size = new System.Drawing.Size(280, 25);
            this.visaValueLabel.TabIndex = 9;
            // 
            // countryValueLabel
            // 
            this.countryValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.countryValueLabel.Location = new System.Drawing.Point(352, 140);
            this.countryValueLabel.Name = "countryValueLabel";
            this.countryValueLabel.Size = new System.Drawing.Size(280, 25);
            this.countryValueLabel.TabIndex = 10;
            // 
            // sourceValueLabel
            // 
            this.sourceValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.sourceValueLabel.Location = new System.Drawing.Point(672, 76);
            this.sourceValueLabel.Name = "sourceValueLabel";
            this.sourceValueLabel.Size = new System.Drawing.Size(280, 25);
            this.sourceValueLabel.TabIndex = 11;
            // 
            // managerValueLabel
            // 
            this.managerValueLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.managerValueLabel.Location = new System.Drawing.Point(672, 140);
            this.managerValueLabel.Name = "managerValueLabel";
            this.managerValueLabel.Size = new System.Drawing.Size(280, 25);
            this.managerValueLabel.TabIndex = 12;
            // 
            // notesTextBox
            // 
            this.notesTextBox.BackColor = System.Drawing.Color.White;
            this.notesTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.notesTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.notesTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.notesTextBox.Location = new System.Drawing.Point(32, 250);
            this.notesTextBox.Multiline = true;
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.Size = new System.Drawing.Size(430, 97);
            this.notesTextBox.TabIndex = 18;
            // 
            // commentTextBox
            // 
            this.commentTextBox.BackColor = System.Drawing.Color.White;
            this.commentTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.commentTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.commentTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.commentTextBox.Location = new System.Drawing.Point(32, 577);
            this.commentTextBox.Name = "commentTextBox";
            this.commentTextBox.Size = new System.Drawing.Size(430, 25);
            this.commentTextBox.TabIndex = 22;
            // 
            // taskTextBox
            // 
            this.taskTextBox.BackColor = System.Drawing.Color.White;
            this.taskTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.taskTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.taskTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.taskTextBox.Location = new System.Drawing.Point(492, 547);
            this.taskTextBox.Name = "taskTextBox";
            this.taskTextBox.Size = new System.Drawing.Size(260, 25);
            this.taskTextBox.TabIndex = 27;
            // 
            // taskDatePicker
            // 
            this.taskDatePicker.Location = new System.Drawing.Point(492, 626);
            this.taskDatePicker.Name = "taskDatePicker";
            this.taskDatePicker.Size = new System.Drawing.Size(260, 25);
            this.taskDatePicker.TabIndex = 28;
            // 
            // stageComboBox
            // 
            this.stageComboBox.BackColor = System.Drawing.Color.White;
            this.stageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.stageComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stageComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.stageComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.stageComboBox.Location = new System.Drawing.Point(32, 200);
            this.stageComboBox.Name = "stageComboBox";
            this.stageComboBox.Size = new System.Drawing.Size(250, 25);
            this.stageComboBox.TabIndex = 13;
            // 
            // commentsListBox
            // 
            this.commentsListBox.ItemHeight = 17;
            this.commentsListBox.Location = new System.Drawing.Point(32, 414);
            this.commentsListBox.Name = "commentsListBox";
            this.commentsListBox.Size = new System.Drawing.Size(430, 157);
            this.commentsListBox.TabIndex = 21;
            // 
            // tasksListBox
            // 
            this.tasksListBox.ItemHeight = 17;
            this.tasksListBox.Location = new System.Drawing.Point(492, 250);
            this.tasksListBox.Name = "tasksListBox";
            this.tasksListBox.Size = new System.Drawing.Size(260, 293);
            this.tasksListBox.TabIndex = 25;
            // 
            // attachmentsListBox
            // 
            this.attachmentsListBox.ItemHeight = 17;
            this.attachmentsListBox.Location = new System.Drawing.Point(782, 250);
            this.attachmentsListBox.Name = "attachmentsListBox";
            this.attachmentsListBox.Size = new System.Drawing.Size(380, 140);
            this.attachmentsListBox.TabIndex = 31;
            this.attachmentsListBox.DoubleClick += new System.EventHandler(this.attachmentsListBox_DoubleClick);
            // 
            // activityListBox
            // 
            this.activityListBox.ItemHeight = 17;
            this.activityListBox.Location = new System.Drawing.Point(782, 516);
            this.activityListBox.Name = "activityListBox";
            this.activityListBox.Size = new System.Drawing.Size(380, 225);
            this.activityListBox.TabIndex = 35;
            // 
            // addCommentButton
            // 
            this.addCommentButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.addCommentButton.FlatAppearance.BorderSize = 0;
            this.addCommentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCommentButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.addCommentButton.ForeColor = System.Drawing.Color.White;
            this.addCommentButton.Location = new System.Drawing.Point(32, 612);
            this.addCommentButton.Name = "addCommentButton";
            this.addCommentButton.Size = new System.Drawing.Size(200, 39);
            this.addCommentButton.TabIndex = 23;
            this.addCommentButton.Text = "Добавить комментарий";
            this.addCommentButton.UseVisualStyleBackColor = false;
            this.addCommentButton.Click += new System.EventHandler(this.addCommentButton_Click);
            // 
            // addTaskButton
            // 
            this.addTaskButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.addTaskButton.FlatAppearance.BorderSize = 0;
            this.addTaskButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addTaskButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.addTaskButton.ForeColor = System.Drawing.Color.White;
            this.addTaskButton.Location = new System.Drawing.Point(492, 666);
            this.addTaskButton.Name = "addTaskButton";
            this.addTaskButton.Size = new System.Drawing.Size(200, 39);
            this.addTaskButton.TabIndex = 29;
            this.addTaskButton.Text = "Создать задачу";
            this.addTaskButton.UseVisualStyleBackColor = false;
            this.addTaskButton.Click += new System.EventHandler(this.addTaskButton_Click);
            // 
            // attachButton
            // 
            this.attachButton.BackColor = System.Drawing.Color.White;
            this.attachButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.attachButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.attachButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.attachButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.attachButton.Location = new System.Drawing.Point(782, 396);
            this.attachButton.Name = "attachButton";
            this.attachButton.Size = new System.Drawing.Size(193, 39);
            this.attachButton.TabIndex = 32;
            this.attachButton.Text = "Прикрепить документ";
            this.attachButton.UseVisualStyleBackColor = false;
            this.attachButton.Click += new System.EventHandler(this.attachButton_Click);
            // 
            // moveStageButton
            // 
            this.moveStageButton.BackColor = System.Drawing.Color.White;
            this.moveStageButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.moveStageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.moveStageButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.moveStageButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.moveStageButton.Location = new System.Drawing.Point(298, 196);
            this.moveStageButton.Name = "moveStageButton";
            this.moveStageButton.Size = new System.Drawing.Size(164, 33);
            this.moveStageButton.TabIndex = 14;
            this.moveStageButton.Text = "Перевести";
            this.moveStageButton.UseVisualStyleBackColor = false;
            this.moveStageButton.Click += new System.EventHandler(this.moveStageButton_Click);
            // 
            // editLeadButton
            // 
            this.editLeadButton.BackColor = System.Drawing.Color.White;
            this.editLeadButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.editLeadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editLeadButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.editLeadButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.editLeadButton.Location = new System.Drawing.Point(1010, 116);
            this.editLeadButton.Name = "editLeadButton";
            this.editLeadButton.Size = new System.Drawing.Size(152, 37);
            this.editLeadButton.TabIndex = 16;
            this.editLeadButton.Text = "Редактировать";
            this.editLeadButton.UseVisualStyleBackColor = false;
            this.editLeadButton.Click += new System.EventHandler(this.editLeadButton_Click);
            // 
            // saveNotesButton
            // 
            this.saveNotesButton.BackColor = System.Drawing.Color.White;
            this.saveNotesButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.saveNotesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveNotesButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.saveNotesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.saveNotesButton.Location = new System.Drawing.Point(262, 360);
            this.saveNotesButton.Name = "saveNotesButton";
            this.saveNotesButton.Size = new System.Drawing.Size(200, 39);
            this.saveNotesButton.TabIndex = 19;
            this.saveNotesButton.Text = "Сохранить заметки";
            this.saveNotesButton.UseVisualStyleBackColor = false;
            this.saveNotesButton.Click += new System.EventHandler(this.saveNotesButton_Click);
            // 
            // completeTaskButton
            // 
            this.completeTaskButton.BackColor = System.Drawing.Color.White;
            this.completeTaskButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.completeTaskButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.completeTaskButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.completeTaskButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.completeTaskButton.Location = new System.Drawing.Point(492, 578);
            this.completeTaskButton.Name = "completeTaskButton";
            this.completeTaskButton.Size = new System.Drawing.Size(200, 33);
            this.completeTaskButton.TabIndex = 26;
            this.completeTaskButton.Text = "Отметить выполненной";
            this.completeTaskButton.UseVisualStyleBackColor = false;
            this.completeTaskButton.Click += new System.EventHandler(this.completeTaskButton_Click);
            // 
            // openAttachmentButton
            // 
            this.openAttachmentButton.BackColor = System.Drawing.Color.White;
            this.openAttachmentButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(227)))), ((int)(((byte)(235)))));
            this.openAttachmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openAttachmentButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.openAttachmentButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(69)))));
            this.openAttachmentButton.Location = new System.Drawing.Point(981, 396);
            this.openAttachmentButton.Name = "openAttachmentButton";
            this.openAttachmentButton.Size = new System.Drawing.Size(181, 39);
            this.openAttachmentButton.TabIndex = 33;
            this.openAttachmentButton.Text = "Открыть документ";
            this.openAttachmentButton.UseVisualStyleBackColor = false;
            this.openAttachmentButton.Click += new System.EventHandler(this.openAttachmentButton_Click);
            // 
            // refreshButton
            // 
            this.refreshButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.refreshButton.FlatAppearance.BorderSize = 0;
            this.refreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.refreshButton.ForeColor = System.Drawing.Color.White;
            this.refreshButton.Location = new System.Drawing.Point(1010, 52);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(152, 37);
            this.refreshButton.TabIndex = 15;
            this.refreshButton.Text = "Обновить";
            this.refreshButton.UseVisualStyleBackColor = false;
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            // 
            // notesLabel
            // 
            this.notesLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.notesLabel.Location = new System.Drawing.Point(32, 222);
            this.notesLabel.Name = "notesLabel";
            this.notesLabel.Size = new System.Drawing.Size(120, 25);
            this.notesLabel.TabIndex = 17;
            this.notesLabel.Text = "Заметки";
            // 
            // commentsLabel
            // 
            this.commentsLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.commentsLabel.Location = new System.Drawing.Point(32, 386);
            this.commentsLabel.Name = "commentsLabel";
            this.commentsLabel.Size = new System.Drawing.Size(140, 25);
            this.commentsLabel.TabIndex = 20;
            this.commentsLabel.Text = "Комментарии";
            // 
            // tasksLabel
            // 
            this.tasksLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.tasksLabel.Location = new System.Drawing.Point(492, 222);
            this.tasksLabel.Name = "tasksLabel";
            this.tasksLabel.Size = new System.Drawing.Size(120, 25);
            this.tasksLabel.TabIndex = 24;
            this.tasksLabel.Text = "Задачи";
            // 
            // filesLabel
            // 
            this.filesLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.filesLabel.Location = new System.Drawing.Point(782, 222);
            this.filesLabel.Name = "filesLabel";
            this.filesLabel.Size = new System.Drawing.Size(120, 25);
            this.filesLabel.TabIndex = 30;
            this.filesLabel.Text = "Документы";
            // 
            // activityLabel
            // 
            this.activityLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.activityLabel.Location = new System.Drawing.Point(778, 488);
            this.activityLabel.Name = "activityLabel";
            this.activityLabel.Size = new System.Drawing.Size(180, 25);
            this.activityLabel.TabIndex = 34;
            this.activityLabel.Text = "История действий";
            // 
            // LeadDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1174, 783);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.nameCaptionLabel);
            this.Controls.Add(this.phoneCaptionLabel);
            this.Controls.Add(this.visaCaptionLabel);
            this.Controls.Add(this.countryCaptionLabel);
            this.Controls.Add(this.sourceCaptionLabel);
            this.Controls.Add(this.managerCaptionLabel);
            this.Controls.Add(this.stageLabel);
            this.Controls.Add(this.nameValueLabel);
            this.Controls.Add(this.phoneValueLabel);
            this.Controls.Add(this.visaValueLabel);
            this.Controls.Add(this.countryValueLabel);
            this.Controls.Add(this.sourceValueLabel);
            this.Controls.Add(this.managerValueLabel);
            this.Controls.Add(this.stageComboBox);
            this.Controls.Add(this.moveStageButton);
            this.Controls.Add(this.editLeadButton);
            this.Controls.Add(this.notesLabel);
            this.Controls.Add(this.notesTextBox);
            this.Controls.Add(this.saveNotesButton);
            this.Controls.Add(this.commentsLabel);
            this.Controls.Add(this.commentsListBox);
            this.Controls.Add(this.commentTextBox);
            this.Controls.Add(this.addCommentButton);
            this.Controls.Add(this.tasksLabel);
            this.Controls.Add(this.tasksListBox);
            this.Controls.Add(this.completeTaskButton);
            this.Controls.Add(this.taskTextBox);
            this.Controls.Add(this.taskDatePicker);
            this.Controls.Add(this.addTaskButton);
            this.Controls.Add(this.filesLabel);
            this.Controls.Add(this.attachmentsListBox);
            this.Controls.Add(this.attachButton);
            this.Controls.Add(this.openAttachmentButton);
            this.Controls.Add(this.activityLabel);
            this.Controls.Add(this.activityListBox);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "LeadDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Карточка клиента";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
