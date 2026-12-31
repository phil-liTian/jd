using Mc.HF.ContractModels;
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
    [RoutePrefix("YOS/WeChatAct")]
    public class WeChatActController : BaseController
    {
        /// <summary>
        /// 加企微活动消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendNotify")]
        public JobResponse<string> SendNotify()
        {
            return WeChatActService.GetInstance.SendNotify();
        }
        
        /// <summary>
        /// 京东外呼消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendNotify/JD")]
        public JobResponse<string> SendNotifyForJD()
        {
            return WeChatActService.GetInstance.SendNotifyForJD();
        }

    }
}
