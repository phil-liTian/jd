using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.OrderService.OrderEvent;
using ShoppingMall.Task.OrderService.PackUp;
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
    [RoutePrefix("Order")]
    public class OrderController : BaseController
    {

        /// <summary>
        /// 券过期自动退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/AutoRefund")]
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
        /// 券过期消息订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/Expire/Subscribe")]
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
        [HttpPost]
        [Route("Coupon/Use/Subscribe")]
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
        public JobResponse SendCoupon()
        {
            var result = new JobResponse();
            OrderCouponService.GetInstance.StartSendCoupon();
            //todo

            return result;
        }

        /// <summary>
        /// 扫描自动过期的订单 并添加任务
        /// </summary>
        /// <returns></returns>
        public JobResponse PickUpOverDue()
        {
            var result = new JobResponse();
            PickUpOverDueService.GetInstance.Job();
            //todo

            return result;
        }

        /// <summary>
        /// 自提订单超时处理
        /// </summary>
        /// <returns></returns>
        public JobResponse PickUpOverDueDealWith()
        {
            var result = new JobResponse();
            var service = new PickUpOverDueDealWithService();
            service.Job();
            //todo

            return result;
        }


        /// <summary>
        /// 积分退还任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Bonus/Return")]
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
                result.Message=ex.ToString();
            }

            return result;
        }


        /// <summary>
        /// 订单取消任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("TimeOut/CancelOrder")]
        [RedisLock(expireTime: 180)]
        public JobResponse<string> CancelOrder()
        {
            try
            {
                var service = new OrderService.OrderService();
                service.CancelOrderTask();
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
        [HttpPost]
        [Route("Consume/Job")]
        public JobResponse ConsumeTask() {
            var result = new JobResponse();
            try
            {
                ConsumeTaskService.GetInstance.StartConsumeJob();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message=ex.ToString();   
            }
            return result;
        }

        /// <summary>
        /// 优惠券回滚任务
        /// </summary>
        /// <returns></returns>
        public JobResponse CouponRollback() {
            var result = new JobResponse();
            CouponRollbackTaskService.GetInstance.StartRollbackJob();
            //todo

            return result;
        }

        /// <summary>
        ///  已发货订单超时处理（默认15天）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("TimeOut/SentOrder")]
        [RedisLock(expireTime: 180)]
        public JobResponse<string> SentOrder() {
            try
            {
                OrderService.OrderService orderService = new OrderService.OrderService();
                orderService.AcceptOrder();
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
        [HttpPost]
        [Route("UnPayRemind")]
        [RedisLock(expireTime: 180)]
        public JobResponse UnPayRemind() {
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
        [HttpPost]
        [Route("OrderAccept/Task")]
        [RedisLock(expireTime: 180)]
        public JobResponse OrderAcceptJob() {
            return OrderAcceptService.GetInstance.Job();
        }

        /// <summary>
        /// 获取订单优惠类型
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Promotion/Task")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse<string>> GetOrderPromotionJob() {
            return await OrderCreateEventService.GetInstance.Job();
        }

        /// <summary>
        /// 卓悦订单支付成功消息推送（广告）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("INJOY/OrderPaid/Event")]
        public JobResponse<string> INJOYOrderPaidEvent() {
            return INJOYOrderPaidEventService.GetInstance.Job();
        }
    }
}
