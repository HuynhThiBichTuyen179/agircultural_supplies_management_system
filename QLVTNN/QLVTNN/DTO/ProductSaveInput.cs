using System;

namespace QLVTNN.DTO
{
    // Chứa dữ liệu nhập từ form sản phẩm để phục vụ lưu hoặc cập nhật
    public class ProductSaveInput
    {
        // Đang thêm mới hay chỉnh sửa
        public bool IsAdding { get; set; }
        // Mã sản phẩm
        public string MaSP { get; set; }
        // Tên sản phẩm
        public string TenSP { get; set; }
        // Mã nhà cung cấp
        public string MaNCC { get; set; }
        // Đơn vị tính
        public string DVT { get; set; }
        // Giá nhập dạng text từ giao diện
        public string GiaNhapText { get; set; }
        // Giá bán dạng text từ giao diện
        public string GiaBanText { get; set; }
        // Hạn sử dụng
        public DateTime HanSuDung { get; set; }
        // Mô tả sản phẩm
        public string MoTa { get; set; }
        // Giá trị đang chọn ở combobox loại sản phẩm
        public string LoaiSPComboText { get; set; }
        // Tồn kho dạng text từ giao diện
        public string TonKhoText { get; set; }
    }
}
