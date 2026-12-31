using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.Gift.MP.WebSite.Util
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
            Printer.Append("<table border='1' width='80'><tr>");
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
        /// DataTable导出到excel
        /// </summary>
        /// <param name="dataTable">需要导出excel的数据集合</param>
        /// <param name="strTitle">待导出的excel文件名称</param>
        public static void DataTableToExcel(DataTable dataTable, string strTitle)
        {
            //假如每50条数据放在一个 Sheet 里面，先计算需要多少个 Sheet
            string strExcelTitle = strTitle;

            HttpResponse resp;
            HttpRequest reQuest = System.Web.HttpContext.Current.Request;
            resp = System.Web.HttpContext.Current.Response;
            resp.ClearContent();
            resp.BufferOutput = true;
            resp.Charset = "utf-8";
            resp.ContentType = "application/ms-excel";
            //resp.ContentType = "application/vnd.ms-excel;charset=gb2312";
            resp.AddHeader("Content-Transfer-Encoding", "binary");
            resp.ContentEncoding = System.Text.Encoding.UTF8;

            //处理firefox文件名乱码问题
            if (reQuest.UserAgent.ToLower().IndexOf("firefox") > -1)
            {
                resp.AppendHeader("Content-Disposition", "attachment;filename=\"" + string.Format("{0}.xls", strTitle) + "\"");
            }
            else
            {
                resp.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(strTitle + ".xls"));
            }

            resp.Write("<?xml version='1.0'?><?mso-application progid='Excel.Sheet'?>");
            resp.Write(@"<Workbook xmlns='urn:schemas-microsoft-com:office:spreadsheet'
                          xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:x='urn:schemas-microsoft-com:office:excel'
                          xmlns:ss='urn:schemas-microsoft-com:office:spreadsheet' xmlns:html='http://www.w3.org/TR/REC-html40'>");
            resp.Write(@"<Styles><Style ss:ID='Default' ss:Name='Normal'><Alignment ss:Vertical='Center'/>
                          <Borders/><Font ss:FontName='宋体' x:CharSet='134' ss:Size='11'/><Interior/><NumberFormat/><Protection/></Style>");
            //定义标题样式   
            resp.Write(@"<Style ss:ID='Header'><Borders><Border ss:Position='Bottom' ss:LineStyle='Continuous' ss:Weight='1'/>
                           <Border ss:Position='Left' ss:LineStyle='Continuous' ss:Weight='1'/>
                           <Border ss:Position='Right' ss:LineStyle='Continuous' ss:Weight='1'/>
                           <Border ss:Position='Top' ss:LineStyle='Continuous' ss:Weight='1'/></Borders>
                           <Font ss:FontName='宋体' x:CharSet='134' ss:Size='11' ss:Color='#000000' ss:Bold='1'/></Style>");
            //定义边框
            resp.Write(@"<Style ss:ID='border'><NumberFormat ss:Format='@'/><Borders>
                          <Border ss:Position='Bottom' ss:LineStyle='Continuous' ss:Weight='1'/>
                          <Border ss:Position='Left' ss:LineStyle='Continuous' ss:Weight='1'/>
                          <Border ss:Position='Right' ss:LineStyle='Continuous' ss:Weight='1'/>
                          <Border ss:Position='Top' ss:LineStyle='Continuous' ss:Weight='1'/></Borders></Style>");
            resp.Write("</Styles>");

            resp.Write("<Worksheet ss:Name='" + dataTable.TableName + "'>");
            resp.Write("<Table x:FullColumns='1' x:FullRows='1'>");

            //输出标题
            resp.Write("\r\n<Row ss:AutoFitHeight='1'>");

            for (int j = 0; j < dataTable.Columns.Count; j++)
            {
                resp.Write("<Cell ss:StyleID='Header'><Data ss:Type='String'>" + dataTable.Columns[j].ColumnName + "</Data></Cell>");
            }

            resp.Write("\r\n</Row>");

            for (int j = 0; j < dataTable.Rows.Count; j++)
            {
                resp.Write("<Row>");
                for (int c = 0; c < dataTable.Columns.Count; c++)
                {
                    resp.Write("<Cell ss:StyleID='border'><Data ss:Type='String'>" + dataTable.Rows[j][c].ToString() + "</Data></Cell>");
                }
                resp.Write("</Row>");
            }
            resp.Write("</Table>");
            resp.Write("</Worksheet>");
            resp.Flush();
            resp.Write("</Workbook>");
            resp.End();
        }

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