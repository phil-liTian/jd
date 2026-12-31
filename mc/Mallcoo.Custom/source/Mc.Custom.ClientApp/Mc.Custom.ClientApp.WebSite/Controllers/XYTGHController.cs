using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class XYTGHController : BaseController
    {
        // GET: XYTGH
        /// <summary>
        /// 需要自动登录的页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public  ActionResult ChristmasActivity()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }
    }
}