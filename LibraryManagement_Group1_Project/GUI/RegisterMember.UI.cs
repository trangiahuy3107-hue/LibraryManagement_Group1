using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class RegisterMember : Form
    {
        // Khai báo control
        private DataGridView dgvMembers;
        private DataGridView dgvBorrowedBooks;
        private TextBox txtSearch;
        private Button btnSearch, btnAdd, btnEdit, btnDelete;
        private bool isPlaceholder = true;

        private void SetupUI()
        {
            this.Text = "👤 Quản lý Độc giả";
            this.BackColor = Color.White;
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);

            // TableLayoutPanel chính
            TableLayoutPanel mainLayout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(0)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(mainLayout);

            // Header
            Panel headerPanel = new Panel() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(128, 0, 128) };
            Label title = new Label()
            {
                Text = "👤 QUẢN LÝ ĐỘC GIẢ",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 0, 0, 0)
            };
            headerPanel.Controls.Add(title);
            mainLayout.Controls.Add(headerPanel, 0, 0);

            // Hàng chức năng
            TableLayoutPanel functionPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20, 10, 20, 10)
            };
            functionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            functionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            mainLayout.Controls.Add(functionPanel, 0, 1);

            // Nút trái (Thêm, Sửa, Xóa)
            FlowLayoutPanel leftPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnAdd = CreateButton("➕ THÊM ĐỘC GIẢ", Color.FromArgb(0, 122, 204));
            btnEdit = CreateButton("✏️ SỬA ĐỘC GIẢ", Color.FromArgb(255, 193, 7));
            btnDelete = CreateButton("🗑 XÓA ĐỘC GIẢ", Color.FromArgb(220, 53, 69));
            leftPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            functionPanel.Controls.Add(leftPanel, 0, 0);

            // Tìm kiếm phải
            FlowLayoutPanel rightPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnSearch = CreateButton("🔍 TÌM KIẾM", Color.FromArgb(40, 167, 69), 120);
            txtSearch = CreateSearchBox();
            rightPanel.Controls.Add(btnSearch);
            rightPanel.Controls.Add(txtSearch);
            functionPanel.Controls.Add(rightPanel, 1, 0);

            // Nội dung 2 cột
            TableLayoutPanel contentPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20, 10, 20, 20)
            };
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            mainLayout.Controls.Add(contentPanel, 0, 2);

            // Cột trái – Danh sách độc giả
            Panel leftContent = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
            Label lblMembers = new Label() { Text = "📋 DANH SÁCH ĐỘC GIẢ", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(128, 0, 128), Dock = DockStyle.Top, Height = 35 };
            leftContent.Controls.Add(lblMembers);
            dgvMembers = CreateMemberGrid();
            leftContent.Controls.Add(dgvMembers);
            contentPanel.Controls.Add(leftContent, 0, 0);

            // Cột phải – Sách đang mượn
            Panel rightContent = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
            Label lblBorrowed = new Label() { Text = "📚 SÁCH ĐANG MƯỢN", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(128, 0, 128), Dock = DockStyle.Top, Height = 35 };
            rightContent.Controls.Add(lblBorrowed);
            dgvBorrowedBooks = CreateBorrowedGrid();
            rightContent.Controls.Add(dgvBorrowedBooks);
            contentPanel.Controls.Add(rightContent, 1, 0);
        }

        private Button CreateButton(string text, Color backColor, int width = 140)
        {
            return new Button()
            {
                Text = text,
                Size = new Size(width, 48),
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private TextBox CreateSearchBox()
        {
            TextBox tb = new TextBox()
            {
                Size = new Size(320, 48),
                Font = new Font("Segoe UI", 12),
                Text = "Nhập tên độc giả hoặc mã số...",
                ForeColor = Color.Gray,
                Margin = new Padding(0, 5, 15, 5)
            };
            tb.Enter += (s, e) =>
            {
                if (isPlaceholder) { tb.Text = ""; tb.ForeColor = Color.Black; isPlaceholder = false; }
            };
            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = "Nhập tên độc giả hoặc mã số..."; tb.ForeColor = Color.Gray; isPlaceholder = true; }
            };
            tb.TextChanged += (s, e) =>
            {
                if (tb.Text != "Nhập tên độc giả hoặc mã số...") isPlaceholder = false;
            };
            return tb;
        }

        private DataGridView CreateMemberGrid()
        {
            DataGridView dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10),
                RowTemplate = { Height = 35 }
            };
            dgv.SelectionChanged += DgvMembers_SelectionChanged;
            dgv.Columns.Add("Id", "MÃ ĐỘC GIẢ");
            dgv.Columns.Add("Name", "HỌ TÊN");
            dgv.Columns.Add("Email", "EMAIL");
            dgv.Columns.Add("Phone", "ĐIỆN THOẠI");
            return dgv;
        }

        private DataGridView CreateBorrowedGrid()
        {
            DataGridView dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                RowTemplate = { Height = 35 }
            };
            dgv.Columns.Add("BookTitle", "TÊN SÁCH");
            dgv.Columns.Add("BorrowDate", "NGÀY MƯỢN");
            dgv.Columns.Add("DueDate", "HẠN TRẢ");
            return dgv;
        }
    }
}