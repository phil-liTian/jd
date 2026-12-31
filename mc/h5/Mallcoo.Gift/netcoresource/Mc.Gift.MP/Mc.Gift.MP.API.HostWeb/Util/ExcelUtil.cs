using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using System.Text;
using System.Web;

namespace Mc.Gift.MP.API.HostWeb.Util
{
    public class ExcelUtil
    {
        public static HSSFWorkbook ExportWorkbook(DataTable table)
        {
            var workbook = new HSSFWorkbook();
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

            return workbook;
        }
        /// <summary>
        /// 表头加粗(礼品列表导出)
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public static HSSFWorkbook ExportWorkbookByHeaderRowBold(DataTable table)
        {
            var workbook = new HSSFWorkbook();
            var sheet = workbook.CreateSheet();

            var headerRow = sheet.CreateRow(0);

            #region 表头加粗样式
            var headerStyle = workbook.CreateCellStyle();
            var f = workbook.CreateFont();
            f.Boldweight = (short)FontBoldWeight.Bold;
            f.FontName = "等线";
            f.FontHeightInPoints = 11;
            headerStyle.SetFont(f);
            #endregion

            #region 表头加粗样式
            var rowsStyle = workbook.CreateCellStyle();
            var rowsf = workbook.CreateFont();
            rowsf.FontName = "等线";
            rowsf.FontHeightInPoints = 11;
            rowsStyle.SetFont(rowsf);
            #endregion

            foreach (DataColumn column in table.Columns)
            {
                var headerCell = headerRow.CreateCell(column.Ordinal);
                headerCell.SetCellValue(column.ColumnName);
                headerCell.CellStyle = headerStyle;
                sheet.SetColumnWidth(column.Ordinal, (column.ColumnName.Length + 2) * 2 * 256);
            }

            foreach (DataRow row in table.Rows)
            {
                var dataRow = sheet.CreateRow(table.Rows.IndexOf(row) + 1);
                foreach (DataColumn column in table.Columns)
                {
                    var dataCell = dataRow.CreateCell(column.Ordinal);
                    dataCell.SetCellValue(row[column].ToString());
                    dataCell.CellStyle = rowsStyle;
                }
            }
            return workbook;
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public static MemoryStream ExportExcel(DataTable table)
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
