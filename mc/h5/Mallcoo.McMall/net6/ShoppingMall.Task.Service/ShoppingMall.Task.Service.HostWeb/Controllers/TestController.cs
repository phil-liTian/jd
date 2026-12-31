using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.JDVOP;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// test 
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Invoke")]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        [Route("count")]
        public string GetMsgCount()
        {
            return "OK-" + JDVOPMsgService.GetInstance.GetMsgCount();
        }

        [HttpGet]
        [Route("AllinPay")]
        public async Task<object> AllinPayTest()
        {
            return await TestService.GetInstance.AllinPayTest();
        }
    }
}
