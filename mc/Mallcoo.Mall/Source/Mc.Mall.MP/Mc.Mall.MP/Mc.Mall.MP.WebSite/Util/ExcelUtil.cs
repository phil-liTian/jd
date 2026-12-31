using Mc.Mall.Code;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.Mall.MP.WebSite.Util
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

        private static string FeedbackSourceType(int x)
        {
            switch (x)
            {
                case 1:
                    return "用户端";
                case 2:
                    return "客服台";
                default:
                    return "";
            }

        }

        /// <summary>
        /// 导出意见反馈信息
        /// </summary>
        /// <param name="mallMemberList"></param>
        /// <returns></returns>
        public static DataTable GetMallMemberExcelDataTable(IEnumerable<MallQA> mallqalist, List<MallLable> labList)
        {

            DataTable dt = new DataTable();
            dt.Columns.Add("反馈时间", typeof(string));
            dt.Columns.Add("昵称", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("卡号", typeof(string));
            dt.Columns.Add("反馈来源", typeof(string));
            dt.Columns.Add("姓名/称呼", typeof(string));

            dt.Columns.Add("用户反馈内容", typeof(string));
            dt.Columns.Add("用户反馈图片1", typeof(string));
            dt.Columns.Add("用户反馈图片2", typeof(string));
            dt.Columns.Add("用户反馈图片3", typeof(string));
            dt.Columns.Add("商场回复内容", typeof(string));
            dt.Columns.Add("商场回复图片1", typeof(string));
            dt.Columns.Add("商场回复图片2", typeof(string));
            dt.Columns.Add("商场回复图片3", typeof(string));
            dt.Columns.Add("回复者", typeof(string));
            dt.Columns.Add("回复时间", typeof(string));
            dt.Columns.Add("回复情况", typeof(string));
            dt.Columns.Add("状态", typeof(string));

            foreach (var item in labList)
            {
                dt.Columns.Add(item.LableName, typeof(string));
            }
            try
            {
                if (mallqalist != null && mallqalist.Count() > 0)
                {
                    foreach (var member in mallqalist)
                    {
                        DataRow dr = dt.NewRow();
                        dr["反馈时间"] = member.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["昵称"] = member.UserNickName;
                        dr["手机号"] = member.UserMobile;
                        dr["卡号"] = member.UserCardNo;
                        dr["反馈来源"] = FeedbackSourceType(member.SourceType);// 
                        dr["姓名/称呼"] = member.UserName;
                        var urls = string.Empty;
                        if (member.PhotoList != null && member.PhotoList.Count > 0)
                        {
                            var index = 1;
                            foreach (var item in member.PhotoList)
                            {
                                var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Url, 300, 300, Mc.Web.Util.PhotoResizeTypeEnum.FillUp);
                                if (!string.IsNullOrEmpty(src))
                                {
                                    dr["用户反馈图片" + index] = src;
                                }
                                index++;
                            }
                            //foreach (var item in member.PhotoList)
                            //{
                            //    var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Url, 300, 300, Mc.Web.Util.PhotoResizeTypeEnum.FillUp);
                            //    if (!string.IsNullOrEmpty(src))
                            //    {
                            //        urls += src+";";
                            //    }
                            //}
                        }
                        else
                        {
                            dr["用户反馈图片1"] = "";
                            dr["用户反馈图片2"] = "";
                            dr["用户反馈图片3"] = "";
                        }
                        dr["用户反馈内容"] = TruncateString(member.Content, 10000);
                        dr["商场回复内容"] = member.IsReply ? TruncateString(member.ReContent, 10000) : "";
                        //dr["用户反馈内容"] = member.Content;
                        //dr["商场回复内容"] = member.IsReply ? member.ReContent : "";
                        if (member.RePhotoList != null && member.RePhotoList.Count > 0)
                        {
                            var index = 1;
                            foreach (var item in member.RePhotoList)
                            {
                                var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Url, 300, 300, Mc.Web.Util.PhotoResizeTypeEnum.FillUp);
                                if (!string.IsNullOrEmpty(src))
                                {
                                    dr["商场回复图片" + index] = src;
                                }
                                index++;
                            }
                        }
                        else
                        {
                            dr["商场回复图片1"] = "";
                            dr["商场回复图片2"] = "";
                            dr["商场回复图片3"] = "";
                        }
                        dr["回复者"] = member.IsReply ? member.ReUserName : "";
                        dr["回复时间"] = member.IsReply ? member.ReTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                        dr["回复情况"] = member.IsReply ? "已回复" : "待回复";
                        dr["状态"] = member.Status == Enum.Status.Deleted ? "已删除" : "显示";
                        foreach (var item in labList)
                        {
                            if (member.LableID == null)
                            {
                                dr[item.LableName] = "未标记";
                            }
                            else
                            {
                                var d = member.LableID.Where(x => x == item.ID);
                                if (d != null && d.Count() > 0)
                                {
                                    dr[item.LableName] = "已标记";
                                }
                                else
                                {
                                    dr[item.LableName] = "未标记";
                                }
                            }
                        }
                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

        // 辅助方法
        public static string TruncateString(string str, int maxLength)
        {
            if (string.IsNullOrEmpty(str)) return str;
            return str.Length <= maxLength ? str : str.Substring(0, maxLength);
        }

        /// <summary>
        /// 下载销售数据
        /// </summary>
        /// <param name="mallMemberList"></param>
        /// <returns></returns>
        public static DataTable GetPQRScanRecordDataTable(IEnumerable<PQRScanRecord> list)
        {
            DataTable dt = new DataTable();
            //dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("二维码类型", typeof(string));
            dt.Columns.Add("投放点ID", typeof(string));
            dt.Columns.Add("投放点名称", typeof(string));
            dt.Columns.Add("统计类型", typeof(string));
            dt.Columns.Add("扫码时间", typeof(string));
            dt.Columns.Add("场景", typeof(string));
            dt.Columns.Add("二维码类别", typeof(string));
            dt.Columns.Add("业务类型", typeof(string));
            dt.Columns.Add("首次关注", typeof(string));
            dt.Columns.Add("用户微信openid", typeof(string));
            dt.Columns.Add("用户小程序openid", typeof(string));
            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var data in list)
                    {
                        DataRow dr = dt.NewRow();
                        //dr["ID"] = data.ID;
                        dr["二维码类型"] = data.QrCodeType==0?"永久二维码":"小票二维码";
                        dr["投放点ID"] = data.LocationID;
                        dr["投放点名称"] = data.Location;
                        dr["统计类型"] = data.StatisticType == 1 ? "链接统计" : "扫码统计";
                        dr["扫码时间"] = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        dr["场景"] = data.Scene;
                        dr["二维码类别"] = data.BusinessType.GetDesc();
                        dr["业务类型"] = data.ActivityType.HasValue ? data.ActivityType.GetDesc() : "";
                        dr["首次关注"] = data.IsFirstTime ? "是" : "否";
                        dr["用户微信openid"] = data.OpenID;
                        dr["用户小程序openid"] = data.MiniProgramOpenID;

                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

    }
}