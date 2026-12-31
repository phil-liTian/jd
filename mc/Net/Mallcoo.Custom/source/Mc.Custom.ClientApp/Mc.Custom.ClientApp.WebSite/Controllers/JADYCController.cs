using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class JADYCController : BaseController
    {
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Index()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> GradeRule()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Rights()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VIPRights()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult RightsDetail()
        {

            return View();
        }


        #region 静安大悦城小程序
        /// <summary>
        /// 静安大悦城小程序首页
        /// </summary>
        /// <returns></returns>
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Main()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 静安大悦城小程序 你好大悦城页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Joy()
        {
            return View();
        }

        /// <summary>
        /// 静安大悦城小程序  官方发布列表页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult OfficialList(double cid = 0,double scid = 0)
        {
            ViewBag.Cid = cid;
            ViewBag.Scid = scid;
            return View();
        }

        /// <summary>
        /// 静安大悦城小程序  官方发布列表详情页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult OfficialDetail()
        {
            return View();
        }

        /// <summary>
        /// 静安大悦城小程序  我的发言
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> MyComment()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        /// <summary>
        /// 静安大悦城小程序  搜索
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Search()
        {
            return View();
        }
        /// <summary>
        /// 静安大悦城小程序  搜索列表
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> SearchList(string key="",int module=0)
        {
            ViewBag.keyString = key;
            ViewBag.module = module;
            return View();
        }
        #endregion
    }
}