
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    /// 会员保级订阅
    /// </summary>
    public class MemberRetainSub
    {
        #region
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        private static AliPayVipMemberRepo aliPayVipMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayVipMemberRepo>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        #endregion
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.mqclient.Subscribe("crm3.memberretain.usercenter", "crm3.biz", "crm3.memberretain", MemberGradeRetain);
        }
        /// <summary>
        /// 会员保级发布订阅
        /// </summary>
        private static bool MemberGradeRetain(string msg)
        {
            MQ_SubCRM3_MemberRetain sub_MemberRetain = null;
            try
            {
                sub_MemberRetain = Newtonsoft.Json.JsonConvert.DeserializeObject<MQ_SubCRM3_MemberRetain>(msg);
            }
            catch (Exception ex)
            {
                Mc.ClientUser.Util.Loger.GetInstance.LogError(ex, ex.Message);
                return true;
            }

            if (sub_MemberRetain.projectId <= 0 
                || string.IsNullOrEmpty(sub_MemberRetain.userRefId) 
                || sub_MemberRetain.curCardID <= 0 
                || sub_MemberRetain.targetCardID <= 0 
                || sub_MemberRetain.executionTime <= DateTime.MinValue)
            {
                return true;
            }

            var mall = mallRepo.GetAsync(t => t.ID == sub_MemberRetain.projectId && t.Status == Status.Normal).Result;
            if (mall == null)
            {
                return true;
            }

            var curMemecc = memberCardConfigRepo.GetAsync(t => t.MallID == sub_MemberRetain.projectId && t.Code == sub_MemberRetain.curCardID.ToString() && t.Status == Mall.Enum.Status.Normal).Result;
            if (curMemecc == null)
            {
                return true;
            }

            var targetMemecc = memberCardConfigRepo.GetAsync(t => t.MallID == sub_MemberRetain.projectId && t.Code == sub_MemberRetain.targetCardID.ToString() && t.Status == Mall.Enum.Status.Normal).Result;
            if (targetMemecc == null)
            {
                return true;
            }
            var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_MemberRetain.projectId && t.RefID == sub_MemberRetain.userRefId && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred).Result;
            if (mallcard == null)
            {
                return true;
            }

            #region 会员保级成功事件发布订阅
            //会员保级成功事件发布订阅
            ClientUser.MQ.Model.MQGradeRetain mqGradeRetain = new ClientUser.MQ.Model.MQGradeRetain()
            {
                MallID = mallcard.MallID,
                UserID = mallcard.UID,
                RefID = mallcard.RefID,
                CurCardID = curMemecc.ID,
                CurCardTitle = curMemecc.Title,
                TargetCardID = targetMemecc.ID,
                TargetCardTitle = curMemecc.Title,
                ExecutionTime = sub_MemberRetain.executionTime,
                Remark = sub_MemberRetain.remark,
            };

            try
            {
                Business.MQPublish.GradeRetainPub.Pub(mqGradeRetain);
            }
            catch (Exception)
            {
            }
            #endregion

            //不发送消息直接return消费掉
            if (!sub_MemberRetain.isMessageSwitch)
            {
                return true;
            }

            #region 消息中心推送1.0
            try
            {
                //推送消息
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curCard", curMemecc.Title);
                parameters.Add("targetCard", targetMemecc.Title);
                parameters.Add("executionTime", string.Format("{0:F}", sub_MemberRetain.executionTime.ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("remark", sub_MemberRetain.remark);
                MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                {
                    BusinessId = mallcard.ID.ToString(),
                    BusinessModuleId = "member",
                    BusinessNodeId = "MemberProtection",
                    MallId = (int)mallcard.MallID,
                    Parameters = parameters,
                    UserId = mallcard.UID,
                };

                if (sub_MemberRetain.sendTime.HasValue && sub_MemberRetain.sendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(sub_MemberRetain.sendTime.Value, templateMessage);
                }
                else
                {
                    MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                }
            }
            catch (Exception ex)
            {

            }
            #endregion
            #region 消息中心推送2.0
            try
            {
                //推送消息
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curCard", curMemecc.Title);
                parameters.Add("targetCard", targetMemecc.Title);
                parameters.Add("executionTime", string.Format("{0:F}", sub_MemberRetain.executionTime.ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("remark", sub_MemberRetain.remark);
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "MemberProtection",
                    MallId = mallcard.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                };
                //消息发送时间处理
                if (sub_MemberRetain.sendTime.HasValue && sub_MemberRetain.sendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_MemberRetain.sendTime.Value };
                }
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion

            return true;
        }
    }
}
