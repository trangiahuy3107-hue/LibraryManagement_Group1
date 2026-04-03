using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LibraryManagement_Group1_Project.DAL;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class DashboardGUI : Form
    {
        private Label lblBookValue;
        private Label lblMemberValue;
        private Label lblBorrowingValue;

        public DashboardGUI()
        {
            InitializeComponent();
            this.Text = "📊 Bảng điều khiển";
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += DashboardGUI_Load;
        }

        private void DashboardGUI_Load(object sender, EventArgs e)
        {
            SetupUI();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            if (!DBConnection.IsConnected)
            {
                MessageBox.Show("Không có kết nối database. Vui lòng kiểm tra.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int totalBooks = 0, totalMembers = 0, borrowingCount = 0;
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sqlBooks = "SELECT COUNT(*) FROM Book";
                totalBooks = (int)new SqlCommand(sqlBooks, conn).ExecuteScalar();

                string sqlMembers = "SELECT COUNT(*) FROM Member";
                totalMembers = (int)new SqlCommand(sqlMembers, conn).ExecuteScalar();

                string sqlBorrowing = "SELECT COUNT(*) FROM CirculatedCopy WHERE returnedDate IS NULL";
                borrowingCount = (int)new SqlCommand(sqlBorrowing, conn).ExecuteScalar();
            }

            lblBookValue.Text = totalBooks.ToString();
            lblMemberValue.Text = totalMembers.ToString();
            lblBorrowingValue.Text = borrowingCount.ToString();
        }

        private void SetupUI()
        {
            this.Controls.Clear();

            Label header = new Label
            {
                Text = "📊 BẢNG ĐIỀU KHIỂN THƯ VIỆN",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                AutoSize = true,
                Location = new Point(50, 30)
            };
            this.Controls.Add(header);

            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(50, 120, 50, 50)
            };
            this.Controls.Add(flowPanel);

            lblBookValue = CreateCard(flowPanel, "📚 Tổng số sách", "books", Color.FromArgb(52, 152, 219));
            lblMemberValue = CreateCard(flowPanel, "👤 Tổng số độc giả", "members", Color.FromArgb(46, 204, 113));
            lblBorrowingValue = CreateCard(flowPanel, "📦 Đang mượn", "borrowing", Color.FromArgb(241, 196, 15));

            Button btnRefresh = new Button
            {
                Text = "🔄 Làm mới",
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(this.ClientSize.Width - 180, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRefresh.Click += (s, e) => LoadStatistics();
            this.Controls.Add(btnRefresh);

            this.Resize += (s, e) => btnRefresh.Location = new Point(this.ClientSize.Width - 180, 40);
        }

        private Label CreateCard(FlowLayoutPanel parent, string title, string tag, Color color)
        {
            Panel card = new Panel
            {
                Width = 280,
                Height = 160,
                Margin = new Padding(20, 10, 20, 10),
                BackColor = Color.White,
                Tag = tag
            };

            card.Paint += (sender, e) =>
            {
                GraphicsPath path = new GraphicsPath();
                int radius = 20;
                Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                card.Region = new Region(path);
            };
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(250, 250, 250);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            Panel colorStrip = new Panel { Height = 12, Dock = DockStyle.Top, BackColor = color };
            card.Controls.Add(colorStrip);

            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64),
                Location = new Point(20, 25),
                AutoSize = true
            };
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label
            {
                Name = "valueLabel",
                Text = "0",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(20, 70),
                AutoSize = true
            };
            card.Controls.Add(valueLabel);

            parent.Controls.Add(card);
            return valueLabel;
        }
    }
}