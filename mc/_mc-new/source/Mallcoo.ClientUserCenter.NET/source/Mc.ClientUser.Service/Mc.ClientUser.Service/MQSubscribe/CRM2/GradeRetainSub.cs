using Mc.ClientUser.MQ.Model.SubModel.CRM2;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
{
    /// <summary>
    /// 会员等级保级订阅
    /// </summary>
    public class GradeRetainSub
    {
        #region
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
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        #endregion
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.mqclient.Subscribe("crm2.mallcardretain.usercenter", "crm2", "crm2.mallcardretain", MallCardGradeRetain);
        }
        /// <summary>
        /// 会员等级变更发布订阅
        /// </summary>
        private static bool MallCardGradeRetain(string msg)
        {
            MQ_Sub_GradeRetain sub_GradeRetain = null;
            try
            {
                sub_GradeRetain = Newtonsoft.Json.JsonConvert.DeserializeObject<MQ_Sub_GradeRetain>(msg);
            }
            catch (Exception ex)
            {
                Mc.ClientUser.Util.Loger.GetInstance.LogError(ex, ex.Message);
                return true;
            }

            if (sub_GradeRetain.MallID <= 0
                || sub_GradeRetain.UserID <= 0
                || sub_GradeRetain.CurCardID <= 0
                || sub_GradeRetain.TargetCardID <= 0
                || sub_GradeRetain.ExecutionTime <= DateTime.MinValue
                //不发送消息直接return消费掉
                || !sub_GradeRetain.IsMessageSwitch)
            {
                return true;
            }

            var projectconfig = projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_GradeRetain.MallID)).Result;
            if (projectconfig == null)
            {
                return true;
            }

            var mall = mallRepo.GetAsync(t => t.ID == sub_GradeRetain.MallID && t.Status == Status.Normal).Result;
            if (mall == null)
            {
                return true;
            }

            var curMemecc = memberCardConfigRepo.GetAsync(t => t.MallID == sub_GradeRetain.MallID && t.Code == sub_GradeRetain.CurCardID.ToString() && t.Status == Mall.Enum.Status.Normal).Result;
            if (curMemecc == null)
            {
                return true;
            }

            var targetMemecc = memberCardConfigRepo.GetAsync(t => t.MallID == sub_GradeRetain.MallID && t.Code == sub_GradeRetain.TargetCardID.ToString() && t.Status == Mall.Enum.Status.Normal).Result;
            if (targetMemecc == null)
            {
                return true;
            }
            var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_GradeRetain.MallID && t.RefID == sub_GradeRetain.UserID.ToString() && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred).Result;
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
                ExecutionTime = sub_GradeRetain.ExecutionTime,
                Remark = sub_GradeRetain.Remark,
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
            if (!sub_GradeRetain.IsMessageSwitch)
            {
                return true;
            }

            try
            {
                #region 消息中心推送1.0
                try
                {
                    //推送消息
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curCard", curMemecc.Title);
                    parameters.Add("targetCard", targetMemecc.Title);
                    parameters.Add("executionTime", string.Format("{0:F}", sub_GradeRetain.ExecutionTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    parameters.Add("remark", sub_GradeRetain.Remark);
                    MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                    {
                        BusinessId = mallcard.ID.ToString(),
                        BusinessModuleId = "member",
                        BusinessNodeId = "MemberProtection",
                        MallId = (int)mallcard.MallID,
                        Parameters = parameters,
                        UserId = mallcard.UID,
                    };
                    if (sub_GradeRetain.SendTime.HasValue && sub_GradeRetain.SendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(sub_GradeRetain.SendTime.Value, templateMessage);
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
                    parameters.Add("executionTime", string.Format("{0:F}", sub_GradeRetain.ExecutionTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                    parameters.Add("remark", sub_GradeRetain.Remark);
                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "member",
                        Event = "MemberProtection",
                        MallId = mallcard.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                    };
                    //消息发送时间处理
                    if (sub_GradeRetain.SendTime.HasValue && sub_GradeRetain.SendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_GradeRetain.SendTime.Value };
                    }
                    Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion

            }
            catch (Exception ex) { }

            return true;
        }
    }

}
