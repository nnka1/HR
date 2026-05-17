namespace HR1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelMenu = new Panel();
            btnReports = new Button();
            btnInterviews = new Button();
            btnCandidates = new Button();
            btnVacancies = new Button();
            panelLogo = new Panel();
            lblLogo = new Label();
            panelTitleBar = new Panel();
            lblTitle = new Label();
            panelDesktopPane = new Panel();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            panelTitleBar.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(51, 51, 76);
            panelMenu.Controls.Add(btnReports);
            panelMenu.Controls.Add(btnInterviews);
            panelMenu.Controls.Add(btnCandidates);
            panelMenu.Controls.Add(btnVacancies);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(4, 5, 4, 5);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(293, 923);
            panelMenu.TabIndex = 0;
            // 
            // btnReports
            // 
            btnReports.Dock = DockStyle.Top;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10F);
            btnReports.ForeColor = Color.Gainsboro;
            btnReports.Location = new Point(0, 399);
            btnReports.Margin = new Padding(4, 5, 4, 5);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(16, 0, 0, 0);
            btnReports.Size = new Size(293, 92);
            btnReports.TabIndex = 4;
            btnReports.Text = "  Отчеты";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click_1;
            // 
            // btnInterviews
            // 
            btnInterviews.Dock = DockStyle.Top;
            btnInterviews.FlatAppearance.BorderSize = 0;
            btnInterviews.FlatStyle = FlatStyle.Flat;
            btnInterviews.Font = new Font("Segoe UI", 10F);
            btnInterviews.ForeColor = Color.Gainsboro;
            btnInterviews.Location = new Point(0, 307);
            btnInterviews.Margin = new Padding(4, 5, 4, 5);
            btnInterviews.Name = "btnInterviews";
            btnInterviews.Padding = new Padding(16, 0, 0, 0);
            btnInterviews.Size = new Size(293, 92);
            btnInterviews.TabIndex = 3;
            btnInterviews.Text = "  Подбор и Статусы";
            btnInterviews.TextAlign = ContentAlignment.MiddleLeft;
            btnInterviews.UseVisualStyleBackColor = true;
            btnInterviews.Click += btnInterviews_Click;
            // 
            // btnCandidates
            // 
            btnCandidates.Dock = DockStyle.Top;
            btnCandidates.FlatAppearance.BorderSize = 0;
            btnCandidates.FlatStyle = FlatStyle.Flat;
            btnCandidates.Font = new Font("Segoe UI", 10F);
            btnCandidates.ForeColor = Color.Gainsboro;
            btnCandidates.Location = new Point(0, 215);
            btnCandidates.Margin = new Padding(4, 5, 4, 5);
            btnCandidates.Name = "btnCandidates";
            btnCandidates.Padding = new Padding(16, 0, 0, 0);
            btnCandidates.Size = new Size(293, 92);
            btnCandidates.TabIndex = 2;
            btnCandidates.Text = "  Кандидаты";
            btnCandidates.TextAlign = ContentAlignment.MiddleLeft;
            btnCandidates.UseVisualStyleBackColor = true;
            btnCandidates.Click += btnCandidates_Click;
            // 
            // btnVacancies
            // 
            btnVacancies.Dock = DockStyle.Top;
            btnVacancies.FlatAppearance.BorderSize = 0;
            btnVacancies.FlatStyle = FlatStyle.Flat;
            btnVacancies.Font = new Font("Segoe UI", 10F);
            btnVacancies.ForeColor = Color.Gainsboro;
            btnVacancies.Location = new Point(0, 123);
            btnVacancies.Margin = new Padding(4, 5, 4, 5);
            btnVacancies.Name = "btnVacancies";
            btnVacancies.Padding = new Padding(16, 0, 0, 0);
            btnVacancies.Size = new Size(293, 92);
            btnVacancies.TabIndex = 1;
            btnVacancies.Text = "  Вакансии";
            btnVacancies.TextAlign = ContentAlignment.MiddleLeft;
            btnVacancies.UseVisualStyleBackColor = true;
            btnVacancies.Click += btnVacancies_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            panelLogo.Controls.Add(lblLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Margin = new Padding(4, 5, 4, 5);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(293, 123);
            panelLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(53, 46);
            lblLogo.Margin = new Padding(4, 0, 4, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(18, 28);
            lblLogo.TabIndex = 0;
            lblLogo.Text = " ";
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = Color.FromArgb(0, 150, 136);
            panelTitleBar.Controls.Add(lblTitle);
            panelTitleBar.Dock = DockStyle.Top;
            panelTitleBar.Location = new Point(293, 0);
            panelTitleBar.Margin = new Padding(4, 5, 4, 5);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new Size(1152, 123);
            panelTitleBar.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(463, 38);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(230, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ГЛАВНОЕ МЕНЮ";
            // 
            // panelDesktopPane
            // 
            panelDesktopPane.BackColor = Color.WhiteSmoke;
            panelDesktopPane.Dock = DockStyle.Fill;
            panelDesktopPane.Location = new Point(293, 123);
            panelDesktopPane.Margin = new Padding(4, 5, 4, 5);
            panelDesktopPane.Name = "panelDesktopPane";
            panelDesktopPane.Size = new Size(1152, 800);
            panelDesktopPane.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1445, 923);
            Controls.Add(panelDesktopPane);
            Controls.Add(panelTitleBar);
            Controls.Add(panelMenu);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Система подбора персонала";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelLogo.PerformLayout();
            panelTitleBar.ResumeLayout(false);
            panelTitleBar.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnInterviews;
        private System.Windows.Forms.Button btnCandidates;
        private System.Windows.Forms.Button btnVacancies;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Panel panelTitleBar;
        private System.Windows.Forms.Panel panelDesktopPane;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitle;
    }
}