using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service.Message.SDK.Service
{
    /// <summary>
    /// 已过期 消息通知
    /// </summary>
    public class Expire : BaseMessageConfig, IMessageHandle
    {
        #region 发送配置ID
        //消息模块ID
        private const string BUSINESSMODULE_ID = "vip";
        //消息节点ID
        private const string BUSINESSNODE_ID = "vip_expire";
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
            if (messageTask.OperateType != Enum.MemberPlusOperateType.Expire) { return; }

            #region 获取配置的发送时间
            List<MessageCenter.Protocol.Std.SendConfig> sendConfigs = await GetConfig(BUSINESSMODULE_ID, BUSINESSNODE_ID);
            string pushTime = sendConfigs?.FirstOrDefault(x => x.Enabled && x.MallBizNode.MallId == messageTask.MallID)?.Options["PushTime"]?.ToString();
            DateTime? sendAt = null;
            if (!string.IsNullOrWhiteSpace(pushTime))
            {
                //注：已过期的消息推送时间，更改后在第二天生效
                sendAt = Convert.ToDateTime(string.Format("{0} {1}:00", DateTime.Now.ToString("yyyy-MM-dd"), pushTime));
            }
            #endregion

            #region 调用消息中心接口发送消息
            Dictionary<string, string> paramDic = new Dictionary<string, string>
            {
                { "vipshowname", messageTask.MemberPlusName },
                { "expiretime", messageTask.MemberPlusExpireTime.ToString("yyyy年MM月dd日") },
            };
            await base.SendMessage(messageTask, msgAuthList, BUSINESSMODULE_ID, BUSINESSNODE_ID, paramDic, sendAt);
            #endregion
        }
    }
}
