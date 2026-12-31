using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 合肥万科
    /// </summary>
    public class HFWKController : BaseController
    {
        // GET: HFWK
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QROpenUser(string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                return RedirectError();
            }
            var uid = await GetUID();
            if (uid > 0)
            {
                //跳转到开卡
                return RedirectToAction("QROpenCard", new { q });
            }
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QROpenCard(string q)
        {
            var uid = await GetUID();
            if (uid > 0)
            {
                ViewBag.UID = uid;
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> OwnerValid() {
            var uid = await GetUID();
            if (uid > 0)
            {
                return View();
            }
            return RedirectLogin();
        }
    }
}