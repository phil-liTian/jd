using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public interface IServiceBase
    {
        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="task"></param>
        void GetParam(ImsPickUpMessageTask task);
        /// <summary>
        /// 推送消息队列
        /// </summary>
        void PublishMqMessage();
        /// <summary>
        /// 任务完成操作
        /// </summary>
        void TaskFinish();

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="msg"></param>
        void TaskUpdate(string msg);
    }
}
