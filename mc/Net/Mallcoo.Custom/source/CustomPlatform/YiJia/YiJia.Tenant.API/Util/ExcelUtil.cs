using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;

namespace YiJia.Tenant.API.Util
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
            if (cols.Length == 0) return;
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
    }

    public class ExportUtil
    {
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

        /// <summary>
        /// Excel转换成DataSet（.xlsx/.xls）
        /// </summary>
        /// <param name="filePath">Excel文件路径</param>
        /// <param name="strMsg"></param>
        /// <returns></returns>
        public static ISheet ExcelToSheet(Stream stream, string fileType)
        {
            try
            {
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
                
            }
            return null;
        }


        /// <summary>
        /// 读Excel单元格的数据
        /// </summary>
        /// <param name="cell">Excel单元格</param>
        /// <param name="type">列数据类型</param>
        /// <param name="obj"></param>
        /// <returns>object 单元格数据</returns>
        public static void SetValue<T>(ICell cell, PropertyInfo type, T obj)
        {

            object cellValue;
            switch (cell.CellType)
            {
                case CellType.String: //文本
                    cellValue = cell.StringCellValue;
                    break;
                case CellType.Numeric: //数值
                    if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                    {
                        cellValue = cell.DateCellValue;
                        break;
                    }
                    cellValue = cell.NumericCellValue;
                    break;
                case CellType.Boolean: //bool
                    cellValue = cell.BooleanCellValue;
                    break;
                case CellType.Blank: //空白
                    cellValue = "";
                    break;
                default:
                    cellValue = null;
                    break;
            }

            string dataType = type.PropertyType.FullName;

            if (dataType == "System.String")
            {
                type.SetValue(obj, cellValue, null);
            }
            else if (dataType.Contains("System.DateTime"))
            {
                DateTime pdt = Convert.ToDateTime(cellValue);
                type.SetValue(obj, pdt, null);
            }
            else if (dataType == "System.Boolean")
            {
                bool pb = Convert.ToBoolean(cellValue);
                type.SetValue(obj, pb, null);
            }
            else if (dataType == "System.Int16")
            {
                Int16 pi16 = Convert.ToInt16(cellValue);
                type.SetValue(obj, pi16, null);
            }
            else if (dataType == "System.Int32")
            {
                Int32 pi32 = Convert.ToInt32(cellValue);
                type.SetValue(obj, pi32, null);
            }
            else if (dataType == "System.Int64")
            {
                Int64 pi64 = Convert.ToInt64(cellValue);
                type.SetValue(obj, pi64, null);
            }
            else if (dataType == "System.Byte")
            {
                Byte pb = Convert.ToByte(cellValue);
                type.SetValue(obj, pb, null);
            }
            else if (dataType == "System.Decimal")
            {
                System.Decimal pd = Convert.ToDecimal(cellValue);
                type.SetValue(obj, pd, null);
            }
            else if (dataType == "System.Double")
            {
                double pd = Convert.ToDouble(cellValue);
                type.SetValue(obj, pd, null);
            }
            else
            {
                type.SetValue(obj, null, null);
            }

        }
    }
}