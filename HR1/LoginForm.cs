using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HR1
{
    public class LoginForm : Form
    {
        private const string ValidLogin = "admin";
        private const string ValidPassword = "12345";

        private Panel centerPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Авторизация";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Paint += LoginForm_Paint;

            centerPanel = new Panel()
            {
                Size = new Size(520, 500), 
                BackColor = Color.White,
                Anchor = AnchorStyles.None
            };
            centerPanel.Paint += CenterPanel_Paint;
            this.Controls.Add(centerPanel);
            this.Resize += (s, e) => CenterPanel();

       
            lblTitle = new Label()
            {
                Text = "Авторизация",
                Font = new Font("Segoe UI", 28, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 150, 136),
                Size = new Size(400, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            centerPanel.Controls.Add(lblTitle);

        
            lblSubtitle = new Label()
            {
                Text = "Система подбора персонала",
                Font = new Font("Segoe UI", 13), 
                ForeColor = Color.Gray,
                Size = new Size(400, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            centerPanel.Controls.Add(lblSubtitle);

           
            txtLogin = new TextBox()
            {
                Font = new Font("Segoe UI", 14), 
                Size = new Size(400, 45),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Color.Black,
                BackColor = Color.White,
                PlaceholderText = "  Логин"
            };
            centerPanel.Controls.Add(txtLogin);

       
            txtPassword = new TextBox()
            {
                Font = new Font("Segoe UI", 14),
                Size = new Size(400, 45),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                ForeColor = Color.Black,
                BackColor = Color.White,
                PlaceholderText = "  Пароль"
            };
            centerPanel.Controls.Add(txtPassword);

         
            btnLogin = new Button()
            {
                Text = "Войти",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 150, 136),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(400, 50),
                Cursor = Cursors.Hand
            };
            btnLogin.Click += btnLogin_Click;
        
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(0, 130, 120);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(0, 150, 136);
            centerPanel.Controls.Add(btnLogin);

       
            lblError = new Label()
            {
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(220, 50, 50),
                Size = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            centerPanel.Controls.Add(lblError);

       
            Label iconUser = new Label()
            {
                Text = "👤",
                Font = new Font("Segoe UI", 16),
                Size = new Size(40, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray,
                BackColor = Color.White
            };
            centerPanel.Controls.Add(iconUser);
            Label iconLock = new Label()
            {
                Text = "🔒",
                Font = new Font("Segoe UI", 16),
                Size = new Size(40, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray,
                BackColor = Color.White
            };
            centerPanel.Controls.Add(iconLock);

            CenterElements(iconUser, iconLock);
            CenterPanel();

        
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Application.Exit(); };
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnLogin.PerformClick(); };
           
            txtLogin.TextChanged += (s, e) => lblError.Visible = false;
            txtPassword.TextChanged += (s, e) => lblError.Visible = false;

            this.Shown += (s, e) => txtLogin.Focus();
        }

        private void CenterElements(Label iconUser, Label iconLock)
        {
            int startY = 50;
            lblTitle.Location = new Point((centerPanel.Width - lblTitle.Width) / 2, startY);
            lblSubtitle.Location = new Point((centerPanel.Width - lblSubtitle.Width) / 2, startY + 60);

            int fieldWidth = txtLogin.Width; 
            int left = (centerPanel.Width - fieldWidth - 50) / 2; 
            int fieldY = startY + 120;

            
            iconUser.Location = new Point(left, fieldY);
            txtLogin.Location = new Point(left + 50, fieldY);

  
            int passY = fieldY + 60;
            iconLock.Location = new Point(left, passY);
            txtPassword.Location = new Point(left + 50, passY);

            btnLogin.Location = new Point((centerPanel.Width - btnLogin.Width) / 2, passY + 70);
            lblError.Location = new Point((centerPanel.Width - lblError.Width) / 2, passY + 130);
        }

        private void CenterPanel()
        {
            centerPanel.Left = (this.ClientSize.Width - centerPanel.Width) / 2;
            centerPanel.Top = (this.ClientSize.Height - centerPanel.Height) / 2;
        }

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(
                new Rectangle(0, 0, this.Width, this.Height),
                Color.FromArgb(0, 150, 136),
                Color.FromArgb(63, 81, 181),
                45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void CenterPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle shadowRect = new Rectangle(5, 5, p.Width - 10, p.Height - 10);
            using (var shadowBrush = new SolidBrush(Color.FromArgb(30, Color.Black)))
            {
                g.FillPath(shadowBrush, GetRoundedRect(shadowRect, 15));
            }

            Rectangle rect = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
            using (var path = GetRoundedRect(rect, 15))
            using (var brush = new SolidBrush(Color.White))
            {
                g.FillPath(brush, path);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == ValidLogin && txtPassword.Text == ValidPassword)
            {
               
                MessageBox.Show(
                    "Добро пожаловать! Вход выполнен успешно.",
                    "Успешный вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Неверный логин или пароль";
                lblError.Visible = true;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}