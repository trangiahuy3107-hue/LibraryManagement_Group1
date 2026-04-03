using LibraryManagement_Group1_Project.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class RegisterMember : Form
    {
        public RegisterMember()
        {
            InitializeComponent();
            SetupUI();
            LoadMembers();
            // Gán sự kiện cho các nút
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSearch.Click += BtnSearch_Click;
        }

        private void LoadMembers()
        {
            dgvMembers.Rows.Clear();
            string query = "SELECT memberNumber, name, email, telephone FROM Member ORDER BY memberNumber";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        dgvMembers.Rows.Add(reader["memberNumber"], reader["name"], reader["email"], reader["telephone"]);
                }
            }
        }

        private void LoadBorrowedBooks(int memberNumber)
        {
            dgvBorrowedBooks.Rows.Clear();
            string query = @"
                SELECT b.title, cc.borrowedDate, cc.dueDate
                FROM CirculatedCopy cc
                INNER JOIN Copy c ON cc.copyNumber = c.copyNumber
                INNER JOIN Book b ON c.bookNumber = b.bookNumber
                WHERE cc.memberNumber = @memberNumber AND cc.returnedDate IS NULL";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader["title"].ToString();
                            DateTime due = Convert.ToDateTime(reader["dueDate"]);
                            if (due < DateTime.Now) title += " (QUÁ HẠN)";
                            dgvBorrowedBooks.Rows.Add(title, Convert.ToDateTime(reader["borrowedDate"]).ToString("dd/MM/yyyy"), due.ToString("dd/MM/yyyy"));
                        }
                    }
                }
            }
            if (dgvBorrowedBooks.Rows.Count == 0) dgvBorrowedBooks.Rows.Add("Không có sách đang mượn", "", "");
        }

        private void DgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                int memberNumber = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["Id"].Value);
                LoadBorrowedBooks(memberNumber);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Code thêm độc giả (giữ nguyên như cũ)
            Form addForm = new Form() { Text = "THÊM ĐỘC GIẢ MỚI", Size = new Size(550, 450), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White };
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(30, 30, 30, 20) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            Label lblName = new Label() { Text = "Họ tên:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtName = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblSex = new Label() { Text = "Giới tính:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            ComboBox cboSex = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            cboSex.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboSex.SelectedIndex = 0;
            Label lblAddress = new Label() { Text = "Địa chỉ:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtAddress = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblPhone = new Label() { Text = "Điện thoại:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtPhone = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            Label lblEmail = new Label() { Text = "Email:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtEmail = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 10, 0, 0) };
            Button btnOK = new Button() { Text = "THÊM", Width = 100, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            Button btnCancel = new Button() { Text = "HỦY", Width = 100, Height = 40, BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCancel.Click += (s, ev) => addForm.Close();

            btnOK.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên và địa chỉ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string query = "INSERT INTO Member (name, sex, address, telephone, email) VALUES (@name, @sex, @address, @telephone, @email)";
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@sex", cboSex.SelectedIndex);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@telephone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadMembers();
                addForm.Close();
                MessageBox.Show("Thêm độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOK);
            tlp.Controls.Add(lblName, 0, 0); tlp.Controls.Add(txtName, 1, 0);
            tlp.Controls.Add(lblSex, 0, 1); tlp.Controls.Add(cboSex, 1, 1);
            tlp.Controls.Add(lblAddress, 0, 2); tlp.Controls.Add(txtAddress, 1, 2);
            tlp.Controls.Add(lblPhone, 0, 3); tlp.Controls.Add(txtPhone, 1, 3);
            tlp.Controls.Add(lblEmail, 0, 4); tlp.Controls.Add(txtEmail, 1, 4);
            tlp.Controls.Add(buttonPanel, 1, 5);
            addForm.Controls.Add(tlp);
            addForm.ShowDialog(this);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn độc giả cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int memberNumber = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["Id"].Value);
            string currentName = dgvMembers.SelectedRows[0].Cells["Name"].Value.ToString();
            string currentEmail = dgvMembers.SelectedRows[0].Cells["Email"].Value.ToString();
            string currentPhone = dgvMembers.SelectedRows[0].Cells["Phone"].Value.ToString();

            string address = "";
            bool sex = true;
            string queryInfo = "SELECT address, sex FROM Member WHERE memberNumber = @memberNumber";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(queryInfo, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            address = reader["address"].ToString();
                            sex = Convert.ToBoolean(reader["sex"]);
                        }
                    }
                }
            }

            Form editForm = new Form() { Text = "SỬA THÔNG TIN ĐỘC GIẢ", Size = new Size(550, 450), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White };
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(30, 30, 30, 20) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            Label lblName = new Label() { Text = "Họ tên:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtName = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = currentName };
            Label lblSex = new Label() { Text = "Giới tính:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            ComboBox cboSex = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill };
            cboSex.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboSex.SelectedIndex = sex ? 0 : 1;
            Label lblAddress = new Label() { Text = "Địa chỉ:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtAddress = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = address };
            Label lblPhone = new Label() { Text = "Điện thoại:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtPhone = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = currentPhone };
            Label lblEmail = new Label() { Text = "Email:", Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            TextBox txtEmail = new TextBox() { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Text = currentEmail };

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 10, 0, 0) };
            Button btnSave = new Button() { Text = "LƯU", Width = 100, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            Button btnCancel = new Button() { Text = "HỦY", Width = 100, Height = 40, BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCancel.Click += (s, ev) => editForm.Close();

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên và địa chỉ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE Member SET name = @name, sex = @sex, address = @address, telephone = @telephone, email = @email WHERE memberNumber = @memberNumber";
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@sex", cboSex.SelectedIndex);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@telephone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Cập nhật thông tin độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadMembers();
                            editForm.Close();
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);
            tlp.Controls.Add(lblName, 0, 0); tlp.Controls.Add(txtName, 1, 0);
            tlp.Controls.Add(lblSex, 0, 1); tlp.Controls.Add(cboSex, 1, 1);
            tlp.Controls.Add(lblAddress, 0, 2); tlp.Controls.Add(txtAddress, 1, 2);
            tlp.Controls.Add(lblPhone, 0, 3); tlp.Controls.Add(txtPhone, 1, 3);
            tlp.Controls.Add(lblEmail, 0, 4); tlp.Controls.Add(txtEmail, 1, 4);
            tlp.Controls.Add(buttonPanel, 1, 5);
            editForm.Controls.Add(tlp);
            editForm.ShowDialog(this);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int memberNumber = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["Id"].Value);
            string memberName = dgvMembers.SelectedRows[0].Cells["Name"].Value.ToString();

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM CirculatedCopy WHERE memberNumber = @memberNumber AND returnedDate IS NULL";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    int borrowing = (int)cmd.ExecuteScalar();
                    if (borrowing > 0)
                    {
                        MessageBox.Show($"Độc giả '{memberName}' đang mượn {borrowing} sách chưa trả, không thể xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa độc giả '{memberName}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string delCirc = "DELETE FROM CirculatedCopy WHERE memberNumber = @memberNumber";
                        using (SqlCommand cmd = new SqlCommand(delCirc, conn)) { cmd.Parameters.AddWithValue("@memberNumber", memberNumber); cmd.ExecuteNonQuery(); }
                        string delMember = "DELETE FROM Member WHERE memberNumber = @memberNumber";
                        using (SqlCommand cmd = new SqlCommand(delMember, conn)) { cmd.Parameters.AddWithValue("@memberNumber", memberNumber); cmd.ExecuteNonQuery(); }
                        LoadMembers();
                        dgvBorrowedBooks.Rows.Clear();
                        MessageBox.Show("Xóa độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "Nhập tên độc giả hoặc mã số..." || string.IsNullOrEmpty(keyword))
            {
                LoadMembers();
                return;
            }
            string pattern = "%" + keyword + "%";
            string query = "SELECT memberNumber, name, email, telephone FROM Member WHERE name LIKE @keyword OR CAST(memberNumber AS NVARCHAR) LIKE @keyword ORDER BY memberNumber";
            dgvMembers.Rows.Clear();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@keyword", pattern);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            dgvMembers.Rows.Add(reader["memberNumber"], reader["name"], reader["email"], reader["telephone"]);
                    }
                }
            }
            if (dgvMembers.Rows.Count == 0) MessageBox.Show("Không tìm thấy độc giả!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}