using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 场次
    /// </summary>
    public class PromotionSessionRepo : MallSPBaseRepository_Mongo<PromotionSession, long>
    {
        #region 修改剩余库存数据
        /// <summary>
        /// 修改剩余库存
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="storeCount">次数</param>
        /// <returns></returns>
        public async Task ModifySessionStore(long id,int storeCount)
        {
            var filter = Filter.Eq(nameof(PromotionSession.ID), id);
            if (storeCount < 0)
            {
                filter = filter & Filter.Gte(nameof(PromotionSession.RemainCount), (0 - storeCount));
            }
            var update = Update.Inc(nameof(PromotionSession.RemainCount), storeCount);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 获取场次数据
        /// <summary>
        /// 获取场次数据
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <returns></returns>
        public async Task<PromotionSession> GetSession(long id)
        {
            var filter = Filter.Eq(x => x.ID,id);
            var projection = Projection.Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime)
                                       .Include(x => x.EnterStartTime);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 通过集合获取场次数据
        /// <summary>
        /// 通过集合获取场次数据
        /// </summary>
        /// <param name="idList">集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID, idList);
            var projection = Projection.Include(x => x.SessionStartTime)
                                       .Include(x => x.EnterStartTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 获取场次列表
        /// <summary>
        /// 获取场次列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="activityIdList">活动ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetIFSSessionList(long mallID, List<long> activityIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.PromotionID, activityIdList),
                                Filter.Eq(x => x.IsDel, false)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 周期循环

        #region 查询出所有可用循环列表
        /// <summary>
        /// 查询出所有可用循环列表
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetNormalSessionList(long actID)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.PromotionID, actID),
                               Filter.Eq(x => x.IsExpire, false),
                               Filter.Eq(x => x.IsCycleSession,true),
                               Filter.Eq(x => x.IsDel, false)
               );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 回收库存到循环场次并设置为不可用
        /// <summary>
        /// 回收库存到循环场次并设置为不可用
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="actID">活动ID</param>
        /// <param name="remaindCount">剩余库存</param>
        /// <returns></returns>
        public async Task<PromotionSession> SetDisabledResetRemaindCount(long id,long actID,int remaindCount)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.IsExpire, false),
                                Filter.Eq(x => x.IsCycleSession,true),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Gte(x => x.RemainCount, remaindCount)
                );
            var update = Update.Set(x => x.IsDel, true)
                               .Set(x => x.IsExpire, true)
                               .Inc(x => x.RemainCount,-remaindCount)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.Updator, "周期任务处理");
            return await base.FindOneAndUpdateAsync(filter:filter,update: update);
        }
        #endregion

        #region 把可用置为不可用
        /// <summary>
        /// 把可用置为不可用
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        public async Task SetSessionDisabled(long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.IsExpire, false),
                                Filter.Eq(x => x.IsDel,false)
                );
            var update = Update.Set(x => x.IsDel,true)
                               .Set(x => x.IsExpire,true)
                               .Set(x => x.UpdateTime,DateTime.Now)
                               .Set(x => x.Updator,"周期任务处理");
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据周期循环数据生成下一批场次数据
        /// <summary>
        /// 根据周期循环数据生成下一批场次数据
        /// </summary>
        /// <param name="sessionList"></param>
        /// <returns></returns>
        public async Task AddSessionList(List<PromotionSession> sessionList)
        {
            await base.InsertBatchAsync(sessionList);
        }

        #endregion

        #endregion

        #region 获取场次信息 --返回需要字段

        #region 根据ID获取
        /// <summary>
        /// 根据ID获取
        /// </summary>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        public async Task<PromotionSession> GetSessionDetail(long sessionID)
        {
            var filter = Filter.Eq(x => x.ID, sessionID);
            var projection = Projection.Include(x => x.SessionStartTime)
                                        .Include(x => x.SessionEndTime)
                                        .Include(x => x.EnterStartTime)
                                        .Include(x => x.EnterEndTime);
            return await base.GetAsync(filter:filter,projection: projection);
        }


        #endregion

        #region 根据ID集合获取
        /// <summary>
        /// 根据ID集合获取
        /// </summary>
        /// <param name="sessionIDs"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionDetails(List<long> sessionIDs)
        {
            var filter = Filter.In(x => x.ID, sessionIDs);
            var projection = Projection.Include(x => x.SessionStartTime)
                                        .Include(x => x.SessionEndTime)
                                        .Include(x => x.EnterStartTime)
                                        .Include(x => x.EnterEndTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #endregion

        #region 支付回调
        #region 根据条减查询场次信息数据
        /// <summary>
        /// 根据条减查询场次信息数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sessionIDList">场次集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionList(long mallID, long promotionID, List<long> sessionIDList, bool isCycleSession = false)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.Eq(x => x.PromotionID, promotionID),
                               Filter.In(x => x.ID, sessionIDList),
                               Filter.Eq(x => x.IsDel, false));
            if (isCycleSession)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CycleStatus, 0)
                    );
            }
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.MallID)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime)
                                       .Include(x => x.EnterStartTime)
                                       .Include(x => x.RemainCount);

            return await base.GetListAsync(filter: filter);
        }

        #endregion
        #endregion

        #region 自定义周期

        #region 根据活动ID查询有效的循环周期场次信息
        /// <summary>
        /// 根据活动ID查询有效的循环周期场次信息
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetCycleListByActID(long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.IsDel, false),
                                //Filter.Eq(x => x.IsExpire, false),
                                Filter.Eq(x => x.CycleStatus, 0)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 回收库存到循环场次并设置为不可用
        /// <summary>
        /// 回收库存到循环场次并设置为不可用
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="actID">活动ID</param>
        /// <param name="remaindCount">剩余库存</param>
        /// <returns></returns>
        public async Task<PromotionSession> SetDisabledResetRemaindCount(long id, long actID, int remaindCount, long userID, string userName)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.PromotionID, actID),
                                //Filter.Eq(x => x.IsExpire, false),
                                Filter.Eq(x => x.IsCycleSession, true),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Gte(x => x.RemainCount, remaindCount)
                );
            var update = Update.Set(x => x.IsExpire, true)
                               .Inc(x => x.RemainCount, -remaindCount)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.UpdatorID, userID)
                               .Set(x => x.Updator, userName);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据ID集合查询
        /// <summary>
        /// 根据ID集合查询
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetListByIds(List<long> ids)
        {
            var filter = Filter.In(x => x.ID, ids);
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 循环周期减少单场次名额
        /// <summary>
        /// 循环周期增加或减少单场次名额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mcount"></param>
        /// <returns></returns>
        public async Task<PromotionSession> ModifyCycleCount(long id, int mcount)
        {
            var filter = Filter.Eq(x => x.ID, id);
            if (mcount < 0)
            {
                filter = Filter.And(filter, Filter.Gte(x => x.RemainCount, Math.Abs(mcount)));
            }
            var update = Update.Inc(x => x.RemainCount, mcount).Inc(x => x.TotalCount, mcount);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        public async Task<PromotionSession> ModifySessionNameCount(long id, int mcount,string sessionName)
        {
            var filter = Filter.Eq(x => x.ID, id);
            if (mcount < 0)
            {
                filter = Filter.And(filter, Filter.Gte(x => x.RemainCount, Math.Abs(mcount)));
            }
            var update = Update.Inc(x => x.RemainCount, mcount).Inc(x => x.TotalCount, mcount).Set(x => x.Name, sessionName);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 设置日期天数戳
        public async Task OldDataAddNewValues(List<long> ids, int timeStamp)
        {
            var filter = Filter.In(x => x.ID, ids);
            var update = Update.Set(x => x.DayTimeStamp, timeStamp);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #endregion

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="actIdList"></param>
        /// <param name="mallID"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionListByActIds(List<long> actIdList,DateTime dateTime)
        {
            var filter = Filter.And(
                                Filter.In(x => x.PromotionID,actIdList),
                                Filter.Gt(x => x.SessionEndTime,dateTime)
                );
            var projection = Projection.Include(x => x.PromotionID)
                                       .Include(x => x.TotalCount)
                                       .Include(x => x.ID)
                                       .Include(x => x.RemainCount);
            return await base.GetListAsync(filter, projection);
        }
    }
}
