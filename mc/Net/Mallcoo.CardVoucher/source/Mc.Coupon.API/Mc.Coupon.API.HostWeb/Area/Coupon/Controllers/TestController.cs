using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Coupon.API.HostCore.Area.Coupon.Controllers
{
    /// <summary>
    /// Test
    /// </summary>
    [ApiController]
    [Route("test")]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        [Route("invoke")]
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        /// <summary>
        /// 流程测试
        /// </summary>
        /// <returns></returns>
        [Route("flow")]
        [HttpGet]
        public async Task<APIResponse<List<string>>> Flow()
        {
            APIResponse<List<string>> response = await TestService.GetInstance.Flow();
            return response;
        }
    }
}
