using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.Task.OrderService.Group;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{

    /// <summary>
    /// 拼团相关
    /// </summary>
    [Route("Group")]
    public class GroupController : BaseController
    {
        /// <summary>
        /// 拼团时间到期任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("AutoScanOrder")]
        [RedisLock(expireTime: 60)]
        public JobResponse AutoScanOrder() {
            GroupOrderService.GetInstance.AutoScanGroupOrder();
            return new JobResponse();
        }

        /// <summary>
        /// 拼团订单到期自动处理
        /// </summary>
        /// <returns></returns>
        [HttpPost("AutoHandleOrder")]
        [RedisLock(expireTime: 60)]
        public JobResponse AutoHandleOrder() {
            GroupOrderService.GetInstance.AutoCompleteGroupOrder();
            return new JobResponse();
        }


        /// <summary>
        /// 拼团活动过期处理
        /// </summary>
        /// <returns></returns>

        [HttpPost("expire/handle")]
        public JobResponse<string> ExpireHandle(int limit = 3)
        {
            return GroupOrderService.GetInstance.ExpireHandle(limit);
        }
    }
}
