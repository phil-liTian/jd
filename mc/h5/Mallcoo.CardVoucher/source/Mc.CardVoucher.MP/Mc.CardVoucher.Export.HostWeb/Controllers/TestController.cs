using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.Export.HostWeb.Controllers
{
    /// <summary>
    /// 测试api
    /// </summary>
    public class TestController : ControllerBase
    {
        private const string OK = "OK";

        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return OK;
        }

    }
}