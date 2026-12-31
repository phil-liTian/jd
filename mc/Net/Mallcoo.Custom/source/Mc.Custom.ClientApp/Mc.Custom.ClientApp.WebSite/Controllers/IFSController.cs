using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// IFS定制
    /// </summary>
    public class IFSController : BaseController
    {
        /// <summary>
        /// 商城
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult EShop()
        {
            return View();
        }

        /// <summary>
        /// 个人中心进度条
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> ProgressBar()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        /// <summary>
        /// 个人中心定制头部
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CenterTop()
        {
            return View();
        }
        /// <summary>
        /// 个人中心定制头部
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CenterTopV2()
        {
            return View();
        }
        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Register()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return Redirect(this.GetLoginUrl(false) +
            //        HttpUtility.UrlEncode(SiteCommon.AddUrlParams(Request.GetAbsoluteUri(), new Dictionary<string, string> { { "isGoSuccessPage", "0" }, { "isSkipSuccessPage", "1" } })));
            //}
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 注册 1
        /// </summary>
        /// <returns></returns>
        ///     
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> RegisterOne()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            if ((await GetUID()) == 0)
            {
                return View();
            }
            var view = View();
            view.ViewName = "Register";
            return view;
        }

        /// <summary>
        /// 注册 2
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult RegisterTwo(string mobile, string code)
        {
            ViewBag.Mobile = mobile;
            ViewBag.Code = code;
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> UserCenter()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PointList()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        #region 无牌车
        /// <summary>
        /// 入场
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult Enter()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 场内码
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult Inner()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 出场
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult Exit()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }
        #endregion


    }
}