using System.Data;
using System.Text;
using System.Web;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Enum;

namespace Mc.CardVoucher.MP.WebSite.Core
{
    public class ExcelUtil
    {
        #region 下载Excel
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

        ///// <summary>
        ///// 输出EXCEL
        ///// </summary>
        ///// <param name="dv"></param>
        //public void ExportExcel(DataView dv)
        //{
        //    GridView GridView1 = new GridView();
        //    GridView1.DataSource = dv;
        //    GridView1.DataBind();

        //    System.Web.HttpContext.Current.Response.Clear();
        //    string style = "<style>td{mso-number-format:\"\\@\";}</style>";
        //    System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=FileName.xls");
        //    System.Web.HttpContext.Current.Response.Charset = "gb2312";
        //    System.Web.HttpContext.Current.Response.ContentType = "application/vnd.xls";
        //    StringWriter stringWrite = new StringWriter();
        //    HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

        //    GridView1.AllowPaging = false;
        //    System.Web.HttpContext.Current.Response.Write(style);
        //    GridView1.RenderControl(htmlWrite);

        //    System.Web.HttpContext.Current.Response.Write(stringWrite.ToString());
        //    System.Web.HttpContext.Current.Response.End();
        //    GridView1.AllowPaging = true;

        //}

        #endregion

        #region 判断上传文件是否为Excel文件
        /// <summary>
        /// 判断是否为Excel文件
        /// </summary>
        /// <param name="fileType">文件类型（不包括“.”）</param>
        /// <returns></returns>
        public static Result ExcelTypeCheck(IFormFile file)
        {
            if (file == null || file.Length <= 0)
            {
                return new Result() { Code = Code.Failure, Message = "未找到或上传的文件为空，请重试！" };
            }
            string fileType = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1) + ";";
            if (WebConfig.Excel_Support_Type.IndexOf(fileType) < 0)
            {
                return new Result() { Code = Code.FileNotSpecifiedFormat, Message = Code.FileNotSpecifiedFormat.Description() };
            }

            return new Result() { Code = Code.Success };
        }
        #endregion

        #region 把文件流转换为DataTable

        /// <summary>
        /// 把文件流转换为DataTable
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static System.Data.DataTable ConvertDataTable(IFormFile file, HttpServerUtility server, string path)
        {
            string localPath = AppDomain.CurrentDomain.BaseDirectory + path;
            if (Directory.Exists(localPath) == false)
            {
                Directory.CreateDirectory(localPath);
            }
            //生成文件名称
            string fileName = Guid.NewGuid().ToString("N");
            //文件后缀
            string type = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
            //文件存储路径
            string fileSrc = localPath + "/" + fileName + "." + type;
            //保存文件
            file.SaveAs(fileSrc);
            //读取文件并转换成DataTable
            return Mc.CardVoucher.Entity.Util.ExcelToDataTable(server.MapPath("~/" + path + "/" + fileName + "." + type), isFirstRowColumn: true);
        }

        #endregion
    }

    public static class FormFileExtensions
    {
        /// <summary>
        /// 保存文件到本地
        /// </summary>
        /// <param name="formFile"></param>
        public static void SaveAs(this IFormFile formFile, string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            formFile.CopyTo(fileStream);
            fileStream.Flush();
        }
    }
}