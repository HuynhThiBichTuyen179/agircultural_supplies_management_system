using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace QLVTNN.DAL
{
    // Truy cập dữ liệu sản phẩm và các kiểm tra liên quan trong CSDL
    public static class ProductDAL
    {
        // Danh sách cột được phép thao tác để tránh query động chèn cột lạ
        private static readonly HashSet<string> AllowedSanPhamColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "MaSP", "TenSP", "MaNCC", "DVT", "GiaNhap", "GiaBan",
            "HanSuDung", "MoTa", "LoaiSP", "SoLuongTon"
        };

        // Danh sách bảng liên quan được phép kiểm tra tham chiếu khi xóa sản phẩm
        private static readonly HashSet<string> AllowedRefTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ChiTietPhieuNhap", "ChiTietHoaDon", "KhoHang"
        };

        // Lấy schema bảng SanPham với 0 dòng dữ liệu để kiểm tra cấu trúc cột
        public static DataTable GetSchemaTop0()
        {
            return DbHelper.GetData("SELECT TOP 0 * FROM SanPham");
        }

        // Lấy danh sách loại sản phẩm không trùng lặp để đổ vào combobox
        public static DataTable TryGetDistinctLoaiSP()
        {
            string sql = @"
SELECT DISTINCT LoaiSP
FROM SanPham
WHERE LoaiSP IS NOT NULL AND LTRIM(RTRIM(LoaiSP)) <> ''
ORDER BY LoaiSP";
            return DbHelper.GetData(sql);
        }

        // Tìm sản phẩm theo tên, mã và mô tả bằng kiểu LIKE chứa chuỗi nhập vào
        // keywordTen: từ khóa tên sản phẩm
        // keywordMa: từ khóa mã sản phẩm
        // keywordMoTa: từ khóa mô tả, nếu có
        public static DataTable ExecuteSearch(string keywordTen, string keywordMa, string keywordMoTa = null)
        {
            DataTable schema = GetSchemaTop0();
            string[] preferredColumns =
            {
                "MaSP", "TenSP", "MaNCC", "DVT", "GiaNhap", "GiaBan", "HanSuDung", "MoTa", "LoaiSP", "SoLuongTon"
            };

            var existingColumns = preferredColumns.Where(c => schema.Columns.Contains(c)).ToList();
            if (existingColumns.Count == 0)
                existingColumns.Add("*");

            bool hasMoTa = schema.Columns.Contains("MoTa");
            string moTaFilter = hasMoTa
                ? " AND (@keywordMoTa IS NULL OR @keywordMoTa = '' OR MoTa LIKE '%' + @keywordMoTa + '%')"
                : string.Empty;

            string selectColumns = string.Join(", ", existingColumns);
            string sql = @"
SELECT " + selectColumns + @"
FROM SanPham
WHERE (@keywordTen IS NULL OR @keywordTen = '' OR TenSP LIKE '%' + @keywordTen + '%')
  AND (@keywordMa IS NULL OR @keywordMa = '' OR MaSP LIKE '%' + @keywordMa + '%')" + moTaFilter + @"
ORDER BY MaSP";

            return DbHelper.GetData(sql, new[]
            {
                new SqlParameter("@keywordTen", string.IsNullOrWhiteSpace(keywordTen) ? (object)DBNull.Value : keywordTen.Trim()),
                new SqlParameter("@keywordMa", string.IsNullOrWhiteSpace(keywordMa) ? (object)DBNull.Value : keywordMa.Trim()),
                new SqlParameter("@keywordMoTa", string.IsNullOrWhiteSpace(keywordMoTa) ? (object)DBNull.Value : keywordMoTa.Trim())
            });
        }

        // Kiểm tra mã sản phẩm đã tồn tại hay chưa
        // maSP: mã sản phẩm cần tra cứu
        public static bool ExistsMaSP(string maSP)
        {
            object result = DbHelper.ExecuteScalar("SELECT COUNT(1) FROM SanPham WHERE MaSP = @MaSP", new[]
            {
                new SqlParameter("@MaSP", maSP)
            });
            return Convert.ToInt32(result) > 0;
        }

        // Thêm sản phẩm bằng câu lệnh động, chỉ nhận các cột nằm trong danh sách cho phép
        // columns: danh sách cột cần insert
        // parameters: giá trị tương ứng cho từng cột
        public static void InsertDynamic(IList<string> columns, SqlParameter[] parameters)
        {
            ValidateColumns(columns);

            var allColumns = columns.ToList();
            var allParams = parameters ?? Array.Empty<SqlParameter>();
            string columnList = string.Join(", ", allColumns);
            string paramList = string.Join(", ", allColumns.Select(c => "@" + c));
            string sql = "INSERT INTO SanPham (" + columnList + ") VALUES (" + paramList + ")";
            DbHelper.ExecuteNonQuery(sql, allParams);
        }

        // Cập nhật sản phẩm theo mã, bỏ qua cột MaSP trong phần SET
        // columns: danh sách cột cần cập nhật
        // parameters: giá trị mới, bắt buộc có @MaSP để xác định dòng
        public static void UpdateDynamic(IList<string> columns, SqlParameter[] parameters)
        {
            ValidateColumns(columns);
            string maSP = GetParameterValue(parameters, "MaSP")?.ToString();
            if (string.IsNullOrWhiteSpace(maSP))
                throw new Exception("Thiếu mã sản phẩm.");

            var setClause = string.Join(", ", columns.Where(c => !c.Equals("MaSP", StringComparison.OrdinalIgnoreCase)).Select(c => c + " = @" + c));
            string sql = "UPDATE SanPham SET " + setClause + " WHERE MaSP = @MaSP";
            DbHelper.ExecuteNonQuery(sql, parameters);
        }

        // Xóa sản phẩm theo mã
        // maSP: mã sản phẩm cần xóa
        public static void DeleteMaSP(string maSP)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaSP = @MaSP", new[] { new SqlParameter("@MaSP", maSP) });
        }

        // Kiểm tra sản phẩm có đang được dùng ở bảng khác hay không trước khi xóa
        // tableName: tên bảng cần kiểm tra, chỉ cho phép các bảng an toàn
        // maSP: mã sản phẩm cần kiểm tra
        public static bool HasReferenceInTable(string tableName, string maSP)
        {
            if (!AllowedRefTables.Contains(tableName))
                throw new ArgumentException("Invalid reference table: " + tableName);

            string sql;
            switch (tableName)
            {
                case "ChiTietHoaDon":
                    sql = "SELECT COUNT(1) FROM ChiTietHoaDon WHERE MaSP = @MaSP";
                    break;
                case "ChiTietPhieuNhap":
                    sql = "SELECT COUNT(1) FROM ChiTietPhieuNhap WHERE MaSP = @MaSP";
                    break;
                default:
                    sql = "IF OBJECT_ID('dbo.KhoHang','U') IS NOT NULL SELECT COUNT(1) FROM dbo.KhoHang WHERE MaSP = @MaSP ELSE SELECT 0";
                    break;
            }

            object result = DbHelper.ExecuteScalar(sql, new[] { new SqlParameter("@MaSP", maSP) });
            return Convert.ToInt32(result) > 0;
        }

        // Lấy dữ liệu sản phẩm cho combobox bán hàng, gồm mã, tên, loại, đơn vị và giá bán
        public static DataTable GetSanPhamForBanHangCombo()
        {
            return DbHelper.GetData(@"
SELECT MaSP, TenSP, LoaiSP, DVT, GiaBan
FROM SanPham
ORDER BY MaSP");
        }

        // Lấy dữ liệu sản phẩm cho combobox nhập hàng, gồm mã, tên, đơn vị và giá nhập
        public static DataTable GetSanPhamForNhapHangCombo()
        {
            return DbHelper.GetData(@"
SELECT MaSP, TenSP, DVT, GiaNhap, LoaiSP
FROM SanPham
ORDER BY MaSP");
        }

        // Cập nhật số lượng tồn kho của sản phẩm trong transaction hiện tại
        // conn: kết nối SQL đang mở
        // tran: transaction đang dùng
        // maSP: mã sản phẩm cần cộng/trừ tồn kho
        // delta: số lượng thay đổi, âm là giảm, dương là tăng
        public static void AdjustStock(SqlConnection conn, SqlTransaction tran, string maSP, int delta)
        {
            if (conn == null) throw new ArgumentNullException(nameof(conn));
            if (tran == null) throw new ArgumentNullException(nameof(tran));
            if (string.IsNullOrWhiteSpace(maSP)) throw new ArgumentException("Mã sản phẩm không hợp lệ.", nameof(maSP));

            DataTable schema = GetSchemaTop0();
            string colTon = schema.Columns.Contains("SoLuongTon") ? "SoLuongTon" : null;

            if (string.IsNullOrWhiteSpace(colTon))
                return;

            using (SqlCommand cmd = new SqlCommand("UPDATE SanPham SET " + colTon + " = ISNULL(" + colTon + ",0) + @Delta WHERE MaSP = @MaSP", conn, tran))
            {
                cmd.Parameters.AddWithValue("@Delta", delta);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.ExecuteNonQuery();
            }
        }

        // Lấy giá trị parameter theo tên cột, hỗ trợ cả dạng có và không có dấu @
        private static object GetParameterValue(SqlParameter[] parameters, string columnName)
        {
            if (parameters == null)
                return null;
            string paramName = "@" + columnName;
            foreach (SqlParameter p in parameters)
            {
                if (p.ParameterName.Equals(paramName, StringComparison.OrdinalIgnoreCase) ||
                    p.ParameterName.Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return p.Value;
            }
            return null;
        }

        // Kiểm tra danh sách cột trước khi ghép câu lệnh SQL động
        // columns: danh sách cột cần kiểm tra
        private static void ValidateColumns(IEnumerable<string> columns)
        {
            foreach (string c in columns)
            {
                if (!AllowedSanPhamColumns.Contains(c))
                    throw new ArgumentException("Invalid column for SanPham: " + c);
            }
        }
    }
}
