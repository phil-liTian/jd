using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// test invoke
    /// </summary>
    [Route("test")]
    [ApiController]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet("invoke")]
        public string Invoke()
        {
            return "OK";
        }
    }
}
