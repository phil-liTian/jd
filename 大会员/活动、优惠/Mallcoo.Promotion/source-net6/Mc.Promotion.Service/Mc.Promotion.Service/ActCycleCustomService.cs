using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Mall.Enum;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using MongoDB.Driver;
using ActEntity = Mc.Promotion.ActivityEntity.Promotion;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 活动多场次周期循环自定义周期
    /// </summary>
    public class ActCycleCustomService
    {
        #region 构造
        private readonly ActivityRepo activityRepo;
        private readonly ActivityCycleSessionRepo activityCycleSessionRep;
        private readonly PromotionSessionRepo activitySessionRepo;
        private readonly ActivityCycleAutoRecordRepo activityCycleAutoRecordRepo;
        public ActCycleCustomService(ActivityRepo activityRepo, ActivityCycleSessionRepo activityCycleSessionRep, PromotionSessionRepo activitySessionRepo, 
            ActivityCycleAutoRecordRepo activityCycleAutoRecordRepo)
        {
            this.activityRepo = activityRepo;
            this.activityCycleSessionRep = activityCycleSessionRep;
            this.activitySessionRepo = activitySessionRepo;
            this.activityCycleAutoRecordRepo = activityCycleAutoRecordRepo;
        }
        #endregion

        #region 重置周期循环多场次
        public async Task<ResponseModel> ResetCycleSession()
        {
            var result = new ResponseModel();
            var datetime = DateTime.Now;
            if (datetime.Hour == 23 && datetime.Minute >= 50)
            {
                await Execute();
                return result;
            }
            result.Message = $"重置多场次周期场次不在执行时间内【每天23:50:00 至 23:59:59】{datetime.ToString("yyyy-MM-dd HH:mm:ss")}";
            return result;
        }
        #endregion

        #region 执行重置
        private async Task Execute()
        {
            var actList = await GetPromotions();
            if(actList!= null && actList.Count > 0)
            {
                foreach(var item in actList)
                {
                    await ExecuteAct(activityEn: item);
                }
            }
        }
        #endregion

        #region 执行某一条活动
        /// <summary>
        /// 执行某一条活动
        /// </summary>
        /// <param name="activityEn"></param>
        /// <returns></returns>
        private async Task ExecuteAct(ActEntity activityEn)
        {
            if (!(activityEn.UsedForType == PromotionUsedForType.Activity && activityEn.IsNeedSign && activityEn.IsMultiSession &&
                        activityEn.SessionType == PromotionSessionType.Multi && activityEn.MultiSessionType == 1))
            {
                return;
            }
            // 生成多少天
            var maxDay = activityEn.TimeStamp;
            // 获取生成数据的最后一天
            var maxDate = DateTime.Now.Date.AddDays(maxDay + 2); // 取最大时间+1天的零时 等于需要小于这个时间 // 由于是23:53执行任务，所以增加了一天
            var minDate = activityEn.StartTime.Date; // 按活动开始时间
            if (!(activityEn.StartTime >= maxDate && activityEn.SignStartTime.HasValue && activityEn.SignStartTime.Value >= maxDate))
            {
                if (maxDate > activityEn.EndTime)
                {
                    maxDate = activityEn.EndTime.Date.AddDays(1);//结束时间下一天的凌晨
                }
                if (activityEn.SignStartTime.Value < activityEn.StartTime)
                {
                    // 如果报名开始时间大于活动开始时间 生成场次按报名开始时间
                    minDate = activityEn.SignStartTime.Value.Date;
                }
                await ExecuteCycleSession(activityEn: activityEn, maxTime: maxDate, minTime: minDate, userID: 0, userName: "周期任务");
            }

        }
        #endregion

        #region 任务生成内部使用

        #region 根据周期配置执行更新场次

        private async Task ExecuteCycleSession(ActEntity activityEn, DateTime maxTime, DateTime minTime, long userID, string userName)
        {
            // 查询活动下现在有效的循环场次数据
            var sessionCycleList = await activityCycleSessionRep.GetCycleSessionListByActID(mallID: activityEn.MallID, actID: activityEn.ID);
            // 查询已经分好的有效的周期场次数据
            var sessionAllList = await activitySessionRepo.GetCycleListByActID(actID: activityEn.ID);
            if (sessionCycleList == null || sessionCycleList.Count < 1)
                return;
            var effectSessionList = await GetNormalSessionList(activityEn:activityEn, allSessionList: sessionAllList, userID: userID, userName: userName);
            await CycleData(activityEn:activityEn, maxTime: maxTime, minTime: minTime, sessionCycleList: sessionCycleList, effectSessionList: effectSessionList, userID: userID, userName: userName);
        }

        #endregion

        #region 日期循环
        private async Task CycleData(ActEntity activityEn, DateTime maxTime, DateTime minTime, List<ActivityCycleSession> sessionCycleList, List<PromotionSession> effectSessionList, long userID, string userName)
        {
            var operateSessionList = new List<PromotionSession>();
            var currentData = DateTime.Now.Date;
            var maxIndex = (maxTime - currentData).Days;
            if (maxIndex < 1) return;
            for (var i = 0; i < maxIndex; i++)
            {
                // 生成场次得日期
                var dateItem = currentData.AddDays(i);
                if (minTime > dateItem)
                {
                    continue;
                }
                if(dateItem < activityEn.StartTime.Date)
                {
                    continue;
                }
                var opSessions = await ExecuteDay(executeTime: dateItem, sessionCycleList: sessionCycleList, effectSessionList: effectSessionList, userID: userID, userName: userName);
                if (opSessions != null && opSessions.Count > 0)
                {
                    operateSessionList.AddRange(opSessions);
                }
            }
            // 对操作过的 与 实际查询出来的对比，如果是没有操作过的 则回滚库存剩余库存
            if (operateSessionList != null && operateSessionList.Count > 0 && effectSessionList != null && effectSessionList.Count > 0)
            {
                await OperateExceptSession(effectSessionList: effectSessionList, operateSessionList: operateSessionList, userID: userID, userName: userName);
            }
        }
        #endregion

        #region 对这一天的数据进行处理
        private async Task<List<PromotionSession>> ExecuteDay(DateTime executeTime, List<ActivityCycleSession> sessionCycleList, List<PromotionSession> effectSessionList, long userID, string userName)
        {
            var operateSessionList = new List<PromotionSession>();
            var dayOfWeek = GetDayWeek(executeTime);
            var timeStamp = GetDayTimeStamp(executeTime); //间隔天数
            // 找到有这一天的循环周期数据
            var searchCycleList = sessionCycleList.FindAll(x => x.WeekList.Contains(dayOfWeek));
            if (searchCycleList != null && searchCycleList.Count > 0)
            {
                if (effectSessionList != null && effectSessionList.Count > 0)
                {
                    var operateEffectSessionList = effectSessionList.FindAll(x => x.DayTimeStamp == timeStamp && x.WeekDay == dayOfWeek);
                    if (operateEffectSessionList != null && operateEffectSessionList.Count > 0)
                    {
                        foreach (var cycleItem in searchCycleList)
                        {
                            var opSessions = await GetSessionByContrastCycleSession(executeTime: executeTime,effectSessionList: operateEffectSessionList, cycleItem: cycleItem, weekDay: dayOfWeek, timeStamp: timeStamp, userID: userID, userName: userName);
                            if (opSessions != null && opSessions.Count > 0)
                            {
                                operateSessionList.AddRange(opSessions);
                            }
                        }
                    }
                    else
                    {
                        // 直接生成场次数据
                        await GenerateNewSessionByDayOfCycle(sessionCycleList: searchCycleList, executeTime: executeTime, weekDay: dayOfWeek, timeStamp: timeStamp, userID: userID, userName: userName);
                    }
                }
                else
                {
                    // 直接生成场次数据
                    await GenerateNewSessionByDayOfCycle(sessionCycleList: searchCycleList, executeTime: executeTime, weekDay: dayOfWeek, timeStamp: timeStamp, userID: userID, userName: userName);
                }
            }
            return operateSessionList;
        }
        #endregion

        #region 循环生成新的场次
        /// <summary>
        /// 循环生成新的场次
        /// </summary>
        /// <param name="sessionCycleList">周期数据</param>
        /// <param name="executeTime"></param>
        /// <param name="weekDay"></param>
        /// <param name="timeStamp"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private async Task GenerateNewSessionByDayOfCycle(List<ActivityCycleSession> sessionCycleList, DateTime executeTime, int weekDay, int timeStamp, long userID, string userName)
        {
            foreach (var cycleItem in sessionCycleList)
            {
                if(!cycleItem.WeekList.Contains(weekDay)) 
                    continue;
                await GenerateNewSessionByDay(executeTime: executeTime, weekDay: weekDay, timeStamp: timeStamp, cycleItem: cycleItem, userID: userID, userName: userName);
            }
        }

        /// <summary>
        /// 单个
        /// </summary>
        /// <param name="cycleItem"></param>
        /// <param name="executeTime"></param>
        /// <param name="weekDay"></param>
        /// <param name="timeStamp"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private async Task GenerateNewSessionByDayOfCycleOne(ActivityCycleSession cycleItem, DateTime executeTime, int weekDay, int timeStamp, long userID, string userName)
        {
            if (cycleItem.WeekList.Contains(weekDay))
                await GenerateNewSessionByDay(executeTime: executeTime, weekDay: weekDay, timeStamp: timeStamp, cycleItem: cycleItem, userID: userID, userName: userName);
        }
        #endregion

        #region 生成这天新的数据
        /// <summary>
        /// 生成这天新的数据
        /// </summary>
        /// <param name="executeTime">日期</param>
        /// <param name="weekDay">周几</param>
        /// <param name="timeStamp">日期戳</param>
        /// <param name="cycleItem">周期场次</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户名称</param>
        /// <returns></returns>
        private async Task GenerateNewSessionByDay(DateTime executeTime, int weekDay, int timeStamp, ActivityCycleSession cycleItem, long userID, string userName)
        {
            cycleItem = await activityCycleSessionRep.GetNewByID(actCycleID: cycleItem.ID);
            var cycleTupleSessionStartTime = GetSessionTime(executeTime: executeTime, timeString: cycleItem.SessionTime);
            var cycleTupleSessionEndTime = GetSessionTime(executeTime: executeTime, timeString: cycleItem.SessionTime, isGetStartTime: false);
            var cycleTupleSessionEnterStartTime = GetSessionTime(executeTime: executeTime, timeString: cycleItem.EnterTime);
            var cycleTupleSessionEnterEndTime = GetSessionTime(executeTime: executeTime, timeString: cycleItem.EnterTime, isGetStartTime: false);
            if (cycleTupleSessionStartTime.Item1 && cycleTupleSessionEndTime.Item1 && cycleTupleSessionEnterStartTime.Item1 && cycleTupleSessionEnterEndTime.Item1 &&
                cycleTupleSessionEnterEndTime.Item2 > DateTime.Now.AddMinutes(8))
            {
                if (cycleItem.RemainCount > 0)
                {
                    var opCount = cycleItem.SingleCount;
                    if (cycleItem.RemainCount < opCount)
                    {
                        opCount = cycleItem.RemainCount;
                    }
                    var useItem = await activityCycleSessionRep.UseCycleSessionTotalCount(id: cycleItem.ID, useCount: opCount);
                    if (useItem != null && useItem.ID > 0)
                    {
                        #region 增加场次
                        var newSession = new PromotionSession()
                        {
                            Name = cycleItem.Name,
                            MallID = cycleItem.MallID,
                            MallName = cycleItem.MallName,
                            PromotionID = cycleItem.PromotionID,
                            PromotionName = cycleItem.PromotionName,
                            SessionStartDate = executeTime.Date,
                            SessionEndDate = executeTime.Date,
                            SessionStartTime = cycleTupleSessionStartTime.Item2,
                            SessionEndTime = cycleTupleSessionEndTime.Item2,
                            EnterStartTime = cycleTupleSessionEnterStartTime.Item2,
                            EnterEndTime = cycleTupleSessionEnterEndTime.Item2,
                            TotalCount = opCount,
                            RemainCount = opCount,
                            IsMultiSession = true,
                            SessionType = PromotionSessionType.Multi,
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
                            CycleSessionID = cycleItem.ID,
                            WeekDay = weekDay,
                            UseCount = 0,
                            IsExpire = false,
                            SessionTime = cycleItem.SessionTime,
                            EnterTime = cycleItem.EnterTime,
                            DayTimeStamp = timeStamp
                        };
                        await activitySessionRepo.InsertAsync(newSession);
                        #endregion
                        await ExecuteRecord(session: newSession, cycleSession: cycleItem, userID: userID, userName: userName, operateType: 1, count: opCount);
                    }
                }
            }
        }
        #endregion

        #region 生成场次的时间【入场开始、入场结束；场次开始、场次结束】
        /// <summary>
        /// 生成场次的时间【入场开始、入场结束；场次开始、场次结束】
        /// </summary>
        /// <param name="executeTime">生成的时间</param>
        /// <param name="timeString">开始结束时间字符串【格式：HH:mm~HH:mm】</param>
        /// <param name="isGetStartTime">是否生成开始时间【true:开始时间；false:结束时间】</param>
        /// <returns></returns>
        private Tuple<bool, DateTime> GetSessionTime(DateTime executeTime, string timeString, bool isGetStartTime = true)
        {
            try
            {
                var hour = 0;
                var minute = 0;
                #region 获取小时与分钟
                if (isGetStartTime)
                {
                    hour = Convert.ToInt32(timeString.Split('~')[0].Split(':')[0]);
                    minute = Convert.ToInt32(timeString.Split('~')[0].Split(':')[1]);
                }
                else
                {
                    hour = Convert.ToInt32(timeString.Split('~')[1].Split(':')[0]);
                    minute = Convert.ToInt32(timeString.Split('~')[1].Split(':')[1]);
                }
                #endregion

                executeTime = executeTime.Date.AddHours(hour).AddMinutes(minute);

                return new Tuple<bool, DateTime>(true, executeTime);
            }
            catch
            {
                return new Tuple<bool, DateTime>(false, executeTime);
            }
        }
        #endregion

        #region 对未操作的场次回滚库存
        private async Task OperateExceptSession(List<PromotionSession> effectSessionList, List<PromotionSession> operateSessionList, long userID, string userName)
        {
            var opSessionIDList = operateSessionList.Select(o => o.ID).Distinct().ToList();
            var effectSessionIDList = effectSessionList.Select(o => o.ID).Distinct().ToList();
            var exceptSessionIDList = effectSessionIDList.Except(opSessionIDList).ToList();
            if (exceptSessionIDList != null && exceptSessionIDList.Count > 0)
            {
                var exceptSessionList = await activitySessionRepo.GetListByIds(exceptSessionIDList);
                if (exceptSessionList != null && exceptSessionList.Count > 0)
                {
                    foreach (var item in exceptSessionIDList)
                    {
                        await ExecuteReduceExceptSession(sessionID: item, userID: userID, userName: userName);
                    }
                }
            }
        }
        #endregion

        #region 执行回滚场次库存操作
        private async Task ExecuteReduceExceptSession(long sessionID, long userID, string userName)
        {
            var exceptSession = await activitySessionRepo.GetAsync(id: sessionID);
            if (exceptSession != null && exceptSession.ID > 0 && !exceptSession.IsExpire && exceptSession.CycleStatus == 0 && exceptSession.IsCycleSession && !exceptSession.IsDel
                && exceptSession.RemainCount > 0)
            {
                var reduceSessionEn = await activitySessionRepo.ModifyCycleCount(id: exceptSession.ID, mcount: -exceptSession.RemainCount);
                if (reduceSessionEn != null && reduceSessionEn.ID > 0)
                {
                    try
                    {
                        var cycleSession = await activityCycleSessionRep.GetAsync(reduceSessionEn.CycleSessionID);
                        await ExecuteRecord(session: reduceSessionEn, cycleSession: cycleSession, userID: userID, userName: userName, operateType: 4, count: exceptSession.RemainCount);
                    }
                    catch
                    {

                    }
                    await activityCycleSessionRep.ResetUseCycleSessionTotalCount(id: exceptSession.CycleSessionID, useCount: exceptSession.RemainCount);
                }
            }
        }
        #endregion

        #region 根据查询出来的场次数据逻辑处理 -- 已不能入场的回滚库存，正常的返回
        private async Task<List<PromotionSession>> GetNormalSessionList(ActEntity activityEn, List<PromotionSession> allSessionList, long userID, string userName)
        {
            if (allSessionList == null || allSessionList.Count < 1)
                return new List<PromotionSession>();
            var invalidSessionList = allSessionList.FindAll(x => x.EnterEndTime < DateTime.Now.AddMinutes(8) || x.EnterEndTime <=activityEn.StartTime || x.IsExpire); // 找到不能入场的数据，名额可以回滚
            var effectiveSessionList = allSessionList.FindAll(x => x.EnterEndTime >= DateTime.Now.AddMinutes(8) && x.EnterEndTime > activityEn.StartTime && !x.IsExpire);// 找到有效
            if (invalidSessionList != null && invalidSessionList.Count > 0)
            {
                await RemedyCycle(sessions: invalidSessionList, userID: userID, userName: userName);
            }
            if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                return effectiveSessionList;
            else
                return new List<PromotionSession>();
        }
        #endregion

        #region 对现在有效的场次与循环场次进行判断
        private async Task<List<PromotionSession>> GetSessionByContrastCycleSession(DateTime executeTime, List<PromotionSession> effectSessionList, ActivityCycleSession cycleItem, int weekDay, int timeStamp, long userID, string userName)
        {
            var list = new List<PromotionSession>();
            //兼容老数据 x.DayTimeStamp == 0
            var findSessions = effectSessionList.FindAll(x => x.CycleSessionID == cycleItem.ID && x.WeekDay == weekDay && x.SessionTime.Equals(cycleItem.SessionTime) && x.EnterTime.Equals(cycleItem.EnterTime) && x.DayTimeStamp == timeStamp);
            if (findSessions != null && findSessions.Count > 0)
            {
                //await OldDataAddNewValue(timeStampSessionList: findSessions, timeStamp: timeStamp);
                foreach (var session in findSessions)
                {
                    await ExecuteExistInSession(session: session, cycleItem: cycleItem, userID: userID, userName: userName);
                }
                return findSessions;
            }
            else
            {
                // 找不到则新增
                await GenerateNewSessionByDayOfCycleOne(cycleItem: cycleItem, executeTime: executeTime, weekDay: weekDay, timeStamp: timeStamp, userID: userID, userName: userName);
            }
            return list;
        }
        #endregion

        #region 对找到的场次与循环场次做对比操作，是否需要增减库存
        private async Task ExecuteExistInSession(PromotionSession session, ActivityCycleSession cycleItem, long userID, string userName)
        {
            session = await activitySessionRepo.GetAsync(id: session.ID, readPreference: ReadPreference.PrimaryPreferred); // 查询最新
            var newCycleItem = await activityCycleSessionRep.GetNewByID(actCycleID: cycleItem.ID);
            if (session.TotalCount != newCycleItem.SingleCount)
            {
                /// 如果设置的单个场次库存与之前生成好的不一致 则需要更改
                var opCount = newCycleItem.SingleCount - session.TotalCount; //正数-需增加场次库存；负数-需减少场次库存
                if (opCount > 0)
                {
                    await OperatePlusSession(session: session, newCycleItem: newCycleItem, opCount: opCount, userID: userID, userName: userName);
                }
                else
                {
                    await OperateReduceSession(session: session, newCycleItem: newCycleItem, opCount: opCount, userID: userID, userName: userName);
                }
            }
        }
        #endregion

        #region 对现有的场次库存做增减操作

        #region 操作增加场次库存
        private async Task OperatePlusSession(PromotionSession session, ActivityCycleSession newCycleItem, int opCount, long userID, string userName)
        {
            // 先减少周期库存，再增加场次库存
            var useItem = await activityCycleSessionRep.UseCycleSessionTotalCount(id: newCycleItem.ID, useCount: opCount);
            if (useItem != null && useItem.ID > 0)
            {
                await activitySessionRepo.ModifySessionNameCount(id: session.ID, mcount: opCount,sessionName:useItem.Name);
                await ExecuteRecord(session: session, cycleSession: newCycleItem, userID: userID, userName: userName, operateType: 2, count: opCount);
            }
            else
            {
                //减少失败了 则看周期还剩多少
                if (newCycleItem.RemainCount > 0)
                {
                    useItem = await activityCycleSessionRep.UseCycleSessionTotalCount(id: newCycleItem.ID, useCount: newCycleItem.RemainCount);
                    if (useItem != null && useItem.ID > 0)
                    {
                        await activitySessionRepo.ModifySessionNameCount(id: session.ID, mcount: newCycleItem.RemainCount, sessionName: useItem.Name);
                        await ExecuteRecord(session: session, cycleSession: useItem, userID: userID, userName: userName, operateType: 2, count: newCycleItem.RemainCount);
                    }
                }
            }
        }
        #endregion

        #region 操作减少场次库存
        /// <summary>
        /// 操作减少场次库存
        /// </summary>
        /// <param name="session"></param>
        /// <param name="newCycleItem"></param>
        /// <param name="opCount"></param>
        /// <returns></returns>
        private async Task OperateReduceSession(PromotionSession session, ActivityCycleSession newCycleItem, int opCount, long userID, string userName)
        {
            // 先看场次剩余多少，是否能减少
            if (session.RemainCount < 1)
                return;
            var resetCount = Math.Abs(opCount);
            if (session.RemainCount < resetCount)
            {
                resetCount = session.RemainCount;
            }
            if (resetCount > 0)
            {
                var reduceSessionEn = await activitySessionRepo.ModifyCycleCount(id: session.ID, mcount: -resetCount);
                if (reduceSessionEn != null && reduceSessionEn.ID > 0)
                {
                    await activityCycleSessionRep.ResetUseCycleSessionTotalCount(id: newCycleItem.ID, useCount: resetCount);
                    await ExecuteRecord(session: reduceSessionEn, cycleSession: newCycleItem, userID: userID, userName: userName, operateType: 3, count: resetCount);
                }
            }
        }
        #endregion

        #endregion

        #region 把老数据赋值新字段
        /// <summary>
        /// 把老数据赋值新字段
        /// </summary>
        /// <param name="effectSessionList"></param>
        /// <param name="timeStamp"></param>
        /// <returns></returns>
        private async Task OldDataAddNewValue(List<PromotionSession> timeStampSessionList, int timeStamp)
        {
            var getOldData = timeStampSessionList.FindAll(x => x.DayTimeStamp == 0);
            if (getOldData != null && getOldData.Count > 0)
            {
                var ids = getOldData.Select(o => o.ID).ToList();
                await activitySessionRepo.OldDataAddNewValues(ids: ids, timeStamp: timeStamp);
            }
        }
        #endregion

        #region 不能入场数据回滚库存
        private async Task RemedyCycle(List<PromotionSession> sessions, long userID, string userName)
        {
            foreach (var session in sessions)
            {
                if (session.RemainCount > 0)
                {
                    var setCycleItem = await activitySessionRepo.SetDisabledResetRemaindCount(id: session.ID, actID: session.PromotionID, remaindCount: session.RemainCount,
                                                                                              userID: userID, userName: userName);
                    if (setCycleItem != null && setCycleItem.ID > 0)
                    {
                        try
                        {
                            var cycleSession = await activityCycleSessionRep.GetAsync(session.CycleSessionID);
                            await ExecuteRecord(session: session, cycleSession: cycleSession, userID: userID, userName: userName, operateType: 4, count: session.RemainCount);
                        }
                        catch
                        {

                        }
                        await activityCycleSessionRep.ModifyCycleSessionRemaindCountByID(cycleSessionID: session.CycleSessionID, count: session.RemainCount);
                    }
                }
            }
        }
        #endregion

        #region 增加记录
        /// <summary>
        /// 增加场次变更记录
        /// </summary>
        /// <param name="session">场次</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人</param>
        /// <param name="operateType">1、初始；2、增加；3、减少；4、过期；</param>
        /// <param name="count">次数</param>
        /// <returns></returns>
        private async Task ExecuteRecord(PromotionSession session, ActivityCycleSession cycleSession, long userID, string userName, int operateType, int count)
        {
            try
            {
                var remark = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")};循环场次[{cycleSession.ID}];周期[{GetWeekNameStr(cycleSession.WeekIdStr)}];入场时间[{cycleSession.EnterTime}];场次时间[{cycleSession.SessionTime}];";
                switch (operateType)
                {
                    case 1:
                        remark += $"初始增加数量：{count}";
                        break;
                    case 2:
                        remark += $"增加数量：{count}";
                        break;
                    case 3:
                        remark += $"减少数量：{count}";
                        break;
                    case 4:
                        remark += $"过期数量：{count}";
                        break;
                }

                await activityCycleAutoRecordRepo.InsertAsync(new ActivityCycleAutoRecord()
                {
                    MallID = session.MallID,
                    ActID = session.PromotionID,
                    UserID = userID,
                    UserName = userName,
                    OperateType = operateType,
                    Count = count,
                    Remark = remark
                });
            }
            catch { }
        }
        #endregion

        #region 获取
        private string GetWeekNameStr(string weekIdStr)
        {
            if (weekIdStr.StartsWith("-"))
            {
                weekIdStr = weekIdStr.Substring(1);
            }
            var name = "";
            var arr = weekIdStr.Split('-');
            foreach (var item in arr)
            {
                name += "、" + GetWeekName(item);
            }
            if (name.IndexOf('、') == 0)
            {
                name = name.Substring(1);
            }
            return name;
        }
        private string GetWeekName(string weekId)
        {
            var weekName = "";
            switch (weekId)
            {
                case "1":
                    weekName = "周一";
                    break;
                case "2":
                    weekName = "周二";
                    break;
                case "3":
                    weekName = "周三";
                    break;
                case "4":
                    weekName = "周四";
                    break;
                case "5":
                    weekName = "周五";
                    break;
                case "6":
                    weekName = "周六";
                    break;
                case "7":
                    weekName = "周日";
                    break;
            }
            return weekName;
        }
        #endregion

        #region 查询所有有效的多场次循环活动
        /// <summary>
        /// 查询所有有效的多场次周期循环活动
        /// </summary>
        /// <returns></returns>
        private async Task<List<ActEntity>> GetPromotions()
        {
            return await activityRepo.GetNormalCycleSessionActivityList();
        }
        #endregion

        #region 日期转换是周几-周日转为7
        private int GetDayWeek(DateTime dateTime)
        {
            var dayOfWeek = dateTime.DayOfWeek.ToString("D");
            int week = Convert.ToInt32(dayOfWeek);
            if (dayOfWeek.Equals("0"))
            {
                week = 7;
            }
            return week;
        }
        #endregion

        #region 日期离19700101多少天
        private int GetDayTimeStamp(DateTime dateTime)
        {
            var startTime = DateTime.Parse("1970-01-01");
            return (int)(dateTime - startTime).TotalDays;
        }
        #endregion

        #endregion
    }
}
