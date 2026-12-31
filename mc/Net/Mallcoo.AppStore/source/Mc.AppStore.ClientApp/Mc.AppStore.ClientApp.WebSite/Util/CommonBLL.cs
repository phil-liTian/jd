using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.AppStore.ClientApp.WebSite.Util
{
    public class CommonBLL
    {
        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 当前是否为生产环境。false为测试环境，true为生产环境 by吴乐富@2014-03-11
        /// </summary>
        public static string IsPublished = System.Configuration.ConfigurationManager.AppSettings["IsPublished"];

        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 20;

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "")
        {
            string err = "对不起，该页面无法访问！";
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    default:
                        break;
                }
            }

            HttpContext.Current.Response.Redirect(string.Format("/home/error?msg={0}", HttpContext.Current.Server.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
            HttpContext.Current.Response.End();
        }

        public static void Goto500Error()
        {
            HttpContext.Current.Response.Redirect(WebConfig.SiteDomain_MP + "/error.html");
            HttpContext.Current.Response.End();
        }


        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0:
                    css = "type2";//已过期、已停用
                    break;
                case 1:
                    css = "type5";//未开始
                    break;
                case -2:
                    css = "type4";//已禁用
                    break;
                case 2:
                    css = "type1";//已启用、使用中
                    break;
            }

            return css;
        }

        public static string GetStatusTxt(int status)
        {
            string txt = "";

            switch (status)
            {
                case 0:
                    txt = "已停用";//已过期
                    break;
                case 1:
                    txt = "未开始";//未开始
                    break;
                case -2:
                    txt = "已禁用";//已禁用
                    break;
                case 2:
                    txt = "使用中";//已启用
                    break;
            }

            return txt;
        }

        /// <summary>
        /// 页面显示字符串截取
        /// </summary>
        /// <param name="src"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string SubStringStr(string src, int length)
        {
            if (string.IsNullOrEmpty(src))
            {
                return "";
            }
            if (src.Length > length)
            {
                return src.Substring(0, length) + "...";
            }
            return src;
        }
    }
}