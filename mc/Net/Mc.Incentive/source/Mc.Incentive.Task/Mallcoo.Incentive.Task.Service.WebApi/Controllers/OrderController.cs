
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Mallcoo.Incentive.Task.Service;

namespace Mc.Incentive.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单相关
    /// </summary>
    public class OrderController : ControllerBase
    {
        /// <summary>
        /// 将待扣积分的订单压入任务池中
        /// 读取一条需要扣除积分的订单，并将其加入扣除积分任务表中
        /// </summary>
        [HttpPost]
        [HttpGet]
        [Route("Order/PayToPool")]
        public async Task<JobResponse> PayToPool()
        {
            return await OrderService.GetInstance.PayToPool();
        }

        /// <summary>
        /// 需要扣除积分的订单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/GetOrderPay")]
        public async Task<JobResponse> GetOrderPay()
        {
            return await OrderService.GetInstance.GetOrderPay();
        }

        /// <summary>
        /// 处理需要发放赠品的订单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/SendToPool")]
        public async Task<JobResponse> SendToPool()
        {
            return await OrderService.GetInstance.SendToPool();
        }

        /// <summary>
        /// 处理需要发放赠品的订单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/GetOrderSend")]
        public async Task<JobResponse> GetOrderSend()
        {
            return await OrderService.GetInstance.GetOrderSend();
        }

        /// <summary>
        /// 库存回滚任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/StoreRollback")]
        public async Task<JobResponse> StoreRollback()
        {
            return await OrderService.GetInstance.StoreRollback();
        }

        /// <summary>
        /// 订单总发送状态自动更新服务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/SendStateUpdate")]
        public async Task<JobResponse> SendStateUpdate()
        {
            return await OrderService.GetInstance.SendStateUpdate();
        }

        /// <summary>
        /// 推送消息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/PushMq")]
        public async Task<JobResponse<string>> PushMq()
        {
            return await OrderPushMqService.GetInstance.PushMq();
        }


        /// <summary>
        /// 奖励全部发放成功后推送消息通知用户任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("Order/AwardSendSuccessMsgTask")]
        public async Task<JobResponse<string>> AwardSendSuccessMsgTask()
        {
            return await AwardSendMsgService.GetInstance.AwardSendSuccessMsgTask();
        }
    }
}
