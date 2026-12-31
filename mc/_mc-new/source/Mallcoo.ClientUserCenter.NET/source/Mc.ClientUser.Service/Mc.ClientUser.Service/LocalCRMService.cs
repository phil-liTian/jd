using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.LocalCRM;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 本地crm线上对接
    /// </summary>
    public static class LocalCRMService
    {
        #region 仓储

        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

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
        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }
        private static ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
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
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        private static AliPayVipMemberRepo aliPayVipMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayVipMemberRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 本地crm等级变更事件
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> MallCardUpGradeMQ(MallCardUpGradeMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            if (request == null
                || request.MallID <= 0
                || string.IsNullOrWhiteSpace(request.RefID_get)
                )
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var bres = await GradeChangeSub.Sub(ModelConverter.ConvertObject<MallCardUpGradeMQRequest, GradeChangeModel>(request), request.IsMessageSwitch, request.SendTime);

            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID_get && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            #region 触发会员数据同步
            //await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = request.MallID, UserID = mallcard.UID });
            //同步会员信息
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.GetMallCard(request.MallID, mallcard.UID, isrealBonus: true);
            //推送第三方平台
            try
            {
                #region 触发通知第三方平台积分变更
                //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { Act = 2, UserID = mallcard.UID, MallID = mallcard.MallID });
                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallcard.UID, MallID = mallcard.MallID });
                #endregion
            }
            catch { }
            #endregion

            res.Code = bres.DStatus;
            res.Message = bres.Message;
            return res;
        }

        public static async Task<ResponseModel> MallCardUpHjProjectIdMQ(MallCardUpHjProjectRequest request)
        {
            ResponseModel res = new ResponseModel();

            if (request == null
                || request.MallID <= 0
                || string.IsNullOrWhiteSpace(request.RefID_get)
                )
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(x => x.ID == request.MallID && x.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = -1;
                res.Message = "商场不存在";
                return res;
            }
            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }
            string remark = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.Remark))
            {
                remark = HttpUtility.UrlDecode(request.Remark, Encoding.UTF8);
            }


            DateTime hjProjectUpdate;
            if (!DateTime.TryParse(request.ChangeTime, out hjProjectUpdate))
            {
                hjProjectUpdate = DateTime.Now;
            }

            if (listMallIdList != null && listMallIdList.Count > 0)
            {
                await mallcardRepo.UpdateManyAsync(u => listMallIdList.Contains(u.MallID) && u.RefID == request.RefID_get && u.Status != Status.Deleted,
                    MallCardRepo.Update.Set(s => s.HjProjectID, request.MallID)
                    .Set(s => s.HjProjectTime, hjProjectUpdate)
                    .Set(s => s.UpdateTime, DateTime.Now));
            }
            return res;
        }

        /// <summary>
        /// 本地crm积分超上限事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SendBonusLimitMQ(SendBonusLimitMQRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.RefID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var bres = await BonusLimitSub.Sub(ModelConverter.ConvertObject<SendBonusLimitMQRequest, BonusLimitModel>(request));
            res.Code = bres.DStatus;
            res.Message = bres.Message;
            return res;
        }
        /// <summary>
        ///  本地crm积分变更事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ModifyVipBonusMQ(ModifyVipBonusMQRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.CardRefID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = -1;
                res.Message = "线上会员不存在";
                return res;
            }

            var bres = await ModifyVipBonusSub.Sub(ModelConverter.ConvertObject<ModifyVipBonusMQRequest, ModifyVipBonusModel>(request));
            res.Code = bres.DStatus;
            res.Message = bres.Message;

            #region 触发会员同步
            await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = request.MallID, UserID = mallcard.UID });
            #endregion

            return res;
        }

        /// <summary>
        ///  本地crm修改会员状态事件
        ///  //perry:需要确认逻辑是否正确
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeMallCardStatusMQ(ChangeMallCardStatusMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            #region 基础数据获取和验证

            var mallcard = await mallcardRepo.GetAsync(x => x.MallID == request.MallID && x.RefID == request.RefID && x.Status != Status.Deleted);
            if (mallcard == null)
            {
                res.Code = -1;
                res.Message = "线上会员不存在";
                return res;
            }
            var mall = await mallRepo.GetAsync(x => x.ID == request.MallID && x.Status == Status.Normal);
            if (mallcard == null)
            {
                res.Code = -1;
                res.Message = "商场不存在";
                return res;
            }
            if (request.Status == mallcard.Status)
            {
                return res;
            }
            mallcard.Status = request.Status;
            #endregion

            //通过会员池修改

            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }

            //List<Mall.Entity.Mall> malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mall.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });
            if (listMallIdList != null && listMallIdList.Count > 0)
            {
                //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                foreach (var mid in listMallIdList)
                {
                    await DisposeMallCardStatus(request, mallcard, mid);
                }
            }

            //else
            //{
            //    await DisposeMallCardStatus(request, mallcard, mallcard.MallID);
            //}

            #region 等级变更通知第三方平台
            //因为该方法本来就是由第三方平台通知过来的，所以不需要再通知他们，否则是否会行程死循环？
            //MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = mallcard.MallID, UserID = mallcard.UID, Act = 2 });
            #endregion

            return res;
        }

        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="sub_mallcard"></param>
        /// <param name="mallcard"></param>
        /// <param name="mid"></param>
        private static async Task<bool> DisposeMallCardStatus(ChangeMallCardStatusMQRequest request, MallCard mallcard, long mid)
        {
            var myMallcard = await mallcardRepo.GetAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status != Mall.Enum.Status.Deleted);
            if (myMallcard == null)
            {
                return true;
            }

            long? logicID = null;
            if (mallcard.Status != Status.Normal)
            {
                logicID = myMallcard.ID;
            }

            //1. 更新一下MallCard表的状态
            myMallcard = await mallcardRepo.FindOneAndUpdateAsync(t => t.ID == myMallcard.ID,
                MallCardRepo.Update.Set(t => t.Status, mallcard.Status)
                .Set(t => t.LogicID, logicID)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, mallcard.Updator)
                .Set(t => t.UpdatorID, mallcard.UpdatorID));

            if (myMallcard == null)
            {
                return true;
            }

            //2. 插入会员状态变更历史
            await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
            {
                Remark = request.remark,
                TableKeyID = mallcard.ID,
                MallID = mid,
                CreateTime = DateTime.Now,
                UpdateStatus = mallcard.Status,
                //Updator = Identity.CMSUser.Name,
                //UpdatorID = Identity.CMSUser.ID,
                UserUpdateStatusType = UserUpdateStatusType.MallCard,
                Desc = ""
            });

            #region 会员冻结解冻发布订阅
            try
            {
                Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
                {
                    MallID = mid,
                    UserID = mallcard.UID,
                    Mobile = mallcard.Mobile,
                    CardNo = mallcard.CardNo,
                    RefID = mallcard.RefID,
                    UpdateStatus = mallcard.Status,
                    UpdatorID = mallcard.UpdatorID,
                    Updator = mallcard.Updator,
                    CreateTime = mallcard.UpdateTime,
                    Remark = request.remark
                };
                MallCardStatusPub.Pub(mqMallCardCS);
            }
            catch
            { }

            #endregion

            return true;
        }

        /// <summary>
        ///  本地crm会员新增事件
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> AddMallCardMQ(AddMallCardMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectconfig == null)
            {
                res.Code = -1;
                res.Message = "项目配置不存在";
                return res;
            }
            if (string.IsNullOrEmpty(request.Code) || request.MallID == 0 || string.IsNullOrEmpty(request.RefID) || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(x => x.ID == request.MallID);

            //会员池
            //List<long> listMallIdList = new List<long>();
            //var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            //if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            //{
            //    listMallIdList = userBusinessBonusPool.IDList;
            //}

            //var malllist = await mallRepo.GetListAsync(t => t.SubGroupID == mall.SubGroupID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID });
            //if (listMallIdList != null && listMallIdList.Count > 0)
            //{
            MallCard mallCard = null;
            //开卡用户授权Token
            var accessToken = string.Empty;
            //var mallIDList = malllist.Select(t => t.ID).ToList();
            var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == request.Code.ToString());
            var user = await userRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.Status != Mall.Enum.Status.Deleted && t.Mobile == request.Mobile, readPreference: ReadPreference.PrimaryPreferred);
            var mc = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID.ToString() && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            //开卡锁
            var isExist = true;
            string key = string.Format("{0}{1}", request.MallID, request.Mobile);
            if (mc == null)
            {
                //判断是否已经开卡或者已经处于开卡中状态
                isExist = await UniqueIndexCache.Instance.ExistByTens(3, key);
                if (isExist)
                {
                    System.Threading.Thread.Sleep(500); //延时0.5s
                    //存在锁再次查询会员
                    mc = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID.ToString() && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
                    //未查询到数据返回开卡中
                    if (mc == null)
                    {
                        res.Code = 1001;
                        res.Message = "正在为您开卡请稍后";
                        return res;
                    }
                }
            }

            if (mc == null)
            {
                var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
                var addmember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.InvitedUID, t.BusinessSourceID, t.BusinessSourceData, t.Access_Token }, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                //生成用户
                if (user == null)
                {
                    var userid = await userRepo.CreateIncIDAsync();
                    var mallcoono = await autoIncrementedRepo.GetIncValue(request.MallID, "User", "MallcooNo");
                    var nickName = "Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5);
                    user = new Mall.Entity.User()
                    {
                        ID = userid,
                        MallID = request.MallID,
                        ProjectType = projectconfig.ID,
                        Mobile = request.Mobile,
                        MallcooNo = mallcoono,
                        NickName = nickName,
                        MobileVerStatus = MobileVerStatus.Authenticated,
                        DataSource = request.DataSource
                    };

                    user.BusinessSourceID = 201;
                    user.BusinessSourceData = "后台手动开卡";

                    if (addmember != null)
                    {
                        user.BusinessSourceID = addmember.BusinessSourceID;
                        user.BusinessSourceData = addmember.BusinessSourceData;
                        user.InvitedUID = addmember.InvitedUID;
                    }
                    //2022-03-15 改为统一添加用户
                    //await userRepo.InsertAsync(user);
                    await userContext.AddUser(user);
                }

                //生成会员
                mallCard = new Entity.MallCard()
                {
                    MallID = request.MallID,
                    ApplyTime = request.CreateTime,
                    Bonus = request.Bonus,
                    CardNo = request.CardNo,
                    CardTitle = membercardconfig != null ? membercardconfig.Title : "",// sub_mallcard.CardTitle,
                    CreateTime = request.CreateTime,
                    IsBindUser = true,
                    IsBindCard = false,//sub_mallcard.IsBindCard
                                       //CardLevel = membercardconfig != null ? membercardconfig.CardLevel : 0,
                    CardTypeID = membercardconfig != null ? membercardconfig.ID : 0,
                    Mobile = request.Mobile,
                    UID = user.ID,
                    DataSource = request.DataSource,
                    //Status = sub_mallcard.Status,
                    RefID = request.RefID.ToString(),
                    ProjectType = projectconfig.ID,
                    SourceMallID = request.MallID,
                };

                //开卡用户授权Token
                //accessToken = string.Empty;

                mallCard.BusinessSourceID = 201;
                mallCard.BusinessSourceData = "后台手动开卡";
                if (addmember != null)
                {
                    mallCard.BusinessSourceID = addmember.BusinessSourceID;
                    mallCard.BusinessSourceData = addmember.BusinessSourceData;
                    mallCard.InvitedUID = addmember.InvitedUID;
                    accessToken = addmember.Access_Token;
                }
                try
                {
                    if (request.HjProject != null)
                    {
                        if (request.HjProject.Value == 1)
                        {
                            mallCard.HjProjectID = mallCard.MallID;
                        }
                    }
                }
                catch (Exception)
                {

                }

                await userContext.InsertMallCard(mallCard);
                //await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);
            }
            else
            {
                try
                {
                    if (request.HjProject != null)
                    {
                        if (request.HjProject.Value == 1)
                        {
                            //mallCard.HjProjectID = mallCard.MallID;
                            await mallcardRepo.UpdateOneAsync(u => u.ID == mc.ID, MallCardRepo.Update.Set(s => s.HjProjectID, mc.MallID).Set(s => s.HjProjectTime, mc.ApplyTime).Set(s => s.UpdateTime, DateTime.Now));
                        }
                    }
                }
                catch (Exception)
                {

                }
            }

            if (mallCard == null)
            {
                //mallcard = mallcardlist.FirstOrDefault();
                mallCard = mc;
                //认为新开卡，赋值本次推送的MallID
                mallCard.IsActive = false;
                mallCard.MallID = request.MallID;

                var addmember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.InvitedUID, t.BusinessSourceID, t.BusinessSourceData, t.Access_Token }, sortExp: t => t.ID, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                if (addmember != null)
                {
                    accessToken = addmember.Access_Token;

                    mallCard.BusinessSourceID = addmember.BusinessSourceID;
                    mallCard.BusinessSourceData = addmember.BusinessSourceData;
                    mallCard.InvitedUID = addmember.InvitedUID;
                }
            }
            if (mallCard != null)
            {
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
                //await UserGiftPackageBusiness.GiveGiftPackage(mallcard.MallID, mallcard.UID, Mall.Enum.GiftPackageType.Register);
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

                if (request.UserInfo != null)
                {
                    ConvertUserInfoData(request.UserInfo, userinfo);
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
                //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { UserID = mallcard.UID, Act = 2, MallID = mallcard.MallID, AuthToken = accessToken });

                //开卡事件埋点
                try
                {
                    MQMallCard mqMallCard = ModelConverter.ConvertObject<MallCard, MQMallCard>(mallCard);
                    OpenCardPub.Pub(mqMallCard);
                }
                catch (Exception ex)
                {

                }
                //}

            }

            //解锁
            if (!isExist)
            {
                await UniqueIndexCache.Instance.RemoveByTens(3, key);
            }
            return res;
        }

        /// <summary>
        /// 本地crm用户资料转换
        /// </summary>
        /// <param name="userInfoModel"></param>
        /// <param name="userInfo"></param>
        private static void ConvertUserInfoData(ContractModel.LocalCRM.UserInfoModel userInfoModel, UserInfo userInfo)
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
            userInfo.ChildrenBirthday1 = userInfoModel.ChildrenBirthday1;
            userInfo.ChildrenBirthday2 = userInfoModel.ChildrenBirthday2;
            userInfo.ChildrenBirthday3 = userInfoModel.ChildrenBirthday3;
            userInfo.CredentialsType = userInfoModel.CredentialsType;
            userInfo.Credentials = userInfoModel.Credentials;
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

        /// <summary>
        ///  本地crm修改用户状态事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeUserStatusMQ(ChangeUserStatusMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            res.Code = 1;
            res.Message = "暂无实现";

            return res;
        }

        /// <summary>
        /// 本地crm修改用户资料事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeUserInfoMQ(ChangeUserInfoMQRequet request)
        {
            ResponseModel res = new ResponseModel();

            List<long> mallidlist = null;

            var mall = await mallRepo.GetAsync(x => x.ID == request.MallID);
            if (mall == null)
            {
                res.Code = -1;
                res.Message = "项目不存在";
                return res;
            }

            var malllist = await mallRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID });
            if (malllist != null && malllist.Count > 0)
            {
                mallidlist = malllist.Select(t => t.ID).ToList();
            }
            if (mallidlist != null && mallidlist.Count > 0)
            {
                var mallcard = await mallCardRepo.GetAsync(t => t.RefID == request.RefID.ToString() && mallidlist.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
                if (mallcard != null)
                {
                    var userinfo = await userInfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (userinfo == null)
                    {
                        userinfo = new Entity.UserInfo();
                        userinfo.UID = mallcard.UID;

                        var user = await userRepo.GetAsync(t => t.ID == mallcard.UID);
                        if (user != null)
                        {
                            userinfo.ProjectType = user.ProjectType;
                            userinfo.MallID = user.MallID;
                        }
                        else
                        {
                            userinfo.ProjectType = mallcard.ProjectType;
                            userinfo.MallID = mallcard.MallID;
                        }
                    }

                    userinfo.UserName = request.UserName;
                    userinfo.Gender = request.Gender;
                    userinfo.AcceptInfoTypeList = request.AcceptInfoTypeList;
                    userinfo.ActiveInterestList = request.ActiveInterestList;
                    userinfo.Address = request.Address;
                    userinfo.Age = request.Age;
                    userinfo.Birthday = request.Birthday;
                    if (request.Birthday.HasValue)
                    {
                        //获取生日中的年份赋值到出生年份字段
                        userinfo.BirthorYear = Convert.ToInt32(request.Birthday.Value.ToString("yyyy"));
                    }
                    else if (request.Age.HasValue)
                    {
                        //根据年龄计算出出生年份
                        var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                        userinfo.BirthorYear = curYear - request.Age.Value;
                    }

                    userinfo.Business = request.Business;
                    userinfo.CarNO = request.CarNO;
                    userinfo.ChildrenCount = request.ChildrenCount;
                    userinfo.Conveyance = request.Conveyance;
                    userinfo.Education = request.Education;
                    userinfo.Email = request.Email;
                    userinfo.FocusInfoList = request.FocusInfoList;
                    userinfo.HasChildren = request.HasChildren;
                    userinfo.HobbyList = request.HobbyList;
                    userinfo.Credentials = request.Credentials;
                    userinfo.CredentialsType = request.CredentialsType;
                    userinfo.IDNum = request.IDNum;
                    userinfo.Income = request.Income;
                    userinfo.InviteCode = request.InviteCode;
                    userinfo.IsPostal = request.IsPostal;
                    userinfo.Marital = request.Marital;
                    userinfo.ProvincialAreas = request.ProvincialAreas;
                    userinfo.Reference = request.Reference;
                    userinfo.ShoppingInterestList = request.ShoppingInterestList;
                    userinfo.Wechat = request.Wechat;
                    userinfo.ThirdCardNo = request.ThirdCardNo;
                    userinfo.ChildrenBirthday1 = request.ChildrenBirthday1;
                    userinfo.ChildrenBirthday2 = request.ChildrenBirthday2;
                    userinfo.ChildrenBirthday3 = request.ChildrenBirthday3;
                    userinfo.Remark1 = request.Remark1;
                    userinfo.Remark2 = request.Remark2;
                    userinfo.Remark3 = request.Remark3;
                    userinfo.Remark4 = request.Remark4;
                    userinfo.Remark5 = request.Remark5;
                    userinfo.Remark6 = request.Remark6;
                    userinfo.Remark7 = request.Remark7;
                    userinfo.Remark8 = request.Remark8;
                    userinfo.Remark9 = request.Remark9;
                    userinfo.Remark10 = request.Remark10;
                    userinfo.Remark11 = request.Remark11;
                    userinfo.Remark12 = request.Remark12;
                    userinfo.Remark13 = request.Remark13;
                    userinfo.Remark14 = request.Remark14;
                    userinfo.Remark15 = request.Remark15;
                    userinfo.Remark16 = request.Remark16;
                    userinfo.Remark17 = request.Remark17;
                    userinfo.Remark18 = request.Remark18;
                    userinfo.Remark19 = request.Remark19;
                    userinfo.Remark20 = request.Remark20;
                    if (userinfo.ID != 0)
                    {
                        await userInfoRepo.UpdateOneAsync(t => t.ID == userinfo.ID, userinfo);
                    }
                    else
                    {
                        await userInfoRepo.InsertAsync(userinfo);
                    }
                }
            }

            return res;
        }

        /// <summary>
        /// 本地CRM消费积分事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ConsumeBonusMQ(ConsumeBonusMQRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.CardRefID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = -1;
                res.Message = "线上会员不存在";
                return res;
            }

            ConsumeBonusDModel dModel = ModelConverter.ConvertObject<ConsumeBonusMQRequest, ConsumeBonusDModel>(request);
            var consume = await consumeRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID, includeFieldExp: o => new { o.ID, o.ShopID }, readPreference: ReadPreference.PrimaryPreferred);
            if (consume != null)
            {
                dModel.ShopID = consume.ShopID;
                var consumePayList = await consumePayRepo.GetListAsync(t => t.ConsumeID == consume.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (consumePayList?.Count > 0)
                {
                    dModel.ConsumePayList = ModelConverter.ConvertObject<List<Entity.Consumes.ConsumePay>, List<MQ.Model.ConsumePay>>(consumePayList);
                }
            }
            else
            {
                var shop = await shopRepo.GetAsync(t => t.MallID == request.MallID && t.ShopCode == request.ShopID.ToString() && t.Status == Status.Normal, includeFieldExp: o => new { o.ID });
                if (shop != null)
                {
                    dModel.ShopID = shop.ID;
                }
                else
                {
                    dModel.ShopID = 0;
                }
            }
            var membercardconfig = memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == request.CardTypeID.ToString()).Result;
            if (membercardconfig != null)
            {
                dModel.CardTypeID = membercardconfig.ID;
            }
            else
            {
                dModel.CardTypeID = 0;
            }
            var bres = await ConsumeBonusSub.Sub(dModel);
            res.Code = bres.DStatus;
            res.Message = bres.Message;

            #region 触发会员同步
            await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = request.MallID, UserID = mallcard.UID });
            #endregion
            return res;
        }
        /// <summary>
        /// 本地CRM退货退积分事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ReturnConsumeMQ(ReturnConsumeMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            res.Code = 1;
            res.Message = "暂无实现";
            return res;
        }
        /// <summary>
        /// 本地crm修改线上用户手机事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeUserMobileMQ(ChangeUserMobileMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            /**

            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OldMobile)
                || string.IsNullOrEmpty(request.RefID)
                || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var user = await userContext.GetUserByMobile(request.MallID, request.OldMobile);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = "用户不存在";
                return res;
            }

            DateTime curTime = DateTime.Now;

            //通知消息中心变更
            try
            {
                MessageCenter.Protocol.MemberInfoRequest requestmessage = new MessageCenter.Protocol.MemberInfoRequest()
                {
                    //MallID = request.UserPostCModel.MallID,
                    UserId = user.ID
                };
                Mc.MessageCenter.Client.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
            }
            catch { }
            //记录变更日志
            await changeMobileHistoryRepo.InsertAsync(new ChangeMobileHistory()
            {
                MallID = request.MallID,
                UserID = user.ID,
                NewMobile = request.Mobile,
                OldMobile = user.Mobile,
                Updator = string.IsNullOrEmpty(request.Updator) ? user.NickName : request.Updator,
                UpdatorID = request.UpdatorID,
                Remark = request.Remark
            });

            #region 用户手机号变更事件发布订阅
            //用户手机号变更事件埋点
            try
            {
                ClientUser.MQ.Model.MQUserMobileChange mqMobileChange = new ClientUser.MQ.Model.MQUserMobileChange()
                {
                    MallID = mall.ID,
                    GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                    UserID = user.ID,
                    ProjectType = user.ProjectType,
                    OldMobile = user.Mobile,
                    NewMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    Updator = string.IsNullOrEmpty(request.Updator) ? user.NickName : request.Updator,
                    UpdatorID = request.UpdatorID,
                    Remark = request.Remark
                };
                UserMobileChangePub.Pub(mqMobileChange);
                //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMobileChange), "usertopic.usermobilechange." + request.MallID, "usertopic");
            }
            catch (Exception ex)
            {

            }
            #endregion
            **/
            return res;
        }

        /// <summary>
        /// 本地CRM消费积分作废事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DiscardConsBonusMQ(DiscardConsBonusMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            #region 参数验证
            if (request == null
                    || request.MallID <= 0
                    || string.IsNullOrEmpty(request.RefID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            #endregion

            //商场信息
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            //积分变更记录处理方式
            var bonusHistoryUser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.BonusAction == request.BonusAction);
            if (bonusHistoryUser == null)
            {
                res.Code = BonusCodeEnum.BonusHistoryUserNotExist.GetValue();
                res.Message = BonusCodeEnum.BonusHistoryUserNotExist.GetDesc();

                //同步会员数据，兼容只在crm中存在的积分数据
                var mallCardbyCardRefID = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.CardRefID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCardbyCardRefID == null)
                {
                    res.Code = CodeEnum.MallCardIsNull.GetValue();
                    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                    return res;
                }

                #region 触发会员同步
                await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = request.MallID, UserID = mallCardbyCardRefID.UID });
                #endregion
                return res;
            }

            //会员信息
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == bonusHistoryUser.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            DateTime curTime = DateTime.Now;
            var dataStatus = DataStatus.Invalid;
            DateTime invalidTime = curTime;
            var invalidDesc = request.Desc;

            await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonusHistoryUser.ID,
                 BonusHistoryUserRepo.Update.Set(t => t.DataStatus, dataStatus)
                 .Set(t => t.InvalidTime, invalidTime)
                 .Set(t => t.InvalidDesc, invalidDesc)
                 .Set(t => t.UpdateTime, curTime));

            ConsBonusHistory consBonusHistory = null;
            //消费积分处理
            if (bonusHistoryUser.BonusAction == BonusAction.Cost)
            {
                consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID);
                if (consBonusHistory != null)
                {
                    await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == consBonusHistory.ID,
                                 ConsBonusHistoryRepo.Update.Set(t => t.DataStatus, dataStatus)
                                 .Set(t => t.InvalidTime, invalidTime)
                                 .Set(t => t.InvalidDesc, invalidDesc)
                                 .Set(t => t.UpdateTime, curTime));

                    //消费积分记录相关消费信息作废
                    var consume = await consumeRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID);
                    if (consume != null)
                    {
                        await consumeRepo.FindOneAndUpdateAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID,
                            ConsumeRepo.Update.Set(t => t.DataStatus, dataStatus)
                            .Set(t => t.InvalidTime, invalidTime)
                            .Set(t => t.UpdateTime, curTime));
                    }

                    //退货退积分记录作废
                    await returnBonusHistoryRepo.UpdateManyAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.Status == Status.Normal, ReturnBonusHistoryRepo.Update.Set(t => t.DataStatus, dataStatus)
                                  .Set(t => t.InvalidTime, invalidTime)
                                  .Set(t => t.UpdateTime, curTime));
                }
            }

            #region 积分作废事件发布订阅
            //积分作废事件发布订阅
            ClientUser.MQ.Model.MQBonusInvalid mqBonusInvalid = new ClientUser.MQ.Model.MQBonusInvalid()
            {
                MallID = mallCard.MallID,
                BonusAction = bonusHistoryUser.BonusAction,
                RefID = bonusHistoryUser.RefID,
                Bonus = bonusHistoryUser.Bonus,
                InvalidTime = invalidTime,
                InvalidDesc = invalidDesc
            };

            if (consBonusHistory != null)
            {
                mqBonusInvalid.ShopID = consBonusHistory.ShopID;
                mqBonusInvalid.ShopName = consBonusHistory.ShopName;
                mqBonusInvalid.ShopCode = consBonusHistory.ShopCode;
                mqBonusInvalid.Amount = consBonusHistory.Amount;
                mqBonusInvalid.TradeNo = consBonusHistory.TradeNo;
                mqBonusInvalid.TradeSerialNo = consBonusHistory.TradeSerialNo;
                mqBonusInvalid.TradeTime = consBonusHistory.TradeTime;
                mqBonusInvalid.TradeID = consBonusHistory.TradeID;
            }

            try
            {
                BonusInvalidPub.Pub(mqBonusInvalid);
            }
            catch (Exception)
            {
            }
            #endregion

            #region 触发会员同步
            await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = request.MallID, UserID = mallCard.UID });
            #endregion

            #region 触发通知第三方平台积分变更
            try
            {
                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallCard.UID, MallID = mallCard.MallID, Bonus = bonusHistoryUser.Bonus, RefID = bonusHistoryUser.RefID });
            }
            catch { }
            #endregion

            return res;
        }

        /// <summary>
        /// 本地CRM积分审核事件
        /// </summary>
        /// <param name="requet"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> BonusVerifyMQ(BonusVerifyMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            #region 参数验证
            if (request == null
                    || request.MallID <= 0
                    || string.IsNullOrEmpty(request.RefID)
                    || request.BonusVerifyTime == DateTime.MinValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //异步处理状态，仅支持成功或者失败两种状态
            if (request.BonusVerifyStatus != BonusVerifyStatus.Closed
                && request.BonusVerifyStatus != BonusVerifyStatus.Verified
                 && request.BonusVerifyStatus != BonusVerifyStatus.Normal)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            #endregion

            //商场信息
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            //积分变更记录处理方式
            var bonusHistoryUser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.BonusAction == request.BonusAction && 
                (t.AuditStatus == BonusVerifyStatus.WaitVerify || t.BonusAsyncStatus!=null));
            if (bonusHistoryUser == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = "积分历史记录不存在";
                return res;
            }

            //会员信息
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == bonusHistoryUser.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            DateTime curTime = DateTime.Now;
            var dataStatus = DataStatus.Normal;
            DateTime? invalidTime = null;
            if (request.BonusVerifyStatus == BonusVerifyStatus.Closed)
            {
                dataStatus = DataStatus.Invalid;
                invalidTime = curTime;
            }
            await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonusHistoryUser.ID,
                 BonusHistoryUserRepo.Update.Set(t => t.Bonus, request.Bonus)
                 .Set(t => t.RealBonus, request.Bonus)
                 .Set(t => t.AuditStatus, request.BonusVerifyStatus)
                 .Set(t => t.AuditorTime, request.BonusVerifyTime)
                 .Set(t => t.DataStatus, dataStatus)
                 .Set(t => t.BonusAsyncStatus, request.AsyncStatus)
                 .Set(t => t.InvalidTime, invalidTime)
                 .Set(t => t.UpdateTime, curTime));

            ConsBonusHistory consBonusHistory = null;
            //消费积分处理
            if (bonusHistoryUser.BonusAction == BonusAction.Cost)
            {
                consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID && (t.AuditStatus == BonusVerifyStatus.WaitVerify || t.BonusAsyncStatus != null));
                if (consBonusHistory != null)
                {
                    await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == consBonusHistory.ID,
                                 ConsBonusHistoryRepo.Update.Set(t => t.Bonus, request.Bonus)
                                 .Set(t => t.RealBonus, request.Bonus)
                                 .Set(t => t.AuditStatus, request.BonusVerifyStatus)
                                 .Set(t => t.AuditorTime, request.BonusVerifyTime)
                                 .Set(t => t.DataStatus, dataStatus)
                                 .Set(t => t.BonusAsyncStatus, request.AsyncStatus)
                                 .Set(t => t.InvalidTime, invalidTime)
                                 .Set(t => t.UpdateTime, curTime));
                    //消费积分记录相关消费信息
                    var consume = await consumeRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID);
                    if (consume != null)
                    {
                        //如果积分审核状态为关闭修改消费数据状态为作废
                        if (request.BonusVerifyStatus == BonusVerifyStatus.Closed)
                        {
                            await consumeRepo.FindOneAndUpdateAsync(t => t.ID == consume.ID, ConsumeRepo.Update.Set(t => t.DataStatus, DataStatus.Invalid).Set(t => t.UpdateTime, curTime).Set(t => t.InvalidTime, curTime));
                        }
                        long refid = 0;
                        //消费积分来源是客服台积分或者拍照积分
                        //&&RefID有值能转换
                        if ((consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord || consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            && !string.IsNullOrEmpty(consume.RefID)
                            && long.TryParse(consume.RefID, out refid))
                        {
                            //临时增加状态处理
                            PosTicketBonusStatus csTicketBonusStatus = PosTicketBonusStatus.Approved;
                            PosTicketBonusStatus posTicketBonusStatus = PosTicketBonusStatus.Approved;
                            var desc = "";
                            var bonus = request.Bonus;
                            if (request.BonusVerifyStatus == BonusVerifyStatus.Closed)
                            {
                                posTicketBonusStatus = PosTicketBonusStatus.Reject;
                                csTicketBonusStatus = PosTicketBonusStatus.Fail;
                                desc = request.Desc;
                                bonus = 0;
                            }
                            //异步积分处理失败
                            /*else if (request.BonusVerifyStatus == BonusVerifyStatus.Verified && request.AsyncStatus == BonusAsyncStatus.Fail)
                            {
                                posTicketBonusStatus = PosTicketBonusStatus.Reject;
                                csTicketBonusStatus = PosTicketBonusStatus.Fail;
                                desc = "异步积分处理失败"; //sub_CRMBonusVerify.remark;
                                bonus = 0;
                            }*/
                            //else if (request.BonusVerifyStatus == BonusVerifyStatus.Invalid)
                            //{
                            //    posTicketBonusStatus = PosTicketBonusStatus.Fail;
                            //}


                            //查询客服台积分表
                            if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                            {
                                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID && t.Status == PosTicketBonusStatus.Approving,
                                    CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.Bonus), bonus)
                                   .Set(nameof(CsTicketBonus.Status), csTicketBonusStatus)
                                   .Set(nameof(CsTicketBonus.VerifyTime), curTime)
                                   .Set(nameof(CsTicketBonus.VerifyMsg), desc));
                            }
                            //查询拍照积分表
                            else if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            {
                                var entity = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid && t.Status == PosTicketBonusStatus.Approving, PosTicketBonusRepo.Update
                                             .Set(nameof(PosTicketBonus.Bonus), bonus)
                                             .Set(nameof(PosTicketBonus.Status), posTicketBonusStatus)
                                             .Set(nameof(PosTicketBonus.IsOnlyMark), consBonusHistory.IsOnlyMark)
                                             .Set(nameof(PosTicketBonus.Reason), desc)
                                             .Set(nameof(PosTicketBonus.VerifyTime), curTime)
                                             .Set(nameof(PosTicketBonus.VerifyMsg), desc));
                                if (entity != null)
                                {
                                    if (posTicketBonusStatus == PosTicketBonusStatus.Approved)
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //推送拍照积分审核通过消息
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("curScore", request.CurrentBonus.ToString());
                                            parameters.Add("auditTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("ShopName", entity.ShopName);
                                            parameters.Add("changeScore", entity.Bonus.ToString());
                                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                            {
                                                BusinessModuleId = "point",
                                                BusinessNodeId = "pointchecksuccess",
                                                MallId = (int)consume.MallID,
                                                Parameters = parameters,
                                                UserId = consume.UserID
                                            };
                                            //推送消息
                                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {
                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //推送拍照积分审核通过消息
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("curScore", request.CurrentBonus.ToString());
                                            parameters.Add("auditTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("ShopName", entity.ShopName);
                                            parameters.Add("changeScore", entity.Bonus.ToString());
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "point",
                                                Event = "pointchecksuccess",
                                                MallId = consume.MallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = consume.UserID }
                                            };
                                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                    else if (posTicketBonusStatus == PosTicketBonusStatus.Reject)
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //发消息
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("auditFailReason", entity.Reason);
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                            {
                                                BusinessModuleId = "point",
                                                BusinessNodeId = "pointcheckfail",
                                                MallId = (int)entity.MallID,
                                                Parameters = parameters,
                                                UserId = entity.UID
                                            };
                                            //推送消息
                                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //发消息
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("auditFailReason", entity.Reason);
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "point",
                                                Event = "pointcheckfail",
                                                MallId = entity.MallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = entity.UID }
                                            };
                                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                }
            }

            try
            {
                ///当获得积分大于或者小于0时触发积分推送
                if (request.Bonus != 0 && bonusHistoryUser.BonusAction != BonusAction.Cost)
                {
                    //触发积分变更推送
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (request.CurrentBonus).ToString());
                    parameters.Add("changeScore", request.Bonus.ToString());
                    parameters.Add("changeTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", bonusHistoryUser.BonusAction.GetDesc());
                    parameters.Add("changeRemark", bonusHistoryUser.Desc);
                    MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                    {
                        BusinessModuleId = "point",
                        BusinessNodeId = "pointchange",
                        MallId = (int)request.MallID,
                        Parameters = parameters,
                        UserId = mallCard.UID
                    };
                    //推送消息
                    MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                }

                if (request.BonusVerifyStatus == BonusVerifyStatus.Verified)
                {

                }
                #region 积分处理结果事件发布订阅
                //积分处理结果事件发布订阅
                ClientUser.MQ.Model.MQBonusHandleResult mqBonusHandleResult = new ClientUser.MQ.Model.MQBonusHandleResult()
                {
                    BonusHistoryUserID = bonusHistoryUser.ID,
                    MallID = mallCard.MallID,
                    UserID = mallCard.UID,
                    MallCardID = mallCard.ID,
                    CardNo = mallCard.CardNo,
                    Mobile = mallCard.Mobile,
                    BonusAction = bonusHistoryUser.BonusAction,
                    TradeID = bonusHistoryUser.RefID,
                    BonusVerifyStatus = request.BonusVerifyStatus,
                    BonusVerifyTime = request.BonusVerifyTime,
                    Bonus = request.Bonus,
                    DesiredBonus = bonusHistoryUser.DesiredBonus,
                    BonusTime = bonusHistoryUser.BonusTime,
                    Desc = request.Desc,
                    CreateTime = curTime
                };

                if (consBonusHistory != null)
                {
                    mqBonusHandleResult.ShopID = consBonusHistory.ShopID;
                    mqBonusHandleResult.ShopName = consBonusHistory.ShopName;
                    mqBonusHandleResult.ShopCode = consBonusHistory.ShopCode;
                    mqBonusHandleResult.Amount = consBonusHistory.Amount;
                    mqBonusHandleResult.TradeNo = consBonusHistory.TradeNo;
                    mqBonusHandleResult.TradeSerialNo = consBonusHistory.TradeSerialNo;
                    mqBonusHandleResult.TradeTime = consBonusHistory.TradeTime;
                }

                try
                {
                    BonusHandlerPub.Pub(mqBonusHandleResult);
                    //MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusHandleResult), "usertopic.bonushandleresult." + mall.ID, "usertopic");
                }
                catch (Exception)
                {
                }
                #endregion

            }
            catch (Exception ex)
            {
            }
            #region 触发会员同步
            await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = request.MallID, UserID = mallCard.UID });
            #endregion
            return res;
        }

        /// <summary>
        /// 本地crm用户黑白名单变更事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UserRiskMQ(UserRiskMQRequest request)
        {
            ResponseModel res = new ResponseModel();

            res.Code = 1;
            res.Message = "暂无实现";
            return res;

        }

        /// <summary>
        /// 本地crm修改线上用户手机接口【需要依赖mp手机号修改结果修改线下手机号】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeOnlineUserMobile(ChangeOnlineUserMobileRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.OldMobile)
                || string.IsNullOrEmpty(request.RefID)
                || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var user = await userContext.GetUserByMobile(request.MallID, request.OldMobile);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = "用户不存在";
                return res;
            }

            var userhas = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            if (userhas != null)
            {
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }

            DateTime curTime = DateTime.Now;
            #region 更改mallcoo系统手机号
            //更改mallcoo系统手机号
            await userRepo.UpdateOneAsync(t => t.ID == user.ID, UserRepo.Update.Set("Mobile", request.Mobile).Set(t => t.UpdateTime, curTime));
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectconfig != null)
            {
                var mallcard1 = await mallCardRepo.GetAsync(t => t.UID == user.ID && t.ProjectType == projectconfig.ID && t.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                if (mallcard1 == null)
                {
                    //不存在会员时，查询是否有失败的异步开卡并修改手机号
                    await addMemberRepo.UpdateManyAsync(t => projectconfig.IDList.Contains(t.MallID) && t.UID == user.ID && t.SyncState == SyncState.Fail, AddMemberRepo.Update.Set(t => t.Mobile, request.Mobile).Set(t => t.UpdateTime, curTime));
                }
                else
                {
                    //更改会员卡上的手机号，需要修改这个用户下所以不等于删除状态的会员
                    await mallCardRepo.UpdateManyAsync(t => t.UID == user.ID && t.ProjectType == projectconfig.ID && t.Status != Status.Deleted, MallCardRepo.Update.Set("Mobile", request.Mobile).Set(t => t.UpdateTime, curTime));
                }

                //token过期
                await Service.UserAuthService.LoginOut(user.Token);

                #region 删除UserSNS关联关系
                await UserBusniess.UnBindUserSNSInfo(projectconfig, request.MallID, user.ID, "", 0, true);
                #endregion
            }
            #endregion

            //通知消息中心变更
            try
            {
                MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                {
                    //MallID = request.UserPostCModel.MallID,
                    UserId = user.ID
                };
                Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
            }
            catch { }
            //记录变更日志
            await changeMobileHistoryRepo.InsertAsync(new ChangeMobileHistory()
            {
                MallID = request.MallID,
                UserID = user.ID,
                NewMobile = request.Mobile,
                OldMobile = user.Mobile,
                Updator = string.IsNullOrEmpty(request.Updator) ? user.NickName : request.Updator,
                UpdatorID = request.UpdatorID,
                Remark = request.Remark
            });

            #region 用户手机号变更事件发布订阅
            //用户手机号变更事件埋点
            try
            {
                ClientUser.MQ.Model.MQUserMobileChange mqMobileChange = new ClientUser.MQ.Model.MQUserMobileChange()
                {
                    MallID = mall.ID,
                    GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                    UserID = user.ID,
                    ProjectType = user.ProjectType,
                    OldMobile = user.Mobile,
                    NewMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    Updator = string.IsNullOrEmpty(request.Updator) ? user.NickName : request.Updator,
                    UpdatorID = request.UpdatorID,
                    Remark = request.Remark
                };
                UserMobileChangePub.Pub(mqMobileChange);
                //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMobileChange), "usertopic.usermobilechange." + request.MallID, "usertopic");
            }
            catch (Exception ex)
            {

            }
            #endregion

            return res;
        }

        /// <summary>
        /// 会员卡等级保级成功提醒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MallCardGradeRetain(MallCardGradeRetainRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.RefID)
                || string.IsNullOrEmpty(request.CurCardCode)
                || string.IsNullOrEmpty(request.TargetCardCode)
                || request.ExecutionTime == DateTime.MinValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, refID: request.RefID);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            //当前会员卡样
            var curMemecc = memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.CurCardCode && t.Status == Mall.Enum.Status.Normal).Result;
            if (curMemecc == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            //目标会员卡样
            var targetMemecc = memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.TargetCardCode && t.Status == Mall.Enum.Status.Normal).Result;
            if (targetMemecc == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            #region 会员保级成功事件发布订阅
            //会员保级成功事件发布订阅
            ClientUser.MQ.Model.MQGradeRetain mqGradeRetain = new ClientUser.MQ.Model.MQGradeRetain()
            {
                MallID = mallCard.MallID,
                UserID = mallCard.UID,
                RefID = request.RefID,
                CurCardID = curMemecc.ID,
                CurCardTitle = curMemecc.Title,
                TargetCardID = targetMemecc.ID,
                TargetCardTitle = curMemecc.Title,
                ExecutionTime = request.ExecutionTime,
                Remark = request.Remark,
            };

            try
            {
                GradeRetainPub.Pub(mqGradeRetain);
            }
            catch (Exception)
            {
            }
            #endregion

            //不发送消息直接return
            if (!request.IsMessageSwitch)
            {
                return res;
            }

            #region 消息中心推送1.0
            try
            {
                //推送消息
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curCard", curMemecc.Title);
                parameters.Add("targetCard", targetMemecc.Title);
                parameters.Add("executionTime", string.Format("{0:F}", request.ExecutionTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("remark", request.Remark);
                MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                {
                    BusinessId = mallCard.ID.ToString(),
                    BusinessModuleId = "member",
                    BusinessNodeId = "MemberProtection",
                    MallId = (int)mallCard.MallID,
                    Parameters = parameters,
                    UserId = mallCard.UID,
                };
                if (request.SendTime.HasValue && request.SendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(request.SendTime.Value, templateMessage);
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
                parameters.Add("executionTime", string.Format("{0:F}", request.ExecutionTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                parameters.Add("remark", request.Remark);
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "MemberProtection",
                    MallId = mallCard.MallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                };
                //消息发送时间处理
                if (request.SendTime.HasValue && request.SendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = request.SendTime.Value };
                }
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion
            return res;
        }
    }
}
