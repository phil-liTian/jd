using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class TestPubController : Controller
    {
        // GET: TestPub
        public ActionResult Index()
        {
            return View();
        }
    }
}