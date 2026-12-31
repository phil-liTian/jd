using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class LvJCliqueController : BaseController
    {
        // GET: LvJClique
        [HttpGet]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> UserInfoCenter()
        {
            var uid = await GetUID();
            ViewBag.UID = uid;
            return View();
        }
    }
}