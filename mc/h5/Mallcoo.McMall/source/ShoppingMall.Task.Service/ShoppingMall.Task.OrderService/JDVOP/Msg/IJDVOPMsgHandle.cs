using Mc.HF.ContractModels;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg
{
    /// <summary>
    /// JDVOP消息处理接口
    /// </summary>
    internal interface IJDVOPMsgHandle
    {
        /// <summary>
        /// 获取当前处理的类别
        /// </summary>
        /// <returns></returns>
        JDVOPMsgType GetMsgType();

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        JobResponse<string> HandleMsg(JDVOPMsgTask task);
    }
}
