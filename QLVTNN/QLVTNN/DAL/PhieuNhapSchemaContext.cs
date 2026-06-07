using System.Data;

namespace QLVTNN.DAL
{
    public class PhieuNhapSchemaContext
    {
        public DataTable PhieuNhapSchema { get; set; }
        public DataTable ChiTietSchema { get; set; }
        public string ChiTietTableName { get; set; }

        public bool HasPhieuNhapCol(string col) => PhieuNhapSchema != null && PhieuNhapSchema.Columns.Contains(col);
        public bool HasChiTietCol(string col) => ChiTietSchema != null && ChiTietSchema.Columns.Contains(col);
    }
}
