using Mc.Invite.MP.Areas.OAM.Controllers;
using Mc.Invite.MP.Util;
using Mc.Invite.MP.WebSite.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Invite.MP.Areas.OAM.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicOAAttribute : ActionFilterAttribute
    {
        public BasicOAAttribute()
        {
            Order = 11;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var baseCtrl = filterContext.Controller as BaseOAController;


            if (baseCtrl != null)
            {
                var ViewBag = baseCtrl.ViewBag;
                var cmsUser = baseCtrl.Identity.CMSUser;

                ViewBag.Platform = request.Query["_platform"];
                // 判断是否有权限
                if (cmsUser != null)
                {
                    //判断是否是商户、连锁商户、商场的用户 （暂时不支持 连锁商场）
                    if (cmsUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.MallUser || cmsUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || cmsUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.GroupShopUser)
                    {
                        var cmsUserType = cmsUser.IdentityType;
                        ViewBag.CmsUserType = (int)cmsUserType;
                        var mid = baseCtrl.MallID;
                        ViewBag.MallID = mid;
                        ViewBag.MallName = baseCtrl.MallName;
                        if (cmsUser.ShopIDList.Count > 0)
                        {
                            ViewBag.ShopIDList = cmsUser.ShopIDList;
                        }
                        ViewBag.ShopID = baseCtrl.ShopID;
                        ViewBag.ShopName = cmsUser.ShopName;
                        ViewBag.UserID = baseCtrl.UserID;
                        ViewBag.UserName = baseCtrl.UserName;
                        ViewBag.Mobile = baseCtrl.Mobile;
                    }
                    else
                    {
                        //权限提示页
                        filterContext.Result = new RedirectResult(WebConfig.SiteDomain_OACurrent + string.Format("oam/Permission/NoPermission?type=2&msg={0}", HttpUtility.UrlEncode("你无权访问该页面！")));
                        return;
                    }
                }
                else
                {
                    //如果user为null，则跳转至登录页。

                    var loginUrl = WebConfig.SiteDomain_MGJ_MCLogin;

                    // 用户登录失效
                    if (request.Headers.TryGetValue("User-Agent", out var userAgentValues))
                    {
                        string userAgent = userAgentValues.ToString().ToLower();
                        string host = request.Host.Value;
                        if (userAgent.Contains("wxworklocal") && host.Contains("joycity.mobi"))
                        {
                            loginUrl = WebConfig.SiteDomain_MGJ_Login;
                        }
                    }

                    filterContext.Result = new RedirectResult(loginUrl + "?tp=3&callbackUrl=" + HttpUtility.UrlEncode(request.GetAbsoluteUri()));
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
