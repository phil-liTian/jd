using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
{
    /// <summary>
    /// 会员降级预提醒
    /// </summary>
    public class MemberDeRemindSub
    {
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_MemberDeRemind>("crm2.memberdepreremind.usercenter", "crm2", "crm2.memberdepreremind", MemberDePreRemind);
        }
        private static bool MemberDePreRemind(MQ_Sub_MemberDeRemind sub_memberderemind)
        {
            var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_memberderemind.MallID && t.RefID == sub_memberderemind.UserID.ToString() && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true).Result;
            if (mallcard != null)
            {
                #region 消息中心推送1.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("targetCard", sub_memberderemind.TargetGrade.ToString());
                    parameters.Add("downtime", sub_memberderemind.GradeDownTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    parameters.Add("curvalue", sub_memberderemind.CurrentValue.ToString());
                    parameters.Add("condition", sub_memberderemind.ConditionValue.ToString());
                    parameters.Add("desc", sub_memberderemind.Desc.ToString());
                    parameters.Add("curCard", sub_memberderemind.CurrentGrade.ToString());

                    TemplateMessage templateMessage = new TemplateMessage()
                    {
                        BusinessModuleId = "member",
                        BusinessNodeId = "downgrade",
                        MallId = (int)sub_memberderemind.MallID,
                        Parameters = parameters,
                        UserId = mallcard.UID
                    };
                    //推送消息
                    if (sub_memberderemind.SendTime.HasValue)
                    {
                        if (sub_memberderemind.SendTime.Value.AddMinutes(1) <= DateTime.Now)
                        {
                            var aa = TemplateMessageService.Instance.Send(templateMessage);
                        }
                        else
                        {
                            var aa = TemplateMessageService.Instance.SendAt(sub_memberderemind.SendTime.Value, templateMessage);
                        }
                    }
                    else
                    {
                        var aa = TemplateMessageService.Instance.Send(templateMessage);
                    }
                }
                catch (Exception ex)
                {

                }
                #endregion
                #region 消息中心推送2.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("targetCard", sub_memberderemind.TargetGrade.ToString());
                    parameters.Add("downtime", sub_memberderemind.GradeDownTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    parameters.Add("curvalue", sub_memberderemind.CurrentValue.ToString());
                    parameters.Add("condition", sub_memberderemind.ConditionValue.ToString());
                    parameters.Add("desc", sub_memberderemind.Desc.ToString());
                    parameters.Add("curCard", sub_memberderemind.CurrentGrade.ToString());
                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "member",
                        Event = "downgrade",
                        MallId = mallcard.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                    };
                    //消息发送时间处理
                    if (sub_memberderemind.SendTime.HasValue && sub_memberderemind.SendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_memberderemind.SendTime.Value };
                    }
                    Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion
            }
            return true;
        }
    }
}
