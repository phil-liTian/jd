using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 循环周期场次生成
    /// </summary>
    public class ActivityCycleService
    {
        #region 仓储与构造
        private readonly ActivityRepo activityRepo;
        private readonly ActivityCycleSessionRepo activityCycleSessionRepo;
        private readonly PromotionSessionRepo promotionSessionRepo;

        public ActivityCycleService(ActivityRepo activityRepo, ActivityCycleSessionRepo activityCycleSessionRepo, 
            PromotionSessionRepo promotionSessionRepo)
        {
            this.activityRepo = activityRepo;
            this.activityCycleSessionRepo = activityCycleSessionRepo;
            this.promotionSessionRepo = promotionSessionRepo;
        }
        #endregion


        #region 每周周日 23:55至周一00:05 执行重置多场次周期库存数据
        public async Task<ResponseModel> ResetCycleSession(int environmentType = 2)
        {
            var result = new ResponseModel();
            var datetime = DateTime.Now;
            if (environmentType == 2)
            {
                // 每周周日 23:50至周一00:00 执行重置多场次周期库存数据
                if (datetime.DayOfWeek == DayOfWeek.Sunday && datetime.Hour == 23 && datetime.Minute >= 50)
                {
                    return await OperateCycleSession(environmentType);
                }
                else
                {
                    result.Code = 2;
                    result.Message = $"重置多场次周期场次不在执行时间内【周日23:50:00 至 23:59:59】{datetime.ToString("yyyy-MM-dd HH:mm:ss")}";
                    return result;
                }
            }
            else
            {
                return await OperateCycleSession(environmentType);
            }
        }
        #endregion

        #region 根据循环周期生成场次数据
        private async Task<ResponseModel> OperateCycleSession(int environmentType = 2)
        {
            var result = new ResponseModel();
            var actList = await activityRepo.GetCycleSessionActivityList();
            if (actList == null || actList.Count == 0)
            {
                return result;
            }
            #region 获取生成数据的周一日期
            var startDayDate = Convert.ToDateTime("1970-01-01");
            var currentTime = DateTime.Now;
            var startDate = DateTime.Now;
            if(currentTime.DayOfWeek == DayOfWeek.Sunday)
            {
                startDate = currentTime.AddDays(1).Date;
            }
            else if(currentTime.DayOfWeek == DayOfWeek.Monday)
            {
                startDate = currentTime.Date;
            }
            else
            {
                /*if (environmentType == 2)
                    return result;
                else
                    startDate = currentTime.AddDays(1).Date;*/
                return result;
            }
            #endregion

            // 循环所有多场次周期循环的活动
            foreach (var act in actList)
            {
                // 1、查询出所有多场次周期循环的场次数据
                var sessionCycleList = await promotionSessionRepo.GetNormalSessionList(actID: act.ID);
                if(sessionCycleList != null && sessionCycleList.Count > 0)
                {
                    foreach(var item in sessionCycleList)
                    {
                        // 2、把现有的多场次周期循环的场次数据改为不可用 并回退剩余的库存
                        var setCycleItem = await promotionSessionRepo.SetDisabledResetRemaindCount(id: item.ID, actID: act.ID, remaindCount: item.RemainCount);
                        if(setCycleItem != null && setCycleItem.ID > 0)
                        {
                            await activityCycleSessionRepo.PlusRemaindCount(cycleID:item.CycleSessionID,count:item.RemainCount);
                        }
                    }
                }
                // 3、查询活动下周期循环场次数据
                var cycleSessionList = await activityCycleSessionRepo.GetCycleSessionListByActID(actID: act.ID, mallID: act.MallID);
                // 4、根据 活动多场次周期 生成报名的场次数据
                await GenerateSessions(activityCycleSessions: cycleSessionList, startDate: startDate);
            }
            return result;
        }
        #endregion

        #region 根据周期场次生成场次数据
        private async Task<ResponseModel> GenerateSessions(List<ActivityCycleSession> activityCycleSessions,DateTime startDate)
        {
            var result = new ResponseModel();
            var list = new List<PromotionSession>();
            foreach (var item in activityCycleSessions)
            {
                /*  var sessions = await GenerateSessionByCycle(item,startDate);
                  if (sessions != null && sessions.Count > 0)
                      list.AddRange(sessions);*/
                await GenerateSessionByCycle(item, startDate);
            }
            //await promotionSessionRepo.AddSessionList(list);
            return result;
        }
        #endregion

        #region 根据周期场次的周期生成场次
        private async Task GenerateSessionByCycle(ActivityCycleSession activityCycleSession, DateTime startDate)
        {
            try
            {
                //var sessions = new List<PromotionSession>();
                if (activityCycleSession.WeekList != null && activityCycleSession.WeekList.Count > 0)
                {
                    for (var i = 0; i < activityCycleSession.WeekList.Count; i++)
                    {
                        var weekDay = activityCycleSession.WeekList[i];

                        //sessions.Add(await GenerateSession(activityCycleSession, startDate, weekDay, 0, "定时生成"));
                        await GenerateSession(activityCycleSession, startDate, weekDay, 0, "定时生成");
                    }
                }
            }
            catch
            {

            }
            //return sessions;
        }
        #endregion

        #region 拼接场次数据

        private async Task GenerateSession(ActivityCycleSession cycleSession, DateTime startDate, int weekDay, long userID,string userName)
        {
            try
            {
                var singleCount = 0;
                // 减少循环周期的剩余库存 用于增加场次库存
                var reduceCycleSessionEn = await activityCycleSessionRepo.ReduceRemaindCount(cycleID: cycleSession.ID, count: cycleSession.SingleCount);
                if (reduceCycleSessionEn != null && reduceCycleSessionEn.ID > 0)
                {
                    //减少成功了
                    singleCount = cycleSession.SingleCount;
                }
                else
                {
                    // 减少失败了，说明库存不足了，查询剩余库存
                    var getReduceCycleSessionEn = await activityCycleSessionRepo.GetByID(cycleID: cycleSession.ID);
                    if (getReduceCycleSessionEn != null && getReduceCycleSessionEn.ID > 0)
                    {
                        if (getReduceCycleSessionEn.RemainCount <= getReduceCycleSessionEn.SingleCount)
                        {
                            reduceCycleSessionEn = await activityCycleSessionRepo.ReduceRemaindCount(cycleID: cycleSession.ID, count: getReduceCycleSessionEn.RemainCount);
                            if (reduceCycleSessionEn != null)
                            {
                                //减少成功了
                                singleCount = getReduceCycleSessionEn.RemainCount;
                            }
                        }
                        else
                        {
                            reduceCycleSessionEn = await activityCycleSessionRepo.ReduceRemaindCount(cycleID: cycleSession.ID, count: getReduceCycleSessionEn.SingleCount);
                            if (reduceCycleSessionEn != null)
                            {
                                //减少成功了
                                singleCount = getReduceCycleSessionEn.SingleCount;
                            }
                            else
                            {
                                // 失败则退出
                                return;
                            }
                        }
                    }
                    else
                    {
                        // 没查到 退出
                        return;
                    }
                }

                DateTime sessionStartDate = startDate.AddDays(weekDay - 1);
                DateTime sessionEndDate = startDate.AddDays(weekDay - 1);
                DateTime sessionStartTime = GetSessionDateTime(startDate, weekDay - 1, cycleSession.SessionTime);
                DateTime sessionEndTime = GetSessionDateTime(startDate, weekDay - 1, cycleSession.SessionTime, false);
                DateTime enterStartTime = GetSessionDateTime(startDate, weekDay - 1, cycleSession.EnterTime);
                DateTime enterEndTime = GetSessionDateTime(startDate, weekDay - 1, cycleSession.EnterTime, false);
                var session = new PromotionSession()
                {
                    Name = cycleSession.Name,
                    MallID = cycleSession.MallID,
                    MallName = cycleSession.MallName,
                    PromotionID = cycleSession.PromotionID,
                    PromotionName = cycleSession.PromotionName,
                    SessionStartDate = sessionStartDate,
                    SessionEndDate = sessionEndDate,
                    SessionStartTime = sessionStartTime,
                    SessionEndTime = sessionEndTime,
                    EnterStartTime = enterStartTime,
                    EnterEndTime = enterEndTime,
                    TotalCount = singleCount,
                    RemainCount = singleCount,
                    IsMultiSession = true,
                    SessionType = Mc.Mall.Enum.PromotionSessionType.Multi,
                    IsDel = false,
                    IsPreDel = false,
                    IsPreEdit = false,
                    ChangeCount = 0,
                    CreateTime = DateTime.Now,
                    CreatorID = userID,
                    Creator = userName,
                    UpdateTime = DateTime.Now,
                    UpdatorID = userID,
                    Updator = userName,
                    Desc = "",
                    IsCycleSession = true,
                    CycleSessionID = cycleSession.ID,
                    WeekDay = weekDay,
                    UseCount = 0,
                    IsExpire = false,
                    SessionTime = cycleSession.SessionTime,
                    EnterTime = cycleSession.EnterTime
                };
                await promotionSessionRepo.InsertAsync(session);
            }
            catch { }
        }

        #endregion

        #region 获取时间
        private DateTime GetSessionDateTime(DateTime startDate,int addDay,string time,bool isGetStartTime = true)
        {
            var hour = 0;
            var minute = 0;
            if (isGetStartTime)
            {
                hour = Convert.ToInt32(time.Split('~')[0].Split(':')[0]);
                minute = Convert.ToInt32(time.Split('~')[0].Split(':')[1]);
            }
            else
            {
                hour = Convert.ToInt32(time.Split('~')[1].Split(':')[0]);
                minute = Convert.ToInt32(time.Split('~')[1].Split(':')[1]);
            }
            return startDate.AddDays(addDay).AddHours(hour).AddMinutes(minute);
        }
        #endregion

    }
}
