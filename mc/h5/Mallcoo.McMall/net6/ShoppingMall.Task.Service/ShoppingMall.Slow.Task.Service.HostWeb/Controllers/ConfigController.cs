using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Slow.Task.Service.HostWeb.Filter;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 配置相关任务
    /// </summary>
    [Route("Config")]
    public class ConfigController : ControllerBase
    {
        /// <summary>
        /// 定时更新积分商城商户的商户信息任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("ShopInfoAutoUpdate")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> ShowShopListAutoUpdate(int pageSize = 100)
        {
            return ShowShopListAutoUpdateService.GetInstance.AutoUpdate(pageSize);
        }
    }
}
