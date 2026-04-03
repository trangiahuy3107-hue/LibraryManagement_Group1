using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class LoginGUI : Form
    {
        TextBox txtUser, txtPass;

        public LoginGUI()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Đăng nhập";
            this.Size = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // ===== PANEL CHÍNH =====
            Panel panel = new Panel();
            panel.Size = new Size(320, 300);
            panel.Location = new Point(50, 50);
            panel.BackColor = Color.White;
            panel.Padding = new Padding(20);
            panel.Paint += (s, e) => {
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, 20, 20, 180, 90);
                path.AddArc(panel.Width - 20, 0, 20, 20, 270, 90);
                path.AddArc(panel.Width - 20, panel.Height - 20, 20, 20, 0, 90);
                path.AddArc(0, panel.Height - 20, 20, 20, 90, 90);
                path.CloseAllFigures();
                panel.Region = new Region(path);
            };
            this.Controls.Add(panel);

            // ===== TITLE =====
            Label title = new Label();
            title.Text = "🔐 ĐĂNG NHẬP";
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            title.ForeColor = Color.Purple;
            title.AutoSize = true;
            title.Location = new Point(70, 10);
            panel.Controls.Add(title);

            // ===== USER =====
            txtUser = CreateTextBox("👤 Username", 60);
            panel.Controls.Add(txtUser);

            // ===== PASS =====
            txtPass = CreateTextBox("🔒 Password", 110);
            txtPass.PasswordChar = '*';
            panel.Controls.Add(txtPass);

            // ===== BUTTON LOGIN =====
            Button btnLogin = new Button();
            btnLogin.Text = "Đăng nhập";
            btnLogin.Size = new Size(260, 40);
            btnLogin.Location = new Point(30, 170);
            btnLogin.BackColor = Color.Purple;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            btnLogin.Paint += (s, e) => {
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, 20, 20, 180, 90);
                path.AddArc(btnLogin.Width - 20, 0, 20, 20, 270, 90);
                path.AddArc(btnLogin.Width - 20, btnLogin.Height - 20, 20, 20, 0, 90);
                path.AddArc(0, btnLogin.Height - 20, 20, 20, 90, 90);
                path.CloseAllFigures();
                btnLogin.Region = new Region(path);
            };

            btnLogin.Click += BtnLogin_Click;
            panel.Controls.Add(btnLogin);

            // ===== CLOSE BUTTON =====
            Button btnClose = new Button();
            btnClose.Text = "X";
            btnClose.ForeColor = Color.White;
            btnClose.BackColor = Color.Red;
            btnClose.Size = new Size(30, 30);
            btnClose.Location = new Point(this.Width - 50, 10);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnClose);
        }

        private TextBox CreateTextBox(string placeholder, int y)
        {
            TextBox txt = new TextBox();
            txt.Size = new Size(260, 30);
            txt.Location = new Point(30, y);
            txt.Font = new Font("Segoe UI", 10);
            txt.ForeColor = Color.Gray;
            txt.Text = placeholder;

            txt.Enter += (s, e) => {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };

            return txt;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            if (user == "admin" && pass == "123")
            {
                MessageBox.Show("Đăng nhập thành công!");

                MainGUI main = new MainGUI();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }
        }
    }
}