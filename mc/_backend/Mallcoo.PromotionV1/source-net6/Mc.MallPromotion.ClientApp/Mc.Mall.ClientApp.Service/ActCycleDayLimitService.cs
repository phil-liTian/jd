using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using Mc.Mall.Code;
using Mc.Mall.ClientApp.ActivityEntity;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 单日场次限制
    /// </summary>
    public class ActCycleDayLimitService
    {
        #region 单日限制
        private readonly ActCycleLimitStatisticsRepo actCycleLimitStatisticsRepo;
        public ActCycleDayLimitService(ActCycleLimitStatisticsRepo actCycleLimitStatisticsRepo)
        {
            this.actCycleLimitStatisticsRepo = actCycleLimitStatisticsRepo;
        }
        #endregion
              

        #region 查询单日判断

        public async Task<ResponseModel<List<ActDayLimitModel>>> DeclareDayLimit(Promotion activityModel,List<PromotionSession> sessionList,long userID, List<ActivitySessionV2Model> selectSessionList)
        {
            var result = new ResponseModel<List<ActDayLimitModel>>();
            // 单日的要么都填写，要么都不填写 都填写的情况下 需要去判断
            var signStaticsEnList = await actCycleLimitStatisticsRepo.GetUserDayLimitStatisticsList(userID: userID, actId: activityModel.ID);
            // 拆分报名的场次日期数据
            var signLimitSessionList = CheckDayLimitSession(sessions: sessionList, selectSessionList: selectSessionList);
            foreach (var item in signLimitSessionList)
            {
                if (item.PersionCount > activityModel.DayCyclePersionLimit.Value)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = $"单日[{item.Date}]最多可报名{activityModel.DayCyclePersionLimit.Value}人次";
                    return result;
                }
                if (item.SessionIdList.Count > activityModel.DayCycleSessionLimit.Value)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = $"单日[{item.Date}]最多可报名{activityModel.DayCycleSessionLimit.Value}场次";
                    return result;
                }
                if (signStaticsEnList != null && signStaticsEnList.Count > 0)
                {
                    var findStatics = signStaticsEnList.Find(x => x.DayStamp == item.Date);
                    if (findStatics != null)
                    {
                        if (item.PersionCount + findStatics.DayPersionCount > activityModel.DayCyclePersionLimit.Value)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = $"单日[{item.Date}]最多可报名{activityModel.DayCyclePersionLimit.Value}人次";
                            return result;
                        }
                        var totalSessionIdList = new List<long>();
                        totalSessionIdList.AddRange(item.SessionIdList);
                        if (findStatics.SessionIdList != null && findStatics.SessionIdList.Count > 0)
                        {
                            totalSessionIdList.AddRange(findStatics.SessionIdList);
                        }
                        totalSessionIdList = totalSessionIdList.Distinct().ToList();
                        if (totalSessionIdList.Count > activityModel.DayCycleSessionLimit.Value)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = $"单日[{item.Date}]最多可报名{activityModel.DayCycleSessionLimit.Value}场次次";
                            return result;
                        }
                    }
                }
            }
            result.Data = signLimitSessionList;
            return result;
        }

        #endregion

        #region 使用限制

        public async Task<List<ActDayLimitModel>> UseDayLimit(Promotion activityModel, List<PromotionSession> sessionList, long userID, List<ActivitySessionV2Model> selectSessionList)
        {
            // 拆分报名的场次日期数据
            var signLimitSessionList = CheckDayLimitSession(sessions: sessionList, selectSessionList: selectSessionList);
            // 查询活动下用户的限制记录
            var signStaticsEnList = await actCycleLimitStatisticsRepo.GetUserDayLimitStatisticsList(userID: userID, actId: activityModel.ID);
            foreach (var item in signLimitSessionList)
            {
                if (signStaticsEnList != null && signStaticsEnList.Count > 0)
                {
                    var findStatics = signStaticsEnList.Find(x => x.DayStamp == item.Date);
                    if (findStatics != null)
                    {
                        //var persionQuantity = findStatics.DayPersionCount + item.PersionCount; // 这是总人数，实际是加了多少
                        findStatics.SessionIdList.AddRange(item.SessionIdList);
                        var sessionIdList = findStatics.SessionIdList.Distinct().ToList();
                        await actCycleLimitStatisticsRepo.UseCycleLimit(findStatics.ID, item.PersionCount, sessionIdList.Count, findStatics.SessionIdList);
                    }
                    else
                    {
                        await actCycleLimitStatisticsRepo.InsertAsync(new ActivityEntity.ActivityCycleLimitStatistics()
                        {
                            MallID = activityModel.MallID,
                            ActID = activityModel.ID,
                            UserID = userID,
                            DayStamp = item.Date,
                            SessionDate = $"{item.Date}",
                            DayPersionCount = item.PersionCount,
                            DaySessionCount = item.SessionIdList.Count,
                            SessionIdList = item.SessionIdList
                        });
                    }
                }
                else
                {
                    await actCycleLimitStatisticsRepo.InsertAsync(new ActivityEntity.ActivityCycleLimitStatistics()
                    {
                        MallID = activityModel.MallID,
                        ActID = activityModel.ID,
                        UserID = userID,
                        DayStamp = item.Date,
                        SessionDate = $"{item.Date}",
                        DayPersionCount = item.PersionCount,
                        DaySessionCount = item.SessionIdList.Count,
                        SessionIdList = item.SessionIdList
                    });
                }

            }

            return signLimitSessionList;

        }

        #endregion

        #region 回滚限制
        public async Task RollBackDayLimit(List<ActDayLimitModel> list,long userID,long actId)
        {
            // 查询活动下用户的限制记录
            var signStaticsEnList = await actCycleLimitStatisticsRepo.GetUserDayLimitStatisticsList(userID: userID, actId: actId);


        }
        #endregion

        #region 配置
        public int ChangeDataInt(DateTime time)
        {
            return int.Parse(time.ToString("yyyyMMdd"));
        }

        private List<ActDayLimitModel> CheckDayLimitSession(List<PromotionSession> sessions, List<ActivitySessionV2Model> selectSessionList)
        {
            var list = new List<ActDayLimitModel>();
            foreach (var item in sessions)
            {
                var selectSessions = selectSessionList.FindAll(x => x.SessionID == item.ID);
                if (selectSessions == null || selectSessions.Count < 1)
                {
                    continue;
                }
                var dayStamp = ChangeDataInt(item.SessionStartDate);
                if (list.Count < 1)
                {
                    list.Add(new ActDayLimitModel()
                    {
                        Date = ChangeDataInt(item.SessionStartDate),
                        PersionCount = selectSessions.Sum(o => o.Count),
                        SessionIdList = new List<long>() { item.ID }
                    });
                }
                else
                {
                    var findEn = list.Find(x => x.Date == dayStamp);
                    if (findEn == null)
                    {
                        list.Add(new ActDayLimitModel()
                        {
                            Date = ChangeDataInt(item.SessionStartDate),
                            PersionCount = selectSessions.Sum(o => o.Count),
                            SessionIdList = new List<long>() { item.ID }
                        });
                    }
                    else
                    {
                        findEn.PersionCount += selectSessions.Sum(o => o.Count);
                        if (!findEn.SessionIdList.Contains(item.ID))
                        {
                            findEn.SessionIdList.Add(item.ID);
                        }
                    }
                }
            }
            return list;
        }
        #endregion
    }
}
