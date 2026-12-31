using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.Auth.CacheClient;
using System.Web;
using Raven.CacheClient;

namespace Mc.Park.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 需要使用layout里面的$IsLogin的时候，页面的Action需要添加该属性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class IsLoginAttribute : ActionFilterAttribute
    {
        private static char[] split = new[] { ',' };
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controller = filterContext.Controller as Controller;
          var a=  filterContext.HttpContext.RequestServices.GetService<UserAuthClient>();
            string tokenString = string.Empty;
            string IsLogin = string.Empty;
            long? UID =(long ?)controller.ViewBag.OnExectedUID;
            if (UID.HasValue && UID.Value > 0)
            {
                IsLogin = "IsLogin";
            }
            else
            {
                tokenString = HttpContextData.Token;
                if (!string.IsNullOrWhiteSpace(HttpContextData.Token))
                {
                    try
                    {
                        UserAuthClient _userAuthClient = filterContext.HttpContext.RequestServices.GetService<UserAuthClient>();
                        tokenString = HttpUtility.UrlDecode(tokenString);
                        var _temp = tokenString.Split(split, StringSplitOptions.RemoveEmptyEntries);
                        var res = _userAuthClient.GetUIDByTokenAsync(_temp[0]).GetAwaiter().GetResult();
                        tokenString += $"res:{JsonConvert.SerializeObject(res)}";
                        if (res.Code == 1)
                        {
                            UID = res.Data;
                        }
                        else if(res.Code == 320) //320表示用户token错误或者已过期
                        {
                            HttpContextData.Token = "";
                            HttpContextData.OpenID = "";
                            SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, "");
                            SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, "");
                            SiteCommon.SetCookie(SiteCommon.Cookie_TokenName, "");

                            SiteCommon.SetCookie(WebConfig.NeedGetKey, "NeedGetKey");
                        }
                    }
                    catch (Exception ex)
                    {
                        tokenString += $"Message:{ex.Message}";
                    }
                }
                if (UID.HasValue && UID.Value > 0)
                {
                    IsLogin = "IsLogin";
                }
            }
            controller.ViewBag.IsLogin = IsLogin;
            controller.ViewBag.token = tokenString;
            base.OnActionExecuting(filterContext);
            
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            string needKey = SiteCommon.GetCookie(WebConfig.NeedGetKey);
            if (!string.IsNullOrWhiteSpace(needKey))
            {
                SiteCommon.SetCookie(WebConfig.NeedGetKey, "");

                var controller = filterContext.Controller as Controller;
                string tokenString = string.Empty;
                string IsLogin = string.Empty;
                long? UID = (long?)controller.ViewData["OnExectedUID"];
                if (UID.HasValue && UID.Value > 0)
                {
                    IsLogin = "IsLogin";
                }
                else
                {
                    tokenString = HttpContextData.Token;
                    if (!string.IsNullOrWhiteSpace(HttpContextData.Token))
                    {
                        try
                        {
                            UserAuthClient _userAuthClient = filterContext.HttpContext.RequestServices.GetService<UserAuthClient>();
                            tokenString = HttpUtility.UrlDecode(tokenString);
                            var _temp = tokenString.Split(split, StringSplitOptions.RemoveEmptyEntries);
                            var res = _userAuthClient.GetUIDByTokenAsync(_temp[0]).GetAwaiter().GetResult();
                            tokenString += $"res:{JsonConvert.SerializeObject(res):needKey}";
                            if (res.Code == 1)
                            {
                                UID = res.Data;
                            }
                        }
                        catch (Exception ex)
                        {
                            tokenString += $"Message:{ex.Message}--needKey";
                        }
                    }
                    if (UID.HasValue && UID.Value > 0)
                    {
                        IsLogin = "IsLogin";
                    }
                }
                controller.ViewBag.IsLogin = IsLogin;
                controller.ViewBag.token = tokenString;
            }
            base.OnActionExecuted(filterContext);
        }
    }
}