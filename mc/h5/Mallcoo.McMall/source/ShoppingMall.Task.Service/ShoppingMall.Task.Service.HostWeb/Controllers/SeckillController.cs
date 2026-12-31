using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 秒杀相关
    /// </summary>
    public class SeckillController : BaseController
    {

        /// <summary>
        /// 秒杀活动过期处理
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        [Route("seckill/expire/handle")]
        public JobResponse<string> ExpireHandle(int limit = 3) {
            return SeckillService.GetInstance.ExpireHandle(limit);
        }
    }
}
