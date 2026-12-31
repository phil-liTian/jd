using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.Fulu;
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
    /// 福禄相关
    /// </summary>
    [RoutePrefix("fulu")]
    public class FuluController : BaseController
    {

        /// <summary>
        /// 商品变更
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("handel/product/notify")]
        public JobResponse<string> HandelProductChange()
        {
            return FuluService.GetInstance.HandelProductChange();
        }

        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("handel/oredr/notify")]
        public async Task<JobResponse<string>> HandelOrderNotify()
        {
            return await FuluService.GetInstance.HandelOrderNotify();
        }
        /// <summary>
        /// 订单卡密任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("handel/oredr/card")]
        public JobResponse<string> HandelOrderCardTask()
        {
            return FuluService.GetInstance.HandelOrderCardTask();
        }


        /// <summary>
        /// 获取订单的卡密信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get/ordercard")]
        public async Task<JobResponse<string>> GetOrderCard(JobRequestInt64 request)
        {
            return await FuluService.GetInstance.GetOrderCard(request);
        }
    }
}
