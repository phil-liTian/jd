using Mc.Mobile.WebSite.Util.Controllers;
using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Promotion.WebSite.Controllers
{
    public class TestController : BasicController
    {
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        //[CheckLogin]
        public ActionResult Index()
        {
            return View();
        }
    }
}