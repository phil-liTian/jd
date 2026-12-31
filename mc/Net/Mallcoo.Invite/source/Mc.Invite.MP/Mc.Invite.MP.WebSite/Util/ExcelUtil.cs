using ArxOne.MrAdvice;
using Mc.Invite.Entity;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using Mc.Mall.Code;
using NPOI.SS.Formula.Functions;

namespace Mc.Invite.MP.WebSite.Util
{

    public class ExcelUtil
    {
        /// <summary>
        /// 下载EXCEL
        /// </summary>
        /// <param name="Fname"></param>
        /// <param name="Printer"></param>
        public static void ExportFile(string Fname, string Printer)
        {
            System.Web.HttpContext.Current.Response.Charset = "gb2312";
            System.Web.HttpContext.Current.Response.ContentType = "application/vnd.ms-excel;charset=gb2312";
            //处理firefox文件名乱码问题
            if (System.Web.HttpContext.Current.Request.UserAgent.ToLower().IndexOf("firefox") > -1)
            {
                System.Web.HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=\"" + string.Format("{0}.xls", Fname) + "\"");
            }
            else
            {
                System.Web.HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(Fname + ".xls"));
            }
            System.Web.HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("GB2312");
            System.IO.StringWriter tw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter Hwriter = new System.Web.UI.HtmlTextWriter(tw);
            Hwriter.Write(Printer);
            System.Web.HttpContext.Current.Response.Write("<meta http-equiv='Content-Type' content='text/html;charset=gb2312'>\n" + tw.ToString());
            Hwriter.Flush();
            System.Web.HttpContext.Current.Response.Flush();
            Hwriter.Close();
            tw.Close();
            Hwriter = null;
            tw = null;
            System.Web.HttpContext.Current.Response.End();

        }

        //下载为XSL格式
        /// <summary>
        ///  生在Excel文件 
        /// </summary>
        /// <param name="data">DataTalbe</param>
        /// <param name="Title">下载文件名称、表名称</param>
        public static void ExportDownload(DataTable data, string Title)
        {

            //string[] Headers = System.Web.HttpContext.Current.Request.Form["ExportNames"].Split(',');
            if (data == null || data.Rows.Count <= 0)
            {
                System.Web.HttpContext.Current.Response.Write("<script>alert('抱歉！当前查询暂时没有相关数据！');history.back();</script>");
                System.Web.HttpContext.Current.Response.End();
            }
            string cols = "";
            for (int i = 0; i < data.Columns.Count; i++)
            {
                cols += "," + data.Columns[i].Caption.ToString();
            }
            if (cols.Length == 0)
            {
                return;
            }

            cols = cols.Substring(1);
            string[] Headers = cols.Split(',');



            StringBuilder Printer = new StringBuilder();
            //Printer.Append("<table border='1' width='100%'><tr height='40'><td align='center' colspan='" + (Headers.Length + 1) + "'>" + Title + "</td></tr><tr><td>序号</td>");
            Printer.Append("<table border='1' width='100%'><tr>");
            for (int i = 0; i < Headers.Length; i++)
            {
                Printer.Append("<td>" + Headers[i].ToString() + "</td>");
            }
            Printer.Append("</tr>");
            int j = 1;
            foreach (DataRow dr in data.Rows)
            {
                // Printer.Append("<tr><td>" + j.ToString() + "</td>"); 不显示序号
                j++;
                for (int i = 0; i < Headers.Length; i++)
                {
                    string sField = dr[i].ToString();
                    string _FieldType = data.Columns[i].DataType.ToString();
                    if (_FieldType == "System.Decimal" || _FieldType == "System.Int16")
                    {
                        Printer.Append("<td >" + sField + "</td>");
                    }
                    else if (_FieldType == "System.DateTime")
                    {
                        Printer.Append("<td style='vnd.ms-excel.numberformat:yyyy-M-dd'>" + sField + "</td>");
                    }
                    else
                    {
                        Printer.Append("<td style='vnd.ms-excel.numberformat:@'>" + sField + "</td>");
                    }
                }
                Printer.Append("</tr>");
            }
            Printer.Append("</table>");
            data.Dispose();
            data = null;
            ExportFile(Title, Printer.ToString());
        }


        /// <summary>
        /// 将excel中的数据导入到DataTable中
        /// </summary>
        /// <param name="fileName">文件地址</param>
        /// <param name="sheetName">excel工作薄sheet的名称</param>
        /// <param name="isFirstRowColumn">第一行是否是DataTable的列名</param>
        /// <returns>返回的DataTable</returns>
        public static DataTable ExcelToDataTable(Stream stream, string sheetName = null, bool isFirstRowColumn = false, ExcelType excelType = ExcelType.xlsx)
        {
            IWorkbook workbook = null;
            DataTable dataTable = new DataTable();
            DataTable result;
            try
            {
                //stream.Seek(0, SeekOrigin.Begin);
                stream.Position = 0;
                if (excelType == ExcelType.xlsx)
                {
                    workbook = new XSSFWorkbook(stream);
                }
                else if (excelType == ExcelType.xls)
                {
                    workbook = new HSSFWorkbook(stream);
                }
                ISheet sheet;
                if (sheetName != null)
                {
                    sheet = workbook.GetSheet(sheetName);
                    if (sheet == null)
                    {
                        sheet = workbook.GetSheetAt(0);
                    }
                }
                else
                {
                    sheet = workbook.GetSheetAt(0);
                }
                if (sheet != null)
                {
                    IRow row = sheet.GetRow(0);
                    int lastCellNum = (int)row.LastCellNum;
                    int num;
                    if (isFirstRowColumn)
                    {
                        for (int i = (int)row.FirstCellNum; i < lastCellNum; i++)
                        {
                            ICell cell = row.GetCell(i);
                            if (cell != null)
                            {
                                string stringCellValue = cell.StringCellValue;
                                if (stringCellValue != null)
                                {
                                    DataColumn column = new DataColumn(stringCellValue);
                                    dataTable.Columns.Add(column);
                                }
                            }
                        }
                        num = sheet.FirstRowNum + 1;
                    }
                    else
                    {
                        num = sheet.FirstRowNum;
                    }
                    int lastRowNum = sheet.LastRowNum;
                    if (!isFirstRowColumn && lastCellNum > 0)
                    {
                        for (var index = 0; index < lastCellNum; index++)
                        {
                            DataColumn column2 = new DataColumn(index.ToString());
                            dataTable.Columns.Add(column2);
                        }
                    }
                    for (int j = num; j <= lastRowNum; j++)
                    {
                        IRow row2 = sheet.GetRow(j);
                        if (row2 != null)
                        {
                            DataRow dataRow = dataTable.NewRow();
                            for (int k = (int)row2.FirstCellNum; k < lastCellNum; k++)
                            {
                                if (row2.GetCell(k) != null)
                                {
                                    if (row2.GetCell(k).CellType == CellType.Numeric)
                                    {
                                        dataRow[k] = row2.GetCell(k).NumericCellValue;
                                    }
                                    else
                                    {
                                        dataRow[k] = row2.GetCell(k).ToString();
                                    }
                                }
                            }
                            dataTable.Rows.Add(dataRow);
                        }
                    }
                }
                result = dataTable;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                result = null;
            }
            finally
            {
                stream.Close();
            }
            return result;
        }
    }

    public class ExportUtil
    {
        private static Dictionary<Type, Metadata> CacheMetadata = new Dictionary<Type, Metadata>();
        internal class Metadata
        {
            public PropertyInfo[] propertyInfos { get; set; }
            public List<SubDisplayNameAttribute> listAttr { get; set; } = new List<SubDisplayNameAttribute>();
        }
        private static Metadata GetMetadata(Type type)
        {
            if (!CacheMetadata.ContainsKey(type))
            {
                var temp = new Metadata()
                {
                    propertyInfos = type.GetProperties()
                };
                foreach (var item in temp.propertyInfos)
                {
                    var attribute = item.GetAttributes<SubDisplayNameAttribute>();
                    if (attribute != null && attribute.Count() > 0)
                    {
                        var tempAttr = attribute.FirstOrDefault();
                        tempAttr.PropertieName = item.Name;
                        temp.listAttr.Add(tempAttr);
                    }
                }
                if (temp.listAttr.Count == 0)
                {
                    throw new Exception("未定义需要导出字段");
                }
                temp.listAttr = temp.listAttr.OrderBy(x => x.Order).ToList();
                CacheMetadata.Add(type, temp);
            }
            return CacheMetadata[type];
        }

        public static MemoryStream Export<T>(List<T> data, List<string> Fields = null)
        {
            var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet();
            Metadata metadata = GetMetadata(typeof(T));

            var headerRow = sheet.CreateRow(0);
            if (Fields != null)
            {
                var index = 0;
                Fields.ForEach(column =>
                {
                    headerRow.CreateCell(index).SetCellValue(column);
                    index++;
                });

            }
            else
            {
                foreach (var column in metadata.listAttr)
                {
                    headerRow.CreateCell(metadata.listAttr.IndexOf(column)).SetCellValue(column.DisplayName);
                }
            }
            foreach (var item in data)
            {
                var dataRow = sheet.CreateRow(data.IndexOf(item) + 1);
                if (Fields != null)
                {
                    var index = 0;
                    Fields.ForEach(field =>
                    {
                        var tempmetadata = metadata.listAttr.Where(x => x.DisplayName == field).FirstOrDefault();
                        if (tempmetadata == null)
                        {
                            throw new Exception($"无法在{nameof(T)}中找到SubDisplayName.DisplayName为{field}的属性");
                        }
                        var temp = metadata.propertyInfos.Where(x => x.Name == tempmetadata.PropertieName).FirstOrDefault();
                        dataRow.CreateCell(index).SetCellValue(temp.GetValue(item) + "");
                        index++;
                    });
                }
                else
                {
                    for (int i = 0; i < metadata.listAttr.Count; i++)
                    {
                        var temp = metadata.propertyInfos.Where(x => x.Name == metadata.listAttr[i].PropertieName).FirstOrDefault();
                        dataRow.CreateCell(i).SetCellValue(temp.GetValue(item) + "");
                    }
                }
            }
            var memoryStream = new MemoryStream();
            workbook.Write(memoryStream);
            return memoryStream;
        }

        public static MemoryStream Export2<T>(List<T> data, List<string> Fields = null)
        {
            var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet();
            Metadata metadata = GetMetadata(typeof(T));

            var headerRow = sheet.CreateRow(0);
            if (Fields != null)
            {
                var index = 0;
                Fields.ForEach(column =>
                {
                    headerRow.CreateCell(index).SetCellValue(column);
                    index++;
                });

            }
            else
            {
                foreach (var column in metadata.listAttr)
                {
                    headerRow.CreateCell(metadata.listAttr.IndexOf(column)).SetCellValue(column.DisplayName);
                }
            }
            foreach (var item in data)
            {
                var dataRow = sheet.CreateRow(data.IndexOf(item) + 1);
                if (Fields != null)
                {
                    var index = 0;
                    Fields.ForEach(field =>
                    {
                        var tempmetadata = metadata.listAttr.Where(x => x.DisplayName == field).FirstOrDefault();
                        if (tempmetadata == null)
                        {
                            throw new Exception($"无法在{nameof(T)}中找到SubDisplayName.DisplayName为{field}的属性");
                        }
                        var temp = metadata.propertyInfos.Where(x => x.Name == tempmetadata.PropertieName).FirstOrDefault();

                        //dataRow.CreateCell(index).SetCellValue(temp.GetValue(item) + "");

                        DataRowSetCellValue<T>(ref dataRow, index, item, tempmetadata, temp);

                        index++;
                    });
                }
                else
                {
                    for (int i = 0; i < metadata.listAttr.Count; i++)
                    {
                        var temp = metadata.propertyInfos.Where(x => x.Name == metadata.listAttr[i].PropertieName).FirstOrDefault();
                        var tempmetadata = temp.GetAttributes<SubDisplayNameAttribute>().First();
                        //dataRow.CreateCell(i).SetCellValue(temp.GetValue(item) + "");
                        DataRowSetCellValue<T>(ref dataRow, i, item, tempmetadata, temp);

                    }
                }
            }
            var memoryStream = new MemoryStream();
            workbook.Write(memoryStream);
            return memoryStream;
        }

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

        private static void DataRowSetCellValue<T>(ref IRow row, int index, T item, SubDisplayNameAttribute subDisplayNameAttribute, PropertyInfo propertyInfo)
        {
            //处理枚举类型
            string tempValue;
            object tempObjectValue = propertyInfo.GetValue(item);
            if (tempObjectValue == null)
            {
                tempValue = "";
            }
            else
            {
                if (propertyInfo.PropertyType.BaseType.Name == "Enum")
                {
                    switch (subDisplayNameAttribute.EnumStringType)
                    {
                        case Enum.EnumStringTypeEnum.Description:
                            tempValue = ((System.Enum)tempObjectValue).GetDesc();
                            //var _enumDesc = propertyInfo.GetAttributes<DescriptionAttribute>();
                            //if (_enumDesc != null && _enumDesc.Count() > 0)
                            //{
                            //    tempValue = _enumDesc.First().Description;
                            //}
                            //else
                            //{
                            //    tempValue = tempObjectValue.ToString();
                            //}
                            break;
                        case Enum.EnumStringTypeEnum.String:
                            tempValue = tempObjectValue.ToString();
                            break;
                        case Enum.EnumStringTypeEnum.Value:
                            tempValue = Convert.ToInt32(tempObjectValue).ToString();
                            break;
                        default:
                            tempValue = tempObjectValue.ToString();
                            break;
                    }
                }
                else
                {
                    switch (propertyInfo.PropertyType.Name)
                    {
                        case "DateTime":
                            tempValue = Convert.ToDateTime(tempObjectValue).ToString(subDisplayNameAttribute.DateTimeFormatString);
                            break;
                        default:
                            tempValue = tempObjectValue + "";
                            break;
                    }
                }
            }
            row.CreateCell(index).SetCellValue(tempValue);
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
                    CellRangeAddress region = new CellRangeAddress(firstRowSum + 1, firstRowSum + 1, 0, 3);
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
}