namespace HR1
{
    partial class VacancyCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.Label lblExperience;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnArchive;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelCard = new Panel();
            lblExperience = new Label();
            lblSalary = new Label();
            lblDepartment = new Label();
            lblTitle = new Label();
            btnEdit = new Button();
            btnArchive = new Button();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(lblExperience);
            panelCard.Controls.Add(lblSalary);
            panelCard.Controls.Add(lblDepartment);
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(btnEdit);
            panelCard.Controls.Add(btnArchive);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(0, 0);
            panelCard.Margin = new Padding(4, 5, 4, 5);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(20, 23, 20, 23);
            panelCard.Size = new Size(467, 308);
            panelCard.TabIndex = 0;
            // 
            // lblExperience
            // 
            lblExperience.AutoSize = true;
            lblExperience.Font = new Font("Segoe UI", 9F);
            lblExperience.Location = new Point(24, 185);
            lblExperience.Margin = new Padding(4, 0, 4, 0);
            lblExperience.Name = "lblExperience";
            lblExperience.Size = new Size(110, 20);
            lblExperience.TabIndex = 5;
            lblExperience.Text = "Опыт: 1-3 года";
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSalary.ForeColor = Color.FromArgb(0, 150, 136);
            lblSalary.Location = new Point(24, 146);
            lblSalary.Margin = new Padding(4, 0, 4, 0);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(197, 23);
            lblSalary.TabIndex = 4;
            lblSalary.Text = "100 000 - 150 000 руб.";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 9F);
            lblDepartment.ForeColor = Color.Gray;
            lblDepartment.Location = new Point(24, 65);
            lblDepartment.Margin = new Padding(4, 0, 4, 0);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(69, 20);
            lblDepartment.TabIndex = 3;
            lblDepartment.Text = "Отдел: IT";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 23);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 28);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "C# Developer (Senior)";
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEdit.BackColor = Color.FromArgb(0, 150, 136);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(24, 239);
            btnEdit.Margin = new Padding(4, 5, 4, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(200, 46);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnArchive
            // 
            btnArchive.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnArchive.BackColor = Color.FromArgb(244, 67, 54);
            btnArchive.FlatAppearance.BorderSize = 0;
            btnArchive.FlatStyle = FlatStyle.Flat;
            btnArchive.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnArchive.ForeColor = Color.White;
            btnArchive.Location = new Point(240, 239);
            btnArchive.Margin = new Padding(4, 5, 4, 5);
            btnArchive.Name = "btnArchive";
            btnArchive.Size = new Size(200, 46);
            btnArchive.TabIndex = 1;
            btnArchive.Text = "Удалить\r\n";
            btnArchive.UseVisualStyleBackColor = false;
            btnArchive.Click += btnArchive_Click;
            // 
            // VacancyCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelCard);
            Margin = new Padding(4, 5, 4, 5);
            Name = "VacancyCard";
            Size = new Size(467, 308);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }
    }
}