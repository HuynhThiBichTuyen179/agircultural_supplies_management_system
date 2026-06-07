using System.Data.Entity;
using QLVTNN.Data.Entities;

namespace QLVTNN.Data
{
    // DbContext của ứng dụng, gom các DbSet để làm việc với Entity Framework
    public class QlvtuDbContext : DbContext
    {
        // Khởi tạo context theo connection string QLVTNN và tắt lazy/proxy để dữ liệu rõ ràng hơn
        public QlvtuDbContext() : base("name=QLVTNN")
        {
            Configuration.ProxyCreationEnabled = false;
            Configuration.LazyLoadingEnabled = false;
        }

        // Bảng khách hàng
        public virtual DbSet<KhachHang> KhachHang { get; set; }
        // Bảng nhà cung cấp
        public virtual DbSet<NhaCungCap> NhaCungCap { get; set; }
        // Bảng nhân viên
        public virtual DbSet<NhanVien> NhanVien { get; set; }
        // Bảng tài khoản
        public virtual DbSet<TaiKhoan> TaiKhoan { get; set; }
        // Bảng sản phẩm
        public virtual DbSet<SanPham> SanPham { get; set; }
        // Bảng phiếu thu nợ khách hàng
        public virtual DbSet<PhieuThuNo> PhieuThuNo { get; set; }
        // Bảng phiếu chi nợ nhà cung cấp
        public virtual DbSet<PhieuChiNo> PhieuChiNo { get; set; }
        // Bảng chi tiết hóa đơn
        public virtual DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        // Bảng chi tiết phiếu nhập
        public virtual DbSet<ChiTietPhieuNhap> ChiTietPhieuNhap { get; set; }

        // Khai báo khóa chính ghép cho các bảng chi tiết
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChiTietHoaDon>().HasKey(x => new { x.MaHD, x.MaSP });
            modelBuilder.Entity<ChiTietPhieuNhap>().HasKey(x => new { x.MaPN, x.MaSP });
        }
    }
}
