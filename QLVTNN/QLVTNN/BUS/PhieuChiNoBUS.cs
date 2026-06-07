using System;
using System.Data;
using QLVTNN.DAL;

namespace QLVTNN.BUS
{
    public static class PhieuChiNoBUS
    {
        public static DataTable GetAll() => PhieuChiNoDAL.GetAll();
        public static DataTable GetAllMa() => PhieuChiNoDAL.GetAllMa();

        public static string GenerateNextMa()
        {
            try
            {
                DataTable dt = GetAllMa();
                int max = 0;
                foreach (DataRow r in dt.Rows)
                {
                    string s = r[0]?.ToString() ?? "";
                    if (s.StartsWith("PC", StringComparison.OrdinalIgnoreCase))
                        s = s.Substring(2);
                    if (int.TryParse(s, out int n) && n > max)
                        max = n;
                }
                return "PC" + (max + 1).ToString("D3");
            }
            catch
            {
                return "PC001";
            }
        }

        public static void Save(string maPhieuChi, DateTime ngayChi, string maNCC, string maNV, decimal soTienChi, string ghiChu)
        {
            if (string.IsNullOrWhiteSpace(maPhieuChi)) throw new ArgumentException("Mã phiếu chi không hợp lệ.");
            if (string.IsNullOrWhiteSpace(maNCC)) throw new ArgumentException("Mã nhà cung cấp không được để trống.");
            if (string.IsNullOrWhiteSpace(maNV)) throw new ArgumentException("Mã nhân viên không được để trống.");
            if (soTienChi <= 0) throw new ArgumentException("Số tiền chi phải lớn hơn 0.");
            PhieuChiNoDAL.Insert(maPhieuChi, ngayChi, maNCC, maNV, soTienChi, ghiChu);
        }
    }
}
