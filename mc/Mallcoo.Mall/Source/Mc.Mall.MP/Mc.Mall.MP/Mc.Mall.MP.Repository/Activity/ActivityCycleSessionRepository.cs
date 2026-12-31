using Mc.Mall.Entity.Activity;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using RabbitMQ.Client.Impl;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.Activity
{
    /// <summary>
    /// 活动多场次的循环周期场次类型仓储
    /// </summary>
    public class ActivityCycleSessionRepository : MallBase_OPLog_Repository_Mongo<ActivityCycleSession, long>
    {
        #region 获取循环周期数据场次
        /// <summary>
        /// 获取循环周期数据场次
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="sessionID">循环周期场次ID</param>
        /// <returns></returns>
        /*public async Task<List<ActivityCycleSession>> GetSessionListBySessionID(long actID, long sessionID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.SessionID,sessionID),
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.Eq(x => x.IsDel,false),
                                Filter.Eq(x => x.IsExpire,false)
                );
            return await base.GetListAsync(filter);
        }*/
        #endregion

        #region 操作名额数量
        public async Task<ActivityCycleSession> OperateCount(long cycleSessionID,int operateCount, long userID, string userName)
        {
            var filter = Filter.Eq(x => x.ID,cycleSessionID);
            var update = Update.Inc(x => x.TotalCount, operateCount)
                               .Inc(x => x.RemainCount, operateCount)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, userName)
                               .Set(x => x.UpdatorID, userID);
            return await base.FindOneAndUpdateAsync(filter:filter, update: update);
        }
        #endregion

        #region 把数据改为删除状态
        /*public async Task DelCycleSession(long sessionId,long userID,string userName)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.SessionID, sessionId),
                                Filter.Eq(x => x.IsDel,false)
                );
            var update = Update.Set(x => x.IsDel, true)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, $"{userName}-删除")
                               .Set(x => x.UpdatorID, userID);
            await base.UpdateManyAsync(filter, update);
        }*/
        public async Task ClearCycleSessionByIDList(List<long> cycleSessionIDList, long userID, string userName,string remark)
        {
            var filter = Filter.And(
                                Filter.In(x => x.ID, cycleSessionIDList),
                                Filter.Eq(x => x.IsDel, false)
                );
            var update = Update.Set(x => x.IsDel, true)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, $"{userName}-删除")
                               .Set(x => x.UpdatorID, userID)
                               .Set(x => x.Remark, remark);
            await base.UpdateManyAsync(filter, update);
        }
        #endregion

       

        #region 删除场次
        /// <summary>
        /// 删除场次
        /// </summary>
        /// <param name="cycleSessionIDList">场次Id集合</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public async Task DelCycleSessionByIDList(List<long> cycleSessionIDList, long userID, string userName)
        {
            var filter = Filter.In(x => x.ID, cycleSessionIDList);
            var update = Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, $"{userName}-删除")
                               .Set(x => x.UpdatorID, userID);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 删除场次
        /// </summary>
        /// <param name="cycleSessionID">场次Id集合</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> DelCycleSessionByID(long cycleSessionID, long userID, string userName)
        {
            var filter = Filter.Eq(x => x.ID, cycleSessionID);
            var update = Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, $"{userName}-删除")
                               .Set(x => x.UpdatorID, userID);
           return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 修改名额
        /// </summary>
        /// <param name="cycleSessionID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task ModifyCycleSessionRemaindCountByID(long cycleSessionID, int count)
        {
            var filter = Filter.Eq(x => x.ID, cycleSessionID);
            var update = Update.Inc(x => x.RemainCount,count);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        #endregion

        #region 修改多场次周期循环
        /// <summary>
        /// 修改多场次周期循环
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="singleOperateCount"></param>
        /// <param name="totalOperateCount"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task ModifyCycleSession(long sessionID, int singleOperateCount, int totalOperateCount, long userID, string userName)
        {
            var filter = Filter.Eq(x => x.ID, sessionID);
            if (singleOperateCount < 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.SingleCount, -singleOperateCount)
                    );
            }
            if (totalOperateCount < 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.RemainCount, -totalOperateCount)
                    );
            }
            var update = Update.Inc(x => x.SingleCount, singleOperateCount)
                               .Inc(x => x.TotalCount, totalOperateCount)
                               .Inc(x => x.RemainCount, totalOperateCount)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, userName)
                               .Set(x => x.UpdatorID, userID);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据ID集合查询
        /// <summary>
        /// 根据ID集合查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<ActivityCycleSession>> GetSessionListByIDList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID, idList);
            return await base.GetListAsync(filter: filter);
        }

        #endregion

        #region 根据活动ID获取场次
        public async Task<List<ActivityCycleSession>> GetSessionListByActivityID(long mallId, long activityID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.PromotionID, activityID),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Eq(x => x.IsExpire,false)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 场次总名额使用
        /// <summary>
        /// 场次总名额使用
        /// </summary>
        /// <param name="id">循环场次ID</param>
        /// <param name="useCount">使用数量(大于0)</param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> UseCycleSessionTotalCount(long id, int useCount)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Gte(x => x.RemainCount, useCount)
                );
            var update = Update.Inc(x => x.RemainCount, -useCount);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 场次总名额归还
        /// </summary>
        /// <param name="id">循环场次ID</param>
        /// <param name="useCount">使用数量(大于0)</param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> ResetUseCycleSessionTotalCount(long id, int useCount)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Inc(x => x.RemainCount, useCount);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 获取删除的循环场次
        public async Task<List<ActivityCycleSession>> GetDelSessionListByActivityID(long mallId, long activityID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.PromotionID, activityID),
                                Filter.Eq(x => x.IsDel, true),
                                Filter.Eq(x => x.IsExpire, false)
                );
            var projection = Projection.Include(x => x.RemainCount)
                                       .Include(x => x.TotalCount);
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 
        /// <summary>
        /// 获取最新数据
        /// </summary>
        /// <param name="actCycleID">循环场次ID</param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> GetNewByID(long actCycleID)
        {
            var filter = Filter.Eq(x => x.ID,actCycleID);
            return await base.GetAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion
    }
}
