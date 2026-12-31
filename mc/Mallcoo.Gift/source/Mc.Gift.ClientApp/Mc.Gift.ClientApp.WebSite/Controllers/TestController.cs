using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {

        [HttpGet]
        public ContentResult Invoke()
        {
            return Content("OK");
        }
    }
}