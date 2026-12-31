using Mc.HF.ContractModels;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian.MsgPool
{
    /// <summary>
    /// 消息池消息消费
    /// </summary>
    internal interface IMsgConsume
    {
        /// <summary>
        /// 获取当前处理的消息类别
        /// </summary>
        /// <returns></returns>
        DouDianMsgTagType GetMsgTag();

        /// <summary>
        /// 处理消息
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<JobResponse<string>> HandleMsg(DouDianMsgPoolTask task);
    }
}
