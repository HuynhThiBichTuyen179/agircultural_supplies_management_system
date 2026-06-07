using System;
using System.Data.SqlClient;
using QLVTNN.DTO;

namespace QLVTNN.DAL
{
    ///  
    /// AuthDAL - Xác thực đăng nhập người dùng
    
    public static class AuthDAL
    {
        ///  
        /// Kiểm tra username/password và trả về thông tin người dùng nếu hợp lệ
        
        public static LoginResultDTO Authenticate(string username, string password)
        {
            const string sql = @"
SELECT TOP 1 tk.MaNV, tk.Quyen, nv.TenNV
FROM TaiKhoan tk
LEFT JOIN NhanVien nv ON tk.MaNV = nv.MaNV
WHERE tk.TenTK = @username AND tk.MatKhau = @password";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return new LoginResultDTO { Success = false };

                    return new LoginResultDTO
                    {
                        Success = true,
                        MaNV = reader["MaNV"]?.ToString(),
                        Quyen = reader["Quyen"]?.ToString(),
                        TenNV = reader["TenNV"] == DBNull.Value ? null : reader["TenNV"].ToString()
                    };
                }
            }
        }
    }
}
