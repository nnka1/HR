using System;
using System.Data;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormCandidateEdit : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        private int candidateId;

        public FormCandidateEdit(int id = 0)
        {
            InitializeComponent();
            candidateId = id;

            txtExpectedSalary.KeyPress += SalaryKeyPress;
            txtExpectedSalary.Enter += SalaryEnter;
            txtExpectedSalary.Leave += SalaryLeave;

            if (id > 0)
                LoadCandidate(id);
        }

        private void FormCandidateEdit_Load(object sender, EventArgs e)
        {
            DataTable dt = db.GetDataTable("SELECT id, name FROM sources ORDER BY name");
            cmbSource.DataSource = dt;
            cmbSource.DisplayMember = "name";
            cmbSource.ValueMember = "id";
            cmbSource.SelectedIndex = -1;
        }

        private void LoadCandidate(int id)
        {
            DataTable dt = db.GetDataTable($"SELECT * FROM candidates WHERE id = {id}");
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];
            txtFullName.Text = r["full_name"].ToString();
            txtPhone.Text = r["phone"].ToString();
            txtEmail.Text = r["email"].ToString();
            txtSkills.Text = r["skills"].ToString();
            txtPortfolioLink.Text = r["portfolio_link"].ToString();
            if (r["expected_salary"] != DBNull.Value)
                txtExpectedSalary.Text = Convert.ToInt32(r["expected_salary"]).ToString();

            txtNotes.Text = r["notes"].ToString();
            cmbExperience.Text = r["experience"].ToString();
            cmbLevel.Text = r["level"].ToString();
            cmbDesiredEmploymentType.Text = r["desired_employment_type"].ToString();
            cmbDesiredWorkSchedule.Text = r["desired_work_schedule"].ToString();

            if (r["source_id"] != DBNull.Value)
                cmbSource.SelectedValue = r["source_id"];
        }

        private void SalaryKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void SalaryEnter(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null)
                tb.Text = tb.Text.Replace(" ", "");
        }

        private void SalaryLeave(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && int.TryParse(tb.Text, out int val))
                tb.Text = val.ToString("N0").Replace(",", " ");
        }

        private void btnSelectSkills_Click(object sender, EventArgs e)
        {
            FormSkillSelector selector = new FormSkillSelector(txtSkills.Text);
            if (selector.ShowDialog() == DialogResult.OK)
                txtSkills.Text = selector.SelectedSkills;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО кандидата!");
                return;
            }

            string salary = txtExpectedSalary.Text.Replace(" ", "");
            salary = string.IsNullOrEmpty(salary) ? "NULL" : salary;
            string sourceId = cmbSource.SelectedValue != null ? cmbSource.SelectedValue.ToString() : "NULL";

            string experience = cmbExperience.Text;
            string level = cmbLevel.Text;
            string desiredEmp = cmbDesiredEmploymentType.Text;
            string desiredSched = cmbDesiredWorkSchedule.Text;

            string query;
            if (candidateId == 0)
            {
                query = $@"INSERT INTO candidates 
                    (full_name, phone, email, skills, portfolio_link, expected_salary, source_id, notes,
                     experience, level, desired_employment_type, desired_work_schedule)
                    VALUES ('{Escape(txtFullName.Text)}', '{Escape(txtPhone.Text)}', '{Escape(txtEmail.Text)}', 
                            '{Escape(txtSkills.Text)}', '{Escape(txtPortfolioLink.Text)}', {salary}, 
                            {sourceId}, '{Escape(txtNotes.Text)}',
                            '{Escape(experience)}', '{Escape(level)}', '{Escape(desiredEmp)}', '{Escape(desiredSched)}')";
            }
            else
            {
                query = $@"UPDATE candidates SET
                    full_name = '{Escape(txtFullName.Text)}',
                    phone = '{Escape(txtPhone.Text)}',
                    email = '{Escape(txtEmail.Text)}',
                    skills = '{Escape(txtSkills.Text)}',
                    portfolio_link = '{Escape(txtPortfolioLink.Text)}',
                    expected_salary = {salary},
                    source_id = {sourceId},
                    notes = '{Escape(txtNotes.Text)}',
                    experience = '{Escape(experience)}',
                    level = '{Escape(level)}',
                    desired_employment_type = '{Escape(desiredEmp)}',
                    desired_work_schedule = '{Escape(desiredSched)}'
                    WHERE id = {candidateId}";
            }
            db.ExecuteQuery(query);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        public void PrefillFromImport(string fullName, string phone, string email, string skills,
                                      string salary, string experience, string level,
                                      string employment, string schedule, string notes)
        {
            txtFullName.Text = fullName;
            txtPhone.Text = phone;
            txtEmail.Text = email;
            txtSkills.Text = skills;
            txtExpectedSalary.Text = salary;
            txtNotes.Text = notes;

            SetComboBoxByText(cmbExperience, experience);
            SetComboBoxByText(cmbLevel, level);
            SetComboBoxByText(cmbDesiredEmploymentType, employment);
            SetComboBoxByText(cmbDesiredWorkSchedule, schedule);
        }

        private void SetComboBoxByText(ComboBox cmb, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            foreach (var item in cmb.Items)
            {
                if (item.ToString() == text)
                {
                    cmb.SelectedItem = item;
                    return;
                }
            }
        }
        private string Escape(string s) => s.Replace("'", "''");
    }
}