using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酉无忌品鉴会活动Controller
    /// </summary>
    [Route("YOS/TastingActivity")]
    public class TastingActivityController : BaseController
    {
        /// <summary>
        /// 品鉴会活动参与成功推送消息任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("ComposedNotify")]
        public JobResponse<string> ComposedNotify()
        {
            return TastingActivityService.GetInstance.Notify();
        }
    }
}