using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service.Message.SDK
{
    /// <summary>
    /// 付费会员消息推送基类
    /// </summary>
    public interface IMessageHandle
    {
        /// <summary>
        /// 处理一批任务
        /// </summary>
        /// <param name="messageTask">待处理任务</param>
        /// <param name="msgAuthList">用户订阅授权记录</param>
        Task HandleTask(MemberPlusMessageTask messageTask, List<MsgAuthRecord> msgAuthList);
    }
}
