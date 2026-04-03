using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class ReserveGUI : Form
    {
        private DataGridView dgvReservations;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtMemberCode;
        private TextBox txtBookCode;
        private DateTimePicker dtpReservationDate;
        private ComboBox cboStatus;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnSave;
        private bool isPlaceholder = true;

        private void SetupUI()
        {
            this.Text = "⭐ ĐẶT SÁCH";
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
                Text = "⭐ ĐẶT SÁCH",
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

            // Left buttons
            FlowLayoutPanel leftPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnAdd = CreateButton("➕ THÊM ĐẶT SÁCH", Color.FromArgb(0, 122, 204));
            btnEdit = CreateButton("✏️ SỬA ĐẶT SÁCH", Color.FromArgb(255, 193, 7));
            btnDelete = CreateButton("🗑 XÓA ĐẶT SÁCH", Color.FromArgb(220, 53, 69));
            btnRefresh = CreateButton("🔄 LÀM MỚI", Color.FromArgb(40, 167, 69), 120);
            leftPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });
            functionPanel.Controls.Add(leftPanel, 0, 0);

            // Right search
            FlowLayoutPanel rightPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnSearch = CreateButton("🔍 TÌM KIẾM", Color.FromArgb(40, 167, 69), 120);
            txtSearch = CreateSearchBox();
            rightPanel.Controls.Add(btnSearch);
            rightPanel.Controls.Add(txtSearch);
            functionPanel.Controls.Add(rightPanel, 1, 0);

            // Main content: input panel and data grid
            TableLayoutPanel contentPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20, 10, 20, 20)
            };
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            mainLayout.Controls.Add(contentPanel, 0, 2);

            // Input panel
            Panel inputPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.FromArgb(248, 248, 248), BorderStyle = BorderStyle.FixedSingle };
            Label lblFormTitle = new Label()
            {
                Text = "THÔNG TIN ĐẶT SÁCH",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };
            inputPanel.Controls.Add(lblFormTitle);

            int y = 50;
            AddField(inputPanel, "Mã độc giả:", ref y, out txtMemberCode);
            AddField(inputPanel, "Mã sách:", ref y, out txtBookCode);
            AddField(inputPanel, "Ngày đặt:", ref y, out DateTimePicker dtp);
            dtpReservationDate = dtp;
            dtpReservationDate.Value = DateTime.Now;
            AddField(inputPanel, "Trạng thái:", ref y, out ComboBox cbo);
            cboStatus = cbo;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Đang chờ", "Đã hủy" });
            cboStatus.SelectedIndex = 0;

            // Save button
            FlowLayoutPanel btnPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10, 10, 10, 10)
            };
            btnSave = new Button()
            {
                Text = "LƯU",
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPanel.Controls.Add(btnSave);
            inputPanel.Controls.Add(btnPanel);
            contentPanel.Controls.Add(inputPanel, 0, 0);

            // Data grid panel
            Panel rightGridPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
            Label lblReservations = new Label()
            {
                Text = "📋 DANH SÁCH ĐẶT SÁCH",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 128),
                Dock = DockStyle.Top,
                Height = 35
            };
            rightGridPanel.Controls.Add(lblReservations);
            dgvReservations = CreateReservationGrid();
            rightGridPanel.Controls.Add(dgvReservations);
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

        private void AddField(Panel parent, string labelText, ref int y, out TextBox textBox)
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
                ImeMode = ImeMode.On
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(textBox);
            y += 50;
        }

        private void AddField(Panel parent, string labelText, ref int y, out DateTimePicker dtp)
        {
            Label lbl = new Label()
            {
                Text = labelText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            dtp = new DateTimePicker()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, y - 3),
                Width = 200,
                Format = DateTimePickerFormat.Short
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(dtp);
            y += 50;
        }

        private void AddField(Panel parent, string labelText, ref int y, out ComboBox comboBox)
        {
            Label lbl = new Label()
            {
                Text = labelText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            comboBox = new ComboBox()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, y - 3),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(comboBox);
            y += 50;
        }

        private DataGridView CreateReservationGrid()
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
            dgv.Columns.Add("ReservationID", "ID");
            dgv.Columns.Add("MemberName", "Độc giả");
            dgv.Columns.Add("MemberNumber", "Mã ĐG");
            dgv.Columns.Add("BookTitle", "Sách");
            dgv.Columns.Add("BookNumber", "Mã sách");
            dgv.Columns.Add("ReservationDate", "Ngày đặt");
            dgv.Columns.Add("Status", "Trạng thái");

            dgv.Columns["ReservationID"].Width = 50;
            dgv.Columns["MemberName"].Width = 180;
            dgv.Columns["BookTitle"].Width = 200;
            dgv.Columns["ReservationDate"].Width = 100;
            dgv.Columns["Status"].Width = 80;

            dgv.Columns["MemberNumber"].Visible = false;
            dgv.Columns["BookNumber"].Visible = false;

            return dgv;
        }
    }
}