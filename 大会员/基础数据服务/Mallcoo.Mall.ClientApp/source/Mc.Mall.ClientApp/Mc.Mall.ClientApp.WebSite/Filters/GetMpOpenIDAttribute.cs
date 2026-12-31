using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 获取用户openid
    /// </summary>
    public class GetMpOpenIDAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GetMpOpenIDAttribute()
            : base()
        {
            Order = 10;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            long mallID = (long)SiteCommon.GetMallID();
            var request = HttpContext.Current.Request;
             
            if (request.IsFromWeiXin())//微信
            {
                //获取cookie中的openid
                string oid = SiteCommon.GetCookie(SiteCommon.Cookie_OpenID);
                string token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
                if (!string.IsNullOrWhiteSpace(oid) && !string.IsNullOrWhiteSpace(token))
                {
                    return;
                }
                else
                {
                    //如果cookie里不存在openid和token，那么跳转至usercenter获取。
                    var url = string.Format(WebConfig.SiteDomain_UserCenter_WebSite + mallID + "/?MPRedirect=" + HttpUtility.UrlEncode(WebConfig.SiteDomain_Lapp_Standard_NoSlash + request.Url.PathAndQuery));
                    HttpContext.Current.Response.Redirect(url);
                }
            }
        }
    }
}