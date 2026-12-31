using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 昆明大悦城
    /// </summary>
    public class KMDYCController : BaseController
    {
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CMBCReg()
        {
            ViewBag.UID = await GetUID();
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CMBCRegSuccess()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CMBCRegRedirect()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = await GetUID();
            return View();
        }
    }
}