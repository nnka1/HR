namespace HR1
{
    partial class FormMatching
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel flowPanel;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.ComboBox cmbVacancy;
        private System.Windows.Forms.Label lblVacancy;
        private System.Windows.Forms.Button btnMatch;
        private System.Windows.Forms.Label lblHeader;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            flowPanel = new FlowLayoutPanel();
            panelTop = new Panel();
            lblHeader = new Label();
            btnMatch = new Button();
            lblVacancy = new Label();
            cmbVacancy = new ComboBox();
            panelTop.SuspendLayout();
            SuspendLayout();


            Button btnEmailSettings = new Button()
            {
                Text = "Настройки почты",
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(1200, 15),
                Size = new Size(180, 40)
            };
            btnEmailSettings.Click += (s, e) => new FormEmailSettings().ShowDialog();
            panelTop.Controls.Add(btnEmailSettings);
            // 
            // flowPanel
            // 
            flowPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowPanel.AutoScroll = true;
            flowPanel.BackColor = Color.WhiteSmoke;
            flowPanel.Location = new Point(20, 80);
            flowPanel.Name = "flowPanel";
            flowPanel.Size = new Size(1063, 500);
            flowPanel.TabIndex = 0;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblHeader);
            panelTop.Controls.Add(btnMatch);
            panelTop.Controls.Add(lblVacancy);
            panelTop.Controls.Add(cmbVacancy);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1103, 70);
            panelTop.TabIndex = 1;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblHeader.Location = new Point(20, 20);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(241, 32);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Подбор кандидатов";
            // 
            // btnMatch
            // 
            btnMatch.BackColor = Color.FromArgb(0, 150, 136);
            btnMatch.FlatAppearance.BorderSize = 0;
            btnMatch.FlatStyle = FlatStyle.Flat;
            btnMatch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMatch.ForeColor = Color.White;
            btnMatch.Location = new Point(825, 18);
            btnMatch.Name = "btnMatch";
            btnMatch.Size = new Size(180, 40);
            btnMatch.TabIndex = 3;
            btnMatch.Text = "Подобрать";
            btnMatch.UseVisualStyleBackColor = false;
            btnMatch.Click += btnMatch_Click;
            // 
            // lblVacancy
            // 
            lblVacancy.AutoSize = true;
            lblVacancy.Font = new Font("Segoe UI", 10F);
            lblVacancy.Location = new Point(312, 27);
            lblVacancy.Name = "lblVacancy";
            lblVacancy.Size = new Size(87, 23);
            lblVacancy.TabIndex = 2;
            lblVacancy.Text = "Вакансия:";
            // 
            // cmbVacancy
            // 
            cmbVacancy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVacancy.Font = new Font("Segoe UI", 10F);
            cmbVacancy.FormattingEnabled = true;
            cmbVacancy.Location = new Point(414, 25);
            cmbVacancy.Name = "cmbVacancy";
            cmbVacancy.Size = new Size(380, 31);
            cmbVacancy.TabIndex = 1;
            // 
            // FormMatching
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1103, 600);
            Controls.Add(panelTop);
            Controls.Add(flowPanel);
            Name = "FormMatching";
            Text = "Подбор кандидатов";
            Load += FormMatching_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }
    }
}