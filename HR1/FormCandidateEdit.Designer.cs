namespace HR1
{
    partial class FormCandidateEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSkills;
        private System.Windows.Forms.TextBox txtPortfolioLink;
        private System.Windows.Forms.TextBox txtExpectedSalary;
        private System.Windows.Forms.ComboBox cmbSource;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.ComboBox cmbExperience;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.ComboBox cmbDesiredEmploymentType;
        private System.Windows.Forms.ComboBox cmbDesiredWorkSchedule;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSelectSkills;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblSkills;
        private System.Windows.Forms.Label lblPortfolioLink;
        private System.Windows.Forms.Label lblExpectedSalary;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblExperience;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblDesiredEmploymentType;
        private System.Windows.Forms.Label lblDesiredWorkSchedule;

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
            txtFullName = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtSkills = new TextBox();
            txtPortfolioLink = new TextBox();
            txtExpectedSalary = new TextBox();
            cmbSource = new ComboBox();
            txtNotes = new TextBox();
            cmbExperience = new ComboBox();
            cmbLevel = new ComboBox();
            cmbDesiredEmploymentType = new ComboBox();
            cmbDesiredWorkSchedule = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            btnSelectSkills = new Button();
            lblFullName = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblSkills = new Label();
            lblPortfolioLink = new Label();
            lblExpectedSalary = new Label();
            lblSource = new Label();
            lblNotes = new Label();
            lblExperience = new Label();
            lblLevel = new Label();
            lblDesiredEmploymentType = new Label();
            lblDesiredWorkSchedule = new Label();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 9F);
            txtFullName.Location = new Point(183, 27);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(331, 27);
            txtFullName.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 9F);
            txtPhone.Location = new Point(183, 73);
            txtPhone.Margin = new Padding(3, 4, 3, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(331, 27);
            txtPhone.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(183, 120);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(331, 27);
            txtEmail.TabIndex = 5;
            // 
            // txtSkills
            // 
            txtSkills.Font = new Font("Segoe UI", 9F);
            txtSkills.Location = new Point(183, 167);
            txtSkills.Margin = new Padding(3, 4, 3, 4);
            txtSkills.Name = "txtSkills";
            txtSkills.Size = new Size(222, 27);
            txtSkills.TabIndex = 7;
            // 
            // txtPortfolioLink
            // 
            txtPortfolioLink.Font = new Font("Segoe UI", 9F);
            txtPortfolioLink.Location = new Point(183, 213);
            txtPortfolioLink.Margin = new Padding(3, 4, 3, 4);
            txtPortfolioLink.Name = "txtPortfolioLink";
            txtPortfolioLink.Size = new Size(331, 27);
            txtPortfolioLink.TabIndex = 9;
            // 
            // txtExpectedSalary
            // 
            txtExpectedSalary.Font = new Font("Segoe UI", 9F);
            txtExpectedSalary.Location = new Point(183, 400);
            txtExpectedSalary.Margin = new Padding(3, 4, 3, 4);
            txtExpectedSalary.Name = "txtExpectedSalary";
            txtExpectedSalary.Size = new Size(331, 27);
            txtExpectedSalary.TabIndex = 12;
            // 
            // cmbSource
            // 
            cmbSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSource.Font = new Font("Segoe UI", 9F);
            cmbSource.FormattingEnabled = true;
            cmbSource.Location = new Point(183, 498);
            cmbSource.Margin = new Padding(3, 4, 3, 4);
            cmbSource.Name = "cmbSource";
            cmbSource.Size = new Size(331, 28);
            cmbSource.TabIndex = 14;
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 9F);
            txtNotes.Location = new Point(183, 548);
            txtNotes.Margin = new Padding(3, 4, 3, 4);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(331, 105);
            txtNotes.TabIndex = 16;
            // 
            // cmbExperience
            // 
            cmbExperience.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExperience.Font = new Font("Segoe UI", 9F);
            cmbExperience.FormattingEnabled = true;
            cmbExperience.Items.AddRange(new object[] { "Без опыта", "От 1 до 3 лет", "От 3 до 6 лет", "Более 6 лет" });
            cmbExperience.Location = new Point(183, 260);
            cmbExperience.Margin = new Padding(3, 4, 3, 4);
            cmbExperience.Name = "cmbExperience";
            cmbExperience.Size = new Size(331, 28);
            cmbExperience.TabIndex = 18;
            // 
            // cmbLevel
            // 
            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.Font = new Font("Segoe UI", 9F);
            cmbLevel.FormattingEnabled = true;
            cmbLevel.Items.AddRange(new object[] { "Junior", "Middle", "Senior", "Lead" });
            cmbLevel.Location = new Point(183, 307);
            cmbLevel.Margin = new Padding(3, 4, 3, 4);
            cmbLevel.Name = "cmbLevel";
            cmbLevel.Size = new Size(331, 28);
            cmbLevel.TabIndex = 20;
            // 
            // cmbDesiredEmploymentType
            // 
            cmbDesiredEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDesiredEmploymentType.Font = new Font("Segoe UI", 9F);
            cmbDesiredEmploymentType.FormattingEnabled = true;
            cmbDesiredEmploymentType.Items.AddRange(new object[] { "Полная занятость", "Частичная занятость", "Стажировка", "Проектная работа" });
            cmbDesiredEmploymentType.Location = new Point(183, 448);
            cmbDesiredEmploymentType.Margin = new Padding(3, 4, 3, 4);
            cmbDesiredEmploymentType.Name = "cmbDesiredEmploymentType";
            cmbDesiredEmploymentType.Size = new Size(331, 28);
            cmbDesiredEmploymentType.TabIndex = 22;
            // 
            // cmbDesiredWorkSchedule
            // 
            cmbDesiredWorkSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDesiredWorkSchedule.Font = new Font("Segoe UI", 9F);
            cmbDesiredWorkSchedule.FormattingEnabled = true;
            cmbDesiredWorkSchedule.Items.AddRange(new object[] { "Офис", "Удалённо", "Гибрид" });
            cmbDesiredWorkSchedule.Location = new Point(183, 354);
            cmbDesiredWorkSchedule.Margin = new Padding(3, 4, 3, 4);
            cmbDesiredWorkSchedule.Name = "cmbDesiredWorkSchedule";
            cmbDesiredWorkSchedule.Size = new Size(331, 28);
            cmbDesiredWorkSchedule.TabIndex = 24;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 150, 136);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(183, 684);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(149, 47);
            btnSave.TabIndex = 26;
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(365, 684);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(149, 47);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "ОТМЕНА";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSelectSkills
            // 
            btnSelectSkills.BackColor = Color.FromArgb(63, 81, 181);
            btnSelectSkills.FlatAppearance.BorderSize = 0;
            btnSelectSkills.FlatStyle = FlatStyle.Flat;
            btnSelectSkills.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnSelectSkills.ForeColor = Color.White;
            btnSelectSkills.Location = new Point(417, 167);
            btnSelectSkills.Margin = new Padding(3, 4, 3, 4);
            btnSelectSkills.Name = "btnSelectSkills";
            btnSelectSkills.Size = new Size(97, 31);
            btnSelectSkills.TabIndex = 8;
            btnSelectSkills.Text = "Выбрать...";
            btnSelectSkills.UseVisualStyleBackColor = false;
            btnSelectSkills.Click += btnSelectSkills_Click;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(23, 31);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(45, 20);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "ФИО:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(23, 77);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(72, 20);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Телефон:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(23, 124);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // lblSkills
            // 
            lblSkills.AutoSize = true;
            lblSkills.Location = new Point(23, 171);
            lblSkills.Name = "lblSkills";
            lblSkills.Size = new Size(66, 20);
            lblSkills.TabIndex = 6;
            lblSkills.Text = "Навыки:";
            // 
            // lblPortfolioLink
            // 
            lblPortfolioLink.AutoSize = true;
            lblPortfolioLink.Location = new Point(23, 217);
            lblPortfolioLink.Name = "lblPortfolioLink";
            lblPortfolioLink.Size = new Size(92, 20);
            lblPortfolioLink.TabIndex = 8;
            lblPortfolioLink.Text = "Портфолио:";
            // 
            // lblExpectedSalary
            // 
            lblExpectedSalary.AutoSize = true;
            lblExpectedSalary.Location = new Point(23, 403);
            lblExpectedSalary.Name = "lblExpectedSalary";
            lblExpectedSalary.Size = new Size(107, 20);
            lblExpectedSalary.TabIndex = 10;
            lblExpectedSalary.Text = "Желаемая ЗП:";
            // 
            // lblSource
            // 
            lblSource.AutoSize = true;
            lblSource.Location = new Point(23, 501);
            lblSource.Name = "lblSource";
            lblSource.Size = new Size(78, 20);
            lblSource.TabIndex = 12;
            lblSource.Text = "Источник:";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(23, 551);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(69, 20);
            lblNotes.TabIndex = 14;
            lblNotes.Text = "Заметки:";
            // 
            // lblExperience
            // 
            lblExperience.AutoSize = true;
            lblExperience.Location = new Point(23, 264);
            lblExperience.Name = "lblExperience";
            lblExperience.Size = new Size(105, 20);
            lblExperience.TabIndex = 17;
            lblExperience.Text = "Опыт работы:";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(23, 311);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(72, 20);
            lblLevel.TabIndex = 19;
            lblLevel.Text = "Уровень:";
            // 
            // lblDesiredEmploymentType
            // 
            lblDesiredEmploymentType.AutoSize = true;
            lblDesiredEmploymentType.Location = new Point(23, 354);
            lblDesiredEmploymentType.Name = "lblDesiredEmploymentType";
            lblDesiredEmploymentType.Size = new Size(111, 20);
            lblDesiredEmploymentType.TabIndex = 21;
            lblDesiredEmploymentType.Text = "Тип занятости:";
            // 
            // lblDesiredWorkSchedule
            // 
            lblDesiredWorkSchedule.AutoSize = true;
            lblDesiredWorkSchedule.Location = new Point(23, 451);
            lblDesiredWorkSchedule.Name = "lblDesiredWorkSchedule";
            lblDesiredWorkSchedule.Size = new Size(118, 20);
            lblDesiredWorkSchedule.TabIndex = 23;
            lblDesiredWorkSchedule.Text = "График работы:";
            // 
            // FormCandidateEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(549, 775);
            Controls.Add(lblNotes);
            Controls.Add(lblSource);
            Controls.Add(lblExpectedSalary);
            Controls.Add(lblDesiredWorkSchedule);
            Controls.Add(lblDesiredEmploymentType);
            Controls.Add(lblLevel);
            Controls.Add(lblExperience);
            Controls.Add(lblPortfolioLink);
            Controls.Add(lblSkills);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(lblFullName);
            Controls.Add(btnSelectSkills);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(cmbSource);
            Controls.Add(txtExpectedSalary);
            Controls.Add(cmbDesiredWorkSchedule);
            Controls.Add(cmbDesiredEmploymentType);
            Controls.Add(cmbLevel);
            Controls.Add(cmbExperience);
            Controls.Add(txtPortfolioLink);
            Controls.Add(txtSkills);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtFullName);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCandidateEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Кандидат";
            Load += FormCandidateEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}