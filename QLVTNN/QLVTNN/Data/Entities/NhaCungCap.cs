using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    // Thực thể nhà cung cấp ánh xạ vào bảng NhaCungCap
    [Table("NhaCungCap")]
    public class NhaCungCap
    {
        // Khóa chính của nhà cung cấp
        [Key]
        [StringLength(20)]
        public string MaNCC { get; set; }

        // Tên nhà cung cấp
        [StringLength(200)]
        public string TenNCC { get; set; }

        // Số điện thoại liên hệ
        [StringLength(50)]
        public string DienThoai { get; set; }

        // Địa chỉ nhà cung cấp
        [StringLength(300)]
        public string DiaChi { get; set; }
    }
}
