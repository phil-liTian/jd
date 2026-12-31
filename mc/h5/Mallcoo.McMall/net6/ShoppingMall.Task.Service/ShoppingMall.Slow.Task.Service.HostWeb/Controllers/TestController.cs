using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.JDVOP;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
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

    }
}
