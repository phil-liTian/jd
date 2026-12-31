using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Activity;
using MongoDB.Repository;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Tuan.API.ContractModel.Dto.TuanDto;

namespace Mc.Mall.MP.Business
{
    /// <summary>
    /// 活动报名限制 -- 周期限制变更
    /// </summary>

    public class ActCycleLimitBusiness
    {
        #region 仓储
        /// <summary>
        /// 用户使用周期限制记录
        /// </summary>
        private static ActCycleLimitUseRecordRepository actCycleLimitUseRecordRep
        {
            get
            {
                return RepositoryContainer.Resolve<ActCycleLimitUseRecordRepository>();
            }
        }
        /// 用户使用周期限制记录历史
        /// </summary>
        private static ActCycleLimitUseHistoryRecordRepository actCycleLimitUseHistoryRecordRep
        {
            get
            {
                return RepositoryContainer.Resolve<ActCycleLimitUseHistoryRecordRepository>();
            }
        }
        /// <summary>
        /// 场次限制
        /// </summary>
        private static ActCycleSessionLimitStatisticsRepository actCycleSessionLimitStatisticsRep
        {
            get{ return RepositoryContainer.Resolve<ActCycleSessionLimitStatisticsRepository>();}
        }
        /// <summary>
        /// 场次限制历史
        /// </summary>
        private static ActCycleSessionLimitHistoryStatisticsRepository actCycleSessionLimitHistoryStatisticsRep
        {
            get{ return RepositoryContainer.Resolve<ActCycleSessionLimitHistoryStatisticsRepository>();}
        }
        /// <summary>
        /// 人次限制
        /// </summary>
        private static ActCyclePersionLimitStatisticsRepository actCyclePersionLimitStatisticsRep
        {
            get{ return RepositoryContainer.Resolve<ActCyclePersionLimitStatisticsRepository>();}
        }
        /// <summary>
        /// 人次限制历史
        /// </summary>
        private static ActCyclePersionLimitHistoryStatisticsRepository actCyclePersionLimitHistoryStatisticsRep
        {
            get{ return RepositoryContainer.Resolve<ActCyclePersionLimitHistoryStatisticsRepository>();}
        }
        /// <summary>
        /// 限制操作记录
        /// </summary>
        private static ActCycleLimitOperateRecordRepo actCycleLimitOperateRecordRepo
        {
            get{ return RepositoryContainer.Resolve<ActCycleLimitOperateRecordRepo>();}
        }

        #endregion

        #region 清理数据
        /// <summary>
        /// 清理统计数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public static async Task ClearLimitByAct(long mallID,long actID)
        {
            await ClearPersionByAct(mallID: mallID, actID: actID);
            await ClearSessionByAct(mallID: mallID, actID: actID);
            await ClearUserRecordByAct(mallID: mallID, actID: actID);
        }
        #endregion

        #region 增加操作记录
        public static async Task AddOperateRecord(Promotion oldEn,Promotion newEn,long userID,string userName)
        {
            try
            {
                var beforeModify = "";
                if (oldEn.IsSignLimit.HasValue && oldEn.IsSignLimit.Value)
                {
                    beforeModify = $"IsSignLimit-true；IsSignCycleLimit:{oldEn.IsSignCycleLimit};CycleLimitType:{oldEn.CycleLimitType};CycleSessionLimit:{oldEn.CycleSessionLimit};CyclePersionLimit:{oldEn.CyclePersionLimit}";

                }
                else
                {
                    beforeModify = "未开启限制";
                }
                var afterModify = "";
                if (newEn.IsSignLimit.HasValue && newEn.IsSignLimit.Value)
                {
                    afterModify = $"IsSignLimit-true；IsSignCycleLimit:{newEn.IsSignCycleLimit};CycleLimitType:{newEn.CycleLimitType};CycleSessionLimit:{newEn.CycleSessionLimit};CyclePersionLimit:{newEn.CyclePersionLimit}";
                }
                else
                {
                    afterModify = "关闭限制";
                }
                var remark = $"{(oldEn.IsSignLimit.HasValue && oldEn.IsSignLimit.Value && oldEn.IsSignCycleLimit ? $"开启周期的{GetTypeString(oldEn.CycleLimitType)}限制,场次限制{oldEn.CycleSessionLimit},人次限制{oldEn.CyclePersionLimit}" : "未开启周期限制")}";

                remark += $"变更为：{(newEn.IsSignLimit.HasValue && newEn.IsSignLimit.Value && newEn.IsSignCycleLimit ? $"开启周期的{GetTypeString(newEn.CycleLimitType)}限制,场次限制{newEn.CycleSessionLimit},人次限制{newEn.CyclePersionLimit}" : "关闭启周期限制")}";

                await actCycleLimitOperateRecordRepo.InsertAsync(new Entity.Activity.ActCycleLimitOperateRecord()
                {
                    MallID = oldEn.MallID,
                    ActID = oldEn.ID,
                    OperateID = userID,
                    OperateName = userName,
                    JsonStr = beforeModify,
                    OperateJsonStr = afterModify,
                    Remark = remark,
                    CreateTime = DateTime.Now
                });
            }
            catch { }
        }
        #endregion

        #region 人次限制
        /// <summary>
        /// 人次限制
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        private static async Task ClearPersionByAct(long mallID, long actID)
        {
            try
            {
                var list = await actCyclePersionLimitStatisticsRep.GetList(mallID: mallID, actID: actID);
                if (list != null && list.Count > 0)
                {
                    var persionListHistory = new List<ActCyclePersionLimitHistoryStatistics>();
                    foreach (var item in list)
                    {
                        persionListHistory.Add(new ActCyclePersionLimitHistoryStatistics()
                        {
                            MallID = item.MallID,
                            ActID = item.ActID,
                            LimitType = item.LimitType,
                            UserID = item.UserID,
                            DayStamp = item.DayStamp,
                            Count = item.Count,
                            CreateTime = DateTime.Now
                        });
                    }
                    await actCyclePersionLimitHistoryStatisticsRep.InsertBatchAsync(persionListHistory);
                    await actCyclePersionLimitStatisticsRep.ClearList(mallID: mallID, actID: actID);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 场次限制
        /// <summary>
        /// 场次限制
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        private static async Task ClearSessionByAct(long mallID,long actID)
        {
            try
            {
                var list = await actCycleSessionLimitStatisticsRep.GetList(mallID: mallID, actID: actID);
                if (list != null && list.Count > 0)
                {
                    var sessionListHistory = new List<ActCycleSessionLimitHistoryStatistics>();
                    foreach (var item in list)
                    {
                        sessionListHistory.Add(new ActCycleSessionLimitHistoryStatistics()
                        {
                            MallID = item.MallID,
                            ActID = item.ActID,
                            LimitType = item.LimitType,
                            UserID = item.UserID,
                            DayStamp = item.DayStamp,
                            SessionIdList = item.SessionIdList,
                            SessionLimitItems = item.SessionLimitItems,
                            Count = item.Count,
                            CreateTime = DateTime.Now
                        });
                    }
                    await actCycleSessionLimitHistoryStatisticsRep.InsertBatchAsync(sessionListHistory);
                    await actCycleSessionLimitStatisticsRep.ClearList(mallID: mallID, actID: actID);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 用户周期使用记录
        /// <summary>
        /// 用户周期使用记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        private static async Task ClearUserRecordByAct(long mallID, long actID)
        {
            try
            {
                var list = await actCycleLimitUseRecordRep.GetList(mallID: mallID, actID: actID);
                if (list != null && list.Count > 0)
                {
                    var userUseListHistory = new List<ActCycleLimitUseHistoryRecord>();
                    foreach (var item in list)
                    {
                        userUseListHistory.Add(new ActCycleLimitUseHistoryRecord()
                        {
                            MallID = item.MallID,
                            ActID = item.ActID,
                            UserID = item.UserID,
                            OrderNo = item.OrderNo,
                            LimitItemList = item.LimitItemList,
                            CreateTime = DateTime.Now
                        });
                    }
                    await actCycleLimitUseHistoryRecordRep.InsertBatchAsync(userUseListHistory);
                    await actCycleLimitUseRecordRep.ClearList(mallID: mallID, actID: actID);
                }
            }
            catch
            {

            }
        }
        #endregion

        private static string GetTypeString(int limitType)
        {
            var str = "";
            switch (limitType)
            {
                case 1:
                    str = "每日";
                    break;
                case 2:
                    str = "每周";
                    break;
                case 4:
                    str = "每月";
                    break;
            }
            return str;
        }
    }
}
