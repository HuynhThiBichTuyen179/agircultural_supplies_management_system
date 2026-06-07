using System;
using System.Data;
using System.Data.SqlClient;
using QLVTNN.DTO;

namespace QLVTNN.DAL
{
    public class CongNoKhachHangDAL
    {
        private readonly string _connectionString;

        public CongNoKhachHangDAL()
        {
            _connectionString = DbHelper.ConnectionString;
        }

        public DataTable GetDanhSachKhachHang()
        {
            const string sql = "SELECT MaKH, TenKH FROM KhachHang ORDER BY TenKH";
            return ExecuteDataTable(sql, null);
        }

        public DataRow GetThongTinKhachHang(string maKH)
        {
            const string sql = "SELECT TenKH, DienThoai, DiaChi FROM KhachHang WHERE MaKH = @maKH";
            DataTable dt = ExecuteDataTable(sql, new SqlParameter("@maKH", maKH));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public DataTable GetDanhSachNhanVien()
        {
            const string sql = "SELECT MaNV, TenNV FROM NhanVien ORDER BY TenNV";
            return ExecuteDataTable(sql, null);
        }

        public DataTable GetHoaDonConNoTheoKH(string maKH)
        {
            const string sql = @"
                SELECT hd.MaHD, hd.NgayLap,
                       kh.MaKH, kh.TenKH,
                       ISNULL(hd.KhachCanTra,0)  AS KhachCanTra,
                       ISNULL(hd.TienKhachTra,0) AS TienKhachTra,
                       (ISNULL(hd.KhachCanTra,0) - ISNULL(hd.TienKhachTra,0)) AS ConNo
                FROM HoaDon hd
                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                WHERE hd.MaKH = @maKH
                  AND (ISNULL(hd.KhachCanTra,0) - ISNULL(hd.TienKhachTra,0)) > 0
                ORDER BY hd.NgayLap DESC";
            return ExecuteDataTable(sql, new SqlParameter("@maKH", maKH));
        }

        public DataTable GetTatCaHoaDonConNo()
        {
            const string sql = @"
                SELECT hd.MaHD, hd.NgayLap,
                       kh.MaKH, kh.TenKH,
                       ISNULL(hd.KhachCanTra,0)  AS KhachCanTra,
                       ISNULL(hd.TienKhachTra,0) AS TienKhachTra,
                       (ISNULL(hd.KhachCanTra,0) - ISNULL(hd.TienKhachTra,0)) AS ConNo
                FROM HoaDon hd
                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                WHERE (ISNULL(hd.KhachCanTra,0) - ISNULL(hd.TienKhachTra,0)) > 0
                ORDER BY hd.NgayLap DESC";
            return ExecuteDataTable(sql, null);
        }

        public decimal GetTongConNoKhachHang(string maKH)
        {
            const string sql = "SELECT ISNULL(SUM(ConNo),0) FROM HoaDon WHERE MaKH=@maKH AND ConNo>0";
            object result = ExecuteScalar(sql, new SqlParameter("@maKH", maKH));
            return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        public bool ThemPhieuThuNo(PhieuThuNoDTO dto, SqlTransaction trans)
        {
            const string sql = @"INSERT INTO PhieuThuNo(MaPhieuThu,NgayThu,MaKH,MaNV,SoTienThu,GhiChu,MaHD)
                                 VALUES(@MaPhieuThu,@NgayThu,@MaKH,@MaNV,@SoTienThu,@GhiChu,@MaHD)";
            using (SqlCommand cmd = new SqlCommand(sql, trans.Connection, trans))
            {
                AddCommonParameters(cmd, dto);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatTienKhachTra(string maHD, decimal soTienThu, SqlTransaction trans)
        {
            const string sql = @"UPDATE HoaDon 
                                 SET TienKhachTra = TienKhachTra + @soTienThu 
                                 WHERE MaHD = @maHD";
            using (SqlCommand cmd = new SqlCommand(sql, trans.Connection, trans))
            {
                cmd.Parameters.AddWithValue("@maHD", maHD);
                cmd.Parameters.AddWithValue("@soTienThu", soTienThu);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public string SinhMaPhieuThu()
        {
            const string sql = "SELECT TOP 1 MaPhieuThu FROM PhieuThuNo ORDER BY MaPhieuThu DESC";
            object result = ExecuteScalar(sql, null);
            string last = result == null || result == DBNull.Value ? string.Empty : result.ToString();
            if (string.IsNullOrWhiteSpace(last)) return "PTH001";

            int number = 0;
            string digits = last.Length > 3 ? last.Substring(3) : string.Empty;
            int.TryParse(digits, out number);
            return "PTH" + (number + 1).ToString("D3");
        }

        public DataTable GetLichSuPhieuThuTheoKH(string maKH)
        {
            const string sql = @"SELECT pt.MaPhieuThu, pt.NgayThu, pt.MaHD, pt.SoTienThu,
                                 pt.MaNV, nv.TenNV, pt.GhiChu,
                                 kh.MaKH, kh.TenKH,
                                 kh.DienThoai AS DienThoai,
                                 kh.DiaChi    AS DiaChi
                          FROM PhieuThuNo pt
                          JOIN NhanVien nv  ON pt.MaNV = nv.MaNV
                          JOIN KhachHang kh ON pt.MaKH = kh.MaKH
                          WHERE pt.MaKH = @maKH
                          ORDER BY pt.NgayThu DESC";
            return ExecuteDataTable(sql, new SqlParameter("@maKH", maKH));
        }

        public bool XoaPhieuThuNo(string maPhieuThu, string maHD, decimal soTienThu)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdDelete = new SqlCommand("DELETE FROM PhieuThuNo WHERE MaPhieuThu=@maPhieuThu", conn, trans))
                        {
                            cmdDelete.Parameters.AddWithValue("@maPhieuThu", maPhieuThu);
                            if (cmdDelete.ExecuteNonQuery() <= 0)
                            {
                                trans.Rollback();
                                return false;
                            }
                        }

                        using (SqlCommand cmdUpdate = new SqlCommand("UPDATE HoaDon SET TienKhachTra = TienKhachTra - @soTienThu WHERE MaHD=@maHD", conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@soTienThu", soTienThu);
                            cmdUpdate.Parameters.AddWithValue("@maHD", maHD);
                            if (cmdUpdate.ExecuteNonQuery() <= 0)
                            {
                                trans.Rollback();
                                return false;
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        try { trans.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        private DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (parameters != null)
                {
                    foreach (SqlParameter p in parameters)
                    {
                        if (p != null) cmd.Parameters.Add(p);
                    }
                }
                DataTable dt = new DataTable();
                conn.Open();
                da.Fill(dt);
                return dt;
            }
        }

        private object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    foreach (SqlParameter p in parameters)
                    {
                        if (p != null) cmd.Parameters.Add(p);
                    }
                }
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        private static void AddCommonParameters(SqlCommand cmd, PhieuThuNoDTO dto)
        {
            cmd.Parameters.AddWithValue("@MaPhieuThu", dto.MaPhieuThu);
            cmd.Parameters.AddWithValue("@NgayThu", dto.NgayThu);
            cmd.Parameters.AddWithValue("@MaKH", dto.MaKH);
            cmd.Parameters.AddWithValue("@MaNV", dto.MaNV);
            cmd.Parameters.AddWithValue("@SoTienThu", dto.SoTienThu);
            cmd.Parameters.AddWithValue("@GhiChu", (object)dto.GhiChu ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MaHD", dto.MaHD);
        }
    }
}
