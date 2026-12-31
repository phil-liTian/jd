using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb.Controllers
{
    /// <summary>
    /// test
    /// </summary>
    [RoutePrefix("Test")]
    public class TestController : BaseApiController
    {
        private const string OK = "OK";

        /// <summary>
        /// invoke
        /// </summary>
        /// <returns></returns>
        [Route("Invoke")]
        [HttpGet]
        public string Invoke()
        {
            return OK;
        }
    }
}