using System.Data;

namespace QLVTNN.DAL
{
    public class HoaDonSchemaContext
    {
        public DataTable HoaDonSchema { get; set; }
        public DataTable ChiTietSchema { get; set; }
        public string ChiTietTableName { get; set; }

        public bool HasHoaDonCol(string col) => HoaDonSchema != null && HoaDonSchema.Columns.Contains(col);
        public bool HasChiTietCol(string col) => ChiTietSchema != null && ChiTietSchema.Columns.Contains(col);
    }
}
