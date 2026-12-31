using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Coupon.Weixin.MP.WebSite.Util
{
    public class CommonBLL
    {
       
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

        /// <summary>
        /// 跳转到自定义500错误页
        /// </summary>
        /// <param name="msg"></param>
        public static void Goto500Error(string msg = "")
        {
            HttpContext.Current.Response.Redirect("/error.html");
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
                case -1:
                    css = "label-warning";
                    break;
                case 0:
                    css = "label-warning";
                    break;
                case 1:
                    css = "label-success";
                    break;
                case -2:
                    css = "label-danger";
                    break;

            }

            return css;
        }

        /// <summary>
        /// 根据状态值得到文本
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusText(int status)
        {
            string text = "";

            switch (status)
            {
                case 0:
                    text = "未落位";
                    break;
                case 1:
                    text = "已落位";
                    break;
                case -1:
                    text = "冻结";
                    break;
                case -2:
                    text = "删除";
                    break;
            }

            return text;
        }






    }
}