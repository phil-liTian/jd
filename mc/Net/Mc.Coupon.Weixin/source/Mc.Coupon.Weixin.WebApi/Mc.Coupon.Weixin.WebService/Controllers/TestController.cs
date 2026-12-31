using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebService.Controllers
{
    [RoutePrefix("Test")]
    public class TestController : ApiController
    {
        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        [Route("Invoke")]
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
