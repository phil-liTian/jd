using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class OtherController : BaseController
    {
        /// <summary>
        /// 敬请期待
        /// </summary>
        /// <returns></returns>
        public ActionResult ComingSoon()
        {
            return View();
        }

    }
}