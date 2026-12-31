using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 按场次日期限制
    /// </summary>
    public class ActivityCycleLimitStatisticsRepo : MallSPBaseRepository_Mongo<ActivityCycleLimitStatistics, long>
    {
        /// <summary>
        /// 查询用户活动下所有的按场次日期限制的数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="actId"></param>
        /// <returns></returns>
        public async Task<List<ActivityCycleLimitStatistics>> GetCycleLimitStatisticsList(long mallId,long userId,long actId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID,userId),
                                Filter.Eq(x => x.ActID,actId),
                                Filter.Eq(x => x.MallID,mallId)
                );
            return await base.GetListAsync(filter);
        }
        /// <summary>
        /// 查询用户活动下某天的限制数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="actId"></param>
        /// <param name="dayStamp"></param>
        /// <returns></returns>
        public async Task<ActivityCycleLimitStatistics> GetCycleLimitStatistics(long mallId, long userId, long actId,long dayStamp)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userId),
                                Filter.Eq(x => x.ActID, actId),
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.DayStamp, dayStamp)
                );
            return await base.GetAsync(filter);
        }

    }
}
