using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service.Message.SDK.Service
{
    /// <summary>
    /// 即将过期的消息推送
    /// </summary>
    public class BeAboutToExpire : BaseMessageConfig, IMessageHandle
    {
        #region 发送配置ID
        //消息模块ID
        private const string BUSINESSMODULE_ID = "vip";
        //消息节点ID
        private const string BUSINESSNODE_ID = "vip_inviterenewal";
        #endregion

        /// <summary>
        /// 待执行任务处理
        /// </summary>
        /// <param name="messageTask">待执行任务实体</param>
        /// <param name="msgAuthList">用户订阅授权记录</param>
        /// <returns></returns>
        async Task IMessageHandle.HandleTask(MemberPlusMessageTask messageTask, List<MsgAuthRecord> msgAuthList)
        {
            //此处仅发放 已过期 的消息
            if (messageTask.OperateType != Enum.MemberPlusOperateType.BeAboutToExpire) { return; }

            #region 调用消息中心接口发送消息
            Dictionary<string, string> paramDic = new Dictionary<string, string>
            {
                { "vipshowname", messageTask.MemberPlusName },
                { "expiretime", messageTask.MemberPlusExpireTime.ToString("yyyy年MM月dd日") },
                { "remaindays", messageTask.MemberPlusDaysRemaining.ToString() },
            };
            await base.SendMessage(messageTask, msgAuthList, BUSINESSMODULE_ID, BUSINESSNODE_ID, paramDic);
            #endregion
        }
    }
}
