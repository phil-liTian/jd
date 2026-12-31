using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using HttpContext = System.Web.HttpContext;
//using HttpRequest = System.Web.HttpRequest;
using HttpRequest = Microsoft.AspNetCore.Http.HttpRequest;

namespace Mc.MemberPro.MP.WebSite
{
    public static class Utils
    {
        /// <summary>
        /// 是否有效url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsURL(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }
            string checkUrl = @"((http|ftp|https)://)(([a-zA-Z0-9\._-]+\.[a-zA-Z]{2,6})|([0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}))(:[0-9]{1,4})*(/[a-zA-Z0-9\&%_\./-~-]*)?";
            var RegUrl = new Regex(checkUrl);
            return RegUrl.IsMatch(url);
        }

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static RedirectResult GotoError(int? id = 1, string msg = "")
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

            return new RedirectResult(string.Format("/home/error?msg={0}", HttpUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)));
            //HttpContext.Current.Response.Redirect(string.Format("/home/error?msg={0}", HttpUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
            //HttpContext.Current.Response.End();
        }

        /// <summary>
        /// 根据状态值得到样式【-1、0、1】
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetStatusCss(int? status, bool isDel)
        {
            string css = "";
            if (isDel)
            {
                css = "label-danger";
                return css;
            }

            switch (status)
            {
                case 0:
                    css = "label-warning";
                    break;
                case 1:
                    css = "label-success";
                    break;
                default:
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
        /// 获取小数点位数
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int GetDigitCount(double value)
        {
            var str = value.ToString();
            if (!str.Contains("."))
            {
                return 0;
            }
            var arr = str.Split('.');
            return arr[1].Length;
        }

        public static bool ContainEScientific(double value)
        {
            return value.ToString().ToLower().Contains("e");
        }

        public static string ToString(this DateTime? time, string format = "")
        {
            if (time.HasValue)
            {
                if (string.IsNullOrWhiteSpace(format))
                {
                    return time.Value.ToString("yyyy-MM-dd");
                }
                else
                {
                    return time.Value.ToString(format);
                }
            }
            else
            {
                return "";
            }
        }

        public static bool isExpired(DateTime? expireTime)
        {
            return (expireTime.HasValue&&expireTime.Value < DateTime.Now) ? true : false;
        }



        internal static string GetValue(this HttpRequest request, string key)
        {
            if (request == null || string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }
            string value = string.Empty;
            try
            {
                value = request.Query?[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
                value = request.RouteValues?[key]?.ToString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
                value = request.HasFormContentType ? request.Form?[key] : string.Empty;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
                value = request.Cookies?[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
            }
            catch
            {
            }
            return value ?? string.Empty;
        }
    }
}