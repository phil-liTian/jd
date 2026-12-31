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
    /// 酉无忌送祝福Controller
    /// </summary>
    [Route("YOS/WineBlessActivity")]
    public class WineBlessActivityController : BaseController
    {
        /// <summary>
        /// 推送活动发券消息
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendCouponNotify")]
        public JobResponse<string> SendCouponNotify()
        {
            return WineBlessActivityService.GetInstance.SendCouponNotify();
        }
        /// <summary>
        /// 送祝福活动排名更新任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("UpdateBlessRank")]
        public JobResponse<string> UpdateBlessRank()
        {
            return WineBlessActivityService.GetInstance.UpdateBlessRank();
        }
        //[HttpGet]
        //[Route("ResetBlessRank")]
        //public JobResponse ResetBlessRank()
        //{
        //    return WineBlessActivityService.GetInstance.ResetBlessRank();
        //}
    }
}