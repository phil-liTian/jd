using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.XKCUN;
using ShoppingMall.Task.Service.HostWeb.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{

    /// <summary>
    /// 享库存相关回调任务
    /// </summary>
    [Route("XKCUN")]
    public class XKCUNController : ControllerBase
    {

        /// <summary>
        /// 商品变更回调任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Prodcut/CallBack")]
        [RedisLock(expireTime: 60)]
        public async Task<JobResponse> ProdcutCallBack()
        {
            var result = new JobResponse();
            try
            {
               return await XKCUNService.GetInstance.ProductChangeTask();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
           
            return result;
        }

        /// <summary>
        /// 订单支付回调任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("OrderPay/CallBack")]
        [RedisLock(expireTime: 60)]
        public JobResponse OrderPayCallBack()
        {
            var result = new JobResponse();
            try
            {
               return XKCUNService.GetInstance.OrderPayCallBack();
            }
            catch (Exception ex)
            {

                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 核销通知任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("CodeVerify/Notification")]
        [RedisLock(expireTime: 60)]
        public JobResponse CodeVerifyNotification()
        {
            var result = new JobResponse();
            //todo
            return result;
        }

        /// <summary>
        /// 退款回调任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Refund/CallBack")]
        [RedisLock(expireTime: 60)]
        public JobResponse RefundCallBack()
        {
            var result = new JobResponse();
            try
            {
               return XKCUNService.GetInstance.RefundCallBack();
            }
            catch (Exception ex)
            {

                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 出券通知任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("CodeSend/Notification")]
        [RedisLock(expireTime: 60)]
        public JobResponse CodeSendNotification()
        {
            var result = new JobResponse();
            try
            {
               return XKCUNService.GetInstance.CodeSendNotification();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 更新享库存适用商户
        /// </summary>
        /// <returns></returns>
        [HttpPost("Sync/SuitShop")]
        public async Task<JobResponse> SyncSuitShop() {
            var result = new JobResponse();
            try
            {
               await XKCUNService.GetInstance.SyncSuitShop();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
