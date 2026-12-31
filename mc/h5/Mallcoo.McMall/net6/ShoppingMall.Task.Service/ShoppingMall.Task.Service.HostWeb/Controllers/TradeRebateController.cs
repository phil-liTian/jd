using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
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
    [Route("[controller]/[action]")]
    public class TradeRebateController : BaseController
    {

        /// <summary>
        /// 资金解冻任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JobResponse<string> TradeRebateThaw() {
            try
            {
                TradeRebateThawTaskService.GetInstance.StartThawJob();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }

            return JobResponse.Ok("资金解冻成功");
        }


    }
}
