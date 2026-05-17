using System;
using System.Data;
using System.Windows.Forms;

namespace HR1
{
    public partial class VacancyCard : UserControl
    {
        public int VacancyId { get; private set; }
        private DatabaseHelper db = new DatabaseHelper();
        public event Action OnChanged;

        public VacancyCard(DataRow row)
        {
            InitializeComponent();
            LoadData(row);
        }

        private void LoadData(DataRow row)
        {
            VacancyId = Convert.ToInt32(row["id"]);
            lblTitle.Text = row["title"].ToString();
            lblDepartment.Text = row["department"].ToString();

            string salary = "";
            if (row["salary_min"] != DBNull.Value)
            {
                int min = Convert.ToInt32(row["salary_min"]);
                salary = min.ToString("N0").Replace(",", " ");
            }
            if (row["salary_max"] != DBNull.Value)
            {
                int max = Convert.ToInt32(row["salary_max"]);
                if (!string.IsNullOrEmpty(salary)) salary += " - ";
                salary += max.ToString("N0").Replace(",", " ") + " руб.";
            }
            lblSalary.Text = salary;

            lblExperience.Text = row["required_experience"].ToString();
            bool isActive = Convert.ToBoolean(row["is_active"]);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            FormVacancyEdit editForm = new FormVacancyEdit(VacancyId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                OnChanged?.Invoke();
            }
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Переместить вакансию в архив?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                db.ExecuteQuery($"UPDATE vacancies SET is_active = false WHERE id = {VacancyId}");
                OnChanged?.Invoke();
            }
        }
    }
}