using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using YiJia.Tenant.Service;

namespace YiJia.Tenant.API.Controllers
{
    [RoutePrefix("Test")]
    public class TestController : ApiController
    {
        /// <summary>
        /// 点火及心跳支持
        /// </summary>
        /// <returns></returns>
        [Route("Invoke")]
        [HttpGet]
        public IHttpActionResult Invoke()
        {
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("OK") });
        }

    }
}
