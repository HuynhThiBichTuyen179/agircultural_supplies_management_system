using System;
using System.Data;

namespace QLVTNN.GUI
{
    internal static class ReportDataHelper
    {
        public static string GetFirstColumn(DataTable dt, params string[] candidates)
        {
            if (dt == null)
                return null;
            foreach (string c in candidates)
                if (dt.Columns.Contains(c))
                    return c;
            return null;
        }

        public static bool TryGetCellDateTime(DataRow row, string columnName, out DateTime value)
        {
            value = default;
            if (row == null || string.IsNullOrWhiteSpace(columnName) || !row.Table.Columns.Contains(columnName))
                return false;
            object raw = row[columnName];
            if (raw == null || raw == DBNull.Value)
                return false;
            if (raw is DateTime dt)
            {
                value = dt;
                return true;
            }
            return DateTime.TryParse(raw.ToString(), out value);
        }
    }
}
