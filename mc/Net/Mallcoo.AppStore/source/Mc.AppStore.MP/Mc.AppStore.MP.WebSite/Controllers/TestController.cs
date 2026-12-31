using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.AppStore.MP.WebSite.Controllers
{
    public class TestController : Controller
    {
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}