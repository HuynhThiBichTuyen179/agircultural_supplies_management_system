using System;
using System.Collections.Generic;
using System.Data;
using QLVTNN.DAL;
using QLVTNN.Data.Entities;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    public static class CongNoKhBUS
    {
        private static readonly List<CongNoKhDTO> _items = new List<CongNoKhDTO>();
        private static readonly object _syncRoot = new object();

        public static void AddAutoFromBanHang(string maKH, string tenKH, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maHD)
        {
            lock (_syncRoot)
            {
                if (_items.Exists(x => string.Equals(x.MaHD, maHD, StringComparison.OrdinalIgnoreCase)))
                    return;

                _items.Add(new CongNoKhDTO
                {
                    MaPT = Guid.NewGuid().ToString("N"),
                    MaHD = maHD,
                    MaKH = maKH,
                    TenKH = tenKH,
                    DienThoai = dienThoai,
                    DiaChi = diaChi,
                    MaNV = maNV,
                    TenNV = tenNV,
                    NgayThu = DateTime.Now,
                    TienNo = congNo,
                    TienThu = 0m,
                    ConLai = congNo,
                    GhiChu = string.Empty
                });
            }
        }

        public static void LoadCongNoFromHoaDonHistory()
        {
            lock (_syncRoot)
            {
                if (_items.Count > 0)
                    return;

                DataTable dt = HoaDonDAL.GetCongNoKhachHang();
                foreach (DataRow row in dt.Rows)
                {
                    decimal conNo = row.Table.Columns.Contains("ConNo") && row["ConNo"] != DBNull.Value
                        ? Convert.ToDecimal(row["ConNo"])
                        : 0m;

                    _items.Add(new CongNoKhDTO
                    {
                        MaPT = row.Table.Columns.Contains("MaPT") ? row["MaPT"]?.ToString() : string.Empty,
                        MaHD = row.Table.Columns.Contains("MaHD") ? row["MaHD"]?.ToString() : string.Empty,
                        MaKH = row.Table.Columns.Contains("MaKH") ? row["MaKH"]?.ToString() : string.Empty,
                        TenKH = row.Table.Columns.Contains("TenKH") ? row["TenKH"]?.ToString() : string.Empty,
                        DienThoai = row.Table.Columns.Contains("DienThoai") ? row["DienThoai"]?.ToString() : string.Empty,
                        DiaChi = row.Table.Columns.Contains("DiaChi") ? row["DiaChi"]?.ToString() : string.Empty,
                        MaNV = row.Table.Columns.Contains("MaNV") ? row["MaNV"]?.ToString() : string.Empty,
                        TenNV = row.Table.Columns.Contains("TenNV") ? row["TenNV"]?.ToString() : string.Empty,
                        NgayThu = row.Table.Columns.Contains("NgayLap") && row["NgayLap"] != DBNull.Value ? Convert.ToDateTime(row["NgayLap"]) : DateTime.Now,
                        TienNo = conNo,
                        TienThu = 0m,
                        ConLai = conNo,
                        GhiChu = row.Table.Columns.Contains("GhiChu") ? row["GhiChu"]?.ToString() : string.Empty
                    });
                }
            }
        }

        public static List<CongNoKhDTO> GetAllCongNo()
        {
            lock (_syncRoot)
            {
                return new List<CongNoKhDTO>(_items);
            }
        }

        public static void UpdateReceipt(CongNoKhDTO row, decimal tienThu, string maNV, string tenNV, DateTime ngayThu, string ghiChu)
        {
            if (row == null) throw new ArgumentNullException(nameof(row));
            if (tienThu <= 0) throw new ArgumentException("Số tiền thu phải lớn hơn 0.");

            lock (_syncRoot)
            {
                row.TienThu = tienThu;
                row.ConLai = Math.Max(0m, row.TienNo - tienThu);
                row.MaNV = maNV;
                row.TenNV = tenNV;
                row.NgayThu = ngayThu;
                row.GhiChu = ghiChu;
            }
        }

        public static object SyncRoot => _syncRoot;
        public static List<CongNoKhDTO> GetData() => _items;
    }
}
