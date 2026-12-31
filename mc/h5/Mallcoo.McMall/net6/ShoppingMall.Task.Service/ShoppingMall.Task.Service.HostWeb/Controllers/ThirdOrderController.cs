using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.ThirdPartyOrder;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方订单相关
    /// </summary>
    [Route("ThirdOrder")]
    public class ThirdOrderController : ControllerBase
    {

        /// <summary>
        /// 第三方订单下单 todo 
        /// </summary>
        /// <returns></returns>
        [HttpPost("ThirdPartyOrderBuy")]
        public async Task<JobResponse<string>> ThirdPartyOrderBuy()
        {
            try
            {
                await ThirdPartyOrderBuyTaskService.GetInstance.DisposeThirdPartyOrder();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 通联订单充值任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("AllinPay/Recharge")]
        public async Task<JobResponse<string>> ThirdAllinPayOrderTask()
        {
            return await ThirdAllinPayOrderTaskService.GetInstance.Job();
        }



        /// <summary>
        /// 第三方订单退单
        /// </summary>
        /// <returns></returns>
        [HttpPost("ThirdPartyAfsOrder")]
        [RedisLock(expireTime: 10)]
        public async Task<JobResponse<string>> ThirdPartyAfsOrder()
        {
            ThirdPartyAfsOrderTaskService service = new ThirdPartyAfsOrderTaskService();
            return await service.DisposeThirdPartyAfsOrder();
        }

        /// <summary>
        /// 第三方订单创建
        /// 10 |福禄订单创建 12 |橙券  13|京东菁选（京东plus）
        /// </summary>
        /// <returns></returns>
        [HttpPost("create")]
        public async Task<JobResponse<string>> ThirdOrderCreate(int source3TP) {
            return await ThirdOrderCreateService.GetInstance.CreateOrder(source3TP);
        }
    }
}
