using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mobile.WebSite.Util;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallController : BaseController
    {
        /// <summary>
        /// 商场列表
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult List()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Vue()
        {
            return View();
        }
    }
}