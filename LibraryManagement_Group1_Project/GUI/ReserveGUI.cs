using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryManagement_Group1_Project.DAL;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class ReserveGUI : Form
    {
        public ReserveGUI()
        {
            InitializeComponent();
            SetupUI();
            LoadReservations();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnSearch.Click += BtnSearch_Click;
            btnSave.Click += BtnSave_Click;
            dgvReservations.SelectionChanged += DgvReservations_SelectionChanged;
        }

        private void LoadReservations()
        {
            string query = @"
                SELECT r.reservationID, m.name AS MemberName, m.memberNumber,
                       b.title AS BookTitle, b.bookNumber,
                       r.date AS ReservationDate,
                       CASE r.status WHEN 1 THEN N'Đang chờ' ELSE N'Đã hủy' END AS Status
                FROM Reservation r
                INNER JOIN Member m ON r.memberNumber = m.memberNumber
                INNER JOIN Book b ON r.bookNumber = b.bookNumber
                ORDER BY r.date DESC";

            dgvReservations.Rows.Clear();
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
                            dgvReservations.Rows.Add(
                                reader["reservationID"],
                                reader["MemberName"],
                                reader["memberNumber"],
                                reader["BookTitle"],
                                reader["bookNumber"],
                                Convert.ToDateTime(reader["ReservationDate"]).ToString("dd/MM/yyyy"),
                                reader["Status"]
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

        private void LoadReservationsByKeyword(string keyword)
        {
            string pattern = "%" + keyword + "%";
            string query = @"
                SELECT r.reservationID, m.name AS MemberName, m.memberNumber,
                       b.title AS BookTitle, b.bookNumber,
                       r.date AS ReservationDate,
                       CASE r.status WHEN 1 THEN N'Đang chờ' ELSE N'Đã hủy' END AS Status
                FROM Reservation r
                INNER JOIN Member m ON r.memberNumber = m.memberNumber
                INNER JOIN Book b ON r.bookNumber = b.bookNumber
                WHERE m.name LIKE @keyword OR b.title LIKE @keyword
                ORDER BY r.date DESC";

            dgvReservations.Rows.Clear();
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
                                dgvReservations.Rows.Add(
                                    reader["reservationID"],
                                    reader["MemberName"],
                                    reader["memberNumber"],
                                    reader["BookTitle"],
                                    reader["bookNumber"],
                                    Convert.ToDateTime(reader["ReservationDate"]).ToString("dd/MM/yyyy"),
                                    reader["Status"]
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
        }

        private void ClearInput()
        {
            txtMemberCode.Text = "";
            txtBookCode.Text = "";
            dtpReservationDate.Value = DateTime.Now;
            cboStatus.SelectedIndex = 0;
            dgvReservations.ClearSelection();
        }

        private void DgvReservations_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReservations.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvReservations.SelectedRows[0];
                txtMemberCode.Text = row.Cells["MemberNumber"].Value?.ToString() ?? "";
                txtBookCode.Text = row.Cells["BookNumber"].Value?.ToString() ?? "";
                if (DateTime.TryParseExact(row.Cells["ReservationDate"].Value?.ToString(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dt))
                    dtpReservationDate.Value = dt;
                string statusText = row.Cells["Status"].Value?.ToString() ?? "";
                cboStatus.SelectedIndex = statusText == "Đang chờ" ? 0 : 1;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClearInput();
            txtMemberCode.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvReservations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đặt sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvReservations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đặt sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int reservationID = Convert.ToInt32(dgvReservations.SelectedRows[0].Cells["ReservationID"].Value);
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa đặt sách này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM Reservation WHERE reservationID = @id";
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", reservationID);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadReservations();
                                ClearInput();
                            }
                            else
                            {
                                MessageBox.Show("Xóa thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadReservations();
            ClearInput();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "Nhập tên độc giả hoặc tên sách..." || string.IsNullOrEmpty(keyword))
            {
                LoadReservations();
            }
            else
            {
                LoadReservationsByKeyword(keyword);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMemberCode.Text) || string.IsNullOrWhiteSpace(txtBookCode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã độc giả và mã sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMemberCode.Text, out int memberNumber))
            {
                MessageBox.Show("Mã độc giả phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtBookCode.Text, out int bookNumber))
            {
                MessageBox.Show("Mã sách phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime reservationDate = dtpReservationDate.Value;
            int status = cboStatus.SelectedIndex == 0 ? 1 : 0; // 1 = Đang chờ, 0 = Đã hủy
            DateTime expiryDate = reservationDate.AddDays(7); // ExpiryDate = ngày đặt + 7 ngày

            // Kiểm tra tồn tại độc giả và sách
            bool memberExists = false, bookExists = false;
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    string checkMember = "SELECT COUNT(*) FROM Member WHERE memberNumber = @member";
                    using (SqlCommand cmd = new SqlCommand(checkMember, conn))
                    {
                        cmd.Parameters.AddWithValue("@member", memberNumber);
                        memberExists = (int)cmd.ExecuteScalar() > 0;
                    }
                    string checkBook = "SELECT COUNT(*) FROM Book WHERE bookNumber = @book";
                    using (SqlCommand cmd = new SqlCommand(checkBook, conn))
                    {
                        cmd.Parameters.AddWithValue("@book", bookNumber);
                        bookExists = (int)cmd.ExecuteScalar() > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kiểm tra dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (!memberExists)
            {
                MessageBox.Show("Mã độc giả không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!bookExists)
            {
                MessageBox.Show("Mã sách không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int? editingId = null;
            if (dgvReservations.SelectedRows.Count > 0)
            {
                editingId = Convert.ToInt32(dgvReservations.SelectedRows[0].Cells["ReservationID"].Value);
            }

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    if (editingId.HasValue) // Cập nhật
                    {
                        string updateQuery = @"
                            UPDATE Reservation
                            SET memberNumber = @member,
                                bookNumber = @book,
                                date = @date,
                                status = @status,
                                ExpiryDate = @expiryDate
                            WHERE reservationID = @id";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@member", memberNumber);
                            cmd.Parameters.AddWithValue("@book", bookNumber);
                            cmd.Parameters.AddWithValue("@date", reservationDate);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@expiryDate", expiryDate);
                            cmd.Parameters.AddWithValue("@id", editingId.Value);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadReservations();
                                ClearInput();
                            }
                            else
                            {
                                MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else // Thêm mới
                    {
                        string insertQuery = @"
                            INSERT INTO Reservation (memberNumber, bookNumber, date, status, ExpiryDate)
                            VALUES (@member, @book, @date, @status, @expiryDate)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@member", memberNumber);
                            cmd.Parameters.AddWithValue("@book", bookNumber);
                            cmd.Parameters.AddWithValue("@date", reservationDate);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@expiryDate", expiryDate);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Thêm đặt sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadReservations();
                                ClearInput();
                            }
                            else
                            {
                                MessageBox.Show("Thêm thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}