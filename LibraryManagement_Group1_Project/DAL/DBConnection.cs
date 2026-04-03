using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project.DAL
{
    public static class DBConnection
    {
        private static string connectionString;
        private static bool isConnected;

        static DBConnection()
        {
            try
            {
                // Đọc từ App.config
                var setting = ConfigurationManager.ConnectionStrings["LibraryDB"];
                if (setting != null && !string.IsNullOrEmpty(setting.ConnectionString))
                {
                    connectionString = setting.ConnectionString;
                }
                else
                {
                    // Fallback mặc định – dùng verbatim string để tránh lỗi escape
                    connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
                    MessageBox.Show("Không tìm thấy cấu hình kết nối. Dùng chuỗi mặc định.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Kiểm tra kết nối
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    isConnected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối database:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isConnected = false;
            }
        }

        public static bool IsConnected => isConnected;
        public static SqlConnection GetConnection() => new SqlConnection(connectionString);
    }
}