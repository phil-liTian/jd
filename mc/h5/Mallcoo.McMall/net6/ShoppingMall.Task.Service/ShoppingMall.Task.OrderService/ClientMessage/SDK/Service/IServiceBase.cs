using ShoppingMall.Entity.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    public interface IServiceBase
    {
        /// <summary>
        /// 获取接口参数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        void GetParam(ClientMessageTask task);
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        void SendClientMessage();

        /// <summary>
        /// 任务执行成功
        /// </summary>
        /// <param name="taskId"></param>
        void TaskFinish(string msg);
    }
}
