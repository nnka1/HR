using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HR1
{
    public class FormStatusSelect : Form
    {
        private ComboBox cmbStatus;
        private Button btnOk;
        private Button btnCancel;
        private DatabaseHelper db = new DatabaseHelper();

        public int SelectedStatusId { get; private set; }

        public FormStatusSelect(int currentStatusId)
        {
            InitializeComponent();
            LoadStatuses(currentStatusId);
        }

        private void InitializeComponent()
        {
            this.Text = "Выберите статус";
            this.Size = new Size(300, 150);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            var lbl = new Label()
            {
                Text = "Статус:",
                Location = new Point(15, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            cmbStatus = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(15, 35),
                Size = new Size(250, 23)
            };

            btnOk = new Button()
            {
                Text = "Применить",
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(70, 70),
                Size = new Size(90, 30)
            };
            btnOk.Click += (s, e) =>
            {
                if (cmbStatus.SelectedValue != null)
                {
                    SelectedStatusId = (int)cmbStatus.SelectedValue;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Выберите статус.");
                }
            };

            btnCancel = new Button()
            {
                Text = "Отмена",
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(170, 70),
                Size = new Size(90, 30)
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            this.Controls.Add(lbl);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }

        private void LoadStatuses(int currentStatusId)
        {
            DataTable dt = db.GetDataTable("SELECT id, name FROM statuses ORDER BY id");
            cmbStatus.DataSource = dt;
            cmbStatus.DisplayMember = "name";
            cmbStatus.ValueMember = "id";
            cmbStatus.SelectedValue = currentStatusId;
        }
    }
}