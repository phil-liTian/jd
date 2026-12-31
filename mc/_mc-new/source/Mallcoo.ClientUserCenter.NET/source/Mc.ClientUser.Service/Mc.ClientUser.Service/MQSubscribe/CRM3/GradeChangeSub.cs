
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
    /// 会员等级变更订阅
    /// </summary>
    public class GradeChangeSub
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
            Mc.ClientUser.MQ.MQClient.Instance.mqclient.Subscribe("crm3.gradechange.usercenter", "crm3.event", "crm3.gradechange", MallCardGradeChange);
        }
        /// <summary>
        /// 会员等级变更发布订阅
        /// </summary>
        private static bool MallCardGradeChange(string msg)
        {
            MQ_SubCRM3_GradeChange sub_gradeChange = null;
            try
            {
                sub_gradeChange = Newtonsoft.Json.JsonConvert.DeserializeObject<MQ_SubCRM3_GradeChange>(msg);
            }
            catch (Exception ex)
            {
                Mc.ClientUser.Util.Loger.GetInstance.LogError(ex, ex.Message);
                return true;
            }


            if (sub_gradeChange.projectId <= 0 || string.IsNullOrEmpty(sub_gradeChange.userRefId) || sub_gradeChange.beforeCardTypeId <= 0 || sub_gradeChange.afterCardTypeId <= 0 || sub_gradeChange.changeTime <= DateTime.MinValue)
            {
                Mc.ClientUser.Util.Loger.GetInstance.LogInfo("消息不合法丢弃");
                return true;
            }
            var model = new GradeChangeModel()
            {
                AfterGradeID = sub_gradeChange.afterCardTypeId.ToString(),
                BeforeGradeID = sub_gradeChange.beforeCardTypeId.ToString(),
                Desc = sub_gradeChange.remark,
                GradeChangeID = "",
                GradeChangeRuleID = sub_gradeChange.gradeChangeRuleID,
                GradeChangeTime = sub_gradeChange.changeTime,
                GradeChangeType = (GradeChangeType)sub_gradeChange.gradeChangeType,
                GradeType =Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<GradeType>(sub_gradeChange.changeType),
                MallID = sub_gradeChange.projectId,
                RefID_get = sub_gradeChange.userRefId,
                TriggerMallID = sub_gradeChange.triggerProjectId,
                BusinessName = sub_gradeChange.businessName,
                BusinessType=sub_gradeChange.businessType,
                BusinessParameter=sub_gradeChange.businessParameter,
            };
            var bres = Mc.ClientUser.Business.MQSubscribe.GradeChangeSub.Sub(model, sub_gradeChange.isMessageSwitch, sub_gradeChange.sendTime).Result;

            var mallcard = mallCardRepo.GetAsync(t => t.MallID == model.MallID && t.RefID == model.RefID_get && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred).Result;
            if (mallcard == null)
            {
                return true;
            }

            #region 触发会员数据同步
            //同步会员数据
            var getres = MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallcard.MallID,
                Mobile = mallcard.Mobile,
                UserID = mallcard.UID,
                ISRealBonus = true
            }).Result;
            #endregion

            //推送第三方平台
            try
            {
                #region 触发通知第三方平台积分变更
                MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallcard.UID, MallID = mallcard.MallID }).Wait();
                #endregion
            }
            catch { }

            return true;
        }
    }
}
