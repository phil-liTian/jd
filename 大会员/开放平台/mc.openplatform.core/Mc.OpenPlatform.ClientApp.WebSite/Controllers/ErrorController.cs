using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Controllers
{
    [Route("Error")]
    public class ErrorController : Controller
    {
        // GET: Error
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}