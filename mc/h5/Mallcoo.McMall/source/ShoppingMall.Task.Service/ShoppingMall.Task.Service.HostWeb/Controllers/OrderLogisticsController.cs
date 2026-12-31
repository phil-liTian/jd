using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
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
    /// 订单物流相关
    /// </summary>
    [RoutePrefix("order/logistics")]
    public class OrderLogisticsController : BaseController
    {
        /// <summary>
        /// 获取物流消息任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [Route("job")]
        [HttpPost]
        public JobResponse<string> GetLogisticJob(int limit = 10)
        {
            return OrderLogisticsService.GetInstance.Job(limit);
        }

        /// <summary>
        /// 获取物流实时任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("get")]
        [HttpPost]
        public async Task<JobResponse<string>> GetOrderLogistics(JobRequestInt64 request)
        {
            return await OrderLogisticsService.GetInstance.GetOrderLogistics(request);
        }

        /// <summary>
        /// 获取物流公司
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [Route("get/deliveryCompany")]
        [HttpPost]
        public async Task<JobResponse<string>> GetDeliveryCompany(long mallId)
        {
            return await OrderLogisticsService.GetInstance.GetDeliveryCompany(mallId);
        }
    }
}
