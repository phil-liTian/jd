using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.ClientMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{

    /// <summary>
    /// 消息推送
    /// </summary>
    [RoutePrefix("ClientMessage")]
    public class ClientMessageController : BaseController
    {

        /// <summary>
        ///客户端消息推送 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendMsgJob")]
        [RedisLock(expireTime: 60)]
        public JobResponse SendMsgJob()
        {
            ClientMessageService.Job();
            return new JobResponse();
        }

        /// <summary>
        /// 获取消息模板数据任务
        /// </summary>
        [HttpPost]
        [Route("ScanTask")]
        [RedisLock(expireTime: 60)]
        public JobResponse ScanTask()
        {
            ClientMsgService.Job();
            return new JobResponse();
        }

        /// <summary>
        /// 自提到期提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("PickUpRemind")]
        [RedisLock(expireTime: 60)]
        public JobResponse PickUpRemind()
        {
            ClientPickUpRemindMsgService.Job();
            return new JobResponse();
        }

        /// <summary>
        /// 提货开始提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("PickUpStartRemind")]
        [RedisLock(expireTime: 60)]
        public JobResponse PickUpStartRemind()
        {
            var result = new JobResponse();
            ClientPickUpStartRemindMsgService.Job();
            return result;
        }

        /// <summary>
        /// 秒杀活动上线通知任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SeckillMsgJob")]
        public JobResponse<string> SeckillMsgJob() {
            return ShopSeckillMessageService.GetInstance.Job();
        }

    }
}
