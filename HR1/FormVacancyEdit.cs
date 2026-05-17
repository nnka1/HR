using System;
using System.Data;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormVacancyEdit : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        private int vacancyId;

        public FormVacancyEdit(int id = 0)
        {
            InitializeComponent();
            vacancyId = id;

            // Маска для зарплаты
            txtSalaryMin.KeyPress += SalaryKeyPress;
            txtSalaryMax.KeyPress += SalaryKeyPress;
            txtSalaryMin.Enter += SalaryEnter;
            txtSalaryMax.Enter += SalaryEnter;
            txtSalaryMin.Leave += SalaryLeave;
            txtSalaryMax.Leave += SalaryLeave;

            if (id > 0)
                LoadVacancy(id);
        }

        private void FormVacancyEdit_Load(object sender, EventArgs e) { }

        private void LoadVacancy(int id)
        {
            DataTable dt = db.GetDataTable($"SELECT * FROM vacancies WHERE id = {id}");
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];
            txtTitle.Text = r["title"].ToString();
            txtDepartment.Text = r["department"].ToString();
            txtSalaryMin.Text = r["salary_min"] != DBNull.Value
                ? Convert.ToInt32(r["salary_min"]).ToString() : "";
            txtSalaryMax.Text = r["salary_max"] != DBNull.Value
                ? Convert.ToInt32(r["salary_max"]).ToString() : "";
            cmbExperience.SelectedItem = r["required_experience"].ToString();
            cmbLevel.SelectedItem = r["level"].ToString();
            cmbEmploymentType.SelectedItem = r["employment_type"].ToString();
            cmbWorkSchedule.SelectedItem = r["work_schedule"].ToString();
            txtRequirements.Text = r["requirements"].ToString();
            txtDescription.Text = r["description"].ToString();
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
            FormSkillSelector selector = new FormSkillSelector(txtRequirements.Text);
            if (selector.ShowDialog() == DialogResult.OK)
                txtRequirements.Text = selector.SelectedSkills;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название вакансии!");
                return;
            }

            // Удаляем все нецифровые символы
            string salMin = System.Text.RegularExpressions.Regex.Replace(txtSalaryMin.Text, @"[^\d]", "");
            string salMax = System.Text.RegularExpressions.Regex.Replace(txtSalaryMax.Text, @"[^\d]", "");
            salMin = string.IsNullOrEmpty(salMin) ? "NULL" : salMin;
            salMax = string.IsNullOrEmpty(salMax) ? "NULL" : salMax;

            string query;
            if (vacancyId == 0)
            {
                query = $@"INSERT INTO vacancies 
            (title, department, salary_min, salary_max, required_experience, level, employment_type, work_schedule, requirements, description)
            VALUES ('{Escape(txtTitle.Text)}', '{Escape(txtDepartment.Text)}', {salMin}, {salMax}, 
                    '{cmbExperience.Text}', '{cmbLevel.Text}', '{cmbEmploymentType.Text}', '{cmbWorkSchedule.Text}',
                    '{Escape(txtRequirements.Text)}', '{Escape(txtDescription.Text)}')";
            }
            else
            {
                query = $@"UPDATE vacancies SET 
            title = '{Escape(txtTitle.Text)}',
            department = '{Escape(txtDepartment.Text)}',
            salary_min = {salMin},
            salary_max = {salMax},
            required_experience = '{cmbExperience.Text}',
            level = '{cmbLevel.Text}',
            employment_type = '{cmbEmploymentType.Text}',
            work_schedule = '{cmbWorkSchedule.Text}',
            requirements = '{Escape(txtRequirements.Text)}',
            description = '{Escape(txtDescription.Text)}'
            WHERE id = {vacancyId}";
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

        private string Escape(string s) => s.Replace("'", "''");
    }
}