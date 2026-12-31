using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖店Controller
    /// </summary>
    [Route("DouDian")]
    public class DouDianController : ControllerBase
    {
        #region Token
        /// <summary>
        /// 创建token
        /// </summary>
        /// <returns></returns>
        [HttpPost("CreateToken")]
        [HttpGet("CreateToken")]
        public async Task<JobResponse<string>> CreateToken()
        {
            return await TokenService.GetInstance.CreateToken();
        }

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <returns></returns>
        [HttpPost("RefreshToken")]
        [HttpGet("RefreshToken")]
        public async Task<JobResponse<string>> RefreshToken()
        {
            return await TokenService.GetInstance.RefreshToken();
        }
        #endregion


        #region 消息
        /// <summary>
        /// 抖店通知消 息消费
        /// </summary>
        /// <returns></returns>
        [HttpPost("MsgConsume")]
        [HttpGet("MsgConsume")]
        public async Task<JobResponse<string>> MsgConsume()
        {
            return await MsgPoolService.GetInstance.MsgConsume();
        }
        #endregion

        /// <summary>
        /// 抖店订单发货
        /// </summary>
        /// <returns></returns>
        [HttpPost("OrderDeliver")]
        [HttpGet("OrderDeliver")]
        public async Task<JobResponse<string>> OrderDeliver()
        {
            return await OrderDeliverService.GetInstance.OrderDeliver();
        }
    }
}