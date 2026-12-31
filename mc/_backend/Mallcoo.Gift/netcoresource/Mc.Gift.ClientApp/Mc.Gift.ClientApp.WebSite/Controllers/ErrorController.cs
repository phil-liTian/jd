using Mc.ClientUser.Auth.CacheClient;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.ClientApp.WebSite.Controllers
{
    public class ErrorController : Controller
    {
        /// <summary>
        /// 错误页
        /// </summary>
        /// <returns></returns>
        public ActionResult Error()
        {
            return View();
        }
    }
}