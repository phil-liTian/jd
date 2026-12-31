using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.TS.HostWeb.Controllers
{
    /// <summary>
    /// 测试api
    /// </summary>
    [ApiController]
    [Route("test")]
    public class TestController : ControllerBase
    {
        private const string OK = "OK";

        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        [Route("invoke")]
        [HttpGet]
        public string Invoke()
        {
            return OK;
        }
        
    }
}