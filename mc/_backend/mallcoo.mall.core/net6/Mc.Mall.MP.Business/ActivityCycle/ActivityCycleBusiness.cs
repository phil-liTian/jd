using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Activity;

using RabbitMQ.Client.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.ActivityCycle
{
    /// <summary>
    /// 多场次周期性
    /// </summary>
    public class ActivityCycleBusiness
    {
        #region 仓储
        /// <summary>
        /// 多场次周期场次
        /// </summary>
        private static ActivityCycleSessionRepository activityCycleSessionRep
        {
            get
            {
                return RepositoryContainer.Resolve<ActivityCycleSessionRepository>();
            }
        }
        /// <summary>
        /// 活动
        /// </summary>
        private static PromotionRepo activityRep
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        /// <summary>
        /// 活动场次
        /// </summary>
        private static PromotionSessionRepo activitySessionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionSessionRepo>();
            }
        }

        #endregion

        #region 活动状态从冻结变为正常时  
        /// <summary>
        /// 活动冻结变为正常时处理
        /// </summary>
        /// <param name="activityEn"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static async Task OperateSession(Promotion activityEn, long userID, string userName)
        {
            var dayOfWeek = DateTime.Now.DayOfWeek.ToString("D");
            int week = Convert.ToInt32(dayOfWeek);
            if (dayOfWeek.Equals("0"))
            {
                week = 7;
            }
            // 下周周一的零时
            var nextMondayDate = DateTime.Now.Date.AddDays(7 - week + 1);
            // 当周周一
            var currentMondayDate = nextMondayDate.AddDays(-7);
            // 如果活动的开始时间与报名时间都是在下一周，则无须处理循环场次数据
            if (!(activityEn.StartTime.Date >= nextMondayDate && activityEn.SignStartTime.Value.Date >=nextMondayDate))
            {
                // 查询周期
                var sessionCycleList = await activityCycleSessionRep.GetSessionListByActivityID(mallId: activityEn.MallID, activityID: activityEn.ID);
                // 查询已经分好的有效的周期场次数据
                var sessionAllList = await activitySessionRepo.GetCycleListByActID(actID: activityEn.ID);
                var sessionList = new List<PromotionSession>();
                if(sessionAllList !=null && sessionAllList.Count > 0)
                {
                    sessionList = sessionAllList.FindAll(x => x.EnterStartTime >= currentMondayDate);
                    var overdueList = sessionAllList.FindAll(x => x.EnterStartTime < currentMondayDate);
                    if(overdueList != null && overdueList.Count > 0)
                    {
                        //周期任务未执行的 补救 退库存
                        await RemedyCycle(sessions: overdueList, userID: userID, userName: userName);
                    }
                }

                if (sessionList != null && sessionList.Count > 0)
                {
                    // 已存在周期保存的场次数据  由于删除周期循环场次时也会删除对应生成的报名场次，所以记录是都能查询到的
                    foreach(var cycleItem in sessionCycleList)
                    {
                        for (var i = 0; i < cycleItem.WeekList.Count; i++)
                        {
                            var opWeekDay = cycleItem.WeekList[i];
                            if (opWeekDay >= week)
                            {
                                var findSession = sessionList.Find(x => x.CycleSessionID == cycleItem.ID && x.WeekDay == opWeekDay &&
                                                                   x.SessionTime.Equals(cycleItem.SessionTime) && x.EnterTime.Equals(cycleItem.EnterTime));
                                if (findSession != null && findSession.ID > 0)
                                {
                                    if (findSession.TotalCount != cycleItem.SingleCount)
                                    {
                                        #region 名额不一样时
                                        // 修改数据 只能是修改场次名额  表示循环周期的单场次与场次总额不一致  有修改
                                        var opCount = cycleItem.SingleCount - findSession.TotalCount;
                                        if(opCount> 0)
                                        {
                                            // 增加了 减少循环周期的剩余
                                            var useItem = await activityCycleSessionRep.UseCycleSessionTotalCount(id: cycleItem.ID, useCount: opCount);
                                            if(useItem != null && useItem.ID > 0)
                                            {
                                                cycleItem.RemainCount = useItem.RemainCount; // 使用后名额更新
                                                await activitySessionRepo.ModifyCycleCount(id: findSession.ID, mcount: opCount);
                                            }
                                            else
                                            {
                                                if (cycleItem.RemainCount > 0)
                                                {
                                                    //减少失败说明是名额不够了 得到剩余名额
                                                    useItem = await activityCycleSessionRep.UseCycleSessionTotalCount(id: cycleItem.ID, useCount: cycleItem.RemainCount);
                                                    if (useItem != null && useItem.ID > 0)
                                                    {
                                                        await activitySessionRepo.ModifyCycleCount(id: findSession.ID, mcount: cycleItem.RemainCount);
                                                        cycleItem.RemainCount = useItem.RemainCount; // 使用后名额更新
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            //减少了  需要回退库存 // 需要归还的名额
                                            var resetCount = -opCount;
                                            if(findSession.RemainCount < resetCount)
                                            {
                                                resetCount = findSession.RemainCount;
                                            }
                                            if (resetCount > 0)
                                            {
                                                var reduceSessionEn = await activitySessionRepo.ModifyCycleCount(id: findSession.ID, mcount: -resetCount);
                                                if (reduceSessionEn != null && reduceSessionEn.ID > 0)
                                                {
                                                    var useItem = await activityCycleSessionRep.ResetUseCycleSessionTotalCount(id: cycleItem.ID, useCount: resetCount);
                                                    if (useItem != null && useItem.ID > 0)
                                                    {
                                                        cycleItem.RemainCount = useItem.RemainCount; // 回退后名额更新
                                                    }
                                                }
                                            }
                                        }
                                        #endregion
                                    }
                                }
                                else
                                {
                                   var tupleItem = await DeclareActSession(cycleSession: cycleItem, weekDay: opWeekDay, dayOfWeek: week, userID: userID, userName: userName);
                                    if (tupleItem.Item2)
                                    {
                                        cycleItem.RemainCount = tupleItem.Item1.RemainCount;
                                    }
                                }

                            }
                        }
                    }
                }
                else
                {
                    // 未开始分配周期报名的场次数据
                    foreach (var session in sessionCycleList)
                    {
                        for (var i = 0;i< session.WeekList.Count;i++)
                        {
                            var opWeekDay = session.WeekList[i];
                            if (opWeekDay >= week)
                            {
                                var tupleItem = await DeclareActSession(cycleSession: session, weekDay: session.WeekList[i], dayOfWeek: week, userID: userID, userName: userName);
                                if (tupleItem.Item2)
                                {
                                    session.RemainCount = tupleItem.Item1.RemainCount;
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region 增加当周可以增加的场次数据 -- 未开始  如果离入场结束时间仅5分钟 则不生成此记录了
        /// <summary>
        /// 生成周几的数据
        /// </summary>
        /// <param name="cycleSession"></param>
        /// <param name="weekDay">生成周几的场次</param>
        /// <param name="dayOfWeek">当前时间是周几</param>
        /// <returns></returns>
        private static async Task<Tuple<ActivityCycleSession, bool>> DeclareActSession(ActivityCycleSession cycleSession, int weekDay, int dayOfWeek, long userID, string userName)
        {
            if(dayOfWeek <= weekDay)
            {
                // 如果当前周几小于等于要增加数据的周几 则 增加数据 否则不处理
               return await AddActSession(cycleSession: cycleSession, weekDay: weekDay, dayOfWeek: dayOfWeek, userID: userID, userName: userName);
            }
            return new Tuple<ActivityCycleSession, bool>(cycleSession, false);
        }

        #endregion

        #region 添加场次
        /// <summary>
        /// 添加场次
        /// </summary>
        /// <param name="cycleSession">循环周期场次</param>
        /// <param name="weekDay">需要生成周几的场次</param>
        /// <param name="dayOfWeek">当前是周几</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户名称</param>
        /// <returns></returns>
        private static async Task<Tuple<ActivityCycleSession,bool>> AddActSession(ActivityCycleSession cycleSession, int weekDay, int dayOfWeek, long userID, string userName)
        {
            var cycleTupleData = GetCycleSessionDate(weekDay: weekDay, dayOfWeek: dayOfWeek);
            if (cycleTupleData.Item1)
            {
                var cycleTupleSessionStartTime = GetCycleSessionTime(weekDay: weekDay, time: cycleSession.SessionTime, dayOfWeek: dayOfWeek);
                var cycleTupleSessionEndTime = GetCycleSessionTime(weekDay: weekDay, time: cycleSession.SessionTime, dayOfWeek: dayOfWeek, isGetStartTime: false);
                var cycleTupleSessionEnterStartTime = GetCycleSessionTime(weekDay: weekDay, time: cycleSession.EnterTime, dayOfWeek: dayOfWeek);
                var cycleTupleSessionEnterEndTime = GetCycleSessionTime(weekDay: weekDay, time: cycleSession.EnterTime, dayOfWeek: dayOfWeek, isGetStartTime: false, isEnterTime: true);
                if (cycleTupleSessionStartTime.Item1 && cycleTupleSessionEndTime.Item1 && cycleTupleSessionEnterStartTime.Item1 && cycleTupleSessionEnterEndTime.Item1)
                {
                    #region 如果不存在 则需要新增场次
                    if (cycleSession.RemainCount > 0)
                    {
                        // 查看名额
                        var opCount = cycleSession.SingleCount;
                        if (cycleSession.RemainCount < opCount)
                        {
                            opCount = cycleSession.RemainCount;
                        }
                        var useItem = await activityCycleSessionRep.UseCycleSessionTotalCount(id: cycleSession.ID, useCount: opCount);
                        if (useItem != null && useItem.ID > 0)
                        {
                            #region 增加场次
                            await activitySessionRepo.InsertAsync(new PromotionSession()
                            {
                                MallID = cycleSession.MallID,
                                MallName = cycleSession.MallName,
                                PromotionID = cycleSession.PromotionID,
                                PromotionName = cycleSession.PromotionName,
                                SessionStartDate = cycleTupleData.Item2,
                                SessionEndDate = cycleTupleData.Item2,
                                SessionStartTime = cycleTupleSessionStartTime.Item2,
                                SessionEndTime = cycleTupleSessionEndTime.Item2,
                                EnterStartTime = cycleTupleSessionEnterStartTime.Item2,
                                EnterEndTime = cycleTupleSessionEnterEndTime.Item2,
                                TotalCount = opCount,
                                RemainCount = opCount,
                                IsMultiSession = true,
                                SessionType = Enum.PromotionSessionType.Multi,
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
                            });
                            #endregion

                            return new Tuple<ActivityCycleSession, bool>(useItem,true);
                        }
                    }
                    #endregion
                }
            }
            return new Tuple<ActivityCycleSession, bool>(cycleSession, false);
        }

        #endregion

        #region 获取时间
        /// <summary>
        /// 获取时间【如果是获取入场时间的结束时间 入场结束时间小于当前时间+5分钟，则无须增加场次】
        /// </summary>
        /// <param name="weekDay">周几【7是周日】</param>
        /// <param name="time">开始结束时间字符串【HH:mm~HH:mm】</param>
        /// <param name="dayOfWeek">当前周几</param>
        /// <param name="isGetStartTime">是否开始时间</param>
        /// <returns></returns>
        private static Tuple<bool, DateTime> GetCycleSessionTime(int weekDay, string time, int dayOfWeek, bool isGetStartTime = true,bool isEnterTime = false)
        {
            var returnTime = DateTime.Now.Date;
            try
            {
                var hour = 0;
                var minute = 0;
                #region 获取小时与分钟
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
                #endregion
                if (dayOfWeek == 7)
                {
                    if (weekDay == 7)
                    {
                        returnTime = returnTime.AddHours(hour).AddMinutes(minute);
                        if (!isGetStartTime && isEnterTime) //如果是结束时间且小于当前时间则无须增加了
                        {
                            if (returnTime < DateTime.Now.AddMinutes(5))
                            {
                                return new Tuple<bool, DateTime>(false, returnTime);
                            }
                        }
                    }
                    else
                    {
                        return new Tuple<bool, DateTime>(false, returnTime);
                    }
                }
                else
                {
                    if (dayOfWeek <= weekDay)
                    {
                        returnTime = returnTime.AddDays(weekDay - dayOfWeek).AddHours(hour).AddMinutes(minute);
                        if (!isGetStartTime && isEnterTime)
                        {
                            // 如果是结束时间 且结束时间小于当前时间+5分钟，则直接不与增加
                            if (returnTime < DateTime.Now.AddMinutes(5))
                            {
                                return new Tuple<bool, DateTime>(false, returnTime);
                            }
                        }
                    }
                    else
                    {
                        return new Tuple<bool, DateTime>(false, returnTime);
                    }
                }
                return new Tuple<bool, DateTime>(true, returnTime);
            }
            catch
            {
                return new Tuple<bool, DateTime>(false, returnTime);
            }
        }
        #region 获取周几的日期
        /// <summary>
        /// 获取周几的日期
        /// </summary>
        /// <param name="weekDay">需要得到的周几日期</param>
        /// <param name="dayOfWeek">当前周几</param>
        /// <returns></returns>
        private static Tuple<bool, DateTime> GetCycleSessionDate(int weekDay, int dayOfWeek)
        {
            var dayTime = DateTime.Now.Date.AddDays(weekDay - dayOfWeek);
            bool isNeedGetWeek = (weekDay - dayOfWeek) >= 0;
            return new Tuple<bool, DateTime>(isNeedGetWeek, dayTime);
        }
        #endregion

        #region 补救措施
        private static async Task RemedyCycle(List<PromotionSession> sessions, long userID, string userName)
        {
            foreach (var session in sessions)
            {
              var setCycleItem = await activitySessionRepo.SetDisabledResetRemaindCount(id: session.ID, actID: session.PromotionID, remaindCount: session.RemainCount, 
                                                                                        userID: userID, userName: userName);
                if (setCycleItem != null && setCycleItem.ID > 0)
                {
                    await activityCycleSessionRep.ModifyCycleSessionRemaindCountByID(cycleSessionID: session.CycleSessionID, count: session.RemainCount);
                }
            }
        }
        #endregion

        #endregion

    }
}
