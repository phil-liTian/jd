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
    /// 满减相关
    /// </summary>
    [RoutePrefix("moneyoff")]
    public class MoneyOffController : BaseController
    {

        /// <summary>
        /// 满减预算回退任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("budget/return")]
        public JobResponse<string> BudgetReturn() {
            return BudgetReturnTaskService.GetInstance.Job();
        }
    }
}
