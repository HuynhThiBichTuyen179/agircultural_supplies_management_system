using System;
using System.Data;
using System.Data.SqlClient;

namespace QLVTNN.DAL
{

    /// PhieuNhapDAL - Quản lý dữ liệu phiếu nhập hàng
    
    public static class PhieuNhapDAL
    {
    
        /// Tải cấu trúc schema của bảng PhieuNhap và ChiTietPhieuNhap
        
        public static PhieuNhapSchemaContext LoadSchemaContext()
        {
            var ctx = new PhieuNhapSchemaContext { ChiTietTableName = "ChiTietPhieuNhap" };
            try
            {
                ctx.PhieuNhapSchema = DbHelper.GetData("SELECT TOP 0 * FROM PhieuNhap");
            }
            catch
            {
                ctx.PhieuNhapSchema = new DataTable();
            }

            ctx.ChiTietSchema = null;
            foreach (string name in new[] { "ChiTietPhieuNhap", "CTPhieuNhap", "CT_PhieuNhap", "ChiTietPN" })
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

    
        /// Lấy danh sách phiếu nhập theo thứ tự ngày lập (mới nhất trước)
        
        public static DataTable GetPhieuNhapOrdered()
        {
            var schema = LoadSchemaContext();
            string sql = schema.HasPhieuNhapCol("NgayLap")
                ? "SELECT * FROM PhieuNhap ORDER BY NgayLap DESC"
                : "SELECT * FROM PhieuNhap ORDER BY MaPN DESC";
            return DbHelper.GetData(sql);
        }

    
        /// Lấy chi tiết phiếu nhập kèm tên sản phẩm và đơn vị tính
        
        public static DataTable GetChiTietByMaPN(string chiTietTableName, string maPN)
        {
            try
            {
                DataTable spSchema = ProductDAL.GetSchemaTop0();
                bool hasTenSP = spSchema != null && spSchema.Columns.Contains("TenSP");
                bool hasDVT = spSchema != null && spSchema.Columns.Contains("DVT");
                bool hasDonViTinh = spSchema != null && spSchema.Columns.Contains("DonViTinh");

                string tenSPExpr = hasTenSP ? "sp.TenSP" : "CAST('' AS NVARCHAR(255)) AS TenSP";
                string dvtExpr;
                if (hasDonViTinh && hasDVT)
                    dvtExpr = "COALESCE(sp.DonViTinh, sp.DVT) AS DonViTinh";
                else if (hasDonViTinh)
                    dvtExpr = "sp.DonViTinh AS DonViTinh";
                else if (hasDVT)
                    dvtExpr = "sp.DVT AS DonViTinh";
                else
                    dvtExpr = "CAST('' AS NVARCHAR(50)) AS DonViTinh";

                return DbHelper.GetData(
                    "SELECT ct.*, " + tenSPExpr + ", " + dvtExpr + " " +
                    "FROM " + chiTietTableName + " ct " +
                    "LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP " +
                    "WHERE ct.MaPN = @MaPN",
                    new[] { new SqlParameter("@MaPN", maPN) });
            }
            catch
            {
                return DbHelper.GetData(
                    "SELECT * FROM " + chiTietTableName + " WHERE MaPN = @MaPN",
                    new[] { new SqlParameter("@MaPN", maPN) });
            }
        }

    
        /// Lấy tất cả mã phiếu nhập
        
        public static DataTable GetAllMaPN()
        {
            return DbHelper.GetData("SELECT MaPN FROM PhieuNhap");
        }

    
        /// Lưu phiếu nhập cùng chi tiết, có hỗ trợ transaction
        
        public static void SavePhieuNhapAndChiTiet(
            PhieuNhapSchemaContext ctx,
            string maPN,
            DateTime ngayLap,
            string maNV,
            string maNCC,
            string maSP,
            int soLuong,
            decimal donGia,
            decimal chietKhau,
            DateTime hanSD,
            string colSoLuong,
            string colDonGia,
            bool hasCK,
            string colHSD,
            bool hasHSD)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (ctx.HasPhieuNhapCol("MaPN"))
                        {
                            using (SqlCommand cmdExists = new SqlCommand("SELECT 1 FROM PhieuNhap WHERE MaPN = @MaPN", conn, tran))
                            {
                                cmdExists.Parameters.AddWithValue("@MaPN", maPN);
                                bool exists = cmdExists.ExecuteScalar() != null;

                                if (!exists)
                                {
                                    string sql = "INSERT INTO PhieuNhap(MaPN, NgayLap, MaNV, MaNCC) VALUES(@MaPN, @NgayLap, @MaNV, @MaNCC)";
                                    if (!ctx.HasPhieuNhapCol("NgayLap"))
                                        sql = "INSERT INTO PhieuNhap(MaPN, MaNV, MaNCC) VALUES(@MaPN, @MaNV, @MaNCC)";

                                    using (SqlCommand cmdIns = new SqlCommand(sql, conn, tran))
                                    {
                                        cmdIns.Parameters.AddWithValue("@MaPN", maPN);
                                        if (ctx.HasPhieuNhapCol("NgayLap")) cmdIns.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                        cmdIns.Parameters.AddWithValue("@MaNV", maNV);
                                        cmdIns.Parameters.AddWithValue("@MaNCC", maNCC);
                                        cmdIns.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    string sql = "UPDATE PhieuNhap SET NgayLap = @NgayLap, MaNV = @MaNV, MaNCC = @MaNCC WHERE MaPN = @MaPN";
                                    if (!ctx.HasPhieuNhapCol("NgayLap"))
                                        sql = "UPDATE PhieuNhap SET MaNV = @MaNV, MaNCC = @MaNCC WHERE MaPN = @MaPN";

                                    using (SqlCommand cmdUpd = new SqlCommand(sql, conn, tran))
                                    {
                                        cmdUpd.Parameters.AddWithValue("@MaPN", maPN);
                                        if (ctx.HasPhieuNhapCol("NgayLap")) cmdUpd.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                        cmdUpd.Parameters.AddWithValue("@MaNV", maNV);
                                        cmdUpd.Parameters.AddWithValue("@MaNCC", maNCC);
                                        cmdUpd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                            throw new Exception("Không tìm thấy bảng chi tiết phiếu nhập trong CSDL.");

                        if (!ctx.HasChiTietCol("MaPN") || !ctx.HasChiTietCol("MaSP"))
                            throw new Exception("Bảng chi tiết phiếu nhập thiếu cột MaPN/MaSP.");

                        using (SqlCommand cmdExistsCT = new SqlCommand("SELECT 1 FROM " + ctx.ChiTietTableName + " WHERE MaPN = @MaPN AND MaSP = @MaSP", conn, tran))
                        {
                            cmdExistsCT.Parameters.AddWithValue("@MaPN", maPN);
                            cmdExistsCT.Parameters.AddWithValue("@MaSP", maSP);
                            bool existsCT = cmdExistsCT.ExecuteScalar() != null;

                            if (existsCT)
                            {
                                using (SqlCommand cmdGetOld = new SqlCommand("SELECT " + colSoLuong + " FROM " + ctx.ChiTietTableName + " WHERE MaPN = @MaPN AND MaSP = @MaSP", conn, tran))
                                {
                                    cmdGetOld.Parameters.AddWithValue("@MaPN", maPN);
                                    cmdGetOld.Parameters.AddWithValue("@MaSP", maSP);
                                    object oldVal = cmdGetOld.ExecuteScalar();
                                    if (oldVal != null && oldVal != DBNull.Value)
                                        ProductDAL.AdjustStock(conn, tran, maSP, -Convert.ToInt32(oldVal));
                                }
                            }

                            if (!existsCT)
                            {
                                var cols = new System.Collections.Generic.List<string> { "MaPN", "MaSP", colSoLuong, colDonGia };
                                if (hasCK) cols.Add("ChietKhau");
                                if (hasHSD && !string.IsNullOrWhiteSpace(colHSD)) cols.Add(colHSD);

                                var vals = new System.Collections.Generic.List<string>();
                                foreach (string c in cols) vals.Add("@" + c);

                                string sql = "INSERT INTO " + ctx.ChiTietTableName + "(" + string.Join(", ", cols) + ") VALUES(" + string.Join(", ", vals) + ")";
                                using (SqlCommand cmdInsCT = new SqlCommand(sql, conn, tran))
                                {
                                    cmdInsCT.Parameters.AddWithValue("@MaPN", maPN);
                                    cmdInsCT.Parameters.AddWithValue("@MaSP", maSP);
                                    cmdInsCT.Parameters.AddWithValue("@" + colSoLuong, soLuong);
                                    cmdInsCT.Parameters.AddWithValue("@" + colDonGia, donGia);
                                    if (hasCK) cmdInsCT.Parameters.AddWithValue("@ChietKhau", chietKhau);
                                    if (hasHSD && !string.IsNullOrWhiteSpace(colHSD)) cmdInsCT.Parameters.AddWithValue("@" + colHSD, hanSD.Date);
                                    cmdInsCT.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                var sets = new System.Collections.Generic.List<string> { colSoLuong + " = @" + colSoLuong, colDonGia + " = @" + colDonGia };
                                if (hasCK) sets.Add("ChietKhau = @ChietKhau");
                                if (hasHSD && !string.IsNullOrWhiteSpace(colHSD)) sets.Add(colHSD + " = @" + colHSD);

                                string sql = "UPDATE " + ctx.ChiTietTableName + " SET " + string.Join(", ", sets) + " WHERE MaPN = @MaPN AND MaSP = @MaSP";
                                using (SqlCommand cmdUpdCT = new SqlCommand(sql, conn, tran))
                                {
                                    cmdUpdCT.Parameters.AddWithValue("@MaPN", maPN);
                                    cmdUpdCT.Parameters.AddWithValue("@MaSP", maSP);
                                    cmdUpdCT.Parameters.AddWithValue("@" + colSoLuong, soLuong);
                                    cmdUpdCT.Parameters.AddWithValue("@" + colDonGia, donGia);
                                    if (hasCK) cmdUpdCT.Parameters.AddWithValue("@ChietKhau", chietKhau);
                                    if (hasHSD && !string.IsNullOrWhiteSpace(colHSD)) cmdUpdCT.Parameters.AddWithValue("@" + colHSD, hanSD.Date);
                                    cmdUpdCT.ExecuteNonQuery();
                                }
                            }

                            ProductDAL.AdjustStock(conn, tran, maSP, soLuong);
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

    
        /// Lưu phiếu nhập và danh sách chi tiết từ DataTable, có hỗ trợ transaction
        
        public static void SavePhieuNhapWithChiTiet(
            PhieuNhapSchemaContext ctx,
            string maPN,
            DateTime ngayLap,
            string maNV,
            string maNCC,
            decimal chietKhau,
            DataTable dtChiTiet)
        {
            // --- Validate chi tiết schema ---
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                throw new Exception("Không tìm thấy bảng chi tiết phiếu nhập trong CSDL.");
            if (!ctx.HasChiTietCol("MaPN") || !ctx.HasChiTietCol("MaSP"))
                throw new Exception("Bảng chi tiết phiếu nhập thiếu cột MaPN/MaSP.");

            // --- Detect column names from actual DB schema (same pattern as existing SavePhieuNhapAndChiTiet) ---
            string FindChiTietCol(params string[] aliases)
            {
                if (ctx.ChiTietSchema == null) return null;
                foreach (DataColumn c in ctx.ChiTietSchema.Columns)
                {
                    string name = c.ColumnName?.Trim();
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    foreach (string a in aliases)
                        if (string.Equals(name, a, StringComparison.OrdinalIgnoreCase))
                            return c.ColumnName;
                }
                return null;
            }

            string FindSanPhamCol(params string[] aliases)
            {
                try
                {
                    DataTable schema = ProductDAL.GetSchemaTop0();
                    if (schema == null) return null;
                    foreach (DataColumn c in schema.Columns)
                    {
                        string name = c.ColumnName?.Trim();
                        if (string.IsNullOrWhiteSpace(name)) continue;
                        foreach (string a in aliases)
                            if (string.Equals(name, a, StringComparison.OrdinalIgnoreCase))
                                return c.ColumnName;
                    }
                }
                catch
                {
                }
                return null;
            }

            string colSL = FindChiTietCol("SoLuong", "SoLuongNhap", "SL");
            if (string.IsNullOrWhiteSpace(colSL))
                throw new Exception("Không xác định được cột Số lượng trong bảng chi tiết phiếu nhập.");

            string colDG = FindChiTietCol("DonGia", "GiaNhap", "DonGiaNhap", "Gia", "GiaMua");
            if (string.IsNullOrWhiteSpace(colDG))
                throw new Exception("Không xác định được cột Đơn giá trong bảng chi tiết phiếu nhập.");

            bool hasCK = !string.IsNullOrWhiteSpace(FindChiTietCol("ChietKhau"));
            string colHSD = FindChiTietCol("HanSuDung", "HSD");
            bool hasHSD = !string.IsNullOrWhiteSpace(colHSD);

            string colMaSP = FindSanPhamCol("MaSP");
            if (string.IsNullOrWhiteSpace(colMaSP))
                colMaSP = "MaSP";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // STEP 1: Insert or Update PHIEU_NHAP header (reuse same logic as existing method)
                        using (SqlCommand cmdExists = new SqlCommand(
                            "SELECT 1 FROM PhieuNhap WHERE MaPN = @MaPN", conn, tran))
                        {
                            cmdExists.Parameters.AddWithValue("@MaPN", maPN);
                            bool exists = cmdExists.ExecuteScalar() != null;

                            if (!exists)
                            {
                                string sql = ctx.HasPhieuNhapCol("NgayLap")
                                    ? "INSERT INTO PhieuNhap(MaPN,NgayLap,MaNV,MaNCC) VALUES(@MaPN,@NgayLap,@MaNV,@MaNCC)"
                                    : "INSERT INTO PhieuNhap(MaPN,MaNV,MaNCC) VALUES(@MaPN,@MaNV,@MaNCC)";
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                                    if (ctx.HasPhieuNhapCol("NgayLap"))
                                        cmd.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                                    cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Header exists: update it, then delete old chi tiết to re-insert
                                string sql = ctx.HasPhieuNhapCol("NgayLap")
                                    ? "UPDATE PhieuNhap SET NgayLap=@NgayLap,MaNV=@MaNV,MaNCC=@MaNCC WHERE MaPN=@MaPN"
                                    : "UPDATE PhieuNhap SET MaNV=@MaNV,MaNCC=@MaNCC WHERE MaPN=@MaPN";
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                                    if (ctx.HasPhieuNhapCol("NgayLap"))
                                        cmd.Parameters.AddWithValue("@NgayLap", ngayLap.Date);
                                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                                    cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                                    cmd.ExecuteNonQuery();
                                }
                                // Hoàn tác tồn kho của các chi tiết cũ trước khi xoá/reinsert
                                using (SqlCommand cmdOldCt = new SqlCommand(
                                    "SELECT " + colSL + ", MaSP FROM " + ctx.ChiTietTableName + " WHERE MaPN = @MaPN", conn, tran))
                                {
                                    cmdOldCt.Parameters.AddWithValue("@MaPN", maPN);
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
                                                ProductDAL.AdjustStock(conn, tran, oldMaSP, -oldSL);
                                        }
                                    }
                                }

                                // Delete old chi tiết rows for this phiếu
                                using (SqlCommand cmdDel = new SqlCommand(
                                    "DELETE FROM " + ctx.ChiTietTableName + " WHERE MaPN = @MaPN", conn, tran))
                                {
                                    cmdDel.Parameters.AddWithValue("@MaPN", maPN);
                                    cmdDel.ExecuteNonQuery();
                                }
                            }
                        }

                        // STEP 2: Insert each row from dtChiTiet into CT table
                        // dtChiTiet columns: MaSP, TenSP, DonViTinh, SoLuong, DonGia, HanSuDung, ChietKhau, ThanhTien
                        // Map dtChiTiet column "SoLuong" → colSL, "DonGia" → colDG (actual DB col names)
                        decimal tongTien = 0;

                        var insertCols = new System.Collections.Generic.List<string> { "MaPN", "MaSP", colSL, colDG };
                        if (hasCK) insertCols.Add("ChietKhau");
                        if (hasHSD) insertCols.Add(colHSD);

                        var insertParams = new System.Collections.Generic.List<string>();
                        foreach (string c in insertCols) insertParams.Add("@" + c);

                        string insertSql = "INSERT INTO " + ctx.ChiTietTableName
                            + "(" + string.Join(",", insertCols) + ")"
                            + " VALUES(" + string.Join(",", insertParams) + ")";

                        foreach (DataRow row in dtChiTiet.Rows)
                        {
                            string maSP = row["MaSP"]?.ToString();
                            if (string.IsNullOrWhiteSpace(maSP)) continue;

                            int sl = Convert.ToInt32(row["SoLuong"]);
                            decimal dg = Convert.ToDecimal(row["DonGia"]);
                            decimal ck = 0;
                            if (dtChiTiet.Columns.Contains("ChietKhau"))
                                decimal.TryParse(row["ChietKhau"]?.ToString(), out ck);

                            DateTime hsd = DateTime.Now;
                            if (dtChiTiet.Columns.Contains("HanSuDung") && row["HanSuDung"] != DBNull.Value)
                                hsd = Convert.ToDateTime(row["HanSuDung"]);

                            decimal thanhTien = sl * dg;
                            tongTien += thanhTien;

                            using (SqlCommand cmdIns = new SqlCommand(insertSql, conn, tran))
                            {
                                cmdIns.Parameters.AddWithValue("@MaPN", maPN);
                                cmdIns.Parameters.AddWithValue("@MaSP", maSP);
                                cmdIns.Parameters.AddWithValue("@" + colSL, sl);
                                cmdIns.Parameters.AddWithValue("@" + colDG, dg);
                                if (hasCK) cmdIns.Parameters.AddWithValue("@ChietKhau", ck);
                                if (hasHSD) cmdIns.Parameters.AddWithValue("@" + colHSD, hsd.Date);
                                cmdIns.ExecuteNonQuery();
                            }

                            ProductDAL.AdjustStock(conn, tran, maSP, sl);
                        }

                        // STEP 3: Update TongTien on header if column exists
                        decimal canTra = tongTien - chietKhau;
                        if (canTra < 0) canTra = 0;
                        if (ctx.HasPhieuNhapCol("TongTien"))
                        {
                            using (SqlCommand cmdTong = new SqlCommand(
                                "UPDATE PhieuNhap SET TongTien = @TongTien WHERE MaPN = @MaPN", conn, tran))
                            {
                                cmdTong.Parameters.AddWithValue("@TongTien", canTra);
                                cmdTong.Parameters.AddWithValue("@MaPN", maPN);
                                cmdTong.ExecuteNonQuery();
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

    
        /// Xóa phiếu nhập và các chi tiết liên quan
        
        public static void DeletePhieuNhapAndChiTiet(PhieuNhapSchemaContext ctx, string maPN)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (ctx.ChiTietSchema != null && ctx.ChiTietSchema.Columns.Count > 0 && ctx.HasChiTietCol("MaPN"))
                        {
                            string colSL = ctx.HasChiTietCol("SoLuong") ? "SoLuong" : (ctx.HasChiTietCol("SoLuongNhap") ? "SoLuongNhap" : (ctx.HasChiTietCol("SL") ? "SL" : null));
                            if (!string.IsNullOrWhiteSpace(colSL))
                            {
                                using (SqlCommand cmdOldCt = new SqlCommand("SELECT MaSP, " + colSL + " FROM " + ctx.ChiTietTableName + " WHERE MaPN = @MaPN", conn, tran))
                                {
                                    cmdOldCt.Parameters.AddWithValue("@MaPN", maPN);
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
                                                ProductDAL.AdjustStock(conn, tran, oldMaSP, -oldSL);
                                        }
                                    }
                                }
                            }

                            using (SqlCommand cmdDelCT = new SqlCommand("DELETE FROM " + ctx.ChiTietTableName + " WHERE MaPN = @MaPN", conn, tran))
                            {
                                cmdDelCT.Parameters.AddWithValue("@MaPN", maPN);
                                cmdDelCT.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmdDelPN = new SqlCommand("DELETE FROM PhieuNhap WHERE MaPN = @MaPN", conn, tran))
                        {
                            cmdDelPN.Parameters.AddWithValue("@MaPN", maPN);
                            cmdDelPN.ExecuteNonQuery();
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
