using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.MPAPI.HostCore.Controllers
{
    /// <summary>
    /// 测试
    /// </summary>
    [Route("[controller]/[action]")]
    public class TestController : Controller
    {
        /// <summary>
        /// 构造
        /// </summary>
        public TestController()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public string Invoke()
        {
            return "ok";
        }
    }
}
