using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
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
        public async System.Threading.Tasks.Task ModifySessionStore(long id, int storeCount, bool isCycleSession = false)
        {
            var filter = Filter.Eq(nameof(PromotionSession.ID), id);
            if (storeCount < 0)
            {
                filter = filter & Filter.Gte(nameof(PromotionSession.RemainCount), (0 - storeCount));
            }
            var update = Update.Inc(nameof(PromotionSession.RemainCount), storeCount);
            if (isCycleSession)
            {
                update = update.Inc(x => x.UseCount, 0 - storeCount);
            }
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
            var filter = Filter.Eq(x => x.ID, id);
            var projection = Projection.Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime)
                                       .Include(x => x.EnterStartTime);
            return await base.GetAsync(filter: filter, projection: projection);
        }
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

        
    }
}
