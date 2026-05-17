using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;

namespace HR1
{
    public partial class CandidateMatchCard : UserControl
    {
        private Panel panelCard;
        private Label lblFullName;
        private Label lblContact;
        private Label lblSkills;
        private Label lblMatchPercent;
        private ProgressBar matchBar;
        private Label lblDetails;
        private Label lblLastInteraction;
        private Button btnAddToVacancy;
        private Button btnEmail;
        private Button btnStatusHistory;   // заменяет две старые кнопки

        private DatabaseHelper db = new DatabaseHelper();
        public int CandidateId { get; private set; }
        public string Email { get; private set; }
        private int VacancyId { get; set; }

        public event Action OnActionTaken;

        public CandidateMatchCard(CandidateMatchInfo info, int vacancyId)
        {
            CandidateId = info.CandidateId;
            Email = info.Email;
            VacancyId = vacancyId;

            InitializeComponent();
            LoadData(info);
            LoadLastInteraction();
        }

        private void InitializeComponent()
        {
            panelCard = new Panel();
            btnAddToVacancy = new Button();
            btnEmail = new Button();
            btnStatusHistory = new Button();
            lblLastInteraction = new Label();
            lblDetails = new Label();
            lblMatchPercent = new Label();
            matchBar = new ProgressBar();
            lblSkills = new Label();
            lblContact = new Label();
            lblFullName = new Label();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(btnStatusHistory);
            panelCard.Controls.Add(btnEmail);
            panelCard.Controls.Add(btnAddToVacancy);
            panelCard.Controls.Add(lblLastInteraction);
            panelCard.Controls.Add(lblDetails);
            panelCard.Controls.Add(lblMatchPercent);
            panelCard.Controls.Add(matchBar);
            panelCard.Controls.Add(lblSkills);
            panelCard.Controls.Add(lblContact);
            panelCard.Controls.Add(lblFullName);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(0, 0);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(12);
            panelCard.Size = new Size(550, 230);
            panelCard.TabIndex = 0;
            // 
            // btnAddToVacancy
            // 
            btnAddToVacancy.BackColor = Color.FromArgb(0, 150, 136);
            btnAddToVacancy.FlatAppearance.BorderSize = 0;
            btnAddToVacancy.FlatStyle = FlatStyle.Flat;
            btnAddToVacancy.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnAddToVacancy.ForeColor = Color.White;
            btnAddToVacancy.Location = new Point(15, 165);
            btnAddToVacancy.Name = "btnAddToVacancy";
            btnAddToVacancy.Size = new Size(130, 28);
            btnAddToVacancy.TabIndex = 7;
            btnAddToVacancy.Text = "➕ Добавить";
            btnAddToVacancy.UseVisualStyleBackColor = false;
            btnAddToVacancy.Click += btnAddToVacancy_Click;
            // 
            // btnEmail
            // 
            btnEmail.BackColor = Color.FromArgb(63, 81, 181);
            btnEmail.FlatAppearance.BorderSize = 0;
            btnEmail.FlatStyle = FlatStyle.Flat;
            btnEmail.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnEmail.ForeColor = Color.White;
            btnEmail.Location = new Point(155, 165);
            btnEmail.Name = "btnEmail";
            btnEmail.Size = new Size(130, 28);
            btnEmail.TabIndex = 8;
            btnEmail.Text = "✉️ Письмо";
            btnEmail.UseVisualStyleBackColor = false;
            btnEmail.Click += btnEmail_Click;
            // 
            // btnStatusHistory
            // 
            btnStatusHistory.BackColor = Color.FromArgb(255, 152, 0);
            btnStatusHistory.FlatAppearance.BorderSize = 0;
            btnStatusHistory.FlatStyle = FlatStyle.Flat;
            btnStatusHistory.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnStatusHistory.ForeColor = Color.White;
            btnStatusHistory.Location = new Point(295, 165);
            btnStatusHistory.Name = "btnStatusHistory";
            btnStatusHistory.Size = new Size(160, 28);
            btnStatusHistory.TabIndex = 9;
            btnStatusHistory.Text = "📋 Статус и история";
            btnStatusHistory.UseVisualStyleBackColor = false;
            btnStatusHistory.Click += btnStatusHistory_Click;
            // 
            // lblLastInteraction
            // 
            lblLastInteraction.AutoSize = true;
            lblLastInteraction.Font = new Font("Segoe UI", 7F, FontStyle.Italic);
            lblLastInteraction.ForeColor = Color.DimGray;
            lblLastInteraction.Location = new Point(15, 135);
            lblLastInteraction.Name = "lblLastInteraction";
            lblLastInteraction.Size = new Size(80, 15);
            lblLastInteraction.TabIndex = 6;
            lblLastInteraction.Text = "Последнее: ...";
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Segoe UI", 7F);
            lblDetails.Location = new Point(15, 120);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(481, 15);
            lblDetails.TabIndex = 5;
            lblDetails.Text = "Навыки: 90% | Опыт: 100% | Уровень: 100% | Занятость: 100% | График: 100% | ЗП: 100%";
            // 
            // lblMatchPercent
            // 
            lblMatchPercent.AutoSize = true;
            lblMatchPercent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMatchPercent.ForeColor = Color.FromArgb(0, 150, 136);
            lblMatchPercent.Location = new Point(405, 100);
            lblMatchPercent.Name = "lblMatchPercent";
            lblMatchPercent.Size = new Size(40, 20);
            lblMatchPercent.TabIndex = 4;
            lblMatchPercent.Text = "85%";
            // 
            // matchBar
            // 
            matchBar.Location = new Point(15, 100);
            matchBar.Name = "matchBar";
            matchBar.Size = new Size(380, 16);
            matchBar.Style = ProgressBarStyle.Continuous;
            matchBar.TabIndex = 3;
            // 
            // lblSkills
            // 
            lblSkills.AutoSize = true;
            lblSkills.Font = new Font("Segoe UI", 8F);
            lblSkills.Location = new Point(15, 60);
            lblSkills.MaximumSize = new Size(520, 30);
            lblSkills.Name = "lblSkills";
            lblSkills.Size = new Size(149, 19);
            lblSkills.TabIndex = 2;
            lblSkills.Text = "Навыки: C#, SQL, WPF";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9F);
            lblContact.Location = new Point(15, 40);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(127, 20);
            lblContact.TabIndex = 1;
            lblContact.Text = "email@domain.ru";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFullName.Location = new Point(15, 15);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(128, 25);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Иванов И.И.";
            // 
            // CandidateMatchCard
            // 
            Controls.Add(panelCard);
            Name = "CandidateMatchCard";
            Size = new Size(550, 230);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        private void LoadData(CandidateMatchInfo info)
        {
            lblFullName.Text = info.FullName;
            lblContact.Text = info.Email;
            lblSkills.Text = "Навыки: " + info.Skills;
            lblMatchPercent.Text = $"{info.MatchPercent}%";
            matchBar.Value = info.MatchPercent;
            lblDetails.Text = $"Навыки: {info.SkillPercent}% | Опыт: {info.ExpPercent}% | Уровень: {info.LevelPercent}% | Занятость: {info.EmpPercent}% | График: {info.SchedPercent}% | ЗП: {info.SalaryPercent}%";
        }

        private void LoadLastInteraction()
        {
            DataTable dt = db.GetDataTable($@"
                SELECT interaction_type, notes, interaction_date 
                FROM interactions 
                WHERE candidate_id = {CandidateId} 
                ORDER BY interaction_date DESC LIMIT 1");
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                lblLastInteraction.Text = $"{row["interaction_type"]}: {row["notes"]} ({Convert.ToDateTime(row["interaction_date"]).ToString("dd.MM HH:mm")})";
            }
            else
            {
                lblLastInteraction.Text = "Нет взаимодействий";
            }
        }

        private void btnAddToVacancy_Click(object sender, EventArgs e)
        {
            DataTable check = db.GetDataTable(
                $"SELECT id FROM candidate_vacancy WHERE candidate_id = {CandidateId} AND vacancy_id = {VacancyId}");
            if (check.Rows.Count > 0)
            {
                MessageBox.Show("Этот кандидат уже связан с выбранной вакансией.", "Информация");
                return;
            }

            db.ExecuteQuery($"INSERT INTO candidate_vacancy (candidate_id, vacancy_id, status_id) VALUES ({CandidateId}, {VacancyId}, 1)");
            MessageBox.Show("Кандидат успешно добавлен на вакансию!", "Успех");
            OnActionTaken?.Invoke();
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                MessageBox.Show("У кандидата не указан email.", "Информация");
                return;
            }

            if (string.IsNullOrWhiteSpace(Properties.Settings.Default.SmtpServer) ||
                string.IsNullOrWhiteSpace(Properties.Settings.Default.SmtpEmail))
            {
                if (MessageBox.Show("Не настроены параметры отправки почты. Хотите настроить сейчас?",
                    "SMTP не готов", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    new FormEmailSettings().ShowDialog();
                }
                return;
            }

            using (var dialog = new Form())
            {
                dialog.Text = "Новое письмо кандидату";
                dialog.Size = new Size(600, 500);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.BackColor = Color.White;

                Label lblTo = new Label() { Text = "Кому:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 9F) };
                TextBox txtTo = new TextBox()
                {
                    Text = Email,
                    Location = new Point(20, 40),
                    Size = new Size(540, 23),
                    ReadOnly = true,
                    BackColor = Color.LightGray
                };

                Label lblSubject = new Label() { Text = "Тема:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 9F) };
                TextBox txtSubject = new TextBox() { Location = new Point(20, 100), Size = new Size(540, 23), Font = new Font("Segoe UI", 9F) };

                Label lblBody = new Label() { Text = "Сообщение:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 9F) };
                TextBox txtBody = new TextBox()
                {
                    Location = new Point(20, 160),
                    Size = new Size(540, 220),
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new Font("Segoe UI", 9F)
                };

                Button btnSend = new Button()
                {
                    Text = "Отправить",
                    BackColor = Color.FromArgb(0, 150, 136),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Location = new Point(20, 400),
                    Size = new Size(120, 35)
                };
                Button btnCancel = new Button()
                {
                    Text = "Отмена",
                    BackColor = Color.Gray,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Location = new Point(160, 400),
                    Size = new Size(120, 35)
                };

                dialog.Controls.Add(lblTo);
                dialog.Controls.Add(txtTo);
                dialog.Controls.Add(lblSubject);
                dialog.Controls.Add(txtSubject);
                dialog.Controls.Add(lblBody);
                dialog.Controls.Add(txtBody);
                dialog.Controls.Add(btnSend);
                dialog.Controls.Add(btnCancel);

                btnSend.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(txtSubject.Text))
                    {
                        MessageBox.Show("Введите тему письма.", "Внимание");
                        return;
                    }
                    try
                    {
                        using (var client = new SmtpClient
                        {
                            Host = Properties.Settings.Default.SmtpServer,
                            Port = Properties.Settings.Default.SmtpPort,
                            EnableSsl = Properties.Settings.Default.SmtpUseSSL,
                            DeliveryMethod = SmtpDeliveryMethod.Network,
                            UseDefaultCredentials = false,
                            Credentials = new NetworkCredential(
                                Properties.Settings.Default.SmtpEmail,
                                Properties.Settings.Default.SmtpPassword)
                        })
                        {
                            var message = new MailMessage
                            {
                                From = new MailAddress(Properties.Settings.Default.SmtpEmail),
                                Subject = txtSubject.Text,
                                Body = txtBody.Text,
                                IsBodyHtml = false,
                            };
                            message.To.Add(Email);
                            client.Send(message);
                        }
                        MessageBox.Show("Письмо успешно отправлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dialog.DialogResult = DialogResult.OK;
                        dialog.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка отправки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                btnCancel.Click += (s, ev) => { dialog.DialogResult = DialogResult.Cancel; dialog.Close(); };
                dialog.ShowDialog();
            }
        }

        private void btnStatusHistory_Click(object sender, EventArgs e)
        {
            // Проверяем, есть ли связь
            DataTable dt = db.GetDataTable(
                $"SELECT id FROM candidate_vacancy WHERE candidate_id = {CandidateId} AND vacancy_id = {VacancyId}");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Сначала добавьте кандидата на вакансию (кнопка «Добавить»).", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FormCandidateStatusHistory frm = new FormCandidateStatusHistory(CandidateId, VacancyId);
            frm.ShowDialog();
            LoadLastInteraction(); // обновим последнюю запись
            OnActionTaken?.Invoke();
        }
    }

    public class CandidateMatchInfo
    {
        public int CandidateId;
        public string FullName;
        public string Email;
        public string Skills;
        public int MatchPercent;
        public int SkillPercent;
        public int ExpPercent;
        public int LevelPercent;
        public int EmpPercent;
        public int SchedPercent;
        public int SalaryPercent;
    }
}