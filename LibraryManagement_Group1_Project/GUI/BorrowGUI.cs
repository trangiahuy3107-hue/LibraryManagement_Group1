using LibraryManagement_Group1_Project.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class BorrowGUI : Form
    {
        public BorrowGUI()
        {
            InitializeComponent();
            SetupUI();
            // Các sự kiện đã được gán trong UI
        }

        // Kiểm tra và hiển thị thông tin độc giả khi nhập mã
        private void TxtMemberCode_TextChanged(object sender, EventArgs e)
        {
            string memberCode = txtMemberCode.Text.Trim();
            if (string.IsNullOrEmpty(memberCode))
            {
                lblMemberName.Text = "";
                LoadBorrowedBooks(0);
                return;
            }
            int memberNumber;
            if (!int.TryParse(memberCode, out memberNumber))
            {
                lblMemberName.Text = "Mã không hợp lệ";
                LoadBorrowedBooks(0);
                return;
            }

            string query = "SELECT name FROM Member WHERE memberNumber = @memberNumber";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        lblMemberName.Text = result.ToString();
                        LoadBorrowedBooks(memberNumber);
                    }
                    else
                    {
                        lblMemberName.Text = "Không tìm thấy";
                        LoadBorrowedBooks(0);
                    }
                }
            }
        }

        // Kiểm tra và hiển thị thông tin sách khi nhập mã
        private void TxtBookCode_TextChanged(object sender, EventArgs e)
        {
            string bookCode = txtBookCode.Text.Trim();
            if (string.IsNullOrEmpty(bookCode))
            {
                lblBookTitle.Text = "";
                lblAvailableCopies.Text = "";
                return;
            }
            int bookNumber;
            if (!int.TryParse(bookCode, out bookNumber))
            {
                lblBookTitle.Text = "Mã không hợp lệ";
                lblAvailableCopies.Text = "";
                return;
            }

            string query = @"
                SELECT title, 
                       (SELECT COUNT(*) FROM Copy WHERE bookNumber = @bookNumber AND Status = 1) AS Available
                FROM Book
                WHERE bookNumber = @bookNumber";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblBookTitle.Text = reader["title"].ToString();
                            int available = Convert.ToInt32(reader["Available"]);
                            lblAvailableCopies.Text = available.ToString();
                            lblAvailableCopies.ForeColor = available > 0 ? Color.Green : Color.Red;
                        }
                        else
                        {
                            lblBookTitle.Text = "Không tìm thấy";
                            lblAvailableCopies.Text = "";
                        }
                    }
                }
            }
        }

        // Load danh sách sách đang mượn của độc giả
        private void LoadBorrowedBooks(int memberNumber)
        {
            dgvBorrowedBooks.Rows.Clear();
            if (memberNumber == 0) return;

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
                            string status = due < DateTime.Now ? "QUÁ HẠN" : "ĐANG MƯỢN";
                            dgvBorrowedBooks.Rows.Add(
                                title,
                                Convert.ToDateTime(reader["borrowedDate"]).ToString("dd/MM/yyyy"),
                                due.ToString("dd/MM/yyyy"),
                                status
                            );
                        }
                    }
                }
            }
            if (dgvBorrowedBooks.Rows.Count == 0)
                dgvBorrowedBooks.Rows.Add("Không có sách đang mượn", "", "", "");
        }

        // Xử lý mượn sách
        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtMemberCode.Text) || string.IsNullOrWhiteSpace(txtBookCode.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã độc giả và mã sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberNumber, bookNumber;
            if (!int.TryParse(txtMemberCode.Text, out memberNumber))
            {
                MessageBox.Show("Mã độc giả không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtBookCode.Text, out bookNumber))
            {
                MessageBox.Show("Mã sách không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra độc giả tồn tại
            bool memberExists = false;
            string checkMember = "SELECT COUNT(*) FROM Member WHERE memberNumber = @memberNumber";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(checkMember, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    memberExists = (int)cmd.ExecuteScalar() > 0;
                }
                if (!memberExists)
                {
                    MessageBox.Show("Độc giả không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Tìm bản sao có sẵn của sách
                string findCopy = @"
                    SELECT TOP 1 copyNumber FROM Copy 
                    WHERE bookNumber = @bookNumber AND Status = 1
                    ORDER BY copyNumber";
                int copyNumber = -1;
                using (SqlCommand cmd = new SqlCommand(findCopy, conn))
                {
                    cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        copyNumber = Convert.ToInt32(result);
                }
                if (copyNumber == -1)
                {
                    MessageBox.Show("Sách này hiện không còn bản nào để mượn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra độc giả có đang mượn sách này chưa trả?
                string checkAlreadyBorrowed = @"
                    SELECT COUNT(*) FROM CirculatedCopy cc
                    INNER JOIN Copy c ON cc.copyNumber = c.copyNumber
                    WHERE cc.memberNumber = @memberNumber AND c.bookNumber = @bookNumber AND cc.returnedDate IS NULL";
                using (SqlCommand cmd = new SqlCommand(checkAlreadyBorrowed, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    cmd.Parameters.AddWithValue("@bookNumber", bookNumber);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Độc giả đã mượn cuốn sách này và chưa trả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Kiểm tra hạn mức mượn (tùy theo quy định, ví dụ tối đa 5 cuốn)
                string checkLimit = "SELECT COUNT(*) FROM CirculatedCopy WHERE memberNumber = @memberNumber AND returnedDate IS NULL";
                int currentBorrowed = 0;
                using (SqlCommand cmd = new SqlCommand(checkLimit, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                    currentBorrowed = (int)cmd.ExecuteScalar();
                }
                const int MAX_BORROW = 5;
                if (currentBorrowed >= MAX_BORROW)
                {
                    MessageBox.Show($"Độc giả đã mượn tối đa {MAX_BORROW} cuốn, không thể mượn thêm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Thực hiện mượn
                DateTime borrowDate = dtpBorrowDate.Value;
                DateTime dueDate = dtpDueDate.Value;
                if (dueDate <= borrowDate)
                {
                    MessageBox.Show("Hạn trả phải sau ngày mượn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Dùng transaction để đảm bảo toàn vẹn
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Thêm bản ghi mượn
                    string insertBorrow = @"
                        INSERT INTO CirculatedCopy (copyNumber, memberNumber, borrowedDate, dueDate, returnedDate, fineAmount, numberRenew)
                        VALUES (@copyNumber, @memberNumber, @borrowedDate, @dueDate, NULL, NULL, 0)";
                    using (SqlCommand cmd = new SqlCommand(insertBorrow, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@copyNumber", copyNumber);
                        cmd.Parameters.AddWithValue("@memberNumber", memberNumber);
                        cmd.Parameters.AddWithValue("@borrowedDate", borrowDate);
                        cmd.Parameters.AddWithValue("@dueDate", dueDate);
                        cmd.ExecuteNonQuery();
                    }

                    // Cập nhật trạng thái bản sao thành 2 (đang mượn)
                    string updateCopyStatus = "UPDATE Copy SET Status = 2 WHERE copyNumber = @copyNumber";
                    using (SqlCommand cmd = new SqlCommand(updateCopyStatus, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@copyNumber", copyNumber);
                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Mượn sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cập nhật lại thông tin
                    TxtBookCode_TextChanged(null, null); // refresh thông tin sách
                    TxtMemberCode_TextChanged(null, null); // refresh danh sách đang mượn
                    txtBookCode.Clear();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi khi mượn sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}