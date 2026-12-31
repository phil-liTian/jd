using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.RMIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 昂捷相关
    /// </summary>
    [RoutePrefix("RMIS")]
    public class RMISController : ApiController
    {

        /// <summary>
        /// 订单出库
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/InOutStore")]
        [RedisLock(expireTime: 10)]
        public JobResponse OrderInOutStore() {
            var result = new JobResponse();
            try
            {
                InOutStoreTaskService.GetInstance.Execute();
            }
            catch (Exception ex) 
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
