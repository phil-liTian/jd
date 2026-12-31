using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Service.HostCore.Controllers
{
    [Route("test")]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// 测试用
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("invoke")]
        public string Invoke()
        {
            return "OK";
        }
    }
}
