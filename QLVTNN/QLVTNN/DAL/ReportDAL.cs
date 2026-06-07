using System;
using System.Data;
using System.Linq;
using QLVTNN.GUI;

namespace QLVTNN.DAL
{
    ///  Truy vấn phục vụ báo cáo/thống kê. 
    public static class ReportDAL
    {
        public static DataTable GetHoaDonOrdered()
        {
            try
            {
                return HoaDonDAL.GetHoaDonOrderedByNgayLap();
            }
            catch
            {
                return SafeQuery("SELECT * FROM HoaDon ORDER BY NgayLap DESC");
            }
        }

        public static DataTable GetChiTietHistoryWithSanPham()
        {
            HoaDonSchemaContext ctx = HoaDonDAL.LoadSchemaContext();
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                return new DataTable();

            string table = ctx.ChiTietTableName;
            try
            {
                return DbHelper.GetData(
                    "SELECT ct.*, sp.TenSP, sp.GiaNhap, sp.GiaBan FROM " + table +
                    " ct LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP");
            }
            catch
            {
                try
                {
                    return HoaDonDAL.GetChiTietHistoryJoined(table);
                }
                catch
                {
                }
            }

            foreach (string alt in new[] { "CTHoaDon", "CT_HoaDon", "ChiTietHD" })
            {
                if (string.Equals(alt, table, StringComparison.OrdinalIgnoreCase))
                    continue;
                try
                {
                    return DbHelper.GetData(
                        "SELECT ct.*, sp.TenSP, sp.GiaNhap, sp.GiaBan FROM " + alt +
                        " ct LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP");
                }
                catch
                {
                }
            }

            return new DataTable();
        }

        public static DataTable GetChiTietWithNgayLap()
        {
            HoaDonSchemaContext ctx = HoaDonDAL.LoadSchemaContext();
            if (ctx.ChiTietSchema != null && ctx.ChiTietSchema.Columns.Count > 0)
            {
                try
                {
                    DataTable dt = HoaDonDAL.GetChiTietWithNgayLap(ctx.ChiTietTableName);
                    if (dt != null && dt.Rows.Count > 0)
                        return dt;
                }
                catch
                {
                }
            }

            DataTable headers = GetHoaDonOrdered();
            DataTable detail = GetChiTietHistoryWithSanPham();
            if (headers.Rows.Count == 0 || detail.Rows.Count == 0 || !detail.Columns.Contains("MaHD"))
                return detail ?? new DataTable();

            string dateCol = ReportDataHelper.GetFirstColumn(headers, "NgayLap", "Ngay", "NgayTao");
            if (string.IsNullOrWhiteSpace(dateCol))
                return detail;

            if (!detail.Columns.Contains("NgayLap"))
                detail.Columns.Add("NgayLap", typeof(DateTime));

            var ngayByMaHD = headers.AsEnumerable()
                .Where(r => r.Table.Columns.Contains("MaHD") && ReportDataHelper.TryGetCellDateTime(r, dateCol, out _))
                .GroupBy(r => r["MaHD"]?.ToString())
                .Where(g => !string.IsNullOrWhiteSpace(g.Key))
                .ToDictionary(g => g.Key, g =>
                {
                    ReportDataHelper.TryGetCellDateTime(g.First(), dateCol, out DateTime nd);
                    return nd;
                });

            foreach (DataRow row in detail.Rows)
            {
                string maHD = row["MaHD"]?.ToString();
                if (!string.IsNullOrWhiteSpace(maHD) && ngayByMaHD.TryGetValue(maHD, out DateTime ngay))
                    row["NgayLap"] = ngay;
            }

            return detail;
        }

        public static DataTable SafeQuery(string sql)
        {
            try
            {
                return DbHelper.GetData(sql);
            }
            catch
            {
                return new DataTable();
            }
        }

        public static DataTable GetPhieuNhapAll()
        {
            return SafeQuery("SELECT * FROM PhieuNhap");
        }

        public static DataTable GetSanPhamAll()
        {
            return SafeQuery("SELECT * FROM SanPham");
        }

        public static DataTable GetCongNoTable()
        {
            DataTable dt = SafeQuery("SELECT * FROM CongNo");
            if (dt.Rows.Count > 0)
                return dt;
            dt = SafeQuery("SELECT * FROM CongNoKH");
            if (dt.Rows.Count > 0)
                return dt;
            return SafeQuery("SELECT * FROM CongNoNCC");
        }
    }
}
