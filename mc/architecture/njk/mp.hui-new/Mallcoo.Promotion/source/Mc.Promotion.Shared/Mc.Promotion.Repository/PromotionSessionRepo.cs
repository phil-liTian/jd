using Mc.Mall.Entity;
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
    }
}
