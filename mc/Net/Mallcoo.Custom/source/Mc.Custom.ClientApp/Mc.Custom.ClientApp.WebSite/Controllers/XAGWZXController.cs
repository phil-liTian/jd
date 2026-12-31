using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class XAGWZXController : BaseController
    {
        /// <summary>
        /// 判断登录过渡页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Index()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
    }
}