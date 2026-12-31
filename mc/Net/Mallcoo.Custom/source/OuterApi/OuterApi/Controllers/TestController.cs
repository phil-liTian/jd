using OuterApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class TestController : BaseApiController
    {
        /// <summary>
        /// 点火及心跳支持
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IHttpActionResult Invoke()
        {
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("OK") });
        }

        [HttpPost]
        public async Task<TestResponse> InvokeTest(TestRequest request)
        {
            return new TestResponse() { Text = request.Text, Message = "ok" };
        }

        [HttpGet]
        public async Task<IHttpActionResult> Log()
        {
            await Util.LoggerHelper.GetInstance.LogInfo("Info");
            await Util.LoggerHelper.GetInstance.LogWaring("Waring");
            await Util.LoggerHelper.GetInstance.LogError("Error");
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("OK") });
        }
    }
}