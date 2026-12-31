using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 星河集团
    /// </summary>
    public class XHController : BaseController
    {
        // GET: XH
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Center()
        {
            var uid = await GetUID();
            ViewBag.UID = uid;
            return View();
        }

        //支付中间页
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Payment()
        {
            //var uid = await GetUID();
            //ViewBag.UID = uid;
            return View();
        }

        // GET: Lease
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Agreement()
        {
            return View();
        }
    }
}