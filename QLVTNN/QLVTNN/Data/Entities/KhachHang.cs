using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    // Thực thể khách hàng ánh xạ vào bảng KhachHang
    [Table("KhachHang")]
    public class KhachHang
    {
        // Khóa chính của khách hàng
        [Key]
        [StringLength(20)]
        public string MaKH { get; set; }

        // Tên khách hàng để hiển thị và tìm kiếm
        [StringLength(200)]
        public string TenKH { get; set; }

        // Số điện thoại liên hệ
        [StringLength(50)]
        public string DienThoai { get; set; }

        // Địa chỉ khách hàng
        [StringLength(300)]
        public string DiaChi { get; set; }
    }
}
