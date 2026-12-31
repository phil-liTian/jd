using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.JDVOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// test 
    /// </summary>
    public class TestController : ApiController
    {
        /// <summary>
        /// invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public HttpResponseMessage Invoke() {
            return new HttpResponseMessage() { StatusCode=HttpStatusCode.OK,Content= new StringContent("OK", Encoding.GetEncoding("UTF-8"), "text/plain") };
        }

        [HttpGet]
        [Route("test/count")]
        public string GetMsgCount()
        {
            return "OK-" + JDVOPMsgService.GetInstance.GetMsgCount();
        }

        [HttpGet]
        [Route("test/AllinPay")]
        public async Task<object> AllinPayTest() {
            return await TestService.GetInstance.AllinPayTest();
        }
    }
}
