using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace HR1
{
    public partial class FormSkillSelector : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        public string SelectedSkills { get; private set; } = "";

        public FormSkillSelector(string currentSkills = "")
        {
            InitializeComponent();
            this.Tag = currentSkills;
        }

        private void FormSkillSelector_Load(object sender, EventArgs e)
        {
            DataTable dt = db.GetDataTable("SELECT name FROM skills ORDER BY name");
            foreach (DataRow row in dt.Rows)
            {
                clbSkills.Items.Add(row["name"].ToString());
            }

            string exists = Tag?.ToString() ?? "";
            var selectedList = exists.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(s => s.Trim().ToLower());
            for (int i = 0; i < clbSkills.Items.Count; i++)
            {
                if (selectedList.Contains(clbSkills.Items[i].ToString().ToLower()))
                {
                    clbSkills.SetItemChecked(i, true);
                }
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var selected = new List<string>();
            foreach (var item in clbSkills.CheckedItems)
            {
                selected.Add(item.ToString());
            }
            SelectedSkills = string.Join(", ", selected);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}