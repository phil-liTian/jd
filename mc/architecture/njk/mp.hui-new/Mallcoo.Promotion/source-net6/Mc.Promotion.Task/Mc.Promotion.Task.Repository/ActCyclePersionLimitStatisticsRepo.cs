using Mc.Mall.Entity.Activity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动报名周期名额限制人次【每日、每周、每月】
    /// </summary>
    public class ActCyclePersionLimitStatisticsRepo : MallSPBaseRepository_Mongo<ActCyclePersionLimitStatistics, long>
    {
        #region 回退使用库存
        /// <summary>
        /// 回退使用Inc
        /// </summary>
        /// <param name="id"></param>
        /// <param name="useCount"></param>
        /// <returns></returns>
        public async Task<bool> ReduceUseCount(long id, int useCount)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Gte(x => x.Count, useCount)
                );
            var update = Update.Inc(x => x.Count, -useCount);
            var modifyEn = await base.FindOneAndUpdateAsync(filter, update);
            return modifyEn != null;
        }
        #endregion

        #region 回退使用库存
        /// <summary>
        /// 回退使用Inc
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task ReduceUseCountToZero(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Count, 0);
            await base.UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
