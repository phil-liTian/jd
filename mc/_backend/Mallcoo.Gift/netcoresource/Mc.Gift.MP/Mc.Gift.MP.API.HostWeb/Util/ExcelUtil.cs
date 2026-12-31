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


        /// <summary>
        /// 流式导出 Excel，直接写文件，不占用 MemoryStream
        /// </summary>
        /// <param name="table">数据表</param>
        /// <param name="filePath">目标文件路径（.xlsx）</param>
        public static void ExportExcelToFile(DataTable table, string filePath)
        {
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            using var workbook = new XSSFWorkbook();   // ← 增加 using
            var sheet = workbook.CreateSheet();

            // 1. 写表头
            var headerRow = sheet.CreateRow(0);
            foreach (DataColumn col in table.Columns)
                headerRow.CreateCell(col.Ordinal).SetCellValue(col.ColumnName);

            // 2. 逐行写数据
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var dataRow = sheet.CreateRow(i + 1);
                var srcRow = table.Rows[i];
                for (int j = 0; j < table.Columns.Count; j++)
                    dataRow.CreateCell(j).SetCellValue(srcRow[j]?.ToString());
            }

            workbook.Write(fs);   // 把内容刷到磁盘
            // 不需要 MemoryStream，fs 自动释放
        }
    }
}
