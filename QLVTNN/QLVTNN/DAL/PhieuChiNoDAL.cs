using System;
using System.Data;
using System.Linq;
using QLVTNN.Data;
using QLVTNN.Data.Entities;

namespace QLVTNN.DAL
{
    public static class PhieuChiNoDAL
    {
        public static DataTable GetAll()
        {
            using (var db = EfDb.Create())
            {
                return EfDataTableHelper.ToDataTable(db.PhieuChiNo
                    .OrderByDescending(p => p.NgayChi)
                    .ThenByDescending(p => p.MaPhieuChi)
                    .ToList());
            }
        }

        public static DataTable GetAllMa()
        {
            using (var db = EfDb.Create())
            {
                return EfDataTableHelper.ToDataTable(db.PhieuChiNo
                    .Select(p => new { p.MaPhieuChi })
                    .ToList());
            }
        }

        public static void Insert(string maPhieuChi, DateTime ngayChi, string maNCC, string maNV, decimal soTienChi, string ghiChu)
        {
            using (var db = EfDb.Create())
            {
                db.PhieuChiNo.Add(new PhieuChiNo
                {
                    MaPhieuChi = maPhieuChi,
                    NgayChi = ngayChi,
                    MaNCC = maNCC,
                    MaNV = maNV,
                    SoTienChi = soTienChi,
                    GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu
                });
                db.SaveChanges();
            }
        }

    }
}
