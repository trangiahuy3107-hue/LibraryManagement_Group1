using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class ReturnGUI : Form
    {
        private DataGridView dgvBorrowedBooks;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtBorrowId;
        private TextBox txtMemberName;
        private TextBox txtBookTitle;
        private TextBox txtBorrowDate;
        private TextBox txtDueDate;
        private TextBox txtFine;
        private Button btnReturn;
        private Button btnRefresh;
        private bool isPlaceholder = true;

        private void SetupUI()
        {
            this.Text = "🔄 TRẢ SÁCH";
            this.BackColor = Color.White;
            this.Size = new Size(1200, 700);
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
                Text = "🔄 TRẢ SÁCH",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 0, 0, 0)
            };
            headerPanel.Controls.Add(title);
            mainLayout.Controls.Add(headerPanel, 0, 0);

            // Function bar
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

            // Left buttons (Return and Refresh side by side)
            FlowLayoutPanel leftPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnReturn = CreateButton("🔄 TRẢ SÁCH", Color.FromArgb(0, 122, 204));
            btnRefresh = CreateButton("🔄 LÀM MỚI", Color.FromArgb(40, 167, 69), 120);
            leftPanel.Controls.AddRange(new Control[] { btnReturn, btnRefresh });
            functionPanel.Controls.Add(leftPanel, 0, 0);

            // Right search
            FlowLayoutPanel rightPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnSearch = CreateButton("🔍 TÌM KIẾM", Color.FromArgb(40, 167, 69), 120);
            txtSearch = CreateSearchBox();
            rightPanel.Controls.Add(btnSearch);
            rightPanel.Controls.Add(txtSearch);
            functionPanel.Controls.Add(rightPanel, 1, 0);

            // Main content: left info panel, right data grid
            TableLayoutPanel contentPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20, 10, 20, 20)
            };
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            mainLayout.Controls.Add(contentPanel, 0, 2);

            // Left panel: Borrow details
            Panel infoPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.FromArgb(248, 248, 248), BorderStyle = BorderStyle.FixedSingle };
            Label lblTitle = new Label()
            {
                Text = "THÔNG TIN MƯỢN / TRẢ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };
            infoPanel.Controls.Add(lblTitle);

            int y = 50;
            AddReadOnlyField(infoPanel, "Mã mượn:", ref y, out txtBorrowId);
            AddReadOnlyField(infoPanel, "Độc giả:", ref y, out txtMemberName);
            AddReadOnlyField(infoPanel, "Sách:", ref y, out txtBookTitle);
            AddReadOnlyField(infoPanel, "Ngày mượn:", ref y, out txtBorrowDate);
            AddReadOnlyField(infoPanel, "Hạn trả:", ref y, out txtDueDate);
            AddReadOnlyField(infoPanel, "Tiền phạt (VNĐ):", ref y, out txtFine);
            txtFine.ForeColor = Color.Red;

            // No extra Return button here; it's already in leftPanel
            contentPanel.Controls.Add(infoPanel, 0, 0);

            // Right panel: DataGridView
            Panel rightGridPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
            Label lblBorrowed = new Label()
            {
                Text = "📋 DANH SÁCH SÁCH ĐANG MƯỢN",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                Dock = DockStyle.Top,
                Height = 35
            };
            rightGridPanel.Controls.Add(lblBorrowed);
            dgvBorrowedBooks = CreateBorrowedGrid();
            rightGridPanel.Controls.Add(dgvBorrowedBooks);
            contentPanel.Controls.Add(rightGridPanel, 1, 0);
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
                Text = "Nhập tên độc giả hoặc tên sách...",
                ForeColor = Color.Gray,
                Margin = new Padding(0, 5, 15, 5),
                ImeMode = ImeMode.On
            };
            tb.Enter += (s, e) =>
            {
                if (isPlaceholder) { tb.Text = ""; tb.ForeColor = Color.Black; isPlaceholder = false; }
            };
            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = "Nhập tên độc giả hoặc tên sách..."; tb.ForeColor = Color.Gray; isPlaceholder = true; }
            };
            tb.TextChanged += (s, e) =>
            {
                if (tb.Text != "Nhập tên độc giả hoặc tên sách...") isPlaceholder = false;
            };
            return tb;
        }

        private void AddReadOnlyField(Panel parent, string labelText, ref int y, out TextBox textBox)
        {
            Label lbl = new Label()
            {
                Text = labelText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            textBox = new TextBox()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, y - 3),
                Width = 200,
                ReadOnly = true,
                BackColor = Color.White,
                ImeMode = ImeMode.On
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(textBox);
            y += 45;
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
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10),
                RowTemplate = { Height = 35 },
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 245, 245) }
            };
            dgv.Columns.Add("CirculatedCopyId", "ID");
            dgv.Columns.Add("MemberName", "Độc giả");
            dgv.Columns.Add("BookTitle", "Sách");
            dgv.Columns.Add("BorrowDate", "Ngày mượn");
            dgv.Columns.Add("DueDate", "Hạn trả");
            dgv.Columns.Add("Status", "Trạng thái");

            dgv.Columns["CirculatedCopyId"].Width = 60;
            dgv.Columns["MemberName"].Width = 150;
            dgv.Columns["BookTitle"].Width = 200;
            dgv.Columns["BorrowDate"].Width = 100;
            dgv.Columns["DueDate"].Width = 100;
            dgv.Columns["Status"].Width = 100;

            dgv.Columns["CirculatedCopyId"].Visible = true;

            return dgv;
        }
    }
}