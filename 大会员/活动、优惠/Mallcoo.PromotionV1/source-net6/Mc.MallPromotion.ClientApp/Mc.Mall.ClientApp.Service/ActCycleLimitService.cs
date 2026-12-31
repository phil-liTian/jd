using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Mall.Enum;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 周期限制
    /// </summary>
    
    public class ActCycleLimitService
    {
        #region 仓储与构造
        private readonly ActCyclePersionLimitStatisticsRepo actPersionLimitRepo;
        private readonly ActCycleSessionLimitStatisticsRepo actSessionLimitRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActCycleLimitService(ActCyclePersionLimitStatisticsRepo actPersionLimitRepo, ActCycleSessionLimitStatisticsRepo actSessionLimitRepo)
        {
            this.actPersionLimitRepo = actPersionLimitRepo;
            this.actSessionLimitRepo = actSessionLimitRepo;
        }
        #endregion

        #region 查询限制

        public async Task<ActivitySubmitSignInfoResponse> DeclareLimit(Promotion activityModel, List<ActivitySessionV2Model> selectSessionList, long userID,DateTime nowTime)
        {
            var result = new ActivitySubmitSignInfoResponse();
            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
               activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit >0)
            {
                //1、每日；2、每周、4、每月
                var limitType = activityModel.CycleLimitType;
                // 场次限制 
                var sessionIDList= selectSessionList.Select(o => o.SessionID).Distinct().ToList();
                // 次数限制
                var signCount = selectSessionList.Sum(o => o.Count);
                var mess = "";
                switch(limitType)
                {
                    case 1:
                        mess = await DeclareByDay(activityModel: activityModel, sessionIdList: sessionIDList, signCount: signCount, userID: userID,nowTime: nowTime);
                        break;
                    case 2:
                        mess = await DeclareByWeek(activityModel: activityModel, sessionIdList: sessionIDList, signCount: signCount, userID: userID, nowTime: nowTime);
                        break;
                    case 4:
                        mess = await DeclareByMonth(activityModel: activityModel, sessionIdList: sessionIDList, signCount: signCount, userID: userID, nowTime: nowTime);
                        break;
                }
                if (!string.IsNullOrEmpty(mess))
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = mess;
                    return result;
                }
            }
            return result;
        }

        #endregion

        #region 使用限制
        public async Task<UsedCycleLimitModel> UseCycleLimit(Promotion activityModel, List<ActivitySessionV2Model> selectSessionList, long userID, DateTime nowTime)
        {
            var result = new UsedCycleLimitModel();
            result.IsUseSuccess = true;
            result.UsedCycleLimits = new List<UsedCycleLimit>();

            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
               activityModel.IsSignCycleLimit && activityModel.CycleLimitType > 0 && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0)
            {
                result.IsUseSuccess = false;
                // 场次限制 
                var sessionIDList = selectSessionList.Select(o => o.SessionID).Distinct().ToList();
                // 报名的总人次
                var signCount = selectSessionList.Sum(o => o.Count);
                var andNonValue = GetLimitTypeValue(activityModel.CycleLimitType); // 获取与非值
                int[] limitArr = { 1, 2, 4 }; // 限制值
                foreach(var limitValue in limitArr)
                {
                    if((andNonValue & limitValue) == 0)
                    {
                        result = await UseCycleLimitItem(activityModel: activityModel, sessionIdList: sessionIDList, signCount: signCount, userID: userID, limitType: limitValue, isUseLimit: true, selectSessionList: selectSessionList,nowTime:nowTime);
                        break;
                    }
                }
                return result;
                /*if (!result.IsUseSuccess)
                {
                    return result;
                }
                var getUseCycleList = result.UsedCycleLimits;
                foreach (var limitValue in limitArr)
                {
                    if ((andNonValue & limitValue) == limitValue)
                    {
                       result = await UseCycleLimitItem(activityModel: activityModel, sessionIdList: sessionIDList, signCount: signCount, userID: userID, limitType: limitValue, isUseLimit: false, selectSessionList: selectSessionList,nowTime:nowTime);
                        if (!result.IsUseSuccess)
                        {
                            // 回滚之前用过的
                            await ResetUse(getUseCycleList);
                            return result;
                        }
                        else
                        {
                            result.UsedCycleLimits.AddRange(result.UsedCycleLimits);
                        }
                    }
                }
                if (!result.IsUseSuccess)
                {
                    // 回滚之前用过的
                    await ResetUse(getUseCycleList);
                    return result;
                }*/
            }
            return result;
        }
        #endregion


        #region 开启限制的情况下查询用户限制
        public async Task<GetUserCycleLimitItem> GetUserCycleLimit(Promotion activityModel, long userID, int signSessionQuantity, int signQuantity,DateTime nowTime)
        {
            var model = new GetUserCycleLimitItem();
            if (activityModel.SessionType == PromotionSessionType.Multi && activityModel.IsNeedSign && activityModel.IsSignLimit.HasValue && activityModel.IsSignLimit.Value &&
              activityModel.IsSignCycleLimit && activityModel.CycleSessionLimit > 0 && activityModel.CyclePersionLimit > 0)
            {
                //1、每日；2、每周、4、每月
                var limitType = activityModel.CycleLimitType;
                var timeStamp = GetDayStamp(limitType: limitType,nowTime:nowTime);
                return await GetUserCycleLimitItem(activityModel: activityModel, userID: userID, timeStamp: timeStamp, signSessionQuantity: signSessionQuantity, signQuantity: signQuantity);
            }
            return model;
        }
        #endregion

        #region 查询场次统计
        public async Task<ActCycleSessionLimitStatistics> GetActCycleSessionListStatistics(Promotion activityModel, long userID, DateTime nowTime)
        {
            //1、每日；2、每周、4、每月
            var limitType = activityModel.CycleLimitType;
            var timeStamp = GetDayStamp(limitType: limitType,nowTime:nowTime);
            return await actSessionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: activityModel.CycleLimitType, timeStamp: timeStamp);
        }
        #endregion



        #region 私有方法

        #region 获取与非值
        private int GetLimitTypeValue(int cycleLimitType)
        {
            // 先判断使用的，然后增加未使用的 使用与或非 1、每日；2、每周、4、每月
            var totalQuantity = 7;// 1 | 2 | 4 
            return totalQuantity - cycleLimitType;
        }
        #endregion

        #region 每日限制判断
        /// <summary>
        /// 每日限制判断
        /// </summary>
        /// <param name="activityModel">活动实体</param>
        /// <param name="sessionIdList">报名的场次</param>
        /// <param name="signCount">报名的人次数量</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private async Task<string> DeclareByDay(Promotion activityModel,List<long> sessionIdList,int signCount,long userID, DateTime nowTime)
        {
            var mess = "";
            var dayStamp = GetDayStamp(limitType:1,nowTime:nowTime);
            if (sessionIdList.Count > activityModel.CycleSessionLimit)
                mess = $"每日最多可报名{activityModel.CycleSessionLimit}个场次";
            if (string.IsNullOrEmpty(mess))
            {
                if (signCount > activityModel.CyclePersionLimit)
                {
                    mess = $"每日最多可报名{activityModel.CyclePersionLimit}人次";
                }
            }
            if (!string.IsNullOrEmpty(mess))
                return mess;
            var sessionLimitEn = await actSessionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: 1,timeStamp: dayStamp);
            if (sessionLimitEn == null || sessionLimitEn.ID < 1 || sessionLimitEn.SessionIdList == null || sessionLimitEn.SessionIdList.Count == 0 || sessionLimitEn.Count < 1)
            {
                mess = "";
            }
            if (!string.IsNullOrEmpty(mess))
            {
                var intersectionIdList = sessionIdList.Intersect(sessionLimitEn.SessionIdList).ToList();
                if (intersectionIdList == null || intersectionIdList.Count < 1)
                {
                    // 没有交集
                    if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count > activityModel.CycleSessionLimit)
                    {
                        return $"每日最多可报名{activityModel.CycleSessionLimit}个场次";
                    }
                }
                else
                {
                    // 有交集 已存在的+此次报名的-交集的 就等于最终报名数量  如果 大于限制 则返回
                    if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count - intersectionIdList.Count > activityModel.CycleSessionLimit)
                    {
                        return $"每日最多可报名{activityModel.CycleSessionLimit}个场次";
                    }
                }
            }
            var persionLimtEn = await actPersionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: 1,timeStamp:dayStamp);
            if(persionLimtEn == null || persionLimtEn.ID < 1 || persionLimtEn.Count < 1)
                return mess;
            if (persionLimtEn.Count + signCount > activityModel.CyclePersionLimit)
                return $"每日最多可报名{activityModel.CyclePersionLimit}人次";

            return mess;
        }

        #endregion


        #region 每日限制时查询场次限制与人次限制数量
        /// <summary>
        /// 每日限制时查询场次限制与人次限制数量
        /// </summary>
        /// <param name="activityModel">活动</param>
        /// <param name="userID">用户ID</param>
        /// <param name="timeStamp">日期戳</param>
        /// <param name="signSessionQuantity">已报名场次</param>
        /// <param name="signQuantity">已报名数量</param>
        /// <returns></returns>
        private async Task<GetUserCycleLimitItem> GetUserCycleLimitItem(Promotion activityModel,long userID,long timeStamp,int signSessionQuantity,int signQuantity)
        {
            var sessionLimitCount = activityModel.CycleSessionLimit;
            var persionLimitCount = activityModel.CyclePersionLimit;
            // 场次限制
            if (sessionLimitCount > 0)
            {
                var sessionLimitEn = await actSessionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: activityModel.CycleLimitType, timeStamp: timeStamp);
                if (sessionLimitEn != null && sessionLimitEn.ID > 0)
                {
                    sessionLimitCount = sessionLimitCount - sessionLimitEn.Count;
                }
            }

            if (persionLimitCount > 0)
            {
                var personLimitEn = await actPersionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: activityModel.CycleLimitType, timeStamp: timeStamp);
                if (personLimitEn != null && personLimitEn.ID > 0)
                {
                    persionLimitCount = persionLimitCount - personLimitEn.Count;
                }
            }
            persionLimitCount = persionLimitCount < 0 ? 0 : persionLimitCount;
            sessionLimitCount = sessionLimitCount < 0 ? 0 : sessionLimitCount;
            return new GetUserCycleLimitItem() { PersonLimitCount = persionLimitCount, SessionLimitCount = sessionLimitCount };
        }
        #endregion


        #region 获取类型描述
        private string GetLimitTypeName(int limitType)
        {
            var typeName = "每日";
            switch (limitType)
            {
                case 2:
                    typeName = "每周";
                    break;
                case 4:
                    typeName = "每月";
                    break;
            }
            return typeName ;
        }
        #endregion

        #region 使用周期报名限制
        /// <summary>
        /// 每日使用
        /// </summary>
        /// <param name="activityModel">活动</param>
        /// <param name="sessionIdList">场次id集合</param>
        /// <param name="signCount">报名数量</param>
        /// <param name="userID">用户ID</param>
        /// <param name="limitType">类型【1、每日；2、每周、4、每月】</param>
        /// <param name="isUseLimit">是否使用限制【】</param>
        /// <returns></returns>
        private async Task<UsedCycleLimitModel> UseCycleLimitItem(Promotion activityModel, List<long> sessionIdList, int signCount, long userID,int limitType, List<ActivitySessionV2Model> selectSessionList, DateTime nowTime, bool isUseLimit = false)
        {
            var result = new UsedCycleLimitModel();
            result.UsedCycleLimits = new List<UsedCycleLimit>();
            var dayStamp = GetDayStamp(limitType: limitType,nowTime);
            var mess = "";
            if (isUseLimit) {
                if (sessionIdList.Count > activityModel.CycleSessionLimit)
                    mess = $"{GetLimitTypeName(limitType)}最多可报名{activityModel.CycleSessionLimit}个场次";
                if (string.IsNullOrEmpty(mess))
                {
                    if (signCount > activityModel.CyclePersionLimit)
                    {
                        mess = $"{GetLimitTypeName(limitType)}最多可报名{activityModel.CyclePersionLimit}人次";
                    }
                }
                if (!string.IsNullOrEmpty(mess))
                {
                    result.IsUseSuccess = false;
                    result.Mess = mess;
                    return result;
                }
            }

            #region 场次名额限制 -- 周期报名次数的场次限制
            var useCycleLimitResult = await UseCycleSessionLimit(activityModel:activityModel,sessionIdList:sessionIdList,limitType: limitType, userID:userID,timeStamp:dayStamp,isUseLimit:isUseLimit,selectSessionList:selectSessionList);
            if (!useCycleLimitResult.IsUseSuccess)
            {
                return useCycleLimitResult;
            }
            result.UsedCycleLimits.AddRange(useCycleLimitResult.UsedCycleLimits);
            #endregion

            #region 场次名额限制 -- 周期报名次数的人次限制
            var usePersionLimitResult = await UseCyclePersionLimit(activityModel: activityModel, useCount: signCount, limitType: limitType, userID: userID, timeStamp: dayStamp, usedCycleLimits: useCycleLimitResult.UsedCycleLimits, isUseLimit: isUseLimit);
            if (!usePersionLimitResult.IsUseSuccess)
            {
                result.UsedCycleLimits = new List<UsedCycleLimit>();
                return usePersionLimitResult;
            }
            result.UsedCycleLimits.AddRange(usePersionLimitResult.UsedCycleLimits);
            result.IsUseSuccess = true;
            #endregion
            return result;
        }
        #endregion

        #region 使用报名限制的周期限制

        #region 周期场次

        #region 场次判断
        /// <summary>
        /// 报名次数限制 -- 周期限制
        /// </summary>
        /// <param name="activityModel"></param>
        /// <param name="sessionIdList"></param>
        /// <param name="limitType"></param>
        /// <param name="userID"></param>
        /// <param name="timeStamp"></param>
        /// <param name="isUseLimit"></param>
        /// <returns></returns>
        private async Task<UsedCycleLimitModel> UseCycleSessionLimit(Promotion activityModel, List<long> sessionIdList, int limitType, long userID,long timeStamp, List<ActivitySessionV2Model> selectSessionList, bool isUseLimit = false)
        {
            var result = new UsedCycleLimitModel();
            result.UsedCycleLimits = new List<UsedCycleLimit>();
            var sessionLimitEn = await actSessionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: limitType, timeStamp: timeStamp);
            if (sessionLimitEn == null || sessionLimitEn.ID < 1 || sessionLimitEn.SessionIdList == null || sessionLimitEn.SessionIdList.Count == 0 || sessionLimitEn.Count < 1)
            {
                if (sessionLimitEn == null || sessionLimitEn.ID < 1)
                {
                    #region 记录不存在
                    // 说明是没有记录
                    var entity = new Entity.Activity.ActCycleSessionLimitStatistics()
                    {
                        MallID = activityModel.MallID,
                        ActID = activityModel.ID,
                        LimitType = limitType,
                        UserID = userID,
                        DayStamp = timeStamp,
                        SessionIdList = sessionIdList,
                        Count = sessionIdList.Count,
                        CreateTime = DateTime.Now,
                        SessionLimitItems = new List<Entity.Activity.SessionLimitItemModel>()
                    };
                    var limitItemModels = new List<SessionLimitItemModel>();
                    foreach (var item in selectSessionList)
                    {
                        entity.SessionLimitItems.Add(new Entity.Activity.SessionLimitItemModel()
                        {
                            SessionID = item.SessionID,
                            Count = item.Count
                        });
                        limitItemModels.Add(new SessionLimitItemModel()
                        {
                            SessionID = item.SessionID,
                            Count = item.Count
                        });
                    }
                    await actSessionLimitRepo.InsertAsync(entity);
                    result.IsUseSuccess = true;
                    result.UsedCycleLimits.Add(new UsedCycleLimit()
                    {
                        LimitID = entity.ID,
                        LimitType = limitType,
                        IsSession = true,
                        UseCount = sessionIdList.Count,
                        UseSessionIdList = sessionIdList,
                        SessionLimitItems = limitItemModels
                    }) ;
                    return result;
                    #endregion
                }
                else
                {
                    #region 记录存在
                    return await UseCycleSessionLimitItem(id: sessionLimitEn.ID, useCount: sessionIdList.Count, limitCount: activityModel.CycleSessionLimit, isUseLimit: isUseLimit,
                                                      sessionIdList: sessionIdList, limitType: limitType, usedCycleLimits: result.UsedCycleLimits, selectSessionList: selectSessionList);                   
                    #endregion
                }
            }
            else
            {
                var intersectionIdList = sessionIdList.Intersect(sessionLimitEn.SessionIdList).ToList();
                if (intersectionIdList == null || intersectionIdList.Count < 1)
                {
                    // 没有交集
                    if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count > activityModel.CycleSessionLimit)
                    {
                        // 已使用数量加上报名数量超出场次
                        await ResetUse(usedCycleLimits: result.UsedCycleLimits);
                        result.IsUseSuccess = false;
                        result.Mess = $"每日最多可报名{activityModel.CycleSessionLimit}个场次";
                        return result;
                    }
                    else
                    {
                        return await UseCycleSessionLimitItem(id: sessionLimitEn.ID, useCount: sessionIdList.Count, limitCount: activityModel.CycleSessionLimit, isUseLimit: isUseLimit,
                                                          sessionIdList: sessionIdList, limitType: limitType, usedCycleLimits: result.UsedCycleLimits,selectSessionList:selectSessionList);
                       
                    }
                }
                else
                {
                    // 有交集 已存在的+此次报名的-交集的 就等于最终报名数量  如果 大于限制 则返回
                    if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count - intersectionIdList.Count > activityModel.CycleSessionLimit)
                    {
                        //return $"每日最多可报名{activityModel.CycleSessionLimit}个场次";
                        await ResetUse(usedCycleLimits: result.UsedCycleLimits);
                        result.IsUseSuccess = false;
                        result.Mess = $"每日最多可报名{activityModel.CycleSessionLimit}个场次";
                        return result;
                    }
                    else
                    {
                        return await UseCycleSessionLimitItem(id: sessionLimitEn.ID, useCount: intersectionIdList.Count, limitCount: activityModel.CycleSessionLimit, isUseLimit: isUseLimit,
                                                         sessionIdList: intersectionIdList, limitType: limitType, usedCycleLimits: result.UsedCycleLimits,selectSessionList:selectSessionList);                       
                    }
                }
            }
        }
        #endregion

        #region 场次使用
        private async Task<UsedCycleLimitModel> UseCycleSessionLimitItem(long id,int useCount,int limitCount,bool isUseLimit,List<long> sessionIdList,int limitType, List<UsedCycleLimit> usedCycleLimits, List<ActivitySessionV2Model> selectSessionList)
        {
            var result = new UsedCycleLimitModel();
            result.UsedCycleLimits = new List<UsedCycleLimit>();
            var sessionLimitEn = await actSessionLimitRepo.GetAsync(id: id, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if(sessionLimitEn == null || sessionLimitEn.ID < 1)
            {
                await ResetUse(usedCycleLimits: usedCycleLimits);
                result.IsUseSuccess = false;
                result.Mess = $"没有找到记录数据，请重试";
                return result;
            }
            var limitItemModels = new List<SessionLimitItemModel>();
            foreach (var item in selectSessionList)
            {
                limitItemModels.Add(new SessionLimitItemModel()
                {
                    SessionID = item.SessionID,
                    Count = item.Count
                });
            }
            if (sessionLimitEn.SessionLimitItems == null || sessionLimitEn.SessionLimitItems.Count < 1)
            {
                sessionLimitEn.SessionLimitItems = limitItemModels;
                useCount = limitItemModels.Select(o => o.SessionID).Distinct().ToList().Count ;
            }
            else
            {
                foreach (var item in limitItemModels)
                {
                    var findEn = sessionLimitEn.SessionLimitItems.Find(x => x.SessionID == item.SessionID);
                    if (findEn == null)
                    {
                        sessionLimitEn.SessionLimitItems.Add(item);
                    }
                    else
                    {
                        sessionLimitEn.SessionLimitItems.Remove(findEn);
                        findEn.Count = findEn.Count + item.Count;
                        sessionLimitEn.SessionLimitItems.Add(findEn);
                    }
                }
                if(isUseLimit)
                {
                    if(limitItemModels.Select(o => o.SessionID).Distinct().ToList().Count > limitCount)
                    {
                        await ResetUse(usedCycleLimits: usedCycleLimits);
                        result.IsUseSuccess = false;
                        result.Mess = $"每{(limitType == 2 ? "周" : (limitType == 4 ? "月" : "日"))}最多可报名{limitCount}个场次"; ;
                        return result;
                    }

                }

            }
            var isSuccess = await actSessionLimitRepo.PlusUseCount(id: id, useCount: useCount, limitCount: limitCount, isUseLimit: isUseLimit, limitItemModels: sessionLimitEn.SessionLimitItems);
            if (isSuccess)
            {
                result.IsUseSuccess = true;
                result.UsedCycleLimits.Add(new UsedCycleLimit()
                {
                    LimitID = id,
                    LimitType = limitType,
                    IsSession = true,
                    UseCount = sessionIdList.Count,
                    UseSessionIdList = sessionIdList,
                    SessionLimitItems = limitItemModels
                });
                return result;
            }
            else
            {
                await ResetUse(usedCycleLimits: usedCycleLimits);
                result.IsUseSuccess = false;
                result.Mess = $"每{(limitType == 2 ? "周" : (limitType == 4 ? "月" : "日"))}最多可报名{limitCount}个场次";
                return result;
            }
        }
        #endregion

        #endregion

        #region 周期人次

        #region 人次判断
        private async Task<UsedCycleLimitModel> UseCyclePersionLimit(Promotion activityModel, int useCount, int limitType, long userID, long timeStamp, List<UsedCycleLimit> usedCycleLimits, bool isUseLimit = false)
        {
            var result = new UsedCycleLimitModel();
            result.UsedCycleLimits = new List<UsedCycleLimit>();
            var persionLimitEn = await actPersionLimitRepo.GetByUserIDAndType(actID:activityModel.ID,mallID:activityModel.MallID,userId:userID,limitType:limitType,timeStamp:timeStamp);
            if(persionLimitEn == null || persionLimitEn.ID < 1 || persionLimitEn.Count < 1)
            {
                if(persionLimitEn == null || persionLimitEn.ID < 1)
                {
                    #region 记录不存在
                    // 说明是没有记录
                    var entity = new Entity.Activity.ActCyclePersionLimitStatistics()
                    {
                        MallID = activityModel.MallID,
                        ActID = activityModel.ID,
                        LimitType = limitType,
                        UserID = userID,
                        DayStamp = timeStamp,
                        Count = useCount,
                        CreateTime = DateTime.Now
                    };
                    await actPersionLimitRepo.InsertAsync(entity);
                    result.IsUseSuccess = true;
                    result.UsedCycleLimits.Add(new UsedCycleLimit()
                    {
                        LimitID = entity.ID,
                        LimitType = limitType,
                        IsSession = false,
                        UseCount = useCount,
                        UseSessionIdList = new List<long>()
                    });
                    return result;
                    #endregion
                }
                else
                {
                    #region 记录存在只是还未使用过
                    return await UseCyclePersionLimitItem(id: persionLimitEn.ID, useCount: useCount,limitCount:activityModel.CyclePersionLimit,isUseLimit:isUseLimit, limitType: limitType, usedCycleLimits: usedCycleLimits);
                    #endregion
                }
            }
            else
            {
                #region 有记录 且有使用次数 
                if(isUseLimit && (useCount + persionLimitEn.Count) > activityModel.CyclePersionLimit)
                {
                    //超出限制
                    await ResetUse(usedCycleLimits: usedCycleLimits);
                    result.IsUseSuccess = false;
                    result.Mess = $"每{(limitType == 2 ? "周" : (limitType == 4 ? "月" : "日"))}最多可报名{activityModel.CyclePersionLimit}人次";
                    return result;
                }
                else
                {
                    return await UseCyclePersionLimitItem(id: persionLimitEn.ID, useCount: useCount, limitCount: activityModel.CyclePersionLimit, isUseLimit: isUseLimit, limitType: limitType, usedCycleLimits: usedCycleLimits);
                }
                #endregion
            }
        }
        #endregion

        #region 人次的使用-有记录
        private async Task<UsedCycleLimitModel> UseCyclePersionLimitItem(long id, int useCount, int limitCount, bool isUseLimit, int limitType, List<UsedCycleLimit> usedCycleLimits)
        {
            var result = new UsedCycleLimitModel();
            result.UsedCycleLimits = new List<UsedCycleLimit>();
           var isSuccess = await actPersionLimitRepo.PlusUseCount(id: id, useCount: useCount, limitCount: limitCount, isUseLimit: isUseLimit);
            if (isSuccess)
            {
                result.IsUseSuccess = true;
                result.UsedCycleLimits.Add(new UsedCycleLimit()
                {
                    LimitID = id,
                    LimitType = limitType,
                    IsSession = false,
                    UseCount = useCount,
                    UseSessionIdList = new List<long>()
                });
                return result;
            }
            else
            {
                await ResetUse(usedCycleLimits: usedCycleLimits);
                result.IsUseSuccess = false;
                result.Mess = $"每{(limitType == 2 ? "周" : (limitType == 4 ? "月" : "日"))}最多可报名{limitCount}人次";
                return result;
            }
        }
        #endregion

        #endregion

        #endregion

        #region 回滚
        /// <summary>
        /// 回滚使用数据
        /// </summary>
        /// <param name="usedCycleLimits"></param>
        /// <returns></returns>
        public async Task ResetUse(List<UsedCycleLimit> usedCycleLimits)
        {
            if (usedCycleLimits != null && usedCycleLimits.Count > 0)
            {
                foreach (var item in usedCycleLimits)
                {
                    if (item.IsSession)
                    {
                        var getItem = await actSessionLimitRepo.GetAsync(id: item.LimitID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (getItem != null)
                        {
                            var reduceCount = item.UseCount;
                            if (getItem.Count < reduceCount)
                                reduceCount = getItem.Count;
                            var lastItemList = new List<SessionLimitItemModel>();
                            foreach(var limitItem in getItem.SessionLimitItems)
                            {
                                var getSessionLimitEn = item.SessionLimitItems.Find(x => x.SessionID == limitItem.SessionID);
                                if(getSessionLimitEn != null)
                                {
                                    if(getSessionLimitEn.Count < limitItem.Count)
                                    {
                                        lastItemList.Add(new SessionLimitItemModel()
                                        {
                                            SessionID = limitItem.SessionID,
                                            Count = limitItem.Count- getSessionLimitEn.Count
                                        });
                                    }
                                }
                                else
                                    lastItemList.Add(limitItem);
                            }
                            var sessionIdList = new List<long>();
                            if(lastItemList.Count > 0)
                                sessionIdList = lastItemList.Select(o => o.SessionID).ToList();
                            await actSessionLimitRepo.ReduceUseCount(id: item.LimitID, useCount: -reduceCount, sessionIDList: sessionIdList, limitItemModels: lastItemList);                           
                        }
                    }
                    else
                    {
                        var getItem = await actPersionLimitRepo.GetAsync(id: item.LimitID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (getItem != null)
                        {
                            var reduceCount = item.UseCount;
                            if (getItem.Count < item.UseCount)
                            {
                                reduceCount = getItem.Count;
                            }
                            await actPersionLimitRepo.PlusUseCount(id: item.LimitID, useCount: -reduceCount, limitCount: 0, isUseLimit: false);
                        }
                    }
                }
            }
        }
        #endregion

        #region 每周限制判断
        /// <summary>
        /// 每周限制判断
        /// </summary>
        /// <param name="activityModel">活动实体</param>
        /// <param name="sessionIdList">报名的场次</param>
        /// <param name="signCount">报名的人次数量</param>
        /// <returns></returns>
        private async Task<string> DeclareByWeek(Promotion activityModel, List<long> sessionIdList, int signCount, long userID, DateTime nowTime)
        {
            var weekStamp = GetDayStamp(limitType: 2, nowTime: nowTime);
            var mess = "";
            if (sessionIdList.Count > activityModel.CycleSessionLimit)
                mess = $"每周最多可报名{activityModel.CycleSessionLimit}个场次";
            if (string.IsNullOrEmpty(mess))
            {
                if (signCount > activityModel.CyclePersionLimit)
                {
                    mess = $"每周最多可报名{activityModel.CyclePersionLimit}人次";
                }
            }
            if (!string.IsNullOrEmpty(mess))
                return mess;
            var sessionLimitEn = await actSessionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: 2,timeStamp:weekStamp);
            if (sessionLimitEn == null || sessionLimitEn.ID < 1 || sessionLimitEn.SessionIdList == null || sessionLimitEn.SessionIdList.Count == 0 || sessionLimitEn.Count < 1)
                return mess;
            var intersectionIdList = sessionIdList.Intersect(sessionLimitEn.SessionIdList).ToList();
            if (intersectionIdList == null || intersectionIdList.Count < 1)
            {
                // 没有交集
                if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count > activityModel.CycleSessionLimit)
                {
                    return $"每周最多可报名{activityModel.CycleSessionLimit}个场次";
                }
            }
            else
            {
                // 有交集 已存在的+此次报名的-交集的 就等于最终报名数量  如果 大于限制 则返回
                if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count - intersectionIdList.Count > activityModel.CycleSessionLimit)
                {
                    return $"每周最多可报名{activityModel.CycleSessionLimit}个场次";
                }
            }
            var persionLimtEn = await actPersionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: 2,timeStamp:weekStamp);
            if (persionLimtEn == null || persionLimtEn.ID < 1 || persionLimtEn.Count < 1)
                return mess;
            if (persionLimtEn.Count + signCount > activityModel.CyclePersionLimit)
                return $"每周最多可报名{activityModel.CyclePersionLimit}人次";

            return mess;
        }

        #endregion

        #region 每月限制判断
        /// <summary>
        /// 每月限制判断
        /// </summary>
        /// <param name="activityModel">活动实体</param>
        /// <param name="sessionIdList">报名的场次</param>
        /// <param name="signCount">报名的人次数量</param>
        /// <returns></returns>
        private async Task<string> DeclareByMonth(Promotion activityModel, List<long> sessionIdList, int signCount, long userID, DateTime nowTime)
        {
            var monthStamp = GetDayStamp(limitType: 4, nowTime: nowTime);
            var mess = "";
            if (sessionIdList.Count > activityModel.CycleSessionLimit)
                mess = $"每月最多可报名{activityModel.CycleSessionLimit}个场次";
            if (string.IsNullOrEmpty(mess))
            {
                if (signCount > activityModel.CyclePersionLimit)
                {
                    mess = $"每月最多可报名{activityModel.CyclePersionLimit}人次";
                }
            }
            if (!string.IsNullOrEmpty(mess))
                return mess;
            var sessionLimitEn = await actSessionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: 4,timeStamp: monthStamp);
            if (sessionLimitEn == null || sessionLimitEn.ID < 1 || sessionLimitEn.SessionIdList == null || sessionLimitEn.SessionIdList.Count == 0 || sessionLimitEn.Count < 1)
                return mess;
            var intersectionIdList = sessionIdList.Intersect(sessionLimitEn.SessionIdList).ToList();
            if (intersectionIdList == null || intersectionIdList.Count < 1)
            {
                // 没有交集
                if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count > activityModel.CycleSessionLimit)
                {
                    return $"每月最多可报名{activityModel.CycleSessionLimit}个场次";
                }
            }
            else
            {
                // 有交集 已存在的+此次报名的-交集的 就等于最终报名数量  如果 大于限制 则返回
                if (sessionLimitEn.SessionIdList.Count + sessionIdList.Count - intersectionIdList.Count > activityModel.CycleSessionLimit)
                {
                    return $"每月最多可报名{activityModel.CycleSessionLimit}个场次";
                }
            }
            var persionLimtEn = await actPersionLimitRepo.GetByUserIDAndType(actID: activityModel.ID, mallID: activityModel.MallID, userId: userID, limitType: 4,timeStamp: monthStamp);
            if (persionLimtEn == null || persionLimtEn.ID < 1 || persionLimtEn.Count < 1)
                return mess;
            if (persionLimtEn.Count + signCount > activityModel.CyclePersionLimit)
                return $"每月最多可报名{activityModel.CyclePersionLimit}人次";

            return mess;
        }

        #endregion

        #region 获取相隔天数
        /// <summary>
        /// 获取相隔天数【每日:按当天；每周：按每周一；每月：按每月1号】
        /// </summary>
        /// <param name="limitType">类型【1、每日；2、每周；4、每月】</param>
        /// <returns></returns>
        private long GetDayStamp(int limitType, DateTime nowTime)
        {
            var startDate = DateTime.Parse("1970-01-01");
            var endDate = DateTime.Now.Date;
            switch(limitType)
            {
                case 2:
                    endDate = GetDayOfWeekDate();
                    break;
                case 4:
                    endDate = GetDayOfMonthDay();
                    break;
                default:
                    endDate = DateTime.Now.Date;
                    break;
            }
            return (endDate - startDate).Days;
        }
        #endregion

        #region 获取当周周一的日期
        private DateTime GetDayOfWeekDate() 
        {
            var today = DateTime.Today;
            DayOfWeek currentDay = today.DayOfWeek;
            int daysToSubtract = ((int)currentDay - (int)DayOfWeek.Monday + 7) % 7;
            return today.AddDays(-daysToSubtract);
        }
        #endregion

        #region 获取当月1号日期
        private DateTime GetDayOfMonthDay()
        {
            var today = DateTime.Today;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            return firstDayOfMonth;
        }
        #endregion

        #endregion

    }
}
