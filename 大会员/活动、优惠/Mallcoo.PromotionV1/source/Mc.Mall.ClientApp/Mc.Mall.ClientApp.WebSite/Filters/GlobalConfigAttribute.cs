using Mc.Mall.ClientApp.WebSite.Controllers;
using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 基础配置
    /// </summary>
    public class GlobalConfigAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GlobalConfigAttribute()
            : base()
        {
            Order = 1;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;

            #region MallID
            string midStr = filterContext.RouteData.Values["mid"].ToString();

            long mid = 0;
            if (!string.IsNullOrWhiteSpace(midStr))
            {
                long.TryParse(midStr, out mid);
            }

            if (mid > 0)
            {
                HttpContextData.MallID = mid;
                //获取cookie里的mid，判断cookie的mid和当前url的mid是否相等，如果不相等，则清空当前cookie
                //var midCookie = !string.IsNullOrWhiteSpace(SiteCommon.GetCookie(SiteCommon.Cookie_Basics)) ? SiteCommon.GetCookie(SiteCommon.Cookie_Basics) : SiteCommon.GetCookie(SiteCommon.Cookie_Basics);
                var midCookie = SiteCommon.GetCookie(SiteCommon.Cookie_MID);

                //如果当前url的mid与cookie中村的mid不一致，则清空当前cookie，且把当前url的mid存入cookie中
                if (!string.IsNullOrWhiteSpace(midCookie) && Convert.ToInt32(midCookie) != mid)
                {
                    SiteCommon.ClearCookieAll();
                    //SiteCommon.SetCookie(SiteCommon.Cookie_MID, mid.ToString(), WebConfig.CookieCommonDomain);
                    //return;
                }
                //初始化cookie
                SiteCommon.SetCookie(SiteCommon.Cookie_MID, mid.ToString(), WebConfig.CookieCommonDomain);
            }
            else
            {
                if (filterContext.Controller is BaseController)
                {
                    var baseController = (filterContext.Controller as BaseController);
                    filterContext.Result = baseController.RedirectError();
                }
            }
            #endregion

            base.OnActionExecuting(filterContext);
        }
    }
}