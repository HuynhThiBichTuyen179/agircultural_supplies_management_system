using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    public static class CongNoNccBUS
    {
        public static BindingList<CongNoNccDTO> GetAllCongNo() => CongNoNccDAL.GetData();

        public static BindingList<CongNoNccDTO> GetCongNoBySupplier(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC)) return CongNoNccDAL.GetData();
            return new BindingList<CongNoNccDTO>(CongNoNccDAL.GetData()
                .Where(x => string.Equals(x.MaNCC, maNCC, StringComparison.OrdinalIgnoreCase))
                .ToList());
        }

        public static void LoadCongNoFromPhieuNhapHistory()
        {
            try
            {
                var ctx = PhieuNhapBUS.LoadSchemaContext();
                DataTable dtPN = PhieuNhapBUS.GetPhieuNhapHistory();
                if (dtPN == null || dtPN.Rows.Count == 0)
                    return;

                foreach (DataRow pnRow in dtPN.Rows)
                {
                    string maPN = dtPN.Columns.Contains("MaPN") ? pnRow["MaPN"]?.ToString() : null;
                    if (string.IsNullOrWhiteSpace(maPN))
                        continue;

                    lock (CongNoNccDAL.SyncRoot)
                    {
                        if (CongNoNccDAL.GetData().Any(x => string.Equals(x.MaPN, maPN, StringComparison.OrdinalIgnoreCase)))
                            continue;
                    }


                    string maNCC = dtPN.Columns.Contains("MaNCC") ? pnRow["MaNCC"]?.ToString() : string.Empty;
                    string maNV = dtPN.Columns.Contains("MaNV") ? pnRow["MaNV"]?.ToString() : string.Empty;

                    string tenNCC = string.Empty;
                    string dienThoai = string.Empty;
                    string diaChi = string.Empty;
                    string tenNV = string.Empty;

                    try
                    {
                        var dtNCC = SupplierBUS.GetBindingTable();
                        var rNcc = dtNCC?.AsEnumerable().FirstOrDefault(r => string.Equals(r["MaNCC"]?.ToString(), maNCC, StringComparison.OrdinalIgnoreCase));
                        if (rNcc != null)
                        {
                            if (dtNCC.Columns.Contains("TenNCC")) tenNCC = rNcc["TenNCC"]?.ToString();
                            if (dtNCC.Columns.Contains("DienThoai")) dienThoai = rNcc["DienThoai"]?.ToString();
                            if (dtNCC.Columns.Contains("DiaChi")) diaChi = rNcc["DiaChi"]?.ToString();
                        }
                    }
                    catch { }

                    try
                    {
                        var dtNV = EmployeeBUS.GetBindingTable();
                        var rNv = dtNV?.AsEnumerable().FirstOrDefault(r => string.Equals(r["MaNV"]?.ToString(), maNV, StringComparison.OrdinalIgnoreCase));
                        if (rNv != null && dtNV.Columns.Contains("TenNV")) tenNV = rNv["TenNV"]?.ToString();
                    }
                    catch { }

                    decimal tienNo = 0;
                    if (dtPN.Columns.Contains("TongTien") && pnRow["TongTien"] != DBNull.Value)
                    {
                        decimal.TryParse(pnRow["TongTien"]?.ToString(), out tienNo);
                    }
                    else
                    {
                        DataTable dtCt = PhieuNhapBUS.GetChiTietByMaPN(ctx, maPN);
                        if (dtCt != null)
                        {
                            foreach (DataRow r in dtCt.Rows)
                            {
                                decimal sl = 0, dg = 0;
                                if (dtCt.Columns.Contains("SoLuong")) decimal.TryParse(r["SoLuong"]?.ToString(), out sl);
                                else if (dtCt.Columns.Contains("SoLuongNhap")) decimal.TryParse(r["SoLuongNhap"]?.ToString(), out sl);
                                else if (dtCt.Columns.Contains("SL")) decimal.TryParse(r["SL"]?.ToString(), out sl);

                                if (dtCt.Columns.Contains("DonGia")) decimal.TryParse(r["DonGia"]?.ToString(), out dg);
                                else if (dtCt.Columns.Contains("GiaNhap")) decimal.TryParse(r["GiaNhap"]?.ToString(), out dg);

                                tienNo += sl * dg;
                            }
                        }
                    }

                    CongNoNccDAL.AddOrUpdateAutoFromNhapHang(maNCC, tenNCC, dienThoai, diaChi, tienNo, maNV, tenNV, maPN);
                }
            }
            catch
            {
            }
        }
        public static System.Data.DataTable GetLichSuChiByNCC(string maNCC)
            => CongNoNccDAL.GetLichSuChiByNCC(maNCC);

        public static void SaveWithPhieuNhap(string maPhieuChi, DateTime ngayChi, string maNCC,
    string maNV, decimal soTienChi, string ghiChu, string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPhieuChi)) throw new ArgumentException("Mã phiếu chi không hợp lệ.");
            if (string.IsNullOrWhiteSpace(maNCC)) throw new ArgumentException("Mã nhà cung cấp không được để trống.");
            if (string.IsNullOrWhiteSpace(maNV)) throw new ArgumentException("Mã nhân viên không được để trống.");
            if (string.IsNullOrWhiteSpace(maPN)) throw new ArgumentException("Vui lòng chọn phiếu nhập.");
            if (soTienChi <= 0) throw new ArgumentException("Số tiền chi phải lớn hơn 0.");

            CongNoNccDAL.InsertAndUpdatePhieuNhap(maPhieuChi, ngayChi, maNCC, maNV, soTienChi, ghiChu, maPN);
        }
        public static void UpdatePayment(CongNoNccDTO row, decimal tienChi, string maNV, string tenNV, DateTime ngayChi, string ghiChu)
        {
            if (row == null) throw new ArgumentException("Dòng công nợ không hợp lệ.");
            if (tienChi <= 0) throw new ArgumentException("Số tiền chi phải lớn hơn 0.");
            if (row.TienChi + tienChi > row.TienNo) throw new ArgumentException("Tổng tiền chi không được vượt quá tiền nợ.");

            row.MaNV = maNV;
            row.TenNV = tenNV;
            row.TienChi += tienChi;
            row.ConLai = row.TienNo - row.TienChi;
            row.NgayChi = ngayChi;
            row.GhiChu = ghiChu;
        }

        public static void AddAutoFromNhapHang(string maNCC, string tenNCC, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maPN)
            => CongNoNccDAL.AddOrUpdateAutoFromNhapHang(maNCC, tenNCC, dienThoai, diaChi, congNo, maNV, tenNV, maPN);

        public static void AddAutoCongNoFromNhapHang(string maNCC, string tenNCC, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maPN)
            => AddAutoFromNhapHang(maNCC, tenNCC, dienThoai, diaChi, congNo, maNV, tenNV, maPN);
    }

    public static class CongNoNCCBUS
    {
        public static BindingList<CongNoNccDTO> GetAllCongNo() => CongNoNccBUS.GetAllCongNo();
        public static BindingList<CongNoNccDTO> GetCongNoBySupplier(string maNCC) => CongNoNccBUS.GetCongNoBySupplier(maNCC);
        public static void LoadCongNoFromPhieuNhapHistory() => CongNoNccBUS.LoadCongNoFromPhieuNhapHistory();
        public static void UpdatePayment(CongNoNccDTO row, decimal tienChi, string maNV, string tenNV, DateTime ngayChi, string ghiChu)
            => CongNoNccBUS.UpdatePayment(row, tienChi, maNV, tenNV, ngayChi, ghiChu);
        public static void AddAutoFromNhapHang(string maNCC, string tenNCC, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maPN)
            => CongNoNccBUS.AddAutoFromNhapHang(maNCC, tenNCC, dienThoai, diaChi, congNo, maNV, tenNV, maPN);
        public static void AddAutoCongNoFromNhapHang(string maNCC, string tenNCC, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maPN)
            => CongNoNccBUS.AddAutoCongNoFromNhapHang(maNCC, tenNCC, dienThoai, diaChi, congNo, maNV, tenNV, maPN);
    }
}