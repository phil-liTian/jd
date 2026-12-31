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
    /// 满减相关
    /// </summary>
    [Route("moneyoff")]
    public class MoneyOffController : BaseController
    {

        /// <summary>
        /// 满减预算回退任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("budget/return")]
        public JobResponse<string> BudgetReturn() {
            return BudgetReturnTaskService.GetInstance.Job();
        }
    }
}
