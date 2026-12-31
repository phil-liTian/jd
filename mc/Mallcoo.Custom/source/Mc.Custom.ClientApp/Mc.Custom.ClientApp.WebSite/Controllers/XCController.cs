using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 新城定制
    /// </summary>
    public class XCController : BaseController
    {
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="s">小票类型</param>
        /// <param name="d">交易号</param>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QR(string s, string d)
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            if (string.IsNullOrWhiteSpace(s))
                return Json(new { m = 0, e = "s参数为空" }, JsonRequestBehavior.AllowGet);
            if (string.IsNullOrWhiteSpace(d))
                return Json(new { m = 0, e = "d参数为空" }, JsonRequestBehavior.AllowGet);

            return View();
        }

        /// <summary>
        /// 扫码积分记录
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PointRecords()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 扫码积分成功
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PointSucceed()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 扫码积分失败
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PointFailed()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 报名页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Apply()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 报名结果页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ApplyResult()
        {
            return View();
        }

        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ZCAuth()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }
    }
}