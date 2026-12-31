using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.XKCUN;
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
    [RoutePrefix("XKCUN")]
    public class XKCUNController : ApiController
    {

        /// <summary>
        /// 商品变更回调任务
        /// </summary>
        /// <returns></returns>
        [Route("Prodcut/CallBack")]
        [HttpPost]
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
        [Route("OrderPay/CallBack")]
        [HttpPost]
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
        [Route("CodeVerify/Notification")]
        [HttpPost]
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
        [Route("Refund/CallBack")]
        [HttpPost]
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
        [Route("CodeSend/Notification")]
        [HttpPost]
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
        [Route("Sync/SuitShop")]
        [HttpPost]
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
