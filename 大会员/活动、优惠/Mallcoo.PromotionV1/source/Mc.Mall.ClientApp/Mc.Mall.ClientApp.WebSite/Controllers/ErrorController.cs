using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 错误提示页
    /// </summary>
    public class ErrorController : BaseController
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