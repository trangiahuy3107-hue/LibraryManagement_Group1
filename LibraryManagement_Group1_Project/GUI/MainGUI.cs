using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class MainGUI : Form
    {
        Panel sidebar, content, topbar;
        PictureBox logo;

        public MainGUI()
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Library Management System";
            // Sử dụng đúng tên tài nguyên
            this.BackgroundImage = Properties.Resources.book_wallpaper;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            InitUI();
        }

        void InitUI()
        {
            // ===== TOPBAR =====
            topbar = new Panel()
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(180, 128, 0, 128) // Tím mờ (alpha 180)
            };

            // ===== SIDEBAR =====
            sidebar = new Panel()
            {
                Width = 200,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(180, 128, 0, 128) // Tím mờ
            };

            // ===== CONTENT =====
            content = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            // Logo ở giữa content (chỉ hiện khi không có form con)
            logo = new PictureBox()
            {
                Image = Properties.Resources.Logo_HAU, // Sử dụng đúng tên Logo_HAU
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Width = 300,
                Height = 300
            };
            // Căn giữa
            logo.Location = new Point((content.Width - logo.Width) / 2, (content.Height - logo.Height) / 2);
            logo.Anchor = AnchorStyles.None;
            content.Controls.Add(logo);

            // MENU BUTTON
            sidebar.Controls.Add(CreateButton("🏠 Trang chủ", 0, (s, e) => LoadForm(new DashboardGUI())));
            sidebar.Controls.Add(CreateButton("📚 Sách", 1, (s, e) => LoadForm(new RegisterBook())));
            sidebar.Controls.Add(CreateButton("👤 Độc giả", 2, (s, e) => LoadForm(new RegisterMember())));
            sidebar.Controls.Add(CreateButton("📦 Mượn", 3, (s, e) => LoadForm(new BorrowGUI())));
            sidebar.Controls.Add(CreateButton("🔄 Trả", 4, (s, e) => LoadForm(new ReturnGUI())));
            sidebar.Controls.Add(CreateButton("⭐ Đặt", 5, (s, e) => LoadForm(new ReserveGUI())));

            this.Controls.Add(content);
            this.Controls.Add(sidebar);
            this.Controls.Add(topbar);

            // Xử lý resize để logo luôn ở giữa content
            this.Resize += (s, e) => CenterLogo();
            // Cũng gọi khi content thay đổi kích thước
            content.Resize += (s, e) => CenterLogo();
        }

        private void CenterLogo()
        {
            if (logo != null && content != null)
            {
                logo.Location = new Point((content.Width - logo.Width) / 2, (content.Height - logo.Height) / 2);
            }
        }

        Button CreateButton(string text, int i, EventHandler click)
        {
            Button btn = new Button()
            {
                Text = text,
                Width = 200,
                Height = 50,
                Location = new Point(0, 60 + i * 60),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Font = new Font("Segoe UI", 11, FontStyle.Regular)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(80, 255, 255, 255);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.Transparent;
            return btn;
        }

        void LoadForm(Form f)
        {
            // Ẩn logo khi có form con
            logo.Visible = false;
            content.Controls.Clear();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            f.FormBorderStyle = FormBorderStyle.None;
            f.BackColor = Color.White;
            content.Controls.Add(f);
            f.Show();
            f.BringToFront();
        }
    }
}