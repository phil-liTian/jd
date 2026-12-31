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
    [RoutePrefix("TestMP")]
    public class TestMPController : BaseAPIController
    {

        [Route("Invoke")]
        [HttpGet]
        public async Task<IHttpActionResult> Invoke()
        {
            return Json(await AppActiveDailyCountService.GetTestData());
        }
    }
}
