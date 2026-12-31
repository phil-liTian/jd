using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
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

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    /// 会员升级预提醒
    /// </summary>
    public class MemberUpRemindSub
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
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_MemberUpRemind>("crm3.memberuppreremind.usercenter", "crm3.biz", "crm3.memberuppreremind", MemberUpPreRemind);
        }
        private static bool MemberUpPreRemind(MQ_SubCRM3_MemberUpRemind sub_memberupremind)
        {
            var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_memberupremind.projectId && t.RefID == sub_memberupremind.userRefId && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true).Result;
            if (mallcard != null)
            {
                #region 消息中心推送1.0
                try
                { 
                
                //消息推送参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curvalue", sub_memberupremind.currentValue.ToString());
                parameters.Add("desc", sub_memberupremind.desc.ToString());
                parameters.Add("condition", sub_memberupremind.conditionValue.ToString());
                parameters.Add("targetCard", sub_memberupremind.targetGrade.ToString());
                parameters.Add("curCard", sub_memberupremind.currentGrade.ToString());

                TemplateMessage templateMessage = new TemplateMessage()
                {
                    BusinessModuleId = "member",
                    BusinessNodeId = "upgrade",
                    MallId = (int)sub_memberupremind.projectId,
                    Parameters = parameters,
                    UserId = mallcard.UID
                };
                //推送消息
                var aa = TemplateMessageService.Instance.Send(templateMessage);

                }
                catch { }
                #endregion

                #region 消息中心推送2.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters2 = new Dictionary<string, string>();
                    parameters2.Add("curvalue", sub_memberupremind.currentValue.ToString());
                    parameters2.Add("desc", sub_memberupremind.desc.ToString());
                    parameters2.Add("condition", sub_memberupremind.conditionValue.ToString());
                    parameters2.Add("targetCard", sub_memberupremind.targetGrade.ToString());
                    parameters2.Add("curCard", sub_memberupremind.currentGrade.ToString());
                    parameters2.Add("curDesc", sub_memberupremind.curvalueDesc);
                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "member",
                        Event = "upgrade",
                        MallId = mallcard.MallID,
                        Parameters = parameters2,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                    };
                    //消息发送时间处理
                    if (sub_memberupremind.sendTime.HasValue && sub_memberupremind.sendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_memberupremind.sendTime.Value };
                    }
                    Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion

            }
            #region 触发会员数据同步
            //同步会员数据
            var res = MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallcard.MallID,
                Mobile = mallcard.Mobile,
                UserID = mallcard.UID,
                ISRealBonus = true
            }).Result;
            #endregion
            return true;
        }
    }
}
