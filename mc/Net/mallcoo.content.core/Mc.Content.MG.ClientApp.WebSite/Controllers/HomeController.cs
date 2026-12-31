using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MG.ClientApp.WebSite.Controllers
{
    public class HomeController :Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Error(string msg="")
        { 
            ViewBag.msg = msg;
            return View();

        }


    }
}