using System;
using System.Data;
using System.Data.SqlClient;
using QLVTNN.BUS;

namespace QLVTNN.DAL
{

    /// HoaDonDAL - Quản lý dữ liệu hóa đơn bán hàng
    
    public static class HoaDonDAL
    {
    
        /// Tải cấu trúc schema của bảng HoaDon và ChiTietHoaDon
        
        public static HoaDonSchemaContext LoadSchemaContext()
        {
            var ctx = new HoaDonSchemaContext { ChiTietTableName = "ChiTietHoaDon" };
            try
            {
                ctx.HoaDonSchema = DbHelper.GetData("SELECT TOP 0 * FROM HoaDon");
            }
            catch
            {
                ctx.HoaDonSchema = new DataTable();
            }

            ctx.ChiTietSchema = null;
            foreach (string name in new[] { "ChiTietHoaDon", "CTHoaDon", "CT_HoaDon", "ChiTietHD" })
            {
                try
                {
                    ctx.ChiTietSchema = DbHelper.GetData("SELECT TOP 0 * FROM " + name);
                    ctx.ChiTietTableName = name;
                    break;
                }
                catch
                {
                }
            }

            if (ctx.ChiTietSchema == null)
                ctx.ChiTietSchema = new DataTable();

            return ctx;
        }

    
        /// Kiểm tra xem cột có phải là computed column (cột tính toán) không
        
        public static bool IsComputedColumn(string tableName, string columnName)
        {
            try
            {
                DataTable dt = DbHelper.GetData(
                    "SELECT c.is_computed " +
                    "FROM sys.columns c " +
                    "INNER JOIN sys.objects o ON c.object_id = o.object_id " +
                    "WHERE o.type = 'U' AND o.name = @TableName AND c.name = @ColumnName",
                    new[]
                    {
                        new SqlParameter("@TableName", tableName),
                        new SqlParameter("@ColumnName", columnName)
                    });

                if (dt.Rows.Count <= 0)
                    return false;

                object v = dt.Rows[0][0];
                if (v == DBNull.Value)
                    return false;

                return Convert.ToInt32(v) == 1;
            }
            catch
            {
                return false;
            }
        }

    
        /// Lấy chi tiết hóa đơn kèm tên sản phẩm
        
        public static DataTable GetChiTietHistoryJoined(string chiTietTableName)
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT ct.*, sp.TenSP FROM " + chiTietTableName + " ct " +
                    "LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP");
            }
            catch
            {
                return DbHelper.GetData("SELECT * FROM " + chiTietTableName);
            }
        }

    
        /// Lấy chi tiết hóa đơn kèm ngày lập hóa đơn
        
        public static DataTable GetChiTietWithNgayLap(string chiTietTableName)
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT ct.*, hd.NgayLap FROM " + chiTietTableName + " ct " +
                    "INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD");
            }
            catch
            {
                return null;
            }
        }

    
        /// Lấy chi tiết hóa đơn theo mã hóa đơn
        
        public static DataTable GetChiTietByMaHD(string chiTietTableName, string maHD)
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT ct.*, sp.TenSP, sp.GiaBan AS GiaBanSanPham " +
                    "FROM " + chiTietTableName + " ct " +
                    "LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP " +
                    "WHERE ct.MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", maHD) });
            }
            catch
            {
                return DbHelper.GetData(
                    "SELECT * FROM " + chiTietTableName + " WHERE MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", maHD) });
            }
        }

    
        /// Lấy tất cả mã hóa đơn
        
        public static DataTable GetAllMaHD()
        {
            return DbHelper.GetData("SELECT MaHD FROM HoaDon");
        }

    
        /// Lấy hóa đơn được sắp xếp theo ngày lập (mới nhất trước)
        
        public static DataTable GetHoaDonOrderedByNgayLap()
        {
            return DbHelper.GetData("SELECT * FROM HoaDon ORDER BY NgayLap DESC");
        }

        public static DataTable GetCongNoKhachHang()
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT hd.MaHD, hd.NgayLap, hd.MaKH, kh.TenKH, kh.DienThoai, kh.DiaChi, hd.MaNV, nv.TenNV, hd.KhachCanTra, hd.TienKhachTra, " +
                    "(ISNULL(hd.KhachCanTra, 0) - ISNULL(hd.TienKhachTra, 0)) AS ConNo, hd.PhuongThucTT, hd.GhiChu " +
                    "FROM HoaDon hd " +
                    "LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH " +
                    "LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV " +
                    "WHERE (ISNULL(hd.KhachCanTra, 0) - ISNULL(hd.TienKhachTra, 0)) > 0 " +
                    "ORDER BY hd.NgayLap DESC, hd.MaHD DESC");
            }
            catch
            {
                return DbHelper.GetData("SELECT * FROM HoaDon WHERE 1 = 0");
            }
        }

        public static void UpdateTienKhachTra(string maHD, decimal tienKhachTra)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE HoaDon SET TienKhachTra = @TienKhachTra WHERE MaHD = @MaHD",
                new[]
                {
                    new SqlParameter("@TienKhachTra", tienKhachTra),
                    new SqlParameter("@MaHD", maHD)
                });
        }

    
        /// Lấy thông tin tiêu đề hóa đơn để in
        
        public static DataTable GetPrintHeader(string maHD, bool hasNgayLapCol)
        {
            try
            {
                string ngayExpr = hasNgayLapCol ? "hd.NgayLap" : "NULL AS NgayLap";
                return DbHelper.GetData(
                    "SELECT hd.MaHD, " + ngayExpr + ", " +
                    "nv.TenNV, kh.TenKH, kh.DienThoai, kh.DiaChi " +
                    "FROM HoaDon hd " +
                    "LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV " +
                    "LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH " +
                    "WHERE hd.MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", maHD) });
            }
            catch
            {
                return DbHelper.GetData(
                    "SELECT * FROM HoaDon WHERE MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", maHD) });
            }
        }

    
        /// Lấy chi tiết hóa đơn để in
        
        public static DataTable GetPrintDetail(string chiTietTableName, string maHD)
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT ct.*, sp.TenSP, CASE WHEN sp.DonViTinh IS NOT NULL THEN sp.DonViTinh ELSE sp.DVT END AS DonViTinh, sp.GiaBan AS GiaBanSanPham " +
                    "FROM " + chiTietTableName + " ct " +
                    "LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP " +
                    "WHERE ct.MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", maHD) });
            }
            catch
            {
                return DbHelper.GetData(
                    "SELECT * FROM " + chiTietTableName + " WHERE MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", maHD) });
            }
        }

    
        /// Lưu hóa đơn và chi tiết hóa đơn
        
        public static void SaveHoaDonAndChiTiet(
            HoaDonSchemaContext ctx,
            string maHD,
            DateTime ngayLap,
            string maNV,
            string maKH,
            string maSP,
            int soLuong,
            decimal donGia,
            decimal giamGiaPercent,
            decimal giamGiaTien,
            decimal thanhTien,
            string colSoLuong,
            string colDonGia,
            string colChietKhau,
            bool hasChietKhau,
            string colThanhTien,
            bool hasThanhTienCol)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdExists = new SqlCommand("SELECT 1 FROM HoaDon WHERE MaHD = @MaHD", conn, tran))
                        {
                            cmdExists.Parameters.AddWithValue("@MaHD", maHD);
                            bool exists = cmdExists.ExecuteScalar() != null;

                            decimal tongTienHangBrut = thanhTien;
                            decimal giamGiaToSave = giamGiaTien;

                            if (!exists)
                            {
                                string sql = @"INSERT INTO HoaDon(MaHD, NgayLap, MaNV, MaKH,
                   TongTienHang, GiamGia, KhachCanTra, TienKhachTra)
               VALUES(@MaHD, @NgayLap, @MaNV, @MaKH,
                   @TongTienHang, @GiamGia, @KhachCanTra, @TienKhachTra)";
                                if (!ctx.HasHoaDonCol("NgayLap"))
                                    sql = @"INSERT INTO HoaDon(MaHD, MaNV, MaKH,
                TongTienHang, GiamGia, KhachCanTra, TienKhachTra)
            VALUES(@MaHD, @MaNV, @MaKH,
                @TongTienHang, @GiamGia, @KhachCanTra, @TienKhachTra)";

                                using (SqlCommand cmdIns = new SqlCommand(sql, conn, tran))
                                {
                                    cmdIns.Parameters.AddWithValue("@MaHD", maHD);
                                    if (ctx.HasHoaDonCol("NgayLap"))
                                        cmdIns.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                    cmdIns.Parameters.AddWithValue("@MaNV", maNV);
                                    cmdIns.Parameters.AddWithValue("@MaKH", maKH);
                                    cmdIns.Parameters.AddWithValue("@TongTienHang", tongTienHangBrut);
                                    cmdIns.Parameters.AddWithValue("@GiamGia", giamGiaToSave);
                                    cmdIns.Parameters.AddWithValue("@KhachCanTra", thanhTien);
                                    cmdIns.Parameters.AddWithValue("@TienKhachTra", 0m);
                                    cmdIns.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string sql = @"UPDATE HoaDon
               SET NgayLap      = @NgayLap,
                   MaNV         = @MaNV,
                   MaKH         = @MaKH,
                   TongTienHang = @TongTienHang,
                   GiamGia      = @GiamGia,
                   KhachCanTra  = @KhachCanTra,
                   TienKhachTra = @TienKhachTra
               WHERE MaHD = @MaHD";
                                if (!ctx.HasHoaDonCol("NgayLap"))
                                    sql = @"UPDATE HoaDon
            SET MaNV         = @MaNV,
                MaKH         = @MaKH,
                TongTienHang = @TongTienHang,
                GiamGia      = @GiamGia,
                KhachCanTra  = @KhachCanTra,
                TienKhachTra = @TienKhachTra
            WHERE MaHD = @MaHD";

                                using (SqlCommand cmdUpd = new SqlCommand(sql, conn, tran))
                                {
                                    cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
                                    if (ctx.HasHoaDonCol("NgayLap"))
                                        cmdUpd.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                    cmdUpd.Parameters.AddWithValue("@MaNV", maNV);
                                    cmdUpd.Parameters.AddWithValue("@MaKH", maKH);
                                    cmdUpd.Parameters.AddWithValue("@TongTienHang", tongTienHangBrut);
                                    cmdUpd.Parameters.AddWithValue("@GiamGia", giamGiaToSave);
                                    cmdUpd.Parameters.AddWithValue("@KhachCanTra", thanhTien);
                                    cmdUpd.Parameters.AddWithValue("@TienKhachTra", 0m);
                                    cmdUpd.ExecuteNonQuery();
                                }
                            }
                        }

                        if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                            throw new Exception("Không tìm thấy bảng chi tiết hóa đơn trong CSDL.");

                        if (!ctx.HasChiTietCol("MaHD") || !ctx.HasChiTietCol("MaSP"))
                            throw new Exception("Bảng chi tiết hóa đơn thiếu cột MaHD/MaSP.");

                        using (SqlCommand cmdExistsCT = new SqlCommand("SELECT 1 FROM " + ctx.ChiTietTableName + " WHERE MaHD = @MaHD AND MaSP = @MaSP", conn, tran))
                        {
                            cmdExistsCT.Parameters.AddWithValue("@MaHD", maHD);
                            cmdExistsCT.Parameters.AddWithValue("@MaSP", maSP);
                            bool existsCT = cmdExistsCT.ExecuteScalar() != null;

                            if (!existsCT)
                            {
                                var cols = new System.Collections.Generic.List<string> { "MaHD", "MaSP", colSoLuong, colDonGia };
                                if (hasChietKhau) cols.Add(colChietKhau);
                                var vals = new System.Collections.Generic.List<string>();
                                foreach (string c in cols) vals.Add("@" + c);

                                string sql = "INSERT INTO " + ctx.ChiTietTableName + "(" + string.Join(", ", cols) + ") VALUES(" + string.Join(", ", vals) + ")";
                                using (SqlCommand cmdInsCT = new SqlCommand(sql, conn, tran))
                                {
                                    cmdInsCT.Parameters.AddWithValue("@MaHD", maHD);
                                    cmdInsCT.Parameters.AddWithValue("@MaSP", maSP);
                                    cmdInsCT.Parameters.AddWithValue("@" + colSoLuong, soLuong);
                                    cmdInsCT.Parameters.AddWithValue("@" + colDonGia, donGia);
                                    if (hasChietKhau)
                                    {
                                        cmdInsCT.Parameters.AddWithValue("@" + colChietKhau, 0m);
                                    }
                                    cmdInsCT.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                var sets = new System.Collections.Generic.List<string> { colSoLuong + " = @" + colSoLuong, colDonGia + " = @" + colDonGia };
                                if (hasChietKhau) sets.Add(colChietKhau + " = @" + colChietKhau);

                                string sql = "UPDATE " + ctx.ChiTietTableName + " SET " + string.Join(", ", sets) + " WHERE MaHD = @MaHD AND MaSP = @MaSP";
                                using (SqlCommand cmdUpdCT = new SqlCommand(sql, conn, tran))
                                {
                                    cmdUpdCT.Parameters.AddWithValue("@MaHD", maHD);
                                    cmdUpdCT.Parameters.AddWithValue("@MaSP", maSP);
                                    cmdUpdCT.Parameters.AddWithValue("@" + colSoLuong, soLuong);
                                    cmdUpdCT.Parameters.AddWithValue("@" + colDonGia, donGia);
                                    if (hasChietKhau)
                                    {
                                        if (colChietKhau.IndexOf("ChietKhau", StringComparison.OrdinalIgnoreCase) >= 0)
                                            cmdUpdCT.Parameters.AddWithValue("@" + colChietKhau, giamGiaPercent);
                                        else
                                            cmdUpdCT.Parameters.AddWithValue("@" + colChietKhau, giamGiaTien);
                                    }
                                    cmdUpdCT.ExecuteNonQuery();
                                }
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

    
        /// Lưu hóa đơn với chi tiết từ DataTable
        
        public static void SaveHoaDonWithChiTiet(
            HoaDonSchemaContext ctx,
            string maHD,
            DateTime ngayLap,
            string maNV,
            string maKH,
            string giamGiaRaw,
            decimal khachCanTra,
            decimal tienKhachTra,
            DataTable dtChiTiet)
        {
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                throw new Exception("Không tìm thấy bảng chi tiết hóa đơn trong CSDL.");

            if (!ctx.HasChiTietCol("MaHD") || !ctx.HasChiTietCol("MaSP"))
                throw new Exception("Bảng chi tiết hóa đơn thiếu cột MaHD/MaSP.");

            string colSoLuong = ctx.HasChiTietCol("SoLuong") ? "SoLuong"
                : (ctx.HasChiTietCol("SL") ? "SL"
                : (ctx.HasChiTietCol("SoLuongBan") ? "SoLuongBan" : null));

            string colDonGia = ctx.HasChiTietCol("DonGia") ? "DonGia"
                : (ctx.HasChiTietCol("DonGiaBan") ? "DonGiaBan"
                : (ctx.HasChiTietCol("GiaBan") ? "GiaBan"
                : (ctx.HasChiTietCol("DonGiaSP") ? "DonGiaSP" : null)));

            if (string.IsNullOrWhiteSpace(colSoLuong) || string.IsNullOrWhiteSpace(colDonGia))
                throw new Exception("Không xác định được cột Số lượng/Đơn giá trong bảng chi tiết hóa đơn.");

            string colChietKhau = ctx.HasChiTietCol("ChietKhauSP") ? "ChietKhauSP"
                : (ctx.HasChiTietCol("ChietKhau") ? "ChietKhau"
                : (ctx.HasChiTietCol("GiamGia") ? "GiamGia" : null));
            bool hasChietKhau = !string.IsNullOrWhiteSpace(colChietKhau);

            decimal tongTienHangBrut = 0;
            foreach (DataRow _r in dtChiTiet.Rows)
            {
                int _sl = 0;
                decimal _dg = 0;
                if (_r["SoLuong"] != DBNull.Value) _sl = Convert.ToInt32(_r["SoLuong"]);
                if (_r["DonGia"]  != DBNull.Value) _dg = Convert.ToDecimal(_r["DonGia"]);
                tongTienHangBrut += _sl * _dg;
            }
            decimal giamGiaToSave = HoaDonBUS.ParseDiscountAmount(giamGiaRaw, tongTienHangBrut);

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdExists = new SqlCommand("SELECT 1 FROM HoaDon WHERE MaHD = @MaHD", conn, tran))
                        {
                            cmdExists.Parameters.AddWithValue("@MaHD", maHD);
                            bool exists = cmdExists.ExecuteScalar() != null;

                            if (!exists)
                            {
                                string sql = @"INSERT INTO HoaDon(MaHD, NgayLap, MaNV, MaKH,
                   TongTienHang, GiamGia, KhachCanTra, TienKhachTra)
               VALUES(@MaHD, @NgayLap, @MaNV, @MaKH,
                   @TongTienHang, @GiamGia, @KhachCanTra, @TienKhachTra)";
                                if (!ctx.HasHoaDonCol("NgayLap"))
                                    sql = @"INSERT INTO HoaDon(MaHD, MaNV, MaKH,
                TongTienHang, GiamGia, KhachCanTra, TienKhachTra)
            VALUES(@MaHD, @MaNV, @MaKH,
                @TongTienHang, @GiamGia, @KhachCanTra, @TienKhachTra)";

                                using (SqlCommand cmdIns = new SqlCommand(sql, conn, tran))
                                {
                                    cmdIns.Parameters.AddWithValue("@MaHD", maHD);
                                    if (ctx.HasHoaDonCol("NgayLap")) cmdIns.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                    cmdIns.Parameters.AddWithValue("@MaNV", maNV);
                                    cmdIns.Parameters.AddWithValue("@MaKH", maKH);
                                    cmdIns.Parameters.AddWithValue("@TongTienHang", tongTienHangBrut);
                                    cmdIns.Parameters.AddWithValue("@GiamGia", giamGiaToSave);
                                    cmdIns.Parameters.AddWithValue("@KhachCanTra", khachCanTra);
                                    cmdIns.Parameters.AddWithValue("@TienKhachTra", tienKhachTra);
                                    cmdIns.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string sql = @"UPDATE HoaDon 
               SET NgayLap      = @NgayLap,
                   MaNV         = @MaNV,
                   MaKH         = @MaKH,
                   TongTienHang = @TongTienHang,
                   GiamGia      = @GiamGia,
                   KhachCanTra  = @KhachCanTra,
                   TienKhachTra = @TienKhachTra
               WHERE MaHD = @MaHD";
                                if (!ctx.HasHoaDonCol("NgayLap"))
                                    sql = @"UPDATE HoaDon 
            SET MaNV         = @MaNV,
                MaKH         = @MaKH,
                TongTienHang = @TongTienHang,
                GiamGia      = @GiamGia,
                KhachCanTra  = @KhachCanTra,
                TienKhachTra = @TienKhachTra
            WHERE MaHD = @MaHD";

                                using (SqlCommand cmdUpd = new SqlCommand(sql, conn, tran))
                                {
                                    cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
                                    if (ctx.HasHoaDonCol("NgayLap")) cmdUpd.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                    cmdUpd.Parameters.AddWithValue("@MaNV", maNV);
                                    cmdUpd.Parameters.AddWithValue("@MaKH", maKH);
                                    cmdUpd.Parameters.AddWithValue("@TongTienHang", tongTienHangBrut);
                                    cmdUpd.Parameters.AddWithValue("@GiamGia", giamGiaToSave);
                                    cmdUpd.Parameters.AddWithValue("@KhachCanTra", khachCanTra);
                                    cmdUpd.Parameters.AddWithValue("@TienKhachTra", tienKhachTra);
                                    cmdUpd.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdDel = new SqlCommand("DELETE FROM " + ctx.ChiTietTableName + " WHERE MaHD = @MaHD", conn, tran))
                                {
                                    cmdDel.Parameters.AddWithValue("@MaHD", maHD);
                                    cmdDel.ExecuteNonQuery();
                                }
                            }
                        }

                        var insertCols = new System.Collections.Generic.List<string> { "MaHD", "MaSP", colSoLuong, colDonGia };
                        if (hasChietKhau) insertCols.Add(colChietKhau);

                        var insertParams = new System.Collections.Generic.List<string>();
                        foreach (string c in insertCols) insertParams.Add("@" + c);

                        string insertSql = "INSERT INTO " + ctx.ChiTietTableName + "(" + string.Join(",", insertCols) + ") VALUES(" + string.Join(",", insertParams) + ")";

                        foreach (DataRow row in dtChiTiet.Rows)
                        {
                            string maSP = row["MaSP"]?.ToString();
                            if (string.IsNullOrWhiteSpace(maSP)) continue;

                            int soLuong = Convert.ToInt32(row["SoLuong"]);
                            decimal donGia = Convert.ToDecimal(row["DonGia"]);

                            decimal tongTien = soLuong * donGia;
                            decimal giamGiaPercent = HoaDonBUS.ParseDiscountPercent(giamGiaRaw);
                            decimal giamGiaTien = HoaDonBUS.ParseDiscountAmount(giamGiaRaw, tongTien);
                            decimal thanhTien = tongTien - giamGiaTien;
                            if (thanhTien < 0) thanhTien = 0;

                            using (SqlCommand cmdIns = new SqlCommand(insertSql, conn, tran))
                            {
                                cmdIns.Parameters.AddWithValue("@MaHD", maHD);
                                cmdIns.Parameters.AddWithValue("@MaSP", maSP);
                                cmdIns.Parameters.AddWithValue("@" + colSoLuong, soLuong);
                                cmdIns.Parameters.AddWithValue("@" + colDonGia, donGia);
                                if (hasChietKhau)
                                {
                                    cmdIns.Parameters.AddWithValue("@" + colChietKhau, 0m);
                                }
                                cmdIns.ExecuteNonQuery();
                            }

                            ProductDAL.AdjustStock(conn, tran, maSP, -soLuong);
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

    
        /// Xóa hóa đơn và chi tiết hóa đơn
        
        public static void DeleteHoaDonAndChiTiet(HoaDonSchemaContext ctx, string maHD)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (ctx.ChiTietSchema != null && ctx.ChiTietSchema.Columns.Count > 0 && ctx.HasChiTietCol("MaHD"))
                        {
                            string colSL = ctx.HasChiTietCol("SoLuong") ? "SoLuong" : (ctx.HasChiTietCol("SL") ? "SL" : (ctx.HasChiTietCol("SoLuongBan") ? "SoLuongBan" : null));
                            if (!string.IsNullOrWhiteSpace(colSL))
                            {
                                using (SqlCommand cmdOldCt = new SqlCommand("SELECT MaSP, " + colSL + " FROM " + ctx.ChiTietTableName + " WHERE MaHD = @MaHD", conn, tran))
                                {
                                    cmdOldCt.Parameters.AddWithValue("@MaHD", maHD);
                                    using (SqlDataAdapter daOld = new SqlDataAdapter(cmdOldCt))
                                    {
                                        DataTable dtOld = new DataTable();
                                        daOld.Fill(dtOld);
                                        foreach (DataRow oldRow in dtOld.Rows)
                                        {
                                            string oldMaSP = oldRow["MaSP"]?.ToString();
                                            int oldSL = 0;
                                            if (oldRow[colSL] != DBNull.Value)
                                                oldSL = Convert.ToInt32(oldRow[colSL]);
                                            if (!string.IsNullOrWhiteSpace(oldMaSP) && oldSL > 0)
                                                ProductDAL.AdjustStock(conn, tran, oldMaSP, oldSL);
                                        }
                                    }
                                }
                            }

                            using (SqlCommand cmdDelCT = new SqlCommand("DELETE FROM " + ctx.ChiTietTableName + " WHERE MaHD = @MaHD", conn, tran))
                            {
                                cmdDelCT.Parameters.AddWithValue("@MaHD", maHD);
                                cmdDelCT.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmdDel = new SqlCommand("DELETE FROM HoaDon WHERE MaHD = @MaHD", conn, tran))
                        {
                            cmdDel.Parameters.AddWithValue("@MaHD", maHD);
                            cmdDel.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
