using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
//using Mc.MessageCenter.Client.Std;
//using Mc.MessageCenter.Protocol.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.PayCenter.Protocol.Std.Responses;
using MongoDB.Bson;
using MongoDB.Driver;
using RabbitMQ.Client.Framing.Impl;
using RabbitMQ.Client.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
using PromotionOrder = Mc.Mall.ClientApp.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Mall.ClientApp.ActivityEntity.PromotionSign;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动业务数据
    /// </summary>
    public class ActivityService
    {
        #region 仓储 
        private readonly MallService mallService;
        private readonly ActivityRemindService activityRemindService;
        private readonly ActivityPreferentialService preferentialService;
        private readonly ActivityCycleService activityCycleService;
        /// <summary>
        /// 标签
        /// </summary>
        private readonly ActivityInfoRepo activityInfoRepo;
        /// <summary>
        /// 数量限制-周期限制
        /// </summary>
        private readonly ActCycleLimitService actCycleLimitService;
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;

        /// <summary>
        /// 活动报名记录
        /// </summary>
        private readonly PromotionSignRepo promotionSignRepo;

        /// <summary>
        /// 基础数据字典
        /// </summary>
        private readonly BasicDictRepo basicDictRepo;

        /// <summary>
        /// 活动订单
        /// </summary>
        private readonly PromotionOrderRepo activityRepo;

        /// <summary>
        /// 场次信息
        /// </summary>
        private readonly PromotionSessionRepo sessionRepo;

        /// <summary>
        /// 订单log
        /// </summary>
        private readonly PromotionOrderLogRepo orderLogRepo;

        /// <summary>
        /// 退单
        /// </summary>
        private readonly PromotionRefundOrderRepo refundOrderRepo;

        /// <summary>
        /// 退单Log
        /// </summary>
        private readonly PromotionRefundOrderLogRepo refundOrderLogRepo;

        /// <summary>
        /// 活动分类
        /// </summary>
        private readonly PromotionCategoryRepo ptRepo;

        /// <summary>
        /// 任务
        /// </summary>
        private readonly PromotionTaskRepo taskRepo;

        /// <summary>
        /// 用户报名统计
        /// </summary>
        private readonly ActivitySignStatisticsRepo activitySignStatRepo;

        /// <summary>
        /// 失败重试次数
        /// </summary>
        private int tryCount = 3;

        private readonly PromotionSessionRedisRepo proSessionRepo_Redis;
        /// <summary>
        /// 优惠核心
        /// </summary>
        private readonly PromotionResetDiscountTaskRepo promotionDiscountTaskRepo;
        /// <summary>
        /// 活动提醒
        /// </summary>
        private readonly ActivityRemindRepo activityRemindRepo;
        /// <summary>
        /// 券权益
        /// </summary>
        private readonly CouponRightsSetRepo couponRightSetRep;

        private readonly ActivityDiscountRefundRecordRepo discountRefundRecordRepo;
        private readonly CouponUseInfoRepo useCouponReop;
        private readonly ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo;
        private readonly ActNotifyTaskRepo actNotifyTaskRepo;
        private readonly ActCycleLimitUseRecordRepo actCycleLimitUseRecordRepo;

        private readonly ActivityCycleLimitStatisticsRepo activityCycleLimitStatisticsRepo;
        private readonly ActCycleDayLimitService actCycleDayLimitService;
        /// <summary>
        /// 构造
        /// </summary>
        private readonly ActSignRecordRepo actSignRecordRepo;
        /// <summary>
        /// 活动收藏
        /// </summary>
        private readonly ActivityFavoriteRepo activityFavoriteRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityService(MallService mallService, ActivityRemindService activityRemindService,
            ActivityPreferentialService preferentialService, PromotionRepo promotionRepo, PromotionSignRepo promotionSignRepo,
            BasicDictRepo basicDictRepo, PromotionOrderRepo activityRepo, PromotionSessionRepo sessionRepo,
            PromotionOrderLogRepo orderLogRepo, PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo,
            PromotionCategoryRepo ptRepo, PromotionTaskRepo taskRepo, ActivitySignStatisticsRepo activitySignStatRepo,
            PromotionSessionRedisRepo proSessionRepo_Redis, PromotionResetDiscountTaskRepo promotionDiscountTaskRepo,
            ActivityRemindRepo activityRemindRepo, CouponRightsSetRepo couponRightSetRep,
            ActivityDiscountRefundRecordRepo discountRefundRecordRepo, CouponUseInfoRepo useCouponReop,
            ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo, ActivityCycleService activityCycleService,
            ActNotifyTaskRepo actNotifyTaskRepo, ActivityInfoRepo activityInfoRepo, ActCycleLimitService actCycleLimitService, ActCycleLimitUseRecordRepo actCycleLimitUseRecordRepo,
            ActivityCycleLimitStatisticsRepo activityCycleLimitStatisticsRepo, ActCycleDayLimitService actCycleDayLimitService,ActSignRecordRepo actSignRecordRepo,
            ActivityFavoriteRepo activityFavoriteRepo)
        {
            this.mallService = mallService;
            this.activityRemindService = activityRemindService;
            this.preferentialService = preferentialService;
            this.promotionRepo = promotionRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.basicDictRepo = basicDictRepo;
            this.activityRepo = activityRepo;
            this.sessionRepo = sessionRepo;
            this.orderLogRepo = orderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.ptRepo = ptRepo;
            this.taskRepo = taskRepo;
            this.activitySignStatRepo = activitySignStatRepo;
            this.activityRemindRepo = activityRemindRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
            this.promotionDiscountTaskRepo = promotionDiscountTaskRepo;
            this.activityRemindRepo = activityRemindRepo;
            this.couponRightSetRep = couponRightSetRep;
            this.discountRefundRecordRepo = discountRefundRecordRepo;
            this.useCouponReop = useCouponReop;
            this.activityExpiredRrefundTaskRepo = activityExpiredRrefundTaskRepo;
            this.activityCycleService = activityCycleService;
            this.actNotifyTaskRepo = actNotifyTaskRepo;
            this.activityInfoRepo = activityInfoRepo;
            this.actCycleLimitService = actCycleLimitService;
            this.actCycleLimitUseRecordRepo = actCycleLimitUseRecordRepo;
            this.actCycleDayLimitService = actCycleDayLimitService;
            this.activityCycleLimitStatisticsRepo = activityCycleLimitStatisticsRepo;
 			this.actSignRecordRepo = actSignRecordRepo;
            this.activityFavoriteRepo = activityFavoriteRepo;
        }

        #endregion

        #region 判断是否通过身份验证
        private async Task<bool> IsIdentityVerification(long mallId,long actId,long userId,List<string> userCards)
        {
            foreach (var userCard in userCards)
            {
                var order = await activityRepo.UserIdentityIsExists(idcard: userCard, actId: actId, mallId: mallId);
                if (order != null && order.UserID != userId)
                {
                    return false;
                }
            }
            return true;
        }
        #endregion


        #region 活动详细信息

        #region 查询活动详细信息
        /// <summary>
        /// 活动详细信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ActivityResponse> GetActivityDetail(ActivityRequest request, long uid)
        {
            ActivityResponse result = new ActivityResponse();
            result.Data = new ActivityModel();
            result.Data.ProArticleModelList = new List<ActArticleModel>();
            result.Data.IsMallCard = true;

            if (request == null || request.MallID < 1 || request.PromotionID < 1)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            //获取详细
            //var promotionEntity = await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            var promotionEntity = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_promotionRepoGetAsync", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            }, seconds: 60);
            if (promotionEntity == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }

            #region 场次信息
            var sessionList = await sessionRepo.GetSessionList(mallId: promotionEntity.MallID, promotionId: promotionEntity.ID);
            if (sessionList == null || sessionList.Count < 1)
            {
                if (promotionEntity.IsNeedSign)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion
                        
            if (uid == 0)
            {
                result.Data.IsSignUp = false;
            }
            result.Data = GetData(promotionEntity, PromotionDisplayStyle.BigGraphicVerlay, true);

            //登录用户查询是否已收藏当前活动
            if (uid > 0)
            {
                result.Data.IsFavorite = await activityFavoriteRepo.IsFavorited(uid, request.PromotionID, request.MallID);
            }

            result.Data.CategoryID = promotionEntity.CategoryID;
            result.Data.CategoryName = promotionEntity.CategoryName;
            result.Data.SubCategoryID = promotionEntity.SubCategoryID;
            result.Data.SubCategoryName = promotionEntity.SubCategoryName;

            #region 查询付费会员名称
            if (promotionEntity.IsIncludeVipCard)
            {
                var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
                {
                    MallID = request.MallID
                });
                if (vipResponse.Code == 1 && vipResponse.Data != null)
                {
                    result.Data.VipCardName = vipResponse.Data.Name;
                    result.Data.IsIncludeVipCard = promotionEntity.IsIncludeVipCard;
                }
                else
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = vipResponse.Message + "[付费会员]";
                    return result;
                }
            }
            #endregion

            #region 获取最新报名  -- 仅展示使用 缓存2秒
            var newestSignList = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_isNewest_50_GetSignListSimple", async () =>
            {
                return await promotionSignRepo.GetSignListSimple(mallId: request.MallID, promotionId: request.PromotionID, limit: 50, isNewest: true);
            }, seconds: 60);
            if (newestSignList != null && newestSignList.Count > 0)
            {
                var avatarIdList = new List<long>();
                var avatarList = new List<string>();
                foreach (var item in newestSignList)
                {
                    if (avatarIdList.Count ==0 || !avatarIdList.Contains(item.UID))
                    {
                        avatarIdList.Add(item.UID);
                        avatarList.Add(item.Avatar);

                    }
                }
                if (avatarList.Count > 6)
                {
                    result.Data.AvatarList = avatarList.GetRange(0, 6);
                }
                else
                {
                    result.Data.AvatarList = avatarList;
                }
            }
            #endregion

            if (promotionEntity.UsedForType == PromotionUsedForType.Activity)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    result.Data.TotalCountLimit = promotionEntity.TotalCountLimit = int.Parse(promotionEntity.RewardPlanList[0].UseNumber.ToString());
                }
                if (promotionEntity.SessionType == PromotionSessionType.Cycle)
                {
                    #region 周期场次
                    #region 已登录
                    if (uid > 0)
                    {
                        //获取活动是否已经参加  只有在报名记录状态变为正常之后发券成功
                        var signUpModel = await promotionSignRepo.SignUpInfoV2(request.MallID, request.PromotionID, uid);

                        if (signUpModel != null)
                        {
                            result.Data.IsSignUp = true;
                            result.Data.AuditStatus = signUpModel.AuditStatus;
                            result.Data.CouponID = signUpModel.CouponID;
                            result.Data.Vcode = signUpModel.Vcode;
                        }
                        else
                        {
                            result.Data.IsSignUp = false;
                        }

                        if (promotionEntity.IsNeedSign == true && promotionEntity.IsNeedFee == true && promotionEntity.PayType != PromotionPayType.Free)
                        {
                            var sessionID = sessionList[0].ID;
                            var orderModel = await activityRepo.GetOrderBySomeID(mallId: request.MallID, promotionid: request.PromotionID,
                                sessionid: sessionID, userid: uid);
                            if (orderModel != null)
                            {
                                if (promotionEntity.PayType == PromotionPayType.AllBonus)
                                {
                                    result.Data.IsPayMent = orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess ? true : false;
                                }
                                else if (promotionEntity.PayType == PromotionPayType.AllMoney)
                                {
                                    result.Data.IsPayMent = orderModel.PayStatus == PromotionPayState.PaySuccess ? true : false;
                                }
                                else
                                {
                                    if (orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess && orderModel.PayStatus == PromotionPayState.PaySuccess)
                                    {
                                        result.Data.IsPayMent = true;
                                    }
                                    else
                                    {
                                        result.Data.IsPayMent = false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            result.Data.IsPayMent = true;
                        }
                    }
                    #endregion 

                    //报名人数
                    //long signCount = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                    var signCountStr = await HuiLocalCache<string>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_getcountbypidv2", async () =>
                    {
                        var signQuantity = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                        return signQuantity.ToString();
                    }, seconds: 120);
                    var signCount = 0l;
                    Int64.TryParse(signCountStr, out signCount);
                    result.Data.SignCount = signCount;
                    result.Data.RegistrantsQuantity = signCount;

                    if ((promotionEntity.TotalCountLimit.HasValue && promotionEntity.TotalCountLimit.Value > signCount) || promotionEntity.TotalCountLimit.HasValue == false)
                    {
                        result.Data.IsFulled = false;
                    }
                    else
                    {
                        result.Data.IsFulled = true;
                    }
                    #endregion
                }
                else if (promotionEntity.SessionType == PromotionSessionType.Single)
                {
                    #region 单场次
                    #region 已登录
                    if (uid > 0)
                    {
                        //获取活动是否已经参加  只有在报名记录状态变为正常之后发券成功
                        var signUpModel = await promotionSignRepo.SignUpInfoV2(request.MallID, request.PromotionID, uid);

                        if (signUpModel != null)
                        {
                            result.Data.IsSignUp = true;
                            result.Data.AuditStatus = signUpModel.AuditStatus;
                            result.Data.CouponID = signUpModel.CouponID;
                            result.Data.Vcode = signUpModel.Vcode;
                        }
                        else
                        {
                            result.Data.IsSignUp = false;
                        }

                        if (promotionEntity.IsNeedSign == true && promotionEntity.IsNeedFee == true && promotionEntity.PayType != PromotionPayType.Free)
                        {
                            var sessionID = sessionList[0].ID;
                            var orderModel = await activityRepo.GetOrderBySomeID(mallId: request.MallID, promotionid: request.PromotionID,
                                sessionid: sessionID, userid: uid);
                            if (orderModel != null)
                            {
                                if (promotionEntity.PayType == PromotionPayType.AllBonus)
                                {
                                    result.Data.IsPayMent = orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess ? true : false;
                                }
                                else if (promotionEntity.PayType == PromotionPayType.AllMoney)
                                {
                                    result.Data.IsPayMent = orderModel.PayStatus == PromotionPayState.PaySuccess ? true : false;
                                }
                                else
                                {
                                    if (orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess && orderModel.PayStatus == PromotionPayState.PaySuccess)
                                    {
                                        result.Data.IsPayMent = true;
                                    }
                                    else
                                    {
                                        result.Data.IsPayMent = false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            result.Data.IsPayMent = true;
                        }
                    }
                    #endregion 

                    //报名人数
                    //long signCount = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                    var signCountStr = await HuiLocalCache<string>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_getcountbypidv2", async () =>
                    {
                        var signQuantity = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                        return signQuantity.ToString();
                    }, seconds: 120);
                    var signCount = 0l;
                    Int64.TryParse(signCountStr, out signCount);
                    result.Data.SignCount = signCount;
                    result.Data.RegistrantsQuantity = signCount;

                    if ((promotionEntity.TotalCountLimit.HasValue && promotionEntity.TotalCountLimit.Value > signCount) || promotionEntity.TotalCountLimit.HasValue == false)
                    {
                        result.Data.IsFulled = false;
                    }
                    else
                    {
                        result.Data.IsFulled = true;
                    }
                    #endregion
                }
                else if (promotionEntity.SessionType == PromotionSessionType.Multi)
                {
                    #region 多场次
                    if (promotionEntity.IsNeedSign)
                    {
                        //所有未结束场次
                        result.Data.SignCount = result.Data.TotalCountLimit.Value;
                        var sessionNotEndList = sessionList.FindAll(x => x.SessionEndTime > DateTime.Now);
                        if (sessionNotEndList != null && sessionNotEndList.Count > 0)
                        {
                            result.Data.SignCount = Convert.ToInt64(result.Data.TotalCountLimit - sessionNotEndList.Sum(o => o.RemainCount));
                        }
                        // 报名人数
                        //long signCount = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                        var signCountStr = await HuiLocalCache<string>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_getcountbypidv2", async () =>
                        {
                            var signQuantity = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                            return signQuantity.ToString();
                        }, seconds: 120);
                        var signCount = 0l;
                        Int64.TryParse(signCountStr, out signCount);
                        result.Data.RegistrantsQuantity = signCount;
                    }
                    #endregion

                }
                #region 是否有会员等级限制（前提是该用户已经登陆）
                bool isNeedBonus = promotionEntity.IsNeedFee && (promotionEntity.PayType == PromotionPayType.AllBonus || promotionEntity.PayType == PromotionPayType.Mixed);
                if ((promotionEntity.IsNeedCardType || isNeedBonus) && uid > 0)
                {
                    //获取当前用户是否为会员和其拥有的积分（真实积分，无延迟）
                    var requestMC = new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.MallID,
                        UserID = uid,
                        ISRealBonus = isNeedBonus //需要扣减积分的时候才需要去获取实时积分
                    };
                    var responseMC = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(requestMC);
                    if (responseMC.Code == CodeEnum.Success.GetValue() && responseMC.Data != null)
                    {
                        result.Data.IsMallCard = true;
                        if (isNeedBonus)
                        {
                            result.Data.Bonus = responseMC.Data.Bonus;
                        }
                    }
                    else
                    {
                        result.Data.IsMallCard = false;
                    }
                }
                #endregion

                #region 场次相关数据赋值

                result.Data.IsNeedFee = promotionEntity.IsNeedFee && (promotionEntity.PayType == PromotionPayType.AllMoney || promotionEntity.PayType == PromotionPayType.Mixed) ? true : false;
                result.Data.IsHideFeeTip = !promotionEntity.IsNeedFee && promotionEntity.IsHideFeeTip;
                result.Data.PayAmount = promotionEntity.PayAmount;
                result.Data.IsMultiSession = promotionEntity.IsMultiSession;
                result.Data.SessionType = promotionEntity.SessionType;
                if (promotionEntity.IsNeedSign)
                {
                    //已结束的场次
                    var sessionEndList = sessionList.FindAll(x => x.SessionEndTime <= DateTime.Now);
                    //已报满的场次
                    var sessionRemainCountList = sessionList.FindAll(x => x.RemainCount < 1);
                    //有效的场次
                    var effectiveSessionList = sessionList.FindAll(x => x.SessionEndTime > DateTime.Now);
                    // 所有剩余名额【有效与无效都算】2-11改为 所有有效剩余名额
                    //result.Data.TotalSurplusCount = sessionList.Sum(x => x.RemainCount);
                    if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                        result.Data.TotalSurplusCount = effectiveSessionList.Sum(x => x.RemainCount);

                    #region 所有报名已结束
                    if (sessionEndList == null || sessionEndList.Count < sessionList.Count)
                        result.Data.IsSessionTimeEnd = false;
                    else
                        result.Data.IsSessionTimeEnd = true;
                    #endregion

                    #region 所有场次已报满
                    if (sessionRemainCountList == null || sessionRemainCountList.Count < sessionList.Count)
                        result.Data.IsSessionSignFull = false;
                    else
                        result.Data.IsSessionSignFull = true;
                    #endregion

                    #region 已结束的场次+已经报满的场次去重如果之和与所有场次数量一样则 都报满
                    if (!result.Data.IsSessionTimeEnd)
                    {
                        var endSessionAndRemainSession = new List<PromotionSession>();
                        if (sessionEndList != null)
                        {
                            endSessionAndRemainSession.AddRange(sessionEndList);
                        }
                        if (sessionRemainCountList != null)
                        {
                            endSessionAndRemainSession.AddRange(sessionRemainCountList);
                        }
                        if (endSessionAndRemainSession.Count > 0)
                        {
                            //去重
                            var repeartList = endSessionAndRemainSession.Where((x, f) => endSessionAndRemainSession.FindIndex(z => z.ID == x.ID) == f).ToList();
                            if (repeartList.Count == sessionList.Count)
                            {
                                result.Data.IsSessionSignFull = true;
                            }
                        }
                    }
                    #endregion

                    #region 用户已登录的情况下 查询用户报名数据

                    if (promotionEntity.SessionType == PromotionSessionType.Multi && uid > 0)
                    {
                        result.Data.IsUserNotSign = true;
                        if (request.Version < 2)
                        {
                            if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                            {
                                var sidList = effectiveSessionList.Select(o => o.ID).ToList();
                                var signCount = await promotionSignRepo.GetEffectiveSessionSignCount(mid: request.MallID, pid: request.PromotionID, sidList: sidList, uid: uid);
                                if (effectiveSessionList.Count == signCount)
                                {
                                    result.Data.IsSignUp = true;
                                    result.Data.IsUserNotSign = false;
                                }
                            }
                        }
                        else
                        {
                            // 多场次多人次 如果达到了用户最大报名限制则提示均已报名
                            if (promotionEntity.IsNeedSign && promotionEntity.IsSignLimit.HasValue && promotionEntity.IsSignLimit.Value == true
                                && promotionEntity.SignLimitCount.HasValue && promotionEntity.SignLimitCount.Value > 0)
                            {
                                // 获取当前最大报名
                                // 查询用户所有报名次数统计
                                if (uid > 0)
                                {
                                    var signStatisticEntity = await activitySignStatRepo.GetSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: uid);
                                    if(signStatisticEntity!=null && signStatisticEntity.Count>0)
                                    {
                                        if(signStatisticEntity[0].Count>= promotionEntity.SignLimitCount.Value)
                                        {
                                            result.Data.IsSignUp = true;
                                            result.Data.IsUserNotSign = false;
                                        }
                                    }
                                }
                            }

                            //if(!result.Data.IsSignUp)
                            //{
                            //    // 没有有效场次了
                            //    if(effectiveSessionList==null || effectiveSessionList.Count<1)
                            //    {
                            //        var signStatisticEntity = await activitySignStatRepo.GetSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: uid);
                            //        if (signStatisticEntity != null && signStatisticEntity.Count > 0)
                            //        {
                            //            if(signStatisticEntity[0].Count>0)
                            //            {
                            //                result.Data.IsSignUp = true;
                            //            }
                            //        }
                            //    }
                            //}

                        }

                        //多场次报名限制
                        var totalSignList = await promotionSignRepo.GetUserSignList(request.MallID, request.PromotionID, uid);
                        if (totalSignList != null && totalSignList.Count > 0)
                        {
                            result.Data.SignedSessionCount = totalSignList.Count;
                            result.Data.IsUserSignLimit = promotionEntity.IsSignLimit.HasValue && promotionEntity.IsSignLimit.Value && totalSignList.Count >= promotionEntity.SignLimitCount;
                        }

                        if(result.Data.IsUserSignLimit)
                        {
                            #region 活动已结束、所有场次已结束、已经报满了
                            if(promotionEntity.EndTime<=DateTime.Now || result.Data.IsSessionSignFull || result.Data.IsSessionTimeEnd)
                            {
                                result.Data.IsUserSignLimit = false;
                            }
                            #endregion
                        }

                        //var promotionSignList = await promotionSignRepo.GetListByOtherID(mallID: promotionEntity.MallID, promotionID: promotionEntity.ID, userID: uid);
                        //if (promotionSignList != null && promotionSignList.Count >= sessionList.Count)
                        //{
                        //    result.Data.IsUserNotSign = false;
                        //}
                        //else
                        //{
                        //    result.Data.IsUserNotSign = true;
                        //}
                    }
                    #endregion
                }


                #endregion

            }
            result.Data.IsShowAntiBrushing = false;
            var isShowAntiBrushing = false;
            if (promotionEntity.UsedForType == PromotionUsedForType.Activity)
            {
                var categoryEn = await ptRepo.GetParentCategory(mallid: request.MallID);
                if (categoryEn != null && categoryEn.ID > 0)
                {
                    isShowAntiBrushing = categoryEn.IsAntiBrushing;
                    // 分类级滑块验证开关：分类开启时调用 getCaptchaVersion，返回 1 则降级为 false
                    if (categoryEn.IsEnableSliderVerification)
                    {
                        var captchaVersionRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(
                            new Mc.Mall.ClientApp.Service.Proxy.GetCaptchaVersionRequest());
                        result.Data.IsEnableSliderVerification = captchaVersionRes == null || captchaVersionRes.Data != 1;
                    }
                    else
                    {
                        result.Data.IsEnableSliderVerification = false;
                    }
                }
                if (isShowAntiBrushing)
                {
                    result.Data.IsShowAntiBrushing = promotionEntity.IsAntiBrushing;
                }
            }
            if (result.Data.IsShowAntiBrushing)
            {
                try
                {
                    var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(new Common.Service.ContractModel.GetVCodeRequest()
                    {
                        MallID = request.MallID,
                        Type = 2,
                        Scene = MobileType.ActivitySign
                    });
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resVC.Code;
                        result.Message = resVC.Message;
                        return result;
                    }
                    result.Data.ImageKeyword = resVC.Data.Keyword;
                    result.Data.CodeImage = resVC.Data.Image;
                }
                catch
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "获取验证码失败";
                    return result;
                }
            }
            result.Data.IsSupportAppletShare = promotionEntity.IsSupportShare;
            if (promotionEntity.AppletRelay != null)
            {
                result.Data.appletShareImg = promotionEntity.AppletRelay.Photo;
                result.Data.appletShareTitle = promotionEntity.AppletRelay.Title;
                result.Data.appletShareContent = promotionEntity.AppletRelay.Content;
            }
            if (promotionEntity.UsedForType == PromotionUsedForType.Activity)
            {
                var actInfo = await HuiLocalCache<ActivityInfo>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_GetActLabel", async () =>
                {
                    return await activityInfoRepo.GetByActID(actID: request.PromotionID);
                }, seconds: 60);
                if (actInfo != null && actInfo.ID > 0 && actInfo.ActLabelList != null && actInfo.ActLabelList.Count > 0)
                {
                    result.Data.ActLabels = actInfo.ActLabelList.OrderByDescending(x => x.Sort).ToList().Select(o => o.Title).ToList();
                }
            }
            return result;
        }
        #endregion

        #region 数据转换

        /// <summary>
        /// 活动实体转换为返回对象
        /// </summary>
        /// <param name="entity">活动实体类</param>
        /// <param name="isSmallType">（true：图文模式，false：大图模式）</param>
        /// <param name="isDetail">是否详细信息</param>
        /// <returns></returns>
        private ActivityModel GetData(Promotion entity, PromotionDisplayStyle promotionDisplayStyle, bool isDetail = false)
        {
            ActivityModel returnModel = new ActivityModel();
            returnModel.CouponSysType = entity.CouponSysType;
            returnModel.ID = entity.ID;
            returnModel.MallID = entity.MallID;
            returnModel.Name = entity.Name;
            returnModel.SubTitle = entity.SubTitle;
            returnModel.StartTime = entity.StartTime;
            returnModel.ShowStartTime = entity.ShowStartTime;
            returnModel.ShowEndTime = entity.ShowEndTime;
            returnModel.EndTime = entity.EndTime;
            returnModel.IsNeedSignUp = entity.IsNeedSign;
            returnModel.SignStartTime = Convert.ToDateTime(entity.SignStartTime);
            returnModel.SignEndTime = Convert.ToDateTime(entity.SignEndTime);
            returnModel.IsHideActivityQuota = entity.IsHideSignCount ? true : false;
            var shareModel = entity.WeixinRelay;
            if (shareModel != null)
            {
                returnModel.CanWeixinShare = entity.CanWeixinShare;
                returnModel.ShareContent = entity.WeixinRelay.Content;
                returnModel.SharePhoto = entity.WeixinRelay.Photo;
                returnModel.ShareTitle = entity.WeixinRelay.Title;
            }
            var currentDate = DateTime.Now;
            if (entity.StartTime > currentDate)//即将开始
            {
                returnModel.Status = 2;
            }
            else if (entity.EndTime < currentDate)//已结束
            {
                returnModel.Status = 3;
            }
            else
            {
                returnModel.Status = 1; //进行中
            }
            switch (promotionDisplayStyle)
            {
                case PromotionDisplayStyle.SmallGraphic:
                    returnModel.Photo = string.IsNullOrWhiteSpace(entity.PhotoForList) ? entity.Photo : entity.PhotoForList;
                    break;
                case PromotionDisplayStyle.BigGraphicVerlay:
                case PromotionDisplayStyle.BigImage:
                case PromotionDisplayStyle.BigGraphicSeparate:
                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                    returnModel.Photo = entity.Photo;
                    break;
                case PromotionDisplayStyle.TwoGraphic:
                    returnModel.Photo = string.IsNullOrWhiteSpace(entity.MidPhotoForList) ? entity.Photo : entity.MidPhotoForList;
                    break;
            }
            if (isDetail)
            {
                returnModel.ActSelLabels = entity.ActFilterList?.OrderByDescending(x => x.Sort).Select(x => x.Title).ToList() ?? new List<string>();
                returnModel.UserIdentityList = UserIdentity.GetTitles(entity.UserIdentityList);
                returnModel.Photos = entity.Photos != null && entity.Photos.Count > 0
                    ? entity.Photos.ToList()
                    : (string.IsNullOrWhiteSpace(entity.Photo) ? new List<string>() : new List<string> { entity.Photo });
                returnModel.IsSupportCarousel = entity.IsSupportCarousel;
                returnModel.CarouselFrequency = entity.CarouselFrequency;
                returnModel.Article = entity.Article;
                returnModel.IsNeedCardType = entity.IsNeedCardType;
                returnModel.MallCardTypeIDList = entity.MallCardTypeIDList;
                returnModel.MallCardTypeName = entity.MallCardTypeName;
                returnModel.Pact = entity.Pact;
                returnModel.TotalCountLimit = entity.TotalCountLimit;
                returnModel.IsAllCardType = entity.IsAllCardType;
                returnModel.IsAudit = entity.IsAudit;
                returnModel.IsDeductionBonus = entity.IsNeedFee && (entity.PayType == PromotionPayType.AllBonus || entity.PayType == PromotionPayType.Mixed);
                returnModel.DeductionBonus = entity.DeductionBonus;
                returnModel.IsWriteRI = entity.IsWriteRI;
                returnModel.MemberLimit = entity.MemberLimit;
                returnModel.IsBindMobile = entity.IsBindMobile;

                returnModel.IsSignLimit = entity.IsSignLimit;
                returnModel.SignLimitCount = entity.SignLimitCount;
                returnModel.VideoUrl = entity.VideoUrl;

                returnModel.IsOpenMemberPrice = entity.IsOpenMemberPrice;
                if (entity.MemberPriceList != null && entity.MemberPriceList.Count > 0)
                {
                    returnModel.MemberPriceList = entity.MemberPriceList.Select(x => new MemberPriceItemModel
                    {
                        MemberID = x.MemberID,
                        MemberType = x.MemberType,
                        PayType = x.PayType,
                        TotalAmount = x.TotalAmount,
                        PayAmount = x.PayAmount,
                        DeductionBonus = x.DeductionBonus,
                        MemberName = x.MemberName
                    }).ToList();
                }
                returnModel.ActAddress = entity.ActAddress;
            }
            return returnModel;
        }

        #endregion

        #endregion

        #region 活动报名相关

        #region 查询报名需要填写的数据

        /// <summary>
        /// 查询报名需要填写的数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public async Task<ActivitySignInfoResponse> GetSignUpInfo(long mallID, long promotionID, long uid)
        {
            var result = new ActivitySignInfoResponse();
            var signCallInfoModel = new ActivityRefunSignInfo();
            DateTime nowTime = DateTime.Now;
            //查询当前这个活动是否存在且可用
            //var promotion = await promotionRepo.GetAsync(t => t.ID == promotionID && t.MallID == mallID && t.UsedForType == Enum.PromotionUsedForType.Activity && t.Status == Enum.Status.Normal);
            var promotion = await HuiLocalCache<Promotion>.Instance().GetCache($"{mallID}_{promotionID}_promotionRepoGetAsync", async () =>
            {
                return await promotionRepo.GetAsync(t => t.ID == promotionID && t.MallID == mallID && t.UsedForType == Enum.PromotionUsedForType.Activity && t.Status == Enum.Status.Normal);
            }, seconds: 60);
            #region 没有查询到或者不在报名时间段里面
            if (promotion == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (promotion.IsNeedSign && (promotion.SignStartTime >= nowTime || promotion.SignEndTime <= nowTime))
            {
                result.Code = CodeEnum.ActivityNotSignTime.GetValue();
                result.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                return result;
            }
            #endregion

            #region 活动不需要填写报名信息
            if (!promotion.IsWriteRI)
            {
                result.Code = CodeEnum.ActivityNeedNotWirteSignUpInfo.GetValue();
                result.Message = CodeEnum.ActivityNeedNotWirteSignUpInfo.GetDesc();
                return result;
            }
            #endregion

            //#region 是否已经成功报名过该活动
            //var promotionSign = await promotionSignRepo.GetAsync(x => x.MallID == mallID && x.PromotionID == promotionID && x.UID == uid && x.Status != Status.Deleted);
            //if (promotionSign != null && promotionSign.Status == Status.Normal)
            //{
            //    result.Code = CodeEnum.ActivityIsSign.GetValue();
            //    result.Message = CodeEnum.ActivityIsSign.GetDesc();
            //    return result;
            //}
            //#endregion

            signCallInfoModel.Amount = promotion.PayAmount;
            signCallInfoModel.Bonus = promotion.DeductionBonus;
            signCallInfoModel.PromotionPayType = promotion.PayType;
            signCallInfoModel.IsMultiSession = promotion.IsMultiSession;
            signCallInfoModel.SessionType = promotion.SessionType;

            signCallInfoModel.SignInfoList = Mc.Util.ModelConverter.ConvertObject<List<PromotionSignField>, List<ActivitySignInfoModel>>(promotion.PSingleFieldList);
            if (signCallInfoModel.SignInfoList != null && signCallInfoModel.SignInfoList.Count>0)
            {
                var fieldRefIds = signCallInfoModel.SignInfoList.Where(f => f.RefID > 0).Select(f => f.RefID).OrderBy(x => x).ToList();
                //var optionsRelations = await basicDictRepo.GetListAsync(x => fieldRefIds.Contains(x.ParentID) && x.Status == Status.Normal);
                var optionsRelations = await HuiLocalCache<List<BasicDict>>.Instance().GetCache($"{string.Join(',', fieldRefIds)}_basicDictRepoGetListAsync", async () =>
                {
                    return await basicDictRepo.GetListAsync(x => fieldRefIds.Contains(x.ParentID) && x.Status == Status.Normal);
                }, seconds: 60);
                if (optionsRelations!=null && optionsRelations.Count>0)
                {
                    optionsRelations = optionsRelations.OrderBy(x => x.ID).ToList();
                }
                signCallInfoModel.SignInfoList = signCallInfoModel.SignInfoList.OrderBy(x => x.Sort).ToList();
                foreach (var field in signCallInfoModel.SignInfoList)
                {
                    field.OptionsRelationsCModel = new List<OptionsRelationsCModel>();
                    var options = optionsRelations.Where(x => x.ParentID == field.RefID);
                    foreach (var option in options)
                    {
                        field.OptionsRelationsCModel.Add(new OptionsRelationsCModel()
                        {
                            ID = option.Code,
                            Name = option.Name
                        });
                    }
                }
            }
            result.Data = signCallInfoModel;
            return result;
        }

        #endregion

        #region 确认页面
        /// <summary>
        /// 确认页面
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<ActivityInfoConfirmResponse> GetActivityInfoConfirm(ActivityInfoConfirmRequest request, long userId)
        {
            var result = new ActivityInfoConfirmResponse();

            ActivityInfoConfirmModel confirmModel = new ActivityInfoConfirmModel();
            if (string.IsNullOrEmpty(request.SessionID))
            {
                request.SessionID = "0";
            }
            long requestSessionID = 0l;
            long.TryParse(request.SessionID, out requestSessionID);
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || userId < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询活动信息
            var nowTime = DateTime.Now;
            //var promotionEn = await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            var promotionEn = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{request.MemberLevelCardTypeID}_promotionRepoGetAsync", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            }, seconds: 60);
            if (promotionEn == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (promotionEn.IsNeedSign && (promotionEn.SignStartTime >= nowTime || promotionEn.SignEndTime <= nowTime))
            {
                result.Code = CodeEnum.ActivityNotSignTime.GetValue();
                result.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                return result;
            }
            confirmModel.CategoryID = promotionEn.CategoryID;
            confirmModel.SubCategoryID = promotionEn.SubCategoryID;
            #endregion

            #region 会员优惠价验证和应用

            var promotionEnV1 = new Promotion();
            if (request.MemberLevelCardTypeID > 0)
            {
                if (!promotionEn.IsOpenMemberPrice)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                if (promotionEn.MemberPriceList == null || promotionEn.MemberPriceList.Count == 0)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                var selectedMemberPrice = promotionEn.MemberPriceList.FirstOrDefault(x => x.MemberID == request.MemberLevelCardTypeID.ToString());
                if (selectedMemberPrice == null)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "会员卡等级不匹配";
                    return result;
                }
                promotionEnV1.PayType = (PromotionPayType)selectedMemberPrice.PayType;
                promotionEnV1.PayAmount = (double)selectedMemberPrice.PayAmount;
                promotionEnV1.DeductionBonus = selectedMemberPrice.DeductionBonus;
            }
            #endregion

            #region 如果是V3
            List<ActivitySessionV2Model> SelectSessionList = null;
            if (!string.IsNullOrEmpty(request.ChoiseSessionList))
            {
                SelectSessionList = new List<ActivitySessionV2Model>();
                try
                {
                    SelectSessionList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ActivitySessionV2Model>>(request.ChoiseSessionList);
                }
                catch
                {
                    result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                    result.Message = "请走正常流程";
                    return result;
                }

                if (SelectSessionList.Count > 0)
                {
                    return await GetActivityInfoConfirmV3(request: request, promotionEn: promotionEn, userId: userId, selectSessionList: SelectSessionList,promotionEnV1:promotionEnV1);
                }
            }


            #endregion

            #region 优惠核心查询
            /*if (promotionEn.IsJoinDiscount.HasValue && promotionEn.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(promotionEn.CommpageID))
            {
                var commPageRequest = new Mc.Discount.Service.ContractModel.DiscountCore.QueryRequest()
                {
                    MallID = promotionEn.MallID,
                    BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                    SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                    BusinessID = promotionEn.ID.ToString(),
                    UID = userId,
                    SerialNo = Guid.NewGuid().ToString(),
                    //CardTypeID = request.CardTypeID
                };
                var commPageResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                if (commPageResult.Code != 1 || commPageResult.Data == null)
                {
                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    result.Message = $"{commPageResult.Message}";
                    return result;
                }
                if (commPageResult.Code == 1)
                {
                    // 优惠设置  领取一批也只算一次领取
                    if (!commPageResult.Data.CanUse)
                    {
                        if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                        {
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = "暂无该活动参与权限，详情可查看活动详情或咨询商场";
                            return result;
                        }
                    }
                    else if (commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                    {
                        result.Code = CodeEnum.ParkDiscount.GetValue();
                        result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                        return result;
                    }
                }
            }*/
            #endregion

            #region 如果是多场次且场次ID下小于1
            if (promotionEn.SessionType == PromotionSessionType.Multi && requestSessionID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 若为单场次则直接查询出场次ID
            var sessionEn = new PromotionSession();
            if (promotionEn.SessionType == PromotionSessionType.Single)
            {
                sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.MallID == request.MallID && x.IsDel == false);
                if (sessionEn == null)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 若为周期场次则直接查询出场次ID
            if (promotionEn.SessionType == PromotionSessionType.Cycle)
            {
                sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.MallID == request.MallID && x.IsDel == false);
                if (sessionEn == null)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 查询场次信息
            if (promotionEn.SessionType == PromotionSessionType.Multi)
            {
                sessionEn = await sessionRepo.GetAsync(x => x.ID == requestSessionID && x.MallID == request.MallID && x.IsDel == false);
                if (sessionEn == null)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 查询总分类信息
            //var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            confirmModel.IsShowAntiBrushing = false;
            if (promotionEn.UsedForType == PromotionUsedForType.Activity)
            {
                if (activityCategory != null && activityCategory.ID > 0)
                {
                    if (activityCategory.IsAntiBrushing)
                    {
                        confirmModel.IsShowAntiBrushing = promotionEn.IsAntiBrushing;
                    }
                }
            }
            #endregion

            //防刷验证
            if (confirmModel.IsShowAntiBrushing)
            {
                try
                {
                    var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(new Common.Service.ContractModel.GetVCodeRequest()
                    {
                        MallID = request.MallID,
                        Type = 2,
                        Scene = MobileType.ActivitySign
                    });
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resVC.Code;
                        result.Message = resVC.Message;
                        return result;
                    }
                    confirmModel.ImageKeyword = resVC.Data.Keyword;
                    confirmModel.CodeImage = resVC.Data.Image;
                    //resVC.Data
                }
                catch
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "获取验证码失败";
                    return result;
                }
            }

            #region 拼接确认信息展示数据 
            confirmModel.DeductionBonus = (promotionEn.PayType == PromotionPayType.AllBonus || promotionEn.PayType == PromotionPayType.Mixed) ? promotionEn.DeductionBonus : 0;
            confirmModel.EndTime = promotionEn.EndTime;
            //confirmModel.IsMultiSession = promotionEn.IsMultiSession;
            confirmModel.SessionType = promotionEn.SessionType;
            confirmModel.PayAmount = Math.Round(promotionEn.PayAmount, 2);
            confirmModel.PayType = promotionEn.PayType;
            confirmModel.PromotionID = promotionEn.ID;
            confirmModel.PromotionName = promotionEn.Name;
            confirmModel.StartTime = promotionEn.StartTime;
            confirmModel.SessionEndTime = sessionEn.SessionEndTime;
            confirmModel.SessionID = sessionEn.ID;
            confirmModel.SessionStartTime = sessionEn.SessionStartTime;
            confirmModel.Photo = GetSmallImg( promotionEn: promotionEn); //promotionEn.Photo;
            confirmModel.PhotoSmall = promotionEn.PhotoForList;
            
            // 会员优惠价
            if (request.MemberLevelCardTypeID > 0)
            {
                confirmModel.DeductionBonus = (promotionEnV1.PayType == PromotionPayType.AllBonus || promotionEnV1.PayType == PromotionPayType.Mixed) ? promotionEnV1.DeductionBonus : 0;
                confirmModel.PayAmount = Math.Round(promotionEnV1.PayAmount, 2);
                confirmModel.PayType = promotionEnV1.PayType;
            }

            #region 实名 -- 此入口是单选
            if (request.Version == 1 && promotionEn.IsWriteRI && promotionEn.IsOpenRealName)
            {
                confirmModel.RealNameList = new List<RealNameModel>();
                confirmModel.RealNameList.Add(new RealNameModel()
                {
                    SessionID = 0,
                    IDCardKey = "身份证号",
                    RealNameKey = "姓名"
                });
                //if (promotionEn.IsRegisterByPersonTime)
                //{
                //    #region 按人次登记
                //    if(SelectSessionList!=null && SelectSessionList.Count > 0)
                //    {
                //        var j = 0;
                //        foreach(var item in SelectSessionList)
                //        {
                //            for(var i=0;i< item.Count;i++)
                //            {
                //                j++;
                //                confirmModel.RealNameList.Add(new RealNameModel()
                //                {
                //                    SessionID = item.SessionID,
                //                    IDCardKey = $"身份证号{j}",
                //                    RealNameKey = $"姓名{j}"
                //                });
                //            }
                //        }
                //    }
                //    #endregion
                //}
                //else
                //{
                //    #region 不按人次登记                    
                //    confirmModel.RealNameList.Add(new RealNameModel()
                //    {
                //        SessionID = 0,
                //        IDCardKey = "身份证号",
                //        RealNameKey = "姓名"
                //    });

                //    #endregion
                //}

            }
            #endregion

            confirmModel.IsHideFeeTip = promotionEn.IsHideFeeTip;

            #region 滑块验证配置
            if (promotionEn.UsedForType == PromotionUsedForType.Activity)
            {
                var categoryEn = await ptRepo.GetParentCategory(mallid: request.MallID);
                if (categoryEn != null && categoryEn.ID > 0)
                {
                    // 分类级滑块验证开关：分类开启时调用 getCaptchaVersion，返回 1 则降级为 false
                    if (categoryEn.IsEnableSliderVerification)
                    {
                        var captchaVersionRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(
                            new Mc.Mall.ClientApp.Service.Proxy.GetCaptchaVersionRequest());
                        confirmModel.IsEnableSliderVerification = captchaVersionRes == null || captchaVersionRes.Data != 1;
                    }
                    else
                    {
                        confirmModel.IsEnableSliderVerification = false;
                    }
                }
            }
            #endregion

            result.Data = confirmModel;
            #endregion

            return result;
        }

        #endregion

        #region key处理
        /// <summary>
        /// sessionKey 
        /// </summary>
        /// <param name="sessionKey"></param>
        public bool KeyExists(string sessionKey)
        {
            if (proSessionRepo_Redis.Exists(sessionKey))
            {
                proSessionRepo_Redis.DelRedisKey(sessionKey);
                return true;
            }
            return false;
        }
        #endregion

        #region Controller调用
        /// <summary>
        /// Controller调用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ActivitySubmitSignInfoResponse> ActivitySignUp(ActivitySignRequest request,string clientIp)
        {
            var result = new ActivitySubmitSignInfoResponse();

            var datetime = DateTime.Now;
           
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || request.UID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询活动信息数据
            var activityModel = await promotionRepo.GetAsync(t => t.ID == request.PromotionID && t.MallID == request.MallID && t.UsedForType == Enum.PromotionUsedForType.Activity && t.Status == Enum.Status.Normal);
            if (activityModel == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            request.PromotionName = activityModel.Name;
            #endregion

            #region 如果多场次活动且为循环周期时
            if(activityModel.IsNeedSign && activityModel.SessionType == PromotionSessionType.Multi && activityModel.MultiSessionType == 1)
            {
                // 每晚23:50开始恢复周期数据 禁止报名
                if (datetime.Hour == 23 && datetime.Minute >= 50)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "场次信息正在更新中，请0点后再试";
                    return result;
                }
            }
            #endregion

            #region 是否授权
            /*if (string.IsNullOrEmpty(request.AuthApplyID))
            {
                request.IsEmpower = false;
            }*/
            #endregion

            if (string.IsNullOrEmpty(request.ChoiseSessionList))
            {
                
                #region 走老版本接口
                return await SignUp(request: request, activityModel: activityModel,clientIp:clientIp);
                #endregion
            }
            else
            {
                var selectSessionList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ActivitySessionV2Model>>(request.ChoiseSessionList);
                if (activityModel.SessionType == PromotionSessionType.Multi)
                {
                    if (activityModel.IsNeedSign && activityModel.SessionType == PromotionSessionType.Multi && activityModel.MultiSessionType == 1)
                    {
                        selectSessionList.ForEach(item => item.IsCycleSession = true);
                    }
                    return await SignUpV2(request: request, activityModel: activityModel, selectSessionList: selectSessionList, clientIp: clientIp);
                }
                else
                {
                    var sissionEn = selectSessionList[0];
                    request.SessionID = sissionEn.SessionID.ToString();
                    return await SignUp(request: request, activityModel: activityModel, clientIp: clientIp);
                }
            }

        }
        #endregion

        #region 报名
        /// <summary>
        /// 报名
        /// </summary>
        /// <param name="request">参数</param>
        /// <returns></returns>
        public async Task<ActivitySubmitSignInfoResponse> SignUp(ActivitySignRequest request,Promotion activityModel, string clientIp)
        {
            var result = new ActivitySubmitSignInfoResponse();

            var submitModel = new ActivitySubmitSignInfoModel();
            submitModel.IsNeedPayAmount = true;
            if (string.IsNullOrEmpty(request.SessionID))
            {
                request.SessionID = "0";
            }
            long requestSessionID = 0l;
            long.TryParse(request.SessionID, out requestSessionID);
            var amount = 0;
            var rightId = "";
            var orderRecord = "";

            if (request.RightsList != null && request.RightsList.Count > 0)
            {
                amount = request.RightsList.Sum(x => x.Amount);
                rightId = string.Join(",", request.RightsList.Select(o => o.RightsID).ToList());
                orderRecord = string.Join(",", request.RightsList.Select(o => o.OrderRecord).ToList());
            }

            var isExistsTs = DateTime.Now.AddSeconds(5) - DateTime.Now;
            var userIsExistsKey = $"User_IsExists_{request.PromotionID}_{request.UID}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }

            #region 实名认证
            List<RealNameValueModel> realNameList = new List<RealNameValueModel>();
            try
            {
                if (!string.IsNullOrEmpty(request.RealNameList))
                {
                    realNameList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<RealNameValueModel>>(request.RealNameList);
                }
            }
            catch
            {

            }
            #endregion

            #region 增加身份验证
            if(activityModel.IsWriteRI && activityModel.IsOpenRealName)
            {
                if(realNameList != null && realNameList.Count > 0)
                {
                    foreach(var item  in realNameList)
                    {
                        var idcardKey = $"HD_IdCard_{request.PromotionID}_{item.IDCardValue}";
                        TimeSpan idcardKeyTs = DateTime.Now.AddSeconds(5) - DateTime.Now;
                        bool cardIsExists = proSessionRepo_Redis.IsKeyExists(key: idcardKey, value: 1, ts: idcardKeyTs);
                        if (!cardIsExists)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = "实名认证信息已被其它用户使用!";
                            return result;
                        }
                    }

                    var userCards = realNameList.Select(o => o.IDCardValue).ToList();
                    var isPass = await IsIdentityVerification(mallId: request.MallID, actId: request.PromotionID, userId: request.UID, userCards: userCards);
                    if (!isPass)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "实名认证信息已被其它用户使用";
                        return result;
                    }
                }
            }
            #endregion

            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || request.UID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 变量            
            var orderId = IdBuilder.CreateOrderId(request.UID);//订单编号
            var nowTime = DateTime.Now;//当前时间
            string userName = string.Empty;
            string nickName = string.Empty;
            string avatar = string.Empty;//用户头像
            #endregion

            #region 活动判断[是否存在、有效期内]
            //查询活动信息
            //var activityModel = await promotionRepo.GetAsync(t => t.ID == request.PromotionID && t.MallID == request.MallID && t.UsedForType == Enum.PromotionUsedForType.Activity && t.Status == Enum.Status.Normal);
            if (activityModel == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            //if (activityModel.Version != 2 && activityModel.Version != 3)
            if (activityModel.Version < 2)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "【只能报名多场次版本活动】";
                return result;
            }
            //需要报名的活动是否在有效期内
            if (activityModel.IsNeedSign && (activityModel.SignStartTime >= nowTime || activityModel.SignEndTime <= nowTime))
            {
                result.Code = CodeEnum.ActivityNotSignTime.GetValue();
                result.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                return result;
            }
            submitModel.IsNeedAudit = activityModel.IsAudit;
            submitModel.IsNeedDeduBonus = (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed);
            #endregion
            
            #region 活动如果是多场次且有报名次数限制 则提示
            if (activityModel.IsNeedSign && activityModel.SessionType== PromotionSessionType.Multi && activityModel.IsSignLimit.HasValue
                && activityModel.IsSignLimit.Value==true && activityModel.SignLimitCount.HasValue && activityModel.SignLimitCount.Value>0)
            {
                var isHaspromotionSignRecordCount = await promotionSignRepo.CountAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.UID == request.UID && x.Status != Status.Deleted);
                if(isHaspromotionSignRecordCount >= activityModel.SignLimitCount.Value)
                {
                    result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                    result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();
                    return result;
                }
            }

            #endregion

            #region 会员优惠价验证和应用
            if (request.MemberLevelCardTypeID > 0)
            {
                if (!activityModel.IsOpenMemberPrice)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                if (activityModel.MemberPriceList == null || activityModel.MemberPriceList.Count == 0)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                var selectedMemberPrice = activityModel.MemberPriceList.FirstOrDefault(x => x.MemberID == request.MemberLevelCardTypeID.ToString());
                if (selectedMemberPrice == null)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "会员卡等级不匹配";
                    return result;
                }
                // 应用会员优惠价配置
                activityModel.PayType = (PromotionPayType)selectedMemberPrice.PayType;
                activityModel.PayAmount = (double)selectedMemberPrice.PayAmount;
                activityModel.DeductionBonus = selectedMemberPrice.DeductionBonus;
                submitModel.IsNeedDeduBonus = (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed);
            }
            #endregion

            #region 场次信息

            if (activityModel.SessionType == PromotionSessionType.Multi && requestSessionID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var sessionEn = new PromotionSession();
            if (activityModel.SessionType == PromotionSessionType.Multi)
            {
                //多场次
                sessionEn = await sessionRepo.GetAsync(x => x.ID == requestSessionID && x.IsDel == false);
            }
            else if (activityModel.SessionType == PromotionSessionType.Single)
            {
                //单场次
                sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
            }
            else if (activityModel.SessionType == PromotionSessionType.Cycle)
            {
                //周期场次
                sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
            }
            #endregion

            #region 场次是否存在
            if (sessionEn == null || sessionEn.ID < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            submitModel.SessionID = sessionEn.ID;
            #endregion

            #region 场次时间必须大于当前时间
            if (sessionEn.SessionEndTime.AddMinutes(-1) <= DateTime.Now)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = "场次结束时间必须大于当前时间";
                return result;
            }
            #endregion

            #region 场次结束时间必须大于入场开始时间
            if (sessionEn.SessionEndTime <= sessionEn.EnterStartTime)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = "场次结束时间必须大于入场开始时间";
                return result;
            }
            #endregion

            #region Redis判断

            #region 判断用户是否已经报名过            
            //string lockKey = string.Format("HDLock_User_{0}_{1}_{2}", sessionEn.PromotionID, sessionEn.ID, request.UID);
            string key = string.Format("HD_User_{0}_{1}_{2}", sessionEn.PromotionID, sessionEn.ID, request.UID);
            //过期时间
            //TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);

            //bool isUserLock = proSessionRepo_Redis.LockeTake(key: lockKey, lockeValue: 1);
            //if (!isUserLock)
            //{
            //    result.Code = CodeEnum.ActivityIsSign.GetValue();
            //    result.Message = "提交数据处理中,请勿重复提交";
            //    return result;
            //}
            TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
            TimeSpan ts = sessionEn.SessionEndTime.AddMinutes(1) - DateTime.Now;
            bool isExists = proSessionRepo_Redis.IsKeyExists(key: key, value: 1, ts: ts);
            if (!isExists)
            {
                result.Code = CodeEnum.ActivityIsSign.GetValue();
                result.Message = CodeEnum.ActivityIsSign.GetDesc();
                return result;
            }
            //else
            //{
            //    //设置用户报名Redis，下次进来时直接提示
            //    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: ts);
            //}
            #endregion

            #region 减少Redis库存
            string session_Key = string.Format("HD_{0}_{1}", sessionEn.PromotionID, sessionEn.ID);
            //先查询场次的Redis库存是否存在，如果不存在则新建
            var sessionDayTs = DateTime.Now.Date.AddDays(1).AddSeconds(-1) - DateTime.Now; //当天有效
            var isSessionRedisExists = proSessionRepo_Redis.IsKeyExists(key: session_Key, value: sessionEn.RemainCount, ts: sessionDayTs);
            if (!isSessionRedisExists)
            {
                //减少场次Redis库存
                var isSuccess = proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: -1);
                if (!isSuccess)
                {
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);

                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }
            //else
            //{
            //    var ts = sessionEn.SessionEndTime - DateTime.Now;
            //    proSessionRepo_Redis.SetSessionUserRedis(key: session_Key, value: sessionEn.RemainCount, ts: ts);
            //}
            #endregion

            #endregion

            #region 是否已经报名
            var promotionSign = await promotionSignRepo.GetAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.SessionID == sessionEn.ID && x.UID == request.UID && x.Status != Status.Deleted);
            if (promotionSign != null)
            {
                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion
                result.Code = CodeEnum.ActivityIsSign.GetValue();
                result.Message = CodeEnum.ActivityIsSign.GetDesc();
                return result;
            }
            #endregion

            #region 场次中库存是否足够
            if (activityModel.SessionType == PromotionSessionType.Multi)
            {
                //多场次
                if (sessionEn.RemainCount < 1)
                {
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = "太火爆了,所有场次均已报满";// CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }
            else if (activityModel.SessionType == PromotionSessionType.Single)
            {
                //单场次
                if (sessionEn.RemainCount < 1)
                {
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }
            else if (activityModel.SessionType == PromotionSessionType.Cycle)
            {
                //周期场次
                if (sessionEn.RemainCount < 1)
                {
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }

            #endregion

            #region 验证报名信息必填项
            var signFieldValueList = new List<Entity.PromotionSignFieldValue>();
            if (activityModel.IsWriteRI)
            {
                if (string.IsNullOrEmpty(request.SignUpInfo))
                {
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                    result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                    return result;
                }
                try
                {
                    signFieldValueList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Entity.PromotionSignFieldValue>>(request.SignUpInfo);
                    if (signFieldValueList == null || signFieldValueList.Count < 1 || activityModel.PSingleFieldList == null || activityModel.PSingleFieldList.Count < 1)
                    {
                        #region 回滚Redis库存
                        //减少场次库存失败 则释放用户Redis
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion
                        result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                        result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                        return result;
                    }
                    foreach (var item in activityModel.PSingleFieldList)
                    {
                        var itemSign = signFieldValueList.Find(x => x.ID == item.ID);
                        if (itemSign == null || (item.IsMust && string.IsNullOrWhiteSpace(itemSign.Value)))
                        {
                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion
                            result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                            result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                            return result;
                        }
                    }
                    foreach (var item in signFieldValueList)
                    {
                        var itemSign = activityModel.PSingleFieldList.Find(x => x.ID == item.ID);
                        if (itemSign != null && itemSign.IsMust && string.IsNullOrWhiteSpace(item.Value))
                        {
                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion
                            result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                            result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                            return result;
                        }
                    }
                }
                catch
                {
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                    result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 获取用户基本信息
            var userRequest = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            };
            var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userRequest);
            if (userResponse.Code != CodeEnum.Success.GetValue() || userResponse.Data == null)
            {
                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = CodeEnum.UserIsNullForLogin.GetDesc();

                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            else
            {
                userName = userResponse.Data.UserName;
                nickName = userResponse.Data.NickName;
                avatar = userResponse.Data.Avatar;
                request.Mobile = userResponse.Data.Mobile;
            }
            #endregion

            #region 是否需要绑定手机号的判断
            if (activityModel.IsBindMobile && string.IsNullOrEmpty(request.Mobile))
            {
                result.Code = CodeEnum.UserMobileNotExist.GetValue();
                result.Message = CodeEnum.UserMobileNotExist.GetDesc();

                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 获取会员信息
            var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            };
            var hasBonus = 0d;
            var resMCardCode = 0;
            var cardTitle = "";
            try
            {
                var resMCard = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(reqMCard);
                resMCardCode = resMCard.Code;
                if (resMCard.Code == CodeEnum.Success.GetValue())
                {
                    request.CardNo = resMCard.Data.CardNo;
                    request.CardTypeID = resMCard.Data.CardTypeID.HasValue? resMCard.Data.CardTypeID.Value:0;
                    hasBonus = resMCard.Data.Bonus;
                    cardTitle = resMCard.Data.CardTitle;
                }
            }
            catch
            {
                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = "获取用户等级信息异常";

                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 优惠核心查询
            var isCanDeducDiscount = false;//是否需要核销优惠核心
            if (activityModel.IsJoinDiscount.HasValue && activityModel.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(activityModel.CommpageID))
            {
                isCanDeducDiscount = true; //说明后台有配置优惠核心或者历史配置了
                var commPageRequest = new Mc.Discount.Service.ContractModel.DiscountCore.QueryRequest()
                {
                    MallID = activityModel.MallID,
                    BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                    SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                    BusinessID = activityModel.ID.ToString(),
                    UID = request.UID,
                    SerialNo = Guid.NewGuid().ToString(),
                    CardTypeID = request.CardTypeID
                };
                
                var commPageResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                if (commPageResult.Code != 1 || commPageResult.Data == null)
                {
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    result.Message = $"{commPageResult.Message}";
                    return result;
                }
                if (commPageResult.Code == 1)
                {
                    // 优惠设置  领取一批也只算一次领取
                    if (!commPageResult.Data.CanUse)
                    {
                        if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                        {
                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = "暂无该活动参与权限，详情可查看活动详情或咨询商场";
                            return result;
                        }
                        else
                        {
                            isCanDeducDiscount = false;
                        }
                    }
                    else if (commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                    {
                        #region 回滚Redis库存
                        //减少场次库存失败 则释放用户Redis
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion

                        result.Code = CodeEnum.ParkDiscount.GetValue();
                        result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                        return result;
                    }
                }
            }
            #endregion

            #region 判断积分是否足够
            if (activityModel.IsNeedFee && (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed))
            {
                if (hasBonus < activityModel.DeductionBonus)
                {
                    result.Code = CodeEnum.BonusNotEnough.GetValue();
                    result.Message = CodeEnum.BonusNotEnough.GetDesc();

                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
            }
            #endregion

            #region 是否有付费会员限制
            if (activityModel.IsIncludeVipCard)
            {
                var vipRequst = new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                };
                var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(request: vipRequst);
                if (vipResponse.Code != 1 || vipResponse.Data == null || vipResponse.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    result.Code = CodeEnum.ActivityCardLevel.GetValue();
                    result.Message = CodeEnum.ActivityCardLevel.GetDesc() + "[付费会员]";

                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
            }
            #endregion

            #region 是否有会员等级限制
            if (activityModel.IsNeedCardType)
            {
                #region 会员报名限制
                if (resMCardCode != CodeEnum.Success.GetValue())
                {
                    result.Code = CodeEnum.MallCardIsNull.GetValue();
                    result.Message = CodeEnum.MallCardIsNull.GetDesc();

                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
                #endregion
                if (!activityModel.MallCardTypeIDList.Contains(request.CardTypeID))
                {
                    result.Code = CodeEnum.ActivityCardLevel.GetValue();
                    result.Message = CodeEnum.ActivityCardLevel.GetDesc();

                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
            }
            #endregion

            #region 防刷验证（含滑块验证）
            var parentCategory = await ptRepo.GetParentCategory(mallId: request.MallID);
            if (parentCategory != null && parentCategory.ID > 0 && parentCategory.IsAntiBrushing && activityModel.IsAntiBrushing)
            {
                if (parentCategory.IsEnableSliderVerification)
                {
                    // 滑块验证已开启，先检查是否需要降级
                    var captchaVersionRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(
                        new Mc.Mall.ClientApp.Service.Proxy.GetCaptchaVersionRequest());
                    if (captchaVersionRes != null && captchaVersionRes.Data == 1)
                    {
                        // 降级：走图形验证码逻辑
                        if (string.IsNullOrEmpty(request.ImageKeyword) || string.IsNullOrEmpty(request.InputCode))
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                        try
                        {
                            var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(
                                new Common.Service.ContractModel.CheckVCodeRequest()
                                {
                                    MallID = request.MallID,
                                    Type = 2,
                                    Scene = MobileType.ActivitySign,
                                    VCode = request.InputCode,
                                    Keyword = request.ImageKeyword
                                });
                            if (resVC == null || resVC.Code != 1)
                            {
                                result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                                result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                                #region 回滚Redis库存
                                //减少场次库存失败 则释放用户Redis
                                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                                #endregion

                                return result;
                            }
                        }
                        catch
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                    }
                    else
                    {
                        // 正常走滑块验证逻辑
                        if (string.IsNullOrEmpty(request.SlideVerifyToken) || string.IsNullOrEmpty(request.SlideSessionId))
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = "滑块验证失败";

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                        try
                        {
                            var slideRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.VerifySlideTokenAsync(
                                new Mc.Mall.ClientApp.Service.Proxy.VerifySlideTokenRequest
                                {
                                    VerifyToken = request.SlideVerifyToken,
                                    SessionId = request.SlideSessionId,
                                    AppId = request.SlideAppId,
                                    SceneId = request.SlideSceneId,
                                    Ip = clientIp,
                                    UserAgent = request.SlideUserAgent,
                                    ClientType = request.SlideClientType,
                                    ClientVersion = string.Empty
                                });
                            if (slideRes == null || slideRes.Data == null || slideRes.Data.Code != "0000")
                            {
                                result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                                result.Message = "滑块验证失败";

                                #region 回滚Redis库存
                                //减少场次库存失败 则释放用户Redis
                                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                                #endregion

                                return result;
                            }
                        }
                        catch
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = "滑块验证失败";

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                    }
                }
                else
                {
                    // 未开启滑块验证，走图形验证码逻辑
                    if (string.IsNullOrEmpty(request.ImageKeyword) || string.IsNullOrEmpty(request.InputCode))
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                        #region 回滚Redis库存
                        //减少场次库存失败 则释放用户Redis
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion

                        return result;
                    }
                    try
                    {
                        var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(
                            new Common.Service.ContractModel.CheckVCodeRequest()
                            {
                                MallID = request.MallID,
                                Type = 2,
                                Scene = MobileType.ActivitySign,
                                VCode = request.InputCode,
                                Keyword = request.ImageKeyword
                            });
                        if (resVC == null || resVC.Code != 1)
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                    }
                    catch
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                        #region 回滚Redis库存
                        //减少场次库存失败 则释放用户Redis
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion

                        return result;
                    }
                }
            }
            #endregion
            #region 是否需要审核
            if (activityModel.IsAudit)
            {
                if (activityModel.RewardPlanList != null && activityModel.RewardPlanList.Count == 1 && activityModel.RewardPlanList[0].RefID > 0)
                {
                    //报名成功人数【对于当前活动，都是由场次的剩余库存控制,那么能够报名的人数最多和场次名额一致,能被审核的也是一样,该查询可去掉】
                    long signCount = await promotionSignRepo.GetAuditCountByPID(request.MallID, request.PromotionID, sessionEn.ID);
                    if (signCount >= sessionEn.TotalCount)
                    {
                        if (activityModel.SessionType == PromotionSessionType.Multi)
                        {
                            //多场次
                            result.Code = CodeEnum.ActivitySignOut.GetValue();
                            result.Message = "太火爆了,所有场次均已报满";

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                        else if (activityModel.SessionType == PromotionSessionType.Single)
                        {
                            //单场次
                            result.Code = CodeEnum.ActivitySignOut.GetValue();
                            result.Message = CodeEnum.ActivitySignOut.GetDesc();

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                        else if (activityModel.SessionType == PromotionSessionType.Cycle)
                        {
                            //周期场次
                            result.Code = CodeEnum.ActivitySignOut.GetValue();
                            result.Message = CodeEnum.ActivitySignOut.GetDesc();

                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                    }
                }
            }
            #endregion

            #region 增加报名数据
            var signTime = DateTime.Now;
            var insertEntity = GetData(request, activityModel.SessionType, activityModel.Version, sessionEn.ID);  //实体转换
            insertEntity.PSingleFieldValueList = signFieldValueList;
            insertEntity.UserName = nickName;
            insertEntity.Status = Status.Freezed;
            insertEntity.SessionEndTime = sessionEn.SessionEndTime;
            insertEntity.SessionStartTime = sessionEn.SessionStartTime;
            insertEntity.Avatar = avatar;
            insertEntity.PromotionName = activityModel.Name;
            insertEntity.ShopID = activityModel.ShopID;
            insertEntity.ShopName = activityModel.ShopName;
            insertEntity.IsMerchantCreation = activityModel.IsMerchantCreation;
            insertEntity.IsAutoExpiredRefund = activityModel.IsAutoExpiredRefund;
            insertEntity.SignTime = signTime;
            insertEntity.AutoExpiredTime = sessionEn.SessionEndTime.AddMinutes(5);
            insertEntity.CardTypeId = request.CardTypeID;
            insertEntity.CardTypeName = cardTitle;



            if (promotionSign != null && !string.IsNullOrEmpty(promotionSign.IdentityID))
            {
                insertEntity.IdentityID = promotionSign.IdentityID;
            }
            else
            {
                insertEntity.IdentityID = Guid.NewGuid().ToString();
            }
            //添加之前再判断下，
            var promotionSign2 = await promotionSignRepo.GetAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.SessionID == sessionEn.ID && x.UID == request.UID && x.Status != Status.Deleted);
            if (promotionSign2 != null && promotionSign2.Status == Status.Normal)
            {
                result.Code = CodeEnum.ActivityIsSign.GetValue();
                result.Message = CodeEnum.ActivityIsSign.GetDesc();

                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }

            //添加报名（只生成部分报名数据）
            await promotionSignRepo.InsertAsync(insertEntity);
            #endregion

            #region 生成支付单
            submitModel.IsNeedFee = false;
            decimal actualPayAmount = 0;
            //支付单是否生成成功
            var payOrderIsPass = true;
            var payOrderEn = new PayOrderResponse();
            if (activityModel.IsNeedFee && (activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed))
            {
                //Math.Round(amount / 100d, 2);
                if (activityModel.PayAmount <= Math.Round(amount / 100d, 2))
                {
                    //优惠金额大于实际需要支付金额了
                    submitModel.IsNeedPayAmount = false;
                    submitModel.SignResult = true;
                }
                else
                {
                    submitModel.IsNeedFee = true;
                    try
                    {
                        var payOrderRequest = GetPayOrderRequest(orderId: orderId, promotion: activityModel, userId: request.UID, nowTime: nowTime, payUrl: request.CompletePay_Url, mintues: request.Pay_ExpireMintues,bAmount: amount);
                        actualPayAmount = payOrderRequest.Amount;
                        var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                        if (payOrderResponse.Code != (int)CodeEnum.Success)
                        {
                            //如果创建支付单失败 则把活动设置为失败
                            payOrderIsPass = false;
                        }
                        //支付单生成成功,修改信息
                        submitModel.SignResult = true;
                        payOrderEn = payOrderResponse.Data;
                        submitModel.PayUrl = request.Pay_Url.Replace("{mallid}", activityModel.MallID.ToString()).Replace("{oid}", payOrderEn.PayOrderId);

                    }
                    catch
                    {
                        payOrderIsPass = false;
                    }
                }
            }
            #endregion

            #region 支付单创建失败直接返回
            if (!payOrderIsPass)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "支付单创建失败";

                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, PromotionSignRepo.Update.Set(s => s.Status, Status.Deleted));
                #endregion

                return result;
            }
            #endregion

            #region 减少场次表中的库存
            var promossionSess = await sessionRepo.FindOneAndUpdateAsync(x => x.ID == sessionEn.ID & x.RemainCount > 0, PromotionSessionRepo.Update.Inc(s => s.RemainCount, -1));
            if (promossionSess == null || promossionSess.ID < 1)
            {
                result.Code = CodeEnum.ActivitySignOut.GetValue();
                result.Message = CodeEnum.ActivitySignOut.GetDesc();

                #region 回滚Redis库存
                //减少场次库存失败 则释放用户Redis
                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, PromotionSignRepo.Update.Set(s => s.Status, Status.Deleted));
                #endregion

                return result;
            }
            #endregion

            #region 核销优惠核心配置
            var commPageRightID = "";
            var commPageGuid = Guid.NewGuid().ToString();
            if (activityModel.IsJoinDiscount.HasValue && activityModel.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(activityModel.CommpageID))
            {
                if (isCanDeducDiscount)
                {
                    var commPageOffRequest = new Mc.Discount.Service.ContractModel.DiscountCore.DeductRequest()
                    {
                        MallID = request.MallID,
                        BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                        SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                        BusinessID = activityModel.ID.ToString(),
                        SerialNo = commPageGuid,
                        UID = request.UID,
                        CardTypeID = request.CardTypeID
                    };

                    var tupleItem = await DiscountDeduct(commPageOffRequest: commPageOffRequest, key: key, session_Key: session_Key,
                                                         expiryTimeSpan: expiryTimeSpan, sessionID: sessionEn.ID, isResetRedis: true);
                    if (tupleItem.Item1.Code == CodeEnum.Success.GetValue())
                    {
                        commPageRightID = tupleItem.Item2;
                    }
                    else if (tupleItem.Item1.Code == CodeEnum.ParkDiscountTimeOut.GetValue())
                    {
                        #region 如果超时则重试一次
                        tupleItem = await DiscountDeduct(commPageOffRequest: commPageOffRequest, key: key, session_Key: session_Key,
                                                         expiryTimeSpan: expiryTimeSpan, sessionID: sessionEn.ID, isResetRedis: true);
                        if (tupleItem.Item1.Code == CodeEnum.Success.GetValue())
                        {
                            commPageRightID = tupleItem.Item2;
                        }
                        else
                        {
                            #region 第二次核销资格核销还是超时则直接回滚活动以及资格核心
                            // 活动
                            #region 回滚Redis库存
                            //减少场次库存失败 则释放用户Redis
                            proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            // 回滚扣除的场次库存
                            await sessionRepo.UpdateOneAsync(x => x.ID == sessionEn.ID, PromotionSessionRepo.Update.Inc(s => s.RemainCount, 1));
                            await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, PromotionSignRepo.Update.Set(s => s.Status, Status.Deleted));

                            // 资格核心回滚
                            await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                            #endregion

                            return tupleItem.Item1;
                        }
                        #endregion
                    }
                    else
                    {
                        return tupleItem.Item1;
                    }
                }
            }
            #endregion

            #region 实名认证
            List<ActivityRealName> realList = new List<ActivityRealName>();
            try
            {
                if (activityModel.IsWriteRI && activityModel.IsOpenRealName)
                {
                    if (realNameList.Count > 0)
                    {
                        foreach (var item in realNameList)
                        {
                            realList.Add(new ActivityRealName()
                            {
                                SessionID = item.SessionID,
                                RealName = item.RealNameValue,
                                IDCard = item.IDCardValue
                            });
                        }
                    }
                }

            }
            catch
            {

            }
            #endregion

            #region 增加订单数据
            var orderTuple = GetOrderData(promotion: activityModel, payCenterOrderID: payOrderEn.PayOrderId, orderNo: orderId, userId: request.UID,
                mobile: request.Mobile, sessionId: sessionEn.ID, nowTime: nowTime, minute: request.Pay_ExpireMintues, signID: insertEntity.ID,
                userName: nickName, sessionEndTime: sessionEn.SessionEndTime, commPageRightID: commPageRightID, commPageGuid: commPageGuid,
                isEmpower: request.IsEmpower, realNameList: realList, actualPayAmount: actualPayAmount);
            //增加订单数据
            var promotionOrder = orderTuple.Item1;
            if (activityModel.SessionType == PromotionSessionType.Multi)
                promotionOrder.SessionDay = int.Parse(sessionEn.SessionStartTime.ToString("yyyyMMdd"));
            promotionOrder.ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(
                activityModel.SessionType == PromotionSessionType.Cycle ? activityModel.StartTime : sessionEn.SessionStartTime,
                promotionOrder.SessionDay);
            promotionOrder.BusinessTaskID = request.TaskID;
            promotionOrder.BusinessShareID = request.ShareUserID;
            promotionOrder.ActualPayAmount = actualPayAmount;
            promotionOrder.IsAutoExpiredRefund = activityModel.IsAutoExpiredRefund;
            promotionOrder.AutoExpiredTime = sessionEn.SessionEndTime.AddMinutes(5);
            promotionOrder.AutoExpiredStatus = 0;
            promotionOrder.OrderIp = clientIp;
            if (actualPayAmount < decimal.Parse(activityModel.PayAmount.ToString()))
            {
                promotionOrder.IsUseDiscount = true;
                promotionOrder.BenefitAmout = amount;
                promotionOrder.OrderRecord = orderRecord;
                promotionOrder.OrderRightsID = rightId;
            }
            promotionOrder.SignTime = signTime;

            await activityRepo.InsertAsync(entity: promotionOrder);
            //增加订单log
            var promotionOrderLog = orderTuple.Item2;
            await orderLogRepo.InsertAsync(entity: promotionOrderLog);

            submitModel.OrderID = promotionOrder.ID;

            #endregion

            #region 优惠核心
            //if (!string.IsNullOrEmpty(request.OrderRecordRightID))
            if (( request.RightsList !=null && request.RightsList.Count>0))
            {
                if (amount <= 0)
                {
                    #region 回滚活动以及资格核心
                    // 活动
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    // 回滚扣除的场次库存
                    await sessionRepo.UpdateOneAsync(x => x.ID == sessionEn.ID, PromotionSessionRepo.Update.Inc(s => s.RemainCount, 1));

                    // 资格核心回滚
                    await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                    #endregion

                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "优惠金额异常";
                    return result;
                }
                //var useResult = await preferentialService.UseDiscounts(request: request, order: promotionOrder);
                var isUseSuccess = true;
                var useMess = "";
                if (request.RightsList != null && request.RightsList.Count > 0)
                {
                    var rightIdList = new List<Park.DiscountCore.ContractModel.RightsModel>();
                    if (request.RightsList != null && request.RightsList.Count > 0)
                    {
                        Park.DiscountCore.ContractModel.RightsModel rightsModel;
                        foreach (var item in request.RightsList)
                        {
                            rightsModel = new Park.DiscountCore.ContractModel.RightsModel();
                            rightsModel.OrderRecord = item.OrderRecord;
                            rightsModel.RightsID = item.RightsID;
                            rightsModel.RightsName = item.RightsName;
                            rightsModel.RightsType = item.RightsType;
                            rightsModel.Amount = item.Amount;
                            rightsModel.Minutes = item.Minutes;
                            rightIdList.Add(rightsModel);
                        }
                    }
                    var extendFieldsModel = new ActivityExtendModel();
                    extendFieldsModel.Name = activityModel.Name;
                    extendFieldsModel.OrderNo = promotionOrder.OrderNo;
                    extendFieldsModel.ActID = promotionOrder.PromotionID.ToString();
                    var extendsModle = "";
                    try
                    {
                        extendsModle = extendFieldsModel.ToJson();
                    }
                    catch
                    {

                    }
                    var useDiscountParam = new Park.DiscountCore.ContractModel.DeductDiscountRequest()
                    {
                        MallID = request.MallID,
                        BusiType = 3,
                        //BusiID = request.PromotionID.ToString(),
                        BusinessID = promotionOrder.ID.ToString(),
                        UID = request.UID,
                        rightsList = rightIdList,
                        ExtendFields = extendsModle
                    };
                    var useResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.DeductDiscounts(useDiscountParam);
                    if (useResult.Code != 1)
                    {
                        isUseSuccess = false;
                        useMess = useResult.Message;
                    }
                }
                if (!isUseSuccess)
                {
                    #region 回滚活动以及资格核心
                    // 活动
                    #region 回滚Redis库存
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    // 回滚扣除的场次库存
                    await sessionRepo.UpdateOneAsync(x => x.ID == sessionEn.ID, PromotionSessionRepo.Update.Inc(s => s.RemainCount, 1));

                    await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, PromotionSignRepo.Update.Set(s => s.Status, Status.Deleted));
                    // 资格核心回滚
                    await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                    #endregion

                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = useMess;
                    return result;
                }
            }
            #endregion

            #region 扣减积分
            //如果需要报名且报名方式是全积分或混合支付
            if (activityModel.IsNeedSign && (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed))
            {
                //扣除积分是否通过
                var isDeclareBouns = false;
                var jsonStr = new { BID = activityModel.ID, BName = activityModel.Name };
                var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID,
                    Bonus = -activityModel.DeductionBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                    BonusTime = DateTime.Now,
                    RefID = orderId,
                    Reason = "积分参加活动",
                    Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
                };

                try
                {
                    var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                    //不属于直接扣除成功和已经扣除成功过的Code都算失败
                    if (bonusResponse.Code == CodeEnum.Success.GetValue())
                    {
                        insertEntity.DeductionBonus = activityModel.DeductionBonus;
                        //更改报名记录里面的积分
                        await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID, PromotionSignRepo.Update.Set(nameof(PromotionSign.DeductionBonus), activityModel.DeductionBonus));
                        //更改订单状态
                        var tupleOrder2 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingSuccess, payCenterOrderID: "");
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder2.Item1);
                        submitModel.SignResult = true;
                        isDeclareBouns = true;

                    }
                    else
                    {
                        //增加任务退库存
                        await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.RefundStock, userId: request.UID, tryCount: tryCount, actionTaskMsg: "退库存");
                        // 增加任务退优惠核心
                        if (activityModel.IsJoinDiscount.HasValue && activityModel.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(activityModel.CommpageID))
                        {
                            await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                        }
                        //await preferentialService.RollbackDiscounts(order: promotionOrder);
                        if (request.RightsList != null && request.RightsList.Count > 0)
                        {
                            try
                            {
                                var discountResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                                {
                                    MallID = request.MallID,
                                    BusiType = 3,
                                    //BusiID = request.PromotionID.ToString(),
                                    BusinessID = promotionOrder.ID.ToString(),
                                    UID = request.UID
                                });
                                if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                                {
                                    await AddActivityDiscount(promotionOrder);
                                }
                                else
                                {
                                    promotionOrder.OrderRightsID.Split(',').ToList().ForEach(x =>
                                             useCouponReop.DeleteOneAsync(u => u.MallID == promotionOrder.MallID && u.UID == promotionOrder.UserID && u.CouponCode == x));
                                }
                            }
                            catch(Exception ex)
                            {
                                await AddActivityDiscount(promotionOrder,desc:ex.Message);
                            }
                        }
                        //更改订单状态
                        var tupleOrder = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingFaile, payCenterOrderID: "");
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder.Item1);
                        submitModel.SignResult = false;
                        isDeclareBouns = true;
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = bonusResponse.Message;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    //增加任务退库存
                    await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.RefundStock, userId: request.UID, tryCount: tryCount, actionTaskMsg: "退库存");
                    if (activityModel.IsJoinDiscount.HasValue && activityModel.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(activityModel.CommpageID))
                    {
                        await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                    }
                    //更改订单状态
                    var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingFaile, payCenterOrderID: "");
                    //增加订单日志
                    await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                    submitModel.SignResult = false;
                    isDeclareBouns = true;
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = ex.Message;
                    return result;
                }
                if (!isDeclareBouns)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "扣除积分出现问题";
                    return result;
                }
            }
            #endregion

            #region 订单状态更新
            //如果活动紧紧积分支付则更改订单状态为已支付            
            if (activityModel.PayType == PromotionPayType.AllBonus)
            {
                await activityRepo.ModifyOrderStatus(id: promotionOrder.ID);
                //订单日志
                promotionOrderLog.OrderStatusOld = promotionOrder.OrderStatus;
                promotionOrderLog.OrderStatusNew = PromotionOrderStatus.Payed;
                promotionOrderLog.OperateDesc = string.Format("积分扣减成功订单状态变更为已支付");
                promotionOrderLog.ID = "";
                await orderLogRepo.InsertAsync(promotionOrderLog);
            }
            #endregion

            #region 增加统计数据 多场次独有
            if (activityModel.SessionType == PromotionSessionType.Multi)
            {
                // 查询用户所有报名次数统计
                var signStatisticList = await activitySignStatRepo.GetSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                // 查询用户所有场次报名统计
                var activitySignStatList = await activitySignStatRepo.GetList(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                // 活动报名统计信息
                var signStatEn = new ActivitySignStatistics();

                #region 增加统计数据

                #region 活动下
                if (signStatisticList == null || signStatisticList.Count < 1)
                {
                    #region 新增用户报名总次数统计数据
                    signStatEn = new ActivitySignStatistics();
                    signStatEn.Count = 1;
                    signStatEn.MallID = request.MallID;
                    signStatEn.PromotionID = request.PromotionID;
                    signStatEn.SessionID = 0;// 活动下的统计不需要记录场次ID sessionEn.ID;
                    signStatEn.StatisticsType = 1;
                    signStatEn.UserID = request.UID;
                    await activitySignStatRepo.InsertAsync(entity: signStatEn);
                    #endregion
                }
                else
                {
                    var signStatisticEn = signStatisticList[0];
                    if (signStatisticEn != null && signStatisticEn.ID > 0)
                    {
                        await activitySignStatRepo.UpdateSignCount(staticID: signStatisticEn.ID, count: 1);
                    }
                }
                #endregion

                #region 场次下
                if (activitySignStatList == null || activitySignStatList.Count < 1)
                {
                    #region 新增用户报名总次数统计数据
                    signStatEn = new ActivitySignStatistics();
                    signStatEn.Count = 1;
                    signStatEn.MallID = request.MallID;
                    signStatEn.PromotionID = request.PromotionID;
                    signStatEn.SessionEndTime = sessionEn.SessionEndTime;
                    signStatEn.SessionID = sessionEn.ID;
                    signStatEn.SessionStartTime = sessionEn.SessionStartTime;
                    signStatEn.StatisticsType = 2;
                    signStatEn.UserID = request.UID;
                    await activitySignStatRepo.InsertAsync(entity: signStatEn);
                    #endregion
                }
                else
                {
                    #region 存在统计数据 但也有可能不是所有的场次都有统计
                    var signStaticEn = activitySignStatList.Find(x => x.SessionID == sessionEn.ID);
                    if (signStaticEn != null)
                    {
                        #region 能找到说明统计数据中存在 则修改
                        await activitySignStatRepo.UpdateSignCount(staticID: signStaticEn.ID, count: 1);
                        #endregion
                    }
                    else
                    {
                        #region 找不到则需要新增
                        signStatEn = new ActivitySignStatistics();
                        signStatEn.Count = 1;
                        signStatEn.MallID = request.MallID;
                        signStatEn.PromotionID = request.PromotionID;
                        signStatEn.SessionEndTime = sessionEn.SessionEndTime;
                        signStatEn.SessionID = sessionEn.ID;
                        signStatEn.SessionStartTime = sessionEn.SessionStartTime;
                        signStatEn.StatisticsType = 2;
                        signStatEn.UserID = request.UID;
                        await activitySignStatRepo.InsertAsync(entity: signStatEn);
                        #endregion
                    }
                    #endregion
                }
                #endregion

                #endregion
            }
            #endregion

            #region 是否支持过期自动退款
            if (activityModel.IsAutoExpiredRefund)
            {
                // 增加任务
                await activityExpiredRrefundTaskRepo.InsertAsync(new ActivityExpiredRrefundTask()
                {
                    MallID = activityModel.MallID,
                    OrderID = promotionOrder.ID,
                    AutoExpiredTime = sessionEn.SessionEndTime.AddMinutes(5),
                    ShopID = activityModel.ShopID,
                    Status = PromotionTaskStatus.Queue,
                    Desc = "",
                    CreateTime = DateTime.Now
                });
            }
            #endregion

            #region 如果是与金钱无关的支付则直接发券
            //if (activityModel.PayType != PromotionPayType.AllMoney && activityModel.PayType != PromotionPayType.Mixed)
            if ((activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Free) ||
                   ((activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed) && !submitModel.IsNeedPayAmount)
                   )
            {
                if (activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed)
                {
                    //进入此处说明已经全额免费了 订单状态变为已支付
                    await activityRepo.ModifyPayStatus(orderID: promotionOrder.ID);
                }
                if (activityModel.IsAudit)
                {
                    #region 需要审核
                    submitModel.SignResult = true;

                    //直接更改活动状态
                    insertEntity.AuditStatus = AuditStatus.NotAudit;
                    //insertEntity.Status = Status.Normal;
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID,
                        PromotionSignRepo.Update.Set(nameof(PromotionSign.AuditStatus), AuditStatus.NotAudit).Set(nameof(PromotionSign.IsInValidate), false));

                    //订单状态也更改为待审核
                    await activityRepo.FindOneAndUpdateAsync(x => x.ID == promotionOrder.ID,
                        PromotionOrderRepo.Update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.UnAudited));

                    //待审核之后再发券、改报名状态
                    result.Data = submitModel;
                    #endregion
                    PushAuditingToMQ(order: promotionOrder, actEn: activityModel);
                }
                else
                {
                    #region 不需要审核 直接发券

                    //把报名记录里面的是否无效数据改为false
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID,
                        PromotionSignRepo.Update.Set(nameof(PromotionSign.IsInValidate), false));

                    var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                    coupReq.IsAllSuccess = true;
                    coupReq.MallID = request.MallID;
                    coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                    coupReq.ChangePlatform =  CouponCenter.Enum.CouponChangePlatformV2.Web;
                    coupReq.ReceiveState =  CouponCenter.Enum.ReceiveState.Receive;
                    coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    var couponUserRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                    {
                        BussinessID = promotionOrder.OrderNo,
                        NickName = nickName,
                        UserName = userName,
                        CardNo = request.CardNo,
                        Mobile = request.Mobile,
                        PICMID = activityModel.RewardPlanList[0].RefID,
                        TraceID = promotionOrder.OrderNo,
                        UserID = request.UID,
                        EnableTimeC = sessionEn.EnterStartTime,
                        OverdueTimeC = sessionEn.SessionEndTime>DateTime.Now.AddYears(3)?DateTime.Now.AddYears(3).AddSeconds(-1): sessionEn.SessionEndTime,
                        EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime),                        
                    };
                    if (GetNameChart(promotionOrder.RealName) != "")
                    {
                        couponUserRequest.RemarkNodeList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode>
                                {
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue = promotionOrder.RealName
                                    },
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue = promotionOrder.IDCard
                                    }
                                };
                    }
                    coupReq.UserList.Add(couponUserRequest);

                    try
                    {
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                               sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            submitModel.SignResult = true;
                            //发券失败 原则上不会出现
                            await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券");
                            //更改订单状态
                            var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                            result.Data = submitModel;
                            return result;
                        }
                        var resModel = sendResult.Data.FirstOrDefault();
                        if (resModel.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            submitModel.SignResult = true;
                            //已经领取过 发券失败
                            await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券");
                            //更改订单状态
                            var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                            result.Data = submitModel;
                            return result;
                        }

                        if (resModel.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            submitModel.SignResult = true;
                            #region 发券成功 并把订单状态更改为交易成功
                            //更改订单状态
                            var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 6, couponStatus: PromotionCouponStatus.SendSuccess,
                                                                 orderStatus: PromotionOrderStatus.AuditSuccess);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder1.Item1);

                            //报名成功 修改报名状态以及券ID
                            await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID,
                            PromotionSignRepo.Update.Set(nameof(PromotionSign.CouponID), resModel.CVIID).Set(nameof(PromotionSign.Status), Status.Normal));
                            result.Data = submitModel;
                            #endregion

                            #region 报名成功后推送消息通知（前提是不需要审核）
                            if (!activityModel.IsAudit)
                            {
                                /*#region 推送消息通知  -- 2025-03-14 和产品讨论 去除
                                try
                                {
                                    var mallListResponse = await mallService.GetListByMidList(new List<long> { activityModel.MallID });
                                    var mallName = mallListResponse.Data?.MallList?.FirstOrDefault()?.Address;

                                    //消息推送参数
                                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                                    //parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                                    parameters.Add("activityTime", sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                    parameters.Add("activityId", request.PromotionID.ToString());
                                    parameters.Add("activityName", activityModel.Name);
                                    parameters.Add("activityAddress", mallName);

                                    //TemplateMessage templateMessage = new TemplateMessage()
                                    //{
                                    //    BusinessId = request.PromotionID.ToString(),
                                    //    BusinessModuleId = "activity",
                                    //    BusinessNodeId = "activitysignsuccess",
                                    //    MallId = (int)request.MallID,
                                    //    Parameters = parameters,
                                    //    UserId = request.UID
                                    //};
                                    ////推送消息
                                    //TemplateMessageService.Instance.SendAsync(templateMessage);
                                    //TemplateMessageService.ReferenceEquals(templateMessage, null);
                                    //推送消息
                                    var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                                    {
                                        Event = "activitysignsuccess",
                                        Module = "activity",
                                        MallId = (int)request.MallID,
                                        Parameters = parameters,
                                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = request.UID },
                                    };
                                    var sendMsgResult = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);
                                }
                                catch (Exception ex) { }
                                #endregion*/
                                //if (request.IsEmpower) // 20250319与产品、消息研发确认 无须管是否授权，业务端只管调用，是否发放消息端判断
                                //{ 
                                    
                                    var time = DateTime.Now;
                                    if (parentCategory.SendTimeType == 0)
                                    {
                                        #region 活动前多少小时
                                        time = sessionEn.EnterStartTime.AddHours(-parentCategory.PreHours);
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 活动前多少天
                                        time = sessionEn.EnterStartTime.Date.AddDays(-parentCategory.PreDays);
                                        if(parentCategory.PreTime.HasValue)
                                        {
                                            var parentPreTime = parentCategory.PreTime.Value;
                                            time = time.AddHours(parentPreTime.Hour)
                                                       .AddMinutes(parentPreTime.Minute)
                                                       .AddSeconds(parentPreTime.Second);
                                        }
                                        #endregion
                                    }
                                    await activityRemindService.ActivityRemind(activityEn: activityModel, sessionID: sessionEn.ID, userID: request.UID, sendTime: time,authApplyID:request.AuthApplyID);
                               // }
                            }
                            #endregion

                            #region 报名成功事件入队（前提是不需要审核）
                            if (!activityModel.IsAudit)
                            {
                                try
                                {
                                    Mc.PromotionMQ.Client.ActivitySignMQ.GetInstance.Publish(new FixedActivitySignMQModel
                                    {
                                        IsAudit = false,
                                        MallID = activityModel.MallID,
                                        PromotionID = request.PromotionID,
                                        PromotionName = request.PromotionName,
                                        SignTime = insertEntity.SignTime,
                                        UID = request.UID,
                                        SignedCount = 1,
                                        OrderID = promotionOrder.ID,
                                        BusinessTaskID = request.TaskID,
                                        BusinessShareID = request.ShareUserID
                                    });
                                }
                                catch (Exception ex) { }

                            }
                            #endregion

                            await activityRemindService.SignSuccess(mallId: request.MallID, userId: request.UID, isRemind: true);

                            return result;

                        }
                    }
                    catch
                    {
                        #region 发券报错 流程结束 更改订单状态 并添加到任务待重新发券
                        //增加任务重新发券
                        await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券");
                        //更改订单状态
                        var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                        result.Data = submitModel;
                        return result;
                        #endregion
                    }

                    #endregion
                }
            }
            else
            {
                result.Data = submitModel;
            }
            #endregion

            return result;
        }

        #endregion

        #region 报名V2
        public async Task<ActivitySubmitSignInfoResponse> SignUpV2(ActivitySignRequest request, Promotion activityModel, List<ActivitySessionV2Model> selectSessionList, string clientIp)
        {
            var result = new ActivitySubmitSignInfoResponse();

            var submitModel = new ActivitySubmitSignInfoModel();
            submitModel.IsNeedPayAmount = true;
            
            var amount = 0;
            var rightId = "";
            var orderRecord = "";

            if (request.RightsList != null && request.RightsList.Count > 0)
            {
                amount = request.RightsList.Sum(x => x.Amount);
                rightId = string.Join(",", request.RightsList.Select(o => o.RightsID).ToList());
                orderRecord = string.Join(",", request.RightsList.Select(o => o.OrderRecord).ToList());
            }

            #region 实名认证
            List<RealNameValueModel> realNameList = new List<RealNameValueModel>();
            try
            {
                if (!string.IsNullOrEmpty(request.RealNameList))
                {
                    realNameList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<RealNameValueModel>>(request.RealNameList);
                }
            }
            catch
            {

            }
            var isContinus = true;
            List<ActivityRealName> realList = new List<ActivityRealName>();
            try
            {
                if (activityModel.IsWriteRI && activityModel.IsOpenRealName)
                {
                    if (realNameList.Count > 0)
                    {
                        foreach (var item in realNameList)
                        {
                            if(string.IsNullOrEmpty(item.RealNameValue) || string.IsNullOrEmpty(item.IDCardValue))
                            {
                                isContinus = false;
                                break;
                            }
                            realList.Add(new ActivityRealName()
                            {
                                SessionID = item.SessionID,
                                RealName = item.RealNameValue,
                                IDCard = item.IDCardValue
                            });
                        }
                    }
                    else
                    {
                        isContinus = false;
                    }
                }

            }
            catch
            {

            }
            if (!isContinus)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "请输入正确的实名信息";
                return result;
            }
            #endregion


            #region 增加身份验证
            if (activityModel.IsWriteRI && activityModel.IsOpenRealName)
            {
                if (realNameList != null && realNameList.Count > 0)
                {
                    foreach (var item in realNameList)
                    {
                        var idcardKey = $"HD_IdCard_{request.PromotionID}_{item.IDCardValue}";
                        TimeSpan idcardKeyTs = DateTime.Now.AddSeconds(5) - DateTime.Now;
                        bool cardIsExists = proSessionRepo_Redis.IsKeyExists(key: idcardKey, value: 1, ts: idcardKeyTs);
                        if (!cardIsExists)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = "实名认证信息已被其它用户使用!";
                            return result;
                        }
                    }
                    var userCards = realNameList.Select(o => o.IDCardValue).ToList();
                    var isPass = await IsIdentityVerification(mallId: request.MallID, actId: request.PromotionID, userId: request.UID, userCards: userCards);
                    if (!isPass)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "实名认证信息已被其它用户使用";
                        return result;
                    }
                }
            }
            #endregion

            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || request.UID < 1 || selectSessionList == null || selectSessionList.Count<1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (selectSessionList.Exists(x => x.Count < 1))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(5) - DateTime.Now;
            var userIsExistsKey = $"User_IsExists_{request.PromotionID}_{request.UID}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if(!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            #region 变量            
            var orderId = IdBuilder.CreateOrderId(request.UID);//订单编号
            var nowTime = DateTime.Now;//当前时间
            string userName = string.Empty;
            string nickName = string.Empty;
            string avatar = string.Empty;//用户头像
            bool isCycleSession = false; //是否多场次循环周期
            #endregion

            #region 判断活动有效性
            if (activityModel == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if(activityModel.SessionType == PromotionSessionType.Multi && activityModel.MultiSessionType == 1)
            {
                isCycleSession = true;
            }
            //if (activityModel.Version != 2 && activityModel.Version != 3)
            if (activityModel.Version < 2)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "【只能报名多场次版本活动】";
                return result;
            }
            //需要报名的活动是否在有效期内
            if (activityModel.IsNeedSign && (activityModel.SignStartTime >= nowTime || activityModel.SignEndTime <= nowTime))
            {
                result.Code = CodeEnum.ActivityNotSignTime.GetValue();
                result.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                return result;
            }
            submitModel.IsNeedAudit = activityModel.IsAudit;
            submitModel.IsNeedDeduBonus = (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed);
            #endregion

            #region 会员优惠价验证和应用
            if (request.MemberLevelCardTypeID > 0)
            {
                if (!activityModel.IsOpenMemberPrice)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                if (activityModel.MemberPriceList == null || activityModel.MemberPriceList.Count == 0)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                var selectedMemberPrice = activityModel.MemberPriceList.FirstOrDefault(x => x.MemberID == request.MemberLevelCardTypeID.ToString());
                if (selectedMemberPrice == null)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "会员卡等级不匹配";
                    return result;
                }
                // 应用会员优惠价配置
                activityModel.PayType = (PromotionPayType)selectedMemberPrice.PayType;
                activityModel.PayAmount = (double)selectedMemberPrice.PayAmount;
                activityModel.DeductionBonus = selectedMemberPrice.DeductionBonus;
                submitModel.IsNeedDeduBonus = (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed);
            }
            #endregion

            #region 是否打开报名次数限制
            // 单个场次限制
            var signSissionlimit = 0;
            // 整个活动限制
            var userSignLimit = 0;
            if(activityModel.SessionType== PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value == true 
                && activityModel.SignLimitCount.HasValue && activityModel.SignLimitCount.Value > 0)
            {
                #region 判断是否已经超出报名次数限制
                //  单个场次可报名数量  不填写单个场次最多可报名时 默认为用户最多报名次数
                var userSingleSignCount = (activityModel.SingleSignCount.HasValue && activityModel.SingleSignCount > 0) ? activityModel.SingleSignCount.Value : activityModel.SignLimitCount.Value;
                // 最多可报名数量
                var userSignLimitCount = activityModel.SignLimitCount.Value;
                userSignLimit= activityModel.SignLimitCount.Value;
                signSissionlimit = userSingleSignCount;
                // 查询用户所有报名次数统计
                var signStatisticEntity=await activitySignStatRepo.GetSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                // 查询用户所有场次报名统计
                var activitySignStatisticsList = await activitySignStatRepo.GetList(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);

                if(signStatisticEntity==null || signStatisticEntity.Count<1)
                {
                    #region 没有统计数据也有可能是在使用过程中直接升级了，那么需要通过报名记录来处理
                    var userSignList = await promotionSignRepo.GetUserSignListBy(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                    if (userSignList != null && userSignList.Count > 0)
                    {
                        #region 增加统计数据
                        var signStatisticEn = new ActivitySignStatistics();

                        #region 活动维度统计

                        signStatisticEn.Count = userSignList.Count;
                        signStatisticEn.MallID = request.MallID;
                        signStatisticEn.PromotionID = request.PromotionID;
                        signStatisticEn.SessionID = 0;// 活动下的统计不需要记录场次ID sessionEn.ID;
                        signStatisticEn.StatisticsType = 1;
                        signStatisticEn.UserID = request.UID;
                        await activitySignStatRepo.InsertAsync(entity: signStatisticEn);
                        signStatisticEntity = new List<ActivitySignStatistics>();
                        signStatisticEntity.Add(signStatisticEn);

                        #endregion

                        #region 场次维度统计
                        activitySignStatisticsList = new List<ActivitySignStatistics>();
                        foreach (var item in userSignList)
                        {
                            if (activitySignStatisticsList.Count > 0)
                            {
                                var activitySignStaticEn = activitySignStatisticsList.Find(x => x.SessionID == item.SessionID);
                                if(activitySignStaticEn!=null)
                                {
                                    await activitySignStatRepo.UpdateSignCount(staticID: activitySignStaticEn.ID, count: 1);
                                    activitySignStaticEn.Count = activitySignStaticEn.Count + 1;
                                }
                                else
                                {
                                    #region 增加场次的统计
                                    signStatisticEn = new ActivitySignStatistics();
                                    signStatisticEn.Count = 1;
                                    signStatisticEn.MallID = request.MallID;
                                    signStatisticEn.PromotionID = request.PromotionID;
                                    signStatisticEn.SessionEndTime = item.SessionEndTime;
                                    signStatisticEn.SessionID = item.SessionID;
                                    signStatisticEn.SessionStartTime = item.SessionStartTime;
                                    signStatisticEn.StatisticsType = 2;
                                    signStatisticEn.UserID = request.UID;
                                    await activitySignStatRepo.InsertAsync(entity: signStatisticEn);
                                    activitySignStatisticsList.Add(signStatisticEn);
                                    #endregion
                                }
                            }
                            else
                            {
                                #region 增加场次统计
                                signStatisticEn = new ActivitySignStatistics();
                                signStatisticEn.Count = 1;
                                signStatisticEn.MallID = request.MallID;
                                signStatisticEn.PromotionID = request.PromotionID;
                                signStatisticEn.SessionEndTime = item.SessionEndTime;
                                signStatisticEn.SessionID = item.SessionID;
                                signStatisticEn.SessionStartTime = item.SessionStartTime;
                                signStatisticEn.StatisticsType = 2;
                                signStatisticEn.UserID = request.UID;
                                await activitySignStatRepo.InsertAsync(entity: signStatisticEn);
                                activitySignStatisticsList.Add(signStatisticEn);
                                #endregion
                            }
                        }
                        #endregion

                        #endregion
                    }
                    #endregion
                }

                #region 用户最多可报名次数判断
                if (signStatisticEntity != null && signStatisticEntity.Count>0)
                {
                    // 此次报名数量
                    var signRequestCount = selectSessionList.Sum(o => o.Count);
                    // 用户已报名次数 + 此次报名次数 如果 大于 可报名次
                    if ((signStatisticEntity[0].Count + signRequestCount) > userSignLimitCount)
                    {
                        result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                        result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();
                        return result;
                    }
                }
                #endregion

                #region 单个场次最多可报名判断
                if (activitySignStatisticsList!=null && activitySignStatisticsList.Count>0)
                {
                    foreach(var item in selectSessionList)
                    {
                        var findSessionEn= activitySignStatisticsList.Find(x => x.SessionID == item.SessionID);
                        if(findSessionEn!=null)
                        {
                            if(findSessionEn.Count+item.Count > userSingleSignCount)
                            {
                                result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                // 拼接描述信息
                                //var limitMess = $"抱歉,{findSessionEn.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(findSessionEn.SessionStartTime)},{findSessionEn.SessionStartTime.ToString("HH:mm")}-{findSessionEn.SessionEndTime.ToString("HH:mm")}超出了单个场次上限";
                                result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                return result;
                            }
                        }
                    }
                }
                #endregion

                #endregion
            }

            #region 查询场次信息
            // 查询场次信息
            var sessionList = await sessionRepo.GetSessionList(mallID: request.MallID,
                                                               promotionID: request.PromotionID,
                                                               sessionIDList: selectSessionList.Select(o => o.SessionID).ToList(),
                                                               isCycleSession: isCycleSession);
            if (sessionList == null || sessionList.Count < 1 || sessionList.Count != selectSessionList.Count)
            {
                result.Code = CodeEnum.NoValidSessions.GetValue();
                result.Message = "当前选择有无效场次传入,请重新选择";
                return result;
            }
            #endregion

            #region  报名次数限制-- 周期报名次数限制
            List<ActDayLimitModel> userSignStatisticList = new List<ActDayLimitModel>(); // 当前此次报名
            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
               activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0)
            {
                //1、每日；2、每周、4、每月
                var limitType = activityModel.CycleLimitType;
                var limitTypeStr = limitType == 2 ? "每周" : (limitType == 4 ? "每月" : "每日");
                // 当前报名的场次
                var sessionIDList = selectSessionList.Select(o => o.SessionID).Distinct().ToList();
                // 当前报名的人次
                var signCount = selectSessionList.Sum(o => o.Count);
                if (sessionIDList.Count > activityModel.CycleSessionLimit)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = $"{limitTypeStr}最多可报名{activityModel.CycleSessionLimit}个场次";
                    return result;
                }
                if (signCount > activityModel.CyclePersionLimit)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = $"{limitTypeStr}最多可报名{activityModel.CyclePersionLimit}人次";
                    return result;
                }

                var declareLimitResult = await actCycleLimitService.DeclareLimit(activityModel: activityModel, selectSessionList: selectSessionList, userID: request.UID, nowTime: nowTime);
                if (declareLimitResult.Code != 1)
                {
                    result.Code = declareLimitResult.Code;
                    result.Message = declareLimitResult.Message;
                    return result;
                }

                /// 单日场次
                if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value 
                    && activityModel.DayCycleSessionLimit.HasValue && activityModel.DayCycleSessionLimit.Value> 0 && activityModel.DayCyclePersionLimit.HasValue && activityModel.DayCyclePersionLimit.Value > 0)
                {
                    var declareDayLimitResult = await actCycleDayLimitService.DeclareDayLimit(activityModel: activityModel, sessionList: sessionList, userID: request.UID, selectSessionList: selectSessionList);
                    if (declareDayLimitResult.Code != 1)
                    {
                        result.Code = declareDayLimitResult.Code;
                        result.Message = declareDayLimitResult.Message;
                        return result;
                    }
                    else
                    {
                        userSignStatisticList = declareDayLimitResult.Data;
                    }
                }
            }
            #endregion

            #endregion

            #region 场次信息判断

            // 查询场次信息

            #region 判断场次日期下用户的限制
           /* if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
              activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0)
            {
                // 场次日期的判断
                if (activityModel.IsUseSeesionLimit && activityModel.DateSessionCount > 0 && activityModel.DatePersionCount > 0)
                {
                    var userDateSessionList = await activityCycleLimitStatisticsRepo.GetCycleLimitStatisticsList(mallId: request.MallID, userId: request.UID, actId: request.PromotionID);
                    if (userDateSessionList != null && userDateSessionList.Count > 0)
                    {
                        foreach (var item in selectSessionList)
                        {
                            var findSessionEn = sessionList.Find(x => x.ID == item.SessionID);
                            if (findSessionEn == null || findSessionEn.ID < 1)
                            {
                                result.Code = CodeEnum.NoValidSessions.GetValue();
                                result.Message = "选择场次不存在,请重新选择";
                                return result;
                            }
                            var sessionDayStamp = $"{findSessionEn.SessionStartDate.ToString("yyyyMMdd")}";
                            var userDateSesionStatisticEn = userDateSessionList.Find(x => x.DayStamp == long.Parse(sessionDayStamp));
                            if (userDateSesionStatisticEn != null && userDateSesionStatisticEn.ID > 0)
                            {

                            }
                        }
                    }
                }
            }*/
            #endregion

            // 回滚场次名额
            var resetSessionList = new List<ResetSelSessionModel>();

            foreach (var sessionEn in sessionList)
            {
                #region 场次时间必须大于当前时间
                if (sessionEn.SessionEndTime.AddMinutes(-1) <= DateTime.Now)
                { 
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.NoValidSessions.GetValue();
                    result.Message = $"{sessionEn.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(sessionEn.SessionStartTime)},{sessionEn.SessionStartTime.ToString("HH:mm")}-{sessionEn.SessionEndTime.ToString("HH:mm")}结束时间必须大于当前时间";
                    return result;
                }
                #endregion

                #region 场次结束时间必须大于入场开始时间
                if (sessionEn.SessionEndTime <= sessionEn.EnterStartTime)
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.NoValidSessions.GetValue();
                    result.Message = $"{sessionEn.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(sessionEn.SessionStartTime)},{sessionEn.SessionStartTime.ToString("HH:mm")}-{sessionEn.SessionEndTime.ToString("HH:mm")}结束时间必须大于入场开始时间";
                    return result;
                }
                #endregion

                #region 场次名额
                if(sessionEn.RemainCount<1)
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = $"{sessionEn.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(sessionEn.SessionStartTime)},{sessionEn.SessionStartTime.ToString("HH:mm")}-{sessionEn.SessionEndTime.ToString("HH:mm")}场次已报满";
                    return result;
                }

                var requestSessionEn = selectSessionList.Find(x => x.SessionID == sessionEn.ID);
                if(requestSessionEn == null)
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.NoValidSessions.GetValue();
                    result.Message = "当前选择有无效场次传入,请重新选择";
                    return result;
                }
                if(requestSessionEn.Count> sessionEn.RemainCount)
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.NoValidSessions.GetValue();
                    result.Message = $"抱歉,{sessionEn.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(sessionEn.SessionStartTime)},{sessionEn.SessionStartTime.ToString("HH:mm")}-{sessionEn.SessionEndTime.ToString("HH:mm")}场次仅剩{sessionEn.RemainCount}人次";
                    return result;
                }

                #endregion

                #region 场次redis
                TimeSpan ts = DateTime.Now.Date.AddDays(1).AddSeconds(-1) - DateTime.Now; //当天有效// DateTime.Now.AddMinutes(27) - DateTime.Now;
                // 用户是否报过名 兼容老版本
                string key = string.Format("HD_User_{0}_{1}_{2}", sessionEn.PromotionID, sessionEn.ID, request.UID);
                proSessionRepo_Redis.IsKeyExists(key: key, value: 1, ts: ts);
                string session_Key = string.Format("HD_{0}_{1}", sessionEn.PromotionID, sessionEn.ID);
                //先查询场次的Redis库存是否存在，如果不存在则新建
                proSessionRepo_Redis.IsKeyExists(key: session_Key, value: sessionEn.RemainCount, ts: ts);
                //减少场次Redis库存
                var isSuccess = proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: -requestSessionEn.Count);
                if (!isSuccess)
                {
                    #region 回滚场次被扣减的库存
                    //过期时间
                    TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
                    //减少场次库存失败 则释放用户Redis
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);

                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                    #endregion

                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
                resetSessionList.Add(new ResetSelSessionModel
                {
                    PromotionID = sessionEn.PromotionID,
                    SessionID = sessionEn.ID,
                    Count = requestSessionEn.Count
                });

                #endregion
            }

            #endregion

            #region 验证报名信息必填项
            var signFieldValueList = new List<Entity.PromotionSignFieldValue>();
            if (activityModel.IsWriteRI)
            {
                if (string.IsNullOrEmpty(request.SignUpInfo))
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                    result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                    return result;
                }
                try
                {
                    signFieldValueList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Entity.PromotionSignFieldValue>>(request.SignUpInfo);
                    if(signFieldValueList ==null || signFieldValueList.Count < 1 || activityModel.PSingleFieldList ==null || activityModel.PSingleFieldList.Count < 1)
                    {
                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                        result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                        return result;
                    }
                    foreach (var item in activityModel.PSingleFieldList)
                    {
                        var itemSign = signFieldValueList.Find(x => x.ID == item.ID);
                        if (itemSign == null || (item.IsMust && string.IsNullOrWhiteSpace(itemSign.Value)))
                        {
                            // 回滚redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                            result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                            result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                            return result;
                        }
                    }
                    foreach (var item in signFieldValueList)
                    {
                        var itemSign = activityModel.PSingleFieldList.Find(x => x.ID == item.ID);
                        if (itemSign != null && itemSign.IsMust && string.IsNullOrWhiteSpace(item.Value))
                        {
                            // 回滚redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                            result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                            result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                            return result;
                        }
                    }
                }
                catch
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                    result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 获取用户基本信息
            var userRequest = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            };
            try
            {
                var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userRequest);
                if (userResponse.Code != CodeEnum.Success.GetValue() || userResponse.Data == null)
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                    result.Message = CodeEnum.UserIsNullForLogin.GetDesc();

                    return result;
                }
                else
                {
                    userName = userResponse.Data.UserName;
                    nickName = userResponse.Data.NickName;
                    avatar = userResponse.Data.Avatar;
                    request.Mobile = userResponse.Data.Mobile;
                }
            }
            catch
            {
                // 回滚redis库存
                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = CodeEnum.UserIsNullForLogin.GetDesc()+"[超时]";

                return result;
            }
            #endregion

            #region 是否需要绑定手机号的判断
            if (activityModel.IsBindMobile && string.IsNullOrEmpty(request.Mobile))
            {
                // 回滚redis库存
                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                result.Code = CodeEnum.UserMobileNotExist.GetValue();
                result.Message = CodeEnum.UserMobileNotExist.GetDesc();

                return result;
            }
            #endregion

            #region 获取会员信息
            var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            };
            var hasBonus = 0d;
            var resMCardCode = 0;
            var cardTitle = "";
            try
            {
            var resMCard = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(reqMCard);
            if (resMCard.Code == CodeEnum.Success.GetValue())
            {
                request.CardNo = resMCard.Data.CardNo;
                request.CardTypeID = resMCard.Data.CardTypeID.Value;
                hasBonus = resMCard.Data.Bonus;
                    cardTitle = resMCard.Data.CardTitle;
            }
                resMCardCode = resMCard.Code;
            }
            catch(Exception ex)
            {
                // 回滚redis库存
                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                result.Code = CodeEnum.UserMobileNotExist.GetValue();
                result.Message = "获取会员卡片信息失败";

                return result;
            }
            #endregion

            #region 优惠核心查询
            var isCanDeducDiscount = false;//是否需要核销优惠核心
            if (activityModel.IsJoinDiscount.HasValue && activityModel.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(activityModel.CommpageID))
            {
                isCanDeducDiscount = true; //说明后台有配置优惠核心或者历史配置了
                var commPageRequest = new Mc.Discount.Service.ContractModel.DiscountCore.QueryRequest()
                {
                    MallID = activityModel.MallID,
                    BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                    SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                    BusinessID = activityModel.ID.ToString(),
                    UID = request.UID,
                    SerialNo = Guid.NewGuid().ToString(),
                    CardTypeID = request.CardTypeID
                };
                try
                {
                    var commPageResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                    if (commPageResult.Code != 1 || commPageResult.Data == null)
                    {
                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        result.Code = CodeEnum.ParkDiscount.GetValue();
                        result.Message = $"{commPageResult.Message}";
                        return result;
                    }
                    if (commPageResult.Code == 1)
                    {
                        // 优惠设置  领取一批也只算一次领取
                        if (!commPageResult.Data.CanUse)
                        {
                            if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                            {
                                // 回滚redis库存
                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                                result.Code = CodeEnum.ParkDiscount.GetValue();
                                result.Message = "暂无该活动参与权限，详情可查看活动详情或咨询商场";
                                return result;
                            }
                            else
                            {
                                isCanDeducDiscount = false;
                            }
                        }
                        else if (commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                        {
                            // 回滚redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                            return result;
                        }
                    }
                }
                catch
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场[超时]";
                    return result;
                }
            }
            #endregion

            #region 判断积分是否足够
            if (activityModel.IsNeedFee && (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed))
            {
                if (hasBonus < activityModel.DeductionBonus* selectSessionList.Sum(o=>o.Count))
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.BonusNotEnough.GetValue();
                    result.Message = CodeEnum.BonusNotEnough.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 是否有付费会员限制
            if (activityModel.IsIncludeVipCard)
            {
                var vipRequst = new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                };
                try
                {
                    var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(request: vipRequst);
                    if (vipResponse.Code != 1 || vipResponse.Data == null || vipResponse.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                    {
                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = CodeEnum.ActivityCardLevel.GetDesc() + "[付费会员]";

                        return result;
                    }
                }
                catch
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.ActivityCardLevel.GetValue();
                    result.Message = CodeEnum.ActivityCardLevel.GetDesc() + "[付费会员,超时]";

                    return result;
                }
            }
            #endregion

            #region 是否有会员等级限制
            if (activityModel.IsNeedCardType)
            {
                #region 会员报名限制
                if (resMCardCode != CodeEnum.Success.GetValue())
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.MallCardIsNull.GetValue();
                    result.Message = CodeEnum.MallCardIsNull.GetDesc();

                    return result;
                }
                #endregion
                if (!activityModel.MallCardTypeIDList.Contains(request.CardTypeID))
                {
                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    result.Code = CodeEnum.ActivityCardLevel.GetValue();
                    result.Message = CodeEnum.ActivityCardLevel.GetDesc();

                    return result;
                }
            }
            #endregion

            #region 是否防刷验证
            var parentCategory = await ptRepo.GetParentCategory(mallId: request.MallID);
            if (parentCategory != null && parentCategory.ID > 0)
            {
                // 当启用了滑块验证时，跳过图形验证码校验（滑块验证替代图形验证码）
                if (parentCategory.IsAntiBrushing && activityModel.IsAntiBrushing && !parentCategory.IsEnableSliderVerification)
                {
                    if (string.IsNullOrEmpty(request.ImageKeyword) || string.IsNullOrEmpty(request.InputCode))
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        return result;
                    }
                    try
                    {
                        var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(
                            new Common.Service.ContractModel.CheckVCodeRequest()
                            {
                                MallID = request.MallID,
                                Type = 2,
                                Scene = MobileType.ActivitySign,
                                VCode = request.InputCode,
                                Keyword = request.ImageKeyword
                            });
                        if (resVC != null && resVC.Code == 1)
                        {

                        }
                        else
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                            // 回滚redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                            return result;
                        }
                    }
                    catch
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = CodeEnum.GraphicVcodeIsError.GetDesc();

                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        return result;
                    }
                }
            }
            #endregion

            #region 滑块验证
            if (parentCategory != null && parentCategory.ID > 0 && parentCategory.IsEnableSliderVerification && activityModel.IsAntiBrushing)
            {
                // 按 getCaptchaVersion 降级：返回 1 则跳过滑块验证
                var captchaVersionRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(
                    new Mc.Mall.ClientApp.Service.Proxy.GetCaptchaVersionRequest());
                if (captchaVersionRes != null && captchaVersionRes.Data == 1)
                {
                    // 降级：不进行滑块验证
                }
                else if (string.IsNullOrEmpty(request.SlideVerifyToken) || string.IsNullOrEmpty(request.SlideSessionId))
                {
                    result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                    result.Message = "滑块验证失败";

                    // 回滚redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                    return result;
                }
                else
                {
                    try
                    {
                        var slideRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.VerifySlideTokenAsync(
                            new Mc.Mall.ClientApp.Service.Proxy.VerifySlideTokenRequest
                            {
                                VerifyToken = request.SlideVerifyToken,
                                SessionId = request.SlideSessionId,
                                AppId = request.SlideAppId,
                                SceneId = request.SlideSceneId,
                                Ip = clientIp,
                                UserAgent = request.SlideUserAgent,
                                ClientType = request.SlideClientType,
                                ClientVersion = string.Empty
                            });
                        if (slideRes == null || slideRes.Data == null || slideRes.Data.Code != "0000")
                        {
                            result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                            result.Message = "滑块验证失败";

                            // 回滚redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                            return result;
                        }
                    }
                    catch
                    {
                        result.Code = CodeEnum.GraphicVcodeIsError.GetValue();
                        result.Message = "滑块验证失败";

                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        return result;
                    }
                }
            }
            #endregion

            #region 判断报名场次是否已经达到上限
            //获取活动下的报名记录
            var acitivitySignList = await promotionSignRepo.GetPromotionSigns(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
            if(acitivitySignList!=null && acitivitySignList.Count>0)
            {
                foreach(var item in selectSessionList)
                {
                    var sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                    if(sessionEn!=null)
                    {
                        var userSignList= acitivitySignList.FindAll(x => x.SessionID == item.SessionID);
                        if(userSignList!=null && userSignList.Count>0)
                        {
                            if(userSignList.Count >sessionEn.TotalCount)
                            {
                                // 回滚redis库存
                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                                result.Code = CodeEnum.NoValidSessions.GetValue();
                                result.Message = $"抱歉,{sessionEn.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(sessionEn.SessionStartTime)},{sessionEn.SessionStartTime.ToString("HH:mm")}-{sessionEn.SessionEndTime.ToString("HH:mm")}场次仅剩{sessionEn.RemainCount}人次";
                                return result;
                            }
                        }
                    }
                    else
                    {
                        // 回滚redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);

                        result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                        result.Message = "当前选择有无效场次传入,请重新选择";
                        return result;
                    }
                }
            }
            #endregion

            #region 增加报名数据
            var signTime = DateTime.Now;
            // 此次报名记录ID集合
            var currentSignIDList = new List<long>();
            // 此次报名记录列表
            var currentSignList = new List<PromotionSign>();
            foreach (var item in selectSessionList)
            {
                for(var i=0;i<item.Count;i++)
                {
                    var sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                    if(sessionEn!=null)
                    {
                        #region 增加报名数据
                        var insertEntity = GetData(request, activityModel.SessionType, activityModel.Version, sessionEn.ID);  //实体转换
                        insertEntity.PSingleFieldValueList = signFieldValueList;
                        insertEntity.UserName = nickName;
                        insertEntity.Status = Status.Freezed;
                        insertEntity.SessionEndTime = sessionEn.SessionEndTime;
                        insertEntity.SessionStartTime = sessionEn.SessionStartTime;
                        insertEntity.Avatar = avatar;
                        insertEntity.IdentityID = Guid.NewGuid().ToString();
                        insertEntity.ShopID = activityModel.ShopID;
                        insertEntity.ShopName = activityModel.ShopName;
                        insertEntity.IsMerchantCreation = activityModel.IsMerchantCreation;
                        insertEntity.IsAutoExpiredRefund = activityModel.IsAutoExpiredRefund;
                        insertEntity.AutoExpiredTime = sessionEn.SessionEndTime.AddMinutes(5);
                        insertEntity.SignTime = signTime;
                        insertEntity.SessionDay = actCycleDayLimitService.ChangeDataInt(sessionEn.SessionStartTime);
                        insertEntity.CardTypeId = request.CardTypeID;
                        insertEntity.CardTypeName = cardTitle;
                        insertEntity.SessionName = sessionEn.Name;
                        //添加报名（只生成部分报名数据）
                        await promotionSignRepo.InsertAsync(insertEntity);
                        currentSignIDList.Add(insertEntity.ID);
                        currentSignList.Add(insertEntity);
                        #endregion
                    }
                }
            }

            #endregion

            #region 生成支付单
            submitModel.IsNeedFee = false;
            decimal actualPayAmount = 0;
            //支付单是否生成成功
            var payOrderIsPass = true;
            var payOrderEn = new PayOrderResponse();
            if (activityModel.IsNeedFee && (activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed))
            {
                var payTotalAmount = activityModel.PayAmount * selectSessionList.Sum(o => o.Count);
                var importAmount = Math.Round(amount/100d , 2);
                result.Message = "";
                if (payTotalAmount <= importAmount)
                {
                    submitModel.IsNeedPayAmount = false;
                    submitModel.SignResult = true;
                }
                else
                {
                    submitModel.IsNeedFee = true;
                    try
                    {
                        var payOrderRequest = GetPayOrderRequest(orderId: orderId, promotion: activityModel, userId: request.UID, nowTime: nowTime, payUrl: request.CompletePay_Url,
                                                                 mintues: request.Pay_ExpireMintues, count: selectSessionList.Sum(o => o.Count),bAmount: amount);
                        actualPayAmount = payOrderRequest.Amount;
                        var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                        if (payOrderResponse.Code != (int)CodeEnum.Success)
                        {
                            //如果创建支付单失败 则把活动设置为失败
                            payOrderIsPass = false;
                        }
                        //支付单生成成功,修改信息
                        submitModel.SignResult = true;
                        payOrderEn = payOrderResponse.Data;
                        submitModel.PayUrl = request.Pay_Url.Replace("{mallid}", activityModel.MallID.ToString()).Replace("{oid}", payOrderEn.PayOrderId);

                    }
                    catch
                    {
                        payOrderIsPass = false;
                    }
                }
            }
            #endregion

            #region 支付单创建失败直接返回
            if (!payOrderIsPass)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "支付单创建失败";

                // 回滚redis库存
                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                await ClearUserSign(currentSignIDList);
                return result;
            }
            #endregion

            #region 循环减少场次表中的库存
            // 是否循环周期多场次
            var waitRoleBackSessionList = new List<ActivitySessionV2Model>();
            foreach(var sessionEn in selectSessionList)
            {
                //var promossionSess = await sessionRepo.FindOneAndUpdateAsync(x => x.ID == sessionEn.SessionID & x.RemainCount > 0, PromotionSessionRepo.Update.Inc(s => s.RemainCount, -sessionEn.Count));
                var promossionSess = await sessionRepo.ModifyRemaindCountInc(sessionID: sessionEn.SessionID, count: sessionEn.Count,isCycleSession: isCycleSession);
                if (promossionSess == null || promossionSess.ID<1)
                {
                    var sessionEntity = sessionList.Find(x => x.ID == sessionEn.SessionID);
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    if (sessionEntity != null)
                    {
                        result.Message = $"{sessionEntity.SessionStartTime.ToString("yyyy年MM月dd日")}{GetDateWeek(sessionEntity.SessionStartTime)},{sessionEntity.SessionStartTime.ToString("HH:mm")}-{sessionEntity.SessionEndTime.ToString("HH:mm")}场次名额不足";
                    }
                    #region 回滚被扣除库存的场次
                    await SessionStockRollBack(list: waitRoleBackSessionList);
                    #endregion

                    #region 回滚Redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                    #endregion

                    await ClearUserSign(currentSignIDList);
                    return result;
                }
                waitRoleBackSessionList.Add(new ActivitySessionV2Model
                {
                    SessionID=sessionEn.SessionID,
                    Count=sessionEn.Count
                });
            }

            #endregion

            #region 核销优惠核心配置 --从循环减少场次表中的库存
            var commPageRightID = "";
            var commPageGuid = Guid.NewGuid().ToString();
            if (activityModel.IsJoinDiscount.HasValue && activityModel.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(activityModel.CommpageID))
            {
                if (isCanDeducDiscount)
                {
                    var commPageOffRequest = new Mc.Discount.Service.ContractModel.DiscountCore.DeductRequest()
                    {
                        MallID = request.MallID,
                        BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                        SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                        BusinessID = activityModel.ID.ToString(),
                        SerialNo = commPageGuid,
                        UID = request.UID,
                        CardTypeID = request.CardTypeID
                    };

                    var tupleItem = await DiscountDeductV2(commPageOffRequest: commPageOffRequest, resetSessionList: resetSessionList, userID: request.UID);
                    if (tupleItem.Item1.Code == CodeEnum.Success.GetValue())
                    {
                        commPageRightID = tupleItem.Item2;
                    }
                    else if (tupleItem.Item1.Code == CodeEnum.ParkDiscountTimeOut.GetValue())
                    {
                        #region 如果超时则重试一次
                        tupleItem = await DiscountDeductV2(commPageOffRequest: commPageOffRequest, resetSessionList: resetSessionList, userID: request.UID);
                        if (tupleItem.Item1.Code == CodeEnum.Success.GetValue())
                        {
                            commPageRightID = tupleItem.Item2;
                        }
                        else
                        {
                            #region 第二次核销资格核销还是超时则直接回滚活动以及资格核心
                            // 活动
                            #region 回滚Redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                            #endregion

                            // 回滚扣除的场次库存
                            await SessionStockRollBack(list: waitRoleBackSessionList);

                            // 资格核心回滚
                            await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                            #endregion

                            await ClearUserSign(currentSignIDList);
                            return tupleItem.Item1;
                        }
                        #endregion
                    }
                    else
                    {  // 回滚扣除的场次库存
                        await SessionStockRollBack(list: waitRoleBackSessionList);
                        // 资格核心回滚
                        await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);

                        await ClearUserSign(currentSignIDList);
                        return tupleItem.Item1;
                    }
                }
            }
            #endregion

            #region 报名次数限制--周期报名次数限制
            var usedCycleLimitList = new List<UsedCycleLimit>();
            var actDayModelList = new List<ActDayLimitModel>();

            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
                activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0)
            {
                #region  周期循环 查询订单数据
                // 周期循环 查询订单数据
                var startTime = nowTime.Date;
                var endTime = nowTime.AddDays(1).Date;
                if (activityModel.CycleLimitType == 2)
                {
                    // 按周
                    // 计算当前是星期几（周一是 1，周日是 0 或 7）
                    int diff = nowTime.DayOfWeek == DayOfWeek.Sunday ? -6 : (1 - (int)nowTime.DayOfWeek);
                    // 获取本周周一零点
                    DateTime monday = nowTime.Date.AddDays(diff);
                    // 如果你需要 DateTime 类型的零点
                    startTime = monday.Date;
                    endTime = startTime.AddDays(7);
                }
                else if (activityModel.CycleLimitType == 4)
                {
                    // 按月
                    // 构造当月1号零点
                    startTime = new DateTime(nowTime.Year, nowTime.Month, 1);
                    endTime = startTime.AddMonths(1);
                }
                var getOrderList = await activityRepo.GetUserSignOrderList(userID: request.UID, actID: request.PromotionID, startTime: startTime, endTime: endTime);
                if (getOrderList != null && getOrderList.Count > 0)
                {
                    // 已有
                    var persionQuantity = getOrderList.Count;
                    var sessionSignList = getOrderList.Select(o => o.SessionID).Distinct().ToList(); // 已报名的场次
                    sessionSignList.AddRange(selectSessionList.Select(o => o.SessionID).Distinct().ToList()); //加上当次报名的场次
                    sessionSignList = sessionSignList.Distinct().ToList();//去重 等于报名的场次数量
                    //1、每日；2、每周、4、每月
                    var limitType = activityModel.CycleLimitType;
                    var limitTypeStr = limitType == 2 ? "每周" : (limitType == 4 ? "每月" : "每日");
                    // 当前报名的人次
                    var signCount = selectSessionList.Sum(o => o.Count);
                    if (sessionSignList.Count > activityModel.CycleSessionLimit)
                    {
                        #region 回滚被扣除库存的场次
                        await SessionStockRollBack(list: waitRoleBackSessionList);
                        #endregion

                        #region 回滚Redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                        #endregion

                        #region 回滚报名数据
                        await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                        #endregion

                        result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                        result.Message = $"{limitTypeStr}最多可报名{activityModel.CycleSessionLimit}个场次";
                        return result;
                    }
                    if (persionQuantity + signCount > activityModel.CyclePersionLimit)
                    {
                        #region 回滚被扣除库存的场次
                        await SessionStockRollBack(list: waitRoleBackSessionList);
                        #endregion

                        #region 回滚Redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                        #endregion

                        #region 回滚报名数据
                        await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                        #endregion

                        result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                        result.Message = $"{limitTypeStr}最多可报名{activityModel.CyclePersionLimit}人次";
                        return result;
                    }
                }

                #endregion
/*
                var useLimitResult = await actCycleLimitService.UseCycleLimit(activityModel, selectSessionList: selectSessionList, userID: request.UID, nowTime: nowTime);
                if (!useLimitResult.IsUseSuccess)
                {
                    #region 回滚被扣除库存的场次
                    await SessionStockRollBack(list: waitRoleBackSessionList);
                    #endregion

                    #region 回滚Redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                    #endregion

                    #region 回滚报名数据
                    await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                    #endregion

                    result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                    result.Message = useLimitResult.Mess;
                    return result;

                }
                else
                {
                    usedCycleLimitList = useLimitResult.UsedCycleLimits;
                }
*/
                //判断周期循环且是单日限制
                if(activityModel.DayCycleSessionLimit.HasValue && activityModel.DayCycleSessionLimit.Value > 0 && activityModel.DayCyclePersionLimit.HasValue && activityModel.DayCyclePersionLimit.Value > 0 && userSignStatisticList.Count>0)
                {
                    var sessionDays = userSignStatisticList.Select(o => o.Date).ToList();
                    // 查询用户活动订单数据
                    var userOrders = await activityRepo.GetUserOrderListByDay(userID: request.UID, actID: request.PromotionID, sessionDays: sessionDays);
                    if(userOrders != null && userOrders.Count > 0)
                    {
                        var orderGroups = userOrders.GroupBy(o => o.SessionDay);
                        foreach(var orderGroup in orderGroups)
                        {
                            //orderGroup.Key  //场次日期
                            // orderGroup.Count(); //人次
                            var signPersionCount = 0;//此次进入报名人次
                            var signSessionIdList = new List<long>();//此次进入报名场次
                            var currentSignDaySession = userSignStatisticList.Find(x => x.Date == orderGroup.Key);
                            if(currentSignDaySession != null)
                            {
                                signPersionCount = currentSignDaySession.PersionCount;
                                signSessionIdList = currentSignDaySession.SessionIdList;
                            }
                            var orderGroupList = orderGroup.ToList();
                            signPersionCount += orderGroupList.Count;
                            signSessionIdList.AddRange(orderGroupList.Select(o => o.SessionID).ToList());
                            signSessionIdList = signSessionIdList.Distinct().ToList();
                            if(activityModel.DayCyclePersionLimit.Value < signPersionCount)
                            {
                                #region 回滚被扣除库存的场次
                                await SessionStockRollBack(list: waitRoleBackSessionList);
                                #endregion

                                #region 回滚Redis库存
                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                #endregion

                                #region 回滚报名数据
                                await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                #endregion

                                result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                result.Message = $"单日{orderGroup.Key}最多可报名{activityModel.DayCyclePersionLimit.Value}个人次";
                                return result;
                            }
                            else if(activityModel.DayCycleSessionLimit.Value < signSessionIdList.Count)
                            {
                                #region 回滚被扣除库存的场次
                                await SessionStockRollBack(list: waitRoleBackSessionList);
                                #endregion

                                #region 回滚Redis库存
                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                #endregion

                                #region 回滚报名数据
                                await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                #endregion

                                result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                result.Message = $"单日{orderGroup.Key}最多可报名{activityModel.DayCycleSessionLimit.Value}个场次";
                                return result;
                            }

                        }
                    }

                    actDayModelList = await actCycleDayLimitService.UseDayLimit(activityModel, sessionList, request.UID, selectSessionList);
                }

            }
            #endregion

            #region 增加统计数据 多场次独有
            if (activityModel.SessionType == PromotionSessionType.Multi)
            {
                // 查询用户所有报名次数统计
                var signStatisticList = await activitySignStatRepo.GetSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                // 查询用户所有场次报名统计
                var activitySignStatList = await activitySignStatRepo.GetList(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                // 活动报名统计信息
                var signStatEn = new ActivitySignStatistics();

                #region 增加统计数据

                #region 活动下 只有成功一次统计 统计失败则直接返回 成功则进入到下一步  所以没有回滚统计库存操作
                var activityStaticEn = new ActivityStaticModel();
                if (signStatisticList == null || signStatisticList.Count < 1)
                {
                    #region 新增用户报名总次数统计数据
                    signStatEn = new ActivitySignStatistics();
                    signStatEn.Count = selectSessionList.Sum(o => o.Count);
                    signStatEn.MallID = request.MallID;
                    signStatEn.PromotionID = request.PromotionID;
                    signStatEn.SessionID = 0;// 活动下的统计不需要记录场次ID sessionEn.ID;
                    signStatEn.StatisticsType = 1;
                    signStatEn.UserID = request.UID;
                    if (userSignLimit < 1 || userSignLimit >= signStatEn.Count)
                    {
                        // 没有设置限制或者设置的限制数量大于等于当前新增数量
                        try
                        {
                            await activitySignStatRepo.InsertAsync(entity: signStatEn);
                            activityStaticEn.ID = signStatEn.ID;
                            activityStaticEn.Count = signStatEn.Count;
                        }
                        catch
                        {
                            var signStaticsList = await activitySignStatRepo.GetBasicSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID);
                            if(signStaticsList != null && signStaticsList.Count>0)
                            {
                                var signStaticsEn = signStaticsList[0];
                                if (userSignLimit < 1)
                                {
                                    activityStaticEn.ID = signStaticsEn.ID;
                                    activityStaticEn.Count = selectSessionList.Sum(o => o.Count);
                                    await activitySignStatRepo.UpdateSignCount(staticID: signStaticsEn.ID, count: selectSessionList.Sum(o => o.Count));
                                }
                                else
                                {
                                    var limitCount = userSignLimit - selectSessionList.Sum(o => o.Count);
                                    if (limitCount < 0)
                                    {
                                        #region 回滚被扣除库存的场次
                                        await SessionStockRollBack(list: waitRoleBackSessionList);
                                        #endregion

                                        #region 回滚Redis库存
                                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                        #endregion

                                        #region 回滚报名数据
                                        await ResetSignRecord(mallID:request.MallID,promotionID:request.PromotionID,userID:request.UID,signIdList: currentSignIDList);
                                        #endregion

                                        #region 回滚报名次数统计数据--周期限购
                                        await actCycleLimitService.ResetUse(usedCycleLimitList);
                                        #endregion

                                        result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                                        result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();

                                        return result;
                                    }
                                    else
                                    {
                                        var updateEn = await activitySignStatRepo.UpdateSignCount(staticID: signStaticsEn.ID, count: selectSessionList.Sum(o => o.Count), limitCount: limitCount);
                                        if (updateEn == null)
                                        {
                                            #region 回滚被扣除库存的场次
                                            await SessionStockRollBack(list: waitRoleBackSessionList);
                                            #endregion

                                            #region 回滚Redis库存
                                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                            #endregion

                                            #region 回滚报名数据
                                            await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                            #endregion

                                            #region 回滚报名次数统计数据--周期限购
                                            await actCycleLimitService.ResetUse(usedCycleLimitList);
                                            #endregion

                                            result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                                            result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();
                                            return result;
                                        }
                                        else
                                        {
                                            activityStaticEn.ID = updateEn.ID;
                                            activityStaticEn.Count = selectSessionList.Sum(o => o.Count);
                                        }
                                    }
                                }
                            }                            
                        }
                    }
                    else
                    {
                        #region 回滚被扣除库存的场次
                        await SessionStockRollBack(list: waitRoleBackSessionList);
                        #endregion

                        #region 回滚Redis库存
                        SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                        #endregion

                        #region 回滚报名数据
                        await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                        #endregion

                        #region 回滚报名次数统计数据--周期限购
                        await actCycleLimitService.ResetUse(usedCycleLimitList);
                        #endregion

                        result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                        result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();
                        return result;
                    }
                    #endregion
                }
                else
                {                   
                    var signStatisticEn = signStatisticList[0];
                    if (signStatisticEn != null && signStatisticEn.ID > 0)
                    {
                        if (userSignLimit < 1)
                        {
                            activityStaticEn.ID = signStatisticEn.ID;
                            activityStaticEn.Count = selectSessionList.Sum(o => o.Count);
                            await activitySignStatRepo.UpdateSignCount(staticID: signStatisticEn.ID, count: selectSessionList.Sum(o => o.Count));
                        }
                        else
                        {
                            var limitCount = userSignLimit - selectSessionList.Sum(o => o.Count);
                            if(limitCount<0)
                            {
                                #region 回滚被扣除库存的场次
                                await SessionStockRollBack(list: waitRoleBackSessionList);
                                #endregion

                                #region 回滚Redis库存
                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                #endregion

                                #region 回滚报名数据
                                await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                #endregion

                                #region 回滚报名次数统计数据--周期限购
                                await actCycleLimitService.ResetUse(usedCycleLimitList);
                                #endregion

                                result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                                result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();
                                return result;
                            }
                            else
                            {
                                var updateEn = await activitySignStatRepo.UpdateSignCount(staticID: signStatisticEn.ID, count: selectSessionList.Sum(o => o.Count), limitCount: limitCount);
                                if(updateEn==null)
                                {
                                    #region 回滚被扣除库存的场次
                                    await SessionStockRollBack(list: waitRoleBackSessionList);
                                    #endregion

                                    #region 回滚Redis库存
                                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                    #endregion

                                    #region 回滚报名数据
                                    await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                    #endregion

                                    #region 回滚报名次数统计数据--周期限购
                                    await actCycleLimitService.ResetUse(usedCycleLimitList);
                                    #endregion

                                    result.Code = CodeEnum.ActivityUserSignLimit.GetValue();
                                    result.Message = CodeEnum.ActivityUserSignLimit.GetDesc();
                                    return result;
                                }
                                else
                                {
                                    activityStaticEn.ID = updateEn.ID;
                                    activityStaticEn.Count = selectSessionList.Sum(o => o.Count);
                                }
                            }
                        }
                    }
                }
                #endregion

                #region 场次下
                var sessionStaticList = new List<ActivityStaticModel>();
                if (activitySignStatList == null || activitySignStatList.Count < 1)
                {
                    foreach (var requestSessionEn in selectSessionList)
                    {
                        var sessionEn = sessionList.Find(x => x.ID == requestSessionEn.SessionID);
                        if (sessionEn != null)
                        {
                            #region 新增用户报名总次数统计数据
                            signStatEn = new ActivitySignStatistics();
                            signStatEn.Count = requestSessionEn.Count;
                            signStatEn.MallID = request.MallID;
                            signStatEn.PromotionID = request.PromotionID;
                            signStatEn.SessionEndTime = sessionEn.SessionEndTime;
                            signStatEn.SessionID = sessionEn.ID;
                            signStatEn.SessionStartTime = sessionEn.SessionStartTime;
                            signStatEn.StatisticsType = 2;
                            signStatEn.UserID = request.UID;
                            if (signSissionlimit < 1 || signSissionlimit >= signStatEn.Count)
                            {
                                try
                                {
                                    await activitySignStatRepo.InsertAsync(entity: signStatEn);
                                    sessionStaticList.Add(new ActivityStaticModel()
                                    {
                                        ID = signStatEn.ID,
                                        Count = requestSessionEn.Count
                                    });
                                }
                                catch
                                {
                                    // 存在数据 查询
                                    var staticEn = await activitySignStatRepo.GetStaticEntity(mallID: request.MallID, promotionID: request.PromotionID,
                                                                                            sessionID: requestSessionEn.SessionID, userID: request.UID);
                                    if(staticEn!=null)
                                    {
                                        var limitCount = userSignLimit - requestSessionEn.Count;
                                        if(limitCount<0)
                                        {
                                            #region 回滚统计库存
                                            await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                            #endregion

                                            #region 回滚被扣除库存的场次
                                            await SessionStockRollBack(list: waitRoleBackSessionList);
                                            #endregion

                                            #region 回滚Redis库存
                                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                            #endregion

                                            #region 回滚报名数据
                                            await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                            #endregion

                                            #region 回滚报名次数统计数据--周期限购
                                            await actCycleLimitService.ResetUse(usedCycleLimitList);
                                            #endregion

                                            result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                            result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                            return result;
                                        }else
                                        {
                                            var findOneEn = await activitySignStatRepo.UpdateSignCount(staticID: staticEn.ID, count: requestSessionEn.Count, limitCount: limitCount);
                                            if (findOneEn == null)
                                            {
                                                #region 回滚统计库存
                                                await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                                #endregion

                                                #region 回滚被扣除库存的场次
                                                await SessionStockRollBack(list: waitRoleBackSessionList);
                                                #endregion

                                                #region 回滚Redis库存
                                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                                #endregion

                                                #region 回滚报名数据
                                                await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                                #endregion

                                                #region 回滚报名次数统计数据--周期限购
                                                await actCycleLimitService.ResetUse(usedCycleLimitList);
                                                #endregion

                                                result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                                result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                                return result;
                                            }
                                            else
                                            {
                                                sessionStaticList.Add(new ActivityStaticModel()
                                                {
                                                    ID = findOneEn.ID,
                                                    Count = requestSessionEn.Count
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                #region 回滚统计库存
                                await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                #endregion

                                #region 回滚被扣除库存的场次
                                await SessionStockRollBack(list: waitRoleBackSessionList);
                                #endregion

                                #region 回滚Redis库存
                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                #endregion

                                #region 回滚报名数据
                                await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                #endregion

                                #region 回滚报名次数统计数据--周期限购
                                await actCycleLimitService.ResetUse(usedCycleLimitList);
                                #endregion

                                result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                return result;
                            }
                            #endregion
                        }
                    }
                }
                else
                {
                    #region 存在统计数据 但也有可能不是所有的场次都有统计
                    foreach (var item in selectSessionList)
                    {
                        var signStaticEn = activitySignStatList.Find(x => x.SessionID == item.SessionID);
                        if (signStaticEn != null)
                        {
                            if (signSissionlimit<1)
                            {
                                try
                                {
                                    await activitySignStatRepo.UpdateSignCount(staticID: signStaticEn.ID, count: item.Count);
                                    sessionStaticList.Add(new ActivityStaticModel()
                                    {
                                        ID = signStaticEn.ID,
                                        Count = item.Count
                                    });
                                }
                                catch
                                {
                                    #region 触发了唯一索引
                                    // 存在数据 查询
                                    var staticEn = await activitySignStatRepo.GetStaticEntity(mallID: request.MallID, promotionID: request.PromotionID,
                                                                                            sessionID: signStaticEn.SessionID, userID: request.UID);
                                    if (staticEn != null)
                                    {
                                        var limitCount = userSignLimit - item.Count;
                                        if (limitCount < 0)
                                        {
                                            #region 回滚统计库存
                                            await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                            #endregion

                                            #region 回滚被扣除库存的场次
                                            await SessionStockRollBack(list: waitRoleBackSessionList);
                                            #endregion

                                            #region 回滚Redis库存
                                            SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                            #endregion

                                            #region 回滚报名数据
                                            await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                            #endregion

                                            #region 回滚报名次数统计数据--周期限购
                                            await actCycleLimitService.ResetUse(usedCycleLimitList);
                                            #endregion
                                            result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                            result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                            return result;
                                        }
                                        else
                                        {
                                            var findOneEn = await activitySignStatRepo.UpdateSignCount(staticID: staticEn.ID, count: item.Count, limitCount: limitCount);
                                            if (findOneEn == null)
                                            {
                                                #region 回滚统计库存
                                                await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                                #endregion

                                                #region 回滚被扣除库存的场次
                                                await SessionStockRollBack(list: waitRoleBackSessionList);
                                                #endregion

                                                #region 回滚Redis库存
                                                SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                                #endregion

                                                #region 回滚报名数据
                                                await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                                #endregion

                                                #region 回滚报名次数统计数据--周期限购
                                                await actCycleLimitService.ResetUse(usedCycleLimitList);
                                                #endregion
                                                result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                                result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                                return result;
                                            }
                                            else
                                            {
                                                sessionStaticList.Add(new ActivityStaticModel()
                                                {
                                                    ID = findOneEn.ID,
                                                    Count = item.Count
                                                });
                                            }
                                        }
                                    }
                                    #endregion
                                }
                            }
                            else
                            {
                                var limitCount= userSignLimit - item.Count;
                                var findOneEn = await activitySignStatRepo.UpdateSignCount(staticID: signStaticEn.ID, count: item.Count, limitCount: limitCount);
                                if(findOneEn==null)
                                {
                                    #region 回滚统计库存
                                    await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                    #endregion

                                    #region 回滚被扣除库存的场次
                                    await SessionStockRollBack(list: waitRoleBackSessionList);
                                    #endregion

                                    #region 回滚Redis库存
                                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                    #endregion

                                    #region 回滚报名数据
                                    await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                    #endregion

                                    #region 回滚报名次数统计数据--周期限购
                                    await actCycleLimitService.ResetUse(usedCycleLimitList);
                                    #endregion
                                    result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                    result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                    return result;
                                }
                                else
                                {
                                    sessionStaticList.Add(new ActivityStaticModel()
                                    {
                                        ID = findOneEn.ID,
                                        Count = item.Count
                                    });
                                }
                            }
                        }
                        else
                        {
                            #region 找不到则需要新增
                            var sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                            if (sessionEn != null && sessionEn.ID > 0)
                            {
                                signStatEn = new ActivitySignStatistics();
                                signStatEn.Count = item.Count;
                                signStatEn.MallID = request.MallID;
                                signStatEn.PromotionID = request.PromotionID;
                                signStatEn.SessionEndTime = sessionEn.SessionEndTime;
                                signStatEn.SessionID = sessionEn.ID;
                                signStatEn.SessionStartTime = sessionEn.SessionStartTime;
                                signStatEn.StatisticsType = 2;
                                signStatEn.UserID = request.UID;
                                if (signSissionlimit < 1 || signSissionlimit >= signStatEn.Count)
                                {
                                    await activitySignStatRepo.InsertAsync(entity: signStatEn);
                                    sessionStaticList.Add(new ActivityStaticModel()
                                    {
                                        ID = signStatEn.ID,
                                        Count = item.Count
                                    });
                                }
                                else
                                {
                                    #region 回滚统计库存
                                    await ResetStaticStock(activityStatic: activityStaticEn, sissionStaticList: sessionStaticList);
                                    #endregion

                                    #region 回滚被扣除库存的场次
                                    await SessionStockRollBack(list: waitRoleBackSessionList);
                                    #endregion

                                    #region 回滚Redis库存
                                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                                    #endregion

                                    #region 回滚报名数据
                                    await ResetSignRecord(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID, signIdList: currentSignIDList);
                                    #endregion

                                    #region 回滚报名次数统计数据--周期限购
                                    await actCycleLimitService.ResetUse(usedCycleLimitList);
                                    #endregion

                                    result.Code = CodeEnum.ActivityUserSingleSignLimit.GetValue();
                                    result.Message = CodeEnum.ActivityUserSingleSignLimit.GetDesc();
                                    return result;
                                }
                            }
                            #endregion
                        }
                    }
                    #endregion
                }
                #endregion

                #endregion

            }
            #endregion

            #region 增加订单数据
            var requestSignCount = selectSessionList.Sum(o => o.Count);
            var signSessionList = new List<SignSession>();
            foreach(var item in selectSessionList)
            {
                signSessionList.Add(new SignSession()
                {
                    SessionID=item.SessionID,
                    Count=item.Count
                });
            }
            
            var orderTuple = GetOrderDataV3(promotion: activityModel, payCenterOrderID: payOrderEn.PayOrderId, orderNo: orderId, userId: request.UID,
                                            mobile: request.Mobile, sessionList: signSessionList, nowTime: nowTime, minute: request.Pay_ExpireMintues,
                                            userName: nickName, count: requestSignCount, signIDList: currentSignIDList, commPageRightID: commPageRightID,
                                            commPageGuid: commPageGuid, isEmpower: request.IsEmpower, realNameList: realList, authApplyID: request.AuthApplyID);
            //增加订单数据
            var promotionOrder = orderTuple.Item1;
            var firstSign = currentSignList.OrderBy(sign => sign.SessionStartTime).FirstOrDefault();
            if (firstSign != null)
                promotionOrder.ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(firstSign.SessionStartTime, firstSign.SessionDay);
            promotionOrder.BusinessTaskID = request.TaskID;
            promotionOrder.BusinessShareID = request.ShareUserID;
            promotionOrder.IsUseDiscount = false;
            promotionOrder.IsAutoExpiredRefund = activityModel.IsAutoExpiredRefund;
            promotionOrder.AutoExpiredStatus = 0;
            promotionOrder.OrderIp = clientIp;
            promotionOrder.ActualPayAmount = Convert.ToDecimal(activityModel.PayAmount * requestSignCount);            
            if ((activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed) && 
                actualPayAmount < Convert.ToDecimal(activityModel.PayAmount * requestSignCount))
            {
                promotionOrder.IsUseDiscount = true;
                promotionOrder.ActualPayAmount = actualPayAmount;
                promotionOrder.BenefitAmout = amount;
                promotionOrder.OrderRecord = orderRecord;
                promotionOrder.OrderRightsID = rightId;
            }
            promotionOrder.SignTime = signTime;
            await activityRepo.InsertAsync(entity: promotionOrder);
            //增加订单log
            var promotionOrderLog = orderTuple.Item2;
            await orderLogRepo.InsertAsync(entity: promotionOrderLog);

            submitModel.OrderID = promotionOrder.ID;

            #endregion

            #region 优惠核心
            //if (!string.IsNullOrEmpty(request.OrderRecordRightID))
            if((request.RightsList !=null && request.RightsList.Count>0))
            {
                if (amount <= 0)
                {
                    #region 第二次核销资格核销还是超时则直接回滚活动以及资格核心
                    // 活动
                    #region 回滚Redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                    #endregion

                    // 回滚扣除的场次库存
                    await SessionStockRollBack(list: waitRoleBackSessionList);

                    // 资格核心回滚
                    await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                    #endregion

                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "优惠金额异常";
                    return result;
                }
                var isUseSuccess = true;
                var useMess = "";
                if (request.RightsList != null && request.RightsList.Count > 0)
                {
                    var rightIdList = new List<Park.DiscountCore.ContractModel.RightsModel>();
                    if (request.RightsList != null && request.RightsList.Count > 0)
                    {
                        Park.DiscountCore.ContractModel.RightsModel rightsModel;
                        foreach (var item in request.RightsList)
                        {
                            rightsModel = new Park.DiscountCore.ContractModel.RightsModel();
                            rightsModel.OrderRecord = item.OrderRecord;
                            rightsModel.RightsID = item.RightsID;
                            rightsModel.RightsName = item.RightsName;
                            rightsModel.RightsType = item.RightsType;
                            rightsModel.Amount = item.Amount;
                            rightsModel.Minutes = item.Minutes;
                            rightIdList.Add(rightsModel);
                        }
                    }
                    var extendFieldsModel = new ActivityExtendModel();
                    extendFieldsModel.Name = activityModel.Name;
                    extendFieldsModel.OrderNo = promotionOrder.OrderNo;
                    extendFieldsModel.ActID = promotionOrder.PromotionID.ToString();
                    var extendsModle = "";
                    try
                    {
                        extendsModle = extendFieldsModel.ToJson();
                    }
                    catch
                    {

                    }
                    var useDiscountParam = new Park.DiscountCore.ContractModel.DeductDiscountRequest()
                    {
                        MallID = request.MallID,
                        BusiType = 3,
                        //BusiID = request.PromotionID.ToString(),
                        BusinessID = promotionOrder.ID.ToString(),
                        UID = request.UID,
                        rightsList = rightIdList,
                        ExtendFields = extendsModle
                    };
                    var useResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.DeductDiscounts(useDiscountParam);
                    if (useResult.Code != 1)
                    {
                        isUseSuccess = false;
                        useMess = useResult.Message;
                    }
                }
                if (!isUseSuccess)
                {
                    #region 第二次核销资格核销还是超时则直接回滚活动以及资格核心
                    // 活动
                    #region 回滚Redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                    #endregion

                    // 回滚扣除的场次库存
                    await SessionStockRollBack(list: waitRoleBackSessionList);

                    // 资格核心回滚
                    await ReceiveRollBack(promotion: activityModel, userID: request.UID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);

                    #region 回滚报名次数统计数据--周期限购
                    await actCycleLimitService.ResetUse(usedCycleLimitList);
                    #endregion

                    #endregion

                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = useMess;
                    return result;
                }
            }
            #endregion

            #region 扣减积分
            if (activityModel.IsNeedSign && (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed))
            {
                //扣除积分是否通过
                var isDeclareBouns = false;

                #region 拼接扣除积分参数
                var jsonStr = new { BID = activityModel.ID, BName = activityModel.Name };
                var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID,
                    Bonus = -activityModel.DeductionBonus* requestSignCount,// 每个场次需扣除积分 * 报名的场次数量
                    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                    BonusTime = DateTime.Now,
                    RefID = orderId,
                    Reason = "积分参加活动",
                    Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
                };
                #endregion

                #region 调用扣除积分
                try
                {
                    var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                    //不属于直接扣除成功和已经扣除成功过的Code都算失败
                    if (bonusResponse.Code == CodeEnum.Success.GetValue())
                    {
                        #region 积分扣除成功

                        //更改报名记录里面的积分
                        await promotionSignRepo.ModifySignDeductionBonus(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID,
                                                                         signIdList: currentSignIDList, deductionBonus: activityModel.DeductionBonus);

                        //更改订单状态
                        var tupleOrder2 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingSuccess, payCenterOrderID: "");
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder2.Item1);
                        submitModel.SignResult = true;
                        isDeclareBouns = true;
                        #endregion
                    }
                    else
                    {
                        #region 积分扣除失败 任务回滚库存数据

                        //增加任务退库存
                        await ModifyBonusFailV3(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, actionType: ActionType.RefundStock, userId: request.UID, tryCount: tryCount, actionTaskMsg: "退库存");
                        //更改订单状态
                        var tupleOrder = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingFaile, payCenterOrderID: "");
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder.Item1);
                        submitModel.SignResult = false;
                        isDeclareBouns = true;
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = bonusResponse.Message;
                        return result;

                        #endregion
                    }
                }
                catch (Exception ex)
                {
                    #region 扣除积分报错 任务回滚库存数据
                    //增加任务退库存
                    await ModifyBonusFailV3(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, actionType: ActionType.RefundStock, userId: request.UID, tryCount: tryCount, actionTaskMsg: "退库存");
                    //更改订单状态
                    var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingFaile, payCenterOrderID: "");
                    //增加订单日志
                    await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                    submitModel.SignResult = false;
                    isDeclareBouns = true;
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = ex.Message;
                    return result;
                    #endregion
                }
                #endregion

                if (!isDeclareBouns)
                {
                    #region 回滚被扣除库存的场次
                    await SessionStockRollBack(list: waitRoleBackSessionList);
                    #endregion

                    #region 回滚Redis库存
                    SessionRedisStockRollBack(list: resetSessionList, userID: request.UID);
                    #endregion

                    #region 回滚报名次数统计数据--周期限购
                    await actCycleLimitService.ResetUse(usedCycleLimitList);
                    #endregion

                    if (request.RightsList != null && request.RightsList.Count > 0)
                    {
                        try
                        {
                            var discountResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                            {
                                MallID = request.MallID,
                                BusiType = 3,
                                //BusiID = request.PromotionID.ToString(),
                                BusinessID = promotionOrder.ID.ToString(),
                                UID = request.UID
                            });
                            if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                            {
                                await AddActivityDiscount(promotionOrder);
                            }
                            else
                            {
                                promotionOrder.OrderRightsID.Split(',').ToList().ForEach(x =>
                                         useCouponReop.DeleteOneAsync(u => u.MallID == promotionOrder.MallID && u.UID == promotionOrder.UserID && u.CouponCode == x));
                            }
                        }
                        catch(Exception ex)
                        {
                            await AddActivityDiscount(promotionOrder, desc: ex.Message);
                        }
                    }

                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "扣除积分出现问题";
                    return result;
                }
            }
            #endregion                       

            #region 订单状态更新
            //如果活动紧紧积分支付则更改订单状态为已支付            
            if (activityModel.PayType == PromotionPayType.AllBonus)
            {
                await activityRepo.ModifyOrderStatus(id: promotionOrder.ID);
                //订单日志
                promotionOrderLog.OrderStatusOld = promotionOrder.OrderStatus;
                promotionOrderLog.OrderStatusNew = PromotionOrderStatus.Payed;
                if (activityModel.IsMultiSession && activityModel.SessionType == PromotionSessionType.Multi)
                {
                    promotionOrderLog.OperateDesc = $"系统任务-->合单单号:{orderId}积分扣减成功订单状态变更为已支付";
                }
                else
                {
                    promotionOrderLog.OperateDesc = string.Format("系统任务-->积分扣减成功订单状态变更为已支付");
                }
                promotionOrderLog.ID = "";
                await orderLogRepo.InsertAsync(promotionOrderLog);
            }
            #endregion

            #region 如果是多场次开启了次数限制 且开启了周期次数限制
            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
                activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0 && usedCycleLimitList != null && usedCycleLimitList.Count > 0)
            {
                var userUseLimitRecord = new Entity.Activity.ActCycleLimitUseRecord()
                {
                    MallID = activityModel.MallID,
                    ActID = activityModel.ID,
                    UserID = request.UID,
                    OrderNo = promotionOrder.OrderNo,
                    LimitItemList = new List<Entity.Activity.ActCycleLimitUseRecordItem>()
                };
                foreach(var item in usedCycleLimitList)
                {
                    userUseLimitRecord.LimitItemList.Add(new Entity.Activity.ActCycleLimitUseRecordItem()
                    {
                        LimitType = item.LimitType,
                        IsSession = item.IsSession,
                        LimitID = item.LimitID,
                        UseCount = item.UseCount,
                        UseSessionIdList = item.UseSessionIdList,
                        SessionLimitItems = item.SessionLimitItems
                    });
                }
                await actCycleLimitUseRecordRepo.InsertAsync(userUseLimitRecord);
            }
                #endregion

                #region 如果是与金钱无关的支付则直接发券
                //if (activityModel.PayType != PromotionPayType.AllMoney && activityModel.PayType != PromotionPayType.Mixed)
                if ((activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Free) ||
                    ((activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed) && !submitModel.IsNeedPayAmount)
                    )
            {
                if (activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed)
                {
                    //进入此处说明已经全额免费了 订单状态变为已支付
                    await activityRepo.ModifyPayStatus(orderID: promotionOrder.ID);
                }
                // 查询最新PromotionOrder数据
                promotionOrder = await activityRepo.GetOrder(orderID: promotionOrder.ID);
                // 拆单后的子订单集合 不需要支付的直接拆单
                var childOrderList = await SplitTheBill(order: promotionOrder, signList: currentSignList, activityEntity: activityModel, actualPayAmount: actualPayAmount);
                submitModel.OrderIDList = childOrderList.Select(o => o.ID).ToList();
                submitModel.SessionIDList = sessionList.Select(o => o.ID).ToList();

                var firstOrderEn = childOrderList.FirstOrDefault();
                submitModel.OrderID = firstOrderEn.ID;
                submitModel.SessionID = firstOrderEn.SessionID;

                if (activityModel.IsAudit)
                {
                    #region 需要审核
                    submitModel.SignResult = true;

                    // 报名状态改为未审核
                    await promotionSignRepo.ModifySignInValidate(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID,
                                                                         signIdList: currentSignIDList, type: 1);
                    // 把订单状态改为待审核
                    foreach(var orderItem in childOrderList)
                    {
                        //订单状态也更改为待审核                       
                        await activityRepo.UpdateSignStatus(orderId: orderItem.ID, signStatus: PromotionSignStatus.UnAudited);

                    }
                    result.Data = submitModel;

                    PushAuditingToMQ(order: promotionOrder, actEn: activityModel);

                    #endregion
                }
                else
                {
                    #region 不需要审核 直接发券

                    //把报名记录里面的是否无效数据改为false                   
                    await promotionSignRepo.ModifySignInValidate(mallID: request.MallID, promotionID: request.PromotionID, userID: request.UID,
                                                                         signIdList: currentSignIDList);
                    #region 拼接发券参数
                    
                    var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                    coupReq.IsAllSuccess = true;
                    coupReq.MallID = request.MallID;
                    coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                    coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                    coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                    
                    coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    foreach(var orderItem in childOrderList)
                    {
                        var sessionEn = sessionList.Find(x => x.ID == orderItem.SessionID);
                        if(sessionEn != null)
                        {
                            var userCouponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                            {
                                BussinessID = orderItem.OrderNo,
                                NickName = nickName,
                                UserName = userName,
                                CardNo = request.CardNo,
                                Mobile = request.Mobile,
                                PICMID = activityModel.RewardPlanList[0].RefID,
                                TraceID = orderItem.OrderNo,
                                UserID = request.UID,
                                EnableTimeC = sessionEn.EnterStartTime,
                                OverdueTimeC = sessionEn.SessionEndTime > DateTime.Now.AddYears(3) ? DateTime.Now.AddYears(3).AddSeconds(-1) : sessionEn.SessionEndTime,
                                EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime),                                
                            };
                            if (GetNameChart(orderItem.RealName) != "")
                            {
                                userCouponRequest.RemarkNodeList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode>
                                {
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue =GetNameChart(orderItem.RealName)
                                    },
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue =GetCardChart(orderItem.IDCard)
                                    }
                                };
                            }
                            coupReq.UserList.Add(userCouponRequest);
                        }
                    }
                    #endregion

                    try
                    {
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                               sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            #region 发券失败则 增加发券任务再次重试

                            submitModel.SignResult = true;
                            foreach (var childOrderEn in childOrderList)
                            {
                                //发券失败 原则上不会出现
                                await ModifyBonusFailV3(promotion: activityModel, order: childOrderEn, orderNo: childOrderEn.OrderNo, signId: childOrderEn.SignID, sessionId: childOrderEn.SessionID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券", isEmpower: request.IsEmpower);
                                //更改订单状态
                                var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: childOrderEn.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                                //增加订单日志
                                await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                            }
                            result.Data = submitModel;

                            #endregion

                            return result;
                        }

                        #region 外层成功
                        // 需要提醒的场次集合
                        var remindModelList = new List<RemindModel>();
                        submitModel.SignResult = true;
                        foreach(var itemRep in sendResult.Data)
                        {
                            #region 获取相关数据
                            var childOrderEn = childOrderList.Find(x => x.OrderNo == itemRep.BussinessID);
                            var sessionEn = sessionList.Find(x => x.ID == childOrderEn.SessionID);
                            var signEn = currentSignList.Find(x => x.ID == childOrderEn.SignID);
                            #endregion

                            #region 里层code判断
                            if(itemRep.Code== Coupon.API.ClientCode.APIClientCode.Success || itemRep.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                            {
                                #region 发券成功 订单状态更改、增加订单日志、报名状态以及券ID更改
                                var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: childOrderEn.ID, type: 6, couponStatus: PromotionCouponStatus.SendSuccess,
                                                                    orderStatus: PromotionOrderStatus.AuditSuccess);
                                //增加订单日志
                                await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                                //报名成功 修改报名状态以及券ID
                                await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == childOrderEn.SignID,
                                PromotionSignRepo.Update.Set(nameof(PromotionSign.CouponID), itemRep.CVIID).Set(nameof(PromotionSign.Status), Status.Normal));

                                #endregion

                                #region 已授权得情况下-报名成功后推送消息通知（前提是不需要审核）
                                if (!activityModel.IsAudit)
                                {
                                    #region 推送消息通知 -- 主动通知全部去掉 -- 2025-03-14和产品确认 按之前的订阅模式处理
                                    /*try
                                    {
                                        var mallListResponse = await mallService.GetListByMidList(new List<long> { activityModel.MallID });
                                        var mallName = mallListResponse.Data?.MallList?.FirstOrDefault()?.Address;

                                        //消息推送参数
                                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                                        //parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                                        parameters.Add("activityTime", sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                        parameters.Add("activityId", request.PromotionID.ToString());
                                        parameters.Add("activityName", activityModel.Name);
                                        parameters.Add("activityAddress", mallName);
                                        //TemplateMessage templateMessage = new TemplateMessage()
                                        //{
                                        //    BusinessId = request.PromotionID.ToString(),
                                        //    BusinessModuleId = "activity",
                                        //    BusinessNodeId = "activitysignsuccess",
                                        //    MallId = (int)request.MallID,
                                        //    Parameters = parameters,
                                        //    UserId = request.UID
                                        //};
                                        ////推送消息
                                        //TemplateMessageService.Instance.SendAsync(templateMessage);
                                        
                                        //推送消息
                                        var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                                        {
                                            Event = "activitysignsuccess",
                                            Module = "activity",
                                            MallId = (int)request.MallID,
                                            Parameters = parameters,
                                            UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = request.UID },
                                        };
                                        var sendMsgResult = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);
                                    }
                                    catch (Exception ex) { }*/
                #endregion

                #region 报名成功需要提醒的场次 -- 每次报名每个场次只提醒一次
                /*  if (request.IsEmpower)  //20250319与产品、消息研发确认 无须管是否授权，业务端只管调用，是否发放消息端判断
                  {*/
                if (remindModelList.Count < 1)
                                        {
                                            remindModelList.Add(new RemindModel()
                                            {
                                                SessionID = childOrderEn.SessionID,
                                                EnterStartTime = sessionEn.EnterStartTime,
                                                Count = 1
                                            });
                                        }
                                        else
                                        {
                                            var remindSessionEn = remindModelList.Find(x => x.SessionID == childOrderEn.SessionID);
                                            if (remindSessionEn != null && remindSessionEn.SessionID > 0)
                                            {
                                                remindSessionEn.Count += 1;
                                            }
                                            else
                                            {
                                                remindModelList.Add(new RemindModel()
                                                {
                                                    SessionID = childOrderEn.SessionID,
                                                    EnterStartTime = sessionEn.EnterStartTime,
                                                    Count = 1
                                                });
                                            }
                                        }
                                   // }
                                    #endregion
                                }
                                #endregion

                                #region 报名成功事件入队（前提是不需要审核）
                                if (!activityModel.IsAudit)
                                {
                                    try
                                    {
                                        Mc.PromotionMQ.Client.ActivitySignMQ.GetInstance.Publish(new FixedActivitySignMQModel
                                        {
                                            IsAudit = false,
                                            MallID = activityModel.MallID,
                                            PromotionID = request.PromotionID,
                                            PromotionName = request.PromotionName,
                                            SignTime = signEn.SignTime,
                                            UID = request.UID,
                                            BusinessTaskID = request.TaskID,
                                            BusinessShareID = request.ShareUserID,
                                            SignedCount = selectSessionList.Sum(o => o.Count),
                                            OrderID = childOrderEn.ID
                                        });
                                    }
                                    catch (Exception ex) { }

                                }
                                #endregion
                            }
                            else
                            {
                                #region 失败
                                //发券失败 原则上不会出现
                                await ModifyBonusFailV3(promotion: activityModel, order: childOrderEn, orderNo: childOrderEn.OrderNo, signId: childOrderEn.SignID, sessionId: childOrderEn.SessionID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券",isEmpower:request.IsEmpower);
                                //更改订单状态
                                var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: childOrderEn.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                                //增加订单日志
                                await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                                #endregion
                            }
                            #endregion
                        }

                        #region 发放成功 已授权 增加提醒
                        //if(request.IsEmpower && remindModelList.Count > 0)
                        if (remindModelList.Count > 0)
                        {
                            //var parentCategory = await ptRepo.GetParentCategory(mallId: request.MallID);
                            var time = DateTime.Now;
                            
                            foreach (var item in remindModelList)
                            {
                                if (parentCategory.SendTimeType == 0)
                                {
                                    #region 活动前多少小时
                                    time = item.EnterStartTime.AddHours(-parentCategory.PreHours);
                                    #endregion
                                }
                                else
                                {
                                    #region 活动前多少天
                                    time = item.EnterStartTime.Date.AddDays(-parentCategory.PreDays);
                                    if (parentCategory.PreTime.HasValue)
                                    {
                                        var parentPreTime = parentCategory.PreTime.Value;
                                        time = time.AddHours(parentPreTime.Hour)
                                                   .AddMinutes(parentPreTime.Minute)
                                                   .AddSeconds(parentPreTime.Second);
                                    }
                                    #endregion
                                }
                                await activityRemindService.ActivityRemind(activityEn: activityModel, sessionID: item.SessionID, userID: request.UID,sendTime:time,authApplyID:request.AuthApplyID);
                            }
                        }
                        #endregion

                        result.Data = submitModel;
                        await activityRemindService.SignSuccess(mallId: request.MallID, userId: request.UID, isRemind: true);
                        #endregion
                    }
                    catch
                    {
                        #region 发券报错 流程结束 更改订单状态 并添加到任务待重新发券
                        submitModel.SignResult = true;
                        foreach (var childOrderEn in childOrderList)
                        {
                            //发券失败 原则上不会出现
                            await ModifyBonusFailV3(promotion: activityModel, order: childOrderEn, orderNo: childOrderEn.OrderNo, signId: childOrderEn.SignID, sessionId: childOrderEn.SessionID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券", isEmpower: request.IsEmpower);
                            //更改订单状态
                            var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: childOrderEn.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                        }
                        result.Data = submitModel;

                        return result;
                        #endregion
                    }

                    #endregion
                }
            }
            else
            {
                // 需要支付金额的 需先跳转到支付然后回调 做后续操作
                result.Data = submitModel;
            }
            #endregion

            return result;
        }
        #endregion

        #region 增加报名场次周期限制 --20240604与产品yb确认 开关开启后开始限制

        #region 判断限制

        private async Task<ActivitySubmitSignInfoResponse> SearchCycleLimit(ActivitySignRequest request, Promotion activityModel, List<ActivitySessionV2Model> selectSessionList)
        {
            var result = new ActivitySubmitSignInfoResponse();
            if(activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
               activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit>0 && activityModel.CyclePersionLimit > 0)
            {

            }
            return result;
        }
        #endregion

        #region 增加限制
        private async Task<ActivitySubmitSignInfoResponse> DeclareCycleLimit(ActivitySignRequest request, Promotion activityModel, List<ActivitySessionV2Model> selectSessionList)
        {
            var result = new ActivitySubmitSignInfoResponse();
            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
               activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0)
            {

            }
            return result;
        }
        #endregion

        #endregion

        #region 重置统计数量
        /// <summary>
        /// 重置统计数量
        /// </summary>
        /// <param name="activityStatic">活动下</param>
        /// <param name="sissionStaticList">场次下</param>
        /// <returns></returns>
        private async Task ResetStaticStock(ActivityStaticModel activityStatic,List<ActivityStaticModel> sissionStaticList)
        {
            try
            {
                #region 回滚活动下统计
                if (activityStatic != null && activityStatic.ID > 0)
                {
                    await activitySignStatRepo.UpdateSignCount(staticID: activityStatic.ID, count: -activityStatic.Count);
                }
                #endregion

                #region 回滚场次下
                if (sissionStaticList != null && sissionStaticList.Count > 0)
                {
                    foreach (var item in sissionStaticList)
                    {
                        await activitySignStatRepo.UpdateSignCount(staticID: item.ID, count: -item.Count);
                    }
                }
                #endregion
            }catch
            {

            }
        }

        #endregion

        #region 回滚库存使用redis库存
        /// <summary>
        /// 回滚库存使用redis库存
        /// </summary>
        /// <param name="list">已经扣除的redis场次库存</param>
        /// <param name="userID">用户ID</param>
        private void SessionRedisStockRollBack(List<ResetSelSessionModel> list,long userID)
        {
            if (list != null && list.Count > 0)
            {
                TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
                foreach (var item in list)
                {
                    //减少场次库存失败 则释放用户Redis
                    string reset_key = string.Format("HD_User_{0}_{1}_{2}", item.PromotionID, item.SessionID, userID);
                    proSessionRepo_Redis.SetSessionUserRedis(key: reset_key, value: 1, ts: expiryTimeSpan);

                    string session_Reset_Key = string.Format("HD_{0}_{1}", item.PromotionID, item.SessionID);
                    if (proSessionRepo_Redis.Exists(session_Reset_Key))
                    {
                        proSessionRepo_Redis.OperationSessionCount(key: session_Reset_Key, value: item.Count);
                    }
                }
            }
        }
        #endregion

        #region 回滚被扣除的场次库存
        /// <summary>
        /// 回滚被扣除的场次库存
        /// </summary>
        /// <param name="list">已被扣除库存的场次数据</param>
        /// <returns></returns>
        private async Task SessionStockRollBack(List<ActivitySessionV2Model> list)
        {
            if(list!=null && list.Count>0)
            {
                foreach(var item in list)
                {
                    await sessionRepo.ModifySessionRemainCount(id: item.SessionID, addCount: item.Count,isCycleSession: item.IsCycleSession);
                }
            }
        }
        #endregion

        #region 回滚报名记录
        private async Task ResetSignRecord(long mallID,long promotionID,long userID, List<long> signIdList=null)
        {
            try
            {
                if (signIdList != null && signIdList.Count > 0)
                {
                    //currentSignIDList
                    await promotionSignRepo.ResetSignRecord(mallID: mallID, promotionID: promotionID, userID: userID, signIdList: signIdList);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 活动详细
        /// <summary>
        /// 活动详细
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ActivityInfoResponse> GetActivitySignDetail(ActivityInfoRequest request, long userId, int minutus, string payUrl)
        {
            var result = new ActivityInfoResponse();

            var model = new ActivityInfoModel();
            model.SessionID = request.SessionID;
            model.OrderID = request.OrderID;
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || userId < 1 || request.OrderID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询活动信息
            var promotionEn = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_promotionRepoGetAsync", async () =>
            {
                return await promotionRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.PromotionID);
            }, seconds: 60);
            if (promotionEn == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            model.IsHideFeeTip = promotionEn.IsHideFeeTip;
            #endregion

            #region 查询订单数据
            var promotionOrderEn = await HuiLocalCache<PromotionOrder>.Instance().GetCache($"{request.OrderID}_promotionOrderRepoGetAsync", async () =>
            {
                return await activityRepo.GetAsync(request.OrderID);
            }, seconds: 20);
            // 缓存命中后也必须校验订单归属及请求中的商场、活动。
            if (promotionOrderEn == null || promotionOrderEn.UserID != userId
                || promotionOrderEn.MallID != request.MallID || promotionOrderEn.PromotionID != request.PromotionID)
            {
                result.Code = CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = CodeEnum.ActivityOrderNotExist.GetDesc();
                return result;
            }
            // 多场次合单允许不传场次；传入场次时必须属于当前订单。
            if (request.SessionID > 0 && (promotionOrderEn.SessionID > 0
                ? promotionOrderEn.SessionID != request.SessionID
                : promotionOrderEn.SignSessions == null || !promotionOrderEn.SignSessions.Any(x => x.SessionID == request.SessionID)))
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if (promotionOrderEn.SignID > 0)
            {
                var signEn = await HuiLocalCache<PromotionSign>.Instance().GetCache($"{request.OrderID}_promotionSignRepoGetAsync", async () =>
                {
                    return await promotionSignRepo.GetAsync(promotionOrderEn.SignID);
                }, seconds: 20);
                if (signEn != null && signEn.ID > 0 && signEn.PSingleFieldValueList != null && signEn.PSingleFieldValueList.Count > 0)
                {
                    foreach (var item in signEn.PSingleFieldValueList)
                    {
                        try
                        {
                            if (!(item.Value == null || item.Value.ToLower().Contains("sp_mall") || item.Value.ToLower().EndsWith(".mp4")))
                            {
                                model.SignItems.Add(new SignItem(item.Desc, item.Value));
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }
            model.IDCard = string.IsNullOrEmpty(promotionOrderEn.IDCard) ? "" : GetCardChart(promotionOrderEn.IDCard); ;
            model.RealName = promotionOrderEn.RealName;

            model.RefundApplyTime = promotionOrderEn.RefundApplyTime.HasValue ? promotionOrderEn.RefundApplyTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            model.RefundComplateTime = promotionOrderEn.RefundComplateTime.HasValue ? promotionOrderEn.RefundComplateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            #endregion

            #region 查询总分类信息
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            #endregion

            // 没有场次信息 且是选择多个场次报名
            if (promotionOrderEn.SessionID < 1 && promotionOrderEn.SignSessions != null && promotionOrderEn.SignSessions.Count > 0)
            {
                #region 获取场次数据
                var sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{promotionOrderEn.SignSessions.Select(o => o.SessionID).ToList()}_GetSessionList", async () =>
                {
                    return await sessionRepo.GetSessionList(mallID: request.MallID, promotionID: request.PromotionID, sessionIDList: promotionOrderEn.SignSessions.Select(o => o.SessionID).ToList());
                }, seconds: 60);


                model.ChoiseSessionCount = promotionOrderEn.SignSessions.Sum(o => o.Count);
                model.SessionComfirmList = new List<SessionComfirm>();
                foreach (var item in sessionList)
                {
                    var choiseSessionEn = promotionOrderEn.SignSessions.Find(x => x.SessionID == item.ID);
                    if (choiseSessionEn != null)
                    {
                        for (var i= 0;i< choiseSessionEn.Count;i++)
                        {
                            model.SessionComfirmList.Add(new SessionComfirm
                            {
                                SessionID = item.ID,
                                Name = item.Name,
                                SessionStartTime = item.SessionStartTime,
                                SessionEndTime = item.SessionEndTime,
                                EnterStartTime = item.EnterStartTime,
                                EnterEndTime = item.EnterEndTime
                            });
                        }
                    }
                }
                #endregion

                #region 拼接返回数据
                model.Photo = GetSmallImg(promotionEn: promotionEn);// promotionEn.Photo;
                model.PromotionID = promotionEn.ID;
                model.OrderTypeName = "活动";
                model.Name = promotionEn.Name;
                model.SignStatus = 0;
                #region 订单状态 OrderStatus

                if (promotionOrderEn.SignStatus == PromotionSignStatus.UnAudited)
                {
                    //如果订单状态是待审核  那么这个不做超时处理
                    #region 订单状态
                    if (promotionOrderEn.PayType == PromotionPayType.AllBonus)
                    {
                        #region 单积分
                        if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingSuccess)
                        {
                            model.OrderStatus = 3;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingFaile)
                        {
                            model.OrderStatus = 6;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnSuccess)
                        {
                            model.OrderStatus = 7;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnFaile)
                        {
                            model.OrderStatus = 5;
                        }
                        #endregion
                    }
                    if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                    {
                        #region 包含支付

                        if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                        {
                            model.OrderStatus = 2;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.PaySuccess)
                        {
                            model.OrderStatus = 3;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.RefundSuccess)
                        {
                            model.OrderStatus = 4;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.RefundFaile)
                        {
                            model.OrderStatus = 5;
                        }
                        #endregion
                    }
                    #endregion
                }
                else
                {
                    #region 订单状态
                    if (promotionOrderEn.OrderStatus == PromotionOrderStatus.Expired)
                    {
                        model.OrderStatus = 6;
                    }
                    else if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditFaile
                                && promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess && promotionOrderEn.ExpireTime < DateTime.Now)
                    {
                        model.OrderStatus = 6;
                    }
                    else
                    {
                        if (promotionOrderEn.PayType == PromotionPayType.AllBonus)
                        {
                            #region 单积分
                            if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingSuccess)
                            {
                                model.OrderStatus = 3;
                            }
                            else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingFaile)
                            {
                                model.OrderStatus = 6;
                            }
                            else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnSuccess)
                            {
                                model.OrderStatus = 7;
                            }
                            else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnFaile)
                            {
                                model.OrderStatus = 5;
                            }
                            #endregion
                        }
                        if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                        {
                            #region 包含支付

                            if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                            {
                                model.OrderStatus = 2;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.PaySuccess)
                            {
                                model.OrderStatus = 3;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.RefundSuccess)
                            {
                                model.OrderStatus = 4;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.RefundFaile)
                            {
                                model.OrderStatus = 5;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.IsCancel)
                            {
                                model.OrderStatus = 6;
                            }
                            #endregion
                        }
                    }
                    #endregion

                    #region 如果超时 订单状态

                    if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditFaile && promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess
                      && (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed))
                    {
                        if (DateTime.Now.AddSeconds(1) >= promotionOrderEn.CreateTime.AddMinutes(minutus))
                        {
                            model.OrderStatus = 6;
                        }
                    }

                    #endregion
                }

                #endregion
                model.IsNotPayToCancel = promotionOrderEn.IsNotPayToCancel ? true : false;
                model.IsUseCoupon = false;
                model.IsExpire = false;
                model.SignDateTime = promotionOrderEn.CreateTime;
                model.OrderNo = promotionOrderEn.OrderNo;
                model.OrderDateTime= promotionOrderEn.CreateTime;
                model.OrderExpireTime = promotionOrderEn.CreateTime.AddMinutes(minutus);
                model.CurrentTime = DateTime.Now.AddSeconds(1);
                model.PayType = promotionOrderEn.PayType;
                model.Bonus = (double)promotionOrderEn.Bonus;
                model.BonusStatus = promotionOrderEn.BonusStatus;
                model.Amount = Math.Round((double)promotionOrderEn.Amount, 2);
                model.ActualPayAmount = promotionOrderEn.BenefitAmout > 0 ? promotionOrderEn.ActualPayAmount : decimal.Round(promotionOrderEn.Amount, 2);
                model.BenefitAmout = decimal.Round((promotionOrderEn.Amount - model.ActualPayAmount), 2);
                model.PayStatus = promotionOrderEn.PayStatus;
                if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                {
                    model.PayUrl = payUrl.ToLower().Replace("{mallid}", promotionOrderEn.MallID.ToString()).Replace("{oid}", promotionOrderEn.PayCenterOrderID);
                }
                model.SessionType = promotionEn.SessionType;
                if (model.OrderStatus == 2 || (model.SignStatus == 3 && (model.OrderStatus == 0 || model.OrderStatus == 3)))
                {
                    model.IsCanCancelOrder = true;
                }
                #region 如果未支付订单手动取消
                if (promotionOrderEn.IsNotPayToCancel)
                {
                    model.OrderStatus = 6;
                    model.IsCanCancelOrder = false;
                }
                #endregion

                if(promotionOrderEn.RefundStatus== PromotionRefundStatus.Refunding)
                {
                    model.OrderStatus = 8;
                }
                if(promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunded)
                {
                    model.OrderStatus = 9;
                }
                if(promotionOrderEn.RefundStatus == PromotionRefundStatus.RefundAudit)
                {
                    if (promotionEn.IsNeedSign && promotionEn.IsNeedFee && promotionEn.IsSupportRefund && promotionEn.IsRefundAudit)
                    {
                        model.OrderStatus = 11;
                    }
                }
                if(promotionOrderEn.IsRefundRejection)
                {
                    model.OrderStatus = 10;
                }

                model.RefundReason = promotionOrderEn.RefundReason;
                model.CountDownHour = promotionEn.CountDownHour;
                if(promotionEn.IsNeedSign && promotionEn.IsNeedFee && promotionEn.IsSupportRefund && promotionEn.RefundDateType==1)
                {
                    model.IsShowRefundTips = true;
                }
                model.IsShowRefundBtn = promotionOrderEn.PayType != PromotionPayType.Free && promotionEn.IsSupportRefund && promotionOrderEn.RefundStatus == PromotionRefundStatus.NotRefund;// && !promotionOrderEn.IsRefundRejection;
                if(promotionOrderEn.OrderStatus!= PromotionOrderStatus.AuditSuccess)
                {
                    model.IsShowRefundTips = false;
                    model.IsShowRefundBtn = false;
                }
                if(model.OrderStatus==11)
                {
                    model.IsShowRefundBtn = true;
                    model.IsShowRefundTips = false;
                }
                if (model.OrderStatus == 10)
                {
                    model.IsShowRefundTips = false;
                }
                if(model.OrderStatus == 3 && model.IsShowRefundBtn==true)
                {
                    //// 申请退款
                    //if (!(promotionOrderEn.AutoAuditEndTime.HasValue && promotionOrderEn.AutoAuditEndTime.Value > DateTime.Now))
                    //{
                    //    model.IsShowRefundBtn = false;
                    //    model.IsShowRefundTips = false;
                    //}
                    // 申请退款  如果订单生成时得到的过期时间
                    if (promotionOrderEn.AutoAuditEndTime.HasValue && promotionOrderEn.AutoAuditEndTime.Value <= DateTime.Now)
                    {
                        model.IsShowRefundBtn = false;
                        model.IsShowRefundTips = false;
                    }
                }
                if(promotionOrderEn.Version < 2)
                {
                    model.IsShowRefundBtn = false;
                    model.IsShowRefundTips = false;
                }
                #endregion
            }
            else
            {
                #region 多场次参数判断
                if (promotionEn.SessionType == PromotionSessionType.Multi && request.SessionID < 1)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                #endregion

                #region 查询场次信息
                var sessionEn = new PromotionSession();
                if (promotionEn.SessionType == PromotionSessionType.Multi)
                {
                    //多场次
                    sessionEn = await sessionRepo.GetAsync(x => x.ID == request.SessionID && x.IsDel == false);
                }
                else if (promotionEn.SessionType == PromotionSessionType.Single)
                {
                    //单场次
                    sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
                }
                else if (promotionEn.SessionType == PromotionSessionType.Cycle)
                {
                    //周期场次
                    sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
                }
                if (sessionEn == null || sessionEn.ID < 1)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
                #endregion

                #region 查询报名表数据
                // var promotionSign = await promotionSignRepo.GetAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.SessionID == sessionEn.ID && x.UID == userId && x.Status != Status.Deleted);
                var promotionSign = await promotionSignRepo.GetSignListBySomeID(mallId: request.MallID, promotionId: request.PromotionID, sessionId: sessionEn.ID, userId: userId);
                if (promotionSign == null)
                {
                    result.Code = CodeEnum.ActivitySignNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySignNotExist.GetDesc();
                    return result;
                }
                #endregion

                #region 查询券数据
                var couponEn = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel();
                if (promotionOrderEn.SignStatus == PromotionSignStatus.SignSuccess)
                {
                    var couponParam = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam();
                    couponParam.MallID = request.MallID;
                    couponParam.BusinessIDList = new List<string>() { promotionOrderEn.CancelQuantity>0? $"{promotionOrderEn.OrderNo}-{promotionOrderEn.CancelQuantity}" : promotionOrderEn.OrderNo };
                    couponParam.UserID = userId;
                    try
                    {
                        var couponRespon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(couponParam);
                        if (couponRespon.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.CouponSearchError.GetValue();
                            result.Message = couponRespon.Message;
                            return result;
                        }
                        if (couponRespon.Data == null || couponRespon.Data.Count < 1)
                        {
                            result.Code = CodeEnum.CouponSearchError.GetValue();
                            result.Message = "找不到对应的券信息";
                            return result;
                        }
                        couponEn = couponRespon.Data[0];
                    }
                    catch
                    {
                        result.Code = CodeEnum.CouponSearchError.GetValue();
                        result.Message = "查询券信息超时";
                        return result;
                    }
                }
                #endregion

                #region 拼接返回数据
                model.Photo = GetSmallImg(promotionEn: promotionEn);// promotionEn.Photo;
                model.PromotionID = promotionEn.ID;
                model.OrderTypeName = "活动";
                model.Name = promotionEn.Name;
                model.SessionName = sessionEn.Name;
                model.CurrentTime = DateTime.Now.AddSeconds(1);

                #region 报名状态
                if (promotionOrderEn.SignStatus == PromotionSignStatus.SignSuccess)
                {
                    model.SignStatus = 1;
                }
                else if (promotionOrderEn.SignStatus == PromotionSignStatus.SignFaile)
                {
                    model.SignStatus = 2;
                }
                else if (promotionOrderEn.SignStatus == PromotionSignStatus.UnAudited)
                {
                    model.SignStatus = 3;
                }
                #endregion

                if (promotionOrderEn.SignStatus == PromotionSignStatus.UnAudited)
                {
                    //如果订单状态是待审核  那么这个不做超时处理
                    #region 订单状态
                    if (promotionOrderEn.PayType == PromotionPayType.AllBonus)
                    {
                        #region 单积分
                        if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingSuccess)
                        {
                            model.OrderStatus = 3;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingFaile)
                        {
                            model.OrderStatus = 6;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnSuccess)
                        {
                            model.OrderStatus = 7;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnFaile)
                        {
                            model.OrderStatus = 5;
                        }
                        #endregion
                    }
                    if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                    {
                        #region 包含支付

                        if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                        {
                            model.OrderStatus = 2;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.PaySuccess)
                        {
                            model.OrderStatus = 3;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.RefundSuccess)
                        {
                            model.OrderStatus = 4;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.RefundFaile)
                        {
                            model.OrderStatus = 5;
                        }
                        #endregion
                    }
                    #endregion
                }
                else
                {
                    #region 订单状态
                    if (promotionOrderEn.OrderStatus == PromotionOrderStatus.Expired)
                    {
                        model.OrderStatus = 6;
                    }
                    else if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditFaile
                                && promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess && promotionOrderEn.ExpireTime < DateTime.Now)
                    {
                        model.OrderStatus = 6;
                    }
                    else
                    {
                        if (promotionOrderEn.PayType == PromotionPayType.AllBonus)
                        {
                            #region 单积分
                            if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingSuccess)
                            {
                                model.OrderStatus = 3;
                            }
                            else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingFaile)
                            {
                                model.OrderStatus = 6;
                            }
                            else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnSuccess)
                            {
                                model.OrderStatus = 7;
                            }
                            else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnFaile)
                            {
                                model.OrderStatus = 5;
                            }
                            #endregion
                        }else if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                        {
                            #region 包含支付

                            if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                            {
                                model.OrderStatus = 2;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.PaySuccess)
                            {
                                model.OrderStatus = 3;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.RefundSuccess)
                            {
                                model.OrderStatus = 4;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.RefundFaile)
                            {
                                model.OrderStatus = 5;
                            }
                            else if (promotionOrderEn.PayStatus == PromotionPayState.IsCancel)
                            {
                                model.OrderStatus = 6;
                            }
                            #endregion
                        }
                        else if (promotionOrderEn.PayType == PromotionPayType.Free)
                        {
                            if (promotionOrderEn.OrderStatus == PromotionOrderStatus.AuditSuccess)
                            {
                                model.OrderStatus = 3;
                            }
                        }
                    }
                    #endregion

                    #region 如果超时 订单状态

                    if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditFaile && promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess
                      && (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed))
                    {
                        if (DateTime.Now.AddSeconds(1) >= promotionOrderEn.CreateTime.AddMinutes(minutus))
                        {
                            model.OrderStatus = 6;
                        }
                    }

                    #endregion

                }

                #region 如果有金额且未支付成功
                if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                {
                    if (promotionOrderEn.PayStatus != PromotionPayState.PaySuccess)
                    {

                    }
                }
                #endregion

                if (promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunding)
                {
                    model.OrderStatus = 8;
                }
                if (promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunded)
                {
                    model.OrderStatus = 9;
                }
                if (promotionOrderEn.IsRefundRejection)
                {
                    model.OrderStatus = 10;
                }
                if (promotionOrderEn.RefundStatus == PromotionRefundStatus.RefundAudit)
                {
                    if (promotionEn.IsNeedSign && promotionEn.IsSupportRefund && promotionEn.IsRefundAudit)
                    {
                        model.OrderStatus = 11;
                    }
                }

                model.RefundReason = promotionOrderEn.RefundReason;
                model.CountDownHour = promotionEn.CountDownHour;
                if (promotionEn.IsNeedSign && promotionEn.IsSupportRefund && promotionEn.RefundDateType == 1)
                {
                    model.IsShowRefundTips = true;
                }
                model.IsShowRefundBtn = promotionEn.IsSupportRefund && promotionOrderEn.RefundStatus == PromotionRefundStatus.NotRefund;// && !promotionOrderEn.IsRefundRejection;
                if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess)
                {
                    model.IsShowRefundTips = false;
                    model.IsShowRefundBtn = false;
                }
                if (model.OrderStatus == 11)
                {
                    model.IsShowRefundBtn = true;
                    model.IsShowRefundTips = false;
                }
                if (model.OrderStatus == 10)
                {
                    model.IsShowRefundTips = false;
                }
                if (model.OrderStatus == 3 && model.IsShowRefundBtn == true)
                {
                    // 申请退款  如果订单生成时得到的过期时间
                    if (promotionOrderEn.AutoAuditEndTime.HasValue && promotionOrderEn.AutoAuditEndTime.Value <= DateTime.Now)
                    {
                        model.IsShowRefundBtn = false;
                        model.IsShowRefundTips = false;
                    }

                }
                if (promotionOrderEn.Version < 2)
                {
                    model.IsShowRefundBtn = false;
                    model.IsShowRefundTips = false;
                }

                model.IsUseCoupon = couponEn.UseState == CouponCenter.Enum.UseCouponState.Used ? true : false;
                model.IsExpire = couponEn.UseState == CouponCenter.Enum.UseCouponState.Expire ? true : false;
                model.CouponID = couponEn.CouponID;
                model.CodeUrl = couponEn.CodeUrl;
                model.VCode = couponEn.VCode;
                model.SignDateTime = promotionSign.SignTime;
                model.ActivityDate = sessionEn.SessionStartDate;
                model.SessionStartTime = sessionEn.SessionStartTime;
                model.SessionEndTime = sessionEn.SessionEndTime;
                model.ConsumeStartTime = sessionEn.EnterStartTime;
                model.ConsumeEndTime = sessionEn.EnterEndTime;
                model.OrderNo = promotionOrderEn.OrderNo;
                model.OrderDateTime = promotionOrderEn.CreateTime;
                model.OrderExpireTime = promotionOrderEn.CreateTime.AddMinutes(minutus);
                model.Bonus = (double)promotionOrderEn.Bonus;
                model.Amount = Math.Round((double)promotionOrderEn.Amount, 2);
                model.ActualPayAmount = promotionOrderEn.BenefitAmout > 0 ? promotionOrderEn.ActualPayAmount : decimal.Round(promotionOrderEn.Amount, 2);
                model.BenefitAmout = decimal.Round((promotionOrderEn.Amount - model.ActualPayAmount), 2);// promotionOrderEn.BenefitAmout;
                model.PayStatus = promotionOrderEn.PayStatus;
                model.IsNotPayToCancel = promotionOrderEn.IsNotPayToCancel ? true : false;
                model.PayType = promotionOrderEn.PayType;
                model.BonusStatus = promotionOrderEn.BonusStatus;
                model.SessionType = promotionEn.SessionType;
                if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                {
                    model.PayUrl = payUrl.ToLower().Replace("{mallid}", promotionOrderEn.MallID.ToString()).Replace("{oid}", promotionOrderEn.PayCenterOrderID);
                }

                // 如果订单已支付待审核 或者  未支付  这两种情况可以取消活动报名
                if (model.OrderStatus == 2 || (model.SignStatus == 3 && (model.OrderStatus == 0 || model.OrderStatus == 3)))
                {
                    model.IsCanCancelOrder = true;
                }
                #region 如果未支付订单手动取消
                if (promotionOrderEn.IsNotPayToCancel)
                {
                    model.OrderStatus = 6;
                    model.IsCanCancelOrder = false;
                }
                #endregion
                #endregion
            }
            if (model.SignStatus == 4)
            {
                model.AuditRefundRemark = string.IsNullOrEmpty(promotionOrderEn.AuditRefundRemark) ? "您的报名申请已被驳回，详情请咨询商场客服" : promotionOrderEn.AuditRefundRemark; ;
            }
            result.Data = model;

            return result;
        }
        #endregion

        #region 场次选择
        /// <summary>
        /// 场次选择
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<ActivitySessionResponseModel> GetChoiseSessionList(ActivitySessionRequest request, long userId)
        {
            var result = new ActivitySessionResponseModel();
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion


            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(2) - DateTime.Now;
            var userIsExistsKey = $"user_session_choise_{request.PromotionID}_{userId}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            #region 查询活动信息
            var promotionEn = await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            if (promotionEn == null || promotionEn.Status != Status.Normal)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (promotionEn.IsNeedSign && promotionEn.SignStartTime.HasValue && promotionEn.SignStartTime > DateTime.Now)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = "活动报名未开始";
                return result;
            }
            #endregion


            #region 如果是需要报名的循环周期活动
            if (promotionEn.IsNeedSign && promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1)
            {
                return await activityCycleService.GetChoiseCycleSessionList(request:request,userId:userId,promotionEn:promotionEn);
            }
            #endregion

            #region 查询场次信息
            var sessionList = await sessionRepo.GetEffectiveSessionList(mallId: request.MallID, promotionId: request.PromotionID);
            if (sessionList == null || sessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1)
            {
                sessionList = sessionList.FindAll(x => x.CycleStatus != 1);
                if (sessionList == null || sessionList.Count < 1)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 查询总分类信息
            //var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code =0;
                result.Message ="活动总分类不存在";
                return result;
            }
            #endregion

            #region 查询所有报名信息
            var promotionSignList = await promotionSignRepo.GetListByOtherID(mallID: request.MallID, promotionID: request.PromotionID, userID: userId);
            #endregion

            #region 筛选有效的报名数量
            var effectSignCount = promotionSignList.Count(x => x.AuditStatus != AuditStatus.AuditNo);
            #endregion

            #region 图片
            var showImg = GetSmallImg(promotionEn: promotionEn);
            #endregion

            #region 拼接返回数据
            var isOpenCycleLimit = false;
            var cyclePersionRemaining = 0; // 还能报的人次
            var sessionLimitCount = 0; // 场次限制数量
            List<long> signSessionIdList = new List<long>();
            var signLimitCount = -1;
            var nowTime = DateTime.Now;
            #region 判断是否开启场次限制的周期限制
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
               promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {
                var getLimitModel = await actCycleLimitService.GetUserCycleLimit(activityModel: promotionEn, userID: userId, signSessionQuantity: 0, signQuantity: effectSignCount,nowTime:nowTime);
                /*if (getLimitModel.PersonLimitCount < result.Data.SignLimitCount)
                {
                    result.Data.SignLimitCount = getLimitModel.PersonLimitCount;
                    if (getLimitModel.PersonLimitCount < 1)
                    {
                        result.Data.IsUserSignLimit = true;
                    }
                }*/
                signLimitCount = getLimitModel.PersonLimitCount;
                isOpenCycleLimit = true;
                cyclePersionRemaining = getLimitModel.PersonLimitCount;
                sessionLimitCount = promotionEn.CycleSessionLimit;
                if (getLimitModel.PersonLimitCount < promotionEn.CyclePersionLimit)
                {
                    var statisticEn = await actCycleLimitService.GetActCycleSessionListStatistics(activityModel: promotionEn, userID: userId,nowTime:nowTime);
                    if(statisticEn != null && statisticEn.ID > 0 && statisticEn.SessionIdList != null && statisticEn.SessionIdList.Count>0)
                    {
                        signSessionIdList = statisticEn.SessionIdList;
                    }
                }

            }
            #endregion
            result.Data = GetAllSessionData(list: sessionList, signList: promotionSignList, promotionId: request.PromotionID, isAudit: promotionEn.IsAudit, promotionEn: promotionEn,version:request.Version,signLimitCount: signLimitCount);

            // 由于 前面查询场次的时候 去掉了场次剩余名额的 判断 此时这边需增加判断
            if(result.Data!=null && (result.Data.ChoiceSessionModelList==null || result.Data.ChoiceSessionModelList.Count<1))
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if (result.Data == null)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            result.Data.IsWriteRI = promotionEn.IsWriteRI;
            result.Data.IsAudit = promotionEn.IsAudit;
            result.Data.PromotionName = promotionEn.Name;
            result.Data.PayType = promotionEn.PayType;
            result.Data.PayAmount = promotionEn.PayAmount;
            result.Data.PayBonus = promotionEn.DeductionBonus;
            result.Data.Photo = showImg;// promotionEn.Photo;

            result.Data.SignedSessionCount = effectSignCount;
            result.Data.IsUserSignLimit = promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value && effectSignCount >= promotionEn.SignLimitCount;
            result.Data.IsHideSignCount = promotionEn.IsHideSignCount;
            result.Data.IsHideFeeTip = promotionEn.IsHideFeeTip;
            result.Data.IsShowFullySession = promotionEn.IsNeedSign && promotionEn.IsShowFullySession;
            result.Data.IsSignCycleLimit = isOpenCycleLimit;
            result.Data.SignSessionIdList = new List<long>();
            // 新增返回报名限制
            result.Data.IsOpenSingCountLimit = promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value;
            if (result.Data.IsOpenSingCountLimit)
            {
                result.Data.PersionSignQuantity = promotionEn.SignLimitCount.HasValue? promotionEn.SignLimitCount.Value:999;
                result.Data.PersionSessionSignQuantity = promotionEn.SingleSignCount.HasValue ? promotionEn.SingleSignCount.Value : result.Data.PersionSignQuantity;
                if (promotionEn.IsSignCycleLimit)
                {
                    result.Data.CycleSignSessionQuantity = promotionEn.CycleSessionLimit;
                    result.Data.CyclePersionSignQuantity = promotionEn.CyclePersionLimit;
                    if(result.Data.CyclePersionSignQuantity > result.Data.PersionSignQuantity)
                    {
                        result.Data.CyclePersionSignQuantity = result.Data.PersionSignQuantity;
                    }
                }
            }

            if (isOpenCycleLimit)
            {
                result.Data.CycleLimitType = promotionEn.CycleLimitType;
                result.Data.CyclePersionRemaining = cyclePersionRemaining;
                result.Data.CycleSessionLimitCount = sessionLimitCount;
                result.Data.SignSessionIdList = signSessionIdList;
            }

            #endregion
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {
                if(signLimitCount < result.Data.SignLimitCount)
                {
                    result.Data.SignLimitCount = signLimitCount;
                    if (signLimitCount < 1)
                    {
                        result.Data.IsUserSignLimit = true;
                    }
                }
            }

            // 开启了单日限制
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.DayCyclePersionLimit.HasValue && promotionEn.DayCyclePersionLimit.Value > 0 &&
              promotionEn.DayCycleSessionLimit.HasValue && promotionEn.DayCycleSessionLimit.Value > 0)
            {
                result.Data.IsUseDaySeesionLimit = true;
                result.Data.DayCycleSessionLimit = promotionEn.DayCycleSessionLimit.Value;
                result.Data.DayCyclePersionLimit = promotionEn.DayCyclePersionLimit.Value;
            }
            return result;
        }

        #endregion

        #region 场次选择--变更选择后
        /// <summary>
        /// 场次选择
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<ActivitySessionResponseModel> GetSimpleChoiseSessionList(ActivitySessionRequest request, long userId)
        {
            var result = new ActivitySessionResponseModel();
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(2) - DateTime.Now;
            var userIsExistsKey = $"user_session_choise_{request.PromotionID}_{userId}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            #region 查询活动信息
            //var promotionEn = await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            var promotionEn = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_1_getById", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            }, seconds: 60);
            if (promotionEn == null || promotionEn.Status != Status.Normal)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (promotionEn.IsNeedSign && promotionEn.SignStartTime.HasValue && promotionEn.SignStartTime > DateTime.Now)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = "活动报名未开始";
                return result;
            }
            #endregion

            #region 如果是需要报名的循环周期活动
            if (promotionEn.IsNeedSign && promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1)
            {
                return await activityCycleService.GetSimpleChoiseCycleSessionList(request: request, userId: userId, promotionEn: promotionEn);
            }
            #endregion

            #region 查询场次信息
            var sessionList = await sessionRepo.GetEffectiveSessionList(mallId: request.MallID, promotionId: request.PromotionID);
            if (sessionList == null || sessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            sessionList = sessionList.OrderBy(x => x.SessionStartTime).ToList();
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1)
            {
                sessionList = sessionList.FindAll(x => x.CycleStatus != 1);
                if (sessionList == null || sessionList.Count < 1)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 查询总分类信息
            //var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            #endregion

            #region 查询所有报名信息
            //var promotionSignList = await promotionSignRepo.GetListByOtherID(mallID: request.MallID, promotionID: request.PromotionID, userID: userId);
            var promotionSignList = await HuiLocalCache<List<PromotionSign>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{userId}_promotionSignRepoGetListByOtherID", async () =>
            {
                return await promotionSignRepo.GetListByOtherID(mallID: request.MallID, promotionID: request.PromotionID, userID: userId);
            }, seconds: 5);
            #endregion

            #region 筛选有效的报名数量
            var effectSignCount = promotionSignList.Count(x => x.AuditStatus != AuditStatus.AuditNo);
            #endregion

            #region 图片
            var showImg = GetSmallImg(promotionEn: promotionEn);
            #endregion

            #region 拼接返回数据
            var isOpenCycleLimit = false;
            var cyclePersionRemaining = 0; // 还能报的人次
            var sessionLimitCount = 0; // 场次限制数量
            List<long> signSessionIdList = new List<long>();
            var signLimitCount = -1;
            var nowTime = DateTime.Now;
            #region 判断是否开启场次限制的周期限制
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
               promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {
                var getLimitModel = await actCycleLimitService.GetUserCycleLimit(activityModel: promotionEn, userID: userId, signSessionQuantity: 0, signQuantity: effectSignCount,nowTime:nowTime);
                /*if (getLimitModel.PersonLimitCount < result.Data.SignLimitCount)
                {
                    result.Data.SignLimitCount = getLimitModel.PersonLimitCount;
                    if (getLimitModel.PersonLimitCount < 1)
                    {
                        result.Data.IsUserSignLimit = true;
                    }
                }*/
                signLimitCount = getLimitModel.PersonLimitCount;
                isOpenCycleLimit = true;
                cyclePersionRemaining = getLimitModel.PersonLimitCount;
                sessionLimitCount = promotionEn.CycleSessionLimit;
                if (getLimitModel.PersonLimitCount < promotionEn.CyclePersionLimit)
                {
                    var statisticEn = await actCycleLimitService.GetActCycleSessionListStatistics(activityModel: promotionEn, userID: userId,nowTime:nowTime);
                    if (statisticEn != null && statisticEn.ID > 0 && statisticEn.SessionIdList != null && statisticEn.SessionIdList.Count > 0)
                    {
                        signSessionIdList = statisticEn.SessionIdList;
                    }
                }

            }
            #endregion
            result.Data = GetAllSessionData(list: sessionList, signList: promotionSignList, promotionId: request.PromotionID, isAudit: promotionEn.IsAudit, promotionEn: promotionEn, version: request.Version, signLimitCount: signLimitCount);

            // 由于 前面查询场次的时候 去掉了场次剩余名额的 判断 此时这边需增加判断
            if (result.Data != null && (result.Data.ChoiceSessionModelList == null || result.Data.ChoiceSessionModelList.Count < 1))
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if (result.Data == null)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            result.Data.IsWriteRI = promotionEn.IsWriteRI;
            result.Data.IsAudit = promotionEn.IsAudit;
            result.Data.PromotionName = promotionEn.Name;
            result.Data.PayType = promotionEn.PayType;
            result.Data.PayAmount = promotionEn.PayAmount;
            result.Data.PayBonus = promotionEn.DeductionBonus;
            result.Data.Photo = showImg;// promotionEn.Photo;

            result.Data.SignedSessionCount = effectSignCount;
            result.Data.IsUserSignLimit = promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value && effectSignCount >= promotionEn.SignLimitCount;
            result.Data.IsHideSignCount = promotionEn.IsHideSignCount;
            result.Data.IsHideFeeTip = promotionEn.IsHideFeeTip;
            result.Data.IsShowFullySession = promotionEn.IsNeedSign && promotionEn.IsShowFullySession;
            result.Data.IsSignCycleLimit = isOpenCycleLimit;
            result.Data.SignSessionIdList = new List<long>();
            // 新增返回报名限制
            result.Data.IsOpenSingCountLimit = promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value;
            if (result.Data.IsOpenSingCountLimit)
            {
                result.Data.PersionSignQuantity = promotionEn.SignLimitCount.HasValue ? promotionEn.SignLimitCount.Value : 999;
                result.Data.PersionSessionSignQuantity = promotionEn.SingleSignCount.HasValue ? promotionEn.SingleSignCount.Value : result.Data.PersionSignQuantity;
                if (promotionEn.IsSignCycleLimit)
                {
                    result.Data.CycleSignSessionQuantity = promotionEn.CycleSessionLimit;
                    result.Data.CyclePersionSignQuantity = promotionEn.CyclePersionLimit;
                    if (result.Data.CyclePersionSignQuantity > result.Data.PersionSignQuantity)
                    {
                        result.Data.CyclePersionSignQuantity = result.Data.PersionSignQuantity;
                    }
                }
            }
            if (isOpenCycleLimit)
            {
                result.Data.CycleLimitType = promotionEn.CycleLimitType;
                result.Data.CyclePersionRemaining = cyclePersionRemaining;
                result.Data.CycleSessionLimitCount = sessionLimitCount;
                result.Data.SignSessionIdList = signSessionIdList;
            }

            #endregion
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {
                if (signLimitCount < result.Data.SignLimitCount)
                {
                    result.Data.SignLimitCount = signLimitCount;
                    if (signLimitCount < 1)
                    {
                        result.Data.IsUserSignLimit = true;
                    }
                }
            }

            // 开启了单日限制
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.DayCyclePersionLimit.HasValue && promotionEn.DayCyclePersionLimit.Value>0 &&
              promotionEn.DayCycleSessionLimit.HasValue && promotionEn.DayCycleSessionLimit.Value > 0)
            {
                result.Data.IsUseDaySeesionLimit = true;
                result.Data.DayCycleSessionLimit = promotionEn.DayCycleSessionLimit.Value;
                result.Data.DayCyclePersionLimit = promotionEn.DayCyclePersionLimit.Value;
            }


            if (result.Data !=null && result.Data.ChoiceSessionModelList != null && result.Data.ChoiceSessionModelList.Count > 0)
            {
                result.Data.ChoiceSessionModelList = result.Data.ChoiceSessionModelList.FindAll(x => x.SessionDate ==  result.Data.ChoiceSessionDateList.OrderBy(x => x.SessionDate).ToList()[0].SessionDate);
            }

            #region 会员优惠价验证和应用
            if (request.MemberLevelCardTypeID > 0)
            {
                if (!promotionEn.IsOpenMemberPrice)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                if (promotionEn.MemberPriceList == null || promotionEn.MemberPriceList.Count == 0)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未启用会员优惠价";
                    return result;
                }
                var selectedMemberPrice = promotionEn.MemberPriceList.FirstOrDefault(x => x.MemberID == request.MemberLevelCardTypeID.ToString());
                if (selectedMemberPrice == null)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "会员卡等级不匹配";
                    return result;
                }
                result.Data.PayType = (PromotionPayType)selectedMemberPrice.PayType;
                result.Data.PayAmount = (double)selectedMemberPrice.PayAmount;
                result.Data.PayBonus = selectedMemberPrice.DeductionBonus;
            }
            #endregion

            return result;
        }

        #endregion

        #region 场次选择
        public async Task<SimpleDateSessionListResponse> GetSimpleChoiseSessionListByDate(ActivitySimpleSessionRequest request,long userId)
        {
            var result = new SimpleDateSessionListResponse();
            var sessionModelList = new List<ChoiceSessionModel>();
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || request.SessionDate < DateTime.Now.AddDays(-2))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(2) - DateTime.Now;
            var userIsExistsKey = $"user_session_choise_{request.PromotionID}_{request.SessionDate.ToString("yyyy-MM-dd")}_{userId}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            #region 查询活动信息
            //var promotionEn = await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            var promotionEn = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_1_getById", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            }, seconds: 60);
            if (promotionEn == null || promotionEn.Status != Status.Normal)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (promotionEn.IsNeedSign)
            {
                if (promotionEn.SignStartTime.HasValue && promotionEn.SignStartTime > DateTime.Now)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "活动报名未开始";
                    return result;
                }
                if (promotionEn.SignEndTime.HasValue && promotionEn.SignEndTime < DateTime.Now)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "活动报名已结束";
                    return result;
                }

            }
            var maxSessionSignCount = 99;
            if (promotionEn.IsNeedSign)
            {
                if (promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value == true)
                {
                    // 如果单个场次最多可报名次数填写了数据 单场次最多可报名次数等于当前值，如果没有填写，则等于用户最多可报名次数
                    if (promotionEn.SingleSignCount.HasValue)
                    {
                        maxSessionSignCount = promotionEn.SingleSignCount.Value;
                    }
                    else
                    {
                        maxSessionSignCount = promotionEn.SignLimitCount.HasValue ? promotionEn.SignLimitCount.Value : 0;
                    }
                }
                else
                {
                    // 没开启的情况下
                    maxSessionSignCount = 99;
                }
            }
            else
            {
                result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                result.Message = "活动无须报名";
                return result;
            }
            #endregion
            List<PromotionSign> promotionSignList = new List<PromotionSign>();
            var signLimitCount = -1;
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {

                #region 查询所有报名信息
                promotionSignList = await promotionSignRepo.GetListByOtherID(mallID: request.MallID, promotionID: request.PromotionID, userID: userId);
                #endregion

                #region 筛选有效的报名数量
                var effectSignCount = promotionSignList.Count(x => x.AuditStatus != AuditStatus.AuditNo);
                #endregion
                // 有设置报名限制
                var getLimitModel = await actCycleLimitService.GetUserCycleLimit(activityModel: promotionEn, userID: userId, signSessionQuantity: 0, signQuantity: effectSignCount,nowTime:DateTime.Now);
                signLimitCount = getLimitModel.PersonLimitCount;               
            }

            var sessionList = await sessionRepo.GetEffectiveSessionListBySessionDate(request.MallID, promotionId: request.PromotionID, sessionDate: request.SessionDate);

            if (sessionList == null || sessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }

            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1)
            {
                sessionList = sessionList.FindAll(x => x.SessionStartDate < DateTime.Now.AddDays(promotionEn.TimeStamp) && x.SessionEndTime > DateTime.Now && x.SessionEndTime > promotionEn.StartTime && !x.IsExpire && x.CycleStatus == 0);
            }

            if (sessionList != null && sessionList.Count > 0)
            {
                var effectSession = sessionList.FindAll(x=>!x.IsExpire && x.CycleStatus == 0);
                if(effectSession == null || effectSession.Count < 1)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
                ChoiceSessionModel model;
                foreach(var item in effectSession)
                {
                    var signEnList = new List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>();
                    if (promotionSignList != null && promotionSignList.Count > 0)
                    {
                        signEnList = promotionSignList.FindAll(x => x.MallID == item.MallID && x.PromotionID == item.PromotionID && x.SessionID == item.ID && x.AuditStatus != AuditStatus.AuditNo);
                    }
                    model = new ChoiceSessionModel();
                    model.Name = item.Name;
                    model.SessionID = item.ID;
                    model.SessionStartTime = item.SessionStartTime;
                    model.SessionEndTime = item.SessionEndTime;
                    model.SessionDate = item.SessionStartDate;
                    model.StoreCount = item.RemainCount;
                    model.IsHasRemainCount = item.RemainCount > 0 ? true : false;
                    if (promotionEn.IsAudit)
                    {
                        model.StoreCount = item.TotalCount;
                    }
                    model.StoreRemaindCount = item.RemainCount;
                    if (signEnList != null && signEnList.Count > 0)
                    {
                        var userCanSignCount = maxSessionSignCount - signEnList.Count;
                        if(userCanSignCount < item.RemainCount)
                        {
                            model.StoreRemaindCount = userCanSignCount;
                        }
                        model.StoreRemaindCount = model.StoreRemaindCount < 0 ? 0 : model.StoreRemaindCount;
                        if (signLimitCount > -1)
                        {
                            if (model.StoreRemaindCount > signLimitCount)
                            {
                                model.StoreRemaindCount = signLimitCount;
                            }
                        }
                        if (model.StoreRemaindCount < 1)
                        {
                            model.IsDisplaySuccess = 1;
                        }
                        if (model.IsDisplaySuccess == 0)
                        {
                            // 判断场次是否结束了
                            if (item.SessionEndTime < DateTime.Now)
                            {
                                model.IsDisplaySuccess = 1;
                            }
                        }
                        
                        if (item.RemainCount < 1)
                        {
                            model.StoreCount = 0;
                        }
                        sessionModelList.Add(model);
                    }
                    else
                    {
                        if (maxSessionSignCount > item.RemainCount)
                        {
                            model.StoreRemaindCount = item.RemainCount;
                        }
                        else
                        {
                            model.StoreRemaindCount = maxSessionSignCount;
                        }
                        if (signLimitCount > -1)
                        {
                            if (model.StoreRemaindCount > signLimitCount)
                            {
                                model.StoreRemaindCount = signLimitCount;
                            }
                        }
                        //说明次场次当前用户未报名
                        if (item.RemainCount > 0)
                        {
                            sessionModelList.Add(model);
                        }
                        else
                        {
                            if (promotionEn.IsShowFullySession)
                            {
                                model.IsFullySession = true;
                                sessionModelList.Add(model);
                            }
                        }
                    }
                }
            }
            else
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            result.Data = sessionModelList;
            return result;
        }
        #endregion

        #region 检查场次
        /// <summary>
        /// 检查场次剩余数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckSessionResponse> CheckSession(CheckSessionRequest request,long userId)
        {
            var result = new CheckSessionResponse();
            var sessionItemList = new List<CheckSessionItem>();
            CheckSessionItem model;
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || request.SessionIdList == null || request.SessionIdList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion
            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(3) - DateTime.Now;
            var userIsExistsKey = $"user_session_check_{request.PromotionID}_{userId}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            //var promotionEn = await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            var promotionEn = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_1_getById", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            }, seconds: 60);
            if (promotionEn == null || promotionEn.Status != Status.Normal)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = "活动不存在或非正常状态";
                return result;
            }
            if (promotionEn.IsNeedSign && promotionEn.SignStartTime.HasValue && promotionEn.SignStartTime > DateTime.Now)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = "活动报名未开始";
                return result;
            }
            //var sessionList = await sessionRepo.GetSessionListByIdList(request.MallID,idList: request.SessionIdList);
            //if (sessionList == null || sessionList.Count < 1)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = "场次信息不存在";
            //    return result;
            //}
            foreach (var sessionId in request.SessionIdList)
            {
                model = new CheckSessionItem();
                model.SessionID = sessionId;
                //var sessionEn = sessionList.Find(x => x.ID == sessionId);
                /*string session_Key = string.Format("HD_{0}_{1}", request.PromotionID, sessionId);
                var seesionCount = proSessionRepo_Redis.Get<int>(session_Key);*/
                model.StoreCount = promotionEn.RewardPlanList[0].UseNumber < 1 ? 999 : (int)promotionEn.RewardPlanList[0].UseNumber;
               /* if (sessionEn != null && sessionEn.ID > 0)
                {
                    model.StoreCount = sessionEn.RemainCount;
                    if (promotionEn.IsAudit)
                    {
                        model.StoreCount = sessionEn.TotalCount;
                    }
                }*/
                sessionItemList.Add(model);
            }
            result.Data = sessionItemList;

            return result;
        }
        #endregion

        #region 实体转换
        /// <summary>
        /// 实体转换 (需增加多场次相关信息)
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private Mc.Mall.ClientApp.ActivityEntity.PromotionSign GetData(ActivitySignRequest entity, PromotionSessionType sessionType, int version, long sessionId)
        {
            return new Mc.Mall.ClientApp.ActivityEntity.PromotionSign()
            {
                CardNo = entity.CardNo,
                MallID = entity.MallID,
                Mobile = entity.Mobile,
                PromotionID = entity.PromotionID,
                PromotionName = entity.PromotionName,
                UID = entity.UID,
                SignTime = DateTime.Now,
                SessionID = sessionId,
                SessionType = sessionType,
                Version = version<2?1:2,
                IsInValidate = true
            };
        }


        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="promotion">优惠</param>
        /// <param name="userId">用户ID</param>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        private Tuple<PromotionOrder, PromotionOrderLog> GetOrderData(Promotion promotion, string payCenterOrderID, string orderNo, long userId, string mobile,
            long sessionId, DateTime nowTime, int minute, long signID, string userName, DateTime sessionEndTime, string commPageRightID = "", string commPageGuid = "",
            bool isEmpower = false, string authApplyID = "", List<ActivityRealName> realNameList = null, bool isNeedPayAmount = true, decimal actualPayAmount = 0)
        {
            var orderEn = new PromotionOrder()
            {
                PayCenterOrderID = payCenterOrderID,
                IsRefundStock = promotion.IsRefundStock,
                Amount = Convert.ToDecimal(promotion.PayAmount),
                ActualPayAmount = actualPayAmount,
                Bonus = promotion.DeductionBonus,
                SignID = signID,
                BonusStatus = PromotionBonusStatus.None,
                CouponStatus = PromotionCouponStatus.None,
                PayType = promotion.PayType,
                UserName = userName,
                //PayTime = DateTime.Now,
                CreateTime = nowTime,
                MallID = promotion.MallID,
                Mobile = mobile,
                OrderNo = orderNo,
                OrderStatus = PromotionOrderStatus.Unpay,//订单状态时为待支付
                PayStatus = (promotion.PayType == PromotionPayType.AllMoney || promotion.PayType == PromotionPayType.Mixed) ? PromotionPayState.Watting : PromotionPayState.None,
                PromotionID = promotion.ID,
                PromotionName = promotion.Name,
                SessionID = sessionId,
                SignStatus = promotion.IsAudit == true ? PromotionSignStatus.UnAudited : PromotionSignStatus.None,
                UpdateTime = DateTime.Now,
                ExpireTime = nowTime.AddMinutes(minute).AddSeconds(10),
                UserID = userId,
                SerialNo = commPageGuid,
                RightsID = commPageRightID,
                RefundStatus = PromotionRefundStatus.NotRefund,
                IsRefundRejection = false,
                RefundReason = "",
                Version = 2,
                IsSupportRefund = promotion.IsSupportRefund,
                IsNeedFee = promotion.IsNeedFee,
                IsAudit = promotion.IsAudit,
                NoPassTime = promotion.NoPassTime,
                IsAutoPassAudit = (promotion.IsNeedSign && promotion.IsSupportRefund && promotion.IsRefundAudit && promotion.RefundDateType == 1 && promotion.IsAutomaticAudit) ? true : false,
                IsEmpower = isEmpower,
                AuthApplyID = authApplyID,
                RealNameList = realNameList,
                RealName = realNameList.Count == 1 ? realNameList[0].RealName : "",
                IDCard = realNameList.Count == 1 ? realNameList[0].IDCard : "",
                IsMerchantCreation = promotion.IsMerchantCreation,
                ShopID = promotion.ShopID,
                ShopName = promotion.ShopName,
                MallName = promotion.MallName
            };

            if (promotion.IsSupportRefund)
            {
                #region 如果自动审核则获取自动审核时间
                if (promotion.RefundDateType == 1)
                {
                    if (promotion.CountDownHour > 0)
                        orderEn.AutoAuditEndTime = sessionEndTime.AddHours(-promotion.CountDownHour);
                    else
                        orderEn.AutoAuditEndTime = sessionEndTime.AddMinutes(-2);
                }
                #endregion
            }

            if (!promotion.IsNeedFee)
            {
                orderEn.OrderStatus = PromotionOrderStatus.Payed;
            }

            var orderLogEn = new PromotionOrderLog()
            {
                PayCenterOrderID = payCenterOrderID,
                OrderNo = orderEn.OrderNo,
                PromotionID = promotion.ID,
                PromotionName = promotion.Name,
                SessionID = sessionId,
                UserID = userId,
                OrderStatusOld = PromotionOrderStatus.Unpay,
                CreateTime = DateTime.Now,
                OperateDesc = "创建订单，订单状态为待支付",
            };
            if (!promotion.IsNeedFee)
            {
                orderLogEn.OperateDesc = "创建订单,订单已生成";
            }
            return new Tuple<PromotionOrder, PromotionOrderLog>(orderEn, orderLogEn);
        }

        /// <summary>
        /// 拼接场次选择返回参数
        /// </summary>
        /// <param name="list">场次数据</param>
        /// <param name="promotionId">活动ID</param>
        /// <param name="isAudit">是否审核</param>
        /// <returns></returns>
        private ActivitySessionModel GetSessionData(List<PromotionSession> list, List<PromotionSign> signList, long promotionId, bool isAudit)
        {
            var result = new ActivitySessionModel();
            //日期
            var sessionDateList = new List<ChoiceSessionDate>();
            ChoiceSessionDate sessionDate;
            //场次
            var sessionModelList = new List<ChoiceSessionModel>();
            ChoiceSessionModel sessionModel;
            result.PromotionID = promotionId;
            var sessionGroup = list.GroupBy(x => x.SessionStartDate);
            var index = 0;
            foreach (var sessionD in sessionGroup)
            {
                index = 0;
                #region 日期
                sessionDate = new ChoiceSessionDate();
                sessionDate.SessionDate = sessionD.Key;
                sessionDate.Week = GetDateWeek(sessionD.Key);
                #endregion

                #region 场次
                foreach (var item in sessionD)
                {
                    var signEn = signList.Find(x => x.MallID == item.MallID && x.PromotionID == item.PromotionID && x.SessionID == item.ID);
                    sessionModel = new ChoiceSessionModel();
                    sessionModel.SessionEndTime = item.SessionEndTime;
                    sessionModel.SessionID = item.ID;
                    sessionModel.Name = item.Name;
                    sessionModel.SessionStartTime = item.SessionStartTime;
                    sessionModel.SessionDate = sessionD.Key;
                    sessionModel.IsHasRemainCount = item.RemainCount > 0 ? true : false;
                    if (signEn != null)
                    {
                        index++;
                    }
                    else
                    {
                        if (isAudit)
                        {
                            sessionModel.StoreCount = item.TotalCount;
                        }
                        else
                        {
                            sessionModel.StoreCount = item.RemainCount;
                        }
                        sessionModelList.Add(sessionModel);
                    }
                }
                #endregion 
                if (index < sessionD.Count())
                {
                    sessionDateList.Add(sessionDate);
                }
            }
            result.ChoiceSessionDateList = sessionDateList;
            result.ChoiceSessionModelList = sessionModelList;
            return result;
        }

        /// <summary>
        /// 获取所有的场次  包含了用户对该场次的报名审核状态
        /// </summary>
        /// <param name="list">场次数据</param>
        /// <param name="promotionId">活动ID</param>
        /// <param name="isAudit">是否审核</param>
        /// <param name="version">版本【等于2时为最新多场次多人次版本】</param>
        /// <param name="signLimitCount">周期报名限制【-1时说明没有限制】</param>
        /// <returns></returns>
        private ActivitySessionModel GetAllSessionData(List<PromotionSession> list, List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign> signList, long promotionId, bool isAudit,Promotion promotionEn,int version,int signLimitCount)
        {
            var result = new ActivitySessionModel();
            //日期
            var sessionDateList = new List<ChoiceSessionDate>();
            ChoiceSessionDate sessionDate;
            //场次
            var sessionModelList = new List<ChoiceSessionModel>();
            ChoiceSessionModel sessionModel;
            result.PromotionID = promotionId;
            var sessionGroup = list.GroupBy(x => x.SessionStartDate);
            // 每个场次最多可以报名次数 不填写时99
            var maxSessionSignCount = 0;
            // 如果活动需要报名并且打开了报名次数限制
            if(promotionEn.IsNeedSign)
            {
                if (promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value == true)
                {
                    // 如果单个场次最多可报名次数填写了数据 单场次最多可报名次数等于当前值，如果没有填写，则等于用户最多可报名次数
                    if (promotionEn.SingleSignCount.HasValue)
                    {
                        maxSessionSignCount = promotionEn.SingleSignCount.Value;
                    }
                    else
                    {
                        maxSessionSignCount = promotionEn.SignLimitCount.HasValue ? promotionEn.SignLimitCount.Value : 0;
                    }
                }
                else
                {
                    // 没开启的情况下
                    maxSessionSignCount = 99;
                }
            }
            // 此日期下场次数量
            var sessionCount = 0;
            foreach (var sessionD in sessionGroup)
            {
                sessionCount = 0;
                #region 日期
                sessionDate = new ChoiceSessionDate();
                sessionDate.SessionDate = sessionD.Key;
                sessionDate.Week = GetDateWeek(sessionD.Key);
                #endregion

                #region 场次
                foreach (var item in sessionD)
                {
                    var signEnList = signList.FindAll(x => x.MallID == item.MallID && x.PromotionID == item.PromotionID && x.SessionID == item.ID && x.AuditStatus!= AuditStatus.AuditNo);
                    sessionModel = new ChoiceSessionModel();
                    sessionModel.SessionEndTime = item.SessionEndTime;
                    sessionModel.SessionID = item.ID;
                    sessionModel.Name = item.Name;
                    sessionModel.SessionStartTime = item.SessionStartTime;
                    sessionModel.SessionDate = sessionD.Key;
                    sessionModel.IsHasRemainCount = item.RemainCount > 0 ? true : false;
                    sessionModel.IsFullySession = false;
                    // 场次已经报过名了【达到单场次报名上限，或者报名名额没有了  置为1】
                    sessionModel.IsDisplaySuccess = 0;

                    if (isAudit)
                    {
                        sessionModel.StoreCount = item.TotalCount;
                    }
                    else
                    {
                        sessionModel.StoreCount = item.RemainCount;
                    }
                    if (signEnList != null && signEnList.Count>0)
                    {
                        // 还可以报名次数 等于 
                        var userCanSignCount = maxSessionSignCount - signEnList.Count;
                        if(userCanSignCount>=item.RemainCount)
                        {
                            sessionModel.StoreRemaindCount = item.RemainCount;
                        }
                        else
                        {
                            sessionModel.StoreRemaindCount = userCanSignCount;
                        }
                        // 如果剩余名额小于0 改为0
                        sessionModel.StoreRemaindCount = sessionModel.StoreRemaindCount < 0 ? 0 : sessionModel.StoreRemaindCount;

                        if (signLimitCount > -1)
                        {
                            if(sessionModel.StoreRemaindCount> signLimitCount)
                            {
                                sessionModel.StoreRemaindCount = signLimitCount;
                            }
                        }
                        if (sessionModel.StoreRemaindCount<1)
                        {
                            sessionModel.IsDisplaySuccess = 1;
                        }
                        if(sessionModel.IsDisplaySuccess==0)
                        {
                            // 判断场次是否结束了
                            if(item.SessionEndTime<DateTime.Now)
                            {
                                sessionModel.IsDisplaySuccess = 1;
                            }
                        }
                        if (version<2 && signEnList.Count==1)
                        {
                            var signEn = signEnList[0];
                            sessionModel.UserSignStatus = signEn.Status;
                            sessionModel.AuditStatus = signEn.AuditStatus;
                        }
                       
                        if (item.RemainCount < 1)
                        {
                            sessionModel.StoreCount = 0;
                        }
                        sessionModelList.Add(sessionModel);
                        sessionCount++;
                    } 
                    else
                    {
                        if(maxSessionSignCount> item.RemainCount)
                        {
                            sessionModel.StoreRemaindCount = item.RemainCount;
                        }
                        else
                        {
                            sessionModel.StoreRemaindCount = maxSessionSignCount;
                        }
                        if (signLimitCount > -1)
                        {
                            if (sessionModel.StoreRemaindCount > signLimitCount)
                            {
                                sessionModel.StoreRemaindCount = signLimitCount;
                            }
                        }

                        //说明次场次当前用户未报名
                        if (item.RemainCount>0)
                        {
                            sessionModelList.Add(sessionModel);
                            sessionCount++;
                        }
                        else
                        {
                            if (promotionEn.IsShowFullySession)
                            {
                                sessionModel.IsFullySession = true;
                                sessionModelList.Add(sessionModel);
                                sessionCount++;
                            }
                        }
                    }

                    //sessionModelList.Add(sessionModel);
                }
                #endregion
                // 如果次场次没有数据可展示 则不展示场次日期
                if (sessionCount > 0)
                {
                    sessionDateList.Add(sessionDate);
                }
            }
            result.ChoiceSessionDateList = sessionDateList;
            result.ChoiceSessionModelList = sessionModelList;
            result.SignLimitCount = (promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value == true) ? promotionEn.SignLimitCount : 999;
            return result;
        }

        /// <summary>
        /// 获取星期
        /// </summary>
        /// <param name="sessionDate"></param>
        /// <returns></returns>
        private string GetDateWeek(DateTime sessionDate)
        {
            string week = "";
            switch (sessionDate.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    week = "周一";
                    break;
                case DayOfWeek.Tuesday:
                    week = "周二";
                    break;
                case DayOfWeek.Wednesday:
                    week = "周三";
                    break;
                case DayOfWeek.Thursday:
                    week = "周四";
                    break;
                case DayOfWeek.Friday:
                    week = "周五";
                    break;
                case DayOfWeek.Saturday:
                    week = "周六";
                    break;
                case DayOfWeek.Sunday:
                    week = "周日";
                    break;
            }
            return week;
        }

        #endregion

        #region 报名列表
        /// <summary>
        /// 报名列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<ActivitySignListResponse> GetSignList(ActivitySignListRequest request, long userId, int minutus)
        {
            var result = new ActivitySignListResponse();
            #region 参数判断
            if (request.MallID < 1 || userId < 1 || request.PageIndex < 1 || request.PageSize < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询数据
            var orderList = new List<PromotionOrder>();
            if (request.Version == 1)
                orderList = await activityRepo.GetOrderListV2(mallId: request.MallID, userId: userId, searchType: request.SearchType, pageIndex: request.PageIndex, pageSize: request.PageSize);
            else
                orderList = await activityRepo.GetOrderList(mallId: request.MallID, userId: userId, searchType: request.SearchType, pageIndex: request.PageIndex, pageSize: request.PageSize);

            var promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            if (orderList != null && orderList.Count > 0)
            {
                var promotionIdList = orderList.Select(o => o.PromotionID).ToList();
                promotionList = await promotionRepo.GetPromotionListByIDList(idList: promotionIdList);
            }
            #endregion

            #region 查询总分类信息
            //var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            #endregion

            #region 拼接数据

            var dataList = GetSignModelList(orderList: orderList, promotionList: promotionList, minutus: minutus, category: activityCategory,version:request.Version);

            result.Data = dataList;

            #endregion

            return result;
        }

        /// <summary>
        /// 报名列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<ActivitySignRecoredResponse> GetSignListV2(ActivitySignListRequest request, long userId, int minutus)
        {
            var result = new ActivitySignRecoredResponse();
            result.Data = new ActivitySignRecord();
            #region 参数判断
            if (request.MallID < 1 || userId < 1 || request.PageIndex < 1 || request.PageSize < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询数据
            var orderList = new List<PromotionOrder>();
            if (request.Version == 1)
                orderList = await activityRepo.GetOrderListV2(mallId: request.MallID, userId: userId, searchType: request.SearchType, pageIndex: request.PageIndex, pageSize: request.PageSize);
            else
                orderList = await activityRepo.GetOrderList(mallId: request.MallID, userId: userId, searchType: request.SearchType, pageIndex: request.PageIndex, pageSize: request.PageSize);

            var promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            if (orderList != null && orderList.Count > 0)
            {
                var promotionIdList = orderList.Select(o => o.PromotionID).ToList();
                promotionList = await promotionRepo.GetPromotionListByIDList(idList: promotionIdList);
            }
            #endregion

            #region 查询总分类信息
            //var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            #endregion

            #region 拼接数据

            var dataList = GetSignModelList(orderList: orderList, promotionList: promotionList, minutus: minutus, category: activityCategory, version: request.Version);

            result.Data.SignList = dataList;
            result.Data.IsSupportBilling = activityCategory.IsSupportBilling;

            #endregion

            return result;
        }

        /// <summary>
        /// 香港置地报名记录列表
        /// 活动时间使用报名时写入订单的活动场次开始时间
        /// </summary>
        public async Task<XGZDSignListResponse> GetXGZDSignList(XGZDSignListRequest request, long userId, int minutus)
        {
            var result = new XGZDSignListResponse
            {
                Data = new XGZDActivitySignRecord
                {
                    SignList = new List<XGZDActivitySignModel>()
                }
            };
            if (request.MallID < 1 || userId < 1 || request.DataType < 1 || request.DataType > 2
                || request.SearchType < 0 || request.SearchType > 5 || request.OrderField < 1
                || request.OrderField > 3 || request.PageIndex < 1 || request.PageSize < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 即将开始只支持全部、待支付、待审核、报名成功；活动记录只支持全部、报名成功、已取消、已退款
            if ((request.DataType == 1 && request.SearchType > 3)
                || (request.DataType == 2 && (request.SearchType == 1 || request.SearchType == 2)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var orderList = await activityRepo.GetXGZDOrderList(
                mallId: request.MallID,
                userId: userId,
                dataType: request.DataType,
                searchType: request.SearchType,
                orderField: request.OrderField,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize,
                nowTime: DateTime.Now,
                resolveMissingTime: orders => ResolveXGZDOrderTimes(orders, request.MallID, userId));

            var promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            if (orderList != null && orderList.Count > 0)
            {
                promotionList = await promotionRepo.GetPromotionListByIDList(
                    idList: orderList.Select(o => o.PromotionID).Distinct().ToList());
            }

            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache(
                $"{request.MallID}_1_ptRepoGetCategoryBySomeID",
                async () => await ptRepo.GetCategoryBySomeID(
                    mallid: request.MallID, type: PromotionUsedForType.Activity), seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }

            var signList = GetSignModelList(orderList: orderList, promotionList: promotionList,
                minutus: minutus, category: activityCategory, version: 1);
            var orderMap = orderList.ToDictionary(order => order.ID);
            result.Data.SignList = signList.Select(item =>
            {
                var order = orderMap[item.OrderID];
                return new XGZDActivitySignModel
                {
                    MallID = item.MallID,
                    PromotionID = item.PromotionID,
                    SessionID = item.SessionID,
                    Version = item.Version,
                    ExpireTime = item.ExpireTime,
                    CurrentTime = item.CurrentTime,
                    OrderID = item.OrderID,
                    PromotionName = item.PromotionName,
                    PayType = item.PayType,
                    PayBonus = item.PayBonus,
                    PayAmount = item.PayAmount,
                    SignStatus = item.SignStatus,
                    OrderStatus = item.OrderStatus,
                    OperationTime = item.OperationTime,
                    Photo = item.Photo,
                    RefundApplyTime = item.RefundApplyTime,
                    RefundComplateTime = item.RefundComplateTime,
                    CanChange = item.CanChange,
                    ChangeQuantity = item.ChangeQuantity,
                    ActualPayAmount = item.ActualPayAmount,
                    BenefitAmout = item.BenefitAmout,
                    SessionDay = order.SessionDay,
                    ActivitySessionStartTime = order.ActivitySessionStartTime,
                    RecordStatus = GetXGZDRecordStatus(order)
                };
            }).ToList();
            result.Data.IsSupportBilling = activityCategory.IsSupportBilling;
            return result;
        }

        /// <summary>为旧支付拆单缺少时间的订单批量补算场次时间，仅用于本次列表查询。</summary>
        private async Task ResolveXGZDOrderTimes(List<PromotionOrder> orders, long mallID, long userID)
        {
            var promotionIDs = orders.Select(x => x.PromotionID).Distinct().ToList();
            var promotions = await promotionRepo.GetPromotionListByIDList(promotionIDs);
            var signIDs = orders.SelectMany(x => x.SignID > 0 ? new List<long> { x.SignID }
                : x.SignIDList ?? new List<long>()).Distinct().ToList();
            var signs = new List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>();
            if (signIDs.Count > 0)
            {
                var signFilter = Builders<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>.Filter;
                signs = await promotionSignRepo.GetListAsync(filter: signFilter.And(
                    signFilter.Eq(x => x.MallID, mallID), signFilter.Eq(x => x.UID, userID),
                    signFilter.In(x => x.ID, signIDs), signFilter.In(x => x.PromotionID, promotionIDs)));
            }
            var sessionIDs = orders.Select(x => x.SessionID).Where(x => x > 0).Distinct().ToList();
            var sessions = new List<PromotionSession>();
            if (sessionIDs.Count > 0)
            {
                var sessionFilter = Builders<PromotionSession>.Filter;
                sessions = await sessionRepo.GetListAsync(filter: sessionFilter.And(
                    sessionFilter.Eq(x => x.MallID, mallID), sessionFilter.In(x => x.ID, sessionIDs),
                    sessionFilter.In(x => x.PromotionID, promotionIDs)));
            }
            var promotionMap = promotions.Where(x => x.MallID == mallID).ToDictionary(x => x.ID);
            var signMap = signs.ToDictionary(x => x.ID);
            var sessionMap = sessions.ToDictionary(x => x.ID);
            foreach (var order in orders)
            {
                promotionMap.TryGetValue(order.PromotionID, out var promotion);
                var orderSignIDs = order.SignID > 0 ? new List<long> { order.SignID } : order.SignIDList ?? new List<long>();
                var relatedSigns = orderSignIDs.Where(signMap.ContainsKey).Select(id => signMap[id])
                    .Where(x => x.PromotionID == order.PromotionID);
                sessionMap.TryGetValue(order.SessionID, out var session);
                if (session != null && session.PromotionID != order.PromotionID)
                    session = null;
                SetXGZDMissingOrderTime(order, promotion, relatedSigns, session);
            }
        }

        internal static void SetXGZDMissingOrderTime(PromotionOrder order,
            Mc.Mall.ClientApp.ActivityEntity.Promotion? promotion,
            IEnumerable<Mc.Mall.ClientApp.ActivityEntity.PromotionSign> signs, PromotionSession? session)
        {
            if (order.ActivitySessionStartTime.HasValue)
                return;
            if (promotion != null && promotion.SessionType == PromotionSessionType.Cycle)
            {
                order.ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(promotion.StartTime);
                return;
            }
            var sign = signs.Where(x => x.SessionStartTime > DateTime.MinValue)
                .OrderBy(x => PromotionOrder.GetActivitySessionStartTime(x.SessionStartTime,
                    x.SessionDay > 0 ? x.SessionDay : order.SessionDay)).FirstOrDefault();
            if (sign != null)
            {
                var day = sign.SessionDay > 0 ? sign.SessionDay : order.SessionDay;
                order.ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(sign.SessionStartTime, day);
                if (order.SessionDay == 0)
                    order.SessionDay = day;
            }
            else if (session != null && session.SessionStartTime > DateTime.MinValue)
            {
                order.ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(session.SessionStartTime, order.SessionDay);
            }
        }

        private int GetXGZDRecordStatus(PromotionOrder order)
        {
            if (order.PayStatus == PromotionPayState.RefundSuccess
                || order.RefundStatus == PromotionRefundStatus.Refunded)
            {
                return 5;
            }
            if (order.PayStatus == PromotionPayState.IsCancel || order.IsNotPayToCancel
                || order.OrderStatus == PromotionOrderStatus.Expired
                || order.SignStatus == PromotionSignStatus.SignFaile)
            {
                return 4;
            }
            if (order.PayStatus == PromotionPayState.Watting)
            {
                return 1;
            }
            var isSignAudit = order.SignStatus == PromotionSignStatus.UnAudited
                              && (order.OrderStatus == PromotionOrderStatus.Payed
                                  || order.OrderStatus == PromotionOrderStatus.SubmitSuccess);
            var isRefundAudit = order.SignStatus == PromotionSignStatus.SignSuccess
                                && order.OrderStatus == PromotionOrderStatus.AuditSuccess
                                && order.RefundStatus == PromotionRefundStatus.RefundAudit;
            if (isSignAudit || isRefundAudit)
            {
                return 2;
            }
            if (order.SignStatus == PromotionSignStatus.SignSuccess
                && order.RefundStatus != PromotionRefundStatus.RefundAudit)
            {
                return 3;
            }
            // 其他异常或已关闭状态不按报名成功展示
            return 4;
        }

        #region 拼接报名列表返回实体

        private List<ActivitySignModel> GetSignModelList(List<PromotionOrder> orderList, List<Mc.Mall.ClientApp.ActivityEntity.Promotion> promotionList, int minutus, PromotionCategory category,int version)
        {
            var list = new List<ActivitySignModel>();
            if (promotionList == null)
            {
                promotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            }
            DateTime currentTime = DateTime.Now.AddSeconds(1);
            ActivitySignModel signModel;
            foreach (var item in orderList)
            {
                signModel = new ActivitySignModel();
                signModel.MallID = item.MallID;
                signModel.PromotionID = item.PromotionID;
                signModel.SessionID = item.SessionID;
                signModel.OrderID = item.ID;
                signModel.CurrentTime = currentTime;
                signModel.RefundApplyTime = item.RefundApplyTime.HasValue ? item.RefundApplyTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                signModel.RefundComplateTime = item.RefundComplateTime.HasValue ? item.RefundComplateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                var promotionEn = promotionList.Find(o => o.ID == item.PromotionID);
                if (promotionEn != null)
                {
                    signModel.PromotionName = promotionEn.Name;
                    signModel.PayType = item.PayType;
                    signModel.PayAmount = Math.Round((double)item.Amount, 2);
                    signModel.PayBonus = (double)item.Bonus;
                    signModel.Photo = GetSmallImg(promotionEn: promotionEn);
                    signModel.Version = promotionEn.Version < 2 ? 1 : 2;

                }
                signModel.OperationTime = item.UpdateTime;

                #region 报名状态
                if (item.OrderStatus == PromotionOrderStatus.AuditSuccess)
                {
                    signModel.SignStatus = 1;
                }
                else
                {
                    signModel.SignStatus = 2;
                }
                #endregion

                #region 订单状态

                if (item.PayStatus == PromotionPayState.Watting)
                {
                    signModel.OrderStatus = 1;
                    signModel.ExpireTime = item.CreateTime.AddMinutes(minutus);
                }
                else if (item.SignStatus == PromotionSignStatus.UnAudited)
                {
                    signModel.OrderStatus = 2;
                }
                else if (item.SignStatus == PromotionSignStatus.SignSuccess)
                {
                    signModel.OrderStatus = 3;
                    if(item.IsRefundRejection)
                    {
                        signModel.OrderStatus = 8;
                    }
                }
                else if (item.IsAudit == true && item.OrderStatus == PromotionOrderStatus.AuditFaile)
                {
                    //报名不通过置为报名失败
                    signModel.OrderStatus = 4;
                }
                else if (item.OrderStatus == PromotionOrderStatus.Expired)
                {
                    signModel.OrderStatus = 6;
                }
                else if (item.OrderStatus == PromotionOrderStatus.AuditFaile)
                {
                    signModel.OrderStatus = 4;
                }
                else
                {
                    signModel.OrderStatus = 6;
                }
                if (version == 1)
                {
                    if (item.RefundStatus == PromotionRefundStatus.RefundAudit)
                    {
                        signModel.OrderStatus = 7;
                    }
                    if(item.IsNotPayToCancel)
                    {
                        signModel.OrderStatus = 6;
                    }
                }
                else
                {
                    if(signModel.OrderStatus == 8)
                    {
                        signModel.OrderStatus = 3;
                    }
                }
                #endregion

                #region 实际支付金额与优惠金额
                signModel.ActualPayAmount = item.BenefitAmout > 0 ? item.ActualPayAmount : decimal.Round(item.Amount, 2);
                signModel.BenefitAmout = decimal.Round((item.Amount - signModel.ActualPayAmount), 2);
                #endregion
                list.Add(signModel);
            }

            return list;
        }

        /// <summary>
        /// 有小图时返回小图
        /// </summary>
        /// <param name="promotionEn"></param>
        /// <returns></returns>
        private string GetSmallImg(Promotion promotionEn)
        {
            // 只要传了小图就返回小图
            return string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;            
        }

        /// <summary>
        /// 获取图片地址
        /// </summary>
        /// <param name="activityCategory"></param>
        /// <param name="promotionEn"></param>
        /// <returns></returns>
        private string GetImgUrl(PromotionCategory activityCategory, Promotion promotionEn)
        {
            #region 图片
            var showImg = "";
            switch (activityCategory.PromotionDisplayStyle)
            {
                case PromotionDisplayStyle.SmallGraphic:
                    showImg = string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
                    break;
                case PromotionDisplayStyle.BigGraphicVerlay:
                case PromotionDisplayStyle.BigImage:
                case PromotionDisplayStyle.BigGraphicSeparate:
                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                    showImg = promotionEn.Photo;
                    break;
                case PromotionDisplayStyle.TwoGraphic:
                    showImg = string.IsNullOrWhiteSpace(promotionEn.MidPhotoForList) ? promotionEn.Photo : promotionEn.MidPhotoForList;
                    break;
                default:
                    showImg = promotionEn.Photo;
                    break;
            }
            #endregion
            return showImg;
        }

        #endregion

        #endregion

        #endregion

        #region 生成支付单
        /// <summary>
        /// 生成支付单
        /// </summary>
        /// <param name="order">活动订单</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="payUrl">支付成功回调地址</param>
        /// <returns></returns>
        private PayOrderRequest GetPayOrderRequest(string orderId, Promotion promotion, long userId, DateTime nowTime, string payUrl, int mintues,int count=1,double bAmount=0)
        {
            var payAmount = Convert.ToDecimal(promotion.PayAmount * count);
            if(bAmount>0)
            {
                payAmount= payAmount - Convert.ToDecimal((bAmount / 100).ToString("0.##"));
            }
            return new PayOrderRequest()
            {
                OrderNo = orderId,
                Amount = payAmount ,// Convert.ToDecimal(promotion.PayAmount* count),
                MallId = promotion.MallID,
                OrderDes = promotion.Name,
                UserId = userId,
                ExpireMintues = mintues,
                PayTarget = 9,
                ReturnUrl = payUrl.Replace("{MallID}", promotion.MallID.ToString()).Replace("{OrderID}", orderId),
                CreateTime = nowTime,
                OrderType = "场次活动订单",
            };
        }

        #endregion

        #region 查询支付单支付状态
        /// <summary>
        /// 查询支付单支付状态
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public async Task<ActivityPayResultModelResponse> GetOrderPayState(ActivityPayResultRequest request, string payUrl)
        {
            var result = new ActivityPayResultModelResponse();
            var payResultModel = new ActivityPayResultModel();
            #region 参数判断
            if (string.IsNullOrEmpty(request.OrderNo) || string.IsNullOrEmpty(payUrl))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion
            #region 订单
            var orderEn = await activityRepo.GetOrderByOrderNo(orderNo: request.OrderNo);
            if (orderEn == null)
            {
                result.Code = CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = CodeEnum.ActivityOrderNotExist.GetDesc();
                return result;
            }
            #endregion

            #region 拼接返回值
            if (orderEn.PayStatus == PromotionPayState.PaySuccess)
            {
                payResultModel.PayState = 1;
            }
            else
            {
                if (orderEn.ExpireTime < DateTime.Now)
                {
                    payResultModel.PayState = 3;
                }
                else if (orderEn.PayStatus == PromotionPayState.Watting)
                {
                    payResultModel.PayState = 2;
                    payResultModel.PayUrl = payUrl.ToLower().Replace("{mallid}", orderEn.MallID.ToString()).Replace("{oid}", orderEn.PayCenterOrderID);
                }
            }
            payResultModel.PromotionID = orderEn.PromotionID;
            payResultModel.SessionID = orderEn.SessionID;
            payResultModel.OrderID = orderEn.ID;
            if (request.IsSearchDetail == 1)
            {
                if (orderEn.IsParentOrder == 1)
                {
                    if (orderEn.SignIDList != null && orderEn.SignIDList.Count > 0)
                    {
                        var childOrders = await activityRepo.GetOrdersBySigns(actID: orderEn.PromotionID, signIDList: orderEn.SignIDList);
                        foreach(var item in childOrders)
                        {
                            if(string.IsNullOrEmpty(payResultModel.SignSessionID))
                                payResultModel.SignSessionID = $"{item.ID}|{item.SessionID}";
                            else
                                payResultModel.SignSessionID = $"{payResultModel.SignSessionID},{item.ID}|{item.SessionID}";
                        }
                    }
                }
                else
                {
                    payResultModel.SignSessionID = $"{orderEn.ID}|{orderEn.SessionID}";
                }               
            }
            result.Data = payResultModel;
            #endregion
            if(orderEn.PayStatus == PromotionPayState.Watting)
            {
                await DeclarePayTask(orderEn);
            }

            return result;
        }

        #endregion


        #region 增加任务数据
        /// <summary>
        /// 增加任务数据
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="orderId">订单ID</param>
        /// <param name="sessionId">场次ID</param>
        /// <param name="status">状态</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        private async Task ModifyBonusFail(Promotion promotion, PromotionOrder order, string orderNo, long signId, long sessionId, ActionType actionType, long userId, int tryCount = 3, string actionTaskMsg = "",bool isRefundStockPlusCoupon = false)
        {
            var refundOrderId = string.Empty;
            if (actionType != ActionType.SendCoupon)
            {
                refundOrderId = IdBuilder.CreateRefundOrderId(order.UserID);//退单编号
            }
            else
            {
                refundOrderId = Mc.Util.GUDIHelper.GetBy32();
            }
            PromotionTask task = new PromotionTask();
            task.TaskNo = refundOrderId;
            task.CreateTime = DateTime.Now;
            task.OrderID = order.ID;
            task.SignID = signId;
            task.PromotionID = promotion.ID;
            task.SessionID = sessionId;
            task.ActionType = actionType;
            task.TryCount = tryCount;
            task.RetryOverCount = tryCount;
            task.Status = PromotionTaskStatus.Queue;
            task.UserID = userId;
            task.ActionTypeDesc = actionTaskMsg;
            task.IsRefundStock = isRefundStockPlusCoupon;
            await taskRepo.InsertAsync(task);

            if (actionType != ActionType.SendCoupon)
            {
                //不是发券则增加退单
                PromotionRefundOrder refundOrder = new PromotionRefundOrder();
                refundOrder.MallID = promotion.MallID;
                refundOrder.OrderID = order.ID;
                refundOrder.OrderNo = order.OrderNo;
                refundOrder.RefundOrderNo = refundOrderId;
                refundOrder.SignTime = order.SignTime;
                refundOrder.PromotionID = promotion.ID;
                refundOrder.PromotionName = promotion.Name;
                refundOrder.IsRefundStock = actionType == ActionType.RefundStock ? true : false;
                refundOrder.SessionID = sessionId;
                refundOrder.UserID = userId;
                refundOrder.UserName = order.UserName;
                refundOrder.Mobile = order.Mobile;
                refundOrder.Bonus = order.Bonus;
                refundOrder.Amount = order.IsUseDiscount ? order.ActualPayAmount : order.Amount;
                refundOrder.PayType = order.PayType;
                refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
                if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.BonusStatus = PromotionBonusStatus.None;
                }
                if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.RefundStatus = PromotionPayState.Refunding;
                }
                await refundOrderRepo.InsertAsync(refundOrder);

                PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
                refundOrderLog.RefundOrderID = refundOrder.ID;
                refundOrderLog.MallID = promotion.MallID;
                refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
                refundOrderLog.PromotionID = promotion.ID;
                refundOrderLog.PromotionName = promotion.Name;
                refundOrderLog.SessionID = sessionId;
                refundOrderLog.UserID = userId;
                refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
                if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrderLog.BonusStatusNew = PromotionBonusStatus.None;
                }
                if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrderLog.RefundStatusNew = PromotionPayState.Refunding;
                }
                await refundOrderLogRepo.InsertAsync(refundOrderLog);
            }
        }

        #endregion

        #region 活动Test
        /// <summary>
        /// 用于活动Test
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ActivitySubmitSignInfoResponse> SignUpTest(ActivitySignRequest request)
        {
            var result = new ActivitySubmitSignInfoResponse();

            var submitModel = new ActivitySubmitSignInfoModel();
            var amount = 0;

            if (request.RightsList != null && request.RightsList.Count > 0)
            {
                amount = request.RightsList.Sum(x => x.Amount);
            }
            if (string.IsNullOrEmpty(request.SessionID))
            {
                request.SessionID = "0";
            }
            long requestSessionID = 0l;
            long.TryParse(request.SessionID, out requestSessionID);

            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || request.UID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (request.MallID != 10008 && request.MallID!= 10166)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "【仅10008与10166可以用于批量测试】";
                return result;
            }

            #endregion

            #region 变量            
            var orderId = IdBuilder.CreateOrderId(request.UID);//订单编号
            var nowTime = DateTime.Now;//当前时间
            string userName = string.Empty;
            string nickName = string.Empty;
            #endregion

            #region 活动判断[是否存在、有效期内]
            //查询活动信息
            var activityModel = await promotionRepo.GetAsync(t => t.ID == request.PromotionID && t.MallID == request.MallID && t.UsedForType == Enum.PromotionUsedForType.Activity && t.Status == Enum.Status.Normal);
            if (activityModel == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (activityModel.Version < 2)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "【只能报名多场次版本活动】";
                return result;
            }
            //需要报名的活动是否在有效期内
            if (activityModel.IsNeedSign && (activityModel.SignStartTime >= nowTime || activityModel.SignEndTime <= nowTime))
            {
                result.Code = CodeEnum.ActivityNotSignTime.GetValue();
                result.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                return result;
            }
            submitModel.IsNeedAudit = activityModel.IsAudit;
            submitModel.IsNeedDeduBonus = (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed);
            #endregion

            #region 场次信息

            if (activityModel.SessionType == PromotionSessionType.Multi && requestSessionID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var sessionEn = new PromotionSession();
            if (activityModel.SessionType == PromotionSessionType.Multi)
            {
                //多场次
                sessionEn = await sessionRepo.GetAsync(x => x.ID == requestSessionID && x.IsDel == false);
            }
            else if (activityModel.SessionType == PromotionSessionType.Single)
            {
                //单场次
                sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
            }
            else if (activityModel.SessionType == PromotionSessionType.Cycle)
            {
                //周期场次
                sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
            }
            #endregion

            #region 场次是否存在
            if (sessionEn == null || sessionEn.ID < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            submitModel.SessionID = sessionEn.ID;
            #endregion

            #region 场次时间必须大于当前时间
            if (sessionEn.SessionEndTime.AddMinutes(-1) <= DateTime.Now)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = "场次结束时间必须大于当前时间";
                return result;
            }
            #endregion

            #region 场次结束时间必须大于入场开始时间
            if (sessionEn.SessionEndTime <= sessionEn.EnterStartTime)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = "场次结束时间必须大于入场开始时间";
                return result;
            }
            #endregion

            #region Redis判断

            #region 判断用户是否已经报名过            
            TimeSpan ts = DateTime.Now.Date.AddDays(1).AddSeconds(-1) - DateTime.Now; //当天有效;
            //string key = string.Format("HD_User_{0}_{1}_{2}", sessionEn.PromotionID, sessionEn.ID, request.UID);
            //bool isExists = proSessionRepo_Redis.IsKeyExists(key: key, value: 1, ts: ts);
            //if (!isExists)
            //{
            //    result.Code = CodeEnum.ActivityIsSign.GetValue();
            //    result.Message = CodeEnum.ActivityIsSign.GetDesc()+"[User]";
            //    return result;
            //}
            #endregion

            #region 减少Redis库存
            string session_Key = string.Format("HD_{0}_{1}", sessionEn.PromotionID, sessionEn.ID);
            //先查询场次的Redis库存是否存在，如果不存在则新建
            //var ts = sessionEn.SessionEndTime - DateTime.Now;
            var isSessionRedisExists = proSessionRepo_Redis.IsKeyExists(key: session_Key, value: sessionEn.RemainCount, ts: ts);
            if (!isSessionRedisExists)
            {
                //减少场次Redis库存
                var isSuccess = proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: -1);
                if (!isSuccess)
                {
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc() + "[Session]";
                    return result;
                }
            }
            //else
            //{
            //    var ts = sessionEn.SessionEndTime - DateTime.Now;
            //    proSessionRepo_Redis.SetSessionUserRedis(key: session_Key, value: sessionEn.RemainCount, ts: ts);
            //}
            #endregion

            #endregion

            //活动只能一次的判断去掉

            #region 场次中库存是否足够
            if (activityModel.SessionType == PromotionSessionType.Multi)
            {
                //多场次
                if (sessionEn.RemainCount < 1)
                {
                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = "太火爆了,所有场次均已报满";// CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }
            else if (activityModel.SessionType == PromotionSessionType.Single)
            {
                //单场次
                if (sessionEn.RemainCount < 1)
                {
                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }
            else if (activityModel.SessionType == PromotionSessionType.Cycle)
            {
                //周期场次
                if (sessionEn.RemainCount < 1)
                {
                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion
                    result.Code = CodeEnum.ActivitySignOut.GetValue();
                    result.Message = CodeEnum.ActivitySignOut.GetDesc();
                    return result;
                }
            }

            #endregion

            #region 验证报名信息必填项
            var signFieldValueList = new List<Entity.PromotionSignFieldValue>();
            if (activityModel.IsWriteRI)
            {
                signFieldValueList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Entity.PromotionSignFieldValue>>(request.SignUpInfo);
                foreach (var item in signFieldValueList)
                {
                    var itemSign = activityModel.PSingleFieldList.Find(x => x.ID == item.ID);
                    if (itemSign != null && itemSign.IsMust && string.IsNullOrWhiteSpace(item.Value))
                    {
                        #region 回滚Redis库存
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion
                        result.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                        result.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                        return result;
                    }
                }
            }
            #endregion

            #region 获取用户基本信息
            var userRequest = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            };
            try
            {
                var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userRequest);
                if (userResponse.Code != CodeEnum.Success.GetValue() || userResponse.Data == null)
                {
                    result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                    result.Message = CodeEnum.UserIsNullForLogin.GetDesc();

                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
                else
                {
                    userName = userResponse.Data.UserName;
                    nickName = userResponse.Data.NickName;
                    request.Mobile = userResponse.Data.Mobile;
                }
            }
            catch
            {
                result.Code = CodeEnum.UserIsNullForLogin.GetValue();
                result.Message = CodeEnum.UserIsNullForLogin.GetDesc();

                #region 回滚Redis库存
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 是否需要绑定手机号的判断
            if (activityModel.IsBindMobile && string.IsNullOrEmpty(request.Mobile))
            {
                result.Code = CodeEnum.UserMobileNotExist.GetValue();
                result.Message = CodeEnum.UserMobileNotExist.GetDesc();

                #region 回滚Redis库存
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 获取会员信息
            var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            };
            var hasBonus = 0d;
            var resMCardCode = 0;
            var cardTitle = "";
            try
            {
                var resMCard = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(reqMCard);
                if (resMCard.Code == CodeEnum.Success.GetValue())
                {
                    request.CardNo = resMCard.Data.CardNo;
                    request.CardTypeID = resMCard.Data.CardTypeID.Value;
                    hasBonus = resMCard.Data.Bonus;
                    cardTitle = resMCard.Data.CardTitle;
                }
                resMCardCode = resMCard.Code;
            }
            catch
            {
                result.Code = CodeEnum.UserMobileNotExist.GetValue();
                result.Message = "获取会员卡等级超时";

                #region 回滚Redis库存
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 判断积分是否足够
            if (activityModel.IsNeedFee && (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed))
            {
                if (hasBonus < activityModel.DeductionBonus)
                {
                    result.Code = CodeEnum.BonusNotEnough.GetValue();
                    result.Message = CodeEnum.BonusNotEnough.GetDesc();

                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
            }
            #endregion

            #region 是否有付费会员限制
            if (activityModel.IsIncludeVipCard)
            {
                var vipRequst = new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                };
                try
                {
                    var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(request: vipRequst);
                    if (vipResponse.Code != 1 || vipResponse.Data == null || vipResponse.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                    {
                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = CodeEnum.ActivityCardLevel.GetDesc() + "[付费会员]";

                        #region 回滚Redis库存
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion

                        return result;
                    }
                }
                catch
                {
                    result.Code = CodeEnum.ActivityCardLevel.GetValue();
                    result.Message = CodeEnum.ActivityCardLevel.GetDesc() + "[付费会员超时]";

                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
            }
            #endregion

            #region 是否有会员等级限制
            if (activityModel.IsNeedCardType)
            {
                #region 会员报名限制
                if (resMCardCode != CodeEnum.Success.GetValue())
                {
                    result.Code = CodeEnum.MallCardIsNull.GetValue();
                    result.Message = CodeEnum.MallCardIsNull.GetDesc();

                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
                #endregion
                if (!activityModel.MallCardTypeIDList.Contains(request.CardTypeID))
                {
                    result.Code = CodeEnum.ActivityCardLevel.GetValue();
                    result.Message = CodeEnum.ActivityCardLevel.GetDesc();

                    #region 回滚Redis库存
                    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                    #endregion

                    return result;
                }
            }
            #endregion

            #region 是否需要审核
            if (activityModel.IsAudit)
            {
                if (activityModel.RewardPlanList != null && activityModel.RewardPlanList.Count == 1 && activityModel.RewardPlanList[0].RefID > 0)
                {
                    //报名成功人数【对于当前活动，都是由场次的剩余库存控制,那么能够报名的人数最多和场次名额一致,能被审核的也是一样,该查询可去掉】
                    long signCount = await promotionSignRepo.GetAuditCountByPID(request.MallID, request.PromotionID, sessionEn.ID);
                    if (signCount >= sessionEn.TotalCount)
                    {
                        if (activityModel.SessionType == PromotionSessionType.Multi)
                        {
                            //多场次
                            result.Code = CodeEnum.ActivitySignOut.GetValue();
                            result.Message = "太火爆了,所有场次均已报满";

                            #region 回滚Redis库存
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                        else if (activityModel.SessionType == PromotionSessionType.Single)
                        {
                            //单场次
                            result.Code = CodeEnum.ActivitySignOut.GetValue();
                            result.Message = CodeEnum.ActivitySignOut.GetDesc();

                            #region 回滚Redis库存
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                        else if (activityModel.SessionType == PromotionSessionType.Cycle)
                        {
                            //周期场次
                            result.Code = CodeEnum.ActivitySignOut.GetValue();
                            result.Message = CodeEnum.ActivitySignOut.GetDesc();

                            #region 回滚Redis库存
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                            #endregion

                            return result;
                        }
                    }
                }
            }
            #endregion

            #region 增加报名数据
            var insertEntity = GetData(request, activityModel.SessionType, activityModel.Version, sessionEn.ID);  //实体转换
            insertEntity.PSingleFieldValueList = signFieldValueList;
            insertEntity.UserName = userName;
            insertEntity.Status = Status.Freezed;
            insertEntity.SessionEndTime = sessionEn.SessionEndTime;
            insertEntity.SessionStartTime = sessionEn.SessionStartTime;
            insertEntity.CardTypeId = request.CardTypeID;
            insertEntity.CardTypeName = cardTitle;

            //if (promotionSign != null && !string.IsNullOrEmpty(promotionSign.IdentityID))
            //{
            //    insertEntity.IdentityID = promotionSign.IdentityID;
            //}
            //else
            //{
            insertEntity.IdentityID = Guid.NewGuid().ToString();
            //}
            //添加之前再判断下，
            //var promotionSign2 = await promotionSignRepo.GetAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.SessionID == sessionEn.ID && x.UID == request.UID && x.Status != Status.Deleted);
            //if (promotionSign2 != null && promotionSign2.Status == Status.Normal)
            //{
            //    result.Code = CodeEnum.ActivityIsSign.GetValue();
            //    result.Message = CodeEnum.ActivityIsSign.GetDesc();

            //    #region 回滚Redis库存
            //    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
            //    #endregion

            //    return result;
            //}

            //添加报名（只生成部分报名数据）
            await promotionSignRepo.InsertAsync(insertEntity);
            #endregion

            #region 生成支付单
            submitModel.IsNeedFee = false;
            //支付单是否生成成功
            var payOrderIsPass = true;
            decimal actualPayAmount = 0;
            var payOrderEn = new PayOrderResponse();
            if (activityModel.IsNeedFee && (activityModel.PayType == PromotionPayType.AllMoney || activityModel.PayType == PromotionPayType.Mixed))
            {
                if (activityModel.PayAmount < amount / 100)
                {
                    submitModel.IsNeedPayAmount = false;
                    submitModel.SignResult = true;
                }
                else
                {
                    submitModel.IsNeedFee = true;
                    try
                    {
                        var payOrderRequest = GetPayOrderRequest(orderId: orderId, promotion: activityModel, userId: request.UID, nowTime: nowTime, payUrl: request.CompletePay_Url, mintues: request.Pay_ExpireMintues,bAmount: amount);
                        actualPayAmount = payOrderRequest.Amount;
                        var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                        if (payOrderResponse.Code != (int)CodeEnum.Success)
                        {
                            //如果创建支付单失败 则把活动设置为失败
                            payOrderIsPass = false;
                        }
                        //支付单生成成功,修改信息
                        submitModel.SignResult = true;
                        payOrderEn = payOrderResponse.Data;
                        submitModel.PayUrl = request.Pay_Url.Replace("{mallid}", activityModel.MallID.ToString()).Replace("{oid}", payOrderEn.PayOrderId);

                    }
                    catch
                    {
                        payOrderIsPass = false;
                    }
                }
            }
            #endregion

            #region 支付单创建失败直接返回
            if (!payOrderIsPass)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "支付单创建失败";

                #region 回滚Redis库存
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 减少场次表中的库存
            var promossionSess = await sessionRepo.FindOneAndUpdateAsync(x => x.ID == sessionEn.ID & x.RemainCount > 0, PromotionSessionRepo.Update.Inc(s => s.RemainCount, -1));
            if (promossionSess == null)
            {
                result.Code = CodeEnum.ActivitySignOut.GetValue();
                result.Message = CodeEnum.ActivitySignOut.GetDesc();

                #region 回滚Redis库存
                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                #endregion

                return result;
            }
            #endregion

            #region 增加订单数据
            var orderTuple = GetOrderData(promotion: activityModel, payCenterOrderID: payOrderEn.PayOrderId, orderNo: orderId, userId: request.UID,
                mobile: request.Mobile, sessionId: sessionEn.ID, nowTime: nowTime, minute: request.Pay_ExpireMintues, signID: insertEntity.ID, 
                userName: nickName, sessionEndTime: sessionEn.SessionEndTime, isEmpower:request.IsEmpower,actualPayAmount:actualPayAmount);
            //增加订单数据
            var promotionOrder = orderTuple.Item1;
            if (activityModel.SessionType == PromotionSessionType.Multi)
                promotionOrder.SessionDay = int.Parse(sessionEn.SessionStartTime.ToString("yyyyMMdd"));
            promotionOrder.ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(
                activityModel.SessionType == PromotionSessionType.Cycle ? activityModel.StartTime : sessionEn.SessionStartTime,
                promotionOrder.SessionDay);
            await activityRepo.InsertAsync(entity: promotionOrder);
            //增加订单log
            var promotionOrderLog = orderTuple.Item2;
            await orderLogRepo.InsertAsync(entity: promotionOrderLog);

            submitModel.OrderID = promotionOrder.ID;

            #endregion

            #region 扣减积分
            //如果需要报名且报名方式是全积分或混合支付
            if (activityModel.IsNeedSign && (activityModel.PayType == PromotionPayType.AllBonus || activityModel.PayType == PromotionPayType.Mixed))
            {
                //扣除积分是否通过
                var isDeclareBouns = false;
                var jsonStr = new { BID = activityModel.ID, BName = activityModel.Name };
                var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID,
                    Bonus = -activityModel.DeductionBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                    BonusTime = DateTime.Now,
                    RefID = orderId,
                    Reason = "积分参加活动",
                    Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
                };

                try
                {
                    var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                    //不属于直接扣除成功和已经扣除成功过的Code都算失败
                    if (bonusResponse.Code == CodeEnum.Success.GetValue())
                    {
                        insertEntity.DeductionBonus = activityModel.DeductionBonus;
                        //更改报名记录里面的积分
                        await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID, PromotionSignRepo.Update.Set(nameof(PromotionSign.DeductionBonus), activityModel.DeductionBonus));
                        //更改订单状态
                        var tupleOrder2 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingSuccess, payCenterOrderID: "");
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder2.Item1);
                        submitModel.SignResult = true;
                        isDeclareBouns = true;

                    }
                    else
                    {
                        //增加任务退库存
                        await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.RefundStock, userId: request.UID, tryCount: tryCount, actionTaskMsg: "退库存");
                        //更改订单状态
                        var tupleOrder = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingFaile, payCenterOrderID: "");
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder.Item1);
                        submitModel.SignResult = false;
                        isDeclareBouns = true;
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = bonusResponse.Message;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    //增加任务退库存
                    await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.RefundStock, userId: request.UID, tryCount: tryCount, actionTaskMsg: "退库存");
                    //更改订单状态
                    var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 1, bonusStatus: PromotionBonusStatus.DeductingFaile, payCenterOrderID: "");
                    //增加订单日志
                    await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                    submitModel.SignResult = false;
                    isDeclareBouns = true;
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = ex.Message;
                    return result;
                }
                if (!isDeclareBouns)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "扣除积分出现问题";
                    return result;
                }
            }
            #endregion

            #region 订单状态更新
            //如果活动紧紧积分支付则更改订单状态为已支付            
            if (activityModel.PayType == PromotionPayType.AllBonus)
            {
                await activityRepo.ModifyOrderStatus(id: promotionOrder.ID);
                //订单日志
                promotionOrderLog.OrderStatusOld = promotionOrder.OrderStatus;
                promotionOrderLog.OrderStatusNew = PromotionOrderStatus.Payed;
                promotionOrderLog.OperateDesc = string.Format("积分扣减成功订单状态变更为已支付");
                promotionOrderLog.ID = "";
                await orderLogRepo.InsertAsync(promotionOrderLog);
            }
            #endregion

            #region 如果是与金钱无关的支付则直接发券
            if (activityModel.PayType != PromotionPayType.AllMoney && activityModel.PayType != PromotionPayType.Mixed)
            {
                if (activityModel.IsAudit)
                {
                    #region 需要审核
                    submitModel.SignResult = true;

                    //直接更改活动状态
                    insertEntity.AuditStatus = AuditStatus.NotAudit;
                    //insertEntity.Status = Status.Normal;
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID,
                        PromotionSignRepo.Update.Set(nameof(PromotionSign.AuditStatus), AuditStatus.NotAudit).Set(nameof(PromotionSign.IsInValidate), false));

                    //订单状态也更改为待审核
                    await activityRepo.FindOneAndUpdateAsync(x => x.ID == promotionOrder.ID,
                        PromotionOrderRepo.Update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.UnAudited));

                    //待审核之后再发券、改报名状态
                    result.Data = submitModel;
                    #endregion
                }
                else
                {
                    #region 不需要审核 直接发券

                    //把报名记录里面的是否无效数据改为false
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID,
                        PromotionSignRepo.Update.Set(nameof(PromotionSign.IsInValidate), false));

                    var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                    coupReq.IsAllSuccess = true;
                    coupReq.MallID = request.MallID;
                    coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                    coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                    coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                    coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    var couponUserRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                    {
                        BussinessID = promotionOrder.OrderNo,
                        NickName = nickName,
                        UserName = userName,
                        CardNo = request.CardNo,
                        Mobile = request.Mobile,
                        PICMID = activityModel.RewardPlanList[0].RefID,
                        TraceID = promotionOrder.OrderNo,
                        UserID = request.UID,
                        EnableTimeC = sessionEn.EnterStartTime,
                        OverdueTimeC = sessionEn.SessionEndTime > DateTime.Now.AddYears(3) ? DateTime.Now.AddYears(3).AddSeconds(-1) : sessionEn.SessionEndTime,
                        EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime),
                        
                    };
                    if(GetNameChart(promotionOrder.RealName)!="")
                    {
                        couponUserRequest.RemarkNodeList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode>
                                {
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue =GetNameChart(promotionOrder.RealName)
                                    },
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue =GetCardChart(promotionOrder.IDCard)
                                    }
                            };
                    }
                    coupReq.UserList.Add(couponUserRequest);

                    try
                    {
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                               sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            submitModel.SignResult = true;
                            //发券失败 原则上不会出现
                            await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券");
                            //更改订单状态
                            var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                            result.Data = submitModel;
                            return result;
                        }
                        var resModel = sendResult.Data.FirstOrDefault();
                        if (resModel.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            submitModel.SignResult = true;
                            //已经领取过 发券失败
                            await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券");
                            //更改订单状态
                            var tupleOrder11 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                            result.Data = submitModel;
                            return result;
                        }

                        if (resModel.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            submitModel.SignResult = true;
                            #region 发券成功 并把订单状态更改为交易成功
                            //更改订单状态
                            var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 6, couponStatus: PromotionCouponStatus.SendSuccess,
                                                                 orderStatus: PromotionOrderStatus.AuditSuccess);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder1.Item1);

                            //报名成功 修改报名状态以及券ID
                            await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == insertEntity.ID,
                            PromotionSignRepo.Update.Set(nameof(PromotionSign.CouponID), resModel.CVIID).Set(nameof(PromotionSign.Status), Status.Normal));
                            result.Data = submitModel;
                            #endregion

                            #region 报名成功后推送消息通知（前提是不需要审核）
                            if (!activityModel.IsAudit)
                            {
                                #region 推送消息通知
                               /* try
                                {
                                    var mallListResponse = await mallService.GetListByMidList(new List<long> { activityModel.MallID });
                                    var mallName = mallListResponse.Data?.MallList?.FirstOrDefault()?.Address;

                                    //消息推送参数
                                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                                    //parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                                    parameters.Add("activityTime", sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                    parameters.Add("activityId", request.PromotionID.ToString());
                                    parameters.Add("activityName", activityModel.Name);
                                    parameters.Add("activityAddress", mallName);

                                    //TemplateMessage templateMessage = new TemplateMessage()
                                    //{
                                    //    BusinessId = request.PromotionID.ToString(),
                                    //    BusinessModuleId = "activity",
                                    //    BusinessNodeId = "activitysignsuccess",
                                    //    MallId = (int)request.MallID,
                                    //    Parameters = parameters,
                                    //    UserId = request.UID
                                    //};
                                    ////推送消息
                                    //TemplateMessageService.Instance.SendAsync(templateMessage);

                                    //推送消息
                                    var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                                    {
                                        Event = "activitysignsuccess",
                                        Module = "activity",
                                        MallId = (int)request.MallID,
                                        Parameters = parameters,
                                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = request.UID },
                                    };
                                    var sendMsgResult = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);


                                }
                                catch (Exception ex) { }*/
                                #endregion
                            }
                            #endregion

                            return result;

                        }
                    }
                    catch
                    {
                        #region 发券报错 流程结束 更改订单状态 并添加到任务待重新发券
                        //增加任务重新发券
                        await ModifyBonusFail(promotion: activityModel, order: promotionOrder, orderNo: promotionOrder.OrderNo, signId: insertEntity.ID, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: request.UID, tryCount: tryCount, actionTaskMsg: "发券");
                        //更改订单状态
                        var tupleOrder1 = await activityRepo.ModifyOrderStatus(id: promotionOrder.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                        result.Data = submitModel;
                        return result;
                        #endregion
                    }

                    #endregion
                }
            }
            else
            {
                result.Data = submitModel;
            }
            #endregion
            return result;

        }
        #endregion

        #region 获取活动日历报名信息

        #region 初始化有效日期背景数据
        private List<ActivityCalendarModel> InitEffectiveDate(DateTime startTime,DateTime endTime)
        {
            var dateList = new List<ActivityCalendarModel>();

            for(;startTime<=endTime; startTime.AddDays(1))
            {
                dateList.Add(new ActivityCalendarModel()
                {
                    TimeLong=Mc.Util.TimeHelper.GetAppointDaysNumber(startTime),
                    IsShowBG =false,
                    ShowDate=startTime
                });
                startTime = startTime.AddDays(1);
            }
            return dateList;
        }
        #endregion

        #region 返回活动日历报名信息
        /// <summary>
        /// 返回活动日历报名信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public Task<ActivityCalendarResponseModel> GetActivityCalendarSignList(ActivityCalendarRequest param, long userId)
        {
            return GetActivityCalendarSignList(param, userId, allowedUserIdentities: null, showLookBack: false);
        }

        public async Task<ActivityCalendarResponseModel> GetXgzdActivityCalendarSignList(ActivityCalendarRequest param, long userId)
        {
            var auth = await Proxy.ZhongHuanIdentityClient.GetStatusAsync(param.MallID, userId);
            if (auth.Code != CodeEnum.Success.GetValue() || auth.Data == null)
            {
                return new ActivityCalendarResponseModel { Code = CodeEnum.Error.GetValue(), Message = auth.Message };
            }

            var root = await ptRepo.GetParentCategory(id: 0, mallID: param.MallID, type: PromotionUsedForType.Activity);
            var allowedUserIdentities = PromotionService.GetXgzdUserIdentities(auth.Data);
            return await GetActivityCalendarSignList(param, userId, allowedUserIdentities, root?.IsLookBackShow == true);
        }

        private async Task<ActivityCalendarResponseModel> GetActivityCalendarSignList(ActivityCalendarRequest param,
            long userId, IReadOnlySet<string>? allowedUserIdentities, bool showLookBack)
        {
            var result = new ActivityCalendarResponseModel();
            var useXgzdVisibility = allowedUserIdentities != null;
            var activityCacheList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            if (param.IsSearchSessionQuantity)
            {
                 activityCacheList = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.Promotion>>.Instance().GetCache($"{param.MallID}_1_{param.SubCategoryID}_{param.CategoryID}_isNotShowInList_{param.StartTime.ToString("yyyy-MM-dd")}_{param.EndTime.ToString("yyyy-MM-dd")}_actList", async () =>
                {
                    return await promotionRepo.GetActivityListByCondition(mallId: param.MallID, promotionUsedForType: PromotionUsedForType.Activity,
                                                                                  categoryID: param.CategoryID, subCategoryID: param.SubCategoryID,
                                                                                  isNotShowInList: false, startTime: param.StartTime, endTime: param.EndTime);
                }, seconds: 120);
            }
            #region 第一步获取时间段内有效且列表中的活动
            var effectivePrmotionList = await promotionRepo.GetActivityListByCondition(mallId: param.MallID, promotionUsedForType: PromotionUsedForType.Activity,
                                                                              categoryID: param.CategoryID, subCategoryID: param.SubCategoryID,
                                                                              isNotShowInList: false, startTime: param.StartTime, endTime: param.EndTime,
                                                                              useWholeCalendarDays: useXgzdVisibility);
            #endregion

            if(effectivePrmotionList==null || effectivePrmotionList.Count<1)
            {
                if (useXgzdVisibility)
                {
                    result.Data = BuildXgzdCalendarDays(Array.Empty<Promotion>(), param.StartTime, param.EndTime,
                        DateTime.Now, showLookBack, allowedUserIdentities!);
                    return result;
                }

                result.Code = 2;
                result.Message = "未找到有效的活动数据";
                return result;
            }

            #region 获取可报名数据

            #region 获取时间段数据
            List<ActivityCalendarModel> effectiveList;
            if (useXgzdVisibility)
            {
                var visibilityCandidates = effectivePrmotionList.AsEnumerable();
                if (param.CategoryID.GetValueOrDefault() < 1 || param.SubCategoryID.GetValueOrDefault() < 1)
                {
                    var (categoryIds, subCategoryIds) = await PromotionService.GetVisibleCategoryIdsAsync(
                        ptRepo, param.MallID, PromotionUsedForType.Activity);
                    if (param.CategoryID.GetValueOrDefault() < 1)
                    {
                        var visibleCategoryIds = categoryIds.ToHashSet();
                        visibilityCandidates = visibilityCandidates.Where(activity =>
                            activity.CategoryID.HasValue && visibleCategoryIds.Contains(activity.CategoryID.Value));
                    }
                    if (param.SubCategoryID.GetValueOrDefault() < 1)
                    {
                        var visibleSubCategoryIds = subCategoryIds.ToHashSet();
                        visibilityCandidates = visibilityCandidates.Where(activity =>
                            activity.SubCategoryID.HasValue && visibleSubCategoryIds.Contains(activity.SubCategoryID.Value));
                    }
                }
                effectiveList = BuildXgzdCalendarDays(visibilityCandidates, param.StartTime, param.EndTime,
                    DateTime.Now, showLookBack, allowedUserIdentities!);
            }
            else
            {
                effectiveList = GetEffectiveList(plist: effectivePrmotionList, startTime: param.StartTime, endTime: param.EndTime);
            }
            #endregion

            #region 获取场次数据
            var effectiveSessionList = new List<PromotionSession>();
            if (param.IsShowSession)
            {
                var normalPromotionList = effectivePrmotionList.FindAll(x => x.EndTime > DateTime.Now);
                if (normalPromotionList != null && normalPromotionList.Count > 0)
                {
                    var promotionIdList = normalPromotionList.Select(o => o.ID).ToList();
                    effectiveSessionList = await sessionRepo.GetAllSessionList(mallId: param.MallID, promotionIdList: promotionIdList);
                }
            }
            #endregion

            #region 单场次与多场次
            var getSingleMulitPromotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            if(param.IsSearchSessionQuantity)
                getSingleMulitPromotionList=activityCacheList.FindAll(x => x.SessionType == PromotionSessionType.Multi || x.SessionType == PromotionSessionType.Single);
            else
                getSingleMulitPromotionList=effectivePrmotionList.FindAll(x => x.SessionType == PromotionSessionType.Multi || x.SessionType == PromotionSessionType.Single);
            if (getSingleMulitPromotionList!=null && getSingleMulitPromotionList.Count>0)
            {
                var pidList = getSingleMulitPromotionList.Select(o => o.ID).ToList();
                var signList = await promotionSignRepo.GetEffectiveListInMall(mallId: param.MallID, pidList: pidList, uid: userId);
                if(signList!=null && signList.Count>0)
                {
                    effectiveList = GetEffectiveListBySignList(signList: signList, effectiveList: effectiveList,sessionList: effectiveSessionList,showQuantity:param.IsSearchSessionQuantity,effectActList: getSingleMulitPromotionList);
                }
                else
                {
                    signList = new List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>();
                    effectiveList = GetEffectiveListBySignList(signList: signList, effectiveList: effectiveList, sessionList: effectiveSessionList, showQuantity: param.IsSearchSessionQuantity, effectActList: getSingleMulitPromotionList);
                }
            }
            #endregion

            #region 周期性
            var getCyclePromotionList = new List<Mc.Mall.ClientApp.ActivityEntity.Promotion>();
            if (param.IsSearchSessionQuantity)
                getCyclePromotionList = activityCacheList.FindAll(x => x.SessionType == PromotionSessionType.Cycle);
            else
                getCyclePromotionList = effectivePrmotionList.FindAll(x => x.SessionType == PromotionSessionType.Cycle);
            if (getCyclePromotionList!=null && getCyclePromotionList.Count>0)
            {
                // 周期行活动报名时间即为场次时间
                var pidList = getCyclePromotionList.Select(o => o.ID).ToList();
                var signList = await promotionSignRepo.GetEffectiveListInMall(mallId: param.MallID, pidList: pidList, uid: userId);
                
                if(signList!=null && signList.Count>0)
                {
                    var effectiveSignList = new List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>();
                    var groupSignList = signList.OrderBy(x => x.SignTime).GroupBy(x => x.PromotionID);
                    foreach (var item in groupSignList)
                    {
                        effectiveSignList.Add(item.FirstOrDefault());
                    }
                    if(effectiveSignList.Count>0)
                    {
                        effectiveList = GetEffectiveListBySignList(signList: effectiveSignList, effectiveList: effectiveList, isCycleData: true,sessionList: effectiveSessionList, showQuantity: param.IsSearchSessionQuantity, effectActList: getCyclePromotionList);
                    }
                }
                else
                {
                    var effectiveSignList = new List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>();
                    effectiveList = GetEffectiveListBySignList(signList: effectiveSignList, effectiveList: effectiveList, isCycleData: true, sessionList: effectiveSessionList, showQuantity: param.IsSearchSessionQuantity, effectActList: getCyclePromotionList);
                }

                #region 是否有场次

                #endregion

            }
            #endregion

            #endregion

            result.Data = effectiveList.OrderBy(x=>x.TimeLong).ToList();

            return result;
        }
        #endregion

        private static List<ActivityCalendarModel> BuildXgzdCalendarDays(IEnumerable<Promotion> activities,
            DateTime startTime, DateTime endTime, DateTime now, bool showLookBack, IReadOnlySet<string> allowedUserIdentities)
        {
            var visibleActivities = activities
                .Where(activity => (activity.EndTime > now || (showLookBack && activity.EndTime < now))
                    && (!activity.ShowStartTime.HasValue
                        || (activity.ShowStartTime <= now && activity.ShowEndTime >= now)))
                .Where(activity =>
                {
                    // 未配置用户身份的活动公开展示，配置时具备任一对应身份即可见
                    var identities = activity.UserIdentityList;
                    return identities == null || !identities.Any() || identities.Any(allowedUserIdentities.Contains);
                })
                .ToList();

            var startDate = startTime.Date;
            var dayCount = (endTime.Date - startDate).Days + 1;
            var days = new List<ActivityCalendarModel>(dayCount);
            for (var offset = 0; offset < dayCount; offset++)
            {
                var day = startDate.AddDays(offset);
                days.Add(new ActivityCalendarModel
                {
                    TimeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(day),
                    ShowDate = day,
                    IsShowBG = visibleActivities.Any(activity => activity.StartTime.Date <= day && activity.EndTime > day)
                });
            }
            return days;
        }

        #region 获取需要展示背景的时间数据
        /// <summary>
        /// 获取需要展示背景的时间数据
        /// </summary>
        /// <param name="plist">活动列表</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        private List<ActivityCalendarModel> GetEffectiveList(List<Mc.Mall.ClientApp.ActivityEntity.Promotion> plist,DateTime startTime,DateTime endTime)
        {
            var effectiveList = InitEffectiveDate(startTime: startTime, endTime: endTime);
            foreach (var item in plist)
            {
                for (; item.StartTime <= item.EndTime; item.StartTime.AddDays(1))
                {
                    var timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.StartTime);
                    var findEn = effectiveList.Find(x => x.TimeLong == timeLong && x.IsShowBG == false);
                    if (findEn != null)
                    {
                        effectiveList.Remove(findEn);
                        findEn.IsShowBG = true;
                        effectiveList.Add(findEn);
                    }
                    item.StartTime = item.StartTime.AddDays(1);
                }
            }
            return effectiveList;
        }
        #endregion

        #region 获取已报名时间列表
        /// <summary>
        /// 获取已报名时间列表
        /// </summary>
        /// <param name="signList">报名记录</param>
        /// <param name="effectiveList">有效时间数据</param>
        /// <param name="isCycleData">是否周期性数据</param>
        /// <returns></returns>
        private List<ActivityCalendarModel> GetEffectiveListBySignList(List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign> signList, 
                List<ActivityCalendarModel> effectiveList, bool isCycleData = false,
                List<PromotionSession> sessionList = null,bool showQuantity=false,List<Mc.Mall.ClientApp.ActivityEntity.Promotion> effectActList = null)
        {
            if (signList != null && signList.Count > 0)
            {
                foreach (var item in signList)
                {
                    if (!isCycleData)
                    {
                        // 获取时间天数
                        var timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.SessionStartTime);
                        var findEn = effectiveList.Find(x => x.TimeLong == timeLong && x.IsSignIn == false);
                        if (findEn != null)
                        {
                            effectiveList.Remove(findEn);
                            findEn.IsSignIn = true;
                            effectiveList.Add(findEn);
                        }
                    }
                    else
                    {
                        #region 周期性场次特殊判断 需判断场次是否已经开始，如果已经开始则使用报名时间，若没有开始则使用场次开始时间
                        var timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.SessionStartTime);
                        if (item.SessionStartTime < DateTime.Now)
                        {
                            timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.SignTime);
                        }
                        var findEn = effectiveList.Find(x => x.TimeLong == timeLong && x.IsSignIn == false);
                        if (findEn != null)
                        {
                            effectiveList.Remove(findEn);
                            findEn.IsSignIn = true;
                            effectiveList.Add(findEn);
                        }

                        #endregion
                    }
                }
            }
            #region 当前日期是否有剩余场次
            if (sessionList != null && sessionList.Count > 0)
            {
                foreach (var item in sessionList)
                {
                    #region 单场次与多场次
                    if (!isCycleData)
                    {
                        // 获取时间天数
                        var timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.SessionStartTime);
                        var findEn = effectiveList.Find(x => x.TimeLong == timeLong && x.IsHasSession == false);
                        if(findEn!=null)
                        {                          
                            // 能在报名记录中查询到说明 已经报名了  那么展示是否有场次么
                            if (signList != null && signList.Count > 0)
                            {
                                var signEn = signList.Find(x => x.SessionID == item.ID && x.Status != Status.Deleted);
                                if (signEn != null)
                                    continue;
                            }
                            if (item.SessionEndTime > DateTime.Now && item.RemainCount > 0)
                            {
                                effectiveList.Remove(findEn);
                                findEn.IsHasSession = true;
                                effectiveList.Add(findEn);
                            }
                        }
                        if (showQuantity && effectActList != null)
                        {
                            /*var findExistsEn = effectiveList.Find(x => x.TimeLong == timeLong);
                            if (findExistsEn != null && item.SessionStartTime >= DateTime.Now.Date)
                            {
                                effectiveList.Remove(findExistsEn);
                                findExistsEn.SessionQuantity = findExistsEn.SessionQuantity + 1;
                                effectiveList.Add(findExistsEn);
                            }*/

                        }
                       

                    }
                    #endregion
                    #region 周期性
                    else
                    {
                        var timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.SessionStartTime);
                        if(item.SessionEndTime > DateTime.Now)
                        {
                            if (signList != null && signList.Count > 0)
                            {
                                // 周期性活动，报名之后 就不能再次报名 可以当作是没有场次 若不需要 则可以直接去掉 到 continue
                                var signEn = signList.Find(x => x.SessionID == item.ID && x.Status != Status.Deleted);
                                if (signEn != null)
                                    continue;
                            }
                            var day = (item.SessionEndDate - DateTime.Now.Date).Days;
                            for(var i = 0;i<day;i++)
                            {
                                if (item.SessionStartTime <= DateTime.Now.AddDays(i))
                                {
                                    timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(DateTime.Now.AddDays(i));
                                    var findEn = effectiveList.Find(x => x.TimeLong == timeLong && x.IsHasSession == false);
                                    if (findEn != null)
                                    {
                                        effectiveList.Remove(findEn);
                                        findEn.IsHasSession = true;
                                        effectiveList.Add(findEn);
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }
            }
            #endregion

            if(showQuantity && effectActList != null && effectActList.Count>0)
            {
                try
                {
                    var effectActivityList = new List<ActivityCalendarModel>();
                    foreach (var item in effectiveList)
                    {
                        if (item.ShowDate >= DateTime.Now.Date)
                        {
                            // ①列表中展示有时间，②列表中展示没时间
                            var findExistsEnList = effectActList.FindAll(x => x.StartTime <= item.ShowDate && x.EndTime > item.ShowDate && (!x.ShowStartTime.HasValue || (x.ShowStartTime.HasValue && x.ShowStartTime.Value <= item.ShowDate && x.ShowEndTime > item.ShowDate)));
                            if (findExistsEnList != null && findExistsEnList.Count > 0)
                            {
                                item.SessionQuantity += findExistsEnList.Count;
                                effectActivityList.Add(item);
                            }
                            else
                            {
                                effectActivityList.Add(item);
                            }
                        }
                        else
                        {
                            effectActivityList.Add(item);
                        }
                    }
                    return effectActivityList;
                }
                catch
                {
                    return effectiveList;
                }
            }
            return effectiveList;
        }
        #endregion

        #endregion

        #region 取消活动报名Or取消订单
        /// <summary>
        /// 取消活动报名Or取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CancelActivitySignResponse> CancelOrder(CancelActivitySignRequest request,long userID)
        {
            var result = new CancelActivitySignResponse();
            #region 参数判断
            if (request==null || request.OrderID<1 || request.CancelType<1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询状态看是否可以被取消

            #region 查询订单信息

            var signEntity = await activityRepo.GetAsync(id: request.OrderID);
            if(signEntity==null)
            {
                result.Code = CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = CodeEnum.ActivityOrderNotExist.GetDesc();
                return result;
            }
            if(signEntity.UserID != userID)
            {
                result.Code = CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = "仅能取消自己的订单";
                return result;
            }

            #endregion

            #region 查询活动信息
            var activityEn = await promotionRepo.GetPromotionByID(id: request.ActivityID, mallId: signEntity.MallID);
            if(activityEn == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            #endregion

            #region 判断订单状态 是否可以被取消

            /// 那些情况下 订单是可以被取消的
            switch (request.CancelType)
            {
                case 1:
                    #region 未支付 取消
                    // 未支付取消
                    if (signEntity.PayStatus != PromotionPayState.Watting)
                    {
                        result.Code = 0;
                        result.Message = "非待支付订单,不能被取消";
                    }
                    else
                    {
                        // 防止未支付订单取消后，过期任务再次退还 所以先把订单的执行状态更改为 执行中
                        var isModifySuccess = await activityRepo.OrderRunStatusChange(id: request.OrderID, orderStatus: PromotionPayState.Watting);
                        if(!isModifySuccess)
                        {
                            result.Code = 0;
                            result.Message = "订单正在处理中,不能被取消";
                        }
                        else
                        {
                            var refundOrderNo = IdBuilder.CreateRefundOrderId(signEntity.UserID);
                            await RefundLog(promotion: activityEn, order: signEntity, refundOrderNo: refundOrderNo, cancelType: 1);
                            await InsertOrderLog(order: signEntity);
                            await InsertTask(promotion: activityEn, order: signEntity, refundOrderNo: refundOrderNo, tryCount: 3,cancelType:1);

                            #region 回滚优惠核心
                            if(activityEn.IsJoinDiscount.HasValue && activityEn.IsJoinDiscount.Value==true && 
                               !string.IsNullOrEmpty(activityEn.CommpageID) && !string.IsNullOrEmpty(signEntity.RightsID) &&
                               !string.IsNullOrEmpty(signEntity.SerialNo))
                            {
                                await ReceiveRollBack(promotion: activityEn, userID: signEntity.UserID, commPageRightID: signEntity.RightsID, commPageGuid: signEntity.SerialNo);
                            }
                            #endregion
                            await ResetDiscount(promotion: activityEn, order: signEntity);
                            result.Data = new CancelActivitySignModel() { CancelResult = true };
                        }
                    }
                    #endregion
                    break;
                case 2:
                    #region 已支付 待审核取消
                    // 已支付未审核取消  此时有
                    if (!((signEntity.OrderStatus == PromotionOrderStatus.Payed || signEntity.OrderStatus == PromotionOrderStatus.SubmitSuccess) && signEntity.SignStatus == PromotionSignStatus.UnAudited))
                    {
                        result.Code = 0;
                        result.Message = "您的活动报名申请商场已审核通过，无法取消";
                    }
                    else
                    {
                        // 订单审核取消，防止订单自动审核 再次执行,把订单执行状态更改为执行中
                        var orderRunStatusResult = await activityRepo.OrderRunStatusChange(id: request.OrderID);
                        if (!orderRunStatusResult)
                        {
                            result.Code = 0;
                            result.Message = "您的活动报名申请商场已审核通过，无法取消";
                        }
                        else
                        {
                            // 报名审核状态更改为 审核不通过
                            var isAuditSuccess = await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == signEntity.SignID && x.AuditStatus == AuditStatus.NotAudit,
                                              PromotionSignRepo.Update.Set(x => x.AuditStatus, AuditStatus.Cancelled)
                                                                      .Set(x => x.AuditTime, DateTime.Now)
                                                                      .Set(x => x.AuditOperator, "手动取消订单")
                                                                      .Set(x => x.IsAutoCheck, false));
                            if (isAuditSuccess!=null)
                            {
                                var refundOrderNo = IdBuilder.CreateRefundOrderId(signEntity.UserID);
                                #region 增加退的任务以及增加退单日志
                                await InsertTask(promotion: activityEn, order: signEntity, refundOrderNo: refundOrderNo, tryCount: 3, cancelType: 2);
                                await RefundLog(promotion: activityEn, order: signEntity, refundOrderNo: refundOrderNo, cancelType: 2);
                                #endregion
                                result.Data = new CancelActivitySignModel() { CancelResult = true };

                                await ResetDiscount(promotion: activityEn, order: signEntity);
                            }
                        }
                    }
                    #endregion
                    break;
                default:
                    // 参数错误，传入类型错误
                    result.Code = 0;
                    result.Message = "取消类型错误";
                    break;
            }
            #endregion

            #endregion
            return result;
        }
        #endregion

        #region 订单日志、退单任务、日志
        
        #region 增加订单日志
        /// <summary>
        /// 手动取消
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task InsertOrderLog(PromotionOrder order)
        {
            PromotionOrderLog orderLog = new PromotionOrderLog();
            orderLog.BonusStatusNew = order.BonusStatus;
            orderLog.BonusStatusOld = order.BonusStatus;
            orderLog.OperateDesc = "手动取消订单";
            orderLog.OrderNo = order.OrderNo;
            orderLog.OrderStatusNew = order.OrderStatus;
            orderLog.OrderStatusOld = order.OrderStatus;
            orderLog.PayCenterOrderID = order.PayCenterOrderID;
            orderLog.PayStateNew = order.PayStatus;
            orderLog.PayStateOld = order.PayStatus;
            orderLog.PromotionID = order.PromotionID;
            orderLog.PromotionName = order.PromotionName;
            orderLog.SessionID = order.SessionID;
            orderLog.UserID = order.UserID;
            await orderLogRepo.InsertAsync(orderLog);
        }
        #endregion

        #region 增加退单日志
        /// <summary>
        /// 增加取消订单日志
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="cancelType">退单类型【1、未支付退单；2、未审核退单】</param>
        /// <returns></returns>
        private async Task RefundLog(Promotion promotion, PromotionOrder order, string refundOrderNo,int cancelType)
        {
            //超时退 增加订单日志

            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderNo = order.OrderNo;
            refundOrder.RefundOrderNo = refundOrderNo;
            refundOrder.PromotionID = promotion.ID;
            refundOrder.PromotionName = promotion.Name;
            refundOrder.SessionID = order.SessionID;
            refundOrder.UserID = order.UserID;
            refundOrder.UserName = order.UserName;
            refundOrder.SignTime = order.SignTime;
            refundOrder.Mobile = order.Mobile;
            refundOrder.Bonus = order.Bonus;
            refundOrder.Amount = order.ActualPayAmount > 0 ? order.ActualPayAmount : order.Amount;
            refundOrder.PayType = order.PayType;
            refundOrder.Updator = "取消订单";
            refundOrder.Reason = "手动取消订单";
            refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
            if (cancelType == 1)
            {
                refundOrder.IsRefundStock = true;
                // 未支付退单  指 金额未支付  那么只有在 需要推积分的情况下才会
                if (order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.BonusStatus = PromotionBonusStatus.None;
                    refundOrder.IsRefundStock = false;
                }
            }else if(cancelType ==2)
            {
                if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)   
                {
                    refundOrder.BonusStatus = PromotionBonusStatus.None;
                }
                if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.RefundStatus = PromotionPayState.Refunding;
                }

                refundOrder.IsRefundStock = order.PayType == PromotionPayType.Free ? true : false;
            }

            await refundOrderRepo.InsertAsync(refundOrder);

            PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
            refundOrderLog.RefundOrderID = refundOrder.ID;
            refundOrderLog.MallID = promotion.MallID;
            refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
            refundOrderLog.PromotionID = promotion.ID;
            refundOrderLog.PromotionName = promotion.Name;
            refundOrderLog.SessionID = order.SessionID;
            refundOrderLog.UserID = order.UserID;
            refundOrderLog.OperateDesc = "手动取消订单";
            refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.BonusStatusNew = PromotionBonusStatus.None;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.RefundStatusNew = PromotionPayState.Refunding;
            }
            await refundOrderLogRepo.InsertAsync(refundOrderLog);
        }

        #endregion

        #region 插入任务
        /// <summary>
        /// 插入任务
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="signID">报名ID</param>
        /// <param name="tryCount">重试次数</param>
        /// <param name="cancelType">取消类型【1、未支付取消；2、待审核取消】</param>
        /// <returns></returns>
        private async Task InsertTask(Mall.Entity.Promotion promotion, PromotionOrder order, string refundOrderNo, int tryCount = 3,int cancelType=1)
        {
            Mall.Entity.PromotionTask proTask = new Mall.Entity.PromotionTask();
            proTask.TaskNo = refundOrderNo;
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotion.ID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = order.SignID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.RetryOverCount = tryCount;
            proTask.ActionType = ActionType.None;

            proTask.Status = PromotionTaskStatus.Queue;
            if (cancelType == 1)
            {
                if(order.PayType == PromotionPayType.Mixed)
                {
                    proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退积分+退库存";
                }
                else
                {
                    proTask.ActionType = ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退库存";
                }
            }
            else if (cancelType == 2)
            {
                proTask.Desc = "手动取消";
                if (order.PayType == PromotionPayType.AllBonus)
                {
                    proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退积分+退库存";
                }
                else if (order.PayType == PromotionPayType.AllMoney)
                {
                    if (order.BenefitAmout > 0 && order.ActualPayAmount == 0)
                    {
                        proTask.ActionType = ActionType.RefundStock;
                        proTask.ActionTypeDesc = "退库存";
                    }
                    else
                    {
                        proTask.ActionType = ActionType.RefundAmount | ActionType.RefundStock;
                        proTask.ActionTypeDesc = "退钱+退库存";
                    }
                }
                else if (order.PayType == PromotionPayType.Mixed)
                {
                    if (order.BenefitAmout > 0 && order.ActualPayAmount == 0)
                    {
                        proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                        proTask.ActionTypeDesc = "退积分+退库存";
                    }
                    else
                    {
                        proTask.ActionType = ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                        proTask.ActionTypeDesc = "退钱+退积分+退库存";
                    }
                }
                else
                {
                    proTask.ActionType = ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退库存";
                }
            }
            await taskRepo.InsertAsync(proTask);
        }
        #endregion

        #endregion

        #region  V3

        #region 得到总订单与订单日志
        /// <summary>
        /// 得到总订单与订单日志记录
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="payCenterOrderID">支付单ID</param>
        /// <param name="orderNo">单号</param>
        /// <param name="userId">用户ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="sessionList">报名场次集合</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="minute">多少分钟超时</param>
        /// <param name="userName">用户名称</param>
        /// <param name="count">次数</param>
        /// <param name="isEmpower">是否授权</param>
        /// <returns></returns>
        private Tuple<PromotionOrder, PromotionOrderLog> GetOrderDataV3(Promotion promotion, string payCenterOrderID, string orderNo, long userId, string mobile,
            List<SignSession> sessionList, DateTime nowTime, int minute, string userName, int count, List<long> signIDList, string commPageRightID = "",
            string commPageGuid = "", bool isEmpower = false,string authApplyID="",List<ActivityRealName> realNameList=null,decimal actualPayAmount = 0)
        {
            var orderEn = new PromotionOrder()
            {
                PayCenterOrderID = payCenterOrderID,
                IsRefundStock = promotion.IsRefundStock,
                Amount = Convert.ToDecimal(promotion.PayAmount * count),
                ActualPayAmount = actualPayAmount,
                Bonus = promotion.DeductionBonus * count,
                //SignID = signID,
                BonusStatus = PromotionBonusStatus.None,
                CouponStatus = PromotionCouponStatus.None,
                PayType = promotion.PayType,
                UserName = userName,
                //PayTime = DateTime.Now,
                CreateTime = nowTime,
                MallID = promotion.MallID,
                Mobile = mobile,
                OrderNo = orderNo,
                OrderStatus = PromotionOrderStatus.Unpay,//订单状态时为待支付
                PayStatus = (promotion.PayType == PromotionPayType.AllMoney || promotion.PayType == PromotionPayType.Mixed) ? PromotionPayState.Watting : PromotionPayState.None,
                PromotionID = promotion.ID,
                PromotionName = promotion.Name,
                //SessionID = sessionId,
                SignStatus = promotion.IsAudit == true ? PromotionSignStatus.UnAudited : PromotionSignStatus.None,
                UpdateTime = DateTime.Now,
                ExpireTime = nowTime.AddMinutes(minute).AddSeconds(10),
                UserID = userId,
                //ParentOrderNo=orderNo,
                SignSessions = sessionList,
                SignIDList = signIDList,
                IsShow = 1, // 展示，2代表不展示
                IsParentOrder = 1,  // 1 代表是父类订单
                SerialNo = commPageGuid,
                RightsID = commPageRightID,
                RefundStatus = PromotionRefundStatus.NotRefund,
                IsRefundRejection = false,
                RefundReason = "",
                Version = promotion.Version<2?1:2,
                IsSupportRefund = promotion.IsSupportRefund,
                IsNeedFee = promotion.IsNeedFee,
                IsAudit = promotion.IsAudit,
                NoPassTime = promotion.NoPassTime,
                //IsAutoPassAudit=(promotion.IsNeedSign && promotion.IsNeedFee && promotion.IsSupportRefund && promotion.IsRefundAudit && promotion.IsAutomaticAudit)?true:false
                IsAutoPassAudit = (promotion.IsNeedSign && promotion.IsSupportRefund && promotion.IsRefundAudit && promotion.RefundDateType == 1 && promotion.IsAutomaticAudit) ? true : false,
                IsEmpower = isEmpower,
                AuthApplyID = authApplyID,
				RealNameList = realNameList,
                IsMerchantCreation = promotion.IsMerchantCreation,
                ShopID = promotion.ShopID,
                ShopName = promotion.ShopName,
                MallName = promotion.MallName
            };

            if (!promotion.IsNeedFee)
            {
                orderEn.OrderStatus = PromotionOrderStatus.Payed;
            }

            var orderLogEn = new PromotionOrderLog()
            {
                PayCenterOrderID = payCenterOrderID,
                OrderNo = orderEn.OrderNo,
                PromotionID = promotion.ID,
                PromotionName = promotion.Name,
                //SessionID = sessionId,
                UserID = userId,
                OrderStatusOld = PromotionOrderStatus.Unpay,
                CreateTime = DateTime.Now,
                OperateDesc = "创建订单，订单状态为待支付",
            };
            if (!promotion.IsNeedFee)
            {
                orderLogEn.OperateDesc = "创建订单,订单已生成";
            }
            return new Tuple<PromotionOrder, PromotionOrderLog>(orderEn, orderLogEn);
        }
        #endregion

        #region 增加任务数据
        private async Task ModifyBonusFailV3(Promotion promotion, PromotionOrder order, string orderNo, ActionType actionType, long userId,long signId=0,long sessionId=0, int tryCount = 3, string actionTaskMsg = "",bool isEmpower=false)
        {
            var refundOrderId = string.Empty;
            if (actionType != ActionType.SendCoupon)
            {
                refundOrderId = IdBuilder.CreateRefundOrderId(order.UserID);//退单编号
            }
            else
            {
                refundOrderId = Mc.Util.GUDIHelper.GetBy32();
            }
            PromotionTask task = new PromotionTask();
            task.TaskNo = refundOrderId;
            task.CreateTime = DateTime.Now;
            task.OrderID = order.ID;
            task.SignID = signId;
            task.PromotionID = promotion.ID;
            task.SessionID = sessionId;
            task.ActionType = actionType;
            task.TryCount = tryCount;
            task.RetryOverCount = tryCount;
            task.Status = PromotionTaskStatus.Queue;
            task.UserID = userId;
            task.ActionTypeDesc = actionTaskMsg;
            if (actionType == ActionType.SendCoupon)
            {
                // 报名时只有发券时才需要
                task.IsEmpower = isEmpower;
            }
            await taskRepo.InsertAsync(task);

            if (actionType != ActionType.SendCoupon)
            {
                //不是发券则增加退单
                PromotionRefundOrder refundOrder = new PromotionRefundOrder();
                refundOrder.MallID = promotion.MallID;
                refundOrder.OrderID = order.ID;
                refundOrder.OrderNo = order.OrderNo;
                refundOrder.RefundOrderNo = refundOrderId;
                refundOrder.PromotionID = promotion.ID;
                refundOrder.PromotionName = promotion.Name;
                refundOrder.IsRefundStock = actionType == ActionType.RefundStock ? true : false;
                refundOrder.SessionID = sessionId;
                refundOrder.UserID = userId;
                refundOrder.UserName = order.UserName;
                refundOrder.Mobile = order.Mobile;
                refundOrder.Bonus = order.Bonus;
                refundOrder.SignTime = order.SignTime;
                refundOrder.Amount = order.IsUseDiscount ? order.ActualPayAmount : order.Amount;
                refundOrder.PayType = order.PayType;
                refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
                if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.BonusStatus = PromotionBonusStatus.None;
                }
                if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.RefundStatus = PromotionPayState.Refunding;
                }
                await refundOrderRepo.InsertAsync(refundOrder);

                PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
                refundOrderLog.RefundOrderID = refundOrder.ID;
                refundOrderLog.MallID = promotion.MallID;
                refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
                refundOrderLog.PromotionID = promotion.ID;
                refundOrderLog.PromotionName = promotion.Name;
                refundOrderLog.SessionID = sessionId;
                refundOrderLog.UserID = userId;
                refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
                if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrderLog.BonusStatusNew = PromotionBonusStatus.None;
                }
                if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrderLog.RefundStatusNew = PromotionPayState.Refunding;
                }
                await refundOrderLogRepo.InsertAsync(refundOrderLog);
            }
        }

        #endregion

        #region 拆单  
        /// <summary>
        /// 拆单
        /// </summary>
        /// <param name="order">父类订单</param>
        /// <param name="signList">此次报名记录</param>
        /// <returns></returns>
        private async Task<List<PromotionOrder>> SplitTheBill(PromotionOrder order,List<PromotionSign> signList,Promotion activityEntity,decimal actualPayAmount = 0)
        {
            var orderList = new List<PromotionOrder>();
            var num = order.SignSessions.Sum(o => o.Count);
            // 获取父类订单日志列表记录
            var orderLogList = await orderLogRepo.GetOrderLogList(userID: order.UserID, activityID: order.PromotionID, orderNo: order.OrderNo);
            var realName = "";
            var idCard = "";
            var sessionRealNameList = new List<SessionRealNameModel>();
            // 一条订单记录对应一条报名记录
            var priceArr = GetActualPayAmountList(actualPayAmount, signList.Count);
            var index = 0;
            foreach (var item in signList)
            {
                #region 实名认证
                if (order.RealNameList != null && order.RealNameList.Count > 0)
                {
                    if (order.RealNameList.Count == 1 && order.RealNameList.Find(x => x.SessionID == 0) != null)
                    {
                        var realNameModel = order.RealNameList.FirstOrDefault();
                        realName = realNameModel.RealName;
                        idCard = realNameModel.IDCard;
                    }
                    else
                    {
                        var _realNameList = order.RealNameList.FindAll(x => x.SessionID == item.SessionID);
                        if (_realNameList != null && _realNameList.Count > 0)
                        {
                            if (_realNameList.Count == 1)
                            {
                                var realNameModel = _realNameList.FirstOrDefault();
                                realName = realNameModel.RealName;
                                idCard = realNameModel.IDCard;
                            }
                            else
                            {
                                var sessionRealName = sessionRealNameList.Find(x => x.SessionID == item.SessionID);
                                if (sessionRealName == null)
                                {
                                    var realNameModel = _realNameList[0];
                                    realName = realNameModel.RealName;
                                    idCard = realNameModel.IDCard;
                                    sessionRealNameList.Add(new SessionRealNameModel()
                                    {
                                        SessionID = item.SessionID,
                                        Index = 0
                                    });
                                }
                                else
                                {
                                    sessionRealNameList.Remove(sessionRealName);
                                    sessionRealName.Index = sessionRealName.Index + 1;
                                    sessionRealNameList.Add(sessionRealName);
                                    var realNameModel = _realNameList[sessionRealName.Index];
                                    realName = realNameModel.RealName;
                                    idCard = realNameModel.IDCard;
                                }
                            }
                        }
                    }
                }
                #endregion

                #region 订单
                var orderId = IdBuilder.CreateOrderId(order.UserID);//订单编号
                var orderEn = new PromotionOrder()
                {
                    IsRefundStock = order.IsRefundStock,
                    SignTime = order.SignTime,
                    PayCenterOrderID = order.PayCenterOrderID,
                    Amount = order.Amount / num,
                    ActualPayAmount = priceArr[index],
                    BenefitAmout = order.BenefitAmout,
                    OrderRecord = order.OrderRecord,
                    OrderRightsID = order.OrderRightsID,
                    IsUseDiscount = order.IsUseDiscount,
                    Bonus = order.Bonus / num,
                    SignID = item.ID,                   
                    BonusStatus = order.BonusStatus,
                    CouponStatus = order.CouponStatus,
                    PayType = order.PayType,
                    UserName = order.UserName,
                    PayTime = order.PayTime,
                    CreateTime = order.CreateTime,
                    MallID = order.MallID,
                    Mobile = order.Mobile,
                    OrderNo = orderId,
                    OrderStatus = order.OrderStatus,//订单状态时为待支付
                    PayStatus = order.PayStatus,
                    PromotionID = order.PromotionID,
                    PromotionName = order.PromotionName,
                    SessionID = item.SessionID,                    
                    SignStatus = order.SignStatus,
                    UpdateTime = order.UpdateTime,
                    ExpireTime = order.ExpireTime,
                    UserID = order.UserID,
                    ParentOrderNo = order.OrderNo,
                    //SignSessions = sessionList, // 子订单没有此数据
                    IsShow = 1, // 展示，2代表不展示
                    IsParentOrder = 0,  // 1 代表是父类订单
                    SerialNo = order.SerialNo,
                    RightsID = order.RightsID,
                    RefundStatus = order.RefundStatus,
                    IsRefundRejection = order.IsRefundRejection,
                    RefundReason = order.RefundReason,
                    IsSupportRefund = order.IsSupportRefund,
                    IsNeedFee = activityEntity.IsNeedFee,
                    IsAudit = activityEntity.IsAudit,
                    NoPassTime = activityEntity.NoPassTime,
                    IsAutoPassAudit = order.IsAutoPassAudit,
                    Version = 2,
                    IsEmpower = order.IsEmpower,
                    RealName=realName,
                    IDCard = idCard,
                    BusinessTaskID = order.BusinessTaskID,
                    BusinessShareID = order.BusinessShareID,
                    IsMerchantCreation = order.IsMerchantCreation,
                    ShopID = order.ShopID,
                    ShopName = order.ShopName,
                    MallName = order.MallName,
                    IsAutoExpiredRefund = order.IsAutoExpiredRefund,
                    AutoExpiredStatus = order.AutoExpiredStatus,
                    OrderIp = order.OrderIp,
                    SessionDay = item.SessionDay,
                    ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(item.SessionStartTime, item.SessionDay)
                };
                if (order.IsAutoExpiredRefund)
                {
                    orderEn.AutoExpiredTime = item.SessionEndTime.AddMinutes(5);
                }
                if (order.IsSupportRefund)
                {
                    #region 如果自动审核则获取自动审核时间
                    if (activityEntity.RefundDateType == 1)
                    {
                        if (activityEntity.CountDownHour > 0)
                            orderEn.AutoAuditEndTime = item.SessionEndTime.AddHours(-activityEntity.CountDownHour);
                        else
                            orderEn.AutoAuditEndTime = item.SessionEndTime.AddMinutes(-2);
                    }
                    #endregion
                }

                // 增加订单
                await activityRepo.InsertAsync(orderEn);

                #region 是否支持过期自动退款
                if (order.IsAutoExpiredRefund)
                {
                    // 增加任务
                    await activityExpiredRrefundTaskRepo.InsertAsync(new ActivityExpiredRrefundTask()
                    {
                        MallID = order.MallID,
                        OrderID = orderEn.ID,
                        AutoExpiredTime = item.SessionEndTime.AddMinutes(5),
                        ShopID = order.ShopID,
                        Status = PromotionTaskStatus.Queue,
                        Desc = "",
                        CreateTime = DateTime.Now
                    });
                }
                #endregion

                orderList.Add(orderEn);
                #endregion

                #region 订单日志 把父订单日志也加入到子订单日志中
                foreach (var itemLog in orderLogList)
                {
                    itemLog.ID = "";
                    itemLog.OrderNo = orderId;
                    itemLog.SessionID = item.SessionID;
                    await orderLogRepo.InsertAsync(itemLog);
                }
                #endregion

                index++;
            }

            // 订单拆分之后 把父类订单隐藏 
            await activityRepo.ParentOrderHide(orderId: order.ID);

            return orderList;
        }

        #endregion

        #region 信息确认
        public async Task<ActivityInfoConfirmResponse> GetActivityInfoConfirmV3(ActivityInfoConfirmRequest request,Promotion promotionEn,
            long userId, List<ActivitySessionV2Model> selectSessionList,Promotion promotionEnV1)
        {
            var result = new ActivityInfoConfirmResponse();

            ActivityInfoConfirmModel confirmModel = new ActivityInfoConfirmModel();

            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || userId < 1 || selectSessionList == null || selectSessionList.Count<1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 场次判断
            if(selectSessionList.Find(x => x.SessionID<1)!=null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询场次信息
            var sessionIdList = selectSessionList.Select(o => o.SessionID).ToList();
            var sessionList = await sessionRepo.GetSessionList(mallID: request.MallID, promotionID: request.PromotionID,
                                                               sessionIDList: sessionIdList);
            if(sessionList==null || sessionList.Count<1 || sessionList.Count!=sessionIdList.Count)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询总分类信息
            //var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            var activityCategory = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_1_ptRepoGetCategoryBySomeID", async () =>
            {
                return await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            }, seconds: 60);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            confirmModel.IsShowAntiBrushing = false;
            if (promotionEn.UsedForType == PromotionUsedForType.Activity)
            {
                if (activityCategory != null && activityCategory.ID > 0)
                {
                    if (activityCategory.IsAntiBrushing)
                    {
                        confirmModel.IsShowAntiBrushing = promotionEn.IsAntiBrushing;
                    }
                }
            }
            #endregion

            //防刷验证
            if (confirmModel.IsShowAntiBrushing)
            {
                try
                {
                    var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(new Common.Service.ContractModel.GetVCodeRequest()
                    {
                        MallID = request.MallID,
                        Type = 2,
                        Scene = MobileType.ActivitySign
                    });
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resVC.Code;
                        result.Message = resVC.Message;
                        return result;
                    }
                    confirmModel.ImageKeyword = resVC.Data.Keyword;
                    confirmModel.CodeImage = resVC.Data.Image;
                    //resVC.Data
                }
                catch
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "获取验证码失败";
                    return result;
                }
            }

            #region 拼接确认信息展示数据
            confirmModel.CategoryID = promotionEn.CategoryID;
            confirmModel.SubCategoryID = promotionEn.SubCategoryID;
            var signSessionCount = selectSessionList.Sum(o => o.Count);
            confirmModel.DeductionBonus = (promotionEn.PayType == PromotionPayType.AllBonus || promotionEn.PayType == PromotionPayType.Mixed) ? promotionEn.DeductionBonus : 0;
            // 总的积分=每个场次积分*报名的场次数量
            confirmModel.DeductionBonus = confirmModel.DeductionBonus * signSessionCount;
            confirmModel.EndTime = promotionEn.EndTime;
            confirmModel.IsMultiSession = promotionEn.IsMultiSession;
            confirmModel.SessionType = promotionEn.SessionType;
            confirmModel.PayAmount = Math.Round(promotionEn.PayAmount,2);
            // 总的支付金额 = 每个场次的支付金额 * 报名的场次数量
            confirmModel.PayAmount = Math.Round(confirmModel.PayAmount * signSessionCount,2);
            confirmModel.PayAmount = Math.Round(confirmModel.PayAmount, 2);
            confirmModel.PayType = promotionEn.PayType;
            confirmModel.PromotionID = promotionEn.ID;
            confirmModel.PromotionName = promotionEn.Name;
            confirmModel.StartTime = promotionEn.StartTime;
            //confirmModel.SessionEndTime = sessionEn.SessionEndTime;
            //confirmModel.SessionID = sessionEn.ID;
            //confirmModel.SessionStartTime = sessionEn.SessionStartTime;
            confirmModel.Photo = GetSmallImg(promotionEn: promotionEn); //promotionEn.Photo;
            confirmModel.PhotoSmall = promotionEn.PhotoForList;
            confirmModel.SessionComfirmList = new List<SessionComfirm>();
            
            // 会员优惠价
            if (request.MemberLevelCardTypeID > 0)
            {
                confirmModel.DeductionBonus = (promotionEnV1.PayType == PromotionPayType.AllBonus || promotionEnV1.PayType == PromotionPayType.Mixed) ? promotionEnV1.DeductionBonus : 0;
                // 总的积分=每个场次积分*报名的场次数量
                confirmModel.DeductionBonus = confirmModel.DeductionBonus * signSessionCount;
                confirmModel.PayAmount = Math.Round(promotionEnV1.PayAmount,2);
                // 总的支付金额 = 每个场次的支付金额 * 报名的场次数量
                confirmModel.PayAmount = Math.Round(confirmModel.PayAmount * signSessionCount,2);
                confirmModel.PayAmount = Math.Round(confirmModel.PayAmount, 2);
                confirmModel.PayType = promotionEnV1.PayType;
            }
            foreach(var item in sessionList)
            {
                var choiseEn = selectSessionList.Find(x => x.SessionID == item.ID);
                if(choiseEn!=null)
                {
                    for(var i = 0; i < choiseEn.Count; i++)
                    {
                        confirmModel.SessionComfirmList.Add(new SessionComfirm
                        {
                            SessionID = item.ID,
                            Name = item.Name,
                            SessionStartTime = item.SessionStartTime,
                            SessionEndTime = item.SessionEndTime,
                            EnterStartTime = item.EnterStartTime,
                            EnterEndTime = item.EnterEndTime
                        });
                    }
                }
            }

            #region 实名
            if (request.Version == 1 && promotionEn.IsWriteRI && promotionEn.IsOpenRealName)
            {
                confirmModel.RealNameList = new List<RealNameModel>();
                if (promotionEn.IsRegisterByPersonTime)
                {
                    #region 按人次登记
                    if (selectSessionList != null && selectSessionList.Count > 0)
                    {
                        if (selectSessionList.Sum(o=>o.Count) == 1)
                        {
                            var selectSessionEn = selectSessionList.FirstOrDefault();
                            confirmModel.RealNameList.Add(new RealNameModel()
                            {
                                SessionID = selectSessionEn.SessionID,
                                IDCardKey = $"身份证号",
                                RealNameKey = $"姓名"
                            });
                        }
                        else
                        {
                            var j = 0;
                            foreach (var item in selectSessionList)
                            {
                                for (var i = 0; i < item.Count; i++)
                                {
                                    j++;
                                    confirmModel.RealNameList.Add(new RealNameModel()
                                    {
                                        SessionID = item.SessionID,
                                        IDCardKey = $"身份证号{j}",
                                        RealNameKey = $"姓名{j}"
                                    });
                                }
                            }
                        }
                    }
                    #endregion
                }
                else
                {
                    #region 不按人次登记                    
                    confirmModel.RealNameList.Add(new RealNameModel()
                    {
                        SessionID = 0,
                        IDCardKey = "身份证号",
                        RealNameKey = "姓名"
                    });

                    #endregion
                }
            }
            #endregion
            confirmModel.IsHideFeeTip = promotionEn.IsHideFeeTip;

            #region 滑块验证配置
            if (promotionEn.UsedForType == PromotionUsedForType.Activity)
            {
                var categoryEn = await ptRepo.GetParentCategory(mallid: request.MallID);
                if (categoryEn != null && categoryEn.ID > 0)
                {
                    // 分类级滑块验证开关：分类开启时调用 getCaptchaVersion，返回 1 则降级为 false
                    if (categoryEn.IsEnableSliderVerification)
                    {
                        var captchaVersionRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(
                            new Mc.Mall.ClientApp.Service.Proxy.GetCaptchaVersionRequest());
                        confirmModel.IsEnableSliderVerification = captchaVersionRes == null || captchaVersionRes.Data != 1;
                    }
                    else
                    {
                        confirmModel.IsEnableSliderVerification = false;
                    }
                }
            }
            #endregion

            result.Data = confirmModel;
            #endregion

            return result;
        }
        #endregion

        #region 活动详细
        /// <summary>
        /// 活动详细
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public async Task<ActivityResponse> GetActivityDetailV2(ActivityRequest request, long uid)
        {
            ActivityResponse result = new ActivityResponse();
            result.Data = new ActivityModel(); 
            result.Data.ProArticleModelList = new List<ActArticleModel>();
            result.Data.IsMallCard = true;

            if (request == null || request.MallID < 1 || request.PromotionID < 1)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            //获取详细            
            var promotionEntity = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{Status.Normal}_getpromotion", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID && x.MallID == request.MallID && x.Status == Status.Normal);
            }, seconds: 60);
                       
            if (promotionEntity == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }

            #region 场次信息
            var sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{promotionEntity.MallID}_{promotionEntity.ID}_sessionList", async () =>
            {
                return await sessionRepo.GetSessionList(mallId: promotionEntity.MallID, promotionId: promotionEntity.ID);
            }, seconds: 5);
            if (sessionList == null || sessionList.Count < 1)
            {
                if (promotionEntity.IsNeedSign)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            if (uid == 0)
            {
                result.Data.IsSignUp = false;
            }

            result.Data = GetData(promotionEntity, PromotionDisplayStyle.BigGraphicVerlay, true);

            //登录用户查询是否已收藏当前活动
            if (uid > 0)
            {
                result.Data.IsFavorite = await activityFavoriteRepo.IsFavorited(uid, request.PromotionID, request.MallID);
            }

            #region 已登录用户获取会员卡信息和会员优惠价
            if (uid > 0)
            {
                var requestMC = new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = uid,
                    ISRealBonus = false
                };
                var responseMC = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(requestMC);
                if (responseMC.Code == CodeEnum.Success.GetValue() && responseMC.Data != null)
                {
                    result.Data.IsMallCard = true;
                    result.Data.MemberTypeID = responseMC.Data.CardTypeID ?? 0;
                    result.Data.Bonus= responseMC.Data.Bonus;
                }
                else
                {
                    result.Data.IsMallCard = false;
                    result.Data.MemberTypeID = 0;
                }
            }
            #endregion

            result.Data.IsSatisfyDiscount = true;
            result.Data.TotalSurplusCount = 0;
            result.Data.CategoryID = promotionEntity.CategoryID;
            result.Data.CategoryName = promotionEntity.CategoryName;
            result.Data.SubCategoryID = promotionEntity.SubCategoryID;
            result.Data.SubCategoryName = promotionEntity.SubCategoryName;

            #region 优惠核心查询
            if (uid > 0 && promotionEntity.IsJoinDiscount.HasValue && promotionEntity.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(promotionEntity.CommpageID))
            {
               /* var commPageRequest = new Mc.Discount.Service.ContractModel.DiscountCore.QueryRequest()
                {
                    MallID = promotionEntity.MallID,
                    BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                    SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                    BusinessID = promotionEntity.ID.ToString(),
                    UID = uid,
                    SerialNo = Guid.NewGuid().ToString(),
                    //CardTypeID = request.CardTypeID
                };
                var commPageResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                if (commPageResult.Code != 1 || commPageResult.Data == null)
                {
                    result.Data.IsSatisfyDiscount = false;
                    result.Data.DiscountDesc = $"{commPageResult.Message}";
                }
                if (commPageResult.Code == 1)
                {
                    // 优惠设置  领取一批也只算一次领取
                    if (!commPageResult.Data.CanUse)
                    {
                        if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                        {
                            result.Data.IsSatisfyDiscount = false;
                            result.Data.DiscountDesc = "暂无该活动参与权限，详情可查看活动详情或咨询商场";
                        }
                    }
                    else if (commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                    {
                        result.Data.IsSatisfyDiscount = false;
                        result.Data.DiscountDesc = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                    }
                }*/
            }
            #endregion

            #region 获取最新报名
            
            /*var newestSignList = await HuiLocalCache<List<PromotionSign>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_limit6_getsignlistsimple", async () =>
            {
                return await promotionSignRepo.GetSignListSimple(mallId: request.MallID, promotionId: request.PromotionID, limit: 6, isNewest: true);
            }, seconds: 10);

            if (newestSignList != null && newestSignList.Count > 0)
            {
                result.Data.AvatarList = newestSignList.Select(o => o.Avatar).ToList();
            }*/
            var newestSignList = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_isNewest_50_GetSignListSimple", async () =>
            {
                return await promotionSignRepo.GetSignListSimple(mallId: request.MallID, promotionId: request.PromotionID, limit: 10, isNewest: true);
            }, seconds: 60);
            if (newestSignList != null && newestSignList.Count > 0)
            {
                var avatarIdList = new List<long>();
                var avatarList = new List<string>();
                foreach (var item in newestSignList)
                {
                    if (avatarIdList.Count == 0 || !avatarIdList.Contains(item.UID))
                    {
                        avatarIdList.Add(item.UID);
                        avatarList.Add(item.Avatar);

                    }
                }
                if (avatarList.Count > 6)
                {
                    result.Data.AvatarList = avatarList.GetRange(0, 6);
                }
                else
                {
                    result.Data.AvatarList = avatarList;
                }
            }
            #endregion

            #region 查询付费会员名称
            if (promotionEntity.IsIncludeVipCard)
            {
                //减少付费会员的访问次数
                var vipResponse = await HuiLocalCache<Mc.MemberPro.ContractModel.ResponseModel<GetConfigByMallIDModel>>.Instance().GetCache($"{request.MallID}_getconfigbymallid", async () =>
                {
                    return await GetMemberProConfigByMallID(request.MallID);
                }, seconds: 60);

                if (vipResponse.Code == 1 && vipResponse.Data != null)
                {
                    result.Data.VipCardName = vipResponse.Data.Name;
                    result.Data.IsIncludeVipCard = promotionEntity.IsIncludeVipCard;
                }
                else
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = vipResponse.Message + "[付费会员]";
                    return result;
                }
            }
            #endregion

            if (promotionEntity.UsedForType == PromotionUsedForType.Activity)
            {
                if (promotionEntity.IsNeedSign) 
                {
                    var nowTime = DateTime.Now;
                    #region 如果活动未开始
                    //if (promotionEntity.StartTime > nowTime)
                    //{
                    //    result.Data.AnotherStatus = 1;
                    //}
                    #endregion

                    #region 活动未开始需看报名开始时间 活动进行中
                     if (promotionEntity.StartTime > nowTime ||(promotionEntity.StartTime <= nowTime && promotionEntity.EndTime > nowTime))
                    {
                        #region 报名时间未开始
                        if (promotionEntity.SignStartTime.HasValue && promotionEntity.SignStartTime.Value>nowTime)
                        {
                            result.Data.AnotherStatus = 1;
                        }
                        #endregion

                        #region 报名进行中
                        else if(promotionEntity.SignStartTime.HasValue && promotionEntity.SignStartTime.Value <= nowTime &&
                                promotionEntity.SignEndTime.HasValue && promotionEntity.SignEndTime.Value>nowTime)
                        {
                            #region 是否有未结束的场次
                            var signUpModel = new PromotionSign();
                            #region 已登录
                            if (uid>0)
                            {
                                #region 已登录查询报名信息
                                signUpModel = await promotionSignRepo.SignUpInfoV3(request.MallID, request.PromotionID, uid);
                                #endregion
                            }
                            #endregion
                            var effectSessionList = sessionList.FindAll(x => x.SessionEndTime > nowTime);
                            if(effectSessionList==null || effectSessionList.Count<1)
                            {
                                #region 没有有效的场次了
                                if(uid<1)
                                {
                                    #region 未登录相当于未报名
                                    #region 存在剩余名额 - 报满已截止
                                    if (sessionList.Sum(o => o.RemainCount) > 0)
                                    {
                                        result.Data.AnotherStatus = 3;
                                    }
                                    #endregion

                                    #region 不存在剩余名额- 已报满
                                    else
                                    {
                                        result.Data.AnotherStatus = 5;
                                    }
                                    #endregion
                                    #endregion
                                }
                                else
                                {
                                    #region 查询用户是否已经报名【无需审核、待审核、审核通过】                                    
                                    if(signUpModel!=null && signUpModel.ID>0)
                                    {
                                        result.Data.IsSignUp = true;
                                        result.Data.AuditStatus = signUpModel.AuditStatus;
                                        result.Data.CouponID = signUpModel.CouponID;
                                        #region 有报名记录
                                        if (promotionEntity.IsMultiSession)
                                        {
                                            #region 多场次
                                            result.Data.AnotherStatus = 8;
                                            #endregion
                                        }
                                        else
                                        {
                                            #region 非多场次
                                            if(signUpModel.AuditStatus==null || signUpModel.AuditStatus.Value== AuditStatus.AuditYes)
                                            {
                                                #region 无需审核与已审核通过查看券详情
                                                result.Data.AnotherStatus = 7;
                                                if (signUpModel.CouponID < 1)
                                                {
                                                    result.Data.SessionID = signUpModel.SessionID;
                                                    var orderList = await activityRepo.GetOrderListByUIDPID(userId: uid, promotionID: request.PromotionID);
                                                    if (orderList != null && orderList.Count > 0)
                                                    {
                                                        result.Data.OrderID = orderList[0].ID;
                                                        result.Data.AnotherStatus = 9;
                                                    }
                                                }
                                                #endregion
                                            }
                                            else
                                            {
                                                #region 待审核查看订单详情
                                                result.Data.AnotherStatus = 9;
                                                // 查看订单详细需要用到场次ID与订单ID
                                                result.Data.SessionID = sessionList[0].ID;
                                                var orderList = await activityRepo.GetOrderListByUIDPID(userId: uid, promotionID: request.PromotionID);
                                                if(orderList!=null && orderList.Count>0)
                                                {
                                                    result.Data.OrderID = orderList[0].ID;
                                                }
                                                #endregion
                                            }
                                            #endregion
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 没报名记录又没有有效的场次了
                                        result.Data.AnotherStatus = 3;
                                        #endregion
                                    }
                                    #endregion
                                }
                                #endregion
                            }
                            else
                            {
                                #region 还有有效的场次
                                if(uid<1)
                                {
                                    #region 未登录 立即报名

                                    #region 有效场次是否还有有效名额
                                    if(effectSessionList.Sum(o => o.RemainCount)>0)
                                    {
                                        result.Data.AnotherStatus = 2;
                                    }
                                    #endregion

                                    #region 有效场次没有剩余名额了 
                                    else
                                    {
                                        result.Data.AnotherStatus = 5;
                                        result.Data.TotalSurplusCount = 0;
                                    }
                                    #endregion

                                    #endregion
                                }
                                else
                                {
                                    #region 已登录
                                    if (signUpModel != null && signUpModel.ID > 0)
                                    {
                                        result.Data.IsSignUp = true;
                                        result.Data.AuditStatus = signUpModel.AuditStatus;
                                        result.Data.CouponID = signUpModel.CouponID;

                                        #region 有报名
                                        if (promotionEntity.IsMultiSession)
                                        {
                                            #region 多场次 有剩余名额时直接显示立即报名即可
                                            if (effectSessionList.Sum(o => o.RemainCount) > 0)
                                            {
                                                result.Data.AnotherStatus = 2;
                                            }
                                            #endregion
                                            #region 
                                            else
                                            {
                                                result.Data.AnotherStatus = 8;
                                            }
                                            #endregion
                                        }
                                        else
                                        {
                                            #region 非多场次

                                            #region 无需审核或审核通过
                                            if (signUpModel.AuditStatus == null || signUpModel.AuditStatus.Value == AuditStatus.AuditYes ||
                                               signUpModel.AuditStatus.Value == AuditStatus.NoNeedAudit)
                                            {
                                                result.Data.AnotherStatus = 7;
                                                if (signUpModel.CouponID < 1)
                                                {
                                                    result.Data.SessionID = signUpModel.SessionID;
                                                    var orderList = await activityRepo.GetOrderListByUIDPID(userId: uid, promotionID: request.PromotionID);
                                                    if (orderList != null && orderList.Count > 0)
                                                    {
                                                        result.Data.OrderID = orderList[0].ID;
                                                        result.Data.AnotherStatus = 9;
                                                    }
                                                }
                                            }
                                            #endregion

                                            #region 审核中
                                            else
                                            {
                                                result.Data.AnotherStatus = 9;
                                                result.Data.SessionID = sessionList[0].ID;
                                                var orderList = await activityRepo.GetOrderListByUIDPID(userId: uid, promotionID: request.PromotionID);
                                                if (orderList != null && orderList.Count > 0)
                                                {
                                                    result.Data.OrderID = orderList[0].ID;
                                                }
                                            }
                                            #endregion

                                            #endregion
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 未有报名记录

                                        #region 有效场次是否还有有效名额
                                        if (effectSessionList.Sum(o => o.RemainCount) > 0)
                                        {
                                            result.Data.AnotherStatus = 2;
                                        }
                                        #endregion

                                        #region 有效场次没有剩余名额了 
                                        else
                                        {
                                            result.Data.AnotherStatus = 5;
                                            result.Data.TotalSurplusCount = 0;
                                        }
                                        #endregion
                                        #endregion
                                    }
                                    #endregion
                                }
                                #endregion
                            }
                            #endregion
                        }
                        #endregion

                        #region 报名已结束
                        else
                        {
                            var signUpModel = new PromotionSign();
                            #region 已登录
                            if (uid > 0)
                            {
                                #region 已登录查询报名信息
                                signUpModel = await promotionSignRepo.SignUpInfoV3(request.MallID, request.PromotionID, uid);
                                #endregion
                            }
                            #endregion

                            #region 已报名
                            if(signUpModel!=null && signUpModel.ID>0)
                            {
                                result.Data.IsSignUp = true;
                                result.Data.AuditStatus = signUpModel.AuditStatus;
                                result.Data.CouponID = signUpModel.CouponID;
                                #region 多场次
                                if (promotionEntity.IsMultiSession)
                                {
                                    result.Data.AnotherStatus = 8;
                                }
                                #endregion
                                #region 非多场次
                                else
                                {
                                    #region 无需审核或审核通过
                                    if (signUpModel.AuditStatus == null || signUpModel.AuditStatus.Value == AuditStatus.AuditYes ||
                                       signUpModel.AuditStatus.Value == AuditStatus.NoNeedAudit)
                                    {                                        
                                        result.Data.AnotherStatus = 7;
                                        if (signUpModel.CouponID < 1)
                                        {
                                            result.Data.SessionID = signUpModel.SessionID;
                                            var orderList = await activityRepo.GetOrderListByUIDPID(userId: uid, promotionID: request.PromotionID);
                                            if(orderList!=null && orderList.Count>0)
                                            {
                                                result.Data.OrderID = orderList[0].ID;
                                                result.Data.AnotherStatus = 9;
                                            }
                                        }
                                    }
                                    #endregion

                                    #region 审核中
                                    else
                                    {
                                        result.Data.AnotherStatus = 9;
                                        result.Data.SessionID = sessionList[0].ID;
                                        var orderList = await activityRepo.GetOrderListByUIDPID(userId: uid, promotionID: request.PromotionID);
                                        if (orderList != null && orderList.Count > 0)
                                        {
                                            result.Data.OrderID = orderList[0].ID;
                                        }
                                    }
                                    #endregion
                                }
                                #endregion
                            }
                            #endregion

                            #region 未报名
                            else
                            {
                                result.Data.AnotherStatus = 3;
                            }
                            #endregion

                        }
                        #endregion
                    }
                    #endregion

                    #region 如果活动已结束
                    else if (promotionEntity.EndTime <= nowTime)
                    {
                        result.Data.AnotherStatus = 4;
                    }
                    #endregion
                }
                else
                {
                    result.Data.AnotherStatus = 0;
                }

                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    result.Data.TotalCountLimit = promotionEntity.TotalCountLimit = int.Parse(promotionEntity.RewardPlanList[0].UseNumber.ToString());
                }
                int randomNumber = 120;
                try
                {
                    randomNumber = Random.Shared.Next(100, 121);
                }
                catch
                {

                }
                if (promotionEntity.SessionType == PromotionSessionType.Cycle)
                {
                    #region 周期场次
                    #region 已登录
                    if (uid > 0)
                    {
                        //获取活动是否已经参加  只有在报名记录状态变为正常之后发券成功
                        var signUpModel = await promotionSignRepo.SignUpInfoV2(request.MallID, request.PromotionID, uid);

                        if (signUpModel != null)
                        {
                            result.Data.IsSignUp = true;
                            result.Data.AuditStatus = signUpModel.AuditStatus;
                            result.Data.CouponID = signUpModel.CouponID;
                            result.Data.Vcode = signUpModel.Vcode;
                        }
                        else
                        {
                            result.Data.IsSignUp = false;
                        }

                        if (promotionEntity.IsNeedSign == true && promotionEntity.IsNeedFee == true && promotionEntity.PayType != PromotionPayType.Free)
                        {
                            var sessionID = sessionList[0].ID;
                            var orderModel = await activityRepo.GetOrderBySomeID(mallId: request.MallID, promotionid: request.PromotionID,
                                sessionid: sessionID, userid: uid);
                            if (orderModel != null)
                            {
                                if (promotionEntity.PayType == PromotionPayType.AllBonus)
                                {
                                    result.Data.IsPayMent = orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess ? true : false;
                                }
                                else if (promotionEntity.PayType == PromotionPayType.AllMoney)
                                {
                                    result.Data.IsPayMent = orderModel.PayStatus == PromotionPayState.PaySuccess ? true : false;
                                }
                                else
                                {
                                    if (orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess && orderModel.PayStatus == PromotionPayState.PaySuccess)
                                    {
                                        result.Data.IsPayMent = true;
                                    }
                                    else
                                    {
                                        result.Data.IsPayMent = false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            result.Data.IsPayMent = true;
                        }
                    }
                    #endregion

                    //报名人数
                    //long signCount = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                    var signCountStr = await HuiLocalCache<string>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_getcountbypidv2", async () =>
                    {
                        var signQuantity = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                        return signQuantity.ToString();
                    }, seconds: randomNumber);
                    var signCount = 0l;
                    Int64.TryParse(signCountStr, out signCount);
                    result.Data.SignCount = signCount;
                    result.Data.RegistrantsQuantity = signCount;

                    if ((promotionEntity.TotalCountLimit.HasValue && promotionEntity.TotalCountLimit.Value > signCount) || promotionEntity.TotalCountLimit.HasValue == false)
                    {
                        result.Data.IsFulled = false;
                    }
                    else
                    {
                        result.Data.IsFulled = true;
                    }
                    #endregion
                }
                else if (promotionEntity.SessionType == PromotionSessionType.Single)
                {
                    #region 单场次
                    #region 已登录
                    if (uid > 0)
                    {
                        //获取活动是否已经参加  只有在报名记录状态变为正常之后发券成功
                        var signUpModel = await promotionSignRepo.SignUpInfoV2(request.MallID, request.PromotionID, uid);

                        if (signUpModel != null)
                        {
                            result.Data.IsSignUp = true;
                            result.Data.AuditStatus = signUpModel.AuditStatus;
                            result.Data.CouponID = signUpModel.CouponID;
                            result.Data.Vcode = signUpModel.Vcode;
                        }
                        else
                        {
                            result.Data.IsSignUp = false;
                        }

                        if (promotionEntity.IsNeedSign == true && promotionEntity.IsNeedFee == true && promotionEntity.PayType != PromotionPayType.Free)
                        {
                            var sessionID = sessionList[0].ID;
                            var orderModel = await activityRepo.GetOrderBySomeID(mallId: request.MallID, promotionid: request.PromotionID,
                                sessionid: sessionID, userid: uid);
                            if (orderModel != null)
                            {
                                if (promotionEntity.PayType == PromotionPayType.AllBonus)
                                {
                                    result.Data.IsPayMent = orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess ? true : false;
                                }
                                else if (promotionEntity.PayType == PromotionPayType.AllMoney)
                                {
                                    result.Data.IsPayMent = orderModel.PayStatus == PromotionPayState.PaySuccess ? true : false;
                                }
                                else
                                {
                                    if (orderModel.BonusStatus == PromotionBonusStatus.DeductingSuccess && orderModel.PayStatus == PromotionPayState.PaySuccess)
                                    {
                                        result.Data.IsPayMent = true;
                                    }
                                    else
                                    {
                                        result.Data.IsPayMent = false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            result.Data.IsPayMent = true;
                        }
                    }
                    #endregion 

                    //报名人数
                    //long signCount = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                    var signCountStr = await HuiLocalCache<string>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_getcountbypidv2", async () =>
                    {
                        var signQuantity = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                        return signQuantity.ToString();
                    }, seconds: randomNumber);
                    var signCount = 0l;
                    Int64.TryParse(signCountStr, out signCount);
                    result.Data.SignCount = signCount;
                    result.Data.RegistrantsQuantity = signCount;

                    if ((promotionEntity.TotalCountLimit.HasValue && promotionEntity.TotalCountLimit.Value > signCount) || promotionEntity.TotalCountLimit.HasValue == false)
                    {
                        result.Data.IsFulled = false;
                    }
                    else
                    {
                        result.Data.IsFulled = true;
                    }
                    #endregion
                }
                else if (promotionEntity.SessionType == PromotionSessionType.Multi)
                {
                    #region 多场次
                    if (promotionEntity.IsNeedSign)
                    {
                        //所有未结束场次
                        result.Data.SignCount = result.Data.TotalCountLimit.Value;

                        var sessionNotEndList = sessionList.FindAll(x => x.SessionEndTime > DateTime.Now);
                        if (sessionNotEndList != null && sessionNotEndList.Count > 0)
                        {
                            result.Data.SignCount = Convert.ToInt64(result.Data.TotalCountLimit - sessionNotEndList.Sum(o => o.RemainCount));
                        }
                        // 报名人数
                        //long signCount = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                        //var ss = HuiLocalCache<long>.Instance().Get($"{request.MallID}_{request.PromotionID}_getcountbypidv2");
                        var signCountStr = await HuiLocalCache<string>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_getcountbypidv2", async () =>
                        {
                            var signQuantity = await promotionSignRepo.GetCountByPIDV2(request.MallID, request.PromotionID);
                            return signQuantity.ToString();
                        }, seconds: randomNumber);
                        var signCount = 0l;
                        Int64.TryParse(signCountStr, out signCount);
                        result.Data.RegistrantsQuantity = signCount;
                    }
                    #endregion

                }

                #region 是否有会员等级限制（前提是该用户已经登陆）

                bool isMemberUseBonus = false;
                var memberPriceEn = new MemberPriceItemModel();
                if (result.Data.MemberPriceList != null && result.Data.MemberPriceList.Count > 0)
                {
                    memberPriceEn =  result.Data.MemberPriceList.Find(x => x.MemberID == result.Data.MemberTypeID.ToString());
                    if(memberPriceEn != null && !string.IsNullOrEmpty(memberPriceEn.MemberID))
                    {
                        isMemberUseBonus = true;
                    }
                }

                bool isNeedBonus = promotionEntity.IsNeedFee && (promotionEntity.PayType == PromotionPayType.AllBonus || promotionEntity.PayType == PromotionPayType.Mixed);
                if ((promotionEntity.IsNeedCardType || isNeedBonus || isMemberUseBonus) && uid > 0)
                {
                    //获取当前用户是否为会员和其拥有的积分（真实积分，无延迟）
                    var requestMC = new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.MallID,
                        UserID = uid,
                        ISRealBonus = isNeedBonus //需要扣减积分的时候才需要去获取实时积分
                    };
                    var responseMC = new ClientUser.Service.ContractModel.MallCardGetResponse();
                    if (!isNeedBonus)
                    {
                        responseMC = await HuiLocalCache<ClientUser.Service.ContractModel.MallCardGetResponse>.Instance().GetCache($"{request.MallID}_{uid}_isneedbonus_getmallcard", async () =>
                        {
                            return await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(requestMC);
                        }, seconds: 10);
                    }
                    else
                    {
                        responseMC = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(requestMC);                        
                    }
                    if (responseMC.Code == CodeEnum.Success.GetValue() && responseMC.Data != null)
                    {
                        result.Data.IsMallCard = true;
                        if (isNeedBonus)
                        {
                            result.Data.Bonus = responseMC.Data.Bonus;
                            if (result.Data.AnotherStatus == 2 && isMemberUseBonus)
                            {
                                if (result.Data.MemberPriceList != null && result.Data.MemberPriceList.Count > 0)
                                {
                                    memberPriceEn = result.Data.MemberPriceList.Find(x => x.MemberID == result.Data.MemberTypeID.ToString());
                                    if (memberPriceEn != null && !string.IsNullOrEmpty(memberPriceEn.MemberID))
                                    {
                                        if(memberPriceEn.DeductionBonus> responseMC.Data.Bonus)
                                        {
                                            result.Data.AnotherStatus = 10;
                                            result.Data.DisabledReason = "积分不足" ;
                                        }
                                    }
                                }
                            }
                            else if (result.Data.AnotherStatus == 2 && result.Data.IsDeductionBonus && result.Data.Bonus < result.Data.DeductionBonus)
                            {

                                result.Data.AnotherStatus = 10;
                            }
                        }
                    }
                    else
                    {
                        result.Data.IsMallCard = false;
                    }
                }
                #endregion


                // 20240815新增逻辑，如果是多场次周期活动，场次结束时间都小于活动开始时间  则显示活动未开始
                if (promotionEntity.UsedForType == PromotionUsedForType.Activity && promotionEntity.IsNeedSign && promotionEntity.SessionType == PromotionSessionType.Multi &&
                    promotionEntity.MultiSessionType == 1 && promotionEntity.StartTime > DateTime.Now && result.Data.AnotherStatus == 2)
                {
                    var isHasEffectSession = sessionList.Exists(x => x.SessionEndTime > promotionEntity.StartTime);
                    if (!isHasEffectSession)
                    {
                        result.Data.AnotherStatus = 1;
                    }
                }

                #region 场次相关数据赋值

                result.Data.IsNeedFee = promotionEntity.IsNeedFee && (promotionEntity.PayType == PromotionPayType.AllMoney || promotionEntity.PayType == PromotionPayType.Mixed) ? true : false;
                result.Data.IsHideFeeTip = !promotionEntity.IsNeedFee && promotionEntity.IsHideFeeTip;
                result.Data.PayAmount = promotionEntity.PayAmount;
                result.Data.IsMultiSession = promotionEntity.IsMultiSession;
                result.Data.SessionType = promotionEntity.SessionType;
                if (promotionEntity.IsNeedSign)
                {
                    //已结束的场次
                    var sessionEndList = sessionList.FindAll(x => x.SessionEndTime <= DateTime.Now);
                    //已报满的场次
                    var sessionRemainCountList = sessionList.FindAll(x => x.RemainCount < 1);
                    //有效的场次
                    var effectiveSessionList = sessionList.FindAll(x => x.SessionEndTime > DateTime.Now);
                    // 所有剩余名额【有效与无效都算】2-11改为 所有有效剩余名额
                    //result.Data.TotalSurplusCount = sessionList.Sum(x => x.RemainCount);
                    if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                        result.Data.TotalSurplusCount = effectiveSessionList.Sum(x => x.RemainCount);


                    #region 所有报名已结束
                    if (sessionEndList == null || sessionEndList.Count < sessionList.Count)
                        result.Data.IsSessionTimeEnd = false;
                    else
                        result.Data.IsSessionTimeEnd = true;
                    #endregion

                    #region 所有场次已报满
                    if (sessionRemainCountList == null || sessionRemainCountList.Count < sessionList.Count)
                        result.Data.IsSessionSignFull = false;
                    else
                        result.Data.IsSessionSignFull = true;
                    #endregion

                    #region 已结束的场次+已经报满的场次去重如果之和与所有场次数量一样则 都报满
                    if (!result.Data.IsSessionTimeEnd)
                    {
                        var endSessionAndRemainSession = new List<PromotionSession>();
                        if (sessionEndList != null)
                        {
                            endSessionAndRemainSession.AddRange(sessionEndList);
                        }
                        if (sessionRemainCountList != null)
                        {
                            endSessionAndRemainSession.AddRange(sessionRemainCountList);
                        }
                        if (endSessionAndRemainSession.Count > 0)
                        {
                            //去重
                            var repeartList = endSessionAndRemainSession.Where((x, f) => endSessionAndRemainSession.FindIndex(z => z.ID == x.ID) == f).ToList();
                            if (repeartList.Count == sessionList.Count)
                            {
                                result.Data.IsSessionSignFull = true;
                            }
                        }
                    }
                    #endregion

                    #region 用户已登录的情况下 查询用户报名数据

                    if (promotionEntity.SessionType == PromotionSessionType.Multi && uid > 0)
                    {
                        result.Data.IsUserNotSign = true;
                        if (request.Version < 2)
                        {
                            if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                            {
                                var sidList = effectiveSessionList.Select(o => o.ID).ToList();
                                var signCount = await promotionSignRepo.GetEffectiveSessionSignCount(mid: request.MallID, pid: request.PromotionID, sidList: sidList, uid: uid);
                                if (effectiveSessionList.Count == signCount)
                                {
                                    result.Data.IsSignUp = true;
                                    result.Data.IsUserNotSign = false;
                                }
                            }
                        }
                        else
                        {
                            // 多场次多人次 如果达到了用户最大报名限制则提示均已报名
                            if (promotionEntity.IsNeedSign && promotionEntity.IsSignLimit.HasValue && promotionEntity.IsSignLimit.Value == true
                                && promotionEntity.SignLimitCount.HasValue && promotionEntity.SignLimitCount.Value > 0)
                            {
                                // 查询用户所有报名次数统计
                                if (uid > 0)
                                {
                                    var signStatisticEntity = await activitySignStatRepo.GetSignStatistics(mallID: request.MallID, promotionID: request.PromotionID, userID: uid);
                                    if (signStatisticEntity != null && signStatisticEntity.Count > 0)
                                    {
                                        if (signStatisticEntity[0].Count >= promotionEntity.SignLimitCount.Value)
                                        {
                                            result.Data.IsSignUp = true;
                                            result.Data.IsUserNotSign = false;
                                        }
                                    }
                                }
                            }
                        }

                        //多场次报名限制
                        var totalSignList = await promotionSignRepo.GetUserSignList(request.MallID, request.PromotionID, uid);
                        if (totalSignList != null && totalSignList.Count > 0)
                        {
                            result.Data.SignedSessionCount = totalSignList.Count;
                            result.Data.IsUserSignLimit = promotionEntity.IsSignLimit.HasValue && promotionEntity.IsSignLimit.Value && totalSignList.Count >= promotionEntity.SignLimitCount;
                        }

                        if (result.Data.IsUserSignLimit)
                        {
                            #region 活动已结束、所有场次已结束、已经报满了
                            if (promotionEntity.EndTime <= DateTime.Now || result.Data.IsSessionSignFull || result.Data.IsSessionTimeEnd)
                            {
                                result.Data.IsUserSignLimit = false;
                            }
                            else
                            {
                                result.Data.AnotherStatus = 6;
                            }
                            #endregion
                        }

                    }
                    #endregion
                }


                #endregion

                #region 判断是否展示报名开始提醒按钮
                if (uid > 0)
                {
                    var isExists = false;
                    if (promotionEntity.IsNeedSign)
                    {
                        if(promotionEntity.SignStartTime.HasValue && promotionEntity.SignStartTime.Value > DateTime.Now.AddMinutes(1))
                        {
                            isExists = await activityRemindRepo.IsExists(activityID: request.PromotionID, userID: uid, sessionID: 0,
                                                               isTimely: false, remindType: 1, isNeedSign: promotionEntity.IsNeedSign);
                            if (!isExists)
                            {
                                result.Data.IsShowSignRemindBtn = true;
                            }
                        }
                    }
                    
                    if(!promotionEntity.IsNeedSign)
                    {
                        if (promotionEntity.StartTime > DateTime.Now.AddMinutes(1))
                        {
                            isExists = await activityRemindRepo.IsActivityStartRemindExists(activityID: request.PromotionID, userID: uid);
                            result.Data.IsShowActivityRemindBtn = !isExists;
                        }
                    }
                }
                #endregion

            }

            result.Data.IsSupportAppletShare = promotionEntity.IsSupportShare;

            result.Data.IsShowAntiBrushing = false;
            var isShowAntiBrushing = false;
            if (promotionEntity.UsedForType == PromotionUsedForType.Activity)
            {
                var categoryEn = await ptRepo.GetParentCategory(mallid: request.MallID);
                if (categoryEn != null && categoryEn.ID > 0)
                {
                    isShowAntiBrushing = categoryEn.IsAntiBrushing;
                    // 分类级滑块验证开关：分类开启时调用 getCaptchaVersion，返回 1 则降级为 false
                    if (categoryEn.IsEnableSliderVerification)
                    {
                        var captchaVersionRes = await Mc.Mall.ClientApp.Service.Proxy.SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(
                            new Mc.Mall.ClientApp.Service.Proxy.GetCaptchaVersionRequest());
                        result.Data.IsEnableSliderVerification = captchaVersionRes == null || captchaVersionRes.Data != 1;
                    }
                    else
                    {
                        result.Data.IsEnableSliderVerification = false;
                    }
                }
                if (isShowAntiBrushing)
                {
                    result.Data.IsShowAntiBrushing = promotionEntity.IsAntiBrushing;
                }
            }
            if (result.Data.IsShowAntiBrushing)
            {
                try
                {
                    var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(new Common.Service.ContractModel.GetVCodeRequest()
                    {
                        MallID = request.MallID,
                        Type = 2,
                        Scene = MobileType.ActivitySign
                    });
                    if (resVC.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resVC.Code;
                        result.Message = resVC.Message;
                        return result;
                    }
                    result.Data.ImageKeyword = resVC.Data.Keyword;
                    result.Data.CodeImage = resVC.Data.Image;
                }
                catch
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "获取验证码失败";
                    return result;
                }
            }

            if (promotionEntity.UsedForType == PromotionUsedForType.Activity)
            {
                var actInfo = await HuiLocalCache<ActivityInfo>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_GetActLabel", async () =>
                {
                    return await activityInfoRepo.GetByActID(actID: request.PromotionID);
                }, seconds: 60);
                if(actInfo != null && actInfo.ID > 0 && actInfo.ActLabelList != null && actInfo.ActLabelList.Count > 0)
                {
                    result.Data.ActLabels = actInfo.ActLabelList.OrderByDescending(x => x.Sort).ToList().Select(o => o.Title).ToList();
                }
            }

            if (promotionEntity.AppletRelay != null)
            {
                result.Data.appletShareImg = promotionEntity.AppletRelay.Photo;
                result.Data.appletShareTitle = promotionEntity.AppletRelay.Title;
                result.Data.appletShareContent = promotionEntity.AppletRelay.Content;
            }
            if(promotionEntity.DayCycleSessionLimit.HasValue && promotionEntity.DayCycleSessionLimit.Value>0 && promotionEntity.DayCyclePersionLimit.HasValue && promotionEntity.DayCyclePersionLimit.Value > 0)
            {
                result.Data.IsUseDaySeesionLimit = true;
                result.Data.DayCyclePersionLimit = promotionEntity.DayCyclePersionLimit.Value;
                result.Data.DayCycleSessionLimit = promotionEntity.DayCyclePersionLimit.Value;
            }
            return result;
        }

        #endregion

        #endregion

        #region 活动核销优惠核心
        /// <summary>
        /// 活动核销优惠核心
        /// </summary>
        /// <param name="commPageOffRequest">核销优惠核心入参</param>
        /// <param name="key">设置用户</param>
        /// <param name="session_Key">场次数量Key</param>
        /// <param name="expiryTimeSpan">时间</param>
        /// <returns></returns>
        private async Task<Tuple<ActivitySubmitSignInfoResponse, string>> DiscountDeduct
            (Mc.Discount.Service.ContractModel.DiscountCore.DeductRequest commPageOffRequest,string key,string session_Key,
            TimeSpan expiryTimeSpan,long sessionID,int resetCount=1,bool isResetRedis=false)
        {
            var result = new ActivitySubmitSignInfoResponse();
            try
            {
                var commPageOffResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountDeduct(commPageOffRequest);
                if (commPageOffResult.Code == 1 && commPageOffResult.Data != null)
                {
                    // 核销优惠设置
                    if (commPageOffResult.Data.DeductStates == 1 && commPageOffResult.Data.IsSuc)
                    {
                        result.Code = CodeEnum.Success.GetValue();
                        return new Tuple<ActivitySubmitSignInfoResponse, string>(result, commPageOffResult.Data.RightsID);
                    }
                    else
                    {
                        if (commPageOffResult.Data.DeductStates == 0)
                        {
                            if (isResetRedis)
                            {
                                // 回滚
                                #region 回滚Redis库存
                                //减少场次库存失败 则释放用户Redis
                                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                                #endregion
                                // 回滚扣除的场次库存
                                await sessionRepo.UpdateOneAsync(x => x.ID == sessionID, PromotionSessionRepo.Update.Inc(s => s.RemainCount, resetCount));
                            }
                            #region 核销结果失败
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = commPageOffResult.Data.Msg;
                            return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                            #endregion
                        }
                        else if (commPageOffResult.Data.DeductStates == 2)
                        {
                            #region 超时 
                            result.Code = CodeEnum.ParkDiscountTimeOut.GetValue();
                            result.Message = "核销资格核心失败";
                            return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                            #endregion
                        }
                        else
                        {
                            if (isResetRedis)
                            {
                                #region 回滚Redis库存
                                //减少场次库存失败 则释放用户Redis
                                proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                                proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                                #endregion
                                // 回滚扣除的场次库存
                                await sessionRepo.UpdateOneAsync(x => x.ID == sessionID, PromotionSessionRepo.Update.Inc(s => s.RemainCount, resetCount));
                            }
                            #region 核销结果失败
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = commPageOffResult.Data.Msg;
                            return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                            #endregion
                        }
                    }
                }
                else
                {
                    if (isResetRedis)
                    {
                        #region 回滚Redis库存
                        //减少场次库存失败 则释放用户Redis
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);
                        #endregion
                        // 回滚扣除的场次库存
                        await sessionRepo.UpdateOneAsync(x => x.ID == sessionID, PromotionSessionRepo.Update.Inc(s => s.RemainCount, resetCount));
                    }
                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    result.Message = $"{commPageOffResult.Message}";
                    return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                }
            }
            catch
            {
                #region 超时 
                result.Code = CodeEnum.ParkDiscountTimeOut.GetValue();
                result.Message = "核销资格核心失败";
                return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                #endregion
            }
        }

        private async Task<Tuple<ActivitySubmitSignInfoResponse, string>> DiscountDeductV2
            (Mc.Discount.Service.ContractModel.DiscountCore.DeductRequest commPageOffRequest, 
            List<ResetSelSessionModel> resetSessionList, long userID)
        {
            var result = new ActivitySubmitSignInfoResponse();
            try
            {
                var commPageOffResult = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountDeduct(commPageOffRequest);
                if (commPageOffResult.Code == 1 && commPageOffResult.Data != null)
                {
                    // 核销优惠设置
                    if (commPageOffResult.Data.DeductStates == 1 && commPageOffResult.Data.IsSuc)
                    {
                        result.Code = CodeEnum.Success.GetValue();
                        return new Tuple<ActivitySubmitSignInfoResponse, string>(result, commPageOffResult.Data.RightsID);
                    }
                    else
                    {
                        if (commPageOffResult.Data.DeductStates == 0)
                        {
                            // 回滚redis库存
                            SessionRedisStockRollBack(list: resetSessionList, userID: userID);

                            #region 核销结果失败
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            //result.Message = commPageOffResult.Data.Msg;
                            result.Message = "超出资格核心设置限制，详情可查看活动详情或咨询商场";
                            return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                            #endregion
                        }
                        else if (commPageOffResult.Data.DeductStates == 2)
                        {
                            #region 超时 
                            result.Code = CodeEnum.ParkDiscountTimeOut.GetValue();
                            //result.Message = "核销资格核心失败";
                            result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                            return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                            #endregion
                        }
                        else
                        {
                            SessionRedisStockRollBack(list: resetSessionList, userID: userID);
                            #region 核销结果失败
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            //result.Message = commPageOffResult.Data.Msg;
                            result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                            return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                            #endregion
                        }
                    }
                }
                else
                {
                    SessionRedisStockRollBack(list: resetSessionList, userID: userID);
                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    //result.Message = $"{commPageOffResult.Message}";
                    result.Message = "超出活动参与次数限制，详情可查看活动详情或咨询商场";
                    return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                }
            }
            catch
            {
                #region 超时 
                result.Code = CodeEnum.ParkDiscountTimeOut.GetValue();
                result.Message = "核销资格核心失败";
                return new Tuple<ActivitySubmitSignInfoResponse, string>(result, "");
                #endregion
            }
        }

        #endregion

        #region 回滚领取的优惠核心
        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="promotion">活动实体</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private async Task ReceiveRollBack(Promotion promotion, long userID, string commPageRightID, string commPageGuid)
        {
            var rollBackRequest = new Mc.Discount.Service.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = promotion.MallID,
                BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                BusinessID = promotion.ID.ToString(),
                SerialNo = commPageGuid,
                UID = userID,
                RightsID = commPageRightID
            };
            try
            {
                var result = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                if (result.Code != 1)
                {
                    result = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                    if (!(result.Code == 1 && result.Data != null && result.Data.IsSuc))
                    {
                        #region 第二次回滚失败
                        await CommPageResetTask(mallID: promotion.MallID, busiType: Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity.GetValue(),
                                                sceneID: Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: promotion.MallID, busiType: Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity.GetValue(),
                                                sceneID: Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                #endregion
            }
        }

        #endregion

        #region 增加回滚任务
        /// <summary>
        /// 增加回滚任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="busiType">类型</param>
        /// <param name="sceneID">场景ID</param>
        /// <param name="businessID">业务ID</param>
        /// <param name="serialNo">唯一值</param>
        /// <param name="userID">用户ID</param>
        /// <param name="rightsID">回滚ID</param>
        /// <returns></returns>
        private async Task CommPageResetTask(long mallID, int busiType, int sceneID, string businessID, string serialNo,
                                             long userID, string rightsID)
        {
            var discountTask = new PromotionResetDiscountTask()
            {
                MallID = mallID,
                BusiType = busiType,
                SceneID = sceneID,
                BusinessID = businessID,
                SerialNo = serialNo,
                UserID = userID,
                RightsID = rightsID,
                Status = PromotionTaskStatus.Queue,
                TryCount = 3,
                RetryOverCount = 3,
                CreateTime = DateTime.Now
            };
            await promotionDiscountTaskRepo.InsertAsync(discountTask);
        }

        #endregion

        #region 已支付待审核取消订单，如果还有优惠核心则回滚

        private async Task ResetDiscount(Promotion promotion, PromotionOrder order)
        {
            #region 回滚优惠核心
            if (string.IsNullOrEmpty(order.ParentOrderNo))
                await ResetActivityDiscount(order);
            else
            {
                var orderEn = await activityRepo.GetOrderByOrderNo(orderNo: order.ParentOrderNo);
                if (orderEn != null && orderEn.SignIDList != null)
                {
                    #region 如果一批次只有一条记录则直接退
                    if (orderEn.SignIDList.Count == 1)
                    {
                        await ResetActivityDiscount(order);
                    }
                    #endregion
                    #region 有多条则需要查询另外记录的状态
                    else
                    {
                        var childOrderList = await activityRepo.GetPromotionOrderList(parentOrderNo: order.ParentOrderNo);
                        if (childOrderList != null && childOrderList.Count >= (orderEn.SignIDList.Count - 1))
                        {
                            #region 如果已经审核不通过的订单等于此批次减去当前的那么可以退
                            await ResetActivityDiscount(order);
                            #endregion
                        }
                    }
                    #endregion
                }
            }
            #endregion

            #region 判断订单是否已经调用优惠权益
            if (!(promotion.IsJoinDiscount.HasValue && promotion.IsJoinDiscount.Value == true &&
                              !string.IsNullOrEmpty(promotion.CommpageID) && !string.IsNullOrEmpty(order.RightsID) &&
                              !string.IsNullOrEmpty(order.SerialNo)))
            {                
                return;
            }
            #endregion

            #region 已支付待审核订单都是拆单后数据，所以取消订单时需要查询取消的订单是否整批都被取消了 如果时则退核心 否则不退
            if(string.IsNullOrEmpty(order.ParentOrderNo))
            {
                #region 可能是单场次或者周期性活动 直接退
                await ReceiveRollBack(promotion: promotion, userID: order.UserID, commPageRightID: order.RightsID,commPageGuid: order.SerialNo);
                
                #endregion
            }
            else
            {
                #region 多场次才涉及到父类订单 第一步查询父类订单  第二步查询子类订单看子类订单状态

                var orderEn = await activityRepo.GetOrderByOrderNo(orderNo: order.ParentOrderNo);
                if(orderEn!=null && orderEn.SignIDList != null)
                {
                    #region 如果一批次只有一条记录则直接退
                    if (orderEn.SignIDList.Count==1)
                    {
                        await ReceiveRollBack(promotion: promotion, userID: order.UserID, commPageRightID: order.RightsID, commPageGuid: order.SerialNo);
                        
                    }
                    #endregion
                    #region 有多条则需要查询另外记录的状态
                    else
                    {
                        var childOrderList =await activityRepo.GetPromotionOrderList(parentOrderNo: order.ParentOrderNo);
                        if(childOrderList!=null && childOrderList.Count>= (orderEn.SignIDList.Count-1))
                        {
                            #region 如果已经审核不通过的订单等于此批次减去当前的那么可以退
                            await ReceiveRollBack(promotion: promotion, userID: order.UserID, commPageRightID: order.RightsID, commPageGuid: order.SerialNo);
                            
                            #endregion
                        }
                    }
                    #endregion
                }

                #endregion
            }
            #endregion
        }

        #endregion

        #region 打*号

        #region 姓名
        private string GetNameChart(string userName)
        {
            if(string.IsNullOrEmpty(userName))
            {
                return "";
            }
            else
            {
                try
                {
                    var uName = "";
                    var subUserName = userName.Split(';');
                    for (var i = 0; i < subUserName.Length; i++)
                    {
                        uName += $";{subUserName[i].Substring(0, 1)}**";
                    }
                    // return $"{userName.Substring(0,1)}**";
                    if (uName.IndexOf(';') == 0)
                    {
                        uName = uName.Substring(1);
                    }
                    return uName;
                }
                catch
                {
                    return userName;
                }
            }
        }
        #endregion

        #region 身份证
        private string GetCardChart(string idCard)
        {
            //if(string.IsNullOrEmpty(idCard) || idCard.Length < 8)
            //{
            //    //return "";
            //    return idCard;
            //}
            //else
            //{
            //    //return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
            //    return idCard;
            //}
            if(string.IsNullOrEmpty(idCard))
            {
                return "";
            }
            else
            {
                try
                {
                    var idCardArr = idCard.Split(';');
                    if (idCardArr.Length == 1 && idCard.Length == 18)
                    {
                        return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
                    }
                    else
                    {
                        return GetDZCardHideChart(idCardArr);
                    }
                }
                catch
                {
                    return idCard;
                }
            }
        }
        /// <summary>
        /// 定制以分号隔开
        /// </summary>
        /// <param name="idCardArr"></param>
        /// <returns></returns>
        private string GetDZCardHideChart(string[] idCardArr)
        {
            var idCardStr = string.Empty;
            for (var i = 0; i < idCardArr.Length; i++)
            {
                int chartLength = idCardArr[i].Length / 3;
                if (string.IsNullOrEmpty(idCardStr))
                {
                    idCardStr = chartLength > 0 ? $"{idCardArr[i].Substring(0,chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length- chartLength)}": idCardArr[i];
                }
                else
                {
                    idCardStr += chartLength > 0 ? $";{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : $";{idCardArr[i]}";
                }
            }
            return idCardStr;
        }
        #endregion

        #endregion

        #region 分拆实际支付金额
        private List<decimal> GetActualPayAmountList(decimal actualPayAmount,int count)
        {
            var amountList = new List<decimal>();
            var averageAmount = actualPayAmount / count;
            decimal totalAmount = 0; 
            if(count == 1)
            {
                amountList.Add(actualPayAmount);
                return amountList;
            }
            for(var i = 0;i< count; i++)
            {
                if(i == count -1)
                {
                    var amount = actualPayAmount - totalAmount;
                    amountList.Add(amount);
                }
                else
                {
                    var amount = decimal.Parse(averageAmount.ToString("0.##"));
                    amountList.Add(amount);
                    totalAmount += amount;
                }
            }
            return amountList;
        }
        #endregion


        #region 回滚活动使用的优惠核心
        private async Task ResetActivityDiscount(PromotionOrder order)
        {
            try
            {
                var discountResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                {
                    MallID = order.MallID,
                    BusiType = 3,
                    //BusiID = request.PromotionID.ToString(),
                    BusinessID = order.ID.ToString(),
                    UID = order.UserID
                });
                if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                {
                    await AddActivityDiscount(order);
                }
                else
                {
                    order.OrderRightsID.Split(',').ToList().ForEach(x =>
                             useCouponReop.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UserID && u.CouponCode == x));
                }
            }
            catch(Exception ex)
            {
                await AddActivityDiscount(order, desc: ex.Message);
            }
        }
        #endregion

        #region 增加记录
        private async Task AddActivityDiscount(PromotionOrder order, string desc = "")
        {
            await discountRefundRecordRepo.InsertAsync(new ActivityDiscountRefundRecord
            {
                MallID = order.MallID,
                BusiType = 3,
                PromotionID = order.PromotionID,
                OrderID = order.ID,
                UserID = order.UserID,
                TryCount = 3,
                RetryOverCount = 3,
                Desc = desc,
                Status = PromotionTaskStatus.Queue,
                CreateTime = DateTime.Now
            });
        }
        #endregion

        #region 回滚数据
        public async Task<ResponseModel> RefundDiscount()
        {
            var list = await discountRefundRecordRepo.GetList();
            if(list!=null && list.Count>0)
            {
                foreach(var itemList in list)
                {
                    var item = await discountRefundRecordRepo.Execute(itemList.ID);
                    if(item == null || item.ID < 1)
                    {
                        return new ResponseModel();
                    }
                    try
                    {
                        var discountResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                        {
                            MallID = item.MallID,
                            BusiType = 3,
                            //BusiID = orderEn.PromotionID.ToString(),
                            BusinessID = item.OrderID.ToString(),
                            UID = item.UserID
                        });
                        if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                        {
                            if(item.RetryOverCount>0)
                            {
                                await discountRefundRecordRepo.ExecuteRetry(item.ID,mess: discountResult.Message);
                            }
                            else
                            {
                                await discountRefundRecordRepo.ExecuteFail(item.ID, mess: discountResult.Message);
                            }
                        }
                        else
                        {
                            var orderEn = await activityRepo.GetAsync(item.OrderID);
                            if (orderEn != null && orderEn.ID > 0)
                            {
                                orderEn.OrderRightsID.Split(',').ToList().ForEach(x =>
                                         useCouponReop.DeleteOneAsync(u => u.MallID == orderEn.MallID && u.UID == orderEn.UserID && u.CouponCode == x));
                            }
                            await discountRefundRecordRepo.ExecuteSuccess(item.ID);
                        }
                    }
                    catch(Exception ex)
                    {
                        await discountRefundRecordRepo.ExecuteRetry(item.ID, mess: ex.Message);
                    }
                }
            }

            return new ResponseModel();
        }
        #endregion

        #region 删除
        public async Task<ResponseModel> ClearOpTask()
        {
            await discountRefundRecordRepo.ClearSuccessData();
            return new ResponseModel();
        }
        #endregion

        /// <summary>
        ///  获取商场付费会员名称
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.MemberPro.ContractModel.ResponseModel<GetConfigByMallIDModel>> GetMemberProConfigByMallID(long mallID)
        {
            var vipResponse =await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = mallID
            });
            return vipResponse;
        }

        #region 报名失败的
        /// <summary>
        /// ClearUserSign
        /// </summary>
        /// <param name="signIds"></param>
        /// <returns></returns>
        private async Task ClearUserSign(List<long> signIds)
        {
            if (signIds != null && signIds.Count > 0)
                await promotionSignRepo.ClearSigns(signIds);
        }

        #endregion

        #region 增加查询支付状态任务
        private async Task DeclarePayTask(PromotionOrder order)
        {
            try
            {
                if (string.IsNullOrEmpty(order.PayCenterOrderID))
                {
                    return;
                }
                var model = new ActNotifyTask()
                {
                    MallID = order.MallID,
                    NotifyType = 1,
                    PayCenterOrderID = order.PayCenterOrderID,
                    OrderNo = order.OrderNo,
                    ExecuteStatus = 1,
                    RetryOverCount = 3,
                    ExecuteTime = DateTime.Now,
                    CreateTime = DateTime.Now
                };
                var isExists = await actNotifyTaskRepo.IsExists(model);
                if (!isExists)
                {
                    await actNotifyTaskRepo.InsertAsync(model);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 待审核入MQ
        private void PushAuditingToMQ(PromotionOrder order,Promotion actEn)
        {
            try
            {
                Mc.ActivitySignMQ.Client.ActSignAuditingNotifyMQ.GetInstance.Publish(new ActivitySignMQ.Client.ActSignAuditingNotifyItem()
                {
                    MallID = order.MallID,
                    ActID = order.PromotionID,
                    ActName = actEn.Name,
                    ActStartTime = actEn.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ActEndTime = actEn.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    UserID = order.UserID,
                    UserName = order.UserName,
                    CategoryID = actEn.CategoryID.HasValue ? actEn.CategoryID.Value : 0,
                    SubCategoryID = actEn.SubCategoryID.HasValue ? actEn.SubCategoryID.Value : 0,
                    OrderID = order.ID,
                    AuditingEndTime = actEn.NoPassTime.HasValue ? actEn.NoPassTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                });
            }
            catch { }
        }
        #endregion

        

    }
}
