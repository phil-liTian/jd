using Mc.MemberPro.Code;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service.Message.SDK.Service
{
    /// <summary>
    /// 购买/续费 消息通知
    /// </summary>
    public class PaySuccess : BaseMessageConfig, IMessageHandle
    {
        #region 发送配置ID
        //消息模块ID
        private const string BUSINESSMODULE_ID = "vip";
        //消息节点ID
        private const string BUSINESSNODE_ID = "vip_paysuccess";
        #endregion

        /// <summary>
        /// 执行待处理任务
        /// </summary>
        /// <param name="messageTask">待处理任务</param>
        /// <param name="msgAuthList">用户订阅授权记录</param>
        /// <returns></returns>
        async Task IMessageHandle.HandleTask(MemberPlusMessageTask messageTask, List<MsgAuthRecord> msgAuthList)
        {
            //此处仅发放 购买/续费/激活 的消息
            if (messageTask.OperateType != Enum.MemberPlusOperateType.Pay && messageTask.OperateType != Enum.MemberPlusOperateType.Renew
                && messageTask.OperateType != Enum.MemberPlusOperateType.Activate) { return; }

            #region 调用消息中心接口发送消息
            Dictionary<string, string> paramDic = new Dictionary<string, string>
            {
                { "vipshowname", messageTask.MemberPlusName },
                { "expiretime", messageTask.MemberPlusExpireTime.ToString("yyyy年MM月dd日") },
                { "orderstarttime", messageTask.OrderEnableTime.ToString("yyyy年MM月dd日") },
                { "ordertype", messageTask.OperateType.GetDesc() }
            };
            await base.SendMessage(messageTask, msgAuthList, BUSINESSMODULE_ID, BUSINESSNODE_ID, paramDic);
            #endregion
        }
    }
}
