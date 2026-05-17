using System;
using System.Drawing;
using System.Windows.Forms;

namespace HR1
{
    public class FormInteractionAdd : Form
    {
        private TextBox txtNote;
        private ComboBox cmbType;
        private Button btnOk;
        private Button btnCancel;
        private Label lblType;
        private Label lblNote;

        public string InteractionType => cmbType.SelectedItem?.ToString() ?? "";
        public string Note => txtNote.Text;

        public FormInteractionAdd()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.cmbType = new ComboBox();
            this.txtNote = new TextBox();
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.lblType = new Label();
            this.lblNote = new Label();
            this.SuspendLayout();

            // cmbType
            this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbType.Font = new Font("Segoe UI", 9F);
            this.cmbType.Items.AddRange(new object[] { "Звонок", "Письмо", "Встреча", "Собеседование", "Тестовое задание", "Другое" });
            this.cmbType.Location = new Point(90, 15);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new Size(200, 23);
            this.cmbType.TabIndex = 0;

            // txtNote
            this.txtNote.Font = new Font("Segoe UI", 9F);
            this.txtNote.Location = new Point(90, 50);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new Size(200, 80);
            this.txtNote.TabIndex = 1;

            // btnOk
            this.btnOk.BackColor = Color.FromArgb(0, 150, 136);
            this.btnOk.FlatStyle = FlatStyle.Flat;
            this.btnOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnOk.ForeColor = Color.White;
            this.btnOk.Location = new Point(90, 145);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new Size(90, 28);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "Добавить";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            // btnCancel
            this.btnCancel.BackColor = Color.Gray;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(200, 145);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(90, 28);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // lblType
            this.lblType.AutoSize = true;
            this.lblType.Location = new Point(15, 18);
            this.lblType.Name = "lblType";
            this.lblType.Size = new Size(69, 15);
            this.lblType.TabIndex = 4;
            this.lblType.Text = "Тип связи:";

            // lblNote
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new Point(15, 53);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new Size(63, 15);
            this.lblNote.TabIndex = 5;
            this.lblNote.Text = "Заметка:";

            // FormInteractionAdd
            this.ClientSize = new Size(320, 190);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.cmbType);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Новое взаимодействие";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}