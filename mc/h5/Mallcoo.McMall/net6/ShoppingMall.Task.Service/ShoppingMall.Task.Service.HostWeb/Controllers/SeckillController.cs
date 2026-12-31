using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 秒杀相关
    /// </summary>
    [Route("seckill")]
    public class SeckillController : BaseController
    {

        /// <summary>
        /// 秒杀活动过期处理
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        [Route("expire/handle")]
        public JobResponse<string> ExpireHandle(int limit = 3) {
            return SeckillService.GetInstance.ExpireHandle(limit);
        }
    }
}
