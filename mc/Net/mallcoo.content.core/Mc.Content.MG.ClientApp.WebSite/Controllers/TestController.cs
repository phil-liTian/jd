using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MG.ClientApp.WebSite.Controllers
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