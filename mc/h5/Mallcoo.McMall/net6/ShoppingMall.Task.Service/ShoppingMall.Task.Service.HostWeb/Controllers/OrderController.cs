using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.OrderService.OrderEvent;
using ShoppingMall.Task.OrderService.PackUp;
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
    /// 订单相关
    /// </summary>
    [Route("Order")]
    public class OrderController : BaseController
    {

        /// <summary>
        /// 券过期自动退款
        /// </summary>
        /// <returns></returns>
        [HttpPost("Coupon/AutoRefund")]
        public JobResponse<string> CouponAutoRefund()
        {
            try
            {
                OrderCouponService.GetInstance.StartAutoRefund();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 券过期消息订阅（废弃）
        /// </summary>
        /// <returns></returns>
        [HttpPost("Coupon/Expire/Subscribe")]
        public JobResponse<string> CouponExpireSubscribe()
        {
            try
            {
                OrderCouponService.GetInstance.CouponExpireSubscribe();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 券核销消息订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost("Coupon/Use/Subscribe")]
        public JobResponse<string> CouponUseSubscribe()
        {
            try
            {
                OrderCouponUseService.GetInstance.CouponUseSubscribe();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 发券任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendCoupon")]
        public JobResponse<string> SendCoupon()
        {
            try
            {
                OrderCouponService.GetInstance.StartSendCoupon();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }

            return JobResponse.Ok("发券成功");
        }

        /// <summary>
        /// 扫描自动过期的订单 并添加任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("PickUpOverDue")]
        public JobResponse<string> PickUpOverDue()
        {
            var result = new JobResponse();
            try
            {
                PickUpOverDueService.GetInstance.Job();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 自提订单超时处理
        /// </summary>
        /// <returns></returns>
        [HttpPost("PickUpOverDueDealWith")]
        public JobResponse<string> PickUpOverDueDealWith()
        {
            try
            {
                PickUpOverDueDealWithService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }


        /// <summary>
        /// 积分退还任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Bonus/Return")]
        [RedisLock(expireTime: 60)]
        public JobResponse BonusReturn()
        {
            var result = new JobResponse();
            try
            {
                BonusReturnService.ReturnBonusJob();
            }
            catch (Exception ex)
            {

                result.Code = -1;
                result.Message = ex.ToString();
            }

            return result;
        }


        /// <summary>
        /// 订单取消任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("TimeOut/CancelOrder")]
        [RedisLock(expireTime: 180)]
        public JobResponse<string> CancelOrder(int limit=20)
        {
            try
            {
                OrderService.OrderService.GetInstance.CancelOrderTask(limit);
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.ToString());
            }

            return JobResponse.Ok("");
        }

        /// <summary>
        /// 消费积分任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Consume/Job")]
        public JobResponse ConsumeTask()
        {
            var result = new JobResponse();
            try
            {
                ConsumeTaskService.GetInstance.StartConsumeJob();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 优惠券回滚任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("CouponRollback")]
        public JobResponse<string> CouponRollback()
        {
            try
            {
                CouponRollbackTaskService.GetInstance.StartRollbackJob();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        ///  已发货订单超时处理（默认15天）
        /// </summary>
        /// <returns></returns>
        [HttpPost("TimeOut/SentOrder")]
        [RedisLock(expireTime: 180)]
        public JobResponse<string> SentOrder()
        {
            try
            {
                OrderService.OrderService.GetInstance.AcceptOrder();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.ToString());
            }

            return JobResponse.Ok("");
        }


        /// <summary>
        /// 未支付订单提醒
        /// </summary>
        [HttpPost("UnPayRemind")]
        [RedisLock(expireTime: 180)]
        public JobResponse UnPayRemind()
        {
            var result = new JobResponse();
            try
            {
                OrderNewService.GetInstance.UnPayRemind();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 订单受理任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("OrderAccept/Task")]
        [RedisLock(expireTime: 180)]
        public JobResponse OrderAcceptJob()
        {
            return OrderAcceptService.GetInstance.Job();
        }

        /// <summary>
        /// 获取订单优惠类型
        /// </summary>
        /// <returns></returns>
        [HttpPost("Promotion/Task")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse<string>> GetOrderPromotionJob()
        {
            return await OrderCreateEventService.GetInstance.Job();
        }

        /// <summary>
        /// 卓悦订单支付成功消息推送（广告）
        /// </summary>
        /// <returns></returns>
        [HttpPost("INJOY/OrderPaid/Event")]
        public JobResponse<string> INJOYOrderPaidEvent()
        {
            return INJOYOrderPaidEventService.GetInstance.Job();
        }


        /// <summary>
        /// 微信发货信息录入任务
        /// </summary>
        /// <param name="maxExecute"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost("Wx/OrderInfo/Upload")]
        public async Task<JobResponse<string>> WxUploadOrderInfoJob(int maxExecute = 3, int limit = 10)
        {
            return await WxUploadOrderInfoTaskService.GetInstance.Job(maxExecute, limit);
        }
    }
}
