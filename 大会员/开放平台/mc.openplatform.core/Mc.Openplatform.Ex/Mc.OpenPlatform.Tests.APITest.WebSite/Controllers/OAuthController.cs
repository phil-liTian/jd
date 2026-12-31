using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.Tests.APITest.WebSite.Controllers
{
    public class OAuthController : Controller
    {
        private bool IsProduct => WebConfig.EnvironmentType == 2;
        // GET: OAuth
        public ActionResult ClientUser()
        {
            ViewBag.IsProduct = IsProduct;
            ViewBag.Host = WebConfig.Site_Client_OAuth;
            return View();
        }

        // GET: OAuth
        public ActionResult MpUser()
        {
            ViewBag.IsProduct = IsProduct;
            ViewBag.Host = WebConfig.Site_Mp_OAuth;
            return View();
        }
    }
}