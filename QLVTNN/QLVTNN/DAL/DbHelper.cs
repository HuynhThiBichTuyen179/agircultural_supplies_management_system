using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLVTNN.DAL
{
    // Hàm dùng chung để mở kết nối và chạy SQL cho các lớp DAL
    public static class DbHelper
    {
        // Chuỗi kết nối dự phòng nếu không đọc được từ cấu hình
        private static readonly string FallbackConnectionString =
            @"Data Source=DESKTOP-IUJMPD6;Initial Catalog=QuanLyVatTuNongNghiep;Integrated Security=True;";

        // Lấy connection string từ App.config, không có thì dùng chuỗi dự phòng
        public static string ConnectionString
        {
            get
            {
                try
                {
                    var cs = ConfigurationManager.ConnectionStrings["QLVTNN"];
                    if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString))
                        return cs.ConnectionString;
                }
                catch
                {
                    // Bỏ qua lỗi cấu hình, dùng chuỗi dự phòng
                }
                return FallbackConnectionString;
            }
        }

        // Tạo SqlConnection theo connection string hiện tại
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Chạy câu lệnh truy vấn và trả về DataTable kết quả
        // query: câu SQL cần thực thi
        // parameters: danh sách tham số nếu có
        public static DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Thực thi lệnh INSERT/UPDATE/DELETE và trả về số dòng ảnh hưởng
        // query: câu SQL cần thực thi
        // parameters: danh sách tham số nếu có
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Chạy câu lệnh lấy một giá trị duy nhất như COUNT, SUM hoặc ID
        // query: câu SQL cần thực thi
        // parameters: danh sách tham số nếu có
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        // Chạy một khối lệnh trong transaction; nếu lỗi thì rollback tự động
        // action: callback nhận connection và transaction đang mở
        public static void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        action(conn, tran);
                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }
    }
}
