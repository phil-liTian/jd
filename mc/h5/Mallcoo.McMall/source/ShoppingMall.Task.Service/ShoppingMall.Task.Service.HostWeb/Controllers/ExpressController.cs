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
    /// 物流相关
    /// </summary>
    [RoutePrefix("Express")]
    public class ExpressController : BaseController
    {

        /// <summary>
        /// 快递100订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Subscribe/Kuaidi100")]
        [RedisLock(expireTime: 60)]
        public JobResponse ExpressSubscribe() {
            return ExpressSubscribeTaskService.GetInstance.Job();
        }
    }
}
