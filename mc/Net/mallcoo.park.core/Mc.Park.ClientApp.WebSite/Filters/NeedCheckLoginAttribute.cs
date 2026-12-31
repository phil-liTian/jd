using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Mc.ClientUser.Auth.CacheClient;

namespace Mc.Park.ClientApp.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class NeedCheckLoginAttribute : ActionFilterAttribute
    {
        private static char[] split = new[] { ',' };

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string needKey = SiteCommon.GetCookie(WebConfig.NeedGetKey);
            if (!string.IsNullOrWhiteSpace(needKey))
            {
                SiteCommon.SetCookie(WebConfig.NeedGetKey, "");

                var controller = filterContext.Controller as Controller;
                string tokenString = string.Empty;
                string IsLogin = string.Empty;
                long? UID = (long?)controller.ViewBag.OnExectedUID;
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
                            var res =  _userAuthClient.GetUIDByTokenAsync(_temp[0]).GetAwaiter().GetResult();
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
            base.OnActionExecuting(filterContext);
        }
    }
}