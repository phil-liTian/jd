using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.Service.HostWeb.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 导入相关
    /// </summary>
    [Route("ImportExcel")]
    public class ImportExcelController : BaseController
    {
        /// <summary>
        /// 批量发货任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("DeliveryTask")]
        [RedisLock(expireTime: 60)]
        public JobResponse DeliveryTask() {
            ImportDeliveryTaskService.Job();
            return new JobResponse();
        }
    }
}