using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    // Thực thể nhân viên ánh xạ vào bảng NhanVien
    [Table("NhanVien")]
    public class NhanVien
    {
        // Khóa chính của nhân viên
        [Key]
        [StringLength(20)]
        public string MaNV { get; set; }

        // Tên nhân viên
        [StringLength(200)]
        public string TenNV { get; set; }

        // Số điện thoại liên hệ
        [StringLength(50)]
        public string DienThoai { get; set; }

        // Địa chỉ nhân viên
        [StringLength(300)]
        public string DiaChi { get; set; }
    }
}
