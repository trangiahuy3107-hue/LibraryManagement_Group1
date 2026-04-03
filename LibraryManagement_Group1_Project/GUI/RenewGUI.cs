using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement_Group1_Project.DAL;

namespace LibraryManagement_Group1_Project.GUI
{
    public partial class RenewGUI : Form
    {
        private int currentMemberNumber;
        public RenewGUI(int memberNumber)
        {
            InitializeComponent();
            currentMemberNumber = memberNumber;
            LoadData();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "📚 Gia hạn sách";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(800, 500);
            this.Size = new Size(900, 600);

            // Tùy chỉnh DataGridView
            dgvBorrowedBooks.BackgroundColor = Color.White;
            dgvBorrowedBooks.BorderStyle = BorderStyle.FixedSingle;
            dgvBorrowedBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowedBooks.ReadOnly = true;
            dgvBorrowedBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowedBooks.RowHeadersVisible = false;
            dgvBorrowedBooks.Font = new Font("Segoe UI", 10);
            dgvBorrowedBooks.RowTemplate.Height = 35;
            dgvBorrowedBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // Thêm cột nút gia hạn
            if (dgvBorrowedBooks.Columns["btnRenew"] == null)
            {
                DataGridViewButtonColumn button = new DataGridViewButtonColumn
                {
                    Name = "btnRenew",
                    HeaderText = "Gia hạn",
                    Text = "Gia hạn",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        BackColor = Color.FromArgb(40, 167, 69),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                };
                dgvBorrowedBooks.Columns.Add(button);
                dgvBorrowedBooks.Columns["btnRenew"].DisplayIndex = dgvBorrowedBooks.ColumnCount - 1;
            }

            // Đặt style header
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(128, 0, 128);
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBorrowedBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvBorrowedBooks.EnableHeadersVisualStyles = false;

            // TextBox chỉ đọc – numBorrowedBooks là Label, không có ReadOnly
            txtMemberCode.ReadOnly = true;
            txtName.ReadOnly = true;
            // numBorrowedBooks là Label, không có thuộc tính ReadOnly – bỏ dòng này
        }

        private void LoadData()
        {
            // Lấy danh sách sách đang mượn
            DataTable dt = new DataTable();
            string query = @"
                SELECT cc.circulatedCopyId, b.title, cc.borrowedDate, cc.dueDate, cc.numberRenew
                FROM CirculatedCopy cc
                INNER JOIN Copy c ON cc.copyNumber = c.copyNumber
                INNER JOIN Book b ON c.bookNumber = b.bookNumber
                WHERE cc.memberNumber = @memberNumber AND cc.returnedDate IS NULL";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", currentMemberNumber);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            dgvBorrowedBooks.DataSource = dt;

            // Lấy thông tin thành viên
            string memberQuery = "SELECT memberNumber, name FROM Member WHERE memberNumber = @memberNumber";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(memberQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@memberNumber", currentMemberNumber);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtMemberCode.Text = reader["memberNumber"].ToString();
                            txtName.Text = reader["name"].ToString();
                        }
                    }
                }
            }
            numBorrowedBooks.Text = dgvBorrowedBooks.Rows.Count.ToString();
        }

        private void dgvBorrowedBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            if (e.RowIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                int numberRenew = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["numberRenew"].Value);
                if (numberRenew < 3)
                {
                    int circulatedCopyId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["circulatedCopyId"].Value);
                    DateTime newDueDate = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["dueDate"].Value).AddDays(14);
                    string updateQuery = "UPDATE CirculatedCopy SET dueDate = @dueDate, numberRenew = numberRenew + 1 WHERE circulatedCopyId = @id";
                    using (SqlConnection conn = DBConnection.GetConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@dueDate", newDueDate);
                            cmd.Parameters.AddWithValue("@id", circulatedCopyId);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                LoadData();
                                MessageBox.Show($"Gia hạn thành công! Hạn trả mới: {newDueDate:dd/MM/yyyy}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else MessageBox.Show("Gia hạn thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else MessageBox.Show("Bạn chỉ có thể gia hạn tối đa 3 lần cho mỗi sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}