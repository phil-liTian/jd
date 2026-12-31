using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// test invoke
    /// </summary>
    public class TestController : ControllerBase
    {
        /// <summary>
        /// test invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Test/Invoke")]
        public HttpResponseMessage Invoke() {
            return new HttpResponseMessage { Content = new StringContent("OK", Encoding.GetEncoding("UTF-8"), "text/plain") };
        }
    }
}
