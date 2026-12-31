using Mc.Tuan.API.ContractModel;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.API.Controllers
{
    /// <summary>
    /// cache
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class CacheController : ControllerBase
    {
        /// <summary>
        /// 缓存服务
        /// </summary>
        private static ITuanRateLimiterService tuanRateLimiterService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRateLimiterService>();

        /// <summary>
        /// 执行缓存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ResponseModel<DaemonsStartResult>> DaemonsStart()
        {
            var result = await tuanRateLimiterService.CacheStockLimit();
            return ResponseModel<DaemonsStartResult>.Success(result);
        }
    }
}
