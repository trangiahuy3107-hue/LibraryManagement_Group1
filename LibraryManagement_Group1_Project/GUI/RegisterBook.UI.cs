using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class RegisterBook : Form
    {
        private DataGridView dgvBooks;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private bool isPlaceholder = true;

        private void SetupUI()
        {
            this.Text = "📚 Quản lý Sách";
            this.BackColor = Color.White;
            this.Size = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);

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
                Text = "📚 QUẢN LÝ SÁCH",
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

            // Nút bên trái
            FlowLayoutPanel leftPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnAdd = CreateButton("➕ THÊM SÁCH", Color.FromArgb(0, 122, 204));
            btnEdit = CreateButton("✏️ SỬA SÁCH", Color.FromArgb(255, 193, 7));
            btnDelete = CreateButton("🗑 XÓA SÁCH", Color.FromArgb(220, 53, 69));
            leftPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            functionPanel.Controls.Add(leftPanel, 0, 0);

            // Tìm kiếm bên phải
            FlowLayoutPanel rightPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnSearch = CreateButton("🔍 TÌM KIẾM", Color.FromArgb(40, 167, 69), 120);
            txtSearch = CreateSearchBox();
            rightPanel.Controls.Add(btnSearch);
            rightPanel.Controls.Add(txtSearch);
            functionPanel.Controls.Add(rightPanel, 1, 0);

            // DataGridView
            Panel dataPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            mainLayout.Controls.Add(dataPanel, 0, 2);

            dgvBooks = CreateDataGridView();
            dataPanel.Controls.Add(dgvBooks);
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
                Text = "Nhập tên sách hoặc tác giả...",
                ForeColor = Color.Gray,
                Margin = new Padding(0, 5, 15, 5),
                ImeMode = ImeMode.On // hỗ trợ tiếng Việt
            };
            tb.Enter += (s, e) =>
            {
                if (isPlaceholder) { tb.Text = ""; tb.ForeColor = Color.Black; isPlaceholder = false; }
            };
            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = "Nhập tên sách hoặc tác giả..."; tb.ForeColor = Color.Gray; isPlaceholder = true; }
            };
            tb.TextChanged += (s, e) =>
            {
                if (tb.Text != "Nhập tên sách hoặc tác giả...") isPlaceholder = false;
            };
            return tb;
        }

        private DataGridView CreateDataGridView()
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
                Font = new Font("Segoe UI", 11),
                RowTemplate = { Height = 40 },
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 245, 245) }
            };
            dgv.Columns.Add("BookNumber", "MÃ SÁCH");
            dgv.Columns.Add("Title", "TÊN SÁCH");
            dgv.Columns.Add("Authors", "TÁC GIẢ");
            dgv.Columns.Add("Publisher", "NHÀ XUẤT BẢN");
            dgv.Columns.Add("Price", "GIÁ (VNĐ)");
            dgv.Columns.Add("Type", "LOẠI SÁCH");
            dgv.Columns.Add("TotalCopies", "TỔNG SỐ");
            dgv.Columns.Add("AvailableCopies", "CÒN SẴN");

            dgv.Columns["BookNumber"].Width = 100;
            dgv.Columns["Title"].Width = 280;
            dgv.Columns["Authors"].Width = 180;
            dgv.Columns["Publisher"].Width = 160;
            dgv.Columns["Price"].Width = 120;
            dgv.Columns["Type"].Width = 100;
            dgv.Columns["TotalCopies"].Width = 80;
            dgv.Columns["AvailableCopies"].Width = 80;

            dgv.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["TotalCopies"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["AvailableCopies"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            return dgv;
        }
    }
}