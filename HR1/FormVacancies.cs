using System;
using System.Data;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormVacancies : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public FormVacancies()
        {
            InitializeComponent();
        }

        private void FormVacancies_Load(object sender, EventArgs e)
        {
            LoadCards();
        }

        private void LoadCards()
        {
            flowPanel.Controls.Clear();
            string query = "SELECT * FROM vacancies WHERE is_active = true ORDER BY title";
            DataTable dt = db.GetDataTable(query);
            foreach (DataRow row in dt.Rows)
            {
                VacancyCard card = new VacancyCard(row);
                card.OnChanged += () => LoadCards();
                flowPanel.Controls.Add(card);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormVacancyEdit edit = new FormVacancyEdit();
            if (edit.ShowDialog() == DialogResult.OK)
                LoadCards();
        }
    }
}