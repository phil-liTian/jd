
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.MQ;
using Mc.Mall.Enum;
using Mc.ClientUser.Business.Model;
using Mc.ClientUser.Cache;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Business.MQPublish;
using MallCoo.Framework.MongoDB;
using Mallcoo.Security;
using Mc.ClientUser.Service.Client;
using Mc.CRM3OpenApi.Common;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Bcpg;
using Microsoft.Extensions.Caching.Memory;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 会员服务
    /// </summary>
    public static class MallCardService
    {
        #region 仓储
        private static MallRepo mallRego
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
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

        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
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

        private static MemberPrivilegeStyleRepo memberPrivilegeStyleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberPrivilegeStyleRepo>();
            }
        }

        private static GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleRepo>();
            }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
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
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }
        }

        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static MemberLoginOffHistoryRepo memberLoginOffHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberLoginOffHistoryRepo>();
            }
        }
        
        private static WXOpenidAndMimiRepo wXOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }

        private static DouyinUserSNSInfoRepo douyinUserSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
            }
        }
        #endregion

        // 静态缓存实例（线程安全）
        private static readonly MemoryCache _cacheOfGradeChangeRule = new MemoryCache(new MemoryCacheOptions() {
            SizeLimit = 1000, // 最大缓存项数1000
            ExpirationScanFrequency = TimeSpan.FromMinutes(1) // 清理频率
        });

        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardGetResponse> GetMallCard(MallCardGetRequest request)
        {
            MallCardGetResponse res = new MallCardGetResponse();
            if (request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            Mc.ClientUser.Entity.MallCard mallcard = null;
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            //userContext.GetUser()
            #region {会员卡号转换}
            var mallCardNo = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.CardNO))
            {
                mallCardNo = await MallCardBusiness.GetMallCardNoByDynamicMemberNo(request.CardNO);
            }
            #endregion
            if (request.UserID != 0)
            {
                mallcard = await userContext.GetMallCard(request.MallID, request.UserID, isonlythirdCRM: request.IsOnlyThirdCRM, isrealBonus: request.ISRealBonus, isNotSyncMemberInfo: request.IsNotSyncMemberInfo);
            }
            else if (!string.IsNullOrEmpty(request.Mobile) || !string.IsNullOrEmpty(mallCardNo))
            {
                mallcard = await userContext.GetMallCard(request.MallID, cardNo: mallCardNo, mobile: request.Mobile, isonlythirdCRM: request.IsOnlyThirdCRM, isrealBonus: request.ISRealBonus, isNotSyncMemberInfo: request.IsNotSyncMemberInfo);
            }

            MemberCardConfig membercardconfig = null;
            MallCardSetting mallcardsetting = null;
            if (mallcard != null)
            {
                if (mallcard.CardTypeID.HasValue)
                {
                    membercardconfig = await userContext.GetMemberCardConfig(mallcard.CardTypeID.Value);
                }
                mallcard.Gender = mallcard.Gender.HasValue ? mallcard.Gender : Mall.Enum.GenderType.Female;

                var mallcardcmodel = ModelConverter.ConvertObject<Mc.ClientUser.Entity.MallCard, MallCardCModel>(mallcard);
                if (membercardconfig != null)
                {
                    mallcardcmodel.CardPhoto = membercardconfig.Photo;
                    mallcardcmodel.CardTitle = membercardconfig.Title;
                    mallcardcmodel.CardLevel = membercardconfig.CardLevel;
                    mallcardcmodel.CardCode = membercardconfig.Code;
                }
                //积分处理
                mallcardcmodel.Bonus = Math.Round(value: mallcardcmodel.Bonus, digits: 2, mode: MidpointRounding.AwayFromZero);


                ////获取实时积分
                //if (request.ISRealBonus)
                //{
                //    var realbonus = await userContext.GetUserRealBonus(mallcard.MallID, mallcard.UID);
                //    if (realbonus > 0)
                //    {
                //        mallcardcmodel.Bonus = realbonus;
                //    }
                //}

                if (request.IsDynamicCode)
                {
                    //获取条形码二维码
                    var codemodel = await userContext.GetCode(request.MallID, mallcard.CardNo, mallcard.Mobile, mallcard.RefID, mallcard.UID);
                    if (codemodel != null)
                    {
                        mallcardcmodel.QrCode = codemodel.QrCode;
                        mallcardcmodel.BarCode = codemodel.BarCode;
                        mallcardcmodel.RefreshTime = codemodel.RefreshTime;
                        mallcardcmodel.VerificationCode = codemodel.VerificationCode;
                    }
                }
                //mallcardcmodel.QrCode = QrCodeBusiness.GetMallCardQrCodeContent(mallcardcmodel.CardNo, mallcardcmodel.MallID);

                if (request.IsCardDegree)
                {
                    //var gradechangerule = await gradeChangeRuleRepo.GetAsync(t => t.MallID == mallcard.MallID && t.GradeType == GradeType.Upgrade && t.CurrentMemberCardConfigID == mallcard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.BonusCondition, sortType: MongoDB.Repository.SortType.Ascending);
                    //if (gradechangerule != null)
                    //{
                    //    var positionMemCard = await memberCardConfigRepo.GetAsync(t => t.ID == gradechangerule.PositionMemberCardConfigID);
                    //    mallcardcmodel.UpdateBonus = gradechangerule.BonusCondition;
                    //    mallcardcmodel.CardTitleUP = positionMemCard != null ? positionMemCard.Title : "";

                    //    var graderecrd = await gradeRecordRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallcard.UID && t.CardTypeAfterID == mallcard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
                    //    if (graderecrd != null)
                    //    {
                    //        mallcardcmodel.CardDegreedeBonus = graderecrd.Bonus;
                    //    }
                    //}

                    //mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID, includeFieldExp: t => new { t.ID, t.IsCardAutoUpgrade, t.IsCardAutoDegrade });
                    //if (mallcardsetting != null)
                    //{
                    //    mallcardcmodel.IsCardAutoUpgrade = mallcardsetting.IsCardAutoUpgrade || mallcardsetting.IsCardAutoDegrade ? true : false;
                    //}

                    var cacheKey = $"GradeChangeRuleV2_{request.MallID}";
                    // 尝试获取缓存
                    GradeChangeRuleV2CModelResponse gradeChangeRuleRes = null;
                    if (_cacheOfGradeChangeRule.TryGetValue(cacheKey, out GradeChangeRuleV2CModelResponse cachedResponse))
                    {
                        gradeChangeRuleRes = cachedResponse;
                    }
                    else
                    {
                        gradeChangeRuleRes = await userContext.GetGradeChangeRuleV2List(request.MallID, request.UserID);
                        // 创建缓存项（设置1分钟过期）
                        var cacheEntryOptions = new MemoryCacheEntryOptions()
                            .SetAbsoluteExpiration(TimeSpan.FromMinutes(1))
                            .SetPriority(CacheItemPriority.Normal)
                            .SetSize(1) // 声明该缓存项占用1个容量单位
                            .RegisterPostEvictionCallback((key, value, reason, state) =>
                            {
                                // 缓存移除时的回调（可选）
                                Console.WriteLine($"缓存已移除: {key}, 原因: {reason}");
                            });

                        _cacheOfGradeChangeRule.Set(cacheKey, gradeChangeRuleRes, cacheEntryOptions);
                    }

                    if (gradeChangeRuleRes.Code == CodeEnum.Success.GetValue())
                    {
                        var gradeChangeRules = gradeChangeRuleRes.Data.Where(t => t.GradeType == GradeType.Upgrade && t.CurrentMemberCardConfigID == mallcard.CardTypeID).ToList();
                        long positionMemberCardConfigID = 0;
                        foreach (var rule in gradeChangeRules)
                        {
                            if (rule.GradeConditionList != null && rule.GradeConditionList.Count > 0)
                            {
                                var updateBonus = rule.GradeConditionList.OrderBy(t => t.ConditionValue).First().ConditionValue;
                                if (mallcardcmodel.UpdateBonus > updateBonus)
                                {
                                    mallcardcmodel.UpdateBonus = updateBonus;
                                    positionMemberCardConfigID = rule.PositionMemberCardConfigID;
                                }
                            }
                        }
                        var positionMemCard = await memberCardConfigRepo.GetAsync(t => t.Code == positionMemberCardConfigID.ToString());
                        //mallcardcmodel.UpdateBonus = gradechangerule.BonusCondition;
                        mallcardcmodel.CardTitleUP = positionMemCard != null ? positionMemCard.Title : "";

                        var graderecrd = await gradeRecordRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.CardTypeAfterID == mallcard.CardTypeID.Value, sortExp: t => t.CreateTime, sortType: SortType.Descending);
                        if (graderecrd != null)
                        {
                            mallcardcmodel.CardDegreedeBonus = graderecrd.Bonus;
                        }
                    }

                    var mallCardSettingRes = await userContext.GetMallCardSettingAsync(request.MallID);
                    if (mallCardSettingRes.Code == CodeEnum.Success.GetValue())
                    {
                        if (mallCardSettingRes.Data != null)
                        {
                            //mallcardcmodel.IsCardAutoUpgrade = mallCardSettingRes.Data.IsCardAutoUpgrade || mallCardSettingRes.Data.IsCardAutoDegrade ? true : false;
                            mallcardcmodel.IsCardAutoUpgrade = mallCardSettingRes.Data.IsCardAutoUpgrade;
                        }
                    }
                }
                res.Data = mallcardcmodel;
            }
            else
            {
                res.Data = new MallCardCModel();

                #region 冻结会员查询
                if (request.UserID != 0)
                {
                    mallcard = await mallcardRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UserID && x.Status == Status.Freezed && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrWhiteSpace(mallCardNo))
                {
                    mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.CardNo == mallCardNo && t.Status == Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrWhiteSpace(request.Mobile))
                {
                    mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcard != null)
                {
                    res.Code = CodeEnum.MallCardIsFreezed.GetValue();
                    res.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                    return res;
                }
                #endregion

                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();

                AddMember addmember = null;
                if (request.UserID != 0)
                {
                    addmember = await addMemberRepo.GetAsync(t => (t.UID == request.UserID) && t.MallID == request.MallID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                }
                else if (!string.IsNullOrEmpty(request.Mobile))
                {
                    addmember = await addMemberRepo.GetAsync(t => (t.Mobile == request.Mobile) && t.MallID == request.MallID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                }

                if (addmember != null)
                {
                    res.Data.SyncState = addmember.SyncState;
                    res.Data.SyncMsg = addmember.SyncMessage;
                    res.Data.SyncErrCode = addmember.SyncErrCode;
                    if (!string.IsNullOrEmpty(addmember.RefID))
                    {
                        res.Data.IsBindCard = true;
                    }
                }
                else
                {
                    res.Data.SyncState = SyncState.NotExis;
                }
            }
            return res;
        }
        /// <summary>
        /// Post会员【开卡，选卡】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserLoginCModelResponse> PostMallCard(MallCardPostRequestV2 request)
        {
            UserLoginCModelResponse res = new UserLoginCModelResponse();

            if (request == null || request.MallCardPostCModel == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //熔断判断
            if (await BlowMallCache.Instance.BlowMallExists(request.MallCardPostCModel.MallID))
            {
                try
                {
                    Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, 0, "注册开卡", "该商场已被熔断",
                    request.MallCardPostCModel.Mobile, request.Header.TraceID, request);
                }
                catch { }
                res.Code = CodeEnum.BlowMallError.GetValue();
                res.Message = CodeEnum.BlowMallError.GetDesc();
                return res;
            }

            if (request.MallCardPostCModel != null && !string.IsNullOrEmpty(request.MallCardPostCModel.Pwd))
            {
                string p = Common.StrToMd5(request.MallCardPostCModel.Pwd);
                request.MallCardPostCModel.Pwd = p;
            }

            //开卡
            var addmember = ModelConverter.ConvertObject<MallCardPostCModel, AddMember>(request.MallCardPostCModel);
            // 仅管理后台新建开卡贯通操作人；改资料只动 Updator，不写 AddMember.Creator
            if (request.MallCardPostCModel.ID == 0 && request.MallCardPostCModel.DataSource == Mall.Enum.DataSource.ManagementBackstage)
            {
                addmember.CreatorID = request.MallCardPostCModel.UpdatorID;
                addmember.Creator = request.MallCardPostCModel.Updator;
            }

            //用户
            var user = ModelConverter.ConvertObject<MallCardPostCModel, Mall.Entity.User>(request.MallCardPostCModel);
            user.ID = request.MallCardPostCModel.UID;
            //user.Name = request.MallCardCModel.UserName;
            if (!string.IsNullOrEmpty(user.Mobile))
            {
                user.MobileVerStatus = Mall.Enum.MobileVerStatus.Authenticated;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallCardPostCModel.MallID);
            //开卡选卡
            if (request.MallCardPostCModel.ID == 0)
            {
                if (string.IsNullOrEmpty(request.MallCardPostCModel.Mobile))
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, 0, "注册开卡", "手机号【必填】为空",
                        request.MallCardPostCModel.Mobile, request.Header.TraceID, request);
                    }
                    catch { }
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
                var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(addmember.MallID));
                if (projectConfig == null)
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, 0, "注册开卡","商场基础配置未完成—projectConfig不存在",
                            request.MallCardPostCModel.Mobile, request.Header.TraceID, request);
                    }
                    catch { }
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—projectConfig不存在";
                    return res;
                }
                //判断是否已经开卡或者已经处于开卡中状态
                string key = string.Format("{0}{1}", request.MallCardPostCModel.MallID, addmember.Mobile);
                var isexis = await UniqueIndexCache.Instance.Exist(2, key);
                if (isexis)
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, 0, "注册开卡", "正在为您开卡请稍后",
                            request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                    }
                    catch { }
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = "正在为您开卡请稍后";
                    return res;
                }
                
                //验证用户状态是否正常
                var usercheck = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == request.MallCardPostCModel.Mobile && t.Status != Mall.Enum.Status.Deleted);
                if (usercheck != null)
                {
                    if (usercheck.Status == Mall.Enum.Status.Freezed)
                    {
                        try
                        {
                            Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, usercheck.ID, "注册开卡", "用户已被冻结",
                                request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                        }
                        catch { }
                        res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                        res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                        return res;
                    }
                    else
                    {
                        user.ID = usercheck.ID;
                    }
                }
                
                //验证是否已经开过卡
                //var mallcardOld =await userContext.GetMallCard(request.MallCardPostCModel.MallID, mobile: addmember.Mobile);
                var mallcardOld = await mallcardRepo.GetAsync(t => t.Mobile == addmember.Mobile && t.MallID == request.MallCardPostCModel.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallcardOld != null)
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, mallcardOld.UID, "注册开卡", "用户已是会员",
                            request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                    }
                    catch { }
                    res.Code = CodeEnum.UserIsMember.GetValue();
                    res.Message = CodeEnum.UserIsMember.GetDesc();
                    return res;
                }

                // var addmem = await addMemberRepo.GetAsync(t => t.Mobile == addmember.Mobile && t.MallID == request.MallCardCModel.MallID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                var addmem = await addMemberRepo.GetAsync(t => t.Mobile == addmember.Mobile && t.MallID == request.MallCardPostCModel.MallID && t.Status == Mall.Enum.Status.Normal && (t.SyncState == SyncState.Processing || t.SyncState == SyncState.Fail), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (addmem != null && addmem.SyncState == SyncState.Processing)
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, addmem.UID, "注册开卡", "开卡任务处理中",
                            request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                    }
                    catch { }
                    res.Code = CodeEnum.MallCardOpenProcessing.GetValue();
                    res.Message = CodeEnum.MallCardOpenProcessing.GetDesc();
                    return res;
                }
                //[R2024061916588] 查询当前是否有失败的异步开卡任务，如有则更新任务中的开卡资料等信息后重新提交该异步任务；如无则新增一条异步开卡任务
                if (addmem != null && addmem.SyncState == SyncState.Fail)
                {
                    #region 返回成功，会导致会员卡未开成功状态下，弹出新人大礼包
                    var hasuser_new = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == user.Mobile && t.Status != Mall.Enum.Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                    if (hasuser_new == null)
                    {
                        //如果存在失败的异步开卡任务，但是管理用户都已不存在，则直接删除该异步任务，并继续走后续开卡流程
                        addmem.Status = Status.Deleted;
                        addmem.SyncMessage = "用户ID不存在，删除异常开卡数据";
                        await addMemberRepo.FindOneAndUpdateAsync(t => t.ID == addmem.ID, addmem);
                    }
                    else
                    {
                        //更新用户资料
                        var userinfodm_new = await UserInfoBusiness.UpdateUserInfo(hasuser_new.ProjectType, request.MallCardPostCModel.MallID, hasuser_new.ID, request.UserInfo, false, false,
                            isOpenCard: true, isSendMQPerfectUserInfo: false, updatorID: request.MallCardPostCModel.UpdatorID, updator: request.MallCardPostCModel.Updator, request.ModifySource);

                        var userinfo_new = userinfodm_new.UserInfo;
                        UserInfoBusiness.MergeAddMember(addmem, userinfo_new);

                        //重新激活该失败的异步开卡任务
                        addmem.SyncState = SyncState.Processing;
                        addmem.SyncTimes = 0;
                        addmem.LockSate = 0;
                        addmem.UID = user.ID;
                        await addMemberRepo.FindOneAndUpdateAsync(t => t.ID == addmem.ID, addmem);

                        //返回成功
                        var usertoken_new = await UserBusniess.AddOrUpdateToken(hasuser_new.Token, hasuser_new.ID, hasuser_new.ProjectType);
                        res.Data = new UserLoginCModel()
                        {
                            MallID = hasuser_new.MallID,
                            Token = usertoken_new.Token,
                            UID = hasuser_new.ID,
                            ProjectType = hasuser_new.ProjectType
                        };
                        try
                        {
                            Util.Loger.GetInstance.LogBiz(hasuser_new.MallID, hasuser_new.ID, "注册开卡", "重新激活失败的异步开卡任务成功",
                                request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                        }
                        catch { }
                        return res;
                    }
                    #endregion

                    #region 返回407，会导致微信会员卡退登后，重新登录进行开卡时，首次无法直接登录

                    /*//更新用户资料
                    UserInfo userinfo_new = new UserInfo();
                    var hasuser_new = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == user.Mobile && t.Status != Mall.Enum.Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                    if (hasuser_new != null)
                    {
                        // 如果用户已经存在，则更新用户资料
                        var userinfodm_new = await UserInfoBusiness.UpdateUserInfo(hasuser_new.ProjectType, request.MallCardPostCModel.MallID, hasuser_new.ID, request.UserInfo, true, false,
                            isOpenCard: true, isSendMQPerfectUserInfo: false, updatorID: request.MallCardPostCModel.UpdatorID, updator: request.MallCardPostCModel.Updator, request.ModifySource);

                        userinfo_new = userinfodm_new.UserInfo;
                    }
                    else
                    {
                        await UserInfoBusiness.MergeUserInfo(request.MallCardPostCModel.MallID, userinfo_new, request.UserInfo);

                    }
                    UserInfoBusiness.MergeAddMember(addmember, userinfo_new);

                    //重新激活该失败的异步开卡任务
                    addmem.SyncState = SyncState.Processing;
                    addmem.SyncTimes = 0;
                    addmem.LockSate = 0;
                    await addMemberRepo.FindOneAndUpdateAsync(t => t.ID == addmem.ID, addmem);

                    //返回407，当前状态禁止登录
                    res.Code = CodeEnum.MallCardOpenProcessing.GetValue();
                    res.Message = CodeEnum.MallCardOpenProcessing.GetDesc();
                    return res;*/

                    #endregion

                }

                //CRM1.0与第三方CRM存在冻结会员时不允许开卡
                // var crmTypeList = new List<int> { 1, 2 };
                // if (crmTypeList.Contains(await userContext.CRMType(request.MallCardPostCModel.MallID)))
                // {
                // 20241101 所有CRM平台均增加卡冻结判断
                var mallCardByFreezed = await mallcardRepo.GetAsync(t => t.Mobile == addmember.Mobile && t.MallID == request.MallCardPostCModel.MallID && t.Status == Mall.Enum.Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCardByFreezed != null)
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, mallCardByFreezed.UID, "注册开卡", "会员卡已被冻结",
                            request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                    }
                    catch { }
                    res.Code = CodeEnum.MallCardIsFreezed.GetValue();
                    res.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                    return res;
                }
                // }

                //手机号获取修改手机号业务任务-存在不允许注册
                var changeMobileBusTask = await userContext.GetChangeMobileBusTaskByMobile(request.MallCardPostCModel.MallID, request.MallCardPostCModel.Mobile);
                if (changeMobileBusTask != null)
                {
                    try
                    {
                        Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, 0, "注册开卡", "手机号正在修改中，不允许注册",
                            request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                    }
                    catch { }
                    res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                    res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                    return res;
                }

                UserInfo userinfo = null;
                bool isuserok = false;
                //判断user数据是否存在
                var hasuser = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == user.Mobile && t.Status != Mall.Enum.Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                if (hasuser == null)
                {
                    user.ProjectType = projectConfig.ID;
                    user.ID = await userRepo.CreateIncIDAsync();

                    //判断user数据是否存在
                    string keyuser = string.Format("{0}{1}", projectConfig.ID, user.Mobile);
                    var isexisuser = await UniqueIndexCache.Instance.Exist(1, keyuser);
                    if (isexisuser)
                    {
                        try
                        {
                            Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, 0, "注册开卡", "触发并发锁，该手机号正在注册中",
                                request.MallCardPostCModel.Mobile, request.Header.TraceID, null);
                        }
                        catch { }
                        res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                        res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                        return res;
                    }
                    //新增用户
                    var resuser = await UserBusniess.AddUser(user);
                    if (resuser.Code == UserCodeEnum.NotGlobalPhoneRegister.GetValue())
                    {
                        res.Code = resuser.Code;
                        res.Message = resuser.Message;
                        return res;
                    }
                    isuserok = (resuser.Code == 1);
                    if (isuserok)
                    {
                        //bool isupdateuserinfo = string.IsNullOrWhiteSpace(request.MallCardPostCModel.RefID) ? true : false;
                        var userinfodm = await UserInfoBusiness.UpdateUserInfo(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.UserInfo, false, false, updatorID: request.MallCardPostCModel.UpdatorID, updator: request.MallCardPostCModel.Updator,modifySource: request.ModifySource);
                        userinfo = userinfodm.UserInfo;
                    }

                    try
                    {
                        ///用户确认用户协议
                        //await AgreementService.UserAgreementConfirm(new UserAgreementConfirmRequest() { MallID = request.MallCardPostCModel.MallID, UserID = user.ID });
                        await AgreementV2Service.UserAgreementConfirmV2(new UserAgreementConfirmV2Request() { MallID = request.MallCardPostCModel.MallID, UserID = user.ID });
                    }
                    catch { }
                }
                else
                {
                    if (user.Status == Mall.Enum.Status.Freezed)
                    {
                        try
                        {
                            Util.Loger.GetInstance.LogBiz(request.MallCardPostCModel.MallID, user.ID, "注册开卡", "用户已被冻结",
                                user.Mobile, request.Header.TraceID, null);
                        }
                        catch { }
                        res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                        res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                        return res;
                    }

                    //编辑用户
                    user.ID = hasuser.ID;
                    user.ProjectType = hasuser.ProjectType;
                    user.Token = hasuser.Token;

                    //hasuser.Address = user.Address;
                    //hasuser.Birthday = user.Birthday;
                    //hasuser.Gender = user.Gender;
                    //hasuser.IDNum = user.IDNum;
                    //hasuser.Name = user.Name;
                    if (!string.IsNullOrEmpty(user.Mobile))
                    {
                        hasuser.Mobile = user.Mobile;

                        hasuser.MobileVerStatus = Mall.Enum.MobileVerStatus.Authenticated;

                    }
                    if (!string.IsNullOrEmpty(user.Pwd))
                    {
                        hasuser.Pwd = user.Pwd;
                    }

                    await userRepo.UpdateOneAsync(t => t.ID == hasuser.ID, hasuser);
                    // bool isupdateuserinfo = string.IsNullOrWhiteSpace(request.MallCardPostCModel.RefID) ? true : false;
                    //更新会员信息
                    var userinfodm = await UserInfoBusiness.UpdateUserInfo(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.UserInfo, true, false, isOpenCard: true, isSendMQPerfectUserInfo: false, updatorID: request.MallCardPostCModel.UpdatorID, updator: request.MallCardPostCModel.Updator,request.ModifySource);
                    userinfo = userinfodm.UserInfo;

                    isuserok = true;
                }
                //if (!string.IsNullOrEmpty(request.MallCardPostCModel.OauthID))
                //{
                //    WXUserInfoDModel issub = null;
                //    if (request.MallCardPostCModel.SNSType == Mall.Enum.SNSType.WeiXin || request.MallCardPostCModel.SNSType == Mall.Enum.SNSType.WeChatMiniProgram)
                //    {
                //        await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.MallCardPostCModel.OauthID, Mall.Enum.SNSType.WeiXin);
                //        //获取微信用户信息
                //        issub = await UserBusniess.WXUserInfoCheck(request.MallCardPostCModel.MallID, request.MallCardPostCModel.OauthID, user);
                //        if (!string.IsNullOrEmpty(request.MallCardPostCModel.MiniOpenID))
                //        {
                //            await UserBusniess.BindUserAndWXAndMiniWx(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.MallCardPostCModel.OauthID, request.MallCardPostCModel.MiniOpenID);
                //        }
                //    }
                //    else
                //    {
                //        await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.MallCardPostCModel.OauthID, request.MallCardPostCModel.SNSType);
                //    }
                //    //更新会员信息
                //    if (issub != null && string.IsNullOrEmpty(addmember.UnionID))
                //    {
                //        addmember.UnionID = issub.Unionid;
                //    }
                //}
                // 2021-05-06 OpenID&&平台类型都有值时再操作UserSNSInfo
                if (!string.IsNullOrEmpty(request.MallCardPostCModel.OauthID) && request.MallCardPostCModel.SNSType != 0)
                {
                    await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.MallCardPostCModel.OauthID, request.MallCardPostCModel.SNSType, appID: request.MallCardPostCModel.AppID);
                    WXUserInfoDModel issub = null;
                    if (request.MallCardPostCModel.SNSType == Mall.Enum.SNSType.WeiXin)
                    {
                        //获取微信用户信息
                        issub = await UserBusniess.WXUserInfoCheck(request.MallCardPostCModel.MallID, request.MallCardPostCModel.OauthID, user);
                    }
                    //更新会员信息
                    if (issub != null && string.IsNullOrEmpty(addmember.UnionID))
                    {
                        addmember.UnionID = issub.Unionid;
                    }
                }
                if (isuserok)
                {
                    //进入异步开卡选卡
                    addmember.ProjectType = projectConfig.ID;
                    addmember.UID = user.ID;
                    addmember.SyncState = SyncState.Processing;
                    UserInfoBusiness.MergeAddMember(addmember, userinfo);

                    await MallCardBusiness.AddOpenCardAsync(addmember, request.MallCardPostCModel.Access_Token);
                    //await addMemberRepo.InsertAsync(addmember);
                }
                //轻UID绑定
                await LightUserBusiness.BindLightUserAndUser(request.MallCardPostCModel.LightUID, user.ID);
                var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);
                res.Data = new UserLoginCModel()
                {
                    MallID = user.MallID,
                    Token = usertoken.Token,
                    UID = user.ID,
                    ProjectType = user.ProjectType
                };
                return res;
            }
            //完善会员信息
            else
            {
                //var mallcard = await userContext.GetMallCard(request.MallCardCModel.MallID, ID: request.MallCardCModel.ID);
                //if (mallcard == null)
                //{
                //    res.Code = CodeEnum.MallCardIsNull.GetValue();
                //    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                //    return res;
                //}
                //await UpdateUserInfo(mallcard, request.MallCardCModel);
                //await UpdateUserInfo(request.UserInfo);


                //更新会员信息
                var userinfodm = await UserInfoBusiness.UpdateUserInfo(user.ProjectType, request.MallCardPostCModel.MallID, user.ID, request.UserInfo, updatorID: request.MallCardPostCModel.UpdatorID, updator: request.MallCardPostCModel.Updator, modifySource: request.ModifySource);
                if (userinfodm.DStatus != 1)
                {
                    res.Code = userinfodm.DStatus;
                    res.Message = userinfodm.Message;
                }

            }

            return res;
        }
        /// <summary>
        /// 更新会员卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateMallCard(UpdateMallCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || (request.UID == 0 && string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.RefID_get) && string.IsNullOrEmpty(request.CardNO_get)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallCardSetting == null)
            {
                res.Code = CodeEnum.MallCardSettingIsError.GetValue();
                res.Message = CodeEnum.MallCardSettingIsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            Mc.ClientUser.Entity.MallCard mallcard = null;
            var cardTitle = "";
            long cardTypeID = 0;
            var cardLevel = 0;
            long gradeCreateID = 0;
            GradeType gradeType = GradeType.Upgrade;
            GradeChangeType? myGradeChangeType = null;
            Status? myStatus = null;
            string remark = "";
            string graderecordremark = "";
            bool isStateChange = false;
            mallcard = await userContext.GetMallCard(request.MallID, request.UID, 0, request.CardNO_get, request.Mobile, request.RefID_get, isrealBonus: false);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
            var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);
            cardTypeID = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0;
            cardTitle = mallcard.CardTitle;
            cardLevel = (int)mallCardCardLevel;
            if (request.UpdateDic == null)
            {
                return res;
            }

            MemberCardConfig memecc = null;
            if (request.UpdateDic.ContainsKey("RefID"))
            {
                mallcard.RefID = request.UpdateDic["RefID"];
            }
            if (request.UpdateDic.ContainsKey("CardNO"))
            {
                mallcard.CardNo = request.UpdateDic["CardNO"];
            }
            if (request.UpdateDic.ContainsKey("Bonus"))
            {
                double bonus = 0;
                if (double.TryParse(request.UpdateDic["Bonus"], out bonus))
                {
                    mallcard.Bonus = bonus;
                }
            }
            if (request.UpdateDic.ContainsKey("VipGrade") || request.UpdateDic.ContainsKey("MemberCardConfigID"))
            {
                if (request.UpdateDic.ContainsKey("MemberCardConfigID"))
                {
                    long mccid = 0;
                    if (long.TryParse(request.UpdateDic["MemberCardConfigID"], out mccid))
                    {
                        memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ID == mccid && t.Status == Mall.Enum.Status.Normal);
                    }
                }
                else if (request.UpdateDic.ContainsKey("VipGrade"))
                {
                    memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.UpdateDic["VipGrade"] && t.Status == Mall.Enum.Status.Normal);
                }

                if (request.UpdateDic.ContainsKey("GraderecordRemark"))
                {
                    graderecordremark = request.UpdateDic["GraderecordRemark"];
                }
                if (request.UpdateDic.ContainsKey("GradeChangeType"))
                {
                    if (request.UpdateDic["GradeChangeType"] == "1")
                    {
                        myGradeChangeType = GradeChangeType.AutoGrade;
                    }
                    else if (request.UpdateDic["GradeChangeType"] == "2")
                    {
                        myGradeChangeType = GradeChangeType.ManualAdjust;
                    }
                    else
                    {
                        myGradeChangeType = GradeChangeType.ManualAdjust;
                    }
                }
                else
                {
                    myGradeChangeType = GradeChangeType.ManualAdjust;
                }
            }
            if (request.UpdateDic.ContainsKey("Status"))
            {
                if (System.Enum.IsDefined(typeof(Mc.Mall.Enum.Status), 1))
                {
                    Mc.Mall.Enum.Status status = Mc.Mall.Enum.Status.Normal;
                    if (Mall.Enum.Status.TryParse(request.UpdateDic["Status"], out status))
                    {
                        if (status != mallcard.Status)
                        {
                            isStateChange = true;
                        }
                        mallcard.Status = status;
                        myStatus = status;
                    }
                }
            }
            if (request.UpdateDic.ContainsKey("Remark"))
            {
                remark = request.UpdateDic["Remark"];
            }
            //业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
            int businessType = 6;
            //业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
            string businessName = "接口";
            //业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
            string businessParameter = "";

            if (request.UpdateDic.ContainsKey("BusinessType"))
            {
                if (!int.TryParse(request.UpdateDic["BusinessType"], out businessType))
                {
                    businessType = 6;
                }
                if (businessType <= 0)
                {
                    businessType = 6;
                }
            }
            if (request.UpdateDic.ContainsKey("BusinessName"))
            {
                if (!string.IsNullOrWhiteSpace(request.UpdateDic["BusinessName"]))
                {
                    businessName = request.UpdateDic["BusinessName"];
                }
            }
            if (request.UpdateDic.ContainsKey("BusinessParameter"))
            {
                businessParameter = request.UpdateDic["BusinessParameter"];
            }

            if (memecc != null)
            {
                mallcard.CardTypeID = memecc.ID;
                mallcard.CardTitle = memecc.Title;
            }
            mallcard.UpdatorID = request.UpdterID;
            mallcard.Updator = request.Updator;
            mallcard.UpdateTime = DateTime.Now;
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallcard.MallID && g.Status == Status.Normal);
            if (mallobj == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var updateMallCardRes = await userContext.UpdateMallCard(mallcard.ID, mallcard, (memecc != null ? memecc.Code : ""), remark: remark, gradeChangeType: (int?)myGradeChangeType, status: myStatus, graderecordRemark: graderecordremark, isChangeMallCard: false, businessType: businessType, businessName: businessName, businessParameter: businessParameter);

            if (updateMallCardRes.DStatus != 1)
            {
                res.Code = updateMallCardRes.DStatus;
                res.Message = updateMallCardRes.Message;
                return res;
            }

            if (mallCardSetting.CRMType != 3 && mallCardSetting.CRMType != 4 && mallCardSetting.CRMType != 5 && mallCardSetting.CRMType != 6)
            {
                //会员等级发生变更
                if (memecc != null && ((int)memecc.CardLevel != cardLevel))
                {
                    #region 等级变更记录  消息推送
                    //记录变更日志
                    //生成升级记录
                    var graderecord = new GradeRecord();

                    graderecord.CardTypeBeforeID = cardTypeID;
                    graderecord.TitleBefore = cardTitle;
                    graderecord.CardTypeAfterID = memecc.ID;
                    graderecord.TitleAfter = memecc.Title;
                    graderecord.CardNo = mallcard.CardNo;
                    graderecord.MallCardID = mallcard.ID;
                    graderecord.MallID = mallcard.MallID;
                    graderecord.TriggerMallID = mallcard.MallID;
                    graderecord.Mobile = mallcard.Mobile;
                    graderecord.UserID = mallcard.UID;
                    graderecord.CreatorID = request.UpdterID;
                    graderecord.Creator = request.Updator;
                    graderecord.Remark = graderecordremark;
                    graderecord.GradeChangeType = myGradeChangeType;
                    if ((int)memecc.CardLevel > (int)cardLevel)
                    {
                        graderecord.GradeType = gradeType = GradeType.Upgrade;
                    }
                    else
                    {
                        graderecord.GradeType = gradeType = GradeType.Degrade;
                    }
                    graderecord.Bonus = mallcard.TotalBonus;

                    //升级
                    await gradeRecordRepo.InsertAsync(graderecord);
                    gradeCreateID = graderecord.ID;
                    var originalCard = cardTitle;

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
                            if (item.IncludeAllCardConfig || item.MemberCardConfigs != null && item.MemberCardConfigs.Count > 0 && item.MemberCardConfigs.Any(t => t.CardConfigId == graderecord.CardTypeAfterID))
                            {
                                privilegeStr += item.Title + ";";
                            }
                        }
                        privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
                    }

                    #region 消息中心推送2.0
                    try
                    {
                        //推送消息
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("right", privilegeStr);
                        parameters.Add("changeTime", string.Format("{0:F}", DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
                        parameters.Add("originalCard", originalCard);
                        parameters.Add("curCard", memecc.Title);
                        parameters.Add("changeRemark", graderecordremark);
                        MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                        {
                            Module = "member",
                            Event = "gradechange",
                            MallId = mallcard.MallID,
                            Parameters = parameters,
                            UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                        };
                        await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion
                    #endregion
                    //等级变更事件埋点
                    try
                    {
                        ClientUser.MQ.Model.MQGradeChange mqGrade = new ClientUser.MQ.Model.MQGradeChange()
                        {
                            EventID = gradeCreateID,
                            MallID = mallcard.MallID,
                            UserID = mallcard.UID,
                            CardNo = mallcard.CardNo,
                            GradeType = gradeType,
                            CardTypeBeforeID = cardTypeID,
                            TitleBefore = cardTitle,
                            CardTypeAfterID = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0,
                            TitleAfter = mallcard.CardTitle,
                            CreateTime = DateTime.Now,
                            Desc = graderecordremark,
                            GradeChangeType = myGradeChangeType,
                            GradeChangeRuleID = null,
                            TriggerMallID = mallcard.MallID,
                        };
                        GradeChangePub.Pub(mqGrade);
                        //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqGrade), "user.gradechange", "user");
                    }
                    catch (Exception ex)
                    {

                    }
                }
                //会员池
                List<long> listMallIdList = new List<long>();
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    listMallIdList = userBusinessBonusPool.IDList;
                }
                //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });
                //集团商场关联升级
                if (listMallIdList?.Count > 0)
                {
                    if (mallcard.CardTypeID.HasValue && mallcard.CardTypeID.Value > 0)
                    {
                        //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        foreach (var mid in listMallIdList)
                        {
                            var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mid && t.ID == mallcard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);

                            if (membercardconfig == null)
                            {
                                continue;
                            }

                            var mallCardItem = await mallcardRepo.GetAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
                            if (mallCardItem == null)
                            {
                                continue;
                            }

                            long? logicID = null;
                            if (mallcard.Status != Status.Normal)
                            {
                                logicID = mallCardItem.ID;
                            }

                            await mallcardRepo.FindOneAndUpdateAsync(t => t.ID == mallCardItem.ID,
                                MallCardRepo.Update.Set(t => t.Address, mallcard.Address)
                                .Set(t => t.CardTypeID, membercardconfig.ID)
                                .Set(t => t.CardTitle, membercardconfig.Title)
                                .Set(t => t.RefID, mallcard.RefID)
                                .Set(t => t.CardNo, mallcard.CardNo)
                                .Set(t => t.Bonus, mallcard.Bonus)
                                .Set(t => t.UpdatorID, mallcard.UpdatorID)
                                .Set(t => t.Updator, mallcard.Updator)
                                .Set(t => t.UpdateTime, DateTime.Now)
                                .Set(t => t.Status, mallcard.Status)
                                .Set(t => t.LogicID, logicID));

                            if (isStateChange)
                            {
                                await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                                {
                                    Remark = remark,
                                    TableKeyID = mallcard.ID,
                                    MallID = mallcard.MallID,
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
                                        Remark = remark
                                    };
                                    MallCardStatusPub.Pub(mqMallCardCS);
                                    //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
                                }
                                catch
                                { }

                                #endregion
                            }

                        }
                    }
                }
                else
                {
                    if (isStateChange)
                    {
                        await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                        {
                            Remark = remark,
                            TableKeyID = mallcard.ID,
                            MallID = mallcard.MallID,
                            CreateTime = DateTime.Now,
                            UpdateStatus = mallcard.Status,
                            UserUpdateStatusType = UserUpdateStatusType.MallCard,
                            Desc = ""
                        });

                        #region 会员冻结解冻发布订阅
                        try
                        {
                            Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
                            {
                                MallID = mallcard.MallID,
                                UserID = mallcard.UID,
                                Mobile = mallcard.Mobile,
                                CardNo = mallcard.CardNo,
                                RefID = mallcard.RefID,
                                UpdateStatus = mallcard.Status,
                                UpdatorID = mallcard.UpdatorID,
                                Updator = mallcard.Updator,
                                CreateTime = mallcard.UpdateTime,
                                Remark = remark
                            };
                            MallCardStatusPub.Pub(mqMallCardCS);
                            //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
                        }
                        catch
                        { }

                        #endregion
                    }
                }
            }

            //会员等级发生变更
            if (memecc != null && ((int)memecc.CardLevel != cardLevel))
            {
                //同步会员信息
                await userContext.GetMallCard(request.MallID, mallcard.UID, isrealBonus: true);
                //推送第三方平台
                try
                {
                    /**
                     *  云crm3.0，crm会发送卡等级变更时间，用户中心订阅后会处理AddTask; 这里不再写
                     *  MallCardStatusChangeSub # UpdateMallCardStatus
                     */
                    if (await userContext.CRMType(request.MallID) != 6)
                    {
                        #region 触发通知第三方平台积分变更
                        //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { Act = 2, UserID = mallcard.UID, MallID = mallcard.MallID });
                        await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallcard.UID, MallID = mallcard.MallID });
                        #endregion
                    }
                }
                catch { }
            }

            return res;
        }

        /// <summary>
        /// 更新会员卡
        /// </summary>
        /// <param name="mallcard"></param>
        /// <param name="mallcardcmodel"></param>
        /// <returns></returns>
        //private static async Task UpdateUserInfo(Mc.ClientUser.Entity.MallCard mallcard, MallCardCModel mallcardcmodel)
        //{
        //    //mallcard.UserName = mallcardcmodel.UserName;
        //    //mallcard.Birthday = mallcardcmodel.Birthday;
        //    //mallcard.Address = mallcardcmodel.Address;
        //    //mallcard.Business = mallcardcmodel.Business;
        //    //mallcard.Gender = mallcardcmodel.Gender;
        //    //mallcard.IDNum = mallcardcmodel.IDNum;
        //    //mallcard.XingYUNCardNO = mallcardcmodel.XingYUNCardNO;
        //    await MallCardBusiness.UpdateMallCardAndUser(mallcard);

        //    //完善会员信息送积分
        //    var userContext = ThirdPartContext.GetUserHelper(mallcard.MallID);
        //    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallcard.MallID); //await userContext.GetMallCardSetting(mallcard.MallID);
        //    if (mallcardsetting != null)
        //    {
        //        System.Reflection.PropertyInfo[] properties = mallcard.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
        //        bool isAllInfo = true;
        //        foreach (var field in mallcardsetting.RequiredFieldsList)
        //        {
        //            var pinfo = properties.FirstOrDefault(t => t.Name == field.Field.Name);
        //            var pv = pinfo.GetValue(mallcard);
        //            if (pv == null || string.IsNullOrEmpty(pv.ToString()))
        //            {
        //                isAllInfo = false;
        //                break;
        //            }
        //        }
        //        if (isAllInfo)
        //        {
        //            //完善个人资料奖励
        //            BonusTacticContext context = new BonusTacticContext(mallcard.MallID, Mc.ClientUser.Enum.BonusAction.PersonInfo);
        //            var result = await context.BonusTactic(mallcard.MallID, 0, mallcard.UID, Mc.ClientUser.Enum.BonusAction.PersonInfo, mallcard.UID.ToString(), 0, 0, null, Mc.ClientUser.Enum.BonusAction.PersonInfo.GetDesc());
        //        }
        //    }
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallcardcmodel"></param>
        /// <returns></returns>
        //private static async Task UpdateUserInfo(MallCardCModel mallcardcmodel)
        //{
        //    var userinfohas = await userInfoRepo.GetAsync(t => t.UID == mallcardcmodel.UID);
        //    if (userinfohas != null)
        //    {
        //        UserInfoBusiness.MergeUserInfo(userinfohas, mallcardcmodel);
        //        userinfohas.UpdateTime = DateTime.Now;
        //        await userInfoRepo.UpdateOneAsync(t => t.UID == userinfohas.UID, userinfohas);
        //    }
        //    else
        //    {
        //        userinfohas = new UserInfo();
        //        UserInfoBusiness.MergeUserInfo(userinfohas, mallcardcmodel);
        //        await userInfoRepo.InsertAsync(userinfohas);
        //    }
        //    //完善会员信息送积分
        //    //var userContext = ThirdPartContext.GetUserHelper(mallcardcmodel.MallID);
        //    await UserBusniess.PerfectUserInfoBonus(userinfohas.MallID, userinfohas);
        //}

        /// <summary>
        ///用户第三方CRM开卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardThirdGetResponse> GetUserCardThirdList(MallCardThirdGetRequest request)
        {
            MallCardThirdGetResponse res = new MallCardThirdGetResponse();
            if (request.MallID == 0 || (string.IsNullOrEmpty(request.Mobile) && request.UserID == 0))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res.Data = new List<MallCardThirdCModel>();
            //List<MallCard> mallcardlist = null;
            string mobile = "";
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                mobile = request.Mobile;
                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID) && t.Status == Mall.Enum.Status.Normal);
                if (projectconfig != null)
                {
                    var user = await userRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.Mobile == mobile && t.Status == Mall.Enum.Status.Normal);
                    if (user != null)
                    {
                        if (string.IsNullOrEmpty(request.OauthID))
                        {
                            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin);
                            if (usersnsinfo != null)
                            {
                                request.OauthID = usersnsinfo.OauthID;
                            }
                        }
                    }
                }
            }
            else
            {
                var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Mall.Enum.Status.Normal);
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();

                    return res;
                }
                else
                {
                    mobile = user.Mobile;
                }
                if (string.IsNullOrEmpty(request.OauthID))
                {
                    var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Mall.Enum.Status.Normal);
                    if (usersnsinfo != null)
                    {
                        request.OauthID = usersnsinfo.OauthID;
                    }
                }
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            UserInfo userinfo = new UserInfo();
            if (!string.IsNullOrEmpty(request.UserInfo))
            {
                await UserInfoBusiness.MergeUserInfo(request.MallID, userinfo, request.UserInfo);
            }

            var thirdlist = (await userContext.GetThirdMallCardList(request.MallID, mobile, request.UserID, request.UserInfo, userinfo, request.BindSearchType, request.OauthID)).Keys.ToList();

            //获取会员卡等级背景图

            //var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == request.MallID);
            //foreach (var memecc in membercardconfiglist)
            //{
            //    res.Data.Add(new MallCardThirdCModel()
            //    {
            //        CardNO = memecc.ID.ToString(),
            //        CardTitle = memecc.Title,
            //        Mobile = mobile,
            //        //UserName = "",// user.NickName,
            //        CardPhoto = memecc != null ? memecc.Photo : "",
            //    });
            //}


            if (thirdlist != null && thirdlist.Count > 0)
            {
                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                foreach (var tmallcard in thirdlist)
                {
                    var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.ID == tmallcard.CardTypeID) : null;
                    res.Data.Add(new MallCardThirdCModel()
                    {
                        RefID = tmallcard.RefID,
                        CardNO = tmallcard.CardNo,
                        CardTitle = tmallcard.CardTitle,
                        Mobile = tmallcard.Mobile,
                        //UserName = "",// user.NickName,
                        CardPhoto = memecc != null ? memecc.Photo : "",
                    });
                }
            }
            return res;
        }
        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMemberPrivilegeResponse> GetMemberPrivilege(GetMemberPrivilegeRequest request)
        {
            GetMemberPrivilegeResponse res = new GetMemberPrivilegeResponse();

            //var memberprivilege = await memberPrivilegeRepo.GetAsync(t => t.MallID == request.MallID);
            //if (memberprivilege != null)
            //{
            //    res.Data = new MemberPrivilegeCModel();

            //    var mallcard = await mallcardRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

            //    if (mallcard != null)
            //    {
            //        res.Data.MemberCardConfigID = mallcard.CardTypeID.Value;
            //    }

            //    res.Data.ID = memberprivilege.ID;
            //    res.Data.MallID = memberprivilege.MallID;
            //    res.Data.PrivilegeTemplate = memberprivilege.PrivilegeTemplate;
            //    res.Data.MemberPrivilegeItemList = new List<ContractModel.MemberPrivilegeItem>();

            //    memberprivilege.MemberPrivilegeItemList.ForEach(t =>
            //    {
            //        var item = new Mc.ClientUser.Service.ContractModel.MemberPrivilegeItem()
            //        {
            //            Detail = t.Detail,
            //            MainTitle = t.MainTitle,
            //            SubTitle = t.SubTitle,
            //        };
            //        item.CardTypePrivilegeList = new List<ContractModel.CardTypePrivilege>();
            //        t.CardTypePrivilegeList.ForEach(s => item.CardTypePrivilegeList.Add(new ContractModel.CardTypePrivilege()
            //        {
            //            Display = s.Display,
            //            // IsSupport = s.IsSupport,
            //            MemberCardConfigID = s.MemberCardConfigID
            //        }));
            //        res.Data.MemberPrivilegeItemList.Add(item);
            //    }
            //        );
            //}
            //else
            //{
            //    res.Code = MemberPrivilegeCodeEnum.MemberPrivilegeIsNull.GetValue();
            //    res.Message = MemberPrivilegeCodeEnum.MemberPrivilegeIsNull.GetDesc();
            //}

            DateTime now = DateTime.Now;
            var memberPrivileges = await memberPrivilegeRepoV2.GetListAsync(request.MallID);
            if (memberPrivileges != null && memberPrivileges.Count > 0)
            {
                res.Data = new MemberPrivilegeCModel();
                var mallcard = await mallcardRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

                if (mallcard != null)
                {
                    res.Data.MemberCardConfigID = mallcard.CardTypeID.Value;
                }

                res.Data.ID = 0;
                res.Data.MallID = request.MallID;
                res.Data.PrivilegeTemplate = memberPrivileges[0].PrivilegeTemplate;
                res.Data.MemberPrivilegeItemList = new List<ContractModel.MemberPrivilegeItem>();

                foreach (var t in memberPrivileges)
                {
                    var item = new Mc.ClientUser.Service.ContractModel.MemberPrivilegeItem()
                    {
                        Detail = t.Content,
                        MainTitle = t.Title,
                        SubTitle = t.SubTitle,
                    };
                    item.CardTypePrivilegeList = new List<ContractModel.CardTypePrivilege>();
                    if (t.IncludeAllCardConfig)
                    {
                        var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
                        var memberCardConfigs = (await userContext.GetMemberCardConfigList(request.MallID)).OrderBy(p => p.CardLevel).ToList();
                        if (memberCardConfigs != null && memberCardConfigs.Count > 0)
                        {
                            memberCardConfigs.ForEach(s => item.CardTypePrivilegeList.Add(new ContractModel.CardTypePrivilege()
                            {
                                Display = null,
                                MemberCardConfigID = s.ID
                            }));
                        }
                    }
                    else
                    {
                        t.MemberCardConfigs.ForEach(s => item.CardTypePrivilegeList.Add(new ContractModel.CardTypePrivilege()
                        {
                            Display = null,
                            MemberCardConfigID = s.CardConfigId
                        }));
                    }
                    res.Data.MemberPrivilegeItemList.Add(item);
                }
            }
            else
            {
                res.Code = MemberPrivilegeCodeEnum.MemberPrivilegeIsNull.GetValue();
                res.Message = MemberPrivilegeCodeEnum.MemberPrivilegeIsNull.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BonusHistoryCModelResponse> GetBonusHistoryList(BonusHistoryCModelRequest request)
        {
            BonusHistoryCModelResponse res = new BonusHistoryCModelResponse();
            res.Data = new List<BonusHistoryCModel>();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var bonushistorylist = await userContext.GetBonusHistoryList(request.MallID, request.UserID, request.BonusStartTime, request.BonusEndTime, request.PageIndex, request.PageSize);
            if (bonushistorylist.DStatus == 1)
            {
                if (bonushistorylist.BonusHistoryList != null && bonushistorylist.BonusHistoryList.Count > 0)
                {
                    foreach (var b in bonushistorylist.BonusHistoryList)
                    {
                        res.Data.Add(new BonusHistoryCModel()
                        {
                            Bonus = b.Bonus,
                            BonusType = b.BonusType,
                            BonusTime = b.BonusTime
                        });
                    }
                }

            }
            return res;
        }

        public static async Task<BonusHistoryDetallsRes> GetDetallsById(long uId, long id)
        {
            BonusHistoryDetallsRes res = new BonusHistoryDetallsRes();
            if (uId <= 0 || id <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var d = await bonusHistoryUserRepo.GetDetallsById(uId, id);
            if (d != null)
            {
                res.Data = new BonusHistoryCModel()
                {
                    Bonus = d.Bonus,
                    BonusHistoryID = d.ID.ToString(),
                    BonusTime = d.BonusTime,
                    BonusType = d.ActionName,
                    Desc = d.Desc,
                    Remark1 = d.Remark1,
                    Remark2 = d.Remark2,
                    Remark3 = d.Remark3,
                    Remark4 = d.Remark4

                };
            }
            return res;
        }
        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BonusHistoryCModelResponseV2> GetBonusHistoryListV2(BonusHistoryCModelRequest request)
        {
            BonusHistoryCModelResponseV2 res = new BonusHistoryCModelResponseV2();
            res.Data = new BonusHistoryCModelV2();
            res.Data.BonusHistoryList = new List<BonusHistoryCModel>();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRego.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var bonushistorylist = await userContext.GetBonusHistoryList(request.MallID, request.UserID, request.BonusStartTime, request.BonusEndTime, request.PageIndex, request.PageSize);
            if (bonushistorylist.DStatus == 1)
            {
                if (bonushistorylist.BonusHistoryList != null && bonushistorylist.BonusHistoryList.Count > 0)
                {
                    foreach (var b in bonushistorylist.BonusHistoryList)
                    {
                        res.Data.BonusHistoryList.Add(new BonusHistoryCModel()
                        {
                            MallName = b.MallName,
                            Bonus = b.Bonus,
                            BonusAction = b.BonusAction,
                            BonusType = b.BonusType,
                            BonusTime = b.BonusTime,
                            Desc = b.Desc,
                            BonusHistoryID = b.BonusHistoryID,
                            Remark1 = b.Remark1,
                            Remark2 = b.Remark2,
                            Remark3 = b.Remark3,
                            Remark4 = b.Remark4,
                            TotalAmount = b.TotalAmount,
                            PromotionAmount = b.PromotionAmount,
                            ConsumeSkuList = (b.ConsumeSkuList != null && b.ConsumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<ThirdPartAgent.Model.ConsumeSkuDModel>, List<ConsumeSkuCModel>>(b.ConsumeSkuList) : null)
                        });
                    }
                }
                res.Data.Bonus = Math.Round(value: bonushistorylist.Bonus, digits: 2, mode: MidpointRounding.AwayFromZero);
                res.Data.ActiveBonus = bonushistorylist.ActiveBonus;

            }

            if (mall != null)
            {
                res.Data.TelPhone = mall.Telphone;
            }
            return res;
        }
        /// <summary>
        /// 解除绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UnBindMallCard(UnBindMallCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

            if (mallcard != null)
            {
                mallcard.IsBindUser = false;
                //await mallcardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
                var mallone = await mallRego.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.SubGroupID, t.GroupID });
                if (mallone != null)
                {

                    //会员池
                    List<long> listMallIdList = new List<long>();
                    var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallone.GroupID && t.IDList.Contains(mallone.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                    if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                    {
                        listMallIdList = userBusinessBonusPool.IDList;
                    }
                    //var malllist = await mallRego.GetListAsync(t => t.SubGroupID == mallone.SubGroupID && t.GroupID == mallone.GroupID && t.Status == Status.Normal);
                    if (listMallIdList != null)
                    {
                        //var mallidlist = malllist.Select(t => t.ID).ToList();
                        //await mallcardRepo.UpdateManyAsync(t => listMallIdList.Contains(t.MallID) && t.Status == Status.Normal && t.IsBindUser == true && t.UID == request.UserID,
                        //    MallCardRepo.Update.Set("IsBindUser", mallcard.IsBindUser)
                        //    .Set(t => t.UnBindTime, DateTime.Now)
                        //    .Set(t => t.UpdateTime, DateTime.Now));

                        var mallCardList = await mallcardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.Status == Status.Normal && t.IsBindUser == true && t.UID == request.UserID, includeFieldExp: t => new { t.ID, t.MallID, t.UID });
                        if (mallCardList == null || mallCardList.Count == 0)
                        {
                            return res;
                        }

                        foreach (var mallCardItem in mallCardList)
                        {
                            await mallcardRepo.UpdateOneAsync(t => t.ID == mallCardItem.ID,
                                MallCardRepo.Update.Set("IsBindUser", mallcard.IsBindUser)
                                .Set(t => t.LogicID, mallCardItem.ID)
                            .Set(t => t.UnBindTime, DateTime.Now)
                            .Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                }
            }
            else
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            return res;
        }
        /// <summary>
        /// 获取条形码二维码接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CodeGetResponse> GetCode(CodeGetRequest request)
        {
            CodeGetResponse res = new CodeGetResponse();

            return res;
        }

        public static async Task<ResponseModel> ChangeMallCardStatus(ChangeMallCardStatusRequest request)
        {
            var remark = string.IsNullOrEmpty(request.Remark)? "接口调用":request.Remark;
            DateTime curentTime = DateTime.Now;
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || (request.UID == 0 && string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.RefID) && string.IsNullOrEmpty(request.CardNo)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRego.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            //是否进行会员-恢复解冻
            var isSetNormal = request.Status == Status.Normal? true:false;

            System.Linq.Expressions.Expression<Func<Mc.ClientUser.Entity.MallCard, bool>> filterExp = null;
            if (request.UID != 0)
            {
                if (isSetNormal)
                {
                    //解冻时，把已冻结的和正常状态的都查出来，用于后续的判断
                    List<Mall.Enum.Status> inStats = new List<Status>() { Mall.Enum.Status.Freezed, Mall.Enum.Status.Normal };
                    filterExp = t => t.MallID == request.MallID && t.UID == request.UID && inStats.Contains(t.Status) && t.IsBindUser == true;
                }
                else
                {
                    filterExp = t => t.MallID == request.MallID && t.UID == request.UID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true;
                }
                
            }
            else if (!string.IsNullOrEmpty(request.Mobile))
            {
                filterExp = t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true;
            }
            else if (!string.IsNullOrEmpty(request.CardNo))
            {
                filterExp = t => t.MallID == request.MallID && t.CardNo == request.CardNo && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true;
            }
            else if (!string.IsNullOrEmpty(request.RefID))
            {
                if (isSetNormal)
                {
                    //解冻时，把已冻结的和正常状态的都查出来，用于后续的判断
                    List<Mall.Enum.Status> inStats = new List<Status>() { Mall.Enum.Status.Freezed, Mall.Enum.Status.Normal };
                    filterExp = t => t.MallID == request.MallID && t.RefID == request.RefID && inStats.Contains(t.Status) && t.IsBindUser == true;
                }
                else
                {
                    filterExp = t => t.MallID == request.MallID && t.RefID == request.RefID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true;
                }
                
            }

            if (filterExp != null)
            {
                var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

                MallCard mallcard = null;
                //恢复解冻时，如果找到多条数据，则直接进行拦截，属于异常数据
                if (isSetNormal)
                {
                    var mallCardList = await mallcardRepo.GetListAsync(filterExp, readPreference: ReadPreference.PrimaryPreferred);
                    var anyNormal = mallCardList.Any(x => x.Status == Status.Normal);
                    var allFreezed = mallCardList.Where(x => x.Status == Status.Freezed).ToList();
                    if (mallCardList.Count == 0 || anyNormal || allFreezed.Count != 1)
                    {
                        res.Code = CodeEnum.Error.GetValue();
                        res.Message = "会员数据异常";
                        return res;
                    }
                    mallcard = allFreezed.FirstOrDefault();
                }
                else {
                    mallcard = await mallcardRepo.GetAsync(filterExp, readPreference: ReadPreference.PrimaryPreferred);
                }

                if (mallcard == null)
                {
                    res.Code = CodeEnum.MallCardIsNull.GetValue();
                    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                    return res;
                }

                //会员池
                List<long> listMallIdList = new List<long>();
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    listMallIdList = userBusinessBonusPool.IDList;
                }

                //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mall.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });
                if (listMallIdList != null && listMallIdList.Count > 1)
                {
                    //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                    //var listUpdateMallCard = await mallCardRepo.GetListAsync(x => x.ProjectType == projectconfig.ID && x.UID == obj.UID && x.IsBindUser == true && x.Status == Status.Normal);
                    List<MallCard> listUpdateMallCard = new List<MallCard>();
                    if (isSetNormal)
                    {
                        //解冻时，把已冻结的和正常状态的都查出来，用于后续的判断
                        List<Mall.Enum.Status> inStats = new List<Status>() { Mall.Enum.Status.Freezed, Mall.Enum.Status.Normal };
                        listUpdateMallCard = await mallcardRepo.GetListAsync(x => listMallIdList.Contains(x.MallID) && x.UID == mallcard.UID && x.IsBindUser == true && inStats.Contains(x.Status));
                    }
                    else
                    {
                        listUpdateMallCard = await mallcardRepo.GetListAsync(x => listMallIdList.Contains(x.MallID) && x.UID == mallcard.UID && x.IsBindUser == true && x.Status == Status.Normal);
                    }

                    //恢复解冻时，如果同一个项目下找到多条数据，则直接进行拦截，属于异常数据;如果存在正常状态的会员也属于异常数据
                    if (isSetNormal && listUpdateMallCard.Count>0)
                    {
                        var anyNormal = listUpdateMallCard.Any(x => x.Status == Status.Normal);
                        var allFreezed = listUpdateMallCard.Where(x => x.Status == Status.Freezed).ToList();

                        var anyDupFreezedMallCard = allFreezed.GroupBy(m => m.MallID).Any(g => g.Count() > 2);
                        if (anyNormal || anyDupFreezedMallCard)
                        {
                            res.Code = CodeEnum.Error.GetValue();
                            res.Message = "会员数据异常";
                            return res;
                        }
                    }

                    List<MemberLoginOffHistory> memberLoginOffHisList = new List<MemberLoginOffHistory>();
                    foreach (MallCard mallCardItem in listUpdateMallCard)
                    {
                        long? logicID = null;
                        if (request.Status != Status.Normal)
                        {
                            logicID = mallCardItem.ID;
                        }

                        await mallcardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, request.Status).Set(t => t.LogicID, logicID).Set(x => x.UpdateTime, curentTime));

                        //fix20240613: saas-3.0版本下，会调用crm3.0-updateMember接口，并推送事件crm3.memberstateupdate。用户中心MallCardStatusChangeSub方法调阅该事件时会创建ChangeUserStatusHistory表
                        //导致每次通过开放平台调用该接口时，会生产两条会员冻结/解冻记录
                        if (await userContext.CRMType(request.MallID) != 6)
                        {
                            await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                            {
                                Remark = remark,
                                TableKeyID = mallCardItem.ID,
                                MallID = mallCardItem.MallID,
                                CreateTime = curentTime,
                                UpdateStatus = request.Status,
                                UserUpdateStatusType = UserUpdateStatusType.MallCard,
                                Desc = ""
                            });
                        }

                        //注销时，添加会员注销日志
                        if (mallCardItem.Status != Status.Deleted && request.Status == Status.Deleted)
                        {
                            memberLoginOffHisList.Add(new MemberLoginOffHistory()
                            {
                                ProjectType = mallCardItem.ProjectType,
                                MallID = mallCardItem.MallID,
                                UserID = mallCardItem.UID,
                                Mobile = mallCardItem.Mobile,
                                ApplyTime = mallCardItem.ApplyTime,
                                NickName = "",
                                LoginOffWays = UserLoginOffWays.InterfaceCall,
                                Bonus = mallCardItem.Bonus,
                                Remarks = remark,
                                MallCardID = mallCardItem.ID,
                                MallCardRefID = mallCardItem.RefID,
                                MallCardNo = mallCardItem.CardNo,
                                CardTypeID = mallCardItem.CardTypeID,
                                CardTitle = mallCardItem.CardTitle,
                                CreatorID = 0,
                                Creator = "",
                                UpdatorID = 0,
                                Updator = ""

                            });
                        }
                    }

                    //注销时，添加会员注销日志
                    if (memberLoginOffHisList.Count > 0)
                    {
                        await memberLoginOffHistoryRepo.InsertBatchAsync(memberLoginOffHisList);
                    }

                    //通知线下
                    mallcard.Status = request.Status;
                    mallcard.UpdateTime = curentTime;
                    await userContext.UpdateMallCard(mallcard.ID, mallcard, "", remark, null, null, status: request.Status,businessType:request.BusinessType);

                    //推送口碑
                    int act = 3;
                    if (request.Status == Status.Normal)
                    {
                        act = 1;
                    }
                    try
                    {
                        await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = mallcard.MallID, UserID = mallcard.UID, Act = act });
                       /* var douyinUserSnsInfo = await douyinUserSNSInfoRepo.GetAsync(x => x.UserID == mallcard.UID && x.Status == Status.Normal);
                        if (request.Status == Status.Freezed && douyinUserSnsInfo != null)
                        {
                            var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.DouyinByLaike);
                            await observer.MallCardUpdate(new MallCardNotifyRequest() { MallID = request.MallID, UserID = mallcard.UID, Act = 3, SNSType = SNSType.DouyinByLaike });
                        }*/
                    }
                    catch { }
                }
                else
                {
                    long? logicID = null;
                    if (request.Status != Status.Normal)
                    {
                        logicID = mallcard.ID;
                    }

                    await mallcardRepo.FindOneAndUpdateAsync(x => x.ID == mallcard.ID, u => u.Set(x => x.Status, request.Status).Set(t => t.LogicID, logicID));
                    if (await userContext.CRMType(request.MallID) != 6)
                    {
                        await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                        {
                            Remark = remark,
                            TableKeyID = mallcard.ID,
                            MallID = mallcard.MallID,
                            CreateTime = curentTime,
                            UpdateStatus = request.Status,
                            UserUpdateStatusType = UserUpdateStatusType.MallCard,
                            Desc = ""
                        });
                    }
                    //注销时，添加会员注销日志
                    if (mallcard.Status != Status.Deleted && request.Status == Status.Deleted)
                    {
                        await memberLoginOffHistoryRepo.InsertAsync(new MemberLoginOffHistory()
                        {
                            ProjectType = mallcard.ProjectType,
                            MallID = mallcard.MallID,
                            UserID = mallcard.UID,
                            Mobile = mallcard.Mobile,
                            ApplyTime = mallcard.ApplyTime,
                            NickName = "",
                            LoginOffWays = UserLoginOffWays.InterfaceCall,
                            Bonus = mallcard.Bonus,
                            Remarks = remark,
                            MallCardID = mallcard.ID,
                            MallCardRefID = mallcard.RefID,
                            MallCardNo = mallcard.CardNo,
                            CardTypeID = mallcard.CardTypeID,
                            CardTitle = mallcard.CardTitle,
                            CreatorID = 0,
                            Creator = "",
                            UpdatorID = 0,
                            Updator = ""

                        });
                    }

                    // 通知线下
                    mallcard.Status = request.Status;
                    mallcard.UpdateTime = curentTime;
                    await userContext.UpdateMallCard(mallcard.ID, mallcard, "", remark, null, null, status: request.Status,businessType:request.BusinessType);

                    //推送口碑
                    int act = 3;
                    if (request.Status == Status.Normal)
                    {
                        act = 1;
                    }
                    try
                    {
                        await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = mallcard.MallID, UserID = mallcard.UID, Act = act });
                        /*var douyinUserSnsInfo = await douyinUserSNSInfoRepo.GetAsync(x => x.UserID == mallcard.UID && x.Status == Status.Normal);
                        if (request.Status == Status.Freezed && douyinUserSnsInfo != null)
                        {
                            var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.DouyinByLaike);
                            await observer.MallCardUpdate(new MallCardNotifyRequest() { MallID = request.MallID, UserID = mallcard.UID, Act = 3, SNSType = SNSType.DouyinByLaike });
                        }*/
                    }
                    catch { }
                }
            }
            return res;
        }

        /// <summary>
        /// 更新线上会员卡等级数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateOnlineMallCard(UpdateOnlineMallCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || string.IsNullOrEmpty(request.RefID_get) || string.IsNullOrEmpty(request.BeforeGradeID) || string.IsNullOrEmpty(request.AfterGradeID) || request.GradeChangeTime <= DateTime.MinValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.AfterGradeID && t.Status == Mall.Enum.Status.Normal);
            if (memecc == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID_get && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
            var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);

            if (memecc != null && ((int)memecc.CardLevel != (int)mallCardCardLevel))
            {
                //记录变更日志
                //生成升级记录

                var graderecord = new GradeRecord();

                graderecord.CardTypeBeforeID = mallcard.CardTypeID.Value;
                graderecord.TitleBefore = mallcard.CardTitle;
                graderecord.CardTypeAfterID = memecc.ID;
                graderecord.TitleAfter = memecc.Title;
                graderecord.CardNo = mallcard.CardNo;
                graderecord.MallCardID = mallcard.ID;
                graderecord.MallID = mallcard.MallID;
                graderecord.TriggerMallID = mallcard.MallID;
                graderecord.Mobile = mallcard.Mobile;
                graderecord.UserID = mallcard.UID;
                graderecord.GradeChangeRuleID = request.GradeChangeRuleID;
                graderecord.GradeChangeType = request.GradeChangeType;
                //graderecord.ConsumeBonusID = consumeBonusID.Value;
                if ((int)memecc.CardLevel > (int)mallCardCardLevel)
                {
                    graderecord.GradeType = GradeType.Upgrade;
                }
                else
                {
                    graderecord.GradeType = GradeType.Degrade;
                }
                graderecord.Bonus = mallcard.TotalBonus;
                graderecord.CreateTime = request.GradeChangeTime;
                graderecord.Remark = request.Desc;

                //升级
                await gradeRecordRepo.InsertAsync(graderecord);


                var originalCard = mallcard.CardTitle;
                //mallcard.CardLevel = memecc.CardLevel;
                mallcard.CardTypeID = memecc.ID;
                mallcard.CardTitle = memecc.Title;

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
                        if (item.IncludeAllCardConfig || item.MemberCardConfigs != null && item.MemberCardConfigs.Count > 0 && item.MemberCardConfigs.Any(t => t.CardConfigId == graderecord.CardTypeAfterID))
                        {
                            privilegeStr += item.Title + ";";
                        }
                    }
                    privilegeStr = privilegeStr.Length > 0 ? privilegeStr.Substring(0, privilegeStr.Length - 1) : privilegeStr;
                }

                #region 消息中心推送2.0
                try
                {
                    //推送消息
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("right", privilegeStr);
                    parameters.Add("changeTime", string.Format("{0:F}", request.GradeChangeTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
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
                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion
                var mallobj = await mallRepo.GetAsync(g => g.ID == mallcard.MallID && g.Status == Status.Normal);
                if (mallobj == null)
                {
                    res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                    res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                    return res;
                }
                //会员池
                List<long> listMallIdList = new List<long>();
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    listMallIdList = userBusinessBonusPool.IDList;
                }
                //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });

                //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();

                //集团商场关联升级
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallcard.MallID));
                //if (projectconfig != null && projectconfig.IsGroupMember)
                if (listMallIdList != null && listMallIdList.Count > 1)
                {
                    foreach (var mid in listMallIdList)
                    {
                        var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mid && t.CardLevel == mallCardCardLevel && t.Status == Mall.Enum.Status.Normal);
                        if (membercardconfig != null)
                        {
                            UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                            update = MallCardRepo.Update.Set("CardTypeID", membercardconfig.ID)
                                .Set("CardTitle", membercardconfig.Title)
                                //.Set("CardLevel", membercardconfig.CardLevel)
                                .Set("UpdateTime", request.GradeChangeTime);
                            //.Set("RefID", mallcard.RefID)
                            //.Set("CardNo", mallcard.CardNo)
                            //.Set("Bonus", mallcard.Bonus);
                            await mallcardRepo.UpdateOneAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal, update);
                        }
                    }
                }
                else
                {
                    await mallcardRepo.UpdateOneAsync(t => t.ID == mallcard.ID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal, MallCardRepo.Update.Set(t => t.CardTypeID, memecc.ID).Set(t => t.CardTitle, memecc.Title).Set(t => t.UpdateTime, request.GradeChangeTime));
                }

                //等级变更事件埋点
                try
                {
                    ClientUser.MQ.Model.MQGradeChange mqGrade = new ClientUser.MQ.Model.MQGradeChange()
                    {
                        EventID = graderecord.ID,
                        MallID = mallcard.MallID,
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        GradeType = graderecord.GradeType,
                        CardTypeBeforeID = graderecord.CardTypeBeforeID,
                        TitleBefore = graderecord.TitleBefore,
                        CardTypeAfterID = memecc.ID,
                        TitleAfter = memecc.Title,
                        CreateTime = request.GradeChangeTime,
                        Desc = request.Desc,
                        GradeChangeType = GradeChangeType.AutoGrade,
                        TriggerMallID = mallcard.MallID,
                    };
                    GradeChangePub.Pub(mqGrade);
                    //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqGrade), "user.gradechange", "user");
                }
                catch (Exception ex)
                {

                }
            }
            return res;
        }

        /// <summary>
        /// 批量获取会员信息(消息中心，支付中心)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchMallCardResponse> GetBatchMallCard(GetBatchMallCardRequest request)
        {
            GetBatchMallCardResponse res = new GetBatchMallCardResponse();
            res.Data = new List<GetBatchMallCardCModel>();
            if (request == null || ((request.UserIDList == null || request.UserIDList.Count == 0) && (request.CardTypeIDList == null || request.CardTypeIDList.Count == 0)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserIDList = request.UserIDList.Distinct().ToList();
            request.UserIDList.Remove(0);
            var list = await mallcardRepo.GetBatchMallCard(request.CardTypeIDList, request.UserIDList, request.MallID, request.Gender, request.StartTime, request.EndTime, request.Status, request.IsBindUser);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    item.Gender = item.Gender.HasValue ? item.Gender : Mall.Enum.GenderType.Unknown;
                    res.Data.Add(new GetBatchMallCardCModel() { UID = item.UID, MallID = item.MallID, CardTypeID = item.CardTypeID });
                }
                //res.Data = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.MallCard>, List<MallCardCModel>>(list);
            }

            return res;
        }

        /// <summary>
        /// 批量获取分页会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchMallCardResponse> GetBatchPagingMallCard(GetBatchPagingMallCardRequest request)
        {
            GetBatchMallCardResponse res = new GetBatchMallCardResponse();
            res.Data = new List<GetBatchMallCardCModel>();
            if (request == null || request.MallID <= 0 || request.CardTypeIDList == null || request.CardTypeIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var list = await mallcardRepo.GetBatchPagingMallCard(request.CardTypeIDList, request.MallID, request.PageSize, request.UserID);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    item.Gender = item.Gender.HasValue ? item.Gender : Mall.Enum.GenderType.Unknown;
                    res.Data.Add(new GetBatchMallCardCModel() { UID = item.UID, MallID = item.MallID, CardTypeID = item.CardTypeID });
                }
                //res.Data = //ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.MallCard>, List<MallCardCModel>>(list);
            }

            return res;
        }

        /// <summary>
        /// 支付宝付费会员绑定Mallcoo会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> BindAliPayVipMember(AliPayVipMemberRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.MerchantPartnerID) || string.IsNullOrEmpty(request.UserID)
               || string.IsNullOrEmpty(request.BizCardNo) || string.IsNullOrEmpty(request.TemplateID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //var vipMember = await aliPayVipMemberRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Mall.Enum.Status.Normal);
            var vipMember = await aliPayVipMemberRepo.GetAsync(t => t.MallID == request.MallID && t.AliPayUserID == request.UserID && t.Status == Mall.Enum.Status.Normal);
            if (vipMember == null)
            {
                if (string.IsNullOrEmpty(request.Mobile))
                {
                    var obj = new Entity.AliPay.AliPayVipMember()
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile,
                        CardNo = "",
                        UserID = 0,
                        MerchantPartnerID = request.MerchantPartnerID,
                        AliPayUserID = request.UserID,
                        AliPayUserName = request.UserName,
                        Sex = request.Sex,
                        AliPayCardNo = request.BizCardNo,
                        TemplateID = request.TemplateID,
                        Birthday = request.Birthday
                    };

                    await aliPayVipMemberRepo.InsertAsync(obj);

                    return res;
                }

                var mallCardRes = await GetMallCard(new MallCardGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                });
                if (mallCardRes.Code != CodeEnum.Success.GetValue() && mallCardRes.Code != CodeEnum.MallCardIsNull.GetValue())
                {
                    if (mallCardRes.Data != null && mallCardRes.Data.MallID > 0 && mallCardRes.Data.UID > 0)
                    {
                        var obj = new Entity.AliPay.AliPayVipMember()
                        {
                            MallID = mallCardRes.Data.MallID,
                            Mobile = mallCardRes.Data.Mobile,
                            CardNo = mallCardRes.Data.CardNo,
                            UserID = mallCardRes.Data.UID,
                            MerchantPartnerID = request.MerchantPartnerID,
                            AliPayUserID = request.UserID,
                            AliPayUserName = request.UserName,
                            AliPayCardNo = request.BizCardNo,
                            TemplateID = request.TemplateID,
                            Birthday = request.Birthday,
                            Sex = request.Sex,
                            Desc = mallCardRes.Message
                        };

                        await aliPayVipMemberRepo.InsertAsync(obj);
                    }
                    else
                    {
                        var obj = new Entity.AliPay.AliPayVipMember()
                        {
                            MallID = request.MallID,
                            Mobile = request.Mobile,
                            CardNo = "",
                            UserID = 0,
                            MerchantPartnerID = request.MerchantPartnerID,
                            AliPayUserID = request.UserID,
                            AliPayUserName = request.UserName,
                            Sex = request.Sex,
                            AliPayCardNo = request.BizCardNo,
                            TemplateID = request.TemplateID,
                            Birthday = request.Birthday,
                            Desc = mallCardRes.Message
                        };

                        await aliPayVipMemberRepo.InsertAsync(obj);
                    }

                    return res;

                    //res.Code = mallCardRes.Code;
                    //res.Message = mallCardRes.Message;
                    //return res;
                }

                if (mallCardRes.Data == null || (mallCardRes.Data.MallID == 0 && mallCardRes.Data.UID == 0))
                {
                    var userInfo = "{";
                    if (!string.IsNullOrEmpty(request.UserName))
                    {
                        userInfo = userInfo + string.Format("\"{0}\":\"{1}\"", "UserName", request.UserName);
                    }

                    if (request.Sex.HasValue)
                    {
                        if (userInfo.Length > 10)
                        {
                            userInfo = userInfo + string.Format(",\"{0}\":\"{1}\"", "Gender", request.Sex.Value);
                        }
                        else
                        {
                            userInfo = userInfo + string.Format("\"{0}\":\"{1}\"", "Gender", request.Sex.Value);
                        }
                    }

                    if (request.Birthday.HasValue && request.Birthday.Value > DateTime.MinValue)
                    {
                        if (userInfo.Length > 10)
                        {
                            userInfo = userInfo + string.Format(",\"{0}\":\"{1}\"", "Birthday", request.Birthday.Value.ToLocalTime().ToString("yyyy-MM-dd"));
                        }
                        else
                        {
                            userInfo = userInfo + string.Format("\"{0}\":\"{1}\"", "Birthday", request.Birthday.Value.ToLocalTime().ToString("yyyy-MM-dd"));
                        }
                    }

                    userInfo = userInfo + "}";
                    var postRes = await PostMallCard(new MallCardPostRequestV2()
                    {
                        MallCardPostCModel = new MallCardPostCModel()
                        {
                            MallID = request.MallID,
                            Mobile = request.Mobile,
                            DataSource = Mall.Enum.DataSource.AliPay
                        },
                        UserInfo = userInfo.Length > 10 ? userInfo : ""
                    });

                    if (postRes.Code != CodeEnum.Success.GetValue())
                    {
                        if (postRes.Data != null)
                        {
                            var obj = new Entity.AliPay.AliPayVipMember()
                            {
                                MallID = postRes.Data.MallID,
                                Mobile = request.Mobile,
                                CardNo = "",
                                UserID = postRes.Data.UID,
                                MerchantPartnerID = request.MerchantPartnerID,
                                AliPayUserID = request.UserID,
                                AliPayUserName = request.UserName,
                                Sex = request.Sex,
                                AliPayCardNo = request.BizCardNo,
                                TemplateID = request.TemplateID,
                                Birthday = request.Birthday,
                                Desc = postRes.Message
                            };

                            await aliPayVipMemberRepo.InsertAsync(obj);
                        }
                        else
                        {
                            var obj = new Entity.AliPay.AliPayVipMember()
                            {
                                MallID = request.MallID,
                                Mobile = request.Mobile,
                                CardNo = "",
                                UserID = 0,
                                MerchantPartnerID = request.MerchantPartnerID,
                                AliPayUserID = request.UserID,
                                AliPayUserName = request.UserName,
                                Sex = request.Sex,
                                AliPayCardNo = request.BizCardNo,
                                TemplateID = request.TemplateID,
                                Birthday = request.Birthday,
                                Desc = postRes.Message
                            };

                            await aliPayVipMemberRepo.InsertAsync(obj);
                        }

                        //res.Code = postRes.Code;
                        //res.Message = postRes.Message;
                        return res;
                    }

                    if (postRes.Data != null)
                    {
                        var obj = new Entity.AliPay.AliPayVipMember()
                        {
                            MallID = postRes.Data.MallID,
                            Mobile = request.Mobile,
                            CardNo = "",
                            UserID = postRes.Data.UID,
                            MerchantPartnerID = request.MerchantPartnerID,
                            AliPayUserID = request.UserID,
                            AliPayUserName = request.UserName,
                            Sex = request.Sex,
                            AliPayCardNo = request.BizCardNo,
                            TemplateID = request.TemplateID,
                            Birthday = request.Birthday
                        };

                        await aliPayVipMemberRepo.InsertAsync(obj);
                    }
                }
                else
                {
                    var obj = new Entity.AliPay.AliPayVipMember()
                    {
                        MallID = mallCardRes.Data.MallID,
                        Mobile = mallCardRes.Data.Mobile,
                        CardNo = mallCardRes.Data.CardNo,
                        UserID = mallCardRes.Data.UID,
                        MerchantPartnerID = request.MerchantPartnerID,
                        AliPayUserID = request.UserID,
                        AliPayUserName = request.UserName,
                        AliPayCardNo = request.BizCardNo,
                        TemplateID = request.TemplateID,
                        Birthday = request.Birthday,
                        Sex = request.Sex
                    };

                    await aliPayVipMemberRepo.InsertAsync(obj);
                }
            }
            return res;
        }
        /// <summary>
        /// 绑定Tmall会员
        /// </summary>
        /// <returns></returns>
        public static async Task<BindTmallMemberResponse> BindTmallMember(BindTmallMemberRequest request)
        {
            BindTmallMemberResponse res = new BindTmallMemberResponse();
            res.Data = new AliPayVipMemberModel();
            if (request.MallID == 0 || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
            var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);
            res.Data.Bonus = mallcard.Bonus;
            //res.TaoBao_Nick = request.TaoBao_Nick;
            res.Data.CardTypeID = mallcard.CardTypeID;
            res.Data.CardLevel = mallCardCardLevel;
            res.Data.CardNo = mallcard.CardNo;
            res.Data.CardTitle = mallcard.CardTitle;
            res.Data.Mobile = request.Mobile;

            var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.SNSType == Mall.Enum.SNSType.TMall && t.UserID == mallcard.UID && t.Status == Status.Normal);
            //绑定
            if (request.BindType == 1)
            {
                if (mallcardsns == null)
                {
                    //生成sns会员和mallcard绑定关系
                    var mallcardsnsnew = new MallCardSNS() { MallID = request.MallID, RefID = request.TaoBao_Nick, SNSType = Mall.Enum.SNSType.TMall, UserID = mallcard.UID };
                    await mallCardSNSRepo.InsertAsync(mallcardsnsnew);
                    //sns开卡事件推送
                    try
                    {
                        var mqmallcardsns = new MQMallCardSNS()
                        {
                            MallID = request.MallID,
                            CardNo = mallcard.CardNo,
                            CardTitle = mallcard.CardTitle,
                            CardTypeID = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0,
                            CreateTime = DateTime.Now,
                            RefID = request.TaoBao_Nick,
                            SNSType = Mall.Enum.SNSType.TMall,
                            UserID = mallcard.UID,
                            ID = mallcardsnsnew.ID
                        };
                        MallCardSNSPub.Pub(mqmallcardsns);
                        //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqmallcardsns), "usertopic.mallcardsns." + mqmallcardsns.MallID, "usertopic");
                    }
                    catch (Exception ex)
                    {

                    }


                    //完善会员资料
                    var userinfo = new UserInfo();
                    userinfo.UID = mallcard.UID;
                    //生成userinfo
                    var hasuserinfo = await userInfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Status.Normal);
                    if (hasuserinfo != null)
                    {
                        userinfo = hasuserinfo;
                    }

                    //userinfo.MallID = request.UserPostCModel.MallID;

                    //userinfo.ProjectType = user.ProjectType;
                    await UserInfoBusiness.MergeUserInfo(request.MallID, userinfo, request.UserInfo);
                    if (userinfo.ID == 0)
                    {
                        await userInfoRepo.InsertAsync(userinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    }
                    else
                    {
                        await userInfoRepo.UpdateOneAsync(t => t.ID == mallcard.UID, userinfo);
                    }
                }
                else
                {
                    if (mallcardsns.RefID == request.TaoBao_Nick)
                    {
                        res.Code = CodeEnum.SNSUserHasBind.GetValue();
                        res.Message = CodeEnum.SNSUserHasBind.GetDesc();
                        return res;
                    }
                    else
                    {
                        res.Code = CodeEnum.SNSUserBindOther.GetValue();
                        res.Message = CodeEnum.SNSUserBindOther.GetDesc();
                        return res;
                    }
                }
            }
            //解绑
            else if (request.BindType == 2)
            {
                if (mallcardsns != null)
                {
                    await mallCardSNSRepo.UpdateOneAsync(t => t.ID == mallcardsns.ID, MallCardSNSRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
                }
            }

            return res;
        }

        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetGradeRecordResponse> GetGradeRecord(GetGradeRecordRequest request)
        {
            GetGradeRecordResponse res = new GetGradeRecordResponse();
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetGradeRecord(request.MallID, request.UserID);
            return res;
        }

        #region {获取动态会员码}
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetDynamicMemberNoResponse> GetDynamicMemberNo(GetDynamicMemberNoRequest request)
        {
            GetDynamicMemberNoResponse res = new GetDynamicMemberNoResponse();
            res.Data = string.Empty;
            #region {参数验证}
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            #endregion

            var mall = await mallRego.GetAsync(t => t.ID == request.MallID && t.Status == Mc.Mall.Enum.Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }
            //获取会员卡配置
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.MallCardSettingIsError.GetValue();
                res.Message = CodeEnum.MallCardSettingIsError.GetDesc();
                return res;
            }
            //不是动态会员码配置直接返回空
            if (mallcardsetting.CodeDisplayMode != CodeDisplayMode.DynamicMemberNo)
            {
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            //获取会员信息
            var mallcard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            //用户与动态会员码关系Cache(10秒过期防刷)
            var userDynamicMemberNo = await UserDynamicMemberNoCache.Instance.GetAsync(request.UserID);
            if (!string.IsNullOrWhiteSpace(userDynamicMemberNo))
            {
                res.Data = userDynamicMemberNo;
                return res;
            }

            ///获取动态会员码自增ID
            var incID = await autoIncrementedRepo.GetIncValue(0, "DynamicMemberNo", "IncID", 1, 1);
            //获取唯一编码
            var vCodeRes = await Mc.UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetUniqueCodeByIDsAsync(UniqueCode.Client.UCodeType.User_DynamicMemberNo, new List<long> { incID }, UniqueCode.ServiceModel.UCodeCategory.Num10);
            if (vCodeRes == null || vCodeRes.Code != UniqueCode.Code.CodeEnum.Success)
            {
                return res;
            }

            if (vCodeRes.Data == null || !vCodeRes.Data.ContainsKey(incID) || string.IsNullOrWhiteSpace(vCodeRes.Data[incID]))
            {
                return res;
            }
            var dynamicMemberNo = string.Format("vic{0}", vCodeRes.Data[incID].Trim());
            //写入Redis
            ///用户ID与动态会员码关系
            await UserDynamicMemberNoCache.Instance.SetAsync(request.UserID, dynamicMemberNo);
            ///会员卡号与动态会员码关系
            await CardNoDynamicMemberNoCache.Instance.SetAsync(dynamicMemberNo, mallcard.CardNo);
            res.Data = dynamicMemberNo;

            return res;
        }
        #endregion

        /// <summary>
        /// 获取会员与第三方SNS平台关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardSNSResponse> GetMallCardSNS(GetMallCardSNSRequest request)
        {
            GetMallCardSNSResponse res = new GetMallCardSNSResponse();
            if (request == null || request.MallID == 0 || request.UserID == 0 || request.SNSType == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //查询会员信息
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            //查询会员与第三方SNS平台关联
            var mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.SNSType == request.SNSType && t.Status == Status.Normal);
            if (mallCardSNS == null && request.SNSType == SNSType.AliPay)
                mallCardSNS = await ThirdPartAgentOnline.AliPayGroupCardCoordinator.TryRestoreAsync(request.MallID, request.UserID);
            if (mallCardSNS != null)
            {
                res.Data = new MallCardSNSCModel();
                res.Data = ModelConverter.ConvertObject<MallCardSNS, MallCardSNSCModel>(mallCardSNS);
            }

            return res;
        }

        /// <summary>
        /// 获取会员信息-根据动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardByDynamicNoResponse> GetMallCardByDynamicMemberNo(GetMallCardByDynamicNoRequest request)
        {
            GetMallCardByDynamicNoResponse res = new GetMallCardByDynamicNoResponse();
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.DynamicMemberNo))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //根据传入的动态会员码匹配会员卡号返回
            var mallCardNo = await CardNoDynamicMemberNoCache.Instance.GetAsync(request.DynamicMemberNo);

            if (string.IsNullOrEmpty(mallCardNo))
            {
                res.Code = CodeEnum.DynamicMemberNoIsNull.GetValue();
                res.Message = CodeEnum.DynamicMemberNoIsNull.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, cardNo: mallCardNo);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            MemberCardConfig memberCardConfig = null;

            if (mallCard.CardTypeID.HasValue)
            {
                memberCardConfig = await userContext.GetMemberCardConfig(mallCard.CardTypeID.Value);
            }
            mallCard.Gender = mallCard.Gender.HasValue ? mallCard.Gender : Mall.Enum.GenderType.Female;

            var mallCardCModel = ModelConverter.ConvertObject<Mc.ClientUser.Entity.MallCard, MallCardCModel>(mallCard);
            if (memberCardConfig != null)
            {
                mallCardCModel.CardPhoto = memberCardConfig.Photo;
                mallCardCModel.CardTitle = memberCardConfig.Title;
                mallCardCModel.CardLevel = memberCardConfig.CardLevel;
            }
            //积分处理
            mallCardCModel.Bonus = Math.Round(value: mallCardCModel.Bonus, digits: 2, mode: MidpointRounding.AwayFromZero);

            //获取条形码二维码
            var codeModel = await userContext.GetCode(request.MallID, mallCard.CardNo, mallCard.Mobile, mallCard.RefID, mallCard.UID);
            if (codeModel != null)
            {
                mallCardCModel.QrCode = codeModel.QrCode;
                mallCardCModel.BarCode = codeModel.BarCode;
                mallCardCModel.RefreshTime = codeModel.RefreshTime;
                mallCardCModel.VerificationCode = codeModel.VerificationCode;
            }

            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallCardSetting != null)
            {
                mallCardCModel.IsCardAutoUpgrade = mallCardSetting.IsCardAutoUpgrade || mallCardSetting.IsCardAutoDegrade ? true : false;
            }

            res.Data = mallCardCModel;
            return res;
        }

        /// <summary>
        /// 获取异步开卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetAsyncOpenCardResponse> GetAsyncOpenCard(GetAsyncOpenCardRequest request)
        {
            GetAsyncOpenCardResponse res = new GetAsyncOpenCardResponse();
            if (request == null
                || request.MallID <= 0
                || (request.UserID <= 0 && string.IsNullOrEmpty(request.Mobile)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            AddMember addMember = null;
            if (request.UserID > 0)
            {
                addMember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Normal);
            }
            else if (!string.IsNullOrEmpty(request.Mobile))
            {
                addMember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.Status == Status.Normal);
            }

            if (addMember != null)
            {
                res.Data = new AsyncOpenCardCModel();
                res.Data = ModelConverter.ConvertObject<AddMember, AsyncOpenCardCModel>(addMember);
                res.Data.UserID = addMember.UID;
            }
            return res;
        }

        /// <summary>
        /// 会员注销(暂后台使用)-只注销会员
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> LoginOffMallCard(LoginOffMallCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            #region 参数验证
            if (request == null || request.MallCardID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            #endregion

            //查询会员-非删除状态会员
            var mallCard = await mallcardRepo.GetAsync(t => t.ID == request.MallCardID && t.MallID == request.MallID && t.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardOnlineNotOpened.GetValue();
                res.Message = CodeEnum.MallCardOnlineNotOpened.GetDesc();
                return res;
            }

            //会员处理-冻结状态||会员状态正常&&未绑定用户
            if (mallCard.Status == Status.Freezed || !mallCard.IsBindUser)
            {
                var mallCardCount = await mallcardRepo.CountAsync(t => t.UID == mallCard.UID && t.MallID == request.MallID && t.Status != Status.Deleted);
                if (mallCardCount > 1)
                {
                    //直接删除会员卡
                    await mallcardRepo.FindOneAndUpdateAsync(t => t.ID == mallCard.ID,
                        MallCardRepo.Update.Set(t => t.Status, Status.Deleted)
                        .Set(t => t.LogicID, mallCard.ID)
                        .Set(t => t.UpdateTime, DateTime.Now)
                        .Set(t => t.Updator, "用户主动注销")
                        .Set(t => t.IsLoginOff, true)
                        .Set(t => t.LoginOffTime, DateTime.Now));

                    return res;
                }
            }

            //TODO 注销各个版本CRM的会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var loginOffMallCardRes = await userContext.LoginOffMallCardOnly(mallCard, UserLoginOffType.LoginOff.GetValue(), UserLoginOffWays.Mp, request.Remarks, request.OperatorID,request.Operator);
            if (!loginOffMallCardRes)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "注销crm会员失败";
                return res;
            }
            //根据会员注销日志推送事件（受限于userContext所属项目无法引用推送时间的项目）
            var logs =await memberLoginOffHistoryRepo.GetListAsync(x=>x.UserID==mallCard.UID && x.Status == Status.Normal && x.IsPubMQ==false,readPreference:ReadPreference.PrimaryPreferred);
            if (logs.Count() > 0)
            {
                foreach (var log in logs)
                {
                    #region 会员注销发布订阅
                    try
                    {
                        Mc.ClientUser.MQ.Model.MQMallCardLogOff mqMallCardLO = new MQ.Model.MQMallCardLogOff()
                        {
                            MallID = log.MallID,
                            UserID = log.UserID,
                            Mobile = log.Mobile,
                            MallCardID=log.MallCardID,
                            CardNo = log.MallCardNo,
                            RefID = log.MallCardRefID,
                            CardTypeID=log.CardTypeID,
                            CardTitle=log.CardTitle,
                            LoginOffWays=log.LoginOffWays,
                            Remarks=log.Remarks,
                            UpdatorID = log.UpdatorID,
                            Updator = log.Updator,
                            CreateTime = log.UpdateTime
                        };
                        MallCardLogOffPub.Pub(mqMallCardLO);
                    }
                    catch
                    { }

                    #endregion
                }

                //批量更新IsPubMQ=true
                await memberLoginOffHistoryRepo.UpdateManyAsync(x => x.UserID == mallCard.UID && x.Status == Status.Normal && x.IsPubMQ == false,
                     MemberLoginOffHistoryRepo.Update.Set(t => t.IsPubMQ, true)
                     .Set(t => t.UpdateTime, DateTime.Now));
            }

            return res;
        }

        /// <summary>
        /// 获取会员最近一次等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetLastGradeRecordResponse> GetLastGradeRecord(GetGradeRecordRequest request)
        {
            GetLastGradeRecordResponse res = new GetLastGradeRecordResponse();
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            var crmType = await userContext.CRMType(request.MallID);
            if (crmType != 2)
            {
                res = await userContext.GetLastGradeRecord(request.MallID, request.UserID);
                return res;
            }

            var gradeRecord = await gradeRecordRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && !t.IsCreatCard && !t.IsRecalculateCreate, sortExp: t => t.CreateTime, sortType: SortType.Descending);
            if (gradeRecord != null)
            {
                res.Data = new GradeRecordCModel
                {
                    CardNo = gradeRecord.CardNo,
                    UserID = gradeRecord.UserID,
                    MallCardID = gradeRecord.MallCardID,
                    ConsumeBonusID = gradeRecord.ConsumeBonusID,
                    Mobile = gradeRecord.Mobile,
                    GradeType = gradeRecord.GradeType,
                    TitleAfter = gradeRecord.TitleAfter,
                    CardTypeAfterID = gradeRecord.CardTypeAfterID,
                    TitleBefore = gradeRecord.TitleBefore,
                    CardTypeBeforeID = gradeRecord.CardTypeBeforeID,
                    IsHandadjustment = gradeRecord.IsHandadjustment,
                    Bonus = gradeRecord.Bonus,
                    CreateTime = gradeRecord.CreateTime,
                    Remark = gradeRecord.Remark,
                    GradeChangeRuleID = gradeRecord.GradeChangeRuleID,
                    GradeChangeType = gradeRecord.GradeChangeType
                };
            }

            return res;
        }

        /// <summary>
        /// 根据手机号获取对应商场的用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardUserIDResponse> GetUserIDAsync(GetMallCardUserIDRequest request)
        {
            var response = new GetMallCardUserIDResponse()
            {
                Data = new List<GetMallCardUserIDCModel>()
            };

            if (request.IsInvalid())
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            var mallCards = await mallcardRepo.GetListAsync(x => x.Mobile == request.Mobile && request.MallIds.Contains(x.MallID) && x.Status == Status.Normal,
                includeFieldExp: x => new { x.ID, x.MallID, x.UID });
            if (mallCards.Any())
            {
                response.Data = mallCards.Select(x => new GetMallCardUserIDCModel()
                {
                    MallID = x.MallID,
                    UserID = x.UID
                })
                    .OrderBy(x => x.MallID)
                    .ToList();
            }

            return response;
        }

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetUserInfoChangeHistoryResponse> GetUserInfoChangeHistory(GetUserInfoChangeHistoryRequest request)
        {
            Service.ContractModel.GetUserInfoChangeHistoryResponse res = new Service.ContractModel.GetUserInfoChangeHistoryResponse();
            if (request == null
                || request.UserID <= 0
                || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
           /* var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                return res;
            }*/

            var mallCard = await mallcardRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UserID && x.Status != Status.Deleted && x.IsBindUser == true);
            if (mallCard == null)
            {
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetUserInfoChangeHistory(request.MallID, request.UserID, mallCard.RefID, request.ModifySource, request.CreateStartTime, request.CreateEndTime, request.PageIndex, request.PageSize);
            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetUserInfoChangeItemsResponse> GetUserInfoChangeItems(GetUserInfoChangeItemsRequest request)
        {
            Service.ContractModel.GetUserInfoChangeItemsResponse res = new Service.ContractModel.GetUserInfoChangeItemsResponse();
            if (request == null
                || request.UserID <= 0
                || request.MallID <= 0
                ||request.HistoryID<=0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                return res;
            }

            res = await userContext.GetUserInfoChangeItems(request.MallID, request.UserID, mallCard.RefID, request.HistoryID, request.PageIndex, request.PageSize);
            return res;
        }

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetGradeCommentConfigResponse> GetGradeCommentConfig(GetGradeCommentConfigRequest request)
        {
            Service.ContractModel.GetGradeCommentConfigResponse res = new Service.ContractModel.GetGradeCommentConfigResponse();
            if (request == null
                || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetGradeCommentConfig(request.MallID);
            return res;
        }


        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetConsBonusSumBatchResponse> GetConsBonusSumBatch(GetConsBonusSumBatchRequest request)
        {
            Service.ContractModel.GetConsBonusSumBatchResponse res = new Service.ContractModel.GetConsBonusSumBatchResponse();
            if (request == null
                || request.MallID <= 0 || request.UserIDList==null || request.UserIDList.Count<=0 || request.UserIDList.Count>20)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetConsBonusSumBatch(request.MallID,request.UserIDList);
            return res;
        }

        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetConsumeAmonutSumResponse> GetConsumeAmonutSum(GetConsumeAmonutSumRequest request)
        {
            Service.ContractModel.GetConsumeAmonutSumResponse res = new Service.ContractModel.GetConsumeAmonutSumResponse();
            if (request == null
                || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetConsumeAmonutSum(request.MallID, request.UserID, request.Year);
            return res;
        }

        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetZsskHuiDouListResponse> ZsskGetHuiDouList(GetZsskHuiDouListRequest request)
        {
            Service.ContractModel.GetZsskHuiDouListResponse res = new Service.ContractModel.GetZsskHuiDouListResponse();
            if (request == null
                || request.UserID <= 0
                || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                return res;
            }

            res = await userContext.ZsskGetHuiDouList(request.MallID, request.UserID,request.StartTime,request.EndTime, request.PageIndex, request.PageSize);
            return res;
        }

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetail(GetZsskHuiDouDetailRequest request)
        {
            Service.ContractModel.GetZsskHuiDouDetailResponse res = new Service.ContractModel.GetZsskHuiDouDetailResponse();
            if (request == null
                || request.UserID <= 0
                || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                return res;
            }

            res = await userContext.ZsskGetHuiDouDetail(request.MallID, request.UserID, request.TransID, request.TransType);
            return res;
        }

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailList(GetCrmUserBonusDetailListRequest request)
        {
            Service.ContractModel.GetCrmUserBonusDetailListResponse res = new Service.ContractModel.GetCrmUserBonusDetailListResponse();
            if (request == null
                || request.UserID <= 0
                || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, request.UserID);
            if (mallCard == null)
            {
                return res;
            }

            res = await userContext.GetCrmUserBonusDetailList(request.MallID, request.UserID);
            return res;
        }
        #endregion

        public static async Task<MallCardGetForOpenResponse> GetMallCardForOpenAsync(MallCardGetForOpenRequest request)
        {
            var response = new MallCardGetForOpenResponse();
            
            // 获取开放平台开发者公私密钥
            var (publicKey, privateKey) = await OpenPlatformServiceClient.GetInstance.GetAppSecretInfoAsync(request.AppID);
            if (string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(privateKey))
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "参数错误：授权信息获取失败";
                return response;
            }

            publicKey = publicKey.Length < 16 ? publicKey.PadRight(16, '0') : publicKey.Substring(0, 16);
            privateKey = privateKey.Length < 32 ? privateKey.PadRight(32, '0') : privateKey.Substring(0, 32);

            var spec = new MallCardGetRequest
            {
                MallID = request.MallID
            };
            if (!string.IsNullOrWhiteSpace(request.EncryptedMobile))
            {
                spec.Mobile = Common.AesDecrypt(request.EncryptedMobile, privateKey, publicKey);
            }
            else if (!string.IsNullOrWhiteSpace(request.Ticket))
            {
                request.Ticket = Encoding.UTF8.GetString(Convert.FromBase64String(request.Ticket));
                spec.UserID = await UserTicketCache.Instance.GetAsync(request.Ticket, request.MallID);
            }

            if (string.IsNullOrWhiteSpace(spec.Mobile) && spec.UserID < 1)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "参数错误";
                return response;
            }

            var mallCard = await GetMallCard(spec);
            if (mallCard == null)
            {
                response.Code = CodeEnum.UserIsNull.GetValue();
                response.Message = CodeEnum.UserIsNull.GetDesc();
                return response;
            }

            if (mallCard.Code != CodeEnum.Success.GetValue() || mallCard.Data == null)
            {
                response.Code = mallCard.Code;
                response.Message = mallCard.Message;
                return response;
            }

            var userInfo = await UserService.GetUserSimple(new UserGetRequest()
            {
                UID = mallCard.Data.UID,
                MallID = mallCard.Data.MallID,
            });

            var wxMiniOpenId = string.Empty;
            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallCard.Data.UID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
            if (userSnsInfo != null)
            {
                var wxMiniOpenIdInfo = await wXOpenidAndMimiRepo.GetAsync(t => t.OpenID == userSnsInfo.OauthID && t.MallID == userSnsInfo.MallID && t.Status == Status.Normal);
                if (wxMiniOpenIdInfo != null)
                {
                    wxMiniOpenId = wxMiniOpenIdInfo.MiniOpenID;
                }
            }

            response.Data = new MallCardForOpenModel
            {
                ID = mallCard.Data.ID,
                UID = mallCard.Data.UID,
                Bonus = mallCard.Data.Bonus,
                MallID = mallCard.Data.MallID,
                CardNo = mallCard.Data.CardNo,
                Avatar = userInfo?.Data?.Avatar ?? string.Empty,
                NickName = userInfo?.Data?.NickName ?? string.Empty,
                CardLevel = mallCard.Data.CardLevel,
                CardTitle = mallCard.Data.CardTitle,
                CardTypeID = mallCard.Data.CardTypeID,
                WxMiniOpenId = wxMiniOpenId,
                EncryptedMobile = Common.AesEncrypt(mallCard.Data.Mobile, privateKey, publicKey),
            };
            
            return response;
        }

        /// <summary>
        /// 会员信息查询（成都IFS定制）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardGetInfoResponse> GetMallCardInfo(MallCardGetInfoRequest request)
        {
            var res = new MallCardGetInfoResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.UserID <= 0 && string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.CardNo)
                && string.IsNullOrEmpty(request.WXOpenID) && string.IsNullOrEmpty(request.OpenUserID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            try
            {
                var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
                Mc.Mall.Entity.User user = null;
                // 仅微信 OpenID 这条路径已经取出 SNS，后面直接复用，不再查一次
                string wxOpenIdFromQuery = null;
                if (request.UserID > 0)
                {
                    user = await userContext.GetUser(request.MallID, request.UserID);
                }
                else if (!string.IsNullOrEmpty(request.Mobile))
                {
                    //手机号为第一优先级，查不到时其它入参不做补充查询
                    user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
                }
                else if (!string.IsNullOrEmpty(request.CardNo))
                {
                    //根据会员卡号查询（参考会员客服台 MemberSearchResultView，冻结也可以查询）
                    var mallCard = await mallcardRepo.GetAsync(x => x.MallID == request.MallID && x.CardNo == request.CardNo && x.Status != Status.Deleted && x.IsBindUser == true);
                    if (mallCard != null && mallCard.ID > 0)
                    {
                        user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                    }
                }
                else if (!string.IsNullOrEmpty(request.WXOpenID))
                {
                    //根据微信公众号OpenID查询（参考会员客服台 PlatFormSearchResultView）
                    var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.WXOpenID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                    if (userSnsInfo != null)
                    {
                        wxOpenIdFromQuery = userSnsInfo.OauthID;
                        user = await userRepo.GetAsync(x => x.ID == userSnsInfo.UserID && x.Status != Status.Deleted);
                    }
                }
                else
                {
                    //OpenUserID（开放平台唯一ID）用户中心不存储，调开放平台open2接口换UserID后查询
                    var openUser = await OpenUserServiceClient.GetInstance.GetUserIdByOpenUserIdAsync(new OpenUserIdGetRequest { OpenUserId = request.OpenUserID });
                    if (openUser != null && openUser.UserID > 0)
                    {
                        user = await userContext.GetUser(request.MallID, openUser.UserID);
                    }
                }
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }

                var userinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID);
                var mallcard = await userContext.GetMallCard(request.MallID, user.ID, isrealBonus: true);
                var mobile = (user.Mobile != null && user.Mobile.StartsWith("Phone")) ? "" : user.Mobile;

                var data = new MallCardGetInfoCModel
                {
                    UserName = userinfo == null ? "" : userinfo.UserName,
                    Gender = userinfo == null || userinfo.Gender == null ? 0 : (int)userinfo.Gender,
                    OpenUserID = string.IsNullOrEmpty(request.OpenUserID) ? "" : request.OpenUserID,
                    Mobile = mobile,
                    InternationalMobileCode = GetInternationalMobileCode(mobile),
                    WXOpenID = "",
                    CardNo = "",
                    CardTitle = "",
                    Bonus = 0
                };
                if (mallcard != null)
                {
                    data.CardNo = mallcard.CardNo;
                    data.CardTitle = mallcard.CardTitle;
                    data.Bonus = mallcard.Bonus;
                    if (mallcard.CardTypeID.HasValue)
                    {
                        var membercardconfig = await userContext.GetMemberCardConfig(mallcard.CardTypeID.Value);
                        if (membercardconfig != null)
                        {
                            data.CardTitle = membercardconfig.Title;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(wxOpenIdFromQuery))
                {
                    data.WXOpenID = wxOpenIdFromQuery;
                }
                else
                {
                    var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                    if (usersnsinfo != null)
                    {
                        data.WXOpenID = usersnsinfo.OauthID;
                    }
                }
                data.IsProfileComplete = mallcard == null ? false : CheckProfileComplete(data, userinfo);
                if (string.IsNullOrEmpty(data.OpenUserID))
                {
                    data.OpenUserID = await TryGetOpenUserId(request.MallID, user.ID);
                }

                res.Code = CodeEnum.Success.GetValue();
                res.Data = data;
                return res;
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Error($"{ex.Message} | {ex.StackTrace}");
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "未知错误";
                return res;
            }
        }

        /// <summary>
        /// 非中国大陆手机号返回国际区号；大陆号、脱敏号、无法识别时为空。不改写手机号本身。
        /// </summary>
        private static string GetInternationalMobileCode(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return "";
            }
            var detail = MobileUtility.GetMobileDetail(mobile);
            if (detail == null || string.IsNullOrEmpty(detail.Prefix) || detail.Prefix == "86")
            {
                return "";
            }
            return detail.Prefix;
        }

        /// <summary>
        /// 入参未带 OpenUserID 时，用商场和用户 ID 向开放平台补查。失败不影响会员资料返回。
        /// </summary>
        private static async Task<string> TryGetOpenUserId(long mallId, long userId)
        {
            try
            {
                var openUser = await OpenUserServiceClient.GetInstance.GetUserIdByOpenUserIdAsync(new OpenUserIdGetRequest
                {
                    MallId = mallId,
                    UserId = userId
                });
                return openUser == null ? "" : (openUser.OpenUserId ?? "");
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Error($"补查OpenUserID失败 {ex.Message} | {ex.StackTrace}");
                return "";
            }
        }

        /// <summary>
        /// 资料是否完善：固定字段清单（卡号、等级、姓名、手机号、性别、证件类型、证件号码、出生日期、省、市、区）全部有值才返回true
        /// </summary>
        /// <param name="data"></param>
        /// <param name="userinfo"></param>
        /// <returns></returns>
        private static bool CheckProfileComplete(MallCardGetInfoCModel data, UserInfo userinfo)
        {
            if (data == null
                || string.IsNullOrEmpty(data.CardNo)
                || string.IsNullOrEmpty(data.CardTitle)
                || string.IsNullOrEmpty(data.Mobile)
                || string.IsNullOrEmpty(data.UserName))
            {
                return false;
            }
            if (userinfo == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(userinfo.UserName)
                || userinfo.Gender == null
                || userinfo.CredentialsType == CredentialsType.Nil
                || (string.IsNullOrEmpty(userinfo.Credentials) && string.IsNullOrEmpty(userinfo.IDNum))
                || userinfo.Birthday == null)
            {
                return false;
            }
            var province = string.Empty;
            var city = string.Empty;
            var districts = string.Empty;
            if (!string.IsNullOrEmpty(userinfo.ProvincialAreas))
            {
                try
                {
                    var area = Newtonsoft.Json.JsonConvert.DeserializeObject<ProvincialArea>(userinfo.ProvincialAreas);
                    if (area != null)
                    {
                        province = area.Province;
                        city = area.City;
                        districts = area.Districts;
                    }
                }
                catch { }
            }
            #pragma warning disable 618
            if (string.IsNullOrEmpty(province))
            {
                province = userinfo.Province;
            }
            if (string.IsNullOrEmpty(city))
            {
                city = userinfo.City;
            }
            if (string.IsNullOrEmpty(districts))
            {
                districts = userinfo.Districts;
            }
            #pragma warning restore 618
            if (string.IsNullOrEmpty(province) || string.IsNullOrEmpty(city) || string.IsNullOrEmpty(districts))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// UserInfo.ProvincialAreas 省市区域JSON
        /// </summary>
        private class ProvincialArea
        {
            public string Province { get; set; }
            public string City { get; set; }
            public string Districts { get; set; }
        }
    }
}
