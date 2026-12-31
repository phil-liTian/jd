using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class LKFController : BaseController
    {
        // GET: LKF
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QueryConsume()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> EntityCoupon()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
        }
    }
}