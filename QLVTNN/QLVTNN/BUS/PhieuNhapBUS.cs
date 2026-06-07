using System;
using System.Data;
using QLVTNN.DAL;

namespace QLVTNN.BUS
{
    public static class PhieuNhapBUS
    {
        public static PhieuNhapSchemaContext LoadSchemaContext()
        {
            return PhieuNhapDAL.LoadSchemaContext();
        }

        public static string GenerateNextMaPN()
        {
            try
            {
                DataTable dt = PhieuNhapDAL.GetAllMaPN();
                int max = 0;
                foreach (DataRow r in dt.Rows)
                {
                    string s = r[0]?.ToString() ?? "";
                    if (s.StartsWith("PN", StringComparison.OrdinalIgnoreCase))
                        s = s.Substring(2);
                    if (int.TryParse(s, out int n))
                        if (n > max) max = n;
                }
                return "PN" + (max + 1).ToString("D3");
            }
            catch
            {
                return "PN001";
            }
        }

        public static DataTable GetPhieuNhapHistory()
        {
            return PhieuNhapDAL.GetPhieuNhapOrdered();
        }

        public static DataTable GetChiTietByMaPN(PhieuNhapSchemaContext ctx, string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN) || ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                return null;
            if (!ctx.HasChiTietCol("MaPN"))
                return null;
            return PhieuNhapDAL.GetChiTietByMaPN(ctx.ChiTietTableName, maPN);
        }

        public static void SavePhieuNhap(
            PhieuNhapSchemaContext ctx,
            string maPN,
            DateTime ngayLap,
            string maNV,
            string maNCC,
            string maSP,
            int soLuong,
            decimal donGia,
            decimal chietKhau,
            DateTime hanSD)
        {
            if (ctx.ChiTietSchema == null || ctx.ChiTietSchema.Columns.Count == 0)
                throw new Exception("Không tìm thấy bảng chi tiết phiếu nhập trong CSDL.");

            if (!ctx.HasChiTietCol("MaPN") || !ctx.HasChiTietCol("MaSP"))
                throw new Exception("Bảng chi tiết phiếu nhập thiếu cột MaPN/MaSP.");

            string colSoLuong = ctx.HasChiTietCol("SoLuong") ? "SoLuong" : (ctx.HasChiTietCol("SoLuongNhap") ? "SoLuongNhap" : (ctx.HasChiTietCol("SL") ? "SL" : null));
            string colDonGia = ctx.HasChiTietCol("DonGia") ? "DonGia" : (ctx.HasChiTietCol("GiaNhap") ? "GiaNhap" : null);

            if (string.IsNullOrWhiteSpace(colSoLuong) || string.IsNullOrWhiteSpace(colDonGia))
                throw new Exception("Không xác định được cột Số lượng/Đơn giá trong bảng chi tiết phiếu nhập.");

            bool hasCK = ctx.HasChiTietCol("ChietKhau");
            string colHSD = ctx.HasChiTietCol("HanSuDung") ? "HanSuDung" : (ctx.HasChiTietCol("HSD") ? "HSD" : null);
            bool hasHSD = !string.IsNullOrWhiteSpace(colHSD);

            PhieuNhapDAL.SavePhieuNhapAndChiTiet(
                ctx,
                maPN,
                ngayLap,
                maNV,
                maNCC,
                maSP,
                soLuong,
                donGia,
                chietKhau,
                hanSD,
                colSoLuong,
                colDonGia,
                hasCK,
                colHSD,
                hasHSD);
        }

        public static void SavePhieuNhapWithChiTiet(
            PhieuNhapSchemaContext ctx,
            string maPN,
            DateTime ngayLap,
            string maNV,
            string maNCC,
            decimal chietKhau,
            DataTable dtChiTiet)
        {
            if (string.IsNullOrWhiteSpace(maPN))
                throw new ArgumentException("Mã phiếu nhập không được để trống.");
            if (string.IsNullOrWhiteSpace(maNV))
                throw new ArgumentException("Mã nhân viên không được để trống.");
            if (string.IsNullOrWhiteSpace(maNCC))
                throw new ArgumentException("Mã nhà cung cấp không được để trống.");
            if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
                throw new ArgumentException("Phiếu nhập phải có ít nhất 1 sản phẩm.");

            PhieuNhapDAL.SavePhieuNhapWithChiTiet(
                ctx, maPN, ngayLap, maNV, maNCC, chietKhau, dtChiTiet);
        }

        public static void DeletePhieuNhap(PhieuNhapSchemaContext ctx, string maPN)
        {
            PhieuNhapDAL.DeletePhieuNhapAndChiTiet(ctx, maPN);
        }
    }
}
