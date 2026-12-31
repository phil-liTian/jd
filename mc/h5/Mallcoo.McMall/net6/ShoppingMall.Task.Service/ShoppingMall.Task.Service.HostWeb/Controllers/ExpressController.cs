using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{

    /// <summary>
    /// 物流相关
    /// </summary>
    [Route("Express")]
    public class ExpressController : BaseController
    {

        /// <summary>
        /// 快递100订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost("Subscribe/Kuaidi100")]
        [RedisLock(expireTime: 60)]
        public async Task<JobResponse> ExpressSubscribe()
        {
            return await ExpressSubscribeTaskService.GetInstance.Job();
        }
    }
}
