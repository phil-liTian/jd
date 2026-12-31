using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 朝大定制
    /// </summary>
    public class CYDYCController : BaseController
    {
        /// <summary>
        /// 会员权益
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Rights()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> RightsDetail()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> RealName()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> MemberCenter()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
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
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> MemberPlus()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> InviteRewardList()
        {
            //var uid = await GetUID();
            //if (uid == 0)
            //{
            //    return RedirectLogin();
            //}
            //ViewBag.UID = uid;
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> InviteRecord()
        {
            //var uid = await GetUID();
            //if (uid == 0)
            //{
            //    return RedirectLogin();
            //}
            //ViewBag.UID = uid;

            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> InvitePoster()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Invite()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }
        /// <summary>
        /// 实名信息页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult RealNameInfo()
        {
            return View();
        }

    }
}