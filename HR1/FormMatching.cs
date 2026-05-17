using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormMatching : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public FormMatching()
        {
            InitializeComponent();
        }

        private void FormMatching_Load(object sender, EventArgs e)
        {
            LoadVacancies();
        }

        private void LoadVacancies()
        {
            DataTable dt = db.GetDataTable("SELECT id, title FROM vacancies WHERE is_active = true ORDER BY title");
            cmbVacancy.DataSource = dt;
            cmbVacancy.DisplayMember = "title";
            cmbVacancy.ValueMember = "id";
            cmbVacancy.SelectedIndex = -1;
        }

        private void btnMatch_Click(object sender, EventArgs e)
        {
            if (cmbVacancy.SelectedValue == null)
            {
                MessageBox.Show("Выберите вакансию!");
                return;
            }

            int vacancyId = Convert.ToInt32(cmbVacancy.SelectedValue);
            DataTable vacDt = db.GetDataTable($"SELECT * FROM vacancies WHERE id = {vacancyId}");
            if (vacDt.Rows.Count == 0)
            {
                MessageBox.Show("Вакансия не найдена.");
                return;
            }
            DataRow vacRow = vacDt.Rows[0];

            string req = vacRow["requirements"].ToString();
            string reqExp = vacRow["required_experience"].ToString();
            string reqLevel = vacRow["level"].ToString();
            string reqEmpType = vacRow["employment_type"].ToString();
            string reqSched = vacRow["work_schedule"].ToString();
            int? salMin = vacRow["salary_min"] == DBNull.Value ? (int?)null : Convert.ToInt32(vacRow["salary_min"]);
            int? salMax = vacRow["salary_max"] == DBNull.Value ? (int?)null : Convert.ToInt32(vacRow["salary_max"]);

            var reqWords = SplitSkills(req);

            DataTable candDt = db.GetDataTable(@"SELECT id, full_name, email, skills, experience, level, 
                                               desired_employment_type, desired_work_schedule, expected_salary 
                                               FROM candidates");
            List<CandidateMatchInfo> matches = new List<CandidateMatchInfo>();

            foreach (DataRow cand in candDt.Rows)
            {
                string skills = cand["skills"].ToString();
                if (string.IsNullOrWhiteSpace(skills)) continue;

                var skillWords = SplitSkills(skills);
                int common = reqWords.Count > 0 ? reqWords.Intersect(skillWords).Count() : 0;
                double skillScore = reqWords.Count > 0 ? (double)common / reqWords.Count : 0;

                double expScore = (!string.IsNullOrEmpty(reqExp) && reqExp == cand["experience"].ToString()) ? 1.0 : 0.0;

                string candLevel = cand["level"].ToString();
                double levelScore = (!string.IsNullOrEmpty(reqLevel) && reqLevel == candLevel) ? 1.0 :
                                    string.IsNullOrEmpty(candLevel) ? 0.5 : 0.0;

                double empScore = (!string.IsNullOrEmpty(reqEmpType) && reqEmpType == cand["desired_employment_type"].ToString()) ? 1.0 : 0.0;
                double schedScore = (!string.IsNullOrEmpty(reqSched) && reqSched == cand["desired_work_schedule"].ToString()) ? 1.0 : 0.0;

                double salaryBonus = 0.0;
                if (cand["expected_salary"] != DBNull.Value && salMin.HasValue && salMax.HasValue)
                {
                    int expSal = Convert.ToInt32(cand["expected_salary"]);
                    if (expSal >= salMin.Value && expSal <= salMax.Value) salaryBonus = 0.15;
                    else if (expSal >= salMin.Value * 0.8 && expSal <= salMax.Value * 1.2) salaryBonus = 0.1;
                }
                else if (cand["expected_salary"] == DBNull.Value)
                {
                    salaryBonus = 0.05;
                }

                double total = (skillScore * 0.5) + (expScore * 0.2) + (levelScore * 0.15) + (empScore * 0.1) + (schedScore * 0.05) + salaryBonus;
                int matchPercent = (int)Math.Round(total * 100);
                matchPercent = Math.Min(matchPercent, 100);

                if (matchPercent > 0)
                {
                    matches.Add(new CandidateMatchInfo
                    {
                        CandidateId = Convert.ToInt32(cand["id"]),
                        FullName = cand["full_name"].ToString(),
                        Email = cand["email"].ToString(),
                        Skills = skills,
                        MatchPercent = matchPercent,
                        SkillPercent = (int)(skillScore * 100),
                        ExpPercent = (int)(expScore * 100),
                        LevelPercent = (int)(levelScore * 100),
                        EmpPercent = (int)(empScore * 100),
                        SchedPercent = (int)(schedScore * 100),
                        SalaryPercent = (int)(salaryBonus * 100 / 0.15) // нормировка к 100%
                    });
                }
            }

            flowPanel.Controls.Clear();
            if (matches.Count == 0)
            {
                MessageBox.Show("Нет подходящих кандидатов.");
                return;
            }

            var sorted = matches.OrderByDescending(m => m.MatchPercent).ToList();
            foreach (var m in sorted)
            {
                CandidateMatchCard card = new CandidateMatchCard(m, vacancyId);
                card.OnActionTaken += () => btnMatch_Click(null, null);
                flowPanel.Controls.Add(card);
            }
        }

        private List<string> SplitSkills(string text)
        {
            return text.ToLower()
                .Split(new char[] { ' ', ',', '.', ';', ':', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 1)
                .ToList();
        }
    }
}