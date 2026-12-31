using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.AppStore.MP.WebSite.Util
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
                    css = "label-warning";
                    break;
                case 1:
                    css = "label-success";
                    break;
                default:
                    css = "label-danger";
                    break;

            }

            return css;
        }

        /// <summary>
        /// 根据状态值得到样式【-1...、0、1...】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusExtCss(int status)
        {
            string css = "";

            if (status == 0)
            {
                css = "label-warning";
            }
            else if (status > 0)
            {
                css = "label-success";
            }
            else
            {
                css = "label-danger";
            }

            return css;
        }

        /// <summary>
        /// 根据同步状态值得到文本
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetSyncStatusText(int status)
        {
            string text = "";

            switch (status)
            {
                case 0:
                    text = "同步中";
                    break;
                case 1:
                    text = "成功";
                    break;
                case -1:
                    text = "失败";
                    break;
            }

            return text;
        }

        /// <summary>
        /// 页面显示字符串截取
        /// </summary>
        /// <param name="src"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string SubStringStr(string src, int length)
        {
            if(string.IsNullOrEmpty(src))
            {
                return "";
            }
            if(src.Length > length)
            {
                return src.Substring(0, length) + "...";
            }
            return src;
        }

        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetPStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0:
                    css = "pstate overdue";
                    break;
                case 1:
                    css = "pstate enable";
                    break;
                case -2:
                    css = "pstate disabled";
                    break;
            }
            return css;
        }

        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetMpStatusCss(int status)
        {
            string css = "";

            switch (status)
            {
                case 0://已过期
                    css = "label-warning";
                    break;
                case 1://未开始
                    css = "label-default";
                    break;
                case 2://已启用
                    css = "label-success";
                    break;
                case -1://已删除
                    css = "label-danger";
                    break;
                default://已禁用
                    css = "label-danger";
                    break;

            }

            return css;
        }

    }
}