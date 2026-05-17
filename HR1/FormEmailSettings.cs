using System;
using System.Windows.Forms;

namespace HR1
{
    public class FormEmailSettings : Form
    {
        private TextBox txtServer, txtPort, txtEmail, txtPassword;
        private CheckBox chkSSL;
        private Button btnSave, btnCancel;
        private Label lblServer, lblPort, lblEmail, lblPassword;

        public FormEmailSettings()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.txtServer = new TextBox();
            this.txtPort = new TextBox();
            this.txtEmail = new TextBox();
            this.txtPassword = new TextBox();
            this.chkSSL = new CheckBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblServer = new Label();
            this.lblPort = new Label();
            this.lblEmail = new Label();
            this.lblPassword = new Label();
            this.SuspendLayout();
            // 
            // txtServer
            // 
            this.txtServer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtServer.Location = new System.Drawing.Point(120, 20);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(200, 23);
            this.txtServer.TabIndex = 1;
            // 
            // txtPort
            // 
            this.txtPort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPort.Location = new System.Drawing.Point(120, 55);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(200, 23);
            this.txtPort.TabIndex = 3;
            this.txtPort.Text = "587";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(120, 90);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 23);
            this.txtEmail.TabIndex = 5;
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.Location = new System.Drawing.Point(120, 125);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 23);
            this.txtPassword.TabIndex = 7;
            // 
            // chkSSL
            // 
            this.chkSSL.AutoSize = true;
            this.chkSSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSSL.Location = new System.Drawing.Point(120, 160);
            this.chkSSL.Name = "chkSSL";
            this.chkSSL.Size = new System.Drawing.Size(91, 19);
            this.chkSSL.TabIndex = 8;
            this.chkSSL.Text = "Использовать SSL";
            this.chkSSL.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(120, 195);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 28);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(230, 195);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 28);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += (s, e) => { this.Close(); };
            // 
            // labels
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblServer.Location = new System.Drawing.Point(20, 23);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(87, 15);
            this.lblServer.TabIndex = 0;
            this.lblServer.Text = "SMTP сервер:";
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(20, 58);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(39, 15);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Порт:";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 93);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(71, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Ваш Email:";
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 128);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(54, 15);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "Пароль:";
            // 
            // FormEmailSettings
            // 
            this.ClientSize = new System.Drawing.Size(350, 250);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.lblServer);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkSSL);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.txtServer);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Настройки SMTP";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadSettings()
        {
            txtServer.Text = Properties.Settings.Default.SmtpServer;
            txtPort.Text = Properties.Settings.Default.SmtpPort.ToString();
            txtEmail.Text = Properties.Settings.Default.SmtpEmail;
            txtPassword.Text = Properties.Settings.Default.SmtpPassword;
            chkSSL.Checked = Properties.Settings.Default.SmtpUseSSL;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Заполните обязательные поля (сервер и email).", "Внимание");
                return;
            }
            Properties.Settings.Default.SmtpServer = txtServer.Text.Trim();
            Properties.Settings.Default.SmtpPort = int.TryParse(txtPort.Text, out int port) ? port : 587;
            Properties.Settings.Default.SmtpEmail = txtEmail.Text.Trim();
            Properties.Settings.Default.SmtpPassword = txtPassword.Text;
            Properties.Settings.Default.SmtpUseSSL = chkSSL.Checked;
            Properties.Settings.Default.Save();
            MessageBox.Show("Настройки сохранены.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}