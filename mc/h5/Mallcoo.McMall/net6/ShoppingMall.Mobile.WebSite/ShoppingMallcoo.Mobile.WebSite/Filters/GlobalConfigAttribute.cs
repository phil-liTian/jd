using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.Mobile.WebSite.Core;
using ShoppingMall.Web.Util;
using Mallcoo.AspNetCore.Mobile.Web;
using System;
using Mc.Mobile.WebSite.Util;
using HttpContextData = ShoppingMall.Mobile.WebSite.Core.HttpContextData;

namespace ShoppingMall.Mobile.WebSite.Filters
{
    /// <summary>
    /// 全局配置
    /// </summary>
    public class GlobalConfigAttribute : Mc.Mobile.WebSite.Util.Filters.GlobalConfigAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            //调试
            GetIsDebug(filterContext);

            /*
             * 以标准版和项目版来区分当前是商场层还是商户层进来 TODO
             * 临时处理方案
             */
            if (Core.Util.MallHelper.IsLSJ(Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType, HttpContextData.MallID))
            {
                //获取ShopID
                GetShopID(filterContext);

                //获取SourceMallID
                GetSourceMallID(filterContext);
            }
            else
            {
                //清除ShopID
                ClearValue(HttpContextData.ShopIDKey);

                //清除SourceMallID
                ClearValue(HttpContextData.SourceMallIDKey);
                HttpContextData.SourceMallID = null;
            }
        }

        #region ShopID 操作

        /// <summary>
        /// 获取 ShopID
        /// </summary>
        /// <param name="filterContext"></param>
        private void GetShopID(ActionExecutingContext filterContext)
        {
            //cookieValue:sid,mallID
            string sid = filterContext.HttpContext.Request.GetValue(HttpContextData.ShopIDKey);
            long l_s = 0;
            if (long.TryParse(sid, out l_s))
            {
                HttpContextData.ShopID = l_s;
                var cookieValue = System.Web.HttpUtility.UrlEncode(sid + "," + HttpContextData.MallID);
                HttpCookieHelper.SetCookie(HttpContextData.ShopIDKey, cookieValue, DateTime.Now.AddYears(10));
            }
            else
            {
                var shopCookie = HttpCookieHelper.GetCookie(HttpContextData.ShopIDKey);
                if (!string.IsNullOrWhiteSpace(shopCookie))
                {
                    var shopValueArray = System.Web.HttpUtility.UrlDecode(shopCookie).Split(',');
                    if (shopValueArray[1] == HttpContextData.MallID.ToString())
                    {
                        HttpContextData.ShopID = long.Parse(shopValueArray[0]);
                    }
                }
            }
            //如果没有传入ShopID的值，默认取按照shopID升序排列的第一个shop
            if (!HttpContextData.ShopID.HasValue || HttpContextData.ShopID.Value <= 0)
            {
                var shopResponse = Core.APIClient.ShopClient.GetShopDefault();
                if (shopResponse.Code == ClientApp.Code.CodeEnum.Success && shopResponse.Data != null)
                {
                    HttpContextData.ShopID = shopResponse.Data.ID;
                    var cookieValue = System.Web.HttpUtility.UrlEncode(HttpContextData.ShopID.Value + "," + HttpContextData.MallID);
                    HttpCookieHelper.SetCookie(HttpContextData.ShopIDKey, cookieValue, DateTime.Now.AddYears(10));
                }
            }
        }

        #endregion

        #region SourceMallID 操作

        /// <summary>
        /// 获取 SourceMallID
        /// </summary>
        /// <param name="filterContext"></param>
        private void GetSourceMallID(ActionExecutingContext filterContext)
        {
            //cookieValue:sourcemid,mallID
            string sourcemid = filterContext.HttpContext.Request.GetValue(HttpContextData.SourceMallIDKey);
            long s_mid = 0;
            if (long.TryParse(sourcemid, out s_mid))
            {
                HttpContextData.SourceMallID = s_mid;
                var cookieValue = System.Web.HttpUtility.UrlEncode(s_mid + "," + HttpContextData.MallID);
                HttpCookieHelper.SetCookie(HttpContextData.SourceMallIDKey, cookieValue, DateTime.Now.AddYears(10));
            }
            else
            {
                var sourceMallCookie = HttpCookieHelper.GetCookie(HttpContextData.SourceMallIDKey);
                if (!string.IsNullOrWhiteSpace(sourceMallCookie))
                {
                    var sourceMallValueArray = System.Web.HttpUtility.UrlDecode(sourceMallCookie).Split(',');
                    if (sourceMallValueArray[1] == HttpContextData.MallID.ToString())
                    {
                        HttpContextData.SourceMallID = long.Parse(sourceMallValueArray[0]);
                    }
                    else
                    {
                        //清除SourceMallID
                        ClearValue(HttpContextData.SourceMallIDKey);
                        HttpContextData.SourceMallID = null;
                    }
                }
            }
        }

        #endregion

        #region isDebug操作
        /// <summary>
        /// 获取isDebug的值
        /// </summary>
        /// <param name="filterContext"></param>
        private void GetIsDebug(ActionExecutingContext filterContext)
        {
            HttpContextData.IsDebug = filterContext.HttpContext.Request.GetValue(HttpContextData.IsDebugKey);
            if (!string.IsNullOrEmpty(HttpContextData.IsDebug))
            {
                HttpCookieHelper.SetCookie(HttpContextData.IsDebugKey, HttpContextData.IsDebug, DateTime.Now.AddHours(1));
            }
            else
            {
                HttpContextData.IsDebug = HttpCookieHelper.GetCookie(HttpContextData.IsDebugKey);
            }
        }
        #endregion

        /// <summary>
        /// 清除指定的通用cookie值
        /// </summary>
        /// <param name="valueName"></param>
        private void ClearValue(string valueName)
        {
            var cookie = HttpCookieHelper.GetCookie(valueName);
            if (!string.IsNullOrWhiteSpace(valueName))
            {
                HttpCookieHelper.SetCookie(valueName, "", DateTime.Now.AddDays(-1));
            }
        }
    }
}