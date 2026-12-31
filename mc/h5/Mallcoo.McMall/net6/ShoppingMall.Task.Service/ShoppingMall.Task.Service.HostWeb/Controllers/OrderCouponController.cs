using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.OrderCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ContractModel;
using ShoppingMall.Task.OrderService.Model.Coupon;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 券订单相关
    /// </summary>
    [Route("OrderCoupon")]
    public class OrderCouponController : BaseController
    {

        /// <summary>
        /// 券撤销订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost("CouponUseCancel/Subscribe")]
        public JobResponse CouponUseCancelSubscribe()
        {
            var result = new JobResponse();
            try
            {
                CouponUseCancelService.GetInstance.CouponUseCancel();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 券过期订阅（废弃）
        /// </summary>
        /// <returns></returns>
        [HttpPost("CouponExpire/Subscribe")]
        public JobResponse<string> CouponExpireSubscribeForTopic()
        {
            try
            {
                return OrderCouponService.GetInstance.CouponExpireSubscribeForTopic();
            }
            catch (Exception ex)
            {
                return JobResponse<string>.Bad(ex.Message);
            }
        }

        /// <summary>
        /// 券过期订阅-标准（消息总线）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Expire/Notify")]
        public ResponseModel CouponExpireSubscribe(ExpireNotifyInfo request)
        {
            var result = new ResponseModel();
            try
            {
                var isOk = OrderCouponService.GetInstance.CouponExpireHandle(request);
            }
            catch (Exception ex)
            {
                result.Code= -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 券过期订阅-抖音（消息总线）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Tiktok/Expire/Notify")]
        public ResponseModel CouponExpireSubscribeForTiktok(ExpireNotifyInfo request)
        {
            var result = new ResponseModel();
            try
            {
                var isOk = OrderCouponService.GetInstance.CouponExpireHandle(request);
            }
            catch (Exception ex)
            {
                result.Code= -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
