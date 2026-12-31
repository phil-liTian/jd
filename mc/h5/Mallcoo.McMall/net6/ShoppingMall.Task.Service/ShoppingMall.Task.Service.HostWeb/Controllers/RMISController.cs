using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.RMIS;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 昂捷相关
    /// </summary>
    [Route("RMIS")]
    public class RMISController : ControllerBase
    {

        /// <summary>
        /// 订单出库
        /// </summary>
        /// <returns></returns>
        [HttpPost("Order/InOutStore")]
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
