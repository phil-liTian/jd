using Mc.Custom.Entity;
using Mc.Mall.Code;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Web;


namespace Mc.Custom.MP.WebSite.Util
{

    public class ExcelUtil
    {
        private static void SetValue(PropertyInfo propertyInfo, object entity, string value)
        {
            var propertyName = propertyInfo.PropertyType.Name;
            object tempValue;
            switch (propertyName)
            {
                case "String":
                    tempValue = value;
                    break;
                default:
                    tempValue = propertyInfo.PropertyType.GetMethod("Parse", new[] { typeof(string) }).Invoke(null, new[] { value });
                    break;
            }
            //switch (propertyName)
            //{
            //    case "DateTime":
            //    case "Byte":
            //    case "Int16":
            //    case "Int32":
            //    case "Int64":
            //    case "Single":
            //    case "Double":
            //    case "Boolean":
            //    default:
            //        break;
            //}
            propertyInfo.SetValue(entity, tempValue);
        }
    }

    public class ExportUtil
    {
        public static MemoryStream CreateTemplate(List<sheetDetail> sheetDetails)
        {
            if (sheetDetails == null || sheetDetails.Count == 0)
            {
                throw new Exception("必须传入需要初始化的sheetdetail");
            }
            var workbook = new XSSFWorkbook();
            sheetDetails.ForEach(sheetdetail =>
            {
                if (sheetdetail.Fields == null || sheetdetail.Fields.Count == 0)
                {
                    return;
                }
                ISheet sheet = null;
                if (!string.IsNullOrEmpty(sheetdetail.sheetName))
                {
                    sheet = workbook.CreateSheet(sheetdetail.sheetName);
                }
                else
                {
                    sheet = workbook.CreateSheet();
                }
                var headerRow = sheet.CreateRow(0);
                var index = 0;
                sheetdetail.Fields.ForEach(column =>
                {
                    headerRow.CreateCell(index).SetCellValue(column);
                    index++;
                });
                if (sheetdetail.defaultval != null && sheetdetail.defaultval.Count > 0)
                {

                    sheetdetail.defaultval.ForEach(val =>
                    {
                        if (!string.IsNullOrEmpty(val.cellVal))
                        {
                            var row = sheet.GetRow(val.X);
                            if (row == null)
                            {
                                row = sheet.CreateRow(val.X);
                            }
                            var cell = row.GetCell(val.Y);
                            if (cell == null)
                            {
                                cell = row.CreateCell(val.Y);
                            }
                            cell.SetCellValue(val.cellVal);
                        }
                    });
                }

            });


            var memoryStream = new MemoryStream();
            workbook.Write(memoryStream);
            return memoryStream;
        }

        
        public MemoryStream Export(DataTable table)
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

        public void Export(DataTable table, Stream stream)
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

            workbook.Write(stream);
        }

        public MemoryStream Export(DataTable table, int startRow = 0, int endRow = 0, int cell = 0, bool isFirstRowSum = false, int firstRowSum = 0)
        {
            var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet();
            ICellStyle cellStyle = workbook.CreateCellStyle();
            //设置单元格的样式：水平对齐居中
            cellStyle.Alignment = HorizontalAlignment.Center;
            cellStyle.VerticalAlignment = VerticalAlignment.Center;
            cellStyle.WrapText = true;
            int cellWith = 20 * 256;
            //表头
            var headerRow = sheet.CreateRow(0);
            foreach (DataColumn column in table.Columns)
            {
                var headCell = headerRow.CreateCell(column.Ordinal);
                headCell.SetCellValue(column.ColumnName);
                headerRow.Height = 20 * 20;
                headCell.CellStyle = cellStyle;
                sheet.SetColumnWidth(column.Ordinal, cellWith);
            }

            foreach (DataRow row in table.Rows)
            {
                if (isFirstRowSum && firstRowSum == table.Rows.IndexOf(row))
                {
                    var dataRow = sheet.CreateRow(table.Rows.IndexOf(row) + 1);
                    dataRow.Height = 20 * 20;
                    foreach (DataColumn column in table.Columns)
                    {
                        var sumCell = dataRow.CreateCell(column.Ordinal);
                        sumCell.SetCellValue(row[column].ToString());
                        sumCell.CellStyle = cellStyle;
                        sheet.SetColumnWidth(column.Ordinal, cellWith);
                    }
                    CellRangeAddress region = new CellRangeAddress(firstRowSum + 1, firstRowSum + 1, 0, 2);
                    sheet.AddMergedRegion(region);
                }
                else
                {
                    var dataRow = sheet.CreateRow(table.Rows.IndexOf(row) + 1);
                    dataRow.Height = 20 * 20;
                    foreach (DataColumn column in table.Columns)
                    {
                        var cellCon = dataRow.CreateCell(column.Ordinal);
                        cellCon.SetCellValue(row[column].ToString());
                        cellCon.CellStyle = cellStyle;
                        sheet.SetColumnWidth(column.Ordinal, cellWith);
                    }
                }
            }
            List<MergeRowsCells> mergeRowsCells = new List<MergeRowsCells>();
            SheetMergeRowsCells(sheet, mergeRowsCells, startRow, endRow, cell);
            if (mergeRowsCells.Count > 0)
            {
                foreach (var item in mergeRowsCells)
                {
                    CellRangeAddress region = new CellRangeAddress(item.StartRows, item.StartRows + item.EndRows, item.CellIndex, item.CellIndex);
                    sheet.AddMergedRegion(region);
                }
            }
            var memoryStream = new MemoryStream();
            workbook.Write(memoryStream);
            return memoryStream;
        }

        /// <summary>
        /// 计算需要合并的行和单元格
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="mergeRowsCells"></param>
        /// <param name="startRow"></param>
        /// <param name="endRow"></param>
        /// <param name="startCell"></param>
        /// <returns></returns>
        public ISheet SheetMergeRowsCells(ISheet sheet, List<MergeRowsCells> mergeRowsCells, int startRow = 0, int endRow = 0, int startCell = 0)
        {
            if (startCell > sheet.GetRow(startRow).Cells.Count)
            {
                return sheet;
            }
            if (endRow == 0)
            {
                endRow = sheet.LastRowNum - 1;
            }
            int mergeRows = 0;//需合并行数
            for (int i = startRow; i < endRow; i++)
            {
                for (int t = i + 1; t < endRow + 1; t++)
                {
                    if (sheet.GetRow(i).GetCell(startCell).StringCellValue == sheet.GetRow(t).GetCell(startCell).StringCellValue)
                    {
                        mergeRows++;
                    }
                }
                if (mergeRows > 0)
                {
                    mergeRowsCells.Add(new MergeRowsCells()
                    {
                        StartRows = i,
                        EndRows = mergeRows,
                        CellIndex = startCell
                    });
                    //下一列
                    SheetMergeRowsCells(sheet, mergeRowsCells, i, i + mergeRows, startCell + 1);

                    i = i + mergeRows;
                    mergeRows = 0;
                }
            }
            return sheet;
        }

        /// <summary>
        /// Excel转换成DataSet（.xlsx/.xls）
        /// </summary>
        /// <param name="filePath">Excel文件路径</param>
        /// <param name="strMsg"></param>
        /// <returns></returns>
        public static ISheet ExcelToSheet(Stream stream, string fileType, out string strMsg)
        {
            try
            {
                strMsg = "";
                int sheetNumber = 0;
                if (fileType == ".xlsx")
                {
                    // 2007版本
                    XSSFWorkbook workbook = new XSSFWorkbook(stream);
                    sheetNumber = workbook.NumberOfSheets;
                    for (int i = 0; i < sheetNumber; i++)
                    {
                        string sheetName = workbook.GetSheetName(i);
                        return workbook.GetSheet(sheetName);
                    }
                }
                else if (fileType == ".xls")
                {
                    // 2003版本
                    HSSFWorkbook workbook = new HSSFWorkbook(stream);
                    sheetNumber = workbook.NumberOfSheets;
                    for (int i = 0; i < sheetNumber; i++)
                    {
                        string sheetName = workbook.GetSheetName(i);
                        return workbook.GetSheet(sheetName);
                    }
                }
            }
            catch (Exception ex)
            {
                strMsg = ex.Message;
            }
            return null;
        }

        private static bool DelQuota(string str)
        {
            return new string[]
            {
                "\"",
                ",",
                ";",
                "|",
                "'",
                "`",
                ":"
            }.Any(new Func<string, bool>(str.Contains));
        }

        public static string SaveStream(HttpServerUtilityBase Server, MemoryStream stream, string fileName)
        {
            string basePath = Server.MapPath("~/Temp/download/");
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }
            var path = basePath + fileName;

            using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                stream.WriteTo(fileStream);
            }
            return path;
        }
    }

    public class MergeRowsCells
    {
        public int StartRows { get; set; }
        public int EndRows { get; set; }
        public int CellIndex { get; set; }
    }
    public class sheetDetail
    {
        public List<string> Fields { get; set; }
        public List<excelCell> defaultval { get; set; }
        public string sheetName { get; set; }
    }
    public class excelCell
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string cellVal { get; set; }
    }

    public enum ExcelType
    {
        xlsx = 0,
        xls = 1
    }

    public class BaseCustomException : Exception
    {
        public BaseCustomException() : base()
        {

        }
        public BaseCustomException(string message) : base(message: message)
        {

        }
        public BaseCustomException(string message, Exception innerException) : base(message, innerException)
        {

        }
    }
}
