using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 加企微活动
    /// </summary>
    [Route("YOS/WeChatAct")]
    public class WeChatActController : BaseController
    {
        /// <summary>
        /// 加企微活动消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendNotify")]
        public JobResponse<string> SendNotify()
        {
            return WeChatActService.GetInstance.SendNotify();
        }
        
        /// <summary>
        /// 京东外呼消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendNotify/JD")]
        public JobResponse<string> SendNotifyForJD()
        {
            return WeChatActService.GetInstance.SendNotifyForJD();
        }

    }
}
