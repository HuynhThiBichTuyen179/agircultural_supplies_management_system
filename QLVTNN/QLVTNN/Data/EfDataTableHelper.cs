using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QLVTNN.Data
{
    internal static class EfDataTableHelper
    {
        public static DataTable ToDataTable<T>(IEnumerable<T> items)
        {
            var table = new DataTable();
            if (items == null)
                return table;

            var list = items as IList<T> ?? items.ToList();
            if (list.Count == 0)
                return table;

            var props = typeof(T).GetProperties();
            foreach (var p in props)
            {
                Type colType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                if (colType.IsEnum)
                    colType = Enum.GetUnderlyingType(colType);
                table.Columns.Add(p.Name, colType);
            }

            foreach (T item in list)
            {
                DataRow row = table.NewRow();
                foreach (var p in props)
                {
                    object val = p.GetValue(item, null);
                    row[p.Name] = val ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }
    }
}
