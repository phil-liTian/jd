using Mc.Mobile.WebSite.Util.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Promotion.WebSite.Controllers
{
    public class ErrorController : BasicController
    {
        /// <summary>
        /// 错误页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string msg)
        {
            ViewBag.Msg = msg;
            return View();
        }
    }
}