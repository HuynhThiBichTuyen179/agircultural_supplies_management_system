using System;

namespace QLVTNN.DTO
{
    // Thông tin sản phẩm dùng để trao đổi dữ liệu giữa các tầng
    public class ProductDTO
    {
        // Mã định danh sản phẩm
        public string MaSP { get; set; }
        
        // Tên hiển thị của sản phẩm
        public string TenSP { get; set; }
        
        // Loại hoặc nhóm sản phẩm
        public string LoaiSP { get; set; }
        
        // Mã nhà cung cấp của sản phẩm
        public string MaNCC { get; set; }
        
        // Đơn vị tính, ví dụ cái, kg, thùng
        public string DVT { get; set; }
        
        // Giá nhập hàng, có thể để trống nếu chưa có dữ liệu
        public decimal? GiaNhap { get; set; }
        
        // Giá bán ra cho khách hàng
        public decimal? GiaBan { get; set; }
        
        // Hạn sử dụng của sản phẩm, nếu có
        public DateTime? HanSuDung { get; set; }
        
        // Số lượng tồn kho hiện tại
        public int? SoLuongTon { get; set; }
        
        // Mô tả ngắn về sản phẩm
        public string MoTa { get; set; }
    }
}
