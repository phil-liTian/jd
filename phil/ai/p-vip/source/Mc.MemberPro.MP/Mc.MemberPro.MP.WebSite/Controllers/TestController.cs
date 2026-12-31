using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.MemberPro.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    [Route("Test")]
    [ApiController]
    public class TestController : Controller
    {
        /// <summary>        
        ///  点火  
        /// </summary> 
        /// <returns></returns>        
        [Route("Invoke")]
        [HttpGet]
        public string Invoke()
        {
            string textMe = "OK";

            return textMe;
        }
    }
}