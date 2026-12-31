using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class HomeController : Controller
    {

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        public ActionResult LoginOut(string backUrl)
        {
            //Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.Logout();

            //string token = System.Web.HttpContext.Current.User.Identity.Name;
            //if (!string.IsNullOrEmpty(token))
            //{
            //    authTokenBiz.ClearAuthToken(token);
            //}

            FormsAuthentication.SignOut();
            if (string.IsNullOrEmpty(backUrl))
            {
                return Redirect(WebConfig.SiteDomain_CMSAuthWebSite);
            }
            else
            {
                return Redirect(WebConfig.SiteDomain_CMSAuthWebSite + "?callbackUrl=" + backUrl);
            }
        }

        /// <summary>
        /// 权限错误
        /// </summary>
        /// <returns></returns>
        public ActionResult PermissionError(string callbackUrl)
        {
            if (string.IsNullOrEmpty(callbackUrl))
            {
                callbackUrl = Core.WebConfig.SiteDomain;
            }
            ViewBag.ToCallBackUrl = callbackUrl;
            return View();
        }

        /// <summary>
        /// 商场被冻结
        /// </summary>
        /// <returns></returns>
        public ActionResult MallError(string callbackUrl)
        {
            if (string.IsNullOrEmpty(callbackUrl))
            {
                callbackUrl = Core.WebConfig.SiteDomain;
            }
            ViewBag.ToCallBackUrl = callbackUrl;
            return View();
        }

        /// <summary>
        /// 商家被冻结或被删除
        /// </summary>
        /// <returns></returns>
        public ActionResult ShopError(string callbackUrl)
        {
            if (string.IsNullOrEmpty(callbackUrl))
            {
                callbackUrl = Core.WebConfig.SiteDomain;
            }
            ViewBag.ToCallBackUrl = callbackUrl;
            return View();
        }
    }
}