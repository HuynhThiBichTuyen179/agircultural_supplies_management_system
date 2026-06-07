using QLVTNN.Data;
using QLVTNN.Data.Entities;
using QLVTNN.DTO;
using System;
using System.Data;
using System.Linq;

namespace QLVTNN.DAL
{
    /// CustomerDAL - Quản lý dữ liệu khách hàng
    
    public static class CustomerDAL
    {
        /// Lấy danh sách khách hàng, có thể tìm kiếm theo tên
        
        public static DataTable SelectList(string keyword = null)
        {
            using (var db = EfDb.Create())
            {
                IQueryable<KhachHang> q = db.KhachHang;
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim();
                    q = q.Where(k => k.TenKH.Contains(kw));
                }

                return EfDataTableHelper.ToDataTable(q
                    .OrderBy(k => k.MaKH)
                    .Select(k => new { k.MaKH, k.TenKH, k.DienThoai, k.DiaChi })
                    .ToList());
            }
        }

        /// Kiểm tra mã khách hàng có tồn tại không
        
        public static bool ExistsMaKH(string maKH)
        {
            using (var db = EfDb.Create())
                return db.KhachHang.Any(k => k.MaKH == maKH);
        }

        /// Thêm khách hàng mới

        public static void Insert(KhachHang c)
        {
            using (var db = EfDb.Create())
            {
                db.KhachHang.Add(c);
                db.SaveChanges();
            }
        }

        /// Cập nhật thông tin khách hàng

        public static void Update(KhachHang c)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.KhachHang.Find(c.MaKH);
                if (entity == null) throw new Exception("Không tìm thấy khách hàng.");
                entity.TenKH = c.TenKH;
                entity.DienThoai = c.DienThoai ?? "";
                entity.DiaChi = c.DiaChi ?? "";
                db.SaveChanges();
            }
        }

        /// Xóa khách hàng

        public static void Delete(string maKH)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.KhachHang.Find(maKH);
                if (entity != null)
                {
                    db.KhachHang.Remove(entity);
                    db.SaveChanges();
                }
            }
        }

        /// Kiểm tra khách hàng có hóa đơn liên quan không
        
        public static bool HasRelatedHoaDon(string maKH)
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT TOP 1 1 AS X FROM HoaDon WHERE MaKH = @MaKH",
                    new[] { new System.Data.SqlClient.SqlParameter("@MaKH", maKH) }).Rows.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool HasRelatedPhieuThuNo(string maKH)
        {
            using (var db = EfDb.Create())
                return db.PhieuThuNo.Any(p => p.MaKH == maKH);
        }
    }
}
