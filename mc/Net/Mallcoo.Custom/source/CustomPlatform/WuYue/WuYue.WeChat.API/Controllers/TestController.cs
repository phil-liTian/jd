using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.WeChat.Service;

namespace WuYue.WeChat.API.Controllers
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

        [Route("Invoke2")]
        [HttpGet]
        public async Task<IHttpActionResult> Invoke2()
        {
            return Json(await AppActiveDailyCountService.GetTestData());
        }
    }
}
