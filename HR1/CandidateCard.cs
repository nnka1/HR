using System;
using System.Data;
using System.Windows.Forms;

namespace HR1
{
    public partial class CandidateCard : UserControl
    {
        public int CandidateId { get; private set; }
        private DatabaseHelper db = new DatabaseHelper();
        public event Action OnChanged;

        public CandidateCard(DataRow row)
        {
            InitializeComponent();
            LoadData(row);
        }

        private void LoadData(DataRow row)
        {
            CandidateId = Convert.ToInt32(row["id"]);
            lblFullName.Text = row["full_name"].ToString();

            string phone = row["phone"].ToString();
            string email = row["email"].ToString();
            lblPhoneEmail.Text = $"{phone} | {email}";

            lblSkills.Text = "Навыки: " + row["skills"].ToString();
            lblSource.Text = "Источник: " + row["source_name"].ToString();

            if (row["expected_salary"] != DBNull.Value)
            {
                int salary = Convert.ToInt32(row["expected_salary"]);
                lblExpectedSalary.Text = "ЗП: " + salary.ToString("N0").Replace(",", " ");
            }
            else
            {
                lblExpectedSalary.Text = "ЗП: не указана";
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            FormCandidateEdit edit = new FormCandidateEdit(CandidateId);
            if (edit.ShowDialog() == DialogResult.OK)
                OnChanged?.Invoke();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить кандидата безвозвратно (все связи и история будут удалены)?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.ExecuteQuery($"DELETE FROM candidates WHERE id = {CandidateId}");
                OnChanged?.Invoke();
            }
        }
    }
}