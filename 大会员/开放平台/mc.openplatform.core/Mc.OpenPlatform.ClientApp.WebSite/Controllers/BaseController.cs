using Mc.OpenPlatform.ClientApp.WebSite.Core;
using Mc.OpenPlatform.ClientApp.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    public class BaseController : Controller
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long _MallID { get; set; }

        /// <summary>
        /// 轻应用Token
        /// </summary>
        public string _Token_Lapp { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public Mc.Mall.Enum.DataSource DataSource { get; private set; }

        /// <summary>
        /// 请求进入时触发的事件
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //获取存储在cookie中的用户token
            _Token_Lapp = filterContext.HttpContext.Request.Cookies[nameof(WebConfig.Cookie_MP_Lapp_TokenName)];
            if (string.IsNullOrEmpty(_Token_Lapp))
            {
                _Token_Lapp = HttpUtility.UrlDecode(_Token_Lapp);
            }

            var mid = filterContext.HttpContext.Request.Cookies[nameof(WebConfig.Cookie_MP_Lapp_MallID)];
            if (!string.IsNullOrEmpty(mid))
            {
                _MallID = Convert.ToInt64(mid);
            }

            #region 获取数据来源

            Mc.Mall.Enum.DataSource dataSource = Mc.Mall.Enum.DataSource.Web;
            var _type = filterContext.HttpContext.Request.Query["_type"];
            if (!string.IsNullOrEmpty(_type) && System.Enum.TryParse<Mc.Mall.Enum.DataSource>(_type, true, out dataSource))
            {
                DataSource = dataSource;
            }
            else
            {
                DataSource = Request.IsFromMp() ? Mc.Mall.Enum.DataSource.Weixin : Mc.Mall.Enum.DataSource.Web;
            } 

            #endregion

            base.OnActionExecuting(filterContext);
        }

        #region 获取Lapp登录地址

        /// <summary>
        /// 获取Lapp登录地址
        /// </summary>
        /// <param name="MallID">商场ID</param>
        /// <param name="CallbackUrl">回调地址</param>
        /// <returns></returns>
        public string GetLappLoginUrl(long MallID, string CallbackUrl)
        {
            return string.Format("{0}{1}/AcceptToken/?redirectUrl={3}", WebConfig.Site_MP_UserCenter, MallID, CallbackUrl);
        }

        #endregion

        #region 获取Lapp登录后重定向URL

        /// <summary>
        /// 获取Lapp登录后重定向URL
        /// </summary>
        /// <param name="AppID">应用ID</param>
        /// <param name="CallbackUrl">回调地址</param>
        /// <param name="MallID">商场ID</param>
        /// <returns></returns>
        public string GetLappLoginCallbackUrl(string AppID, string CallbackUrl, long MallID)
        {
            return WebConfig.Site_MP_OAuth + "User/OAuth?AppID=" + AppID + "&CallbackUrl=" + HttpUtility.UrlEncode(CallbackUrl) + "&MallID=" + MallID;
        } 

        #endregion
    }
}