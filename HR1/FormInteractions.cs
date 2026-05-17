using System;
using System.Data;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormInteractions : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        private int candidateId;

        public FormInteractions(int candidateId)
        {
            InitializeComponent();
            this.candidateId = candidateId;
        }

        private void FormInteractions_Load(object sender, EventArgs e)
        {
            LoadInteractions();
        }

        private void LoadInteractions()
        {
            flowPanel.Controls.Clear();
            string query = $@"
                SELECT interaction_date, interaction_type, notes 
                FROM interactions 
                WHERE candidate_id = {candidateId} 
                ORDER BY interaction_date DESC";
            DataTable dt = db.GetDataTable(query);
            foreach (DataRow row in dt.Rows)
            {
                InteractionCard card = new InteractionCard(
                    Convert.ToDateTime(row["interaction_date"]),
                    row["interaction_type"].ToString(),
                    row["notes"].ToString());
                flowPanel.Controls.Add(card);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormInteractionAdd addForm = new FormInteractionAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                string type = addForm.InteractionType;
                string note = addForm.Note.Replace("'", "''");
                db.ExecuteQuery($@"
                    INSERT INTO interactions (candidate_id, interaction_type, notes) 
                    VALUES ({candidateId}, '{type}', '{note}')");
                LoadInteractions();
            }
        }
    }
}