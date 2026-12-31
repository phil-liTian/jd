using Mc.Mall.Entity.Activity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动报名周期名额限制场次【每日、每周、每月】
    /// </summary>
    public class ActCycleSessionLimitStatisticsRepo : MallSPBaseRepository_Mongo<ActCycleSessionLimitStatistics, long>
    {
        #region 根据ID集合查询
        /// <summary>
        /// 根据ID集合查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<ActCycleSessionLimitStatistics>> GetList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID, idList);
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 根据ID回滚数据

        public async Task ReduceUseCount(long id, int useCount, List<long> sessionIDList, List<SessionLimitItemModel> limitItemModels)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Count, useCount).Set(x => x.SessionIdList, sessionIDList).Set(x => x.SessionLimitItems, limitItemModels);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion
    }
}
