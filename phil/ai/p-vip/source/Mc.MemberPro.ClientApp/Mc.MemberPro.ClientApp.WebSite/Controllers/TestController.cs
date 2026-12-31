using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.MemberPro.ClientApp.WebSite.Model;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.TestControllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : Controller
    {
        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}