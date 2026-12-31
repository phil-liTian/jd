using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 活动报名周期名额限制人次【每日、每周、每月】
    /// </summary>
    public class ActCyclePersionLimitStatisticsRepository : MallBase_OPLog_Repository_Mongo<ActCyclePersionLimitStatistics, long>
    {
        #region 查询活动下所有数据
        /// <summary>
        /// 查询活动下所有数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task<List<ActCyclePersionLimitStatistics>> GetList(long mallID,long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.ActID,actID)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 清理活动下所有数据
        /// <summary>
        /// 查询活动下所有数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task ClearList(long mallID, long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ActID, actID)
                );
            await base.DeleteManyAsync(filter);
        }
        #endregion
    }
}
