using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
using PromotionSign = Mc.Mall.ClientApp.ActivityEntity.PromotionSign;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 循环周期场次业务处理
    /// </summary>
    public class ActivityCycleService
    {
        #region 仓储与构造
        /// <summary>
        /// 场次信息
        /// </summary>
        private readonly PromotionSessionRepo sessionRepo;
        /// <summary>
        /// 活动分类
        /// </summary>
        private readonly PromotionCategoryRepo ptRepo;
        /// <summary>
        /// 活动报名记录
        /// </summary>
        private readonly PromotionSignRepo promotionSignRepo;
        /// <summary>
        /// 数量限制-周期限制
        /// </summary>
        private readonly ActCycleLimitService actCycleLimitService;

        private readonly ActCycleLimitStatisticsRepo actCycleLimitStatisticsRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityCycleService(PromotionSessionRepo sessionRepo, PromotionCategoryRepo ptRepo, PromotionSignRepo promotionSignRepo, ActCycleLimitService actCycleLimitService, ActCycleLimitStatisticsRepo actCycleLimitStatisticsRepo)
        {
            this.sessionRepo = sessionRepo;
            this.ptRepo = ptRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.actCycleLimitService = actCycleLimitService;
            this.actCycleLimitStatisticsRepo = actCycleLimitStatisticsRepo;
        }

        #endregion 

        #region 获取场次数据
        public async Task<ActivitySessionResponseModel> GetChoiseCycleSessionList(ActivitySessionRequest request, long userId, Promotion promotionEn)
        {
            var result = new ActivitySessionResponseModel();
            
            #region 查询场次信息
            var allSessionList = await sessionRepo.GetEffectiveCycleSessionList(mallId: request.MallID, promotionId: request.PromotionID);
            if (allSessionList == null || allSessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            var sessionList = allSessionList.FindAll(x =>x.SessionStartDate < DateTime.Now.AddDays(promotionEn.TimeStamp) && x.SessionEndTime > DateTime.Now && x.SessionEndTime>promotionEn.StartTime && !x.IsExpire && x.CycleStatus==0);
            //var sessionList = allSessionList.FindAll(x => x.SessionEndTime > DateTime.Now && !x.IsExpire && x.CycleStatus == 0 && x.RemainCount > 0);
            if (sessionList == null || sessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if(!promotionEn.IsShowFullySession)
            {
                sessionList = sessionList.FindAll(x => x.RemainCount > 0);
                if (sessionList == null || sessionList.Count < 1)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
            }
            #endregion

            #region 查询总分类信息
            var activityCategory = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: PromotionUsedForType.Activity);
            if (activityCategory == null || activityCategory.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动总分类不存在";
                return result;
            }
            #endregion

            #region 查询所有报名信息
            var promotionSignList = await promotionSignRepo.GetListByOtherID_Cycle(mallID: request.MallID, promotionID: request.PromotionID, userID: userId, sessionIDList: allSessionList.Select(o => o.ID).ToList());
            #endregion

            #region 筛选有效的报名数量
            var effectSignCount = promotionSignList.Count(x => x.AuditStatus != AuditStatus.AuditNo);
            #endregion

            #region 图片
            var showImg = string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
            #endregion

            var signLimitCount = -1;
            var isOpenCycleLimit = false;
            var cyclePersionRemaining = 0; // 还能报的人次
            var sessionLimitCount = 0; // 场次限制数量
            List<long> signSessionIdList = new List<long>();
            var nowTime = DateTime.Now;
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {
                var getLimitModel = await actCycleLimitService.GetUserCycleLimit(activityModel: promotionEn, userID: userId, signSessionQuantity: 0, signQuantity: effectSignCount,nowTime:nowTime);
               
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

            #region 拼接返回数据
            result.Data = GetAllSessionData(list: sessionList, signList: promotionSignList, promotionId: request.PromotionID, isAudit: promotionEn.IsAudit, promotionEn: promotionEn, version: request.Version, signLimitCount: signLimitCount);

            // 由于 前面查询场次的时候 去掉了场次剩余名额的 判断 此时这边需增加判断
            if (result.Data != null && (result.Data.ChoiceSessionModelList == null || result.Data.ChoiceSessionModelList.Count < 1))
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if(result.Data == null)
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

            #region 获取循环场次剩余名额
            //activityCycleSessionRepo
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

            return result;
        }

        public async Task<ActivitySessionResponseModel> GetSimpleChoiseCycleSessionList(ActivitySessionRequest request, long userId, Promotion promotionEn)
        {
            var result = new ActivitySessionResponseModel();

            #region 查询场次信息
            var allSessionList = await sessionRepo.GetEffectiveCycleSessionList(mallId: request.MallID, promotionId: request.PromotionID);
            if (allSessionList == null || allSessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            var sessionList = allSessionList.FindAll(x => x.SessionStartDate < DateTime.Now.AddDays(promotionEn.TimeStamp) && x.SessionEndTime > DateTime.Now && x.SessionEndTime > promotionEn.StartTime && !x.IsExpire && x.CycleStatus == 0);
            //var sessionList = allSessionList.FindAll(x => x.SessionEndTime > DateTime.Now && !x.IsExpire && x.CycleStatus == 0 && x.RemainCount > 0);
            if (sessionList == null || sessionList.Count < 1)
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }

            if (!promotionEn.IsShowFullySession)
            {
                sessionList = sessionList.FindAll(x => x.RemainCount > 0);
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
            //var promotionSignList = await promotionSignRepo.GetListByOtherID_Cycle(mallID: request.MallID, promotionID: request.PromotionID, userID: userId, sessionIDList: allSessionList.Select(o => o.ID).ToList());
            var promotionSignList = await HuiLocalCache<List<PromotionSign>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{userId}_{string.Join(',', allSessionList.Select(o => o.ID).ToList())}_signbyoid_cycle", async () =>
            {
                return await promotionSignRepo.GetListByOtherID_Cycle(mallID: request.MallID, promotionID: request.PromotionID, userID: userId, sessionIDList: allSessionList.Select(o => o.ID).ToList());
            }, seconds: 3);
            #endregion

            #region 筛选有效的报名数量
            var effectSignCount = promotionSignList.Count(x => x.AuditStatus != AuditStatus.AuditNo);
            #endregion

            #region 图片
            var showImg = string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
            #endregion

            var signStaticsEnList = await actCycleLimitStatisticsRepo.GetUserDayLimitStatisticsList(userID: userId, actId: promotionEn.ID);
            var signStaticsEnList1 = await HuiLocalCache<List<ActivityCycleLimitStatistics>>.Instance().GetCache($"{request.MallID}_{promotionEn.ID}_GetUserDayLimitStatisticsList", async () =>
            {
                return await actCycleLimitStatisticsRepo.GetUserDayLimitStatisticsList(userID: userId, actId: promotionEn.ID);
            }, seconds: 2);

            var signLimitCount = -1;
            var isOpenCycleLimit = false;
            var cyclePersionRemaining = 0; // 还能报的人次
            var sessionLimitCount = 0; // 场次限制数量
            var nowTime = DateTime.Now;
            List<long> signSessionIdList = new List<long>();
            if (promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsNeedSign && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value &&
              promotionEn.IsSignCycleLimit && promotionEn.CycleSessionLimit > 0 && promotionEn.CyclePersionLimit > 0)
            {
                var getLimitModel = await actCycleLimitService.GetUserCycleLimit(activityModel: promotionEn, userID: userId, signSessionQuantity: 0, signQuantity: effectSignCount,nowTime:nowTime);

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

            #region 拼接返回数据
            result.Data = GetAllSessionDataV2(list: sessionList, signList: promotionSignList, promotionId: request.PromotionID, isAudit: promotionEn.IsAudit, promotionEn: promotionEn, version: request.Version, signLimitCount: signLimitCount, userId: userId, activityCycleLimitStatistics: signStaticsEnList);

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

            #region 获取循环场次剩余名额
            //activityCycleSessionRepo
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
              promotionEn.IsSignCycleLimit && promotionEn.DayCyclePersionLimit.HasValue && promotionEn.DayCyclePersionLimit.Value > 0 &&
              promotionEn.DayCycleSessionLimit.HasValue && promotionEn.DayCycleSessionLimit.Value > 0)
            {
                result.Data.IsUseDaySeesionLimit = true;
                result.Data.DayCycleSessionLimit = promotionEn.DayCycleSessionLimit.Value;
                result.Data.DayCyclePersionLimit = promotionEn.DayCyclePersionLimit.Value;
            }
            if (result.Data != null && result.Data.ChoiceSessionModelList != null && result.Data.ChoiceSessionModelList.Count > 0)
            {
                result.Data.ChoiceSessionModelList = result.Data.ChoiceSessionModelList.FindAll(x => x.SessionDate == result.Data.ChoiceSessionDateList.OrderBy(x => x.SessionDate).ToList()[0].SessionDate);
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

        #region 拼接场次数据
        private ActivitySessionModel GetAllSessionData(List<PromotionSession> list, List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign> signList, long promotionId, bool isAudit, Promotion promotionEn, int version, int signLimitCount)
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
                    var signEnList = signList.FindAll(x => x.MallID == item.MallID && x.PromotionID == item.PromotionID && x.SessionID == item.ID && x.AuditStatus != AuditStatus.AuditNo);
                    sessionModel = new ChoiceSessionModel();
                    sessionModel.SessionEndTime = item.SessionEndTime;
                    sessionModel.Name = item.Name;
                    sessionModel.SessionID = item.ID;
                    sessionModel.SessionStartTime = item.SessionStartTime;
                    sessionModel.SessionDate = sessionD.Key;
                    sessionModel.IsHasRemainCount = item.RemainCount > 0 ? true : false;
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
                    if (signEnList != null && signEnList.Count > 0)
                    {
                        // 还可以报名次数 等于 
                        var userCanSignCount = maxSessionSignCount - signEnList.Count;
                        if (userCanSignCount >= item.RemainCount)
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
                            if (sessionModel.StoreRemaindCount > signLimitCount)
                            {
                                sessionModel.StoreRemaindCount = signLimitCount;
                            }
                        }
                        if (sessionModel.StoreRemaindCount < 1)
                        {
                            sessionModel.IsDisplaySuccess = 1;
                        }
                        if (sessionModel.IsDisplaySuccess == 0)
                        {
                            // 判断场次是否结束了
                            if (item.SessionEndTime < DateTime.Now)
                            {
                                sessionModel.IsDisplaySuccess = 1;
                            }
                        }
                        if (version < 2 && signEnList.Count == 1)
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
                        if (maxSessionSignCount > item.RemainCount)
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
                        if (item.RemainCount > 0)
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

        private ActivitySessionModel GetAllSessionDataV2(List<PromotionSession> list, List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign> signList, long promotionId, bool isAudit, Promotion promotionEn, int version, int signLimitCount,long userId, List<ActivityCycleLimitStatistics> activityCycleLimitStatistics)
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
            // 此日期下场次数量
            var sessionCount = 0;
            foreach (var sessionD in sessionGroup)
            {
                sessionCount = 0;
                #region 日期
                sessionDate = new ChoiceSessionDate();
                sessionDate.SessionDate = sessionD.Key;
                sessionDate.Week = GetDateWeek(sessionD.Key);
                sessionDate.IsDaySignLimit = promotionEn.DayCycleSessionLimit.HasValue && promotionEn.DayCycleSessionLimit.Value> 0;
                sessionDate.DayCycleSessionLimit = promotionEn.DayCycleSessionLimit.HasValue ? promotionEn.DayCycleSessionLimit.Value : 0;
                sessionDate.DayCyclePersionLimit = promotionEn.DayCyclePersionLimit.HasValue ? promotionEn.DayCyclePersionLimit.Value : 0;
                if(activityCycleLimitStatistics != null && activityCycleLimitStatistics.Count > 0)
                {
                    var dayStamp = ChangeDataInt(sessionD.Key);
                    var userSignStatisticEn= activityCycleLimitStatistics.Find(x => x.UserID == userId  && x.DayStamp == dayStamp);
                    if(userSignStatisticEn != null)
                    {
                        sessionDate.UserSignQuantity = userSignStatisticEn.DayPersionCount;
                        sessionDate.UserSingSessionIdList = userSignStatisticEn.SessionIdList == null ? new List<long>(): userSignStatisticEn.SessionIdList;
                    }
                }

                #endregion

                #region 场次
                foreach (var item in sessionD)
                {
                    var signEnList = signList.FindAll(x => x.MallID == item.MallID && x.PromotionID == item.PromotionID && x.SessionID == item.ID && x.AuditStatus != AuditStatus.AuditNo);
                    sessionModel = new ChoiceSessionModel();
                    sessionModel.SessionEndTime = item.SessionEndTime;
                    sessionModel.Name = item.Name;
                    sessionModel.SessionID = item.ID;
                    sessionModel.SessionStartTime = item.SessionStartTime;
                    sessionModel.SessionDate = sessionD.Key;
                    sessionModel.IsHasRemainCount = item.RemainCount > 0 ? true : false;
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
                    if (signEnList != null && signEnList.Count > 0)
                    {
                        // 还可以报名次数 等于 
                        var userCanSignCount = maxSessionSignCount - signEnList.Count;
                        if (userCanSignCount >= item.RemainCount)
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
                            if (sessionModel.StoreRemaindCount > signLimitCount)
                            {
                                sessionModel.StoreRemaindCount = signLimitCount;
                            }
                        }
                        if (sessionModel.StoreRemaindCount < 1)
                        {
                            sessionModel.IsDisplaySuccess = 1;
                        }
                        if (sessionModel.IsDisplaySuccess == 0)
                        {
                            // 判断场次是否结束了
                            if (item.SessionEndTime < DateTime.Now)
                            {
                                sessionModel.IsDisplaySuccess = 1;
                            }
                        }
                        if (version < 2 && signEnList.Count == 1)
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
                        if (maxSessionSignCount > item.RemainCount)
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
                        if (item.RemainCount > 0)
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

        #endregion

        #region 日期转int 比如2025-12-17 变更为20251217

        private int ChangeDataInt(DateTime time)
        {
            return int.Parse(time.ToString("yyyyMMdd"));
        }

        #endregion

        #region 获取周几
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
    }
}
