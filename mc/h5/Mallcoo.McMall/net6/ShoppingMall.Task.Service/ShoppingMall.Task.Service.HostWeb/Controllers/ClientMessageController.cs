using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.ClientMessage;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{

    /// <summary>
    /// 消息推送
    /// </summary>
    [Route("ClientMessage")]
    public class ClientMessageController : BaseController
    {

        /// <summary>
        ///客户端消息推送 
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendMsgJob")]
        [RedisLock(expireTime: 60)]
        public JobResponse SendMsgJob()
        {
            ClientMessageService.Job();
            return new JobResponse();
        }

        /// <summary>
        /// 获取消息模板数据任务
        /// </summary>
        [HttpPost("ScanTask")]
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
        [HttpPost("PickUpRemind")]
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
        [HttpPost("PickUpStartRemind")]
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
        [HttpPost("SeckillMsgJob")]
        public JobResponse<string> SeckillMsgJob() {
            return ShopSeckillMessageService.GetInstance.Job();
        }

    }
}
