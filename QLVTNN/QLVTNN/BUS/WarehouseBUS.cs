using System.Data;
using QLVTNN.DAL;

namespace QLVTNN.BUS
{
    ///  Kho: dữ liệu hiển thị theo schema động (SELECT *) — trả về DataTable qua tầng BUS để không gọi DAL từ Form. 
    public static class WarehouseBUS
    {
        public static DataTable GetDistinctMaSPForCombo()
        {
            return WarehouseDAL.SelectDistinctMaSPFromSanPham();
        }

        public static DataTable GetInventoryDisplay(string maSP)
        {
            try
            {
                return WarehouseDAL.TrySelectKhoHang(maSP);
            }
            catch
            {
                return WarehouseDAL.TrySelectSanPham(maSP);
            }
        }
        /// Lấy số lượng tồn kho của một sản phẩm. Trả về -1 nếu không xác định được.
        public static int GetSoLuongTon(string maSP)
            => WarehouseDAL.GetSoLuongTon(maSP);
    }
}