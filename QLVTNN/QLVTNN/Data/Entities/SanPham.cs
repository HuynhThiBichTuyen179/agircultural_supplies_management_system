using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    // Thực thể sản phẩm ánh xạ vào bảng SanPham
    [Table("SanPham")]
    public class SanPham
    {
        // Mã sản phẩm, dùng làm khóa chính
        [Key]
        [StringLength(20)]
        public string MaSP { get; set; }

        // Tên sản phẩm
        [StringLength(200)]
        public string TenSP { get; set; }

        // Mã nhà cung cấp liên kết tới sản phẩm
        [StringLength(20)]
        public string MaNCC { get; set; }

        // Đơn vị tính của sản phẩm
        [StringLength(50)]
        public string DVT { get; set; }

        // Giá nhập hiện tại
        public decimal? GiaNhap { get; set; }

        // Giá bán hiện tại
        public decimal? GiaBan { get; set; }

        // Hạn sử dụng nếu sản phẩm có quản lý theo ngày
        public DateTime? HanSuDung { get; set; }

        // Mô tả ngắn về sản phẩm
        [StringLength(500)]
        public string MoTa { get; set; }

        // Nhóm hoặc loại sản phẩm
        [StringLength(100)]
        public string LoaiSP { get; set; }

        // Số lượng tồn kho
        public int? TonKho { get; set; }
    }
}
