using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public interface IServiceBase
    {
        IMSMessageType GetPublishType();

        /// <summary>
        /// 推送消息队列
        /// </summary>
        void PublishMqMessage(ImsPickUpMessageTask task);
        /// <summary>
        /// 任务完成操作
        /// </summary>
        void TaskFinish(string taskId);

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="msg"></param>
        void TaskUpdate(string taskId,string msg);
    }
}
