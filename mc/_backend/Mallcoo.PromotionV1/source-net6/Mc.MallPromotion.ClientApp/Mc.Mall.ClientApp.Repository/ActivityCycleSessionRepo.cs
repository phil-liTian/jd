using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity.Activity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 循环周期场次数据
    /// </summary>
    public class ActivityCycleSessionRepo : MallSPBaseRepository_Mongo<ActivityCycleSession, long>
    {
        #region 查询活动下循环周期场次数据
        /// <summary>
        /// 查询活动下循环周期场次数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="activityID"></param>
        /// <returns></returns>
        public async Task<List<ActivityCycleSession>> GetActivityCycleSessionList(long mallID,long activityID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PromotionID,activityID),
                                Filter.Eq(x => x.IsDel,false),
                                Filter.Eq(x => x.IsExpire,false)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion
    }
}
