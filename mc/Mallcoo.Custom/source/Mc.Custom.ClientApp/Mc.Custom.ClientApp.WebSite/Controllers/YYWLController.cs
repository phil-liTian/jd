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
    public class YYWLController : BaseController
    {
        /// <summary>
        /// 实名认证
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> RealName()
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