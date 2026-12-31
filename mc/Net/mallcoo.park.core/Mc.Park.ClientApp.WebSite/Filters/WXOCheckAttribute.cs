using Mc.Mobile.WebSite.Util;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Park.ClientApp.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class WXOCheckAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            try
            {
                var cookies = string.Join("; ", filterContext.HttpContext.Request.Cookies.Keys.Select(x => $"{x}：{filterContext.HttpContext.Request.Cookies[x]}"));
                Mallcoo.Extensions.NLogFactory.Instance.Info($"[WXOCheckAttribute] {cookies}");
            }
            catch{}
            if (filterContext.HttpContext.Request.Host.Host.IndexOf("park3.m-t") < 0&&filterContext.HttpContext.Request.Host.Host.IndexOf("localhost") < 0)
            {
                if (filterContext.HttpContext.Request.IsFromWeiXin())
                {
                    var curWxOpenId = SiteCommon.GetCookie(WebConfig.MCOpendID);
                    bool isNeed = false;
                    if (string.IsNullOrWhiteSpace(curWxOpenId))
                    {
                        var cookie =filterContext.HttpContext.Request.Cookies[WebConfig.MCOpendID];
                        if (cookie != null)
                        {
                            var cookieOptions = new CookieOptions
                            {
                                Expires = DateTime.Now.AddDays(-10) 
                            };
                            filterContext.HttpContext.Response.Cookies.Append(WebConfig.MCOpendID,cookie,cookieOptions);
                        }
                        isNeed = true;
                    }
                    else if (!string.IsNullOrWhiteSpace(curWxOpenId) && curWxOpenId.IndexOf("invaild oprate") > -1)
                    {
                        // invaild 防止循环跳，影响主流程
                        var invaild = SiteCommon.GetCookie("invaild");
                        if (string.IsNullOrWhiteSpace(invaild))
                        {
                            SiteCommon.SetCookie(WebConfig.MCOpendID, "", expires: -1);
                            isNeed = true;
                        }
                    }

                    if (isNeed)
                    {
                        var nowUrl = filterContext.HttpContext.Request.GetAbsoluteUri();

                        string MallID_Match = string.Empty;
                        try
                        {
                            Regex re = new Regex(@"/\d{1,6}/");
                            var mc = re.Matches((filterContext.HttpContext.Request.GetAbsoluteUri().Split("?")[0] + "/"));
                            foreach (Match item in mc)
                            {
                                MallID_Match = item.Value;
                                break;
                            }
                        }
                        catch { }
                        var prefix = WebConfig.SiteDomain_Park_WebSite.ToLower();
                        if (!prefix.StartsWith("http") && !string.IsNullOrWhiteSpace(prefix))
                        {
                            prefix = "https:" + prefix;
                        }
                        var url = prefix + MallID_Match.Trim('/') + $"/Oauth/oauth?redirecturl={HttpUtility.UrlEncode(nowUrl)}&cookiename={WebConfig.MCOpendID}";
                        filterContext.HttpContext.Response.Redirect(url);
                        filterContext.Result = new EmptyResult();
                        return;
                    }
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}