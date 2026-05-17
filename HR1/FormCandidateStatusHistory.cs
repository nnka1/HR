using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HR1
{
    public class FormCandidateStatusHistory : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int candidateId, vacancyId, matchId, currentStatusId;

        private ComboBox cmbStatus;
        private Button btnApplyStatus;
        private FlowLayoutPanel flowInteractions;
        private Button btnAddInteraction;
        private Label lblCurrentStatus;

        public FormCandidateStatusHistory(int candidateId, int vacancyId)
        {
            this.candidateId = candidateId;
            this.vacancyId = vacancyId;

            InitializeComponent();
            LoadStatus();
            LoadInteractions();
        }

        private void InitializeComponent()
        {
            this.Text = "Статус и история взаимодействий";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var leftPanel = new Panel()
            {
                Location = new Point(15, 15),
                Size = new Size(250, 430),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };
            var lblTitleStatus = new Label()
            {
                Text = "Текущий статус",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            lblCurrentStatus = new Label()
            {
                Text = "Загрузка...",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(10, 35),
                Size = new Size(220, 20),
                BackColor = Color.White
            };
            cmbStatus = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 70),
                Size = new Size(220, 23)
            };
            btnApplyStatus = new Button()
            {
                Text = "Применить статус",
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 105),
                Size = new Size(220, 30)
            };
            btnApplyStatus.Click += BtnApplyStatus_Click;
            leftPanel.Controls.Add(lblTitleStatus);
            leftPanel.Controls.Add(lblCurrentStatus);
            leftPanel.Controls.Add(cmbStatus);
            leftPanel.Controls.Add(btnApplyStatus);

            var rightPanel = new Panel()
            {
                Location = new Point(280, 15),
                Size = new Size(340, 430),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };
            var lblTitleInter = new Label()
            {
                Text = "Взаимодействия",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            flowInteractions = new FlowLayoutPanel()
            {
                Location = new Point(10, 35),
                Size = new Size(320, 340),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.White
            };
            btnAddInteraction = new Button()
            {
                Text = "+ Добавить",
                BackColor = Color.FromArgb(63, 81, 181),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 385),
                Size = new Size(320, 30)
            };
            btnAddInteraction.Click += BtnAddInteraction_Click;
            rightPanel.Controls.Add(lblTitleInter);
            rightPanel.Controls.Add(flowInteractions);
            rightPanel.Controls.Add(btnAddInteraction);

            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);
        }

        private void LoadStatus()
        {
            DataTable dt = db.GetDataTable(
                $"SELECT id, status_id FROM candidate_vacancy WHERE candidate_id = {candidateId} AND vacancy_id = {vacancyId}");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Связь не найдена.");
                this.Close();
                return;
            }
            matchId = Convert.ToInt32(dt.Rows[0]["id"]);
            currentStatusId = Convert.ToInt32(dt.Rows[0]["status_id"]);

            DataTable statuses = db.GetDataTable("SELECT id, name FROM statuses ORDER BY id");
            cmbStatus.DataSource = statuses;
            cmbStatus.DisplayMember = "name";
            cmbStatus.ValueMember = "id";
            cmbStatus.SelectedValue = currentStatusId;

            DataRow[] rows = statuses.Select($"id = {currentStatusId}");
            if (rows.Length > 0)
                lblCurrentStatus.Text = "Статус: " + rows[0]["name"].ToString();
            else
                lblCurrentStatus.Text = "Статус: неизвестен";
        }

        private void BtnApplyStatus_Click(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue == null) return;
            int newStatus = (int)cmbStatus.SelectedValue;
            db.ExecuteQuery($"UPDATE candidate_vacancy SET status_id = {newStatus} WHERE id = {matchId}");
            currentStatusId = newStatus;
            DataTable statuses = (DataTable)cmbStatus.DataSource;
            DataRow[] rows = statuses.Select($"id = {newStatus}");
            if (rows.Length > 0)
                lblCurrentStatus.Text = "Статус: " + rows[0]["name"].ToString();
            MessageBox.Show("Статус обновлён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadInteractions()
        {
            flowInteractions.Controls.Clear();
            DataTable dt = db.GetDataTable(
                $"SELECT interaction_date, interaction_type, notes FROM interactions WHERE candidate_id = {candidateId} ORDER BY interaction_date DESC");
            foreach (DataRow row in dt.Rows)
            {
                var card = new InteractionCard(
                    Convert.ToDateTime(row["interaction_date"]),
                    row["interaction_type"].ToString(),
                    row["notes"].ToString());
                flowInteractions.Controls.Add(card);
            }
        }

        private void BtnAddInteraction_Click(object sender, EventArgs e)
        {
            FormInteractionAdd addForm = new FormInteractionAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                string type = addForm.InteractionType;
                string note = addForm.Note.Replace("'", "''");
                db.ExecuteQuery($"INSERT INTO interactions (candidate_id, interaction_type, notes) VALUES ({candidateId}, '{type}', '{note}')");
                LoadInteractions();
            }
        }
    }
}