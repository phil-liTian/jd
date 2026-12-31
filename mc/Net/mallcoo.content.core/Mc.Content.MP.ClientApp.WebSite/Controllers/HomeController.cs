using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.MP.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 出错咯
        /// </summary>
        /// <returns></returns>
        public ActionResult Error()
        {
            return View();
        }
	}
}