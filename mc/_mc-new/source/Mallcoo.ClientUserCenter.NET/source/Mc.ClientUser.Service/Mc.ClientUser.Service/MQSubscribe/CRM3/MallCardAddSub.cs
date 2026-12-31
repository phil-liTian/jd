
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Bson;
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
    /// 新增会员卡
    /// </summary>
    public class MallCardAddSub
    {
        #region 仓储初始化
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
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static CRMEventBusTaskRepo crmEventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
            }
        }
        #endregion

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_MallCard>("crm3.Register.usercenter", "crm3.event", "crm3.register", AddMallCard);
        }
        /// <summary>
        /// 新增会员卡
        /// </summary>
        private static bool AddMallCard(MQ_SubCRM3_MallCard sub_mallcard)
        {
            var task = new CRMEventBusTask()
            {
                MallID = sub_mallcard.projectId,
                CrmUserID =sub_mallcard.userRefId, //sub_mallcard.userId.ToString(),
                Mobile=sub_mallcard.mobile,
                BusData = sub_mallcard.ToBsonDocument(),
                CRMType = 2,
                BusinessType = 4,
                IsLocked = true
            };

            crmEventBusTaskRepo.InsertAsync(task, writeConcern: WriteConcern.W1).Wait();

            var request = new StagingRequestInt64
            {
                Data = task.ID,
                Suffix = "CRMEventBusTask_MallCardAdd",
                MallID = task.MallID,
                RouteUrl = "/MallCardAdd/Dequeue"//_defaultRouteUrl
            };

            var result = StagingServiceFactory.Instance.SendAsync(request).Result;
            if (result.IsFailed())
            {
                crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
                System.Threading.Thread.Sleep(1000);
                return false;
            }

            return true;

            //var projectconfig = projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_mallcard.projectId)).Result;
            //if (projectconfig == null)
            //{
            //    return false;
            //}
            //var mall = mallRepo.GetAsync(x => x.ID == sub_mallcard.projectId).Result;

            ////会员池
            //List<long> listMallIdList = new List<long>();
            //var userBusinessBonusPool = userBusinessPoolRepo.GetAsync(t => t.GroupID == sub_mallcard.groupId && t.IDList.Contains(sub_mallcard.projectId) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal).Result;
            //if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            //{
            //    listMallIdList = userBusinessBonusPool.IDList;
            //}

            ////var malllist = mallRepo.GetListAsync(t => t.SubGroupID == mall.SubGroupID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID }).Result;
            //if (listMallIdList != null && listMallIdList.Count > 0)
            //{
            //    MallCard mallcard = null;
            //    var accessToken = string.Empty;
            //    //var mallIDList = malllist.Select(t => t.ID).ToList();
            //    //生成会员
            //    var membercardconfig = memberCardConfigRepo.GetAsync(t => t.MallID == sub_mallcard.projectId && t.Status == Mall.Enum.Status.Normal && t.Code == sub_mallcard.cardTypeId.ToString()).Result;

            //    var mallcardlist = mallCardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == sub_mallcard.userId.ToString() && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred).Result;
            //    if (mallcardlist != null && mallcardlist.Count > 0)
            //    {
            //    }
            //    else
            //    {
            //        var addmember = addMemberRepo.GetAsync(t => t.MallID == sub_mallcard.projectId && t.Mobile == sub_mallcard.mobile && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred).Result;
            //        //生成用户
            //        var user = userRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.Status != Mall.Enum.Status.Deleted && t.Mobile == sub_mallcard.mobile,readPreference:ReadPreference.PrimaryPreferred).Result;
            //        if (user == null)
            //        {
            //            var userid = userRepo.CreateIncIDAsync().Result;
            //            var mallcoono = autoIncrementedRepo.GetIncValue(sub_mallcard.projectId, "User", "MallcooNo").Result;
            //            var nickName = "Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5);
            //            user = new Mall.Entity.User()
            //            {
            //                ID = userid,
            //                MallID = sub_mallcard.projectId,
            //                ProjectType = projectconfig.ID,
            //                Mobile = sub_mallcard.mobile,
            //                MallcooNo = mallcoono,
            //                NickName = nickName,
            //                MobileVerStatus = MobileVerStatus.Authenticated,
            //                DataSource = sub_mallcard.dataSource
            //            };
            //            if (addmember != null)
            //            {
            //                user.BusinessSourceID = addmember.BusinessSourceID;
            //                user.BusinessSourceData = addmember.BusinessSourceData;
            //                user.InvitedUID = addmember.InvitedUID;
            //            }
            //            //2022-03-15 改为统一添加用户
            //            //userRepo.InsertAsync(user).Wait();
            //            var userContext = ThirdPartContext.GetUserHelper(user.MallID).Result;
            //            userContext.AddUser(user).Wait();
            //        }
            //        //生成会员
            //        //var membercardconfig = memberCardConfigRepo.GetAsync(t => t.MallID == sub_mallcard.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == sub_mallcard.MemberCardTypeID.ToString()).Result;

            //        mallcard = new Entity.MallCard()
            //        { 
            //            MallID = sub_mallcard.projectId,
            //            ApplyTime = sub_mallcard.createTime,
            //            Bonus = Convert.ToDouble(sub_mallcard.bonus),
            //            CardNo = sub_mallcard.cardNo,
            //            CardTitle = membercardconfig != null ? membercardconfig.Title : "",// sub_mallcard.CardTitle,
            //            CreateTime = sub_mallcard.createTime,
            //            IsBindUser = true, 
            //            IsBindCard = false,//sub_mallcard.IsBindCard,
            //            //CardLevel = membercardconfig != null ? membercardconfig.CardLevel : 0,
            //            CardTypeID = membercardconfig != null ? membercardconfig.ID : 0,
            //            Mobile = sub_mallcard.mobile,
            //            UID = user.ID,
            //            DataSource = sub_mallcard.dataSource,
            //            //Status = sub_mallcard.Status,
            //            RefID = sub_mallcard.userId.ToString(),
            //            ProjectType = projectconfig.ID,
            //            SourceMallID = sub_mallcard.projectId,
            //        };

            //        //开卡用户授权Token
            //        //accessToken = string.Empty;
            //        if (addmember != null)
            //        {
            //            mallcard.BusinessSourceID = addmember.BusinessSourceID;
            //            mallcard.BusinessSourceData = addmember.BusinessSourceData;
            //            mallcard.InvitedUID = addmember.InvitedUID;
            //            accessToken = addmember.Access_Token;
            //        }
            //        mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged).Wait();
            //    }
            //    //2021-8-9 开卡后的相关奖励推送抽出来(主要是查询到的会员(之前只有新建会员时)也需要触发)
            //    if (mallcard == null)
            //    {
            //        mallcard = mallcardlist.FirstOrDefault();
            //        //认为新开卡，赋值本次推送的MallID
            //        mallcard.IsActive = false;
            //        mallcard.MallID = sub_mallcard.projectId;

            //        var addmember = addMemberRepo.GetAsync(t => t.MallID == sub_mallcard.projectId && t.Mobile == sub_mallcard.mobile && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred).Result;
            //        if (addmember != null)
            //        {
            //            accessToken = addmember.Access_Token;

            //            mallcard.BusinessSourceID = addmember.BusinessSourceID;
            //            mallcard.BusinessSourceData = addmember.BusinessSourceData;
            //            mallcard.InvitedUID = addmember.InvitedUID;
            //        }
            //    }
            //    MQMallCard mqMallCard = ModelConverter.ConvertObject<MallCard, MQMallCard>(mallcard);
            //    OpenCardPub.Pub(mqMallCard);
            //    if (mallcard != null)
            //    {
            //        //首次开卡生成卡等级记录
            //        GradeRecord graderecord = new GradeRecord()
            //        {
            //            CardNo = mallcard.CardNo,
            //            GradeType = GradeType.Upgrade,
            //            MallCardID = mallcard.ID,
            //            MallID = mallcard.MallID,
            //            Mobile = mallcard.Mobile,
            //            TitleAfter = mallcard.CardTitle,
            //            CardTypeAfterID = mallcard.CardTypeID.Value,
            //            UserID = mallcard.UID,
            //            IsCreatCard = true
            //        };
            //        gradeRecordRepo.InsertAsync(graderecord, writeConcern: WriteConcern.Acknowledged).Wait();
            //        #region 消息中心推送1.0
            //        try
            //        {
            //            //触发开卡绑卡推送

            //            //消息推送参数
            //            Dictionary<string, string> parameters = new Dictionary<string, string>();
            //            parameters.Add("contact", mallcard.Mobile);
            //            parameters.Add("cardType", mallcard.CardTitle);
            //            parameters.Add("createTime", mallcard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
            //            TemplateMessage templateMessage = new TemplateMessage()
            //            {
            //                BusinessModuleId = "member",
            //                BusinessNodeId = "opencard",
            //                MallId = (int)mallcard.MallID,
            //                Parameters = parameters,
            //                UserId = mallcard.UID
            //            };
            //            //推送消息
            //            TemplateMessageService.Instance.SendAt(DateTime.Now.AddSeconds(10), templateMessage);
            //        }
            //        catch (Exception ex)
            //        {

            //        }
            //        #endregion
            //        #region 消息中心推送2.0
            //        try
            //        {
            //            //消息推送参数
            //            Dictionary<string, string> parameters = new Dictionary<string, string>();
            //            parameters.Add("contact", mallcard.Mobile);
            //            parameters.Add("cardType", mallcard.CardTitle);
            //            parameters.Add("createTime", mallcard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
            //            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
            //            {
            //                Module = "member",
            //                Event = "opencard",
            //                MallId = mallcard.MallID,
            //                Parameters = parameters,
            //                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
            //            };

            //            Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            //        }
            //        catch (Exception ex)
            //        {
            //        }
            //        #endregion

            //        try
            //        {
            //            MessageCenter.Protocol.MemberInfoRequest requestmessage = new MessageCenter.Protocol.MemberInfoRequest()
            //            {
            //                //MallID = mallcard.MallID,
            //                UserId = mallcard.UID
            //            };
            //            Mc.MessageCenter.Client.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
            //        }
            //        catch { }


            //        //新用户积分奖励
            //        var super = BonusTacticFactary.HandlerFactory(mallcard.MallID, BonusAction.NewUser).Result;
            //        BonusTacticContext context = new BonusTacticContext(super);
            //        var result = context.BonusTactic(mallcard.MallID, 0, mallcard.UID, BonusAction.NewUser, mallcard.UID.ToString(), 0, 0, "", null, BonusAction.NewUser.GetDesc()).Result;
            //        //赠送大礼包
            //        UserGiftPackageBusiness.GiveGiftPackage(mallcard.MallID, mallcard.UID, Mall.Enum.GiftPackageType.Register).Wait();
            //        //完善资料奖励
            //        var userinfo = userInfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred).Result;
            //        if (userinfo != null)
            //        {
            //            UserBusniess.PerfectUserInfoBonus(mallcard.MallID, userinfo, isOpenCard: true).Wait();
            //        }

            //        //计算积分并更新积分引导开卡状态
            //        MallCardBusiness.UpdatePreUserBonus(mallcard.MallID, mallcard.UID).Wait();
            //        //更新支付宝付费会员信息（CardNo）
            //        aliPayVipMemberRepo.FindOneAndUpdateAsync(t => t.MallID == mallcard.MallID && t.UserID == mallcard.UID, AliPayVipMemberRepo.Update.Set(t => t.CardNo, mallcard.CardNo).Set(t => t.UpdateTime, DateTime.Now));
            //        //更新第三方平台会员卡
            //        CRMSubject.MallCardNotify(new MallCardNotifyRequest() { UserID = mallcard.UID, Act = 2, MallID = mallcard.MallID, AuthToken = accessToken }).Wait();
            //    }
            //}
            //return true;
        }
    }
}
