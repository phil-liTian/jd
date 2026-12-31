using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.Park.MP.WebSite.Util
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
            var httpContent = RepositoryContainer.Resolve<IHttpContextAccessor>();
            httpContent.HttpContext.Response.ContentType = "application/vnd.ms-excel;charset=gb2312";
            //处理firefox文件名乱码问题
            if (httpContent.HttpContext.Request.Headers["User-Agent"].ToString().ToLower().IndexOf("firefox") > -1)
            {
                httpContent.HttpContext.Response.Headers["Content-Disposition"]= "attachment;filename=\"" + string.Format("{0}.xls", Fname) + "\"";
            }
            else
            {
                httpContent.HttpContext.Response.Headers["Content-Disposition"]="attachment;filename=" + HttpUtility.UrlEncode(Fname + ".xls");
            }
            httpContent.HttpContext.Response.WriteAsync("<meta http-equiv='Content-Type' content='text/html;charset=gb2312'>\n"+Printer).GetAwaiter().GetResult();
        }

        //下载为XSL格式
        /// <summary>
        ///  生在Excel文件 
        /// </summary>
        /// <param name="data">DataTalbe</param>
        /// <param name="Title">下载文件名称、表名称</param>
        public static void ExportDownload(DataTable data, string Title)
        {

            //string[] Headers = httpContent.HttpContext.Request.Form["ExportNames"].Split(',');
            var httpContent = RepositoryContainer.Resolve<IHttpContextAccessor>();
            if (data == null || data.Rows.Count <= 0)
            {
                httpContent.HttpContext.Response.WriteAsync("<script>alert('抱歉！当前查询暂时没有相关数据！');history.back();</script>").GetAwaiter().GetResult();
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
            ExportFile(Title, Printer.ToString());
        }
    }
}