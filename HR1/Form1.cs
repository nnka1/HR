using System;
using System.Drawing;
using System.Windows.Forms;

namespace HR1
{
    public partial class Form1 : Form
    {
       
        private Form activeForm;

        public Form1()
        {
            InitializeComponent();

         
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        
            DatabaseHelper db = new DatabaseHelper();
            if (!db.TestConnection())
            {
               
            }
        }

      
        private void OpenChildForm(Form childForm, object btnSender)
        {
      
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false; 
            childForm.FormBorderStyle = FormBorderStyle.None; 
            childForm.Dock = DockStyle.Fill; 

            this.panelDesktopPane.Controls.Add(childForm);
            this.panelDesktopPane.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();

         
            lblTitle.Text = childForm.Text.ToUpper();
        }

     
        private void btnVacancies_Click(object sender, EventArgs e)
        {
           
            OpenChildForm(new FormVacancies(), sender);
        }

        private void btnCandidates_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormCandidates(), sender);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormReports(), sender);
        }

        private void btnInterviews_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormMatching(), sender);

        }

        private void btnReports_Click_1(object sender, EventArgs e)
        {
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
        }
    }
}