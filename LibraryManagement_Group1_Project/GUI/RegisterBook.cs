using LibraryManagement_Group1_Project.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class RegisterBook : Form
    {
        public RegisterBook()
        {
            InitializeComponent();
            SetupUI();
            LoadBooks();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSearch.Click += BtnSearch_Click;
        }

        private void LoadBooks()
        {
            dgvBooks.Rows.Clear();
            string query = @"
                SELECT 
                    b.bookNumber, b.title, b.authors, b.publisher,
                    ISNULL((SELECT TOP 1 price FROM Copy WHERE bookNumber = b.bookNumber ORDER BY copyNumber), 0) AS Price,
                    ISNULL((SELECT TOP 1 
                            CASE type WHEN 0 THEN N'Thường' WHEN 1 THEN N'Tham khảo' ELSE N'Không xác định' END
                            FROM Copy WHERE bookNumber = b.bookNumber ORDER BY copyNumber), N'Không có') AS TypeName,
                    COUNT(c.copyNumber) AS TotalCopies,
                    SUM(CASE WHEN c.Status = 1 THEN 1 ELSE 0 END) AS AvailableCopies
                FROM Book b
                LEFT JOIN Copy c ON b.bookNumber = c.bookNumber
                GROUP BY b.bookNumber, b.title, b.authors, b.publisher
                ORDER BY b.bookNumber";

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvBooks.Rows.Add(
                                reader["bookNumber"],
                                reader["title"],
                                reader["authors"],
                                reader["publisher"],
                                reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]).ToString("N0") : "0",
                                reader["TypeName"],
                                reader["TotalCopies"],
                                reader["AvailableCopies"]
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Form addForm = new Form() { Text = "THÊM SÁCH MỚI", Size = new Size(600, 520), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White };
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, Padding = new Padding(30, 30, 30, 20) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 7; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            Label lblTitle = new Label() { Text = "Tên sách:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtTitle = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, ImeMode = ImeMode.On };
            Label lblAuthors = new Label() { Text = "Tác giả:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtAuthors = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, ImeMode = ImeMode.On };
            Label lblPublisher = new Label() { Text = "Nhà xuất bản:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtPublisher = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, ImeMode = ImeMode.On };
            Label lblCopies = new Label() { Text = "Số lượng bản:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            NumericUpDown nudCopies = new NumericUpDown() { Minimum = 1, Maximum = 100, Value = 1, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblPrice = new Label() { Text = "Đơn giá (VNĐ):", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            NumericUpDown nudPrice = new NumericUpDown() { Minimum = 1000, Maximum = 10000000, Value = 50000, Increment = 1000, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblType = new Label() { Text = "Loại sách:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            ComboBox cboType = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            cboType.Items.AddRange(new object[] { "Thường (0)", "Tham khảo (1)" });
            cboType.SelectedIndex = 1;

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 10, 0, 0) };
            Button btnOK = new Button() { Text = "THÊM", Width = 100, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            Button btnCancel = new Button() { Text = "HỦY", Width = 100, Height = 40, BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCancel.Click += (s, ev) => addForm.Close();

            btnOK.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthors.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sách và tác giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();
                    try
                    {
                        string insertBook = "INSERT INTO Book (title, authors, publisher) VALUES (@title, @authors, @publisher); SELECT SCOPE_IDENTITY();";
                        int bookNumber;
                        using (SqlCommand cmd = new SqlCommand(insertBook, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@authors", txtAuthors.Text.Trim());
                            cmd.Parameters.AddWithValue("@publisher", txtPublisher.Text.Trim());
                            bookNumber = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        int type = cboType.SelectedIndex;
                        decimal price = nudPrice.Value;
                        int copies = (int)nudCopies.Value;
                        string insertCopy = "INSERT INTO Copy (bookNumber, sequenceNumber, type, price, Status) VALUES (@bookNumber, @seq, @type, @price, 1)";
                        for (int i = 1; i <= copies; i++)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertCopy, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                                cmd.Parameters.AddWithValue("@seq", i);
                                cmd.Parameters.AddWithValue("@type", type);
                                cmd.Parameters.AddWithValue("@price", price);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        trans.Commit();
                        MessageBox.Show($"Thêm sách thành công! Đã thêm {copies} bản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBooks();
                        addForm.Close();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOK);
            tlp.Controls.Add(lblTitle, 0, 0); tlp.Controls.Add(txtTitle, 1, 0);
            tlp.Controls.Add(lblAuthors, 0, 1); tlp.Controls.Add(txtAuthors, 1, 1);
            tlp.Controls.Add(lblPublisher, 0, 2); tlp.Controls.Add(txtPublisher, 1, 2);
            tlp.Controls.Add(lblCopies, 0, 3); tlp.Controls.Add(nudCopies, 1, 3);
            tlp.Controls.Add(lblPrice, 0, 4); tlp.Controls.Add(nudPrice, 1, 4);
            tlp.Controls.Add(lblType, 0, 5); tlp.Controls.Add(cboType, 1, 5);
            tlp.Controls.Add(buttonPanel, 1, 6);
            addForm.Controls.Add(tlp);
            addForm.ShowDialog(this);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookNumber = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookNumber"].Value);
            string currentTitle = dgvBooks.SelectedRows[0].Cells["Title"].Value.ToString();
            string currentAuthors = dgvBooks.SelectedRows[0].Cells["Authors"].Value.ToString();
            string currentPublisher = dgvBooks.SelectedRows[0].Cells["Publisher"].Value.ToString();
            string currentPriceStr = dgvBooks.SelectedRows[0].Cells["Price"].Value.ToString().Replace(",", "");
            decimal currentPrice = decimal.Parse(currentPriceStr);
            string currentTypeName = dgvBooks.SelectedRows[0].Cells["Type"].Value.ToString();
            int currentType = currentTypeName == "Tham khảo" ? 1 : 0;
            int currentTotalCopies = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["TotalCopies"].Value);
            int originalTotalCopies = currentTotalCopies; // lưu lại để so sánh

            if (currentPrice < 1000) currentPrice = 1000;
            if (currentTotalCopies < 1) currentTotalCopies = 1; // để tránh lỗi NumericUpDown

            Form editForm = new Form() { Text = "SỬA THÔNG TIN SÁCH", Size = new Size(650, 620), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White };
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 8, Padding = new Padding(30, 30, 30, 20) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 8; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            Label lblTitle = new Label() { Text = "Tên sách:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtTitle = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = currentTitle, ImeMode = ImeMode.On };
            Label lblAuthors = new Label() { Text = "Tác giả:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtAuthors = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = currentAuthors, ImeMode = ImeMode.On };
            Label lblPublisher = new Label() { Text = "Nhà xuất bản:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtPublisher = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = currentPublisher, ImeMode = ImeMode.On };
            Label lblPrice = new Label() { Text = "Đơn giá (VNĐ):", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            NumericUpDown nudPrice = new NumericUpDown() { Minimum = 1000, Maximum = 10000000, Value = currentPrice, Increment = 1000, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblType = new Label() { Text = "Loại sách:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            ComboBox cboType = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            cboType.Items.AddRange(new object[] { "Thường (0)", "Tham khảo (1)" });
            cboType.SelectedIndex = currentType;
            Label lblCopies = new Label() { Text = "Số lượng bản sao:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            NumericUpDown nudCopies = new NumericUpDown() { Minimum = 1, Maximum = 200, Value = currentTotalCopies, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblWarning = new Label()
            {
                Text = originalTotalCopies == 0 ? "Sách chưa có bản sao. Bạn có thể thêm bản sao bằng cách tăng số lượng." :
                       "Lưu ý: Khi giảm số lượng, các bản sao không được mượn sẽ bị xóa.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = originalTotalCopies == 0 ? Color.Blue : Color.Red,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 10, 0, 0) };
            Button btnSave = new Button() { Text = "LƯU", Width = 100, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            Button btnCancel = new Button() { Text = "HỦY", Width = 100, Height = 40, BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCancel.Click += (s, ev) => editForm.Close();

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthors.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sách và tác giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int newTotalCopies = (int)nudCopies.Value;
                int oldTotalCopies = originalTotalCopies; // Số lượng thực tế trước khi sửa (có thể = 0)
                decimal newPrice = nudPrice.Value;
                int newType = cboType.SelectedIndex;

                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();
                    try
                    {
                        // 1. Cập nhật thông tin sách
                        string updateBook = "UPDATE Book SET title = @title, authors = @authors, publisher = @publisher WHERE bookNumber = @bookNumber";
                        using (SqlCommand cmd = new SqlCommand(updateBook, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@authors", txtAuthors.Text.Trim());
                            cmd.Parameters.AddWithValue("@publisher", txtPublisher.Text.Trim());
                            cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Cập nhật giá và loại cho tất cả bản sao hiện có
                        string updateCopies = "UPDATE Copy SET price = @price, type = @type WHERE bookNumber = @bookNumber";
                        using (SqlCommand cmd = new SqlCommand(updateCopies, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@price", newPrice);
                            cmd.Parameters.AddWithValue("@type", newType);
                            cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Xử lý thay đổi số lượng bản sao
                        if (newTotalCopies > oldTotalCopies)
                        {
                            // Thêm bản sao mới
                            string insertCopy = "INSERT INTO Copy (bookNumber, sequenceNumber, type, price, Status) VALUES (@bookNumber, @seq, @type, @price, 1)";
                            for (int i = oldTotalCopies + 1; i <= newTotalCopies; i++)
                            {
                                using (SqlCommand cmd = new SqlCommand(insertCopy, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                                    cmd.Parameters.AddWithValue("@seq", i);
                                    cmd.Parameters.AddWithValue("@type", newType);
                                    cmd.Parameters.AddWithValue("@price", newPrice);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        else if (newTotalCopies < oldTotalCopies)
                        {
                            // Xóa bản sao thừa (từ cuối lên)
                            string getCopiesToDelete = "SELECT copyNumber FROM Copy WHERE bookNumber = @bookNumber AND sequenceNumber > @maxSeq";
                            List<int> copyNumbersToDelete = new List<int>();
                            using (SqlCommand cmd = new SqlCommand(getCopiesToDelete, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                                cmd.Parameters.AddWithValue("@maxSeq", newTotalCopies);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                        copyNumbersToDelete.Add(reader.GetInt32(0));
                                }
                            }

                            // Kiểm tra có bản đang mượn không
                            bool anyBorrowed = false;
                            foreach (int copyNum in copyNumbersToDelete)
                            {
                                string checkBorrow = "SELECT COUNT(*) FROM CirculatedCopy WHERE copyNumber = @copyNum AND returnedDate IS NULL";
                                using (SqlCommand cmd = new SqlCommand(checkBorrow, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@copyNum", copyNum);
                                    int borrowed = (int)cmd.ExecuteScalar();
                                    if (borrowed > 0)
                                    {
                                        anyBorrowed = true;
                                        break;
                                    }
                                }
                            }

                            if (anyBorrowed)
                            {
                                MessageBox.Show("Không thể giảm số lượng vì có bản sao đang được mượn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                trans.Rollback();
                                return;
                            }

                            // Xóa các bản sao
                            foreach (int copyNum in copyNumbersToDelete)
                            {
                                string delCirc = "DELETE FROM CirculatedCopy WHERE copyNumber = @copyNum";
                                using (SqlCommand cmd = new SqlCommand(delCirc, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@copyNum", copyNum);
                                    cmd.ExecuteNonQuery();
                                }
                                string delCopy = "DELETE FROM Copy WHERE copyNumber = @copyNum";
                                using (SqlCommand cmd = new SqlCommand(delCopy, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@copyNum", copyNum);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        trans.Commit();
                        MessageBox.Show("Cập nhật thông tin sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBooks();
                        editForm.Close();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);
            tlp.Controls.Add(lblTitle, 0, 0); tlp.Controls.Add(txtTitle, 1, 0);
            tlp.Controls.Add(lblAuthors, 0, 1); tlp.Controls.Add(txtAuthors, 1, 1);
            tlp.Controls.Add(lblPublisher, 0, 2); tlp.Controls.Add(txtPublisher, 1, 2);
            tlp.Controls.Add(lblPrice, 0, 3); tlp.Controls.Add(nudPrice, 1, 3);
            tlp.Controls.Add(lblType, 0, 4); tlp.Controls.Add(cboType, 1, 4);
            tlp.Controls.Add(lblCopies, 0, 5); tlp.Controls.Add(nudCopies, 1, 5);
            tlp.Controls.Add(lblWarning, 0, 6); tlp.SetColumnSpan(lblWarning, 2);
            tlp.Controls.Add(buttonPanel, 1, 7);
            editForm.Controls.Add(tlp);
            editForm.ShowDialog(this);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookNumber = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookNumber"].Value);
            string bookTitle = dgvBooks.SelectedRows[0].Cells["Title"].Value.ToString();

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string checkQuery = @"
                    SELECT COUNT(*) FROM Copy c
                    INNER JOIN CirculatedCopy cc ON c.copyNumber = cc.copyNumber
                    WHERE c.bookNumber = @bookNumber AND cc.returnedDate IS NULL";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                    int borrowing = (int)cmd.ExecuteScalar();
                    if (borrowing > 0)
                    {
                        MessageBox.Show($"Sách '{bookTitle}' đang có {borrowing} bản được mượn, không thể xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa sách '{bookTitle}' và tất cả bản sao?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string delCirc = "DELETE FROM CirculatedCopy WHERE copyNumber IN (SELECT copyNumber FROM Copy WHERE bookNumber = @bookNumber)";
                        using (SqlCommand cmd = new SqlCommand(delCirc, conn)) { cmd.Parameters.AddWithValue("@bookNumber", bookNumber); cmd.ExecuteNonQuery(); }
                        string delCopy = "DELETE FROM Copy WHERE bookNumber = @bookNumber";
                        using (SqlCommand cmd = new SqlCommand(delCopy, conn)) { cmd.Parameters.AddWithValue("@bookNumber", bookNumber); cmd.ExecuteNonQuery(); }
                        string delBook = "DELETE FROM Book WHERE bookNumber = @bookNumber";
                        using (SqlCommand cmd = new SqlCommand(delBook, conn)) { cmd.Parameters.AddWithValue("@bookNumber", bookNumber); cmd.ExecuteNonQuery(); }
                        LoadBooks();
                        MessageBox.Show("Xóa sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "Nhập tên sách hoặc tác giả..." || string.IsNullOrEmpty(keyword))
            {
                LoadBooks();
                return;
            }

            string pattern = "%" + keyword + "%";
            string query = @"
                SELECT 
                    b.bookNumber, b.title, b.authors, b.publisher,
                    ISNULL((SELECT TOP 1 price FROM Copy WHERE bookNumber = b.bookNumber ORDER BY copyNumber), 0) AS Price,
                    ISNULL((SELECT TOP 1 
                            CASE type WHEN 0 THEN N'Thường' WHEN 1 THEN N'Tham khảo' ELSE N'Không xác định' END
                            FROM Copy WHERE bookNumber = b.bookNumber ORDER BY copyNumber), N'Không có') AS TypeName,
                    COUNT(c.copyNumber) AS TotalCopies,
                    SUM(CASE WHEN c.Status = 1 THEN 1 ELSE 0 END) AS AvailableCopies
                FROM Book b
                LEFT JOIN Copy c ON b.bookNumber = c.bookNumber
                WHERE b.title LIKE @keyword OR b.authors LIKE @keyword
                GROUP BY b.bookNumber, b.title, b.authors, b.publisher
                ORDER BY b.bookNumber";

            dgvBooks.Rows.Clear();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", pattern);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dgvBooks.Rows.Add(
                                    reader["bookNumber"],
                                    reader["title"],
                                    reader["authors"],
                                    reader["publisher"],
                                    reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]).ToString("N0") : "0",
                                    reader["TypeName"],
                                    reader["TotalCopies"],
                                    reader["AvailableCopies"]
                                );
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (dgvBooks.Rows.Count == 0) MessageBox.Show("Không tìm thấy sách!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}