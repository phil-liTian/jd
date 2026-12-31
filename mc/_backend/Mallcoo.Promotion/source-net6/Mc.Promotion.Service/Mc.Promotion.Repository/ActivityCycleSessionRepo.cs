using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 循环周期场次
    /// </summary>
    public class ActivityCycleSessionRepo : MallSPBaseRepository_Mongo<ActivityCycleSession, long>
    {
        #region 根据活动ID查询有效的周期场次
        /// <summary>
        /// 根据活动ID查询有效的周期场次
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<ActivityCycleSession>> GetCycleSessionListByActID(long actID,long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.Eq(x => x.IsDel,false),
                                Filter.Eq(x => x.IsExpire,false)
                );
            return await base.GetListAsync(filter,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 增加场次
        /// <summary>
        /// 增加循环场次剩余名额(名额未用完回退)
        /// </summary>
        /// <param name="cycleID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task PlusRemaindCount(long cycleID,int count)
        {
            var filter = Filter.Eq(x => x.ID,cycleID);
            var update = Update.Inc(x => x.RemainCount,count);
            await base.UpdateOneAsync(filter,update);
        }
        #endregion

        #region 减少循环场次剩余名额
        /// <summary>
        /// 减少循环场次剩余名额
        /// </summary>
        /// <param name="cycleID">循环场次ID</param>
        /// <param name="count">减少数量</param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> ReduceRemaindCount(long cycleID,int count)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, cycleID),
                                Filter.Gte(x => x.RemainCount,count)
                );
            var update = Update.Inc(x => x.RemainCount, -count);
            return await base.FindOneAndUpdateAsync(filter:filter,update: update);
        }
        #endregion

        #region 根据ID查询主表
        /// <summary>
        /// 查询最新数据
        /// </summary>
        /// <param name="cycleID"></param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> GetByID(long cycleID)
        {
            var filter = Filter.Eq(x => x.ID, cycleID);
            return await base.GetAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 修改名额
        /// <summary>
        /// 修改名额
        /// </summary>
        /// <param name="cycleSessionID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task ModifyCycleSessionRemaindCountByID(long cycleSessionID, int count)
        {
            var filter = Filter.Eq(x => x.ID, cycleSessionID);
            var update = Update.Inc(x => x.RemainCount, count);
            await base.UpdateOneAsync(filter: filter, update: update);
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

        #region 获取最新数据
        /// <summary>
        /// 获取最新数据
        /// </summary>
        /// <param name="actCycleID">循环场次ID</param>
        /// <returns></returns>
        public async Task<ActivityCycleSession> GetNewByID(long actCycleID)
        {
            var filter = Filter.Eq(x => x.ID, actCycleID);
            return await base.GetAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion
    }
}
