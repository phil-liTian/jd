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
    /// 酉无忌酒局活动Controller
    /// </summary>
    [Route("YOS/WineActivity")]
    public class WineActivityController : BaseController
    {
        /// <summary>
        /// 推送酒局合成消息
        /// </summary>
        /// <returns></returns>
        [HttpPost("ComposedNotify")]
        public JobResponse<string> ComposedNotify()
        {
            return WineActivityService.GetInstance.Notify();
        }
    }
}