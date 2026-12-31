using Microsoft.AspNetCore.Mvc;

namespace Mc.Face.Service.HostWeb.Controllers
{
    /// <summary>
    /// 测试
    /// </summary>
    public class TestController : BaseApiController
    {
        /// <summary>
        /// 测试服务连接方法
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Test()
        {
            return "OK";
        }

        /// <summary>
        /// 测试服务连接方法
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
