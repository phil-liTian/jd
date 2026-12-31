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
    /// 分账相关
    /// </summary>
    public class TradeRebateController : ApiController
    {

        /// <summary>
        /// 资金解冻任务
        /// </summary>
        /// <returns></returns>
        public JobResponse TradeRebateThaw() {
            var result = new JobResponse();
            TradeRebateThawTaskService.GetInstance.StartThawJob();
            //todo

            return result;
        }


    }
}
