using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.ThirdPartyOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方订单相关
    /// </summary>
    [RoutePrefix("ThirdOrder")]
    public class ThirdOrderController : ApiController
    {

        /// <summary>
        /// 第三方订单下单 todo 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ThirdPartyOrderBuy")]
        public async Task<JobResponse> ThirdPartyOrderBuy()
        {
            var result = new JobResponse();
            ThirdPartyOrderBuyTaskService service = new ThirdPartyOrderBuyTaskService();
            await service.DisposeThirdPartyOrder();
            return result;
        }

        /// <summary>
        /// 通联订单充值任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("AllinPay/Recharge")]
        public async Task<JobResponse<string>> ThirdAllinPayOrderTask()
        {
            return await ThirdAllinPayOrderTaskService.GetInstance.Job();
        }



        /// <summary>
        /// 第三方订单退单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ThirdPartyAfsOrder")]
        [RedisLock(expireTime: 10)]
        public async Task<JobResponse<string>> ThirdPartyAfsOrder()
        {
            ThirdPartyAfsOrderTaskService service = new ThirdPartyAfsOrderTaskService();
            return await service.DisposeThirdPartyAfsOrder();
        }

        /// <summary>
        /// 第三方订单创建
        /// 10 |福禄订单创建
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("create")]
        public async Task<JobResponse<string>> ThirdOrderCreate(int source3TP) {
            return await ThirdOrderCreateService.GetInstance.CreateOrder(source3TP);
        }
    }
}
