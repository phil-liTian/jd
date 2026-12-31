using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.OrderEvent;
using ShoppingMall.Task.Service.HostWeb.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单相关MQ推送
    /// </summary>
    [Route("OrderMQ")]
    public class OrderMQController : ControllerBase
    {

        /// <summary>
        /// 订单MQ消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("PostOrdersToMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse PostOrdersToMQ() {
            var result = new JobResponse();
            try
            {
                PostSaleToMQTaskService.PostOrdersToMQ();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 退单MQ消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("PostReturnOrdersToMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse PostReturnOrdersToMQ() {
            var result = new JobResponse();
            try
            {
                PostReturnSaleToMQTaskService.PostReturnOrdersToMQ();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 订单相关节点事件推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("OrderEventToMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse OrderEventToMQ() {
            var result = new JobResponse();
            try
            {
                OrderEventService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// sku维度购买事件消息订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost("SkuBoughtEventToMQ")]
        [RedisLock(expireTime: 60)]
        public JobResponse SkuBoughtEventToMQ() {
            var result = new JobResponse();
            try
            {
                SkuBoughtEventService.GetInstance.SkuBoughtSubscribe();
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
