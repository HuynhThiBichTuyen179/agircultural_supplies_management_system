using System.Data;
using System.Linq;
using QLVTNN.Data;
using QLVTNN.Data.Entities;

namespace QLVTNN.DAL
{

    /// EmployeeDAL - Quản lý dữ liệu nhân viên
    
    public static class EmployeeDAL
    {
    
        /// Lấy danh sách tất cả nhân viên
        
        public static DataTable SelectList()
        {
            using (var db = EfDb.Create())
            {
                return EfDataTableHelper.ToDataTable(db.NhanVien
                    .OrderBy(n => n.MaNV)
                    .Select(n => new { n.MaNV, n.TenNV, n.DienThoai, n.DiaChi })
                    .ToList());
            }
        }

    
        /// Lấy tài khoản của nhân viên theo mã nhân viên
        
        public static DataTable GetTaiKhoanByMaNV(string maNV)
        {
            using (var db = EfDb.Create())
            {
                return EfDataTableHelper.ToDataTable(db.TaiKhoan
                    .Where(t => t.MaNV == maNV)
                    .Select(t => new { TenTK = t.TenTK })
                    .ToList());
            }
        }

    
        /// Xóa nhân viên cùng với tài khoản liên quan
        
        public static void DeleteNhanVienAndTaiKhoan(string maNV)
        {
            using (var db = EfDb.Create())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var accounts = db.TaiKhoan.Where(t => t.MaNV == maNV).ToList();
                    if (accounts.Count > 0)
                        db.TaiKhoan.RemoveRange(accounts);

                    var nv = db.NhanVien.Find(maNV);
                    if (nv == null)
                        throw new System.Exception("Không tìm thấy nhân viên để xóa (dữ liệu có thể đã bị thay đổi).");

                    db.NhanVien.Remove(nv);
                    db.SaveChanges();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

    
        /// Kiểm tra mã nhân viên có tồn tại không
        
        public static bool ExistsMaNV(string maNV)
        {
            using (var db = EfDb.Create())
                return db.NhanVien.Any(n => n.MaNV == maNV);
        }

    
        /// Thêm nhân viên mới
        
        public static void Insert(string maNV, string tenNV, string dienThoai, string diaChi)
        {
            using (var db = EfDb.Create())
            {
                db.NhanVien.Add(new NhanVien
                {
                    MaNV = maNV,
                    TenNV = tenNV,
                    DienThoai = dienThoai ?? "",
                    DiaChi = diaChi ?? ""
                });
                db.SaveChanges();
            }
        }

    
        /// Cập nhật thông tin nhân viên
        
        public static void Update(string maNV, string tenNV, string dienThoai, string diaChi)
        {
            using (var db = EfDb.Create())
            {
                var entity = db.NhanVien.Find(maNV);
                if (entity == null)
                    throw new System.Exception("Không tìm thấy nhân viên.");
                entity.TenNV = tenNV;
                entity.DienThoai = dienThoai ?? "";
                entity.DiaChi = diaChi ?? "";
                db.SaveChanges();
            }
        }
    }
}
