using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormCandidates : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public FormCandidates()
        {
            InitializeComponent();
            AddImportButton();
        }

        private void FormCandidates_Load(object sender, EventArgs e)
        {
            LoadCards();
        }

        private void AddImportButton()
        {
            Panel topPanel = Controls.Find("panelTop", true).FirstOrDefault() as Panel;
            if (topPanel == null) return;

            Button btnImport = new Button()
            {
                Text = "📥 Импорт из файла",
                BackColor = Color.FromArgb(63, 81, 181),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(380, 15),   
                Size = new Size(240, 40)
            };
            btnImport.Click += btnImport_Click;
            topPanel.Controls.Add(btnImport);
        }

        private void LoadCards()
        {
            flowPanel.Controls.Clear();
            string query = @"
                SELECT c.id, c.full_name, c.phone, c.email, c.skills, 
                       c.expected_salary, s.name AS source_name
                FROM candidates c
                LEFT JOIN sources s ON c.source_id = s.id
                ORDER BY c.full_name";

            DataTable dt = db.GetDataTable(query);
            foreach (DataRow row in dt.Rows)
            {
                CandidateCard card = new CandidateCard(row);
                card.OnChanged += () => LoadCards();
                flowPanel.Controls.Add(card);
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            FormCandidateEdit edit = new FormCandidateEdit();
            if (edit.ShowDialog() == DialogResult.OK)
            {
                LoadCards();
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Текстовые файлы (*.txt)|*.txt";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string content = File.ReadAllText(ofd.FileName);
                    string cleanContent = content;

                    var nameMatch = Regex.Match(content, @"([А-ЯЁ][а-яё]+\s+[А-ЯЁ][а-яё]+(?:\s+[А-ЯЁ][а-яё]+)?)");
                    string fullName = nameMatch.Success ? nameMatch.Value.Trim() : "";

                    var emailMatch = Regex.Match(content, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
                    string email = emailMatch.Success ? emailMatch.Value : "";

                    var phoneMatch = Regex.Match(content, @"(\+?\d{1,2}\s?)?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{2}[\s.-]?\d{2}");
                    string phone = phoneMatch.Success ? phoneMatch.Value.Trim() : "";

                    if (!string.IsNullOrEmpty(fullName)) cleanContent = cleanContent.Replace(fullName, "");
                    if (!string.IsNullOrEmpty(email)) cleanContent = cleanContent.Replace(email, "");
                    if (!string.IsNullOrEmpty(phone)) cleanContent = cleanContent.Replace(phone, "");

                    DataTable skillsTable = db.GetDataTable("SELECT name FROM skills");
                    List<string> foundSkills = new List<string>();
                    string lowerContent = content.ToLower();
                    foreach (DataRow row in skillsTable.Rows)
                    {
                        string skill = row["name"].ToString().ToLower();
                        if (lowerContent.Contains(skill))
                        {
                            foundSkills.Add(row["name"].ToString()); 
                                                                     
                            cleanContent = Regex.Replace(cleanContent, Regex.Escape(row["name"].ToString()), "", RegexOptions.IgnoreCase);
                        }
                    }
                    string skills = string.Join(", ", foundSkills.Distinct());

                    string salary = "";
                    var salaryMatch = Regex.Match(content, @"(?:зарплата|зп|ожидаемая|salary|expected)\D*(\d[\d\s]*\d)\s*(?:руб|₽|rub)?", RegexOptions.IgnoreCase);
                    if (salaryMatch.Success)
                        salary = salaryMatch.Groups[1].Value.Replace(" ", "");

                    string experience = "";
                    if (Regex.IsMatch(content, @"без опыта|без опыта работы|no experience", RegexOptions.IgnoreCase))
                        experience = "Без опыта";
                    else if (Regex.IsMatch(content, @"1-3 года|1-3 year|от 1 до 3", RegexOptions.IgnoreCase))
                        experience = "От 1 до 3 лет";
                    else if (Regex.IsMatch(content, @"3-6 лет|3-6 year|от 3 до 6", RegexOptions.IgnoreCase))
                        experience = "От 3 до 6 лет";
                    else if (Regex.IsMatch(content, @"более 6|6\+|свыше 6|more than 6", RegexOptions.IgnoreCase))
                        experience = "Более 6 лет";

                    string level = "";
                    if (Regex.IsMatch(content, @"\b(junior|младший)\b", RegexOptions.IgnoreCase)) level = "Junior";
                    else if (Regex.IsMatch(content, @"\b(middle|средний)\b", RegexOptions.IgnoreCase)) level = "Middle";
                    else if (Regex.IsMatch(content, @"\b(senior|старший)\b", RegexOptions.IgnoreCase)) level = "Senior";
                    else if (Regex.IsMatch(content, @"\b(lead|ведущий)\b", RegexOptions.IgnoreCase)) level = "Lead";

                    string employment = "";
                    if (Regex.IsMatch(content, @"полная занятость|full time|полный день", RegexOptions.IgnoreCase)) employment = "Полная занятость";
                    else if (Regex.IsMatch(content, @"частичная|part time|неполный день", RegexOptions.IgnoreCase)) employment = "Частичная занятость";
                    else if (Regex.IsMatch(content, @"стажировка|intern", RegexOptions.IgnoreCase)) employment = "Стажировка";
                    else if (Regex.IsMatch(content, @"проектная|project work", RegexOptions.IgnoreCase)) employment = "Проектная работа";

                    string schedule = "";
                    if (Regex.IsMatch(content, @"удалённо|удаленка|remote", RegexOptions.IgnoreCase)) schedule = "Удалённо";
                    else if (Regex.IsMatch(content, @"офис|office", RegexOptions.IgnoreCase)) schedule = "Офис";
                    else if (Regex.IsMatch(content, @"гибрид|hybrid", RegexOptions.IgnoreCase)) schedule = "Гибрид";

                    cleanContent = Regex.Replace(cleanContent, @"\s{2,}", " ").Trim();

                    FormCandidateEdit edit = new FormCandidateEdit();
                    edit.PrefillFromImport(fullName, phone, email, skills, salary, experience, level, employment, schedule, cleanContent);
                    if (edit.ShowDialog() == DialogResult.OK)
                    {
                        LoadCards();
                    }
                }
            }
        }

    }
}