using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite.Util
{
    public static class ExcelUtil
    {
        public static MemoryStream ExportExcel(this DataTable table)
        {
            var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet();

            var headerRow = sheet.CreateRow(0);
            foreach (DataColumn column in table.Columns)
            {
                headerRow.CreateCell(column.Ordinal).SetCellValue(column.ColumnName);
            }

            foreach (DataRow row in table.Rows)
            {
                var dataRow = sheet.CreateRow(table.Rows.IndexOf(row) + 1);
                foreach (DataColumn column in table.Columns)
                {
                    dataRow.CreateCell(column.Ordinal).SetCellValue(row[column].ToString());
                }
            }

            var memoryStream = new MemoryStream();
            workbook.Write(memoryStream);
            return memoryStream;
        }

    }
}