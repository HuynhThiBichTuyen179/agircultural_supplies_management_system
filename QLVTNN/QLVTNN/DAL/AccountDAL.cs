using System.Data;
using System.Linq;
using QLVTNN.Data;
using QLVTNN.Data.Entities;

namespace QLVTNN.DAL
{
    ///  
    /// AccountDAL - Truy cập dữ liệu tài khoản người dùng
    
    public static class AccountDAL
    {
        ///  
        /// Lấy danh sách tài khoản kèm tên nhân viên
        
        public static DataTable SelectListWithTenNV()
        {
            using (var db = EfDb.Create())
            {
                return EfDataTableHelper.ToDataTable(
                    from t in db.TaiKhoan
                    join n in db.NhanVien on t.MaNV equals n.MaNV into gj
                    from n in gj.DefaultIfEmpty()
                    orderby t.TenTK
                    select new
                    {
                        t.TenTK,
                        t.MatKhau,
                        t.Quyen,
                        t.MaNV,
                        TenNV = n != null ? n.TenNV : null
                    });
            }
        }

        ///  
        /// Tìm kiếm tài khoản theo tên nhân viên hoặc tên tài khoản
        
        public static DataTable SearchByTenNVOrTenTK(string keyword)
        {
            using (var db = EfDb.Create())
            {
                return EfDataTableHelper.ToDataTable(
                    from t in db.TaiKhoan
                    join n in db.NhanVien on t.MaNV equals n.MaNV into gj
                    from n in gj.DefaultIfEmpty()
                    where (n != null && n.TenNV.Contains(keyword)) || t.TenTK.Contains(keyword)
                    orderby t.TenTK
                    select new
                    {
                        t.TenTK,
                        t.MatKhau,
                        t.Quyen,
                        t.MaNV,
                        TenNV = n != null ? n.TenNV : null
                    });
            }
        }

        ///  
        /// Kiểm tra sự tồn tại của nhân viên trong hệ thống
        
        public static bool NhanVienExists(string maNV)
        {
            using (var db = EfDb.Create())
                return db.NhanVien.Any(n => n.MaNV == maNV);
        }

        ///  
        /// Kiểm tra sự tồn tại của tên tài khoản trong hệ thống
        
        public static bool TenTKExists(string tenTK)
        {
            using (var db = EfDb.Create())
                return db.TaiKhoan.Any(t => t.TenTK == tenTK);
        }

        ///  
        /// Thêm mới tài khoản vào hệ thống
        
        public static void Insert(string tenTK, string matKhau, string quyen, string maNV)
        {
            using (var db = EfDb.Create())
            {
                db.TaiKhoan.Add(new TaiKhoan
                {
                    TenTK = tenTK,
                    MatKhau = matKhau,
                    Quyen = quyen,
                    MaNV = maNV
                });
                db.SaveChanges();
            }
        }

        /// Cập nhật thông tin tài khoản trong hệ thống
        
        public static void Update(string tenTK, string matKhau, string quyen, string maNV)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.TaiKhoan.Find(tenTK);
                if (entity == null)
                    throw new System.Exception("Không tìm thấy tài khoản.");
                entity.MatKhau = matKhau;
                entity.Quyen = quyen;
                entity.MaNV = maNV;
                db.SaveChanges();
            }
        }

       
        /// Xóa bỏ tài khoản khỏi hệ thống
        
        public static void Delete(string tenTK)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.TaiKhoan.Find(tenTK);
                if (entity != null)
                {
                    db.TaiKhoan.Remove(entity);
                    db.SaveChanges();
                }
            }
        }
    }
}
