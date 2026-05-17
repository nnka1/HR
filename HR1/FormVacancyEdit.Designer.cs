namespace HR1
{
    partial class FormVacancyEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtSalaryMin;
        private System.Windows.Forms.TextBox txtSalaryMax;
        private System.Windows.Forms.ComboBox cmbExperience;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.ComboBox cmbEmploymentType;
        private System.Windows.Forms.ComboBox cmbWorkSchedule;
        private System.Windows.Forms.TextBox txtRequirements;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSelectSkills;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblSalaryMin;
        private System.Windows.Forms.Label lblSalaryMax;
        private System.Windows.Forms.Label lblExperience;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblEmploymentType;
        private System.Windows.Forms.Label lblWorkSchedule;
        private System.Windows.Forms.Label lblRequirements;
        private System.Windows.Forms.Label lblDescription;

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
            txtTitle = new TextBox();
            txtDepartment = new TextBox();
            txtSalaryMin = new TextBox();
            txtSalaryMax = new TextBox();
            cmbExperience = new ComboBox();
            cmbLevel = new ComboBox();
            cmbEmploymentType = new ComboBox();
            cmbWorkSchedule = new ComboBox();
            txtRequirements = new TextBox();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            btnSelectSkills = new Button();
            lblTitle = new Label();
            lblDepartment = new Label();
            lblSalaryMin = new Label();
            lblSalaryMax = new Label();
            lblExperience = new Label();
            lblLevel = new Label();
            lblEmploymentType = new Label();
            lblWorkSchedule = new Label();
            lblRequirements = new Label();
            lblDescription = new Label();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 9F);
            txtTitle.Location = new Point(160, 27);
            txtTitle.Margin = new Padding(3, 4, 3, 4);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(382, 27);
            txtTitle.TabIndex = 1;
            // 
            // txtDepartment
            // 
            txtDepartment.Font = new Font("Segoe UI", 9F);
            txtDepartment.Location = new Point(160, 73);
            txtDepartment.Margin = new Padding(3, 4, 3, 4);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(382, 27);
            txtDepartment.TabIndex = 3;
            // 
            // txtSalaryMin
            // 
            txtSalaryMin.Font = new Font("Segoe UI", 9F);
            txtSalaryMin.Location = new Point(160, 124);
            txtSalaryMin.Margin = new Padding(3, 4, 3, 4);
            txtSalaryMin.Name = "txtSalaryMin";
            txtSalaryMin.Size = new Size(127, 27);
            txtSalaryMin.TabIndex = 5;
            // 
            // txtSalaryMax
            // 
            txtSalaryMax.Font = new Font("Segoe UI", 9F);
            txtSalaryMax.Location = new Point(393, 121);
            txtSalaryMax.Margin = new Padding(3, 4, 3, 4);
            txtSalaryMax.Name = "txtSalaryMax";
            txtSalaryMax.Size = new Size(149, 27);
            txtSalaryMax.TabIndex = 7;
            // 
            // cmbExperience
            // 
            cmbExperience.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExperience.Font = new Font("Segoe UI", 9F);
            cmbExperience.FormattingEnabled = true;
            cmbExperience.Items.AddRange(new object[] { "Без опыта", "От 1 до 3 лет", "От 3 до 6 лет", "Более 6 лет" });
            cmbExperience.Location = new Point(160, 167);
            cmbExperience.Margin = new Padding(3, 4, 3, 4);
            cmbExperience.Name = "cmbExperience";
            cmbExperience.Size = new Size(382, 28);
            cmbExperience.TabIndex = 9;
            // 
            // cmbLevel
            // 
            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.Font = new Font("Segoe UI", 9F);
            cmbLevel.FormattingEnabled = true;
            cmbLevel.Items.AddRange(new object[] { "Junior", "Middle", "Senior", "Lead" });
            cmbLevel.Location = new Point(160, 213);
            cmbLevel.Margin = new Padding(3, 4, 3, 4);
            cmbLevel.Name = "cmbLevel";
            cmbLevel.Size = new Size(382, 28);
            cmbLevel.TabIndex = 11;
            // 
            // cmbEmploymentType
            // 
            cmbEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmploymentType.Font = new Font("Segoe UI", 9F);
            cmbEmploymentType.FormattingEnabled = true;
            cmbEmploymentType.Items.AddRange(new object[] { "Полная занятость", "Частичная занятость", "Стажировка", "Проектная работа" });
            cmbEmploymentType.Location = new Point(160, 260);
            cmbEmploymentType.Margin = new Padding(3, 4, 3, 4);
            cmbEmploymentType.Name = "cmbEmploymentType";
            cmbEmploymentType.Size = new Size(382, 28);
            cmbEmploymentType.TabIndex = 13;
            // 
            // cmbWorkSchedule
            // 
            cmbWorkSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorkSchedule.Font = new Font("Segoe UI", 9F);
            cmbWorkSchedule.FormattingEnabled = true;
            cmbWorkSchedule.Items.AddRange(new object[] { "Офис", "Удалённо", "Гибрид" });
            cmbWorkSchedule.Location = new Point(160, 308);
            cmbWorkSchedule.Margin = new Padding(3, 4, 3, 4);
            cmbWorkSchedule.Name = "cmbWorkSchedule";
            cmbWorkSchedule.Size = new Size(382, 28);
            cmbWorkSchedule.TabIndex = 15;
            // 
            // txtRequirements
            // 
            txtRequirements.Font = new Font("Segoe UI", 9F);
            txtRequirements.Location = new Point(160, 353);
            txtRequirements.Margin = new Padding(3, 4, 3, 4);
            txtRequirements.Name = "txtRequirements";
            txtRequirements.Size = new Size(226, 27);
            txtRequirements.TabIndex = 17;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9F);
            txtDescription.Location = new Point(160, 401);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(382, 92);
            txtDescription.TabIndex = 20;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 150, 136);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(160, 520);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(149, 47);
            btnSave.TabIndex = 21;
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
            btnCancel.Location = new Point(393, 520);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(149, 47);
            btnCancel.TabIndex = 22;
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
            btnSelectSkills.Location = new Point(407, 351);
            btnSelectSkills.Margin = new Padding(3, 4, 3, 4);
            btnSelectSkills.Name = "btnSelectSkills";
            btnSelectSkills.Size = new Size(135, 31);
            btnSelectSkills.TabIndex = 18;
            btnSelectSkills.Text = "Выбрать...";
            btnSelectSkills.UseVisualStyleBackColor = false;
            btnSelectSkills.Click += btnSelectSkills_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(23, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(80, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Название:";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(23, 77);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(53, 20);
            lblDepartment.TabIndex = 2;
            lblDepartment.Text = "Отдел:";
            // 
            // lblSalaryMin
            // 
            lblSalaryMin.AutoSize = true;
            lblSalaryMin.Location = new Point(23, 124);
            lblSalaryMin.Name = "lblSalaryMin";
            lblSalaryMin.Size = new Size(50, 20);
            lblSalaryMin.TabIndex = 4;
            lblSalaryMin.Text = "ЗП от:";
            // 
            // lblSalaryMax
            // 
            lblSalaryMax.AutoSize = true;
            lblSalaryMax.Location = new Point(309, 123);
            lblSalaryMax.Name = "lblSalaryMax";
            lblSalaryMax.Size = new Size(52, 20);
            lblSalaryMax.TabIndex = 6;
            lblSalaryMax.Text = "ЗП до:";
            // 
            // lblExperience
            // 
            lblExperience.AutoSize = true;
            lblExperience.Location = new Point(23, 171);
            lblExperience.Name = "lblExperience";
            lblExperience.Size = new Size(105, 20);
            lblExperience.TabIndex = 8;
            lblExperience.Text = "Опыт работы:";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(23, 217);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(72, 20);
            lblLevel.TabIndex = 10;
            lblLevel.Text = "Уровень:";
            // 
            // lblEmploymentType
            // 
            lblEmploymentType.AutoSize = true;
            lblEmploymentType.Location = new Point(23, 264);
            lblEmploymentType.Name = "lblEmploymentType";
            lblEmploymentType.Size = new Size(111, 20);
            lblEmploymentType.TabIndex = 12;
            lblEmploymentType.Text = "Тип занятости:";
            // 
            // lblWorkSchedule
            // 
            lblWorkSchedule.AutoSize = true;
            lblWorkSchedule.Location = new Point(23, 311);
            lblWorkSchedule.Name = "lblWorkSchedule";
            lblWorkSchedule.Size = new Size(122, 20);
            lblWorkSchedule.TabIndex = 14;
            lblWorkSchedule.Text = "Формат работы:";
            // 
            // lblRequirements
            // 
            lblRequirements.AutoSize = true;
            lblRequirements.Location = new Point(23, 357);
            lblRequirements.Name = "lblRequirements";
            lblRequirements.Size = new Size(97, 20);
            lblRequirements.TabIndex = 16;
            lblRequirements.Text = "Требования:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(23, 404);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(82, 20);
            lblDescription.TabIndex = 19;
            lblDescription.Text = "Описание:";
            // 
            // FormVacancyEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(627, 600);
            Controls.Add(lblDescription);
            Controls.Add(lblRequirements);
            Controls.Add(lblWorkSchedule);
            Controls.Add(lblEmploymentType);
            Controls.Add(lblLevel);
            Controls.Add(lblExperience);
            Controls.Add(lblSalaryMax);
            Controls.Add(lblSalaryMin);
            Controls.Add(lblDepartment);
            Controls.Add(lblTitle);
            Controls.Add(btnSelectSkills);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtDescription);
            Controls.Add(txtRequirements);
            Controls.Add(cmbWorkSchedule);
            Controls.Add(cmbEmploymentType);
            Controls.Add(cmbLevel);
            Controls.Add(cmbExperience);
            Controls.Add(txtSalaryMax);
            Controls.Add(txtSalaryMin);
            Controls.Add(txtDepartment);
            Controls.Add(txtTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormVacancyEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Вакансия";
            Load += FormVacancyEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}