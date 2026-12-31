using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQSubscribe
{
    public class GradeChangeSub
    {

        #region 仓储

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static MemberPrivilegeRepo memberPrivilegeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberPrivilegeRepo>();
            }
        }
        private static MemberPrivilegeRepoV2 memberPrivilegeRepoV2
        {
            get
            {
                return RepositoryContainer.Resolve<MemberPrivilegeRepoV2>();
            }
        }
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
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

        public static async Task<BaseModel> Sub(GradeChangeModel request, bool isMessageSwitch = true, DateTime? sendTime = null)
        {
            BaseModel res = new BaseModel();
            if (request.MallID == 0 || string.IsNullOrEmpty(request.RefID_get) || string.IsNullOrEmpty(request.BeforeGradeID) || string.IsNullOrEmpty(request.AfterGradeID) || request.GradeChangeTime <= DateTime.MinValue)
            {
                res.DStatus = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.AfterGradeID && t.Status == Mall.Enum.Status.Normal);
            if (memecc == null)
            {
                res.DStatus = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }
            var memeccbf = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.BeforeGradeID && t.Status == Mall.Enum.Status.Normal);
            if (memeccbf == null)
            {
                res.DStatus = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID_get && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null)
            {
                res.DStatus = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            long triggerMallID = 0;
            if (request.TriggerMallID != 0)
            {
                var mallgroup = await mallGroupRepo.GetAsync(t => t.ProjectConfigID == mallcard.ProjectType && t.Status == Mall.Enum.Status.Normal);
                if (mallgroup != null)
                {
                    var mall = await mallRepo.GetAsync(t => t.PrivateCRMMallID == request.TriggerMallID && t.GroupID == mallgroup.ID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID });
                    if (mall != null)
                    {
                        triggerMallID = mall.ID;
                    }
                }
                if (triggerMallID == 0)
                {
                    triggerMallID = mallcard.MallID;
                }
            }
            else
            {
                triggerMallID = mallcard.MallID;
            }

            //等级变更事件埋点
            try
            {
                ClientUser.MQ.Model.MQGradeChange mqGrade = new ClientUser.MQ.Model.MQGradeChange()
                {
                    EventID = await gradeRecordRepo.CreateIncIDAsync(),
                    MallID = mallcard.MallID,
                    UserID = mallcard.UID,
                    CardNo = mallcard.CardNo,
                    GradeType = request.GradeType,
                    CardTypeBeforeID = memeccbf.ID,
                    TitleBefore = memeccbf.Title,
                    CardTypeAfterID = memecc.ID,
                    TitleAfter = memecc.Title,
                    CreateTime = request.GradeChangeTime,
                    Desc = request.Desc,
                    GradeChangeType = request.GradeChangeType,
                    GradeChangeID = request.GradeChangeID,
                    TriggerMallID = triggerMallID,
                    BusinessName = request.BusinessName,
                    BusinessParameter = request.BusinessParameter,
                    BusinessType = request.BusinessType

                };
                GradeChangePub.Pub(mqGrade);
                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqGrade), "user.gradechange", "user");
            }
            catch (Exception ex)
            {

            }

            //不发送消息直接return
            if (!isMessageSwitch)
            {
                return res;
            }


            #region 获取用户权益

            //var memberpri = await memberPrivilegeRepo.GetAsync(t => t.MallID == mallcard.MallID);
            //var privilegeStr = "";
            //if (memberpri != null && memberpri.MemberPrivilegeItemList != null && memberpri.MemberPrivilegeItemList.Count > 0)
            //{
            //    memberpri.MemberPrivilegeItemList.ForEach(t =>
            //    {
            //        if (t.CardTypePrivilegeList != null && t.CardTypePrivilegeList.Count > 0 && t.CardTypePrivilegeList.FirstOrDefault(s => s.MemberCardConfigID == mallcard.CardTypeID) != null)
            //        {
            //            privilegeStr += t.MainTitle + ";";
            //        }
            //    });
            //    privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
            //}

            var memberPrivileges = await memberPrivilegeRepoV2.GetListAsync(mallcard.MallID);
            var privilegeStr = "";
            if (memberPrivileges != null && memberPrivileges.Count > 0)
            {
                var now = DateTime.Now;
                foreach (var item in memberPrivileges)
                {
                    if (item.IncludeAllCardConfig || item.MemberCardConfigs != null && item.MemberCardConfigs.Count > 0 && item.MemberCardConfigs.Any(t => t.CardConfigId == memecc.ID))
                    {
                        privilegeStr += item.Title + ";";
                    }
                }
                privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
            }
            #endregion


            var originalCard = memeccbf.Title;
            #region 消息中心推送1.0
            try
            {
                //推送消息
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("right", privilegeStr);
                parameters.Add("changeTime", string.Format("{0:F}", request.GradeChangeTime.ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("originalCard", originalCard);
                parameters.Add("curCard", memecc.Title);
                parameters.Add("changeRemark", request.Desc);
                MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                {
                    BusinessId = mallcard.ID.ToString(),
                    BusinessModuleId = "member",
                    BusinessNodeId = "gradechange",
                    MallId = (int)mallcard.MallID,
                    Parameters = parameters,
                    UserId = mallcard.UID,
                };
                if (sendTime.HasValue && sendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(sendTime.Value, templateMessage);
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
                parameters.Add("right", privilegeStr);
                parameters.Add("changeTime", string.Format("{0:F}", request.GradeChangeTime.ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("originalCard", originalCard);
                parameters.Add("curCard", memecc.Title);
                parameters.Add("changeRemark", request.Desc);
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "gradechange",
                    MallId = mallcard.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                };
                //消息发送时间处理
                if (sendTime.HasValue && sendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sendTime.Value };
                }
                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion
            
            return res;
        }
    }
}
