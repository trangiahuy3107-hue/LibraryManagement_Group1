using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement_Group1_Project.DAL;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class BorrowGUI : Form
    {
        // Control declarations – chúng sẽ được khởi tạo trong SetupUI
        private TextBox txtMemberCode;
        private TextBox txtBookCode;
        private DateTimePicker dtpBorrowDate;
        private DateTimePicker dtpDueDate;
        private Button btnBorrow;
        private DataGridView dgvBorrowedBooks;
        private Label lblMemberName;
        private Label lblBookTitle;
        private Label lblAvailableCopies;
        private Label lblStatus;

        private void SetupUI()
        {
            this.Text = "📦 MƯỢN SÁCH";
            this.BackColor = Color.White;
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);

            // Main TableLayoutPanel
            TableLayoutPanel mainLayout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(20)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(mainLayout);

            // Title (dùng chung cho cả 2 cột? đặt ở cột 1 hàng 0 nhưng span)
            Label title = new Label()
            {
                Text = "📦 MƯỢN SÁCH",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };
            mainLayout.Controls.Add(title, 0, 0);
            mainLayout.SetColumnSpan(title, 2);

            // Panel nhập thông tin (cột trái)
            Panel inputPanel = new Panel() { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
            inputPanel.Padding = new Padding(15);
            mainLayout.Controls.Add(inputPanel, 0, 1);

            // Dùng TableLayoutPanel cho các trường nhập
            TableLayoutPanel fieldsPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                RowCount = 8,
                AutoSize = true,
                Padding = new Padding(10)
            };
            fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 8; i++) fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            // Row 0: Mã độc giả
            fieldsPanel.Controls.Add(CreateLabel("Mã độc giả:"), 0, 0);
            txtMemberCode = new TextBox() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11) };
            txtMemberCode.TextChanged += TxtMemberCode_TextChanged;
            fieldsPanel.Controls.Add(txtMemberCode, 1, 0);

            // Row 1: Tên độc giả (đọc tự động)
            fieldsPanel.Controls.Add(CreateLabel("Tên độc giả:"), 0, 1);
            lblMemberName = new Label() { Text = "", ForeColor = Color.Gray, Font = new Font("Segoe UI", 10), Dock = DockStyle.Fill, AutoSize = false };
            fieldsPanel.Controls.Add(lblMemberName, 1, 1);

            // Row 2: Mã sách
            fieldsPanel.Controls.Add(CreateLabel("Mã sách:"), 0, 2);
            txtBookCode = new TextBox() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11) };
            txtBookCode.TextChanged += TxtBookCode_TextChanged;
            fieldsPanel.Controls.Add(txtBookCode, 1, 2);

            // Row 3: Tên sách
            fieldsPanel.Controls.Add(CreateLabel("Tên sách:"), 0, 3);
            lblBookTitle = new Label() { Text = "", ForeColor = Color.Gray, Font = new Font("Segoe UI", 10), Dock = DockStyle.Fill };
            fieldsPanel.Controls.Add(lblBookTitle, 1, 3);

            // Row 4: Số lượng còn
            fieldsPanel.Controls.Add(CreateLabel("Còn sẵn:"), 0, 4);
            lblAvailableCopies = new Label() { Text = "", ForeColor = Color.Gray, Dock = DockStyle.Fill };
            fieldsPanel.Controls.Add(lblAvailableCopies, 1, 4);

            // Row 5: Ngày mượn
            fieldsPanel.Controls.Add(CreateLabel("Ngày mượn:"), 0, 5);
            dtpBorrowDate = new DateTimePicker() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11), Value = DateTime.Now };
            fieldsPanel.Controls.Add(dtpBorrowDate, 1, 5);

            // Row 6: Hạn trả (mặc định +7 ngày)
            fieldsPanel.Controls.Add(CreateLabel("Hạn trả:"), 0, 6);
            dtpDueDate = new DateTimePicker() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11), Value = DateTime.Now.AddDays(7) };
            fieldsPanel.Controls.Add(dtpDueDate, 1, 6);

            // Row 7: Nút mượn
            btnBorrow = new Button()
            {
                Text = "XÁC NHẬN MƯỢN",
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Height = 40,
                Dock = DockStyle.Fill
            };
            btnBorrow.Click += BtnBorrow_Click;
            fieldsPanel.Controls.Add(btnBorrow, 1, 7);

            inputPanel.Controls.Add(fieldsPanel);

            // Cột phải: Danh sách sách đang mượn
            Panel rightPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
            Label lblBorrowed = new Label()
            {
                Text = "📚 SÁCH ĐANG MƯỢN",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                Dock = DockStyle.Top,
                Height = 35
            };
            rightPanel.Controls.Add(lblBorrowed);

            dgvBorrowedBooks = new DataGridView()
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
            dgvBorrowedBooks.Columns.Add("Title", "TÊN SÁCH");
            dgvBorrowedBooks.Columns.Add("BorrowDate", "NGÀY MƯỢN");
            dgvBorrowedBooks.Columns.Add("DueDate", "HẠN TRẢ");
            dgvBorrowedBooks.Columns.Add("Status", "TRẠNG THÁI");
            rightPanel.Controls.Add(dgvBorrowedBooks);
            mainLayout.Controls.Add(rightPanel, 1, 1);
        }

        private Label CreateLabel(string text)
        {
            return new Label()
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                AutoSize = false
            };
        }
    }
}