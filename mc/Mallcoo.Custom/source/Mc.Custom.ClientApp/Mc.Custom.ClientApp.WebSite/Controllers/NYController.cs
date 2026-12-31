using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mobile.WebSite.Util;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class NYController : BaseController
    {
        [HttpGet]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult QR()
        {
            return View();
        }
    }
}