using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        public ActionResult Invoke()
        {
            return Content("ok");
        }
    }
}