using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mobile.WebSite.Util;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class ActivityController : BaseController
    {
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Index()
        {
            if ((await GetUID()) == 0)
            {
                return Redirect(this.GetLoginUrl() + 
                    HttpUtility.UrlEncode(SiteCommon.AddUrlParams(Request.GetAbsoluteUri(), new Dictionary<string, string> { { "SkipOpenCard", "1" }, { "isSkipSuccessPage", "1" } })));
            }
            var view = View();
            switch (MallID)
            {
                case 10201: view.ViewName = "index1new"; break;
                default: view.ViewName = "index1new"; break;
            }
            return view;
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Index1()
        {
            if ((await GetUID()) == 0)
            {
                return Redirect(this.GetLoginUrl() + HttpUtility.UrlEncode(Mc.Mobile.WebSite.Util.SiteCommon.AddUrlParams(Request.GetAbsoluteUri(), new Dictionary<string, string> { { "SkipOpenCard", "1" }, { "isSkipSuccessPage", "1" } })));
            }
            var view = View();
            view.ViewName = "index1new";
            return view;
        }
        public async Task<ActionResult> ArrangingQuery()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View("Index2");
        }
        #region 西安SKP 排号查询
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult QueryWait()
        {
            return View();
        }
        #endregion
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> UpdatePassword()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ResetPassword()
        {
            return View();
        }

        #region 齐百大
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> BonusList()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> SaleList()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        #endregion

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> HQG()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View("IndexHQG");
        }
    }
}