namespace HR1
{
    partial class CandidateCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblPhoneEmail;
        private System.Windows.Forms.Label lblSkills;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblExpectedSalary;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblExpectedSalary = new System.Windows.Forms.Label();
            this.lblSource = new System.Windows.Forms.Label();
            this.lblSkills = new System.Windows.Forms.Label();
            this.lblPhoneEmail = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCard
            // 
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard.Controls.Add(this.btnDelete);
            this.panelCard.Controls.Add(this.btnEdit);
            this.panelCard.Controls.Add(this.lblExpectedSalary);
            this.panelCard.Controls.Add(this.lblSource);
            this.panelCard.Controls.Add(this.lblSkills);
            this.panelCard.Controls.Add(this.lblPhoneEmail);
            this.panelCard.Controls.Add(this.lblFullName);
            this.panelCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCard.Location = new System.Drawing.Point(0, 0);
            this.panelCard.Name = "panelCard";
            this.panelCard.Padding = new System.Windows.Forms.Padding(15);
            this.panelCard.Size = new System.Drawing.Size(330, 190);
            this.panelCard.TabIndex = 0;
            // 
            // lblExpectedSalary
            // 
            this.lblExpectedSalary.AutoSize = true;
            this.lblExpectedSalary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblExpectedSalary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblExpectedSalary.Location = new System.Drawing.Point(18, 130);
            this.lblExpectedSalary.Name = "lblExpectedSalary";
            this.lblExpectedSalary.Size = new System.Drawing.Size(78, 15);
            this.lblExpectedSalary.TabIndex = 5;
            this.lblExpectedSalary.Text = "ЗП: 150 000";
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSource.ForeColor = System.Drawing.Color.Gray;
            this.lblSource.Location = new System.Drawing.Point(18, 110);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(99, 13);
            this.lblSource.TabIndex = 4;
            this.lblSource.Text = "Источник: HeadHunter";
            // 
            // lblSkills
            // 
            this.lblSkills.AutoSize = true;
            this.lblSkills.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSkills.Location = new System.Drawing.Point(18, 70);
            this.lblSkills.MaximumSize = new System.Drawing.Size(290, 35);
            this.lblSkills.Name = "lblSkills";
            this.lblSkills.Size = new System.Drawing.Size(100, 13);
            this.lblSkills.TabIndex = 3;
            this.lblSkills.Text = "Навыки: C#, SQL, WPF";
            // 
            // lblPhoneEmail
            // 
            this.lblPhoneEmail.AutoSize = true;
            this.lblPhoneEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhoneEmail.Location = new System.Drawing.Point(18, 42);
            this.lblPhoneEmail.Name = "lblPhoneEmail";
            this.lblPhoneEmail.Size = new System.Drawing.Size(120, 15);
            this.lblPhoneEmail.TabIndex = 2;
            this.lblPhoneEmail.Text = "+7 (900) 123-45-67 | email@domain.ru";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFullName.Location = new System.Drawing.Point(18, 15);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(155, 21);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Иванов Иван Иванович";
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(18, 150);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(130, 28);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(160, 150);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(130, 28);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // CandidateCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelCard);
            this.Name = "CandidateCard";
            this.Size = new System.Drawing.Size(330, 190);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}