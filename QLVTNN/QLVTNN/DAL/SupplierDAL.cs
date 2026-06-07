using QLVTNN.Data;
using QLVTNN.Data.Entities;
using QLVTNN.DTO;
using System;
using System.Data;
using System.Linq;

namespace QLVTNN.DAL
{
    ///  
    /// SupplierDAL - Quản lý dữ liệu nhà cung cấp
    
    public static class SupplierDAL
    {

        /// Lấy danh sách nhà cung cấp, có thể tìm kiếm theo tên
        
        public static DataTable SelectList(string keyword = null)
        {
            using (var db = EfDb.Create())
            {
                IQueryable<NhaCungCap> q = db.NhaCungCap;
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim();
                    q = q.Where(n => n.TenNCC.Contains(kw));
                }

                return EfDataTableHelper.ToDataTable(q
                    .OrderBy(n => n.MaNCC)
                    .Select(n => new { n.MaNCC, n.TenNCC, n.DienThoai, n.DiaChi })
                    .ToList());
            }
        }


        /// Kiểm tra mã nhà cung cấp có tồn tại không
        
        public static bool ExistsMaNCC(string maNCC)
        {
            using (var db = EfDb.Create())
                return db.NhaCungCap.Any(n => n.MaNCC == maNCC);
        }


        /// Thêm nhà cung cấp mới

        public static void Insert(NhaCungCap s)
        {
            using (var db = EfDb.Create())
            {
                db.NhaCungCap.Add(s);
                db.SaveChanges();
            }
        }


        /// Cập nhật thông tin nhà cung cấp

        public static void Update(NhaCungCap s)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.NhaCungCap.Find(s.MaNCC);
                if (entity == null) throw new Exception("Không tìm thấy nhà cung cấp.");
                entity.TenNCC = s.TenNCC;
                entity.DienThoai = s.DienThoai ?? "";
                entity.DiaChi = s.DiaChi ?? "";
                db.SaveChanges();
            }
        }


        /// Xóa nhà cung cấp

        public static void Delete(string maNCC)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.NhaCungCap.Find(maNCC);
                if (entity != null)
                {
                    db.NhaCungCap.Remove(entity);
                    db.SaveChanges();
                }
            }
        }


        /// Kiểm tra nhà cung cấp có sản phẩm liên quan không
        
        public static bool HasRelatedSanPham(string maNCC)
        {
            using (var db = EfDb.Create())
                return db.SanPham.Any(sp => sp.MaNCC == maNCC);
        }


        /// Kiểm tra nhà cung cấp có phiếu nhập liên quan không
        
        public static bool HasRelatedPhieuNhap(string maNCC)
        {
            try
            {
                return DbHelper.GetData(
                    "SELECT TOP 1 1 AS X FROM PhieuNhap WHERE MaNCC = @MaNCC",
                    new[] { new System.Data.SqlClient.SqlParameter("@MaNCC", maNCC) }).Rows.Count > 0;
            }
            catch
            {
                return false;
            }
        }


        /// Kiểm tra nhà cung cấp có phiếu chi nợ liên quan không
        
        public static bool HasRelatedPhieuChiNo(string maNCC)
        {
            using (var db = EfDb.Create())
                return db.PhieuChiNo.Any(p => p.MaNCC == maNCC);
        }
    }
}
