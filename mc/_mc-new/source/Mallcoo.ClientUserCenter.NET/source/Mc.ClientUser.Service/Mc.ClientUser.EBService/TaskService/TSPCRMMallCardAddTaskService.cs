using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model;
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
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.EBService
{
    /// <summary>
    /// 
    /// </summary>
    public class TSPCRMMallCardAddTaskService
    {
        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly CRMEventBusTaskRepo crmEventBusTaskRepo = RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
        private static readonly ProjectConfigRepo projectConfigRepo = RepositoryContainer.Resolve<ProjectConfigRepo>();
        private static readonly UserBusinessPoolRepo userBusinessPoolRepo = RepositoryContainer.Resolve<UserBusinessPoolRepo>();
        private static readonly MemberCardConfigRepo memberCardConfigRepo = RepositoryContainer.Resolve<MemberCardConfigRepo>();
        private static readonly AddMemberRepo addMemberRepo = RepositoryContainer.Resolve<AddMemberRepo>();
        private static readonly UserRepo userRepo = RepositoryContainer.Resolve<UserRepo>();
        private static readonly AutoIncrementedRepo autoIncrementedRepo = RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static readonly UserInfoRepo userInfoRepo = RepositoryContainer.Resolve<UserInfoRepo>();
        private static readonly AliPayVipMemberRepo aliPayVipMemberRepo = RepositoryContainer.Resolve<AliPayVipMemberRepo>();
        private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static readonly GradeRecordRepo gradeRecordRepo = RepositoryContainer.Resolve<GradeRecordRepo>();
        /// <summary>
        /// TSP单任务回调
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DequeueAsync(long id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await crmEventBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"CRMEventBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"CRMEventBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await crmEventBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.CRMEventBusTask task)
        {
            var response = new ResponseModel();

            //TODO 执行
            if (task.CRMType == 1)
            {
                response = await ExecuteTaskByCRM2(task);
            }
            else
            {
                response = await ExecuteTaskByCRM3(task);
            }

            if (response.Code == CodeEnum.Success.GetValue())
            {
                await crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
            }
            //接口超时
            else if (response.Code == CodeEnum.TimeOut.GetValue())
            {
                await crmEventBusTaskRepo.UnDequeueAsync(task.ID);
            }
            //判断是否已经开卡或者已经处于开卡中状态(开卡唯一锁)
            else if (response.Code == 1001)
            {
                await crmEventBusTaskRepo.UnDequeueAsync(task.ID);
            }
            else
            {
                //失败
                // 结束状态返回给TSP相当于成功
                response.Code = CodeEnum.Success.GetValue();
                await crmEventBusTaskRepo.DequeueFailedAsync(task.ID, response.Message);
            }

            return response;
        }

        private static async Task<ResponseModel> ExecuteTaskByCRM2(Entity.Task.CRMEventBusTask item)
        {
            var response = new ResponseModel();
            var sub_mallCard = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.MQ.Model.SubModel.MQ_Sub_MallCard>(item.BusData.ToBsonDocument());
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_mallCard.MallID));
            if (projectConfig == null)
            {
                return response;
            }

            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == sub_mallCard.GroupID && t.IDList.Contains(sub_mallCard.MallID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList?.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }

            if (listMallIdList == null || listMallIdList.Count == 0)
            {
                return response;
            }

            MallCard mallCard = null;
            //开卡用户授权Token
            var accessToken = string.Empty;
            //生成会员
            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == sub_mallCard.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == sub_mallCard.MemberCardTypeID.ToString());
            var user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Status != Mall.Enum.Status.Deleted && t.Mobile == sub_mallCard.Mobile, readPreference: ReadPreference.PrimaryPreferred);
            var mallCardList = await mallCardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == sub_mallCard.UserID.ToString()
             && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            //开卡锁
            var isExist = true;
            string key = string.Format("{0}{1}", sub_mallCard.MallID, sub_mallCard.Mobile);
            if (mallCardList == null || mallCardList.Count == 0)
            {
                //判断是否已经开卡或者已经处于开卡中状态
                isExist = await UniqueIndexCache.Instance.ExistByTens(3, key);
                if (isExist)
                {
                    System.Threading.Thread.Sleep(500); //延时0.5s
                    //存在锁再次查询会员
                    mallCardList = await mallCardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == sub_mallCard.UserID.ToString()
                                    && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);

                    //未查询到数据返回开卡中
                    if (mallCardList == null || mallCardList.Count == 0)
                    {
                        response.Code = 1001;
                        response.Message = "正在为您开卡请稍后";
                        return response;
                    }
                }
            }

            if (mallCardList == null || mallCardList.Count == 0)
            {
                var userContext = await ThirdPartContext.GetUserHelper(sub_mallCard.MallID);
                var addMember = await addMemberRepo.GetAsync(t => t.MallID == sub_mallCard.MallID && t.Mobile == sub_mallCard.Mobile && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                //生成用户
                if (user == null)
                {
                    var userid = await userRepo.CreateIncIDAsync();
                    var mallcoono = await autoIncrementedRepo.GetIncValue(sub_mallCard.MallID, "User", "MallcooNo");
                    var nickName = "Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5);
                    user = new Mall.Entity.User()
                    {
                        ID = userid,
                        MallID = sub_mallCard.MallID,
                        ProjectType = projectConfig.ID,
                        Mobile = sub_mallCard.Mobile,
                        MallcooNo = mallcoono,
                        NickName = nickName,
                        MobileVerStatus = MobileVerStatus.Authenticated,
                        DataSource = sub_mallCard.DataSource
                    };
                    if (addMember != null)
                    {
                        user.BusinessSourceID = addMember.BusinessSourceID;
                        user.BusinessSourceData = addMember.BusinessSourceData;
                        user.InvitedUID = addMember.InvitedUID;
                    }
                    //2022-03-15 改为统一添加用户
                    //userRepo.InsertAsync(user).Wait();
                    await userContext.AddUser(user);
                }

                //生成会员
                mallCard = new Entity.MallCard()
                {
                    MallID = sub_mallCard.MallID,
                    ApplyTime = sub_mallCard.ApplyTime,
                    Bonus = sub_mallCard.Bonus,
                    CardNo = sub_mallCard.CardNO,
                    CardTitle = memberCardConfig != null ? memberCardConfig.Title : "",// sub_mallcard.CardTitle,
                    CreateTime = sub_mallCard.ApplyTime,
                    IsBindUser = sub_mallCard.IsBindUser,
                    IsBindCard = false,//sub_mallcard.IsBindCard,
                                       //CardLevel = membercardconfig != null ? membercardconfig.CardLevel : 0,
                    CardTypeID = memberCardConfig != null ? memberCardConfig.ID : 0,
                    Mobile = sub_mallCard.Mobile,
                    UID = user.ID,
                    DataSource = sub_mallCard.DataSource,
                    //Status = sub_mallcard.Status,
                    RefID = sub_mallCard.UserID.ToString(),
                    ProjectType = projectConfig.ID,
                    SourceMallID = sub_mallCard.MallID,
                };

                if (addMember != null)
                {
                    mallCard.BusinessSourceID = addMember.BusinessSourceID;
                    mallCard.BusinessSourceData = addMember.BusinessSourceData;
                    mallCard.InvitedUID = addMember.InvitedUID;
                    accessToken = addMember.Access_Token;
                }
               await userContext.InsertMallCard(mallCard);
                //await mallCardRepo.InsertAsync(mallCard, WriteConcern.Acknowledged);
            }

            //2021-8-9 开卡后的相关奖励推送抽出来(主要是查询到的会员(之前只有新建会员时)也需要触发)
            #region {云集团版本开卡后相关奖励以及推送触发}
            if (mallCard == null)
            {
                mallCard = mallCardList.FirstOrDefault();
                //认为新开卡，赋值本次推送的MallID
                mallCard.IsActive = false;
                mallCard.MallID = sub_mallCard.MallID;

                var addmember = await addMemberRepo.GetAsync(t => t.MallID == sub_mallCard.MallID && t.Mobile == sub_mallCard.Mobile && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                if (addmember != null)
                {
                    accessToken = addmember.Access_Token;

                    mallCard.BusinessSourceID = addmember.BusinessSourceID;
                    mallCard.BusinessSourceData = addmember.BusinessSourceData;
                    mallCard.InvitedUID = addmember.InvitedUID;
                }
            }
            MQMallCard mqMallCard = ModelConverter.ConvertObject<MallCard, MQMallCard>(mallCard);
            OpenCardPub.Pub(mqMallCard);

            //触发开卡绑卡推送
            #region 消息中心推送1.0
            try
            {
                //消息推送参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("contact", mallCard.Mobile);
                parameters.Add("cardType", mallCard.CardTitle);
                parameters.Add("createTime", mallCard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                TemplateMessage templateMessage = new TemplateMessage()
                {
                    BusinessModuleId = "member",
                    BusinessNodeId = "opencard",
                    MallId = (int)mallCard.MallID,
                    Parameters = parameters,
                    UserId = mallCard.UID
                };
                //推送消息
                TemplateMessageService.Instance.SendAt(DateTime.Now.AddSeconds(10), templateMessage);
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
                parameters.Add("contact", mallCard.Mobile);
                parameters.Add("cardType", mallCard.CardTitle);
                parameters.Add("createTime", mallCard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "opencard",
                    MallId = mallCard.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                };

                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            }
            catch (Exception ex)
            {
            }
            #endregion

            try
            {
                MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                {
                    //MallID = mallcard.MallID,
                    UserId = mallCard.UID
                };
                Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
            }
            catch { }

            //新用户积分奖励
            var super = await BonusTacticFactary.HandlerFactory(mallCard.MallID, BonusAction.NewUser);
            BonusTacticContext context = new BonusTacticContext(super);
            var result = await context.BonusTactic(mallCard.MallID, 0, mallCard.UID, BonusAction.NewUser, mallCard.UID.ToString(), 0, 0, "", null, BonusAction.NewUser.GetDesc());
            //赠送大礼包
            await UserGiftPackageBusiness.GiveGiftPackage(mallCard.MallID, mallCard.UID, Mall.Enum.GiftPackageType.Register);
            #region 用户资料以及完善资料奖励
            //完善资料奖励
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == mallCard.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (userinfo == null)
            {
                userinfo = new Entity.UserInfo();
                if (user != null)
                {
                    userinfo.UID = user.ID;
                    userinfo.ProjectType = user.ProjectType;
                    userinfo.MallID = user.MallID;
                }
                else
                {
                    userinfo.UID = mallCard.UID;
                    userinfo.ProjectType = mallCard.ProjectType;
                    userinfo.MallID = mallCard.MallID;
                }
            }

            if (sub_mallCard.UserInfo != null)
            {
                ConvertUserInfoDataByCRM2(sub_mallCard.UserInfo, userinfo);
            }

            if (userinfo.ID != 0)
            {
                userinfo.UpdateTime = DateTime.Now;
                await userInfoRepo.UpdateOneAsync(t => t.ID == userinfo.ID, userinfo);
            }
            else
            {
                await userInfoRepo.InsertAsync(userinfo);
            }

            await UserBusniess.PerfectUserInfoBonus(mallCard.MallID, userinfo, isOpenCard: true);
            #endregion

            //计算积分并更新积分引导开卡状态
            await MallCardBusiness.UpdatePreUserBonus(mallCard.MallID, mallCard.UID);
            //更新支付宝付费会员信息（CardNo）
            await aliPayVipMemberRepo.FindOneAndUpdateAsync(t => t.MallID == mallCard.MallID && t.UserID == mallCard.UID, AliPayVipMemberRepo.Update.Set(t => t.CardNo, mallCard.CardNo).Set(t => t.UpdateTime, DateTime.Now));
            //更新第三方平台会员卡
            //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { UserID = mallCard.UID, Act = 2, MallID = mallCard.MallID, AuthToken = accessToken });
            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { UserID = mallCard.UID, Act = 2, MallID = mallCard.MallID, AuthToken = accessToken });
            #endregion

            //解锁
            if (!isExist)
            {
                await UniqueIndexCache.Instance.RemoveByTens(3, key);
            }

            return response;
        }

        /// <summary>
        ///用户资料转换CRM2
        /// </summary>
        /// <param name="userInfoModel"></param>
        /// <param name="userInfo"></param>
        private static void ConvertUserInfoDataByCRM2(MQ.Model.SubModel.MQ_Sub_UserInfoModel userInfoModel, UserInfo userInfo)
        {
            if (userInfo == null
                || userInfoModel == null)
            {
                return;
            }

            userInfo.UserName = userInfoModel.UserName;
            userInfo.Gender = userInfoModel.Gender;
            userInfo.AcceptInfoTypeList = userInfoModel.AcceptInfoTypeList;
            userInfo.ActiveInterestList = userInfoModel.ActiveInterestList;
            userInfo.Address = userInfoModel.Address;
            userInfo.Age = userInfoModel.Age;
            userInfo.Birthday = userInfoModel.Birthday;
            if (userInfoModel.Birthday.HasValue)
            {
                //获取生日中的年份赋值到出生年份字段
                userInfo.BirthorYear = Convert.ToInt32(userInfoModel.Birthday.Value.ToString("yyyy"));
            }
            else if (userInfoModel.Age.HasValue)
            {
                //根据年龄计算出出生年份
                var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                userInfo.BirthorYear = curYear - userInfoModel.Age.Value;
            }

            userInfo.Business = userInfoModel.Business;
            userInfo.CarNO = userInfoModel.CarNO;
            userInfo.ChildrenCount = userInfoModel.ChildrenCount;
            userInfo.Conveyance = userInfoModel.Conveyance;
            userInfo.Education = userInfoModel.Education;
            userInfo.Email = userInfoModel.Email;
            userInfo.FocusInfoList = userInfoModel.FocusInfoList;
            userInfo.HasChildren = userInfoModel.HasChildren;
            userInfo.HobbyList = userInfoModel.HobbyList;
            userInfo.IDNum = userInfoModel.IDNum;
            userInfo.Income = userInfoModel.Income;
            userInfo.InviteCode = userInfoModel.InviteCode;
            userInfo.IsPostal = userInfoModel.IsPostal;
            userInfo.Marital = userInfoModel.Marital;
            userInfo.ProvincialAreas = userInfoModel.ProvincialAreas;
            userInfo.Reference = userInfoModel.Reference;
            userInfo.ShoppingInterestList = userInfoModel.ShoppingInterestList;
            userInfo.Wechat = userInfoModel.Wechat;
            userInfo.ThirdCardNo = userInfoModel.ThirdCardNo;
            userInfo.CredentialsType = userInfoModel.CredentialsType;
            userInfo.Credentials = userInfoModel.Credentials;
            userInfo.ChildrenBirthday1 = userInfoModel.ChildrenBirthday1;
            userInfo.ChildrenBirthday2 = userInfoModel.ChildrenBirthday2;
            userInfo.ChildrenBirthday3 = userInfoModel.ChildrenBirthday3;
            userInfo.Remark1 = userInfoModel.Remark1;
            userInfo.Remark2 = userInfoModel.Remark2;
            userInfo.Remark3 = userInfoModel.Remark3;
            userInfo.Remark4 = userInfoModel.Remark4;
            userInfo.Remark5 = userInfoModel.Remark5;
            userInfo.Remark6 = userInfoModel.Remark6;
            userInfo.Remark7 = userInfoModel.Remark7;
            userInfo.Remark8 = userInfoModel.Remark8;
            userInfo.Remark9 = userInfoModel.Remark9;
            userInfo.Remark10 = userInfoModel.Remark10;
            userInfo.Remark11 = userInfoModel.Remark11;
            userInfo.Remark12 = userInfoModel.Remark12;
            userInfo.Remark13 = userInfoModel.Remark13;
            userInfo.Remark14 = userInfoModel.Remark14;
            userInfo.Remark15 = userInfoModel.Remark15;
            userInfo.Remark16 = userInfoModel.Remark16;
            userInfo.Remark17 = userInfoModel.Remark17;
            userInfo.Remark18 = userInfoModel.Remark18;
            userInfo.Remark19 = userInfoModel.Remark19;
            userInfo.Remark20 = userInfoModel.Remark20;
        }

        private static async Task<ResponseModel> ExecuteTaskByCRM3(Entity.Task.CRMEventBusTask item)
        {
            var response = new ResponseModel();

            var sub_mallCard = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.MQ.Model.SubModel.CRM3.MQ_SubCRM3_MallCard>(item.BusData.ToBsonDocument());
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_mallCard.projectId));
            if (projectConfig == null)
            {
                return response;
            }

            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == sub_mallCard.groupId && t.IDList.Contains(sub_mallCard.projectId) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList?.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }

            if (listMallIdList == null || listMallIdList.Count == 0)
            {
                return response;
            }

            MallCard mallCard = null;
            var accessToken = string.Empty;
            //生成会员
            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == sub_mallCard.projectId && t.Status == Mall.Enum.Status.Normal && t.Code == sub_mallCard.cardTypeId.ToString());
            var user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Status != Mall.Enum.Status.Deleted && t.Mobile == sub_mallCard.mobile, readPreference: ReadPreference.PrimaryPreferred);
            var mallCardList = await mallCardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == sub_mallCard.userRefId && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            //开卡锁
            var isExist = true;
            string key = string.Format("{0}{1}", sub_mallCard.projectId, sub_mallCard.mobile);
            if (mallCardList == null || mallCardList.Count == 0)
            {
                //判断是否已经开卡或者已经处于开卡中状态
                isExist = await UniqueIndexCache.Instance.ExistByTens(3, key);
                if (isExist)
                {
                    System.Threading.Thread.Sleep(500); //延时0.5s
                    //存在锁再次查询会员
                    mallCardList = await mallCardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == sub_mallCard.userRefId && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);

                    //未查询到数据返回开卡中
                    if (mallCardList == null || mallCardList.Count == 0)
                    {
                        response.Code = 1001;
                        response.Message = "正在为您开卡请稍后";
                        return response;
                    }
                }
            }

            if (mallCardList == null || mallCardList.Count == 0)
            {
                var userContext = await ThirdPartContext.GetUserHelper(sub_mallCard.projectId);
                var addmember = await addMemberRepo.GetAsync(t => t.MallID == sub_mallCard.projectId && t.Mobile == sub_mallCard.mobile && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                //生成用户
                if (user == null)
                {
                    var userid = await userRepo.CreateIncIDAsync();
                    var mallcoono = await autoIncrementedRepo.GetIncValue(sub_mallCard.projectId, "User", "MallcooNo");
                    var nickName = "Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5);
                    user = new Mall.Entity.User()
                    {
                        ID = userid,
                        MallID = sub_mallCard.projectId,
                        ProjectType = projectConfig.ID,
                        Mobile = sub_mallCard.mobile,
                        MallcooNo = mallcoono,
                        NickName = nickName,
                        MobileVerStatus = MobileVerStatus.Authenticated,
                        DataSource = sub_mallCard.dataSource
                    };
                    if (addmember != null)
                    {
                        user.BusinessSourceID = addmember.BusinessSourceID;
                        user.BusinessSourceData = addmember.BusinessSourceData;
                        user.InvitedUID = addmember.InvitedUID;
                    }
                    //2022-03-15 改为统一添加用户
                    //userRepo.InsertAsync(user).Wait();
                    await userContext.AddUser(user);
                }

                //生成会员
                mallCard = new Entity.MallCard()
                {
                    MallID = sub_mallCard.projectId,
                    ApplyTime = sub_mallCard.createTime,
                    Bonus = Convert.ToDouble(sub_mallCard.bonus),
                    CardNo = sub_mallCard.cardNo,
                    CardTitle = memberCardConfig != null ? memberCardConfig.Title : "",// sub_mallcard.CardTitle,
                    CreateTime = sub_mallCard.createTime,
                    IsBindUser = true,
                    IsBindCard = false,//sub_mallcard.IsBindCard,
                                       //CardLevel = membercardconfig != null ? membercardconfig.CardLevel : 0,
                    CardTypeID = memberCardConfig != null ? memberCardConfig.ID : 0,
                    Mobile = sub_mallCard.mobile,
                    UID = user.ID,
                    DataSource = sub_mallCard.dataSource,
                    //Status = sub_mallcard.Status,
                    RefID = sub_mallCard.userRefId,//sub_mallCard.userId.ToString(),
                    ProjectType = projectConfig.ID,
                    SourceMallID = sub_mallCard.projectId,
                };

                //开卡用户授权Token
                //accessToken = string.Empty;
                if (addmember != null)
                {
                    mallCard.BusinessSourceID = addmember.BusinessSourceID;
                    mallCard.BusinessSourceData = addmember.BusinessSourceData;
                    mallCard.InvitedUID = addmember.InvitedUID;
                    accessToken = addmember.Access_Token;
                }
                await userContext.InsertMallCard(mallCard);
                //await mallCardRepo.InsertAsync(mallCard, WriteConcern.Acknowledged);
            }

            //2021-8-9 开卡后的相关奖励推送抽出来(主要是查询到的会员(之前只有新建会员时)也需要触发)
            if (mallCard == null)
            {
                mallCard = mallCardList.FirstOrDefault();
                //认为新开卡，赋值本次推送的MallID
                mallCard.IsActive = false;
                mallCard.MallID = sub_mallCard.projectId;

                var addmember = await addMemberRepo.GetAsync(t => t.MallID == sub_mallCard.projectId && t.Mobile == sub_mallCard.mobile && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                if (addmember != null)
                {
                    accessToken = addmember.Access_Token;

                    mallCard.BusinessSourceID = addmember.BusinessSourceID;
                    mallCard.BusinessSourceData = addmember.BusinessSourceData;
                    mallCard.InvitedUID = addmember.InvitedUID;
                }
            }
            MQMallCard mqMallCard = ModelConverter.ConvertObject<MallCard, MQMallCard>(mallCard);
            OpenCardPub.Pub(mqMallCard);

            //首次开卡生成卡等级记录
            GradeRecord graderecord = new GradeRecord()
            {
                CardNo = mallCard.CardNo,
                GradeType = GradeType.Upgrade,
                MallCardID = mallCard.ID,
                MallID = mallCard.MallID,
                Mobile = mallCard.Mobile,
                TitleAfter = mallCard.CardTitle,
                CardTypeAfterID = mallCard.CardTypeID.Value,
                UserID = mallCard.UID,
                IsCreatCard = true
            };
            await gradeRecordRepo.InsertAsync(graderecord, writeConcern: WriteConcern.Acknowledged);
            #region 消息中心推送1.0
            try
            {
                //触发开卡绑卡推送

                //消息推送参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("contact", mallCard.Mobile);
                parameters.Add("cardType", mallCard.CardTitle);
                parameters.Add("createTime", mallCard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                TemplateMessage templateMessage = new TemplateMessage()
                {
                    BusinessModuleId = "member",
                    BusinessNodeId = "opencard",
                    MallId = (int)mallCard.MallID,
                    Parameters = parameters,
                    UserId = mallCard.UID
                };
                //推送消息
                TemplateMessageService.Instance.SendAt(DateTime.Now.AddSeconds(10), templateMessage);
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
                parameters.Add("contact", mallCard.Mobile);
                parameters.Add("cardType", mallCard.CardTitle);
                parameters.Add("createTime", mallCard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "opencard",
                    MallId = mallCard.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                };

                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            }
            catch (Exception ex)
            {
            }
            #endregion

            try
            {
                MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                {
                    //MallID = mallcard.MallID,
                    UserId = mallCard.UID
                };
                Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
            }
            catch { }

            //新用户积分奖励
            var super = await BonusTacticFactary.HandlerFactory(mallCard.MallID, BonusAction.NewUser);
            BonusTacticContext context = new BonusTacticContext(super);
            var result = await context.BonusTactic(mallCard.MallID, 0, mallCard.UID, BonusAction.NewUser, mallCard.UID.ToString(), 0, 0, "", null, BonusAction.NewUser.GetDesc());
            //赠送大礼包
            await UserGiftPackageBusiness.GiveGiftPackage(mallCard.MallID, mallCard.UID, Mall.Enum.GiftPackageType.Register);
            #region 用户资料以及完善资料奖励
            //完善资料奖励
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == mallCard.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (userinfo == null)
            {
                userinfo = new Entity.UserInfo();
                if (user != null)
                {
                    userinfo.UID = user.ID;
                    userinfo.ProjectType = user.ProjectType;
                    userinfo.MallID = user.MallID;
                }
                else
                {
                    userinfo.UID = mallCard.UID;
                    userinfo.ProjectType = mallCard.ProjectType;
                    userinfo.MallID = mallCard.MallID;
                }
            }

            if (sub_mallCard.userInfo != null)
            {
                ConvertUserInfoDataByCRM3(sub_mallCard.userInfo, userinfo);
            }

            if (userinfo.ID != 0)
            {
                userinfo.UpdateTime = DateTime.Now;
                await userInfoRepo.UpdateOneAsync(t => t.ID == userinfo.ID, userinfo);
            }
            else
            {
                await userInfoRepo.InsertAsync(userinfo);
            }

            await UserBusniess.PerfectUserInfoBonus(mallCard.MallID, userinfo, isOpenCard: true);
            #endregion

            //计算积分并更新积分引导开卡状态
            await MallCardBusiness.UpdatePreUserBonus(mallCard.MallID, mallCard.UID);
            //更新支付宝付费会员信息（CardNo）
            await aliPayVipMemberRepo.FindOneAndUpdateAsync(t => t.MallID == mallCard.MallID && t.UserID == mallCard.UID, AliPayVipMemberRepo.Update.Set(t => t.CardNo, mallCard.CardNo).Set(t => t.UpdateTime, DateTime.Now));
            //更新第三方平台会员卡
            //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { UserID = mallCard.UID, Act = 2, MallID = mallCard.MallID, AuthToken = accessToken });
            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { UserID = mallCard.UID, Act = 2, MallID = mallCard.MallID, AuthToken = accessToken });

            //解锁
            if (!isExist)
            {
                await UniqueIndexCache.Instance.RemoveByTens(3, key);
            }

            return response;
        }

        /// <summary>
        ///用户资料转换CRM3
        /// </summary>
        /// <param name="userInfoModel"></param>
        /// <param name="userInfo"></param>
        private static void ConvertUserInfoDataByCRM3(MQ.Model.SubModel.CRM3.MQ_SubRM3_UserInfoModel userInfoModel, UserInfo userInfo)
        {
            if (userInfo == null
                || userInfoModel == null)
            {
                return;
            }

            userInfo.UserName = userInfoModel.userName;
            userInfo.Gender = (GenderType)userInfoModel.gender;
            userInfo.AcceptInfoTypeList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.AcceptInfoType>(userInfoModel.acceptInfoTypeList);
            userInfo.ActiveInterestList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.ActiveInterest>(userInfoModel.activeInterestList);
            userInfo.Address = userInfoModel.address;
            userInfo.Age = userInfoModel.age;
            userInfo.Birthday = userInfoModel.birthday;
            if (userInfoModel.birthday.HasValue)
            {
                //获取生日中的年份赋值到出生年份字段
                userInfo.BirthorYear = Convert.ToInt32(userInfoModel.birthday.Value.ToString("yyyy"));
            }
            else if (userInfoModel.age.HasValue)
            {
                //根据年龄计算出出生年份
                var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                userInfo.BirthorYear = curYear - userInfoModel.age.Value;
            }

            userInfo.Business = userInfoModel.business;
            userInfo.CarNO = userInfoModel.carNo;
            userInfo.ChildrenCount = userInfoModel.childrenCount;
            if (userInfoModel.conveyance == 0)
            {
                userInfo.Conveyance = null;
            }
            else
            {
                userInfo.Conveyance = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Conveyance>(userInfoModel.conveyance);
            }
            if (userInfoModel.education == 0)
            {
                userInfo.Education = null;
            }
            else
            {
                userInfo.Education = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Education>(userInfoModel.education);

            }

            userInfo.Email = userInfoModel.email;
            userInfo.FocusInfoList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.FocusInfo>(userInfoModel.focusInfoList);
            if (userInfoModel.hasChildren == 0)
            {
                userInfo.HasChildren = null;
            }
            else
            {
                userInfo.HasChildren = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.HasChildren>(userInfoModel.hasChildren);
            }

            userInfo.HobbyList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Hobby>(userInfoModel.hobbyList);
            userInfo.IDNum =  userInfoModel.idNum;
            if (userInfoModel.income == 0)
            {
                userInfo.Income = null;
            }
            else
            {
                userInfo.Income = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Income>(userInfoModel.income);
            }
            userInfo.InviteCode = userInfoModel.inviteCode;
            if (userInfoModel.isPostal == 0)
            {
                userInfo.IsPostal = null;
            }
            else if (userInfoModel.isPostal == 1)
            {
                userInfo.IsPostal = false;
            }
            else
            {
                userInfo.IsPostal = true;
            }
            //userInfo.IsPostal = userInfoModel.isPostal;
            if (userInfoModel.marital == 0)
            {
                userInfo.Marital = null;
            }
            else
            {
                userInfo.Marital = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Marital>(userInfoModel.marital);
            }

            if (userInfoModel.provinceId == 0 || userInfoModel.cityId == 0)
            {
                userInfo.ProvincialAreas = "";
            }
            else
            {
                var provinceID = userInfoModel.provinceId;
                var cityID = userInfoModel.cityId;
                var districtsID = userInfoModel.districtsId;
                var province = !string.IsNullOrEmpty(userInfoModel.province) ? userInfoModel.province : "";
                var city = !string.IsNullOrEmpty(userInfoModel.city) ? userInfoModel.city : "";
                var districts = !string.IsNullOrEmpty(userInfoModel.districts) ? userInfoModel.districts : "";

                userInfo.ProvincialAreas = "{" + string.Format("\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":\"{3}\",\"City\":\"{4}\",\"Districts\":\"{5}\"", provinceID, cityID, districtsID, province, city, districts) + "}";
            }
            //userInfo.ProvincialAreas = string.Format("{{\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":{3},\"City\":{4},\"Districts\":{5}}}", userInfoModel.provinceId, userInfoModel.cityId, userInfoModel.districtsId, userInfoModel.province != null ? userInfoModel.province : "", userInfoModel.city != null ? userInfoModel.city : "", userInfoModel.districts != null ? userInfoModel.districts : "");

            userInfo.Reference = userInfoModel.reference;
            userInfo.ShoppingInterestList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.ShoppingInterest>(userInfoModel.shoppingInterestList);
            userInfo.Wechat = userInfoModel.wechat;
            userInfo.ThirdCardNo = userInfoModel.thirdCardNo;

            userInfo.CredentialsType = (Mall.Enum.CredentialsType)userInfoModel.credentialsType;
            userInfo.Credentials = userInfoModel.credentials;

            DateTime cBirthday1;
            if (DateTime.TryParse(userInfoModel.childBirthday1, out cBirthday1))
            {
                userInfo.ChildrenBirthday1 = cBirthday1;
            }
            DateTime cBirthday2;
            if (DateTime.TryParse(userInfoModel.childBirthday2, out cBirthday2))
            {
                userInfo.ChildrenBirthday2 = cBirthday2;
            }
            DateTime cBirthday3;
            if (DateTime.TryParse(userInfoModel.childBirthday3, out cBirthday3))
            {
                userInfo.ChildrenBirthday3 = cBirthday3;
            }
            userInfo.Remark1 = userInfoModel.remark1;
            userInfo.Remark2 = userInfoModel.remark2;
            userInfo.Remark3 = userInfoModel.remark3;
            userInfo.Remark4 = userInfoModel.remark4;
            userInfo.Remark5 = userInfoModel.remark5;
            userInfo.Remark6 = userInfoModel.remark6;
            userInfo.Remark7 = userInfoModel.remark7;
            userInfo.Remark8 = userInfoModel.remark8;
            userInfo.Remark9 = userInfoModel.remark9;
            userInfo.Remark10 = userInfoModel.remark10;
            userInfo.Remark11 = userInfoModel.remark11;
            userInfo.Remark12 = userInfoModel.remark12;
            userInfo.Remark13 = userInfoModel.remark13;
            userInfo.Remark14 = userInfoModel.remark14;
            userInfo.Remark15 = userInfoModel.remark15;
            userInfo.Remark16 = userInfoModel.remark16;
            userInfo.Remark17 = userInfoModel.remark17;
            userInfo.Remark18 = userInfoModel.remark18;
            userInfo.Remark19 = userInfoModel.remark19;
            userInfo.Remark20 = userInfoModel.remark20;
        }
    }
}
