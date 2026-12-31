using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        public string Invoke()
        {
            return "OK";
        }
    }
}