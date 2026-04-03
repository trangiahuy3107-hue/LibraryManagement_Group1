using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement_Group1_Project.DAL;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class ReturnGUI : Form
    {
        public ReturnGUI()
        {
            InitializeComponent();
            SetupUI();
            LoadBorrowedBooks();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnReturn.Click += BtnReturn_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnSearch.Click += BtnSearch_Click;
            dgvBorrowedBooks.SelectionChanged += DgvBorrowedBooks_SelectionChanged;
        }

        private void LoadBorrowedBooks()
        {
            string query = @"
                SELECT cc.circulatedCopyId,
                       m.name AS MemberName,
                       b.title AS BookTitle,
                       cc.borrowedDate,
                       cc.dueDate,
                       CASE 
                           WHEN cc.returnedDate IS NOT NULL THEN N'Đã trả'
                           WHEN cc.dueDate < GETDATE() THEN N'Quá hạn'
                           ELSE N'Đang mượn'
                       END AS Status
                FROM CirculatedCopy cc
                INNER JOIN Copy c ON cc.copyNumber = c.copyNumber
                INNER JOIN Book b ON c.bookNumber = b.bookNumber
                INNER JOIN Member m ON cc.memberNumber = m.memberNumber
                WHERE cc.returnedDate IS NULL
                ORDER BY cc.dueDate ASC";

            dgvBorrowedBooks.Rows.Clear();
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
                            string status = reader["Status"].ToString();
                            int rowIndex = dgvBorrowedBooks.Rows.Add();
                            DataGridViewRow row = dgvBorrowedBooks.Rows[rowIndex];
                            row.Cells["CirculatedCopyId"].Value = reader["circulatedCopyId"];
                            row.Cells["MemberName"].Value = reader["MemberName"];
                            row.Cells["BookTitle"].Value = reader["BookTitle"];
                            row.Cells["BorrowDate"].Value = Convert.ToDateTime(reader["borrowedDate"]).ToString("dd/MM/yyyy");
                            row.Cells["DueDate"].Value = Convert.ToDateTime(reader["dueDate"]).ToString("dd/MM/yyyy");
                            row.Cells["Status"].Value = status;

                            if (status == "Quá hạn")
                                row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadBorrowedBooksByKeyword(string keyword)
        {
            string pattern = "%" + keyword + "%";
            string query = @"
                SELECT cc.circulatedCopyId,
                       m.name AS MemberName,
                       b.title AS BookTitle,
                       cc.borrowedDate,
                       cc.dueDate,
                       CASE 
                           WHEN cc.returnedDate IS NOT NULL THEN N'Đã trả'
                           WHEN cc.dueDate < GETDATE() THEN N'Quá hạn'
                           ELSE N'Đang mượn'
                       END AS Status
                FROM CirculatedCopy cc
                INNER JOIN Copy c ON cc.copyNumber = c.copyNumber
                INNER JOIN Book b ON c.bookNumber = b.bookNumber
                INNER JOIN Member m ON cc.memberNumber = m.memberNumber
                WHERE cc.returnedDate IS NULL 
                  AND (m.name LIKE @keyword OR b.title LIKE @keyword)
                ORDER BY cc.dueDate ASC";

            dgvBorrowedBooks.Rows.Clear();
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
                                string status = reader["Status"].ToString();
                                int rowIndex = dgvBorrowedBooks.Rows.Add();
                                DataGridViewRow row = dgvBorrowedBooks.Rows[rowIndex];
                                row.Cells["CirculatedCopyId"].Value = reader["circulatedCopyId"];
                                row.Cells["MemberName"].Value = reader["MemberName"];
                                row.Cells["BookTitle"].Value = reader["BookTitle"];
                                row.Cells["BorrowDate"].Value = Convert.ToDateTime(reader["borrowedDate"]).ToString("dd/MM/yyyy");
                                row.Cells["DueDate"].Value = Convert.ToDateTime(reader["dueDate"]).ToString("dd/MM/yyyy");
                                row.Cells["Status"].Value = status;

                                if (status == "Quá hạn")
                                    row.DefaultCellStyle.BackColor = Color.LightCoral;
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

        private void ClearReturnInfo()
        {
            txtBorrowId.Text = "";
            txtMemberName.Text = "";
            txtBookTitle.Text = "";
            txtBorrowDate.Text = "";
            txtDueDate.Text = "";
            txtFine.Text = "";
        }

        private void DgvBorrowedBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBorrowedBooks.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBorrowedBooks.SelectedRows[0];
                // Safe null checks
                txtBorrowId.Text = row.Cells["CirculatedCopyId"].Value?.ToString() ?? "";
                txtMemberName.Text = row.Cells["MemberName"].Value?.ToString() ?? "";
                txtBookTitle.Text = row.Cells["BookTitle"].Value?.ToString() ?? "";
                txtBorrowDate.Text = row.Cells["BorrowDate"].Value?.ToString() ?? "";
                txtDueDate.Text = row.Cells["DueDate"].Value?.ToString() ?? "";

                // Calculate fine if overdue
                try
                {
                    if (!string.IsNullOrWhiteSpace(txtDueDate.Text))
                    {
                        DateTime dueDate = DateTime.ParseExact(txtDueDate.Text, "dd/MM/yyyy", null);
                        if (dueDate < DateTime.Now)
                        {
                            int daysOverdue = (DateTime.Now - dueDate).Days;
                            decimal fine = daysOverdue * 5000; // 5000 VND per day
                            txtFine.Text = fine.ToString("N0");
                        }
                        else
                        {
                            txtFine.Text = "0";
                        }
                    }
                    else
                    {
                        txtFine.Text = "0";
                    }
                }
                catch
                {
                    txtFine.Text = "0";
                }
            }
            else
            {
                ClearReturnInfo();
            }
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBorrowId.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int circulatedCopyId;
            if (!int.TryParse(txtBorrowId.Text, out circulatedCopyId))
            {
                MessageBox.Show("Mã mượn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string bookTitle = txtBookTitle.Text;
            string memberName = txtMemberName.Text;
            decimal fine = 0;
            if (!string.IsNullOrWhiteSpace(txtFine.Text) && txtFine.Text != "0")
            {
                try
                {
                    fine = decimal.Parse(txtFine.Text.Replace(",", ""));
                }
                catch { fine = 0; }
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc muốn trả sách '{bookTitle}' cho độc giả '{memberName}'?\nTiền phạt: {fine:N0} VNĐ",
                "Xác nhận trả", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string updateQuery = @"
                            UPDATE CirculatedCopy
                            SET returnedDate = @returnDate, fineAmount = @fine
                            WHERE circulatedCopyId = @id";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@returnDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@fine", fine);
                            cmd.Parameters.AddWithValue("@id", circulatedCopyId);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Trả sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadBorrowedBooks();
                                ClearReturnInfo();
                            }
                            else
                            {
                                MessageBox.Show("Trả sách thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtSearch.Text = "Nhập tên độc giả hoặc tên sách...";
            isPlaceholder = true;
            LoadBorrowedBooks();
            ClearReturnInfo();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "Nhập tên độc giả hoặc tên sách..." || string.IsNullOrEmpty(keyword))
            {
                LoadBorrowedBooks();
            }
            else
            {
                LoadBorrowedBooksByKeyword(keyword);
            }
        }
    }
}