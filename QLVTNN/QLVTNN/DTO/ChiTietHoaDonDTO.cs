using System;

namespace QLVTNN.DTO
{
    public class ChiTietHoaDonDTO
    {
        public string MaHD { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public void TinhThanhTien()
        {
            ThanhTien = SoLuong * DonGia;
        }
    }
}
