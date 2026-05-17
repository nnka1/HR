using System;
using System.Drawing;
using System.Windows.Forms;

namespace HR1
{
    public partial class InteractionCard : UserControl
    {
        private Panel panelCard;
        private Label lblDate;
        private Label lblType;
        private Label lblNote;

        public InteractionCard(DateTime date, string type, string note)
        {
            InitializeComponent();
            lblDate.Text = date.ToString("dd.MM.yyyy HH:mm");
            lblType.Text = type;
            lblNote.Text = note;
        }

        private void InitializeComponent()
        {
            this.panelCard = new Panel();
            this.lblDate = new Label();
            this.lblType = new Label();
            this.lblNote = new Label();

            this.panelCard.SuspendLayout();
            this.SuspendLayout();

            // panelCard
            this.panelCard.BackColor = Color.White;
            this.panelCard.BorderStyle = BorderStyle.FixedSingle;
            this.panelCard.Controls.Add(this.lblNote);
            this.panelCard.Controls.Add(this.lblType);
            this.panelCard.Controls.Add(this.lblDate);
            this.panelCard.Dock = DockStyle.Fill;
            this.panelCard.Location = new Point(0, 0);
            this.panelCard.Padding = new Padding(10);
            this.panelCard.Size = new Size(350, 65);
            this.panelCard.TabIndex = 0;

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            this.lblDate.ForeColor = Color.Gray;
            this.lblDate.Location = new Point(10, 8);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new Size(80, 12);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "01.01.2024 12:00";

            // lblType
            this.lblType.AutoSize = true;
            this.lblType.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblType.ForeColor = Color.FromArgb(0, 150, 136);
            this.lblType.Location = new Point(10, 24);
            this.lblType.Name = "lblType";
            this.lblType.Size = new Size(70, 13);
            this.lblType.TabIndex = 1;
            this.lblType.Text = "Звонок";

            // lblNote
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new Font("Segoe UI", 8F);
            this.lblNote.Location = new Point(10, 42);
            this.lblNote.MaximumSize = new Size(320, 30);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new Size(100, 13);
            this.lblNote.TabIndex = 2;
            this.lblNote.Text = "Комментарий...";

            // InteractionCard
            this.Controls.Add(this.panelCard);
            this.Name = "InteractionCard";
            this.Size = new Size(350, 65);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}