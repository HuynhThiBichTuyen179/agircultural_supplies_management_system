using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using QLVTNN.DTO;

namespace QLVTNN.DAL
{
    public static class CongNoNccDAL
    {
        private static readonly BindingList<CongNoNccDTO> _dsCongNo = new BindingList<CongNoNccDTO>();
        private static readonly object _sync = new object();

        public static BindingList<CongNoNccDTO> GetData() => _dsCongNo;

        public static object SyncRoot => _sync;

        
        /// Truy vấn tổng tiền đã chi cho một phiếu nhập từ bảng PhieuChiNo trong DB.
        
        private static decimal GetTienChiDaTra(string maPN)
        {
            try
            {
                DataTable dt = DbHelper.GetData(
                    @"SELECT ISNULL(SUM(SoTienChi), 0) AS TongChi FROM PhieuChiNo WHERE MaPN = @MaPN",
                    new[] { new System.Data.SqlClient.SqlParameter("@MaPN", maPN) });
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["TongChi"] != DBNull.Value)
                    return Convert.ToDecimal(dt.Rows[0]["TongChi"]);
            }
            catch { }
            return 0;
        }

        
        /// Truy vấn thông tin nhân viên và ngày chi gần nhất cho một phiếu nhập.
        
        private static (string MaNV, string TenNV, DateTime NgayChi) GetLastPaymentInfo(string maPN)
        {
            try
            {
                DataTable dt = DbHelper.GetData(
                    @"SELECT TOP 1 pc.MaNV, nv.TenNV, pc.NgayChi
                      FROM PhieuChiNo pc
                      LEFT JOIN NhanVien nv ON pc.MaNV = nv.MaNV
                      WHERE pc.MaPN = @MaPN
                      ORDER BY pc.NgayChi DESC",
                    new[] { new System.Data.SqlClient.SqlParameter("@MaPN", maPN) });
                if (dt != null && dt.Rows.Count > 0)
                {
                    string maNV = dt.Rows[0]["MaNV"]?.ToString() ?? string.Empty;
                    string tenNV = dt.Rows[0]["TenNV"]?.ToString() ?? string.Empty;
                    DateTime ngayChi = dt.Rows[0]["NgayChi"] != DBNull.Value
                        ? Convert.ToDateTime(dt.Rows[0]["NgayChi"])
                        : DateTime.MinValue;
                    return (maNV, tenNV, ngayChi);
                }
            }
            catch { }
            return (string.Empty, string.Empty, DateTime.MinValue);
        }

        public static void AddOrUpdateAutoFromNhapHang(string maNCC, string tenNCC, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN)) return;

            // Luôn đọc TienChi từ DB để đảm bảo đúng dù app restart
            decimal tienChiDB = GetTienChiDaTra(maPN);
            decimal tienNoFinal = congNo < 0 ? 0 : congNo;

            lock (_sync)
            {
                CongNoNccDTO row = _dsCongNo.FirstOrDefault(x => string.Equals(x.MaPN, maPN, StringComparison.OrdinalIgnoreCase));
                if (row == null)
                {
                    // Nếu đã có chi thì lấy thông tin NV và ngày chi từ DB
                    string maNVFinal = maNV, tenNVFinal = tenNV;
                    DateTime ngayChiFinal = DateTime.Now;
                    if (tienChiDB > 0)
                    {
                        var lastPayment = GetLastPaymentInfo(maPN);
                        if (!string.IsNullOrWhiteSpace(lastPayment.MaNV))
                        {
                            maNVFinal = lastPayment.MaNV;
                            tenNVFinal = lastPayment.TenNV;
                        }
                        if (lastPayment.NgayChi != DateTime.MinValue)
                            ngayChiFinal = lastPayment.NgayChi;
                    }

                    _dsCongNo.Add(new CongNoNccDTO
                    {
                        MaPN = maPN,
                        MaPC = maPN,
                        MaNCC = maNCC,
                        TenNCC = tenNCC,
                        DienThoai = dienThoai,
                        DiaChi = diaChi,
                        MaNV = maNVFinal,
                        TenNV = tenNVFinal,
                        TienNo = tienNoFinal,
                        TienChi = tienChiDB,
                        ConLai = Math.Max(0, tienNoFinal - tienChiDB),
                        NgayChi = ngayChiFinal,
                        GhiChu = string.Empty,
                        LichSuChi = string.Empty
                    });
                }
                else
                {
                    row.MaNCC = maNCC; row.TenNCC = tenNCC; row.DienThoai = dienThoai; row.DiaChi = diaChi;
                    row.TienNo = tienNoFinal;
                    // Luôn sync TienChi từ DB để tránh lệch sau restart
                    row.TienChi = tienChiDB;
                    row.ConLai = Math.Max(0, tienNoFinal - tienChiDB);
                    // Chỉ cập nhật MaNV/TenNV nếu có chi thực tế
                    if (tienChiDB > 0 && !string.IsNullOrWhiteSpace(maNV))
                    {
                        row.MaNV = maNV;
                        row.TenNV = tenNV;
                    }
                }
            }
        }

        public static DataTable GetLichSuChiByNCC(string maNCC)
        {
            string sql = string.IsNullOrWhiteSpace(maNCC)
                ? @"SELECT pc.MaPhieuChi, pc.NgayChi, pc.MaNCC, ncc.TenNCC,
                           ncc.DienThoai, ncc.DiaChi, pc.MaNV, nv.TenNV,
                           pc.SoTienChi, pc.MaPN, pc.GhiChu
                    FROM PhieuChiNo pc
                    JOIN NhaCungCap ncc ON pc.MaNCC = ncc.MaNCC
                    JOIN NhanVien nv ON pc.MaNV = nv.MaNV
                    ORDER BY pc.NgayChi DESC"
                : @"SELECT pc.MaPhieuChi, pc.NgayChi, pc.MaNCC, ncc.TenNCC,
                           ncc.DienThoai, ncc.DiaChi, pc.MaNV, nv.TenNV,
                           pc.SoTienChi, pc.MaPN, pc.GhiChu
                    FROM PhieuChiNo pc
                    JOIN NhaCungCap ncc ON pc.MaNCC = ncc.MaNCC
                    JOIN NhanVien nv ON pc.MaNV = nv.MaNV
                    WHERE pc.MaNCC = @maNCC
                    ORDER BY pc.NgayChi DESC";

            var parameters = string.IsNullOrWhiteSpace(maNCC)
                ? null
                : new[] { new System.Data.SqlClient.SqlParameter("@maNCC", maNCC) };

            return DbHelper.GetData(sql, parameters);
        }

        public static void InsertAndUpdatePhieuNhap(string maPhieuChi, DateTime ngayChi,
            string maNCC, string maNV, decimal soTienChi, string ghiChu, string maPN)
        {
            using (var conn = new System.Data.SqlClient.SqlConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new System.Data.SqlClient.SqlCommand(
                            @"INSERT INTO PhieuChiNo(MaPhieuChi, NgayChi, MaNCC, MaNV, SoTienChi, GhiChu, MaPN)
                              VALUES(@MaPhieuChi, @NgayChi, @MaNCC, @MaNV, @SoTienChi, @GhiChu, @MaPN)",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPhieuChi", maPhieuChi);
                            cmd.Parameters.AddWithValue("@NgayChi", ngayChi);
                            cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                            cmd.Parameters.AddWithValue("@MaNV", maNV);
                            cmd.Parameters.AddWithValue("@SoTienChi", soTienChi);
                            cmd.Parameters.AddWithValue("@GhiChu",
                                string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu);
                            cmd.Parameters.AddWithValue("@MaPN", maPN);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd2 = new System.Data.SqlClient.SqlCommand(
                            @"UPDATE PhieuNhap
                              SET TienTraNCC = ISNULL(TienTraNCC, 0) + @SoTienChi
                              WHERE MaPN = @MaPN",
                            conn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@SoTienChi", soTienChi);
                            cmd2.Parameters.AddWithValue("@MaPN", maPN);
                            cmd2.ExecuteNonQuery();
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