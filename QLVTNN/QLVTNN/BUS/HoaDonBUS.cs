using System;
using System.Collections.Generic;
using System.Data;
using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    public static class HoaDonBUS
    {
        public static HoaDonSchemaContext LoadSchemaContext()
        {
            return HoaDonDAL.LoadSchemaContext();
        }

        public static string GenerateNextMaHD()
        {
            try
            {
                DataTable dt = HoaDonDAL.GetAllMaHD();
                var used = new HashSet<int>();
                foreach (DataRow r in dt.Rows)
                {
                    string s = r[0]?.ToString() ?? "";
                    if (s.StartsWith("HD", StringComparison.OrdinalIgnoreCase))
                        s = s.Substring(2);

                    if (int.TryParse(s, out int n) && n > 0)
                        used.Add(n);
                }

                int next = 1;
                while (used.Contains(next))
                    next++;

                return "HD" + next.ToString("D3");
            }
            catch
            {
                return "HD001";
            }
        }

        public static DataTable GetChiTietHistory(HoaDonSchemaContext ctx)
        {
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                return null;
            return HoaDonDAL.GetChiTietHistoryJoined(ctx.ChiTietTableName);
        }

        public static DataTable GetChiTietWithNgayLap(HoaDonSchemaContext ctx)
        {
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                return null;
            if (!ctx.HasChiTietCol("MaHD"))
                return null;
            return HoaDonDAL.GetChiTietWithNgayLap(ctx.ChiTietTableName);
        }

        public static DataTable GetChiTietByMaHD(HoaDonSchemaContext ctx, string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD) || ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                return null;
            if (!ctx.HasChiTietCol("MaHD"))
                return null;
            return HoaDonDAL.GetChiTietByMaHD(ctx.ChiTietTableName, maHD);
        }

        public static DataTable GetHoaDonHistoryOrdered()
        {
            return HoaDonDAL.GetHoaDonOrderedByNgayLap();
        }

        public static DataTable GetCongNoKhachHang()
        {
            return HoaDonDAL.GetCongNoKhachHang();
        }

        public static void UpdateTienKhachTra(string maHD, decimal tienKhachTra)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new ArgumentException("Mã hóa đơn không hợp lệ.");
            if (tienKhachTra < 0)
                throw new ArgumentException("Tiền khách trả không hợp lệ.");
            HoaDonDAL.UpdateTienKhachTra(maHD, tienKhachTra);
        }

        public static DataTable GetPrintHeader(HoaDonSchemaContext ctx, string maHD)
        {
            return HoaDonDAL.GetPrintHeader(maHD, ctx.HasHoaDonCol("NgayLap"));
        }

        public static DataTable GetPrintDetail(HoaDonSchemaContext ctx, string maHD)
        {
            return HoaDonDAL.GetPrintDetail(ctx.ChiTietTableName, maHD);
        }

        public static decimal ParseDiscountAmount(string raw, decimal tongTien)
        {
            raw = (raw ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw) || tongTien <= 0)
                return 0;

            if (raw.EndsWith("%", StringComparison.Ordinal))
            {
                string p = raw.Substring(0, raw.Length - 1).Trim();
                if (decimal.TryParse(p, out decimal percent))
                {
                    if (percent < 0) percent = 0;
                    return tongTien * percent / 100m;
                }
                return 0;
            }

            if (!decimal.TryParse(raw, out decimal value))
                return 0;

            if (value < 0) value = 0;
            return value;
        }

        public static decimal ParseDiscountPercent(string raw)
        {
            raw = (raw ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw))
                return 0;

            if (raw.EndsWith("%", StringComparison.Ordinal))
                raw = raw.Substring(0, raw.Length - 1).Trim();

            if (!decimal.TryParse(raw, out decimal percent))
                return 0;

            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            return percent;
        }

        public static void SaveInvoice(
            HoaDonSchemaContext ctx,
            string maHD,
            DateTime ngayLap,
            string maNV,
            string maKH,
            string maSP,
            int soLuong,
            decimal donGia,
            string giamGiaRaw)
        {
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                throw new Exception("Không tìm thấy bảng chi tiết hóa đơn trong CSDL.");

            if (!ctx.HasChiTietCol("MaHD") || !ctx.HasChiTietCol("MaSP"))
                throw new Exception("Bảng chi tiết hóa đơn thiếu cột MaHD/MaSP.");

            string colSoLuong = ctx.HasChiTietCol("SoLuong") ? "SoLuong" : (ctx.HasChiTietCol("SL") ? "SL" : (ctx.HasChiTietCol("SoLuongBan") ? "SoLuongBan" : null));
            string colDonGia = ctx.HasChiTietCol("DonGia") ? "DonGia" :
                (ctx.HasChiTietCol("DonGiaBan") ? "DonGiaBan" : (ctx.HasChiTietCol("GiaBan") ? "GiaBan" : (ctx.HasChiTietCol("DonGiaSP") ? "DonGiaSP" : null)));
            if (string.IsNullOrWhiteSpace(colSoLuong) || string.IsNullOrWhiteSpace(colDonGia))
                throw new Exception("Không xác định được cột Số lượng/Đơn giá trong bảng chi tiết hóa đơn.");

            string colChietKhau = ctx.HasChiTietCol("ChietKhauSP") ? "ChietKhauSP" :
                (ctx.HasChiTietCol("ChietKhau") ? "ChietKhau" : (ctx.HasChiTietCol("GiamGia") ? "GiamGia" : null));
            bool hasChietKhau = !string.IsNullOrWhiteSpace(colChietKhau);

            string colThanhTien = ctx.HasChiTietCol("ThanhTien") ? "ThanhTien" : (ctx.HasChiTietCol("ThanhTienSP") ? "ThanhTienSP" : null);
            bool hasThanhTien = !string.IsNullOrWhiteSpace(colThanhTien) && !HoaDonDAL.IsComputedColumn(ctx.ChiTietTableName, colThanhTien);

            decimal giamGiaPercent = ParseDiscountPercent(giamGiaRaw);
            decimal tongTien = soLuong * donGia;
            decimal giamGiaTien = ParseDiscountAmount(giamGiaRaw, tongTien);
            decimal thanhTien = tongTien - giamGiaTien;
            if (thanhTien < 0) thanhTien = 0;

            HoaDonDAL.SaveHoaDonAndChiTiet(
                ctx,
                maHD,
                ngayLap,
                maNV,
                maKH,
                maSP,
                soLuong,
                donGia,
                giamGiaPercent,
                giamGiaTien,
                thanhTien,
                colSoLuong,
                colDonGia,
                colChietKhau,
                hasChietKhau,
                null,
                false);
        }

        public static void SaveInvoiceWithChiTiet(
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
            if (string.IsNullOrWhiteSpace(maHD))
                throw new ArgumentException("Mã hóa đơn không hợp lệ.");
            if (string.IsNullOrWhiteSpace(maNV))
                throw new ArgumentException("Mã nhân viên không được để trống.");
            if (string.IsNullOrWhiteSpace(maKH))
                throw new ArgumentException("Mã khách hàng không được để trống.");
            if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
                throw new ArgumentException("Hóa đơn phải có ít nhất 1 sản phẩm.");

            HoaDonDAL.SaveHoaDonWithChiTiet(ctx, maHD, ngayLap, maNV, maKH, giamGiaRaw, khachCanTra, tienKhachTra, dtChiTiet);
        }

        public static void DeleteInvoice(HoaDonSchemaContext ctx, string maHD)
        {
            HoaDonDAL.DeleteHoaDonAndChiTiet(ctx, maHD);
        }
    }
}
