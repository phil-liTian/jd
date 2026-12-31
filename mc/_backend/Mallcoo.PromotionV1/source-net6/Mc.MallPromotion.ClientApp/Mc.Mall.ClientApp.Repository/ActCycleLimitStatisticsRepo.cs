using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 场次周期每日统计
    /// </summary>
    public class ActCycleLimitStatisticsRepo:MallSPBaseRepository_Mongo<ActivityCycleLimitStatistics, long>
    {
        /// <summary>
        /// 查找用户这个活动的记录
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="actId"></param>
        /// <param name="dayStamp"></param>
        /// <returns></returns>
        public async Task<ActivityCycleLimitStatistics> GetUserDayLimitStatistics(long userID,long actId,long dayStamp)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID,userID),
                                Filter.Eq(x => x.ActID,actId),
                                Filter.Eq(x => x.DayStamp,dayStamp)
                );
            var update = Update.Set(x => x.Msg, $"查找日期:{dayStamp}");
            return await base.FindOneAndUpdateAsync(filter:filter, update:update);
        }
        /// <summary>
        /// 查找用户这个活动这一天的记录
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="actId"></param>
        /// <param name="dayStamp"></param>
        /// <returns></returns>
        public async Task<List<ActivityCycleLimitStatistics>> GetUserDayLimitStatisticsList(long userID, long actId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.ActID, actId)
                );
            return await base.GetListAsync(filter: filter);
        }
        /// <summary>
        /// 使用周期单日限制
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dayPersionCount">增加人次</param>
        /// <param name="daySessionCount">总共场次</param>
        /// <param name="sessionidList">场次Id集合</param>
        /// <returns></returns>
        public async Task UseCycleLimit(long id,int dayPersionCount,int daySessionCount,List<long> sessionidList)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Inc(x => x.DayPersionCount, dayPersionCount)
                               .Set(x => x.DaySessionCount,daySessionCount)
                               .Set(x => x.SessionIdList,sessionidList);
            await base.UpdateOneAsync(filter:filter, update:update);
        }

    }
}
