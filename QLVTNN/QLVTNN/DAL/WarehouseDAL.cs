using System.Data;
using System.Data.SqlClient;

namespace QLVTNN.DAL
{
    /// Kho hàng: dùng ADO.NET (SELECT *) vì schema bảng KhoHang/SanPham có thể khác nhau giữa các CSDL.

    public static class WarehouseDAL
    {
        /// Lấy danh sách mã sản phẩm khác nhau từ bảng SanPham

        public static DataTable SelectDistinctMaSPFromSanPham()
        {
            return DbHelper.GetData("SELECT DISTINCT MaSP FROM SanPham WHERE MaSP IS NOT NULL ORDER BY MaSP");
        }

        /// Lấy dữ liệu kho hàng, có thể lọc theo mã sản phẩm

        public static DataTable TrySelectKhoHang(string maSP)
        {
            string q = "SELECT * FROM KhoHang";
            if (!string.IsNullOrEmpty(maSP))
                q += " WHERE MaSP = @MaSP";

            return string.IsNullOrEmpty(maSP)
                ? DbHelper.GetData(q)
                : DbHelper.GetData(q, new[] { new SqlParameter("@MaSP", maSP) });
        }

        /// Lấy số lượng tồn kho của một sản phẩm.
        /// Ưu tiên cột SoLuongTon trong bảng SanPham; nếu không có thì thử bảng KhoHang.
        /// Trả về -1 nếu không xác định được (bỏ qua kiểm tra).
        public static int GetSoLuongTon(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP)) return -1;
            try
            {
                // Thử SanPham.SoLuongTon trước
                var dt = DbHelper.GetData(
                    @"SELECT SoLuongTon FROM SanPham WHERE MaSP = @MaSP",
                    new[] { new SqlParameter("@MaSP", maSP) });
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["SoLuongTon"] != System.DBNull.Value)
                    return System.Convert.ToInt32(dt.Rows[0]["SoLuongTon"]);
            }
            catch { }
            try
            {
                // Fallback: bảng KhoHang (có thể dùng cột SoLuong hoặc SoLuongTon)
                var dt2 = DbHelper.GetData(
                    @"SELECT * FROM KhoHang WHERE MaSP = @MaSP",
                    new[] { new SqlParameter("@MaSP", maSP) });
                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    if (dt2.Columns.Contains("SoLuongTon") && dt2.Rows[0]["SoLuongTon"] != System.DBNull.Value)
                        return System.Convert.ToInt32(dt2.Rows[0]["SoLuongTon"]);
                    if (dt2.Columns.Contains("SoLuong") && dt2.Rows[0]["SoLuong"] != System.DBNull.Value)
                        return System.Convert.ToInt32(dt2.Rows[0]["SoLuong"]);
                }
            }
            catch { }
            return -1; // Không xác định được → không chặn
        }

        /// Lấy dữ liệu sản phẩm, có thể lọc theo mã sản phẩm

        public static DataTable TrySelectSanPham(string maSP)
        {
            string q = "SELECT * FROM SanPham";
            if (!string.IsNullOrEmpty(maSP))
                q += " WHERE MaSP = @MaSP";

            return string.IsNullOrEmpty(maSP)
                ? DbHelper.GetData(q)
                : DbHelper.GetData(q, new[] { new SqlParameter("@MaSP", maSP) });
        }
    }
}