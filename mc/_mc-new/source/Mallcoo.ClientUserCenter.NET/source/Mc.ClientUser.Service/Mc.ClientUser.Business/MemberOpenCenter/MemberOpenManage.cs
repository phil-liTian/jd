using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.Task;
using Mc.Mall.Enum;
using Mc.ClientUser.ThirdPartAgent.Business;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.MQ.Model;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;
using Mc.MVip.Contract.Service;

namespace Mc.ClientUser.Business.MemberOpenCenter
{
    public static class MemberOpenManage
    {
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        private static AddMemberLogRepo addMemberLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberLogRepo>();
            }
        }
        private static PreUserBonusRepo preUserBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PreUserBonusRepo>();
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

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }

        }

        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private static MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private static ReceiptVerifyTaskRepo receiptVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyTaskRepo>();
            }
        }
        private static ReceiptVerifyRuleConfigRepo receiptVerifyRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRuleConfigRepo>();
            }
        }
        private static ReceiptVerifyRecordRepo receiptVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRecordRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }

        private static RVMallQuickReplyRepo rvMallQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallQuickReplyRepo>();
            }
        }
        private static RVBaseQuickReplyRepo rvBaseQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVBaseQuickReplyRepo>();
            }
        }
        private static RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private static RVShopRuleConfigRepo rvShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }
        private static RVApproveActionLogRepo rvApproveActionLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVApproveActionLogRepo>();
            }
        }
        private static ThirdPartMemberBindTaskRepo thirdPartMemberBindTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartMemberBindTaskRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static OCRTemplateBusiness _OCRTemplateBusiness = RepositoryContainer.Resolve<OCRTemplateBusiness>();
        #region 队列

        //private static IRabbitClient _mqclient;
        //public static IRabbitClient mqclient
        //{
        //    get
        //    {
        //        if (_mqclient == null)
        //        {
        //            var config = new ClientConfiguration
        //            {
        //                Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
        //                Name = "rabbit",
        //                SerializerType = SerializerType.NewtonsoftJson
        //            };
        //            _mqclient = ClientFactory.Create(config);
        //        }
        //        return _mqclient;
        //    }
        //}



        #endregion

        public static System.Collections.Concurrent.ConcurrentDictionary<int, Task> TaskPoll = new System.Collections.Concurrent.ConcurrentDictionary<int, Task>();
        private static int SyncTimes = 3;
        public static int Max = 50;
        static MemberOpenManage()
        {
        }

        public static bool IsTaskMax()
        {
            if (TaskPoll.Count() < Max)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static bool StartOne<T>(T item, Func<T, Task> business)
        {
            if (TaskPoll.Count() < Max)
            {
                var task = CreateTask(item, business);
                TaskPoll.TryAdd(task.Id, task);
                //Loger.GetInstance.LogInfo(string.Format("并行任务数量{0}", TaskPoll.Count()));
                task.Start();
                return true;
            }
            return false;
        }
        private static Task CreateTask<T>(T item, Func<T, Task> business)
        {
            var task = new Task(async () =>
            {
                try
                {
                    await business(item);
                }
                catch (Exception ex)
                {

                }
            });
            task.ContinueWith(t =>
            {
                Task taskvalue = null;
                if (!TaskPoll.TryRemove(t.Id, out taskvalue))
                {
                    taskvalue.Dispose();
                    taskvalue = null;
                    GC.Collect();
                    Loger.GetInstance.LogInfo(string.Format("移除任务失败{0}", t.Id));
                }
            });
            return task;
        }
        /// <summary>
        /// 开卡
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static async Task CreatMallCardBusiness(AddMember item)
        {
            #region
            //开卡
            //日志
            var addmemberlog = new AddMemberLog()
            {
                addMemberID = item.ID,
                MallID = item.MallID
            };
            string message = "";
            ResponseModel<MallCard> res = new ResponseModel<MallCard>();
            try
            {
                //激活集团会员
                var userContext = await ThirdPartContext.GetUserHelper(item.MallID);
                var activemalclard = await userContext.ActiveMallCard(item.MallID, item.UID, "", "", "");
                if (activemalclard != null)
                {
                    res.Data = activemalclard;
                }
                else
                {
                    //判断是否已经开卡或者已经处于开卡中状态
                    string key = string.Format("{0}{1}", item.MallID, item.Mobile);
                    var isExist = await UniqueIndexCache.Instance.ExistByTens(3, key);
                    if (isExist)
                    {
                        System.Threading.Thread.Sleep(500); //延时0.5s
                        //存在锁再次查询会员
                        activemalclard = await userContext.ActiveMallCard(item.MallID, item.UID, "", "", "");

                        //未查询到数据返回开卡中
                        if (activemalclard == null)
                        {
                            res.Code = 1001;
                            res.Message = "正在为您开卡请稍后";
                        }
                        else 
                        {
                            res.Data = activemalclard;
                        }
                    }

                    //开卡作业
                    if (res.Code == 1 && activemalclard == null)
                    {
                        res = await MallCardBusiness.CreateOrUpdateMallCard(item, item.Mobile, item.Pwd);
                    }

                    //解锁
                    if (!isExist)
                    {
                        await UniqueIndexCache.Instance.RemoveByTens(3, key);
                    }

                    ////查询之前是否有开卡成功记录
                    //var addMemberSuccess = await addMemberRepo.GetAsync(t => t.Mobile == item.Mobile && t.MallID == item.MallID && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Success, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    //if (addMemberSuccess == null)
                    //{
                    //    res = await MallCardBusiness.CreateOrUpdateMallCard(item, item.Mobile, item.Pwd);
                    //}
                    //else
                    //{
                    //    //判断是否已经开卡或者已经处于开卡中状态
                    //    string key = string.Format("{0}{1}", item.MallID, item.Mobile);
                    //    var isExist = await UniqueIndexCache.Instance.ExistByTens(3, key);
                    //    if (!isExist)
                    //    {
                    //        res = await MallCardBusiness.CreateOrUpdateMallCard(item, item.Mobile, item.Pwd);
                    //    }
                    //    else
                    //    {
                    //        res.Code = 1001;
                    //        res.Message = "正在为您开卡请稍后";
                    //    }
                    //}
                }
                if (res.Code == 1)
                {
                    item.SyncState = SyncState.Success;
                    item.MallCardID = res.Data.ID;
                    //mallcoo集团crm + 云集团crm3.0 开卡触发走发布订阅触发， 本地化CRM走open接口回调
                    if (await userContext.CRMType(item.MallID) != 3 && await userContext.CRMType(item.MallID) != 4 && await userContext.CRMType(item.MallID) != 5 && await userContext.CRMType(item.MallID) != 6)
                    {
                        //开卡事件埋点
                        if (activemalclard == null)
                        {
                            try
                            {
                                MQMallCard mqMallCard = ModelConverter.ConvertObject<MallCard, MQMallCard>(res.Data);
                                OpenCardPub.Pub(mqMallCard);
                                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(res.Data), "user.mallcard", "user");
                            }
                            catch (Exception ex)
                            {

                            }
                        }

                        if (activemalclard == null)
                        {
                            //新用户积分奖励
                            var super = await BonusTacticCenter.BonusTacticFactary.HandlerFactory(res.Data.MallID, BonusAction.NewUser);
                            BonusTacticContext context = new BonusTacticContext(super);
                            var result = await context.BonusTactic(res.Data.MallID, 0, res.Data.UID, BonusAction.NewUser, res.Data.UID.ToString(), 0, 0, "", null, BonusAction.NewUser.GetDesc());
                            //赠送大礼包
                            //await UserGiftPackageBusiness.GiveGiftPackage(res.Data.MallID, res.Data.UID, Mall.Enum.GiftPackageType.Register);
                            //完善资料奖励
                            var userinfo = await userInfoRepo.GetAsync(t => t.UID == res.Data.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                            if (userinfo != null)
                            {
                                await UserBusniess.PerfectUserInfoBonus(res.Data.MallID, userinfo, isOpenCard: true);
                            }
                        }
                        //计算积分并更新积分引导开卡状态
                        await MallCardBusiness.UpdatePreUserBonus(res.Data.MallID, res.Data.UID);
                        //更新支付宝付费会员信息（CardNo）
                        await aliPayVipMemberRepo.FindOneAndUpdateAsync(t => t.MallID == res.Data.MallID && t.UserID == res.Data.UID, AliPayVipMemberRepo.Update.Set(t => t.CardNo, res.Data.CardNo).Set(t => t.UpdateTime, DateTime.Now));
                        //更新第三方平台会员卡
                        //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { UserID = item.UID, Act = 2, MallID = item.MallID, AuthToken = item.Access_Token });
                        //await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { UserID = item.UID, Act = 2, MallID = item.MallID, AuthToken = item.Access_Token });

                    }
                    if (activemalclard == null)
                    {
                        //赠送大礼包
                        await UserGiftPackageBusiness.GiveGiftPackage(res.Data.MallID, res.Data.UID, Mall.Enum.GiftPackageType.Register);
                    }
                    await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { UserID = item.UID, Act = 2, MallID = item.MallID, AuthToken = item.Access_Token });

                }
                if (res.Code != 1)
                {
                    addmemberlog.Message = string.Format("code:{0},message:{1}", res.Code, res.Message);// res.Message;
                    item.SyncErrCode = res.Code;
                    
                    try
                    {
                        Loger.GetInstance.LogBiz(item.MallID, item.UID, "注册开卡", $"异步开卡失败：{addmemberlog.Message}", item.Mobile);
                    }
                    catch { }
                }
                message = addmemberlog.Message;
            }
            catch (Exception ex)
            {
                addmemberlog.Message = ex.Message + ex.StackTrace;
                if (ex.InnerException != null)
                {
                    addmemberlog.Message = ex.InnerException.Message + ex.InnerException.StackTrace;
                }
                
                try
                {
                    Loger.GetInstance.LogBiz(item.MallID, item.UID, "注册开卡", $"异步开卡异常：{addmemberlog.Message}", item.Mobile);
                }
                catch { }
            }

            item.SyncTimes++;
            item.SyncMessage = message;
            item.UpdateTime = DateTime.Now;
            addmemberlog.SyncTimes = item.SyncTimes;

            if (item.SyncState != SyncState.Success)
            {
                if (item.SyncTimes >= SyncTimes)
                {
                    item.SyncState = SyncState.Fail;
                }
                //[R2024061916588]当前异步开卡任务仅对接口返回状态为超时的默认3次重试，返回状态为失败的不再默认重试，仅超时的支持重试
                if (res.Code != CodeEnum.TimeOut.GetValue())
                {
                    item.SyncState = SyncState.Fail;
                } 
            }
            addmemberlog.SyncState = item.SyncState;
            await addMemberRepo.UpdateOneAsync(t => t.ID == item.ID, item);
            await addMemberLogRepo.InsertAsync(addmemberlog);

            #endregion
        }
        /// <summary>
        /// 同步会员资料
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static async Task UpdateMallCardBusiness(MallCardUpdateTask item)
        {
            try
            {
                var mallcard = await mallCardRepo.GetAsync(t => t.MallID == item.MallID && t.UID == item.UserID && t.IsBindUser == true && t.Status == Status.Normal);
                if (mallcard != null)
                {
                    var mcdmodel = await UserInfoMapBusinese.SyncMallCard(mallcard.MallID, mallcard);
                    if (mcdmodel.DStatus == 1)
                    {
                        item.SyncState = SyncState.Success;
                    }
                    item.SyncMessage = mcdmodel.Message;
                    await mallCardUpdateTaskRepo.DeleteOneAsync(t => t.ID == item.ID);
                    return;
                }
                else
                {
                    await mallCardUpdateTaskRepo.DeleteOneAsync(t => t.ID == item.ID);
                }
            }
            catch (Exception ex)
            {
                item.SyncMessage = ex.Message + ex.StackTrace;
            }

            item.SyncTimes++;
            item.UpdateTime = DateTime.Now;

            if (item.SyncState != SyncState.Success)
            {
                if (item.SyncTimes >= SyncTimes)
                {
                    item.SyncState = SyncState.Fail;
                }
            }
            await mallCardUpdateTaskRepo.UpdateOneAsync(t => t.ID == item.ID, item);
        }

        /// <summary>
        /// 众包单审核
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static async Task ReceiptVerifyBusiness(ReceiptVerifyTask item)
        {
            try
            {
                #region 基础验证(拍照积分单相关)
                //获取拍照积分单
                var posticketbonus = await posTicketBonusRepo.GetAsync(t => t.DelStatus == Status.Normal && t.ID == item.RefID);
                if (posticketbonus == null)
                {
                    item.SyncState = SyncState.Fail;
                    item.SyncMessage = "未找到对应的拍照积分记录";
                    await SetReceiptVerifyTaskStatus(item);
                    return;
                }

                //拍照积分已经是最终处理状态(通过||驳回状态)直接返回成功结束任务
                if (posticketbonus.Status == PosTicketBonusStatus.Approved || posticketbonus.Status == PosTicketBonusStatus.Reject)
                {
                    item.SyncState = SyncState.Success;
                    await SetReceiptVerifyTaskStatus(item);
                    return;
                }

                //查询小票提交用户资料
                IUser userAgent = await ThirdPartContext.GetUserHelper(posticketbonus.MallID);
                var card = await userAgent.GetMallCard(mallID: posticketbonus.MallID, userID: posticketbonus.UID);
                if (card != null)
                {
                    posticketbonus.UID = card.UID;
                    posticketbonus.CardNo = card.CardNo;
                    posticketbonus.Mobile = card.Mobile;
                }
                posticketbonus.BonusAction = BonusAction.Cost;
                posticketbonus.IsReVerify = false;

                List<ReceiptVerifyStatus> rvsList = new List<ReceiptVerifyStatus>() { ReceiptVerifyStatus.Approved, ReceiptVerifyStatus.Reject, ReceiptVerifyStatus.AssignMallApprove };
                //var rvrlist = await receiptVerifyRecordRepo.GetListAsync(t => t.MallID == item.MallID && t.TaskNO == item.TaskNO && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject||t.ReceiptVerifyStatus==ReceiptVerifyStatus.AssignMallApprove), readPreference: ReadPreference.PrimaryPreferred);
                var rvrlist = await receiptVerifyRecordRepo.GetListAsync(t => t.MallID == item.MallID && t.TaskNO == item.TaskNO && rvsList.Contains(t.ReceiptVerifyStatus), readPreference: ReadPreference.PrimaryPreferred);
                if (rvrlist == null || rvrlist.Count == 0)
                {
                    item.SyncState = SyncState.Fail;
                    item.SyncMessage = "未找到对应的拍照积分审核单记录";
                    await SetReceiptVerifyTaskStatus(item);
                    return;
                }
                #endregion

                #region 拍照积分审核单预处理
                //获取商场配置
                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == posticketbonus.MallID);
                //默认有效期7天
                int day = 7;
                if (mallconfig != null)
                {
                    day = mallconfig.ConsumeDay;
                }
                //new 审核单集合预处理
                var newRvrList = rvrlist;
                foreach (var newRvr in newRvrList)
                {
                    //只对审核通过类型的审核单做预处理
                    if (newRvr.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved)
                    {
                        //超过消费积分有效期改为驳回类型
                        if (newRvr.TradeTime.HasValue && newRvr.TradeTime.Value.AddDays(day) < posticketbonus.CreateTime)
                        {
                            newRvr.ReceiptVerifyStatus = ReceiptVerifyStatus.Reject;
                            newRvr.RVReplyMaxType = Enum.RVReplyMaxType.BusinessRule;
                            newRvr.RejectReason = "该笔小票已超过积分有效期";
                            newRvr.RVReplyReason = "已过消费积分有效期";

                            var rvMallQuickReply = await GetRVMallQuickReply(posticketbonus.MallID, newRvr.RVReplyReason);

                            if (rvMallQuickReply != null)
                            {
                                newRvr.RVReplyMaxType = rvMallQuickReply.ReplyMaxType;
                                newRvr.RejectReason = rvMallQuickReply.ReplyContent;
                                newRvr.RVReplyReason = rvMallQuickReply.ReplyType;
                            }

                            //修改最终状态
                            await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == newRvr.ID,
                                ReceiptVerifyRecordRepo.Update.Set(t => t.FinalReceiptVerifyStatus, newRvr.ReceiptVerifyStatus)
                                .Set(t => t.FinalRVReplyMaxType, newRvr.RVReplyMaxType)
                                .Set(t => t.FinalRejectReason, newRvr.RejectReason)
                                .Set(t => t.FinalRVReplyReason, newRvr.RVReplyReason)
                                .Set(t => t.UpdateTime, DateTime.Now)
                                .Set(t => t.Updator, "系统"));

                            continue;
                        }

                        //商户规则配置这个商户积分类型为"指派商场积分"改为"指派商场审核"类型
                        var shopRuleConfig = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == posticketbonus.MallID && t.ShopID == newRvr.ShopID.Value && t.IsEnable && t.Status == Status.Normal);
                        if (shopRuleConfig != null)
                        {
                            if (shopRuleConfig.ShopBonusType == ShopBonusType.AssignMallBonus)
                            {
                                newRvr.ReceiptVerifyStatus = ReceiptVerifyStatus.AssignMallApprove;

                                //修改最终状态
                                await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == newRvr.ID,
                                    ReceiptVerifyRecordRepo.Update.Set(t => t.FinalReceiptVerifyStatus, newRvr.ReceiptVerifyStatus)
                                    .Set(t => t.UpdateTime, DateTime.Now)
                                    .Set(t => t.Updator, "系统"));

                                continue;
                            }
                        }
                        //商场规则配置消费金额超过"金额限制-指派商场" 改为"指派商场审核"类型
                        var mallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == posticketbonus.MallID && t.IsEnable && t.Status == Status.Normal);
                        if (mallRuleConfig != null)
                        {
                            //金额限制-指派商场条件大于零&&审核的金额大于指派商场条件
                            if (mallRuleConfig.AssignShopLimitAmonut > 0 && newRvr.Amount > mallRuleConfig.AssignShopLimitAmonut)
                            {
                                newRvr.ReceiptVerifyStatus = ReceiptVerifyStatus.AssignMallApprove;

                                //修改最终状态
                                await receiptVerifyRecordRepo.FindOneAndUpdateAsync(t => t.ID == newRvr.ID,
                                    ReceiptVerifyRecordRepo.Update.Set(t => t.FinalReceiptVerifyStatus, newRvr.ReceiptVerifyStatus)
                                    .Set(t => t.UpdateTime, DateTime.Now)
                                    .Set(t => t.Updator, "系统"));

                                continue;
                            }
                        }
                    }
                }
                #endregion

                #region 拍照积分审核单验证
                //检查多人审核单(全部相同则通过)
                bool ispass = true;
                ReceiptVerifyStatus rvs = ReceiptVerifyStatus.Approved;
                DateTime? tradetime = null;
                double amount = 0;
                long? shopID = null;
                string deviceID = "";
                string SerialNo = "";
                string shopName = "";
                string reason = "";
                Enum.RVReplyMaxType rvReplyMaxType = 0;
                string rvReplyReason = "";

                ///异常审核单(跳过单据)
                var errorRvr = newRvrList.Where(t => t.ReceiptVerifyType == ReceiptVerifyType.ErrorVerify).OrderByDescending(t => t.ApprovedEndTime).FirstOrDefault();
                ///重新审核单
                var againRvr = newRvrList.Where(t => t.ReceiptVerifyType == ReceiptVerifyType.AgainVerify).OrderByDescending(t => t.ApprovedEndTime).FirstOrDefault();
                ///复审单
                var rvr = newRvrList.Where(t => t.ReceiptVerifyType == ReceiptVerifyType.ReVerify).FirstOrDefault();
                if (againRvr != null)
                {
                    tradetime = againRvr.TradeTime;
                    amount = againRvr.Amount;
                    shopID = againRvr.ShopID;
                    deviceID = againRvr.DeviceID;
                    SerialNo = againRvr.SerialNo;
                    shopName = againRvr.ShopName;
                    rvs = againRvr.ReceiptVerifyStatus;
                    reason = againRvr.RejectReason;
                    rvReplyMaxType = againRvr.RVReplyMaxType;
                    rvReplyReason = againRvr.RVReplyReason;
                }
                else if (errorRvr != null)
                {
                    tradetime = errorRvr.TradeTime;
                    amount = errorRvr.Amount;
                    shopID = errorRvr.ShopID;
                    deviceID = errorRvr.DeviceID;
                    SerialNo = errorRvr.SerialNo;
                    shopName = errorRvr.ShopName;
                    rvs = errorRvr.ReceiptVerifyStatus;
                    reason = errorRvr.RejectReason;
                    rvReplyMaxType = errorRvr.RVReplyMaxType;
                    rvReplyReason = errorRvr.RVReplyReason;
                }
                else if (rvr != null)
                {
                    tradetime = rvr.TradeTime;
                    amount = rvr.Amount;
                    shopID = rvr.ShopID;
                    deviceID = rvr.DeviceID;
                    SerialNo = rvr.SerialNo;
                    shopName = rvr.ShopName;
                    rvs = rvr.ReceiptVerifyStatus;
                    reason = rvr.RejectReason;
                    rvReplyMaxType = rvr.RVReplyMaxType;
                    rvReplyReason = rvr.RVReplyReason;
                }
                else
                {
                    for (int i = 0; i < newRvrList.Count; i++)
                    {
                        var newRvr = newRvrList[i];
                        if (i == 0)
                        {
                            rvs = newRvr.ReceiptVerifyStatus;
                            //审核通过类型赋值
                            if (newRvr.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved)
                            {
                                tradetime = newRvr.TradeTime;
                                amount = newRvr.Amount;
                                shopID = newRvr.ShopID;
                                deviceID = newRvr.DeviceID;
                                SerialNo = newRvr.SerialNo;
                                shopName = newRvr.ShopName;
                            }
                            //驳回赋值
                            if (newRvr.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject)
                            {
                                reason = newRvr.RejectReason;
                                rvReplyMaxType = newRvr.RVReplyMaxType;
                                rvReplyReason = newRvr.RVReplyReason;
                            }
                        }
                        else
                        {
                            //审核类型不相同
                            if (rvs != newRvr.ReceiptVerifyStatus)
                            {
                                ispass = false;
                            }
                            //审核类型相同，为驳回类型时验证
                            else if (rvs == newRvr.ReceiptVerifyStatus && newRvr.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject)
                            {
                                if (!string.Equals(reason, newRvr.RejectReason))
                                {
                                    ispass = false;
                                }
                            }
                            //审核类型相同，为指派商场审核类型时验证
                            else if (rvs == newRvr.ReceiptVerifyStatus && newRvr.ReceiptVerifyStatus == ReceiptVerifyStatus.AssignMallApprove)
                            {

                            }
                            //消费信息字段验证
                            else if (tradetime != newRvr.TradeTime
                                || amount != newRvr.Amount
                                || shopID != newRvr.ShopID
                                || deviceID != newRvr.DeviceID
                                || SerialNo != newRvr.SerialNo
                                || shopName != newRvr.ShopName)
                            {
                                ispass = false;
                            }
                        }
                    }
                }

                //不通过设置拍照积分单为复审
                if (!ispass)
                {
                    posticketbonus.IsReVerify = true;
                    var posUpdate = PosTicketBonusRepo.Update.Set(t => t.IsReVerify, posticketbonus.IsReVerify);
                    var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == posticketbonus.ID && (x.Status == PosTicketBonusStatus.WaitApprove || x.Status == PosTicketBonusStatus.Fail), PosTicketBonusRepo.Update.Set("IsReVerify", posticketbonus.IsReVerify).Set(t => t.UpdateTime, DateTime.Now));
                    item.SyncState = SyncState.Fail;
                    await SetReceiptVerifyTaskStatus(item);
                    return;
                }
                #endregion

                #region 拍照积分单最终处理(驳回，指派商场审核，进行消费积分)
                //更改posticketbonus
                //消费积分
                posticketbonus.TradeTime = tradetime;
                posticketbonus.Amount = amount;
                posticketbonus.ShopID = shopID;
                posticketbonus.ShopName = shopName;
                posticketbonus.DeviceID = deviceID;
                posticketbonus.SerialNo = SerialNo;
                posticketbonus.ApprovedTime = DateTime.Now;
                posticketbonus.Approver = "Mallcoo";
                posticketbonus.VerifyTime = DateTime.Now;
                posticketbonus.UpdateTime = DateTime.Now;

                if (rvs == ReceiptVerifyStatus.Reject)
                {
                    posticketbonus.Status = PosTicketBonusStatus.Reject;
                    posticketbonus.Reason = reason;
                    posticketbonus.RVReplyMaxType = rvReplyMaxType;
                    posticketbonus.RVReplyReason = rvReplyReason;

                    #region 消息中心推送1.0
                    try
                    {
                        //发消息
                        //消息推送参数
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("auditFailReason", posticketbonus.Reason);
                        parameters.Add("applyTime", posticketbonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                        TemplateMessage templateMessage = new TemplateMessage()
                        {
                            BusinessModuleId = "point",
                            BusinessNodeId = "pointcheckfail",
                            MallId = (int)posticketbonus.MallID,
                            Parameters = parameters,
                            UserId = posticketbonus.UID
                        };
                        //推送消息
                        TemplateMessageService.Instance.SendAsync(templateMessage);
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
                        parameters.Add("auditFailReason", posticketbonus.Reason);
                        parameters.Add("applyTime", posticketbonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                        MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                        {
                            Module = "point",
                            Event = "pointcheckfail",
                            MallId = posticketbonus.MallID,
                            Parameters = parameters,
                            UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = posticketbonus.UID }
                        };
                        await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                    }
                    catch (Exception ex)
                    {
                    }
                    #endregion

                    var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == posticketbonus.ID && (x.Status == PosTicketBonusStatus.WaitApprove || x.Status == PosTicketBonusStatus.Fail), posticketbonus);

                    #region {小票识别人工审核结果回传任务}
                    await AddReceiptBackEventBusTask(posticketbonus);
                    #endregion
                    //成功
                    item.SyncState = SyncState.Success;

                }
                else if (rvs == ReceiptVerifyStatus.AssignMallApprove)
                {
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posticketbonus.ID,
                    PosTicketBonusRepo.Update.Set(t => t.IsApportion, false)
                    .Set(t => t.ErrorOrderType, PosTicketErrorOrderType.JumpOver)
                    .Set(t => t.RVApprovedActionRole, RVApprovedActionRole.AssignMallApproved)
                    .Set(t => t.UpdateTime, DateTime.Now));

                    var rvApproveActionLog = new Entity.OutSourcing.RVApprovedActionLog
                    {
                        RefID = posticketbonus.ID,
                        MallID = posticketbonus.MallID,
                        RVApprovedActionLogType = RVApprovedActionLogType.AssignMallApproved,
                        Remarks = "系统指派商场审核",
                        Creator = "系统",
                        Updator = "系统"
                    };
                    await rvApproveActionLogRepo.InsertAsync(rvApproveActionLog);

                    //成功
                    item.SyncState = SyncState.Success;
                }
                else
                {
                    //查询不到会员直接设置为失败
                    if (card == null)
                    {
                        item.SyncState = SyncState.Fail;
                        item.SyncMessage = CodeEnum.MallCardIsNull.GetDesc();
                        await posTicketBonusRepo.UpdateOneAsync(x => x.ID == posticketbonus.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Fail).Set(t => t.VerifyMsg, "积分操作失败，" + CodeEnum.MallCardIsNull.GetDesc()).Set(t => t.UpdateTime, DateTime.Now));
                        await SetReceiptVerifyTaskStatus(item);
                        return;
                    }
                    //存在正常会员情况下审核
                    var posUpdate = PosTicketBonusRepo.Update.Set(t => t.UID, posticketbonus.UID)
                                .Set(t => t.UserName, posticketbonus.UserName)
                                .Set(t => t.CardNo, posticketbonus.CardNo)
                                .Set(t => t.Mobile, posticketbonus.Mobile)
                                .Set(t => t.TradeTime, posticketbonus.TradeTime)
                                .Set(t => t.Amount, posticketbonus.Amount)
                                .Set(t => t.ShopID, posticketbonus.ShopID)
                                .Set(t => t.ShopName, posticketbonus.ShopName)
                                .Set(t => t.SerialNo, posticketbonus.SerialNo)
                                .Set(t => t.DeviceID, posticketbonus.DeviceID)
                                .Set(t => t.ApprovedTime, posticketbonus.ApprovedTime)
                                .Set(t => t.Approver, "Mallcoo")
                                .Set(t => t.VerifyTime, DateTime.Now)
                                .Set(t => t.UpdateTime, DateTime.Now);

                    //var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == posticketbonus.MallID);
                    //int day = 7;
                    //if (mallconfig != null)
                    //{
                    //    day = mallconfig.ConsumeDay;
                    //}
                    //if (posticketbonus.TradeTime.HasValue && posticketbonus.TradeTime.Value.AddDays(day) < posticketbonus.CreateTime)
                    //{
                    //    var rvMallQuickReply = await GetRVMallQuickReply(posticketbonus.MallID, "已过消费积分有效期");

                    //    Enum.RVReplyMaxType rvRMType = Enum.RVReplyMaxType.BusinessRule;
                    //    var strReason = "该笔小票已超过积分有效期";
                    //    if (rvMallQuickReply != null)
                    //    {
                    //        strReason = rvMallQuickReply.ReplyContent;
                    //        rvRMType = rvMallQuickReply.ReplyMaxType;
                    //    }
                    //    //return Json(new { success = flag, err = "提交时间超出消费时间" + day + "天，审核失败！" });
                    //    //rvs = ReceiptVerifyStatus.Reject;
                    //    //reason = "该笔小票已超过积分有效期";
                    //    posUpdate = posUpdate.Set(t => t.Status, PosTicketBonusStatus.Reject);
                    //    posUpdate = posUpdate.Set(t => t.Reason, strReason);
                    //    posUpdate = posUpdate.Set(t => t.RVReplyMaxType, rvRMType);

                    //    posticketbonus.Status = PosTicketBonusStatus.Reject;
                    //    posticketbonus.Reason = strReason;
                    //    posticketbonus.RVReplyMaxType = rvRMType;
                    //}
                    //else
                    //{
                    //调用消费积分接口
                    //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                    //{
                    //    MallID = posticketbonus.MallID,
                    //    ShopID = posticketbonus.ShopID ?? posticketbonus.ShopID.Value,
                    //    Amount = posticketbonus.Amount,
                    //    TradeSerialNo = posticketbonus.SerialNo,
                    //    TradeTime = posticketbonus.TradeTime.Value,
                    //    UserID = posticketbonus.UID,
                    //    DeviceID = posticketbonus.DeviceID,
                    //    Channel = 4,
                    //    BonusChannel = ConsBonusOrigin.PhotoBonus,
                    //    IsComplate = true,
                    //    RefID = posticketbonus.ID.ToString()
                    //};

                    Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                    {
                        MallID = posticketbonus.MallID,
                        //ShopID = posticketbonus.ShopID ?? posticketbonus.ShopID.Value,
                        ShopID = posticketbonus.ShopID ?? 0,
                        PayAmount = posticketbonus.Amount,
                        TradeSerialNo = posticketbonus.SerialNo,
                        TradeTime = posticketbonus.TradeTime.Value,
                        UserID = posticketbonus.UID,
                        DeviceID = posticketbonus.DeviceID,
                        Channel = 4,
                        BonusChannel = ConsBonusOrigin.PhotoBonus,
                        IsComplate = true,
                        RefID = posticketbonus.ID.ToString(),
                        Desc = posticketbonus.Desc,
                        PayType = posticketbonus.PayType,
                        TotalAmount = posticketbonus.OrderTotalAmount,
                        PromotionAmount = posticketbonus.PromotionTotalAmount,
                        ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(posticketbonus.ConsumePayList),
                        ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(posticketbonus.ConsumePromotionList),
                        BusinessSourceID = 204
                    };

                    if (posticketbonus.PosTicketPhotoList?.Count > 0)
                    {
                        request.ConsumePhotoList = new List<string>();
                        foreach (var posPhoto in posticketbonus.PosTicketPhotoList)
                        {
                            request.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                        }
                    }

                    Consume.Service.ContractModel.ConsumeResponse response = null;
                    try
                    {
                        //response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(request);
                        response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                    }
                    catch (Exception ex)
                    {
                        item.SyncMessage = ex.Message;
                    }
                    if ((response != null && response.Code == 1))
                    {
                        //成功
                        item.SyncState = SyncState.Success;
                    }
                    else
                    {
                        if (response != null)
                        {
                            if (response.Code == 1001 || response.Code == 3)
                            {
                                Enum.RVReplyMaxType rvRMType = Enum.RVReplyMaxType.BusinessRule;
                                var strReason = "该小票已积过分，不能重复积分";
                                var strRVReplyReason = "重复积分";
                                var rvMallQuickReply = await GetRVMallQuickReply(posticketbonus.MallID, strRVReplyReason);

                                if (rvMallQuickReply != null)
                                {
                                    strReason = rvMallQuickReply.ReplyContent;
                                    rvRMType = rvMallQuickReply.ReplyMaxType;
                                    strRVReplyReason = rvMallQuickReply.ReplyType;
                                }

                                posticketbonus.Status = PosTicketBonusStatus.Reject;
                                posticketbonus.Desc = strReason;
                                posticketbonus.Reason = strReason;
                                posticketbonus.RVReplyMaxType = rvRMType;
                                posticketbonus.RVReplyReason = strRVReplyReason;

                                //成功
                                item.SyncState = SyncState.Success;
                                //return Json(new { success = false, err = "该小票已积过分，不能重复积分" });

                                posUpdate = posUpdate.Set(t => t.Status, PosTicketBonusStatus.Reject);
                                posUpdate = posUpdate.Set(t => t.Reason, strReason);
                                posUpdate = posUpdate.Set(t => t.RVReplyMaxType, rvRMType);
                                posUpdate = posUpdate.Set(t => t.RVReplyReason, strRVReplyReason);
                            }
                            else
                            {
                                posticketbonus.Status = PosTicketBonusStatus.Fail;
                                posticketbonus.Desc = "积分操作失败，" + response.Message;
                                //return Json(new { success = false, err = "积分操作失败，" + response.Message });

                                posUpdate = posUpdate.Set(t => t.Status, PosTicketBonusStatus.Fail);
                                posUpdate = posUpdate.Set(t => t.VerifyMsg, "积分操作失败，" + response.Message);
                            }
                            //posUpdate = posUpdate.Set(t => t.Status, posticketbonus.Status);
                            //posUpdate = posUpdate.Set(t => t.Desc, posticketbonus.Desc);
                        }
                    }


                    if (posticketbonus.Status == PosTicketBonusStatus.Reject)
                    {
                        try
                        {
                            #region 消息中心推送1.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", posticketbonus.Reason);
                                parameters.Add("applyTime", posticketbonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "point",
                                    BusinessNodeId = "pointcheckfail",
                                    MallId = (int)posticketbonus.MallID,
                                    Parameters = parameters,
                                    UserId = posticketbonus.UID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAsync(templateMessage);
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
                                parameters.Add("auditFailReason", posticketbonus.Reason);
                                parameters.Add("applyTime", posticketbonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "point",
                                    Event = "pointcheckfail",
                                    MallId = posticketbonus.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = posticketbonus.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                        }
                        catch { }
                    }

                    await posTicketBonusRepo.UpdateOneAsync(x => x.ID == posticketbonus.ID, posUpdate);

                    #region {小票识别人工审核结果回传任务}
                    await AddReceiptBackEventBusTask(posticketbonus);
                    #endregion

                }
                #endregion
            }
            catch (Exception ex)
            {
                item.SyncMessage = ex.Message + ex.StackTrace;
            }

            await SetReceiptVerifyTaskStatus(item);
        }

        /// <summary>
        /// 设置小票审核任务记录最终状态
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private static async Task SetReceiptVerifyTaskStatus(ReceiptVerifyTask item)
        {
            item.SyncTimes++;
            item.UpdateTime = DateTime.Now;

            if (item.SyncState != SyncState.Success)
            {
                if (item.SyncTimes >= SyncTimes)
                {
                    item.SyncState = SyncState.Fail;
                }

                await receiptVerifyTaskRepo.UpdateOneAsync(t => t.ID == item.ID, item);
            }
            else
            {
                await receiptVerifyTaskRepo.DeleteOneAsync(t => t.ID == item.ID);
            }
        }

        /// <summary>
        /// 获取回复话术
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="replyType"></param>
        /// <returns></returns>
        private static async Task<Entity.OutSourcing.RVMallQuickReply> GetRVMallQuickReply(long mallID, string replyType)
        {
            Entity.OutSourcing.RVMallQuickReply rvMallQuickReply = null;
            if (mallID <= 0 || string.IsNullOrWhiteSpace(replyType))
            {
                return rvMallQuickReply;
            }
            var rvMallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.IsEnable == true);
            if (rvMallRuleConfig != null)
            {
                rvMallQuickReply = await rvMallQuickReplyRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ReplyType == replyType);
                if (rvMallQuickReply == null)
                {
                    var rvBaseQuickReply = await rvBaseQuickReplyRepo.GetAsync(t => t.Status == Status.Normal && t.ReplyType == replyType);
                    if (rvBaseQuickReply != null)
                    {
                        rvMallQuickReply = new Entity.OutSourcing.RVMallQuickReply();
                        rvMallQuickReply.ReplyType = rvBaseQuickReply.ReplyType;
                        rvMallQuickReply.ReplyContent = rvBaseQuickReply.ReplyContent;
                        rvMallQuickReply.ReplyMaxType = rvBaseQuickReply.ReplyMaxType;
                    }
                }
            }
            else
            {
                var rvBaseQuickReply = await rvBaseQuickReplyRepo.GetAsync(t => t.Status == Status.Normal && t.ReplyType == replyType);
                if (rvBaseQuickReply != null)
                {
                    rvMallQuickReply = new Entity.OutSourcing.RVMallQuickReply();
                    rvMallQuickReply.ReplyType = rvBaseQuickReply.ReplyType;
                    rvMallQuickReply.ReplyContent = rvBaseQuickReply.ReplyContent;
                    rvMallQuickReply.ReplyMaxType = rvBaseQuickReply.ReplyMaxType;
                }
            }

            return rvMallQuickReply;
        }
        /// <summary>
        /// 添加类型为小票识别回调的异步任务表
        /// </summary>
        /// <param name="posticketbonus"></param>
        /// <returns></returns>
        private static async Task AddReceiptBackEventBusTask(PosTicketBonus posticketbonus)
        {
            if (posticketbonus == null)
            {
                return;
            }
            #region {小票识别人工审核结果回传任务}
            try
            {
                if (!posticketbonus.IsBackInterface && !string.IsNullOrWhiteSpace(posticketbonus.ReceiptSerialNo))
                {
                    var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == posticketbonus.MallID && t.RefID == posticketbonus.ID && t.BusinessType == 5);
                    if (eventbt == null)
                    {
                        var mallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == posticketbonus.MallID);
                        if (mallRule == null || (mallRule != null && mallRule.DiscernServiceType != DiscernServiceType.SelfDevelopAI))
                        {
                            //写入异步任务 (小票识别人工审核结果回传任务)
                            await eventBusTaskRepo.InsertAsync(new Entity.Task.EventBusTask()
                            {
                                RefID = posticketbonus.ID,
                                MallID = posticketbonus.MallID,
                                BusinessType = 5,
                                BusinessChannel = 1
                            });
                        }
                        //写入自研小票识别明细任务
                        if (mallRule != null && (mallRule.DiscernServiceType == DiscernServiceType.SelfDevelopAI || mallRule.DiscernServiceType == DiscernServiceType.ThirdPartAndSelfDevelopAI))
                        {
                            await _OCRTemplateBusiness.InsertOcrDiscernResultDetail(posticketbonus.ID);
                        }
                    }
                    else if (eventbt.ProcessState == ProcessState.Fail)
                    {
                        await eventBusTaskRepo.UpdateOneAsync(t => t.ID == eventbt.ID, EventBusTaskRepo.Update.Set("ProcessState", ProcessState.NotProcess).Set("UpdateTime", DateTime.Now).Set("ErrMessage", "").Set("RunNumber", 0).Set("RunTime", DateTime.Now));
                    }
                }

            }
            catch (Exception ex)
            {

            }
            #endregion
        }

        /// <summary>
        /// 第三方会员绑定解绑
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static async Task ThirdPartMemberBindBusiness(ThirdPartMemberBindTask item)
        {
            #region
            string message = "";

            try
            {
                //旧用户解除绑定
                if (item.IsDelCard
                    && (item.DelCardState == SyncState.Fail || item.DelCardState == SyncState.Processing)
                    && item.OldUserID > 0)
                {
                    item = await ThirdPartMemberDeleteBusiness(item);

                    //新用户不等于旧用户&&当前OpenID与UserID查询到OpenID不一致，需要删除新用户卡
                    if (item.UserID > 0 && item.UserID != item.OldUserID)
                    {
                        item = await ThirdPartMemberDeleteBusiness(item, true);
                    }
                }

                //当前用户创建绑定
                if (item.IsOpenCard
                    && (item.OpenCardState == SyncState.Fail || item.OpenCardState == SyncState.Processing)
                    && item.UserID > 0)
                {
                    if (item.SNSType == SNSType.AliPay && string.IsNullOrEmpty(item.AuthToken))
                    {
                        item.OpenCardState = SyncState.Fail;
                        item.OpenCardErrorMessage = "AuthToken不能为空";
                        goto ExeEndLabel;
                    }
                    var mallCard = await mallCardRepo.GetAsync(t => t.MallID == item.MallID && t.UID == item.UserID && t.IsBindUser == true && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallCard == null)
                    {
                        //查询不到会员直接认为成功，另外走经典开卡流程
                        item.OpenCardState = SyncState.Success;
                        item.OpenCardErrorMessage = "MallCard不能为空";
                        goto ExeEndLabel;
                    }
                    //会员与第三方SNS平台关联
                    var mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == item.UserID && t.SNSType == item.SNSType && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallCardSNS != null)
                    {
                        //查询到会员关联关系直接认为成功
                        item.OpenCardState = SyncState.Success;
                        item.OpenCardErrorMessage = "MallCardSNS不为空";
                        goto ExeEndLabel;
                    }

                    //TODO 创建第三方平台会员卡
                    ResponseModel openCardRes = null;
                    if (item.SNSType == SNSType.AliPay)
                    {
                        openCardRes = await AliPayCardBusiness.AliPayCardUpdate(new AliPayCardNotifyRequest() { MallID = item.MallID, UserID = item.UserID, AuthToken = item.AuthToken, Act = 1 });
                    }
                    else if (item.SNSType == SNSType.Yunshanfu)
                    {
                        openCardRes = await YunShanFuCardBusiness.YunShanFuCardUpdate(new YunShanFuCardNotifyRequest() { MallID = item.MallID, UserID = item.UserID, AuthToken = item.AuthToken, Act = 1 });
                    }
                    else if (item.SNSType == SNSType.WeiXin)
                    {
                        openCardRes = await WxMemberCardBusiness.WxCardUpdate(new WxCardNotifyRequest() { MallID = item.MallID, UserID = item.UserID, AuthToken = item.AuthToken, Act = 1 });
                    }

                    if (openCardRes != null && openCardRes.Code == 1)
                    {
                        item.OpenCardState = SyncState.Success;
                    }
                    else
                    {
                        item.OpenCardState = SyncState.Fail;
                        item.OpenCardErrorMessage = openCardRes.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message + ex.StackTrace;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message + ex.InnerException.StackTrace;
                }
            }

        //执行结束标签
        ExeEndLabel:

            if (!item.IsOpenCard)
            {
                item.OpenCardState = SyncState.Success;
            }
            if (!item.IsDelCard)
            {
                item.DelCardState = SyncState.Success;
            }

            ///删卡状态与开卡状态成功时，标记任务状态成功
            if (item.DelCardState == SyncState.Success && item.OpenCardState == SyncState.Success)
            {
                item.SyncState = SyncState.Success;
            }

            item.SyncTimes++;
            item.SyncMessage = message;
            item.UpdateTime = DateTime.Now;

            if (item.SyncState != SyncState.Success)
            {
                if (item.SyncTimes >= SyncTimes)
                {
                    item.SyncState = SyncState.Fail;
                }

                await thirdPartMemberBindTaskRepo.UpdateOneAsync(t => t.ID == item.ID, item);
            }
            else
            {
                await thirdPartMemberBindTaskRepo.FindOneAndDeleteAsync(t => t.ID == item.ID);
            }

            #endregion
        }

        /// <summary>
        /// 第三方会员解绑
        /// </summary>
        /// <param name="item">ThirdPartMemberBindTask</param>
        /// <param name="IsDelNewUser">是否删除新用户</param>
        /// <returns></returns>
        private static async Task<ThirdPartMemberBindTask> ThirdPartMemberDeleteBusiness(ThirdPartMemberBindTask item, bool IsDelNewUser = false)
        {
            long userID = item.OldUserID;
            if (IsDelNewUser)
            {
                userID = item.UserID;
            }
            MallCardSNS mallCardSNS = null;
            if (!string.IsNullOrWhiteSpace(item.NotDelOpenID))
            {
                mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == userID && t.OpenID != item.NotDelOpenID && t.SNSType == item.SNSType && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            }
            else
            {
                mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == userID && t.SNSType == item.SNSType && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            }

            //会员与第三方SNS平台关联
            if (mallCardSNS != null)
            {
                //TODO 删除第三方平台会员
                ResponseModel delCardRes = null;
                if (item.SNSType == SNSType.AliPay)
                {
                    delCardRes = await AliPayCardBusiness.AliPayCardUpdate(new AliPayCardNotifyRequest() { MallID = item.MallID, UserID = userID, AuthToken = item.AuthToken, Act = 3, NotDelOpenID = item.NotDelOpenID });
                }
                else if (item.SNSType == SNSType.Yunshanfu)
                {
                    var openID = IsDelNewUser || string.IsNullOrWhiteSpace(item.DelOpenID) ? item.OpenID : item.DelOpenID;
                    delCardRes = await YunShanFuCardBusiness.YunShanFuCardUpdate(new YunShanFuCardNotifyRequest() { MallID = item.MallID, UserID = userID, AuthToken = item.AuthToken, Act = 3, OpenID = openID, NotDelOpenID = item.NotDelOpenID });
                }
                else if (item.SNSType == SNSType.WeiXin)
                {
                    delCardRes = await WxMemberCardBusiness.WxCardUpdate(new WxCardNotifyRequest() { MallID = item.MallID, UserID = userID, AuthToken = item.AuthToken, Act = 3, NotDelOpenID = item.NotDelOpenID });
                }

                if (delCardRes != null && delCardRes.Code == 1)
                {
                    item.DelCardState = SyncState.Success;
                    if (item.SNSType == SNSType.AliPay)
                    {
                        //支付宝商场组
                        var mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(item.MallID);
                        //删除会员与第三方SNS平台关联
                        await mallCardSNSRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
                        && t.RefID == mallCardSNS.RefID
                        && t.SNSType == item.SNSType
                        && t.Status == Status.Normal,
                            MallCardSNSRepo.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.UpdateTime, DateTime.Now));
                    }
                    else if (item.SNSType == SNSType.Yunshanfu)
                    {
                        //删除会员与第三方SNS平台关联
                        await mallCardSNSRepo.UpdateManyAsync(t => t.ID == mallCardSNS.ID
                        && t.Status == Status.Normal,
                            MallCardSNSRepo.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.UpdateTime, DateTime.Now));
                    }
                    else if (item.SNSType == SNSType.WeiXin)
                    {
                        //删除会员与第三方SNS平台关联
                        await mallCardSNSRepo.UpdateOneAsync(t => t.ID == mallCardSNS.ID
                        && t.Status == Status.Normal,
                            MallCardSNSRepo.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.UpdateTime, DateTime.Now));
                    }
                }
                else
                {
                    item.DelCardState = SyncState.Fail;
                    item.DelCardErrorMessage = delCardRes.Message;
                }
            }
            else
            {
                //查询不到会员关联关系直接认为成功
                item.DelCardState = SyncState.Success;
                item.DelCardErrorMessage = "OldMallCardSNS不存在";
            }

            return item;
        }
    }
}
