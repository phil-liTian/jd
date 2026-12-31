using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;

namespace Mc.Tuan.MP.WebSite.Util
{
    /// <summary>
    /// 输入EXCEL
    /// </summary>
    public class ExcelUtil
    {
        #region 下载Excel
        /// <summary>
        /// 下载EXCEL
        /// </summary>
        /// <param name="Fname"></param>
        /// <param name="Printer"></param>
        public static void ExportFile(string Fname, string Printer,string flow=".xls",bool appendHeader=true)
        {
            System.Web.HttpContext.Current.Response.Charset = "gb2312";
            System.Web.HttpContext.Current.Response.ContentType = "application/vnd.ms-excel;charset=gb2312";
            //处理firefox文件名乱码问题
            if (System.Web.HttpContext.Current.Request.UserAgent.ToLower().IndexOf("firefox") > -1)
            {
                System.Web.HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=\"" + string.Format("{0}{1}", Fname,flow) + "\"");
            }
            else
            {
                System.Web.HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(Fname + flow));
            }
            System.Web.HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("GB2312");
            System.IO.StringWriter tw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter Hwriter = new System.Web.UI.HtmlTextWriter(tw);
            Hwriter.Write(Printer);
            var result = tw.ToString();
            if (appendHeader)
                result = "<meta http-equiv='Content-Type' content='text/html;charset=gb2312'>\n" + result;
            System.Web.HttpContext.Current.Response.Write( result);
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
        /// <param name="title">下载文件名称、表名称</param>
        public static void ExportDownload(DataTable data, string title)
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
            string[] headers = cols.Split(',');



            StringBuilder printer = new StringBuilder();
            //Printer.Append("<table border='1' width='100%'><tr height='40'><td align='center' colspan='" + (Headers.Length + 1) + "'>" + title + "</td></tr><tr><td>序号</td>");
            printer.Append("<table border='1' width='100%'><tr>");
            for (int i = 0; i < headers.Length; i++)
            {
                printer.Append("<td>" + headers[i].ToString() + "</td>");
            }
            printer.Append("</tr>");
            int j = 1;
            foreach (DataRow dr in data.Rows)
            {
                // Printer.Append("<tr><td>" + j.ToString() + "</td>"); 不显示序号
                j++;
                for (int i = 0; i < headers.Length; i++)
                {
                    string sField = dr[i].ToString();
                    string _FieldType = data.Columns[i].DataType.ToString();
                    if (_FieldType == "System.Decimal" || _FieldType == "System.Int16")
                    {
                        printer.Append("<td >" + sField + "</td>");
                    }
                    else if (_FieldType == "System.DateTime")
                    {
                        printer.Append("<td style='vnd.ms-excel.numberformat:yyyy-M-dd'>" + sField + "</td>");
                    }
                    else
                    {
                        printer.Append("<td style='vnd.ms-excel.numberformat:@'>" + sField + "</td>");
                    }
                }
                printer.Append("</tr>");
            }
            printer.Append("</table>");
            data.Dispose();
            data = null;
            ExportFile(title, printer.ToString());
        }
        //下载为Csv格式
        /// <summary>
        ///  生在Excel文件 
        /// </summary>
        /// <param name="data">DataTalbe</param>
        /// <param name="title">下载文件名称、表名称</param>
        public static void ExportCsv(DataTable data, string title)
        {
            //string[] Headers = System.Web.HttpContext.Current.Request.Form["ExportNames"].Split(',');
            if (data == null || data.Rows.Count <= 0)
            {
                System.Web.HttpContext.Current.Response.Write("<script>alert('抱歉！当前查询暂时没有相关数据！');history.back();</script>");
                System.Web.HttpContext.Current.Response.End();
            }

            StringBuilder printer = new StringBuilder();
            string cols = "";
            for (int i = 0; i < data.Columns.Count; i++)
            {
                cols += $"{data.Columns[i].Caption},";
            }
            if (cols.Length == 0) return;
            cols = cols.TrimEnd(',');
            printer.AppendLine(cols);
            foreach (DataRow dr in data.Rows)
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    object sField = dr[i];
                    string fieldType = data.Columns[i].DataType.ToString();
                    if (fieldType == "System.DateTime")
                    {
                        var date = sField as DateTime?;
                        var str = date?.ToString("YYYY-MM-dd HH:mm") ?? "";
                        printer.AppendFormat("=\"{0}\",", str);
                    }
                    else
                    {
                        printer.AppendFormat("=\"{0}\",", sField);
                    }
                    if (i == data.Columns.Count - 1)
                        printer.Append("\r\n");
                }
            }
            data.Dispose();
            data = null;
            ExportFile(title, printer.ToString(),".csv",false);
        }

        /// <summary>
        /// 输出EXCEL
        /// </summary>
        /// <param name="dv"></param>
        public void ExportExcel(DataView dv)
        {
            GridView GridView1 = new GridView();
            GridView1.DataSource = dv;
            GridView1.DataBind();

            System.Web.HttpContext.Current.Response.Clear();
            string style = "<style>td{mso-number-format:\"\\@\";}</style>";
            System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=FileName.xls");
            System.Web.HttpContext.Current.Response.Charset = "gb2312";
            System.Web.HttpContext.Current.Response.ContentType = "application/vnd.xls";
            StringWriter stringWrite = new StringWriter();
            HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

            GridView1.AllowPaging = false;
            System.Web.HttpContext.Current.Response.Write(style);
            GridView1.RenderControl(htmlWrite);

            System.Web.HttpContext.Current.Response.Write(stringWrite.ToString());
            System.Web.HttpContext.Current.Response.End();
            GridView1.AllowPaging = true;

        }

        #endregion


        #region   Dataset内多个表导出到excel
        /// <summary>
        /// Dataset内多个表导出到excel
        /// </summary>
        /// <param name="dsExcelInfo">需要导出excel的数据集合</param>
        /// <param name="strTitle">待导出的excel文件名称</param>
        public static void DataSetToExcel(DataSet dsExcelInfo, string strTitle)
        {

            DataSet dsExcel = dsExcelInfo;

            //假如每50条数据放在一个 Sheet 里面，先计算需要多少个 Sheet
            string strExcelTitle = strTitle;

            //int ItenCountPerSheet = 50;

            //int SheetCount = Convert.ToInt32(Math.Ceiling((double)dt.Rows.Count / ItenCountPerSheet));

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

            //resp.AppendHeader("Content-Disposition", "attachment;filename=" + strExcelTitle + ".xls");

            //// XML  Excel 2003,Excel 2007, Excel 2010。
            //String FileName = strExcelTitle;

            //if (!String.IsNullOrEmpty(reQuest.UserAgent))
            //{
            //    // firefox 里面文件名无需编码。
            //    if (!(reQuest.UserAgent.IndexOf("Firefox") > -1 && reQuest.UserAgent.IndexOf("Gecko") > -1))
            //    {
            //        //FileName = Server.UrlEncode(FileName);
            //        FileName = System.Web.HttpUtility.HtmlEncode(FileName);
            //    }
            //}

            //resp.AppendHeader("Content-Disposition", "attachment;filename=" + FileName + ".xls");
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

            //遍历dataset里的datatable
            for (int i = 0; i < dsExcel.Tables.Count; i++)
            {
                resp.Write("<Worksheet ss:Name='" + dsExcel.Tables[i].TableName + "'>");
                resp.Write("<Table x:FullColumns='1' x:FullRows='1'>");

                //输出标题
                resp.Write("\r\n<Row ss:AutoFitHeight='1'>");

                for (int j = 0; j < dsExcel.Tables[i].Columns.Count; j++)
                {
                    resp.Write("<Cell ss:StyleID='Header'><Data ss:Type='String'>" + dsExcel.Tables[i].Columns[j].ColumnName + "</Data></Cell>");
                }

                resp.Write("\r\n</Row>");

                for (int j = 0; j < dsExcel.Tables[i].Rows.Count; j++)
                {
                    resp.Write("<Row>");
                    for (int c = 0; c < dsExcel.Tables[i].Columns.Count; c++)
                    {
                        ////对于数字，采用Number数字类型
                        //if (c > 1)
                        //{
                        //    resp.Write("<Cell ss:StyleID='border'><Data ss:Type='Number'>" + dsExcel.Tables[i].Rows[j][c].ToString() + "</Data></Cell>");
                        //}
                        //else
                        //{
                        resp.Write("<Cell ss:StyleID='border'><Data ss:Type='String'>" + dsExcel.Tables[i].Rows[j][c].ToString() + "</Data></Cell>");
                        //}
                    }
                    resp.Write("</Row>");
                }
                resp.Write("</Table>");
                resp.Write("</Worksheet>");
                resp.Flush();
            }
            resp.Write("</Workbook>");
            resp.End();
        }
        #endregion


        ///// <summary>
        ///// 添加sheet
        ///// </summary>
        ///// <param name="table"></param>
        ///// <param name="fileName"></param>
        ///// <returns></returns>
        //public static XlsDocument AddSheet(List<DataTable> tables, string fileName)
        //{
        //    XlsDocument xls = new XlsDocument();
        //    var g = 1;
        //    foreach (var table in tables)
        //    {
        //        var count = table.Rows.Count;
        //        string sheetName = "sheet" + g;
        //        Worksheet sheet = xls.Workbook.Worksheets.Add(sheetName);//填加名为"chc 实例"的sheet页
        //        Cells cells = sheet.Cells;
        //        int columnCount = table.Columns.Count;
        //        int rowCount = table.Rows.Count;
        //        XF commonXF = xls.NewXF();
        //        commonXF.UseBorder = true;
        //        commonXF.TopLineStyle = commonXF.LeftLineStyle = commonXF.RightLineStyle = commonXF.BottomLineStyle = 1;
        //        for (int i = 0; i < columnCount; i++)
        //        {
        //            cells.Add(1, i + 1, table.Columns[i].ColumnName, commonXF);
        //        }
        //        for (int i = 0; i < rowCount; i++)
        //        {

        //            for (int j = 0; j < columnCount; j++)
        //            {
        //                object value = table.Rows[i][j];
        //                if (value == null || value == DBNull.Value)
        //                {
        //                    cells.Add(i + 2, j + 1, "", commonXF);
        //                    continue;
        //                }
        //                Cell cell = cells.Add(i + 2, j + 1, value, commonXF);

        //            }
        //        }

        //        g += 1;
        //    }



        //    xls.FileName = fileName;
        //    return xls;
        //}


    }


}
