using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MemberPro.Taskz.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单相关
    /// </summary>
    [Route("Order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderTaskService orderTaskService;
        public OrderController(OrderTaskService orderTaskService)
        {
            this.orderTaskService = orderTaskService;
        }
        /// <summary>
        /// 订单自动过期任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("OrderExpire")]
        public async Task<JobResponse> OrderExpire()
        {
            return await orderTaskService.OrderExpire();
        }
    }
}
