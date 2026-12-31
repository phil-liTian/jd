using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.AppStore.ClientAPI.Controllers
{
    /// <summary>
    /// TestController
    /// </summary>
    [Route("Test")]
    [ApiController]
    public class TestController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet("Invoke")]
        public ActionResult Invoke()
        {
            return Content("OK");
        }
    }
}