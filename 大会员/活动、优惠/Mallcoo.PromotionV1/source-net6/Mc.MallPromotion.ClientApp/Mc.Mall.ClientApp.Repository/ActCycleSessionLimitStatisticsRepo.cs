using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动报名周期名额限制场次【每日、每周、每月】
    /// </summary>
    public class ActCycleSessionLimitStatisticsRepo : MallSPBaseRepository_Mongo<ActCycleSessionLimitStatistics, long>
    {
        #region 通过类型查询用户现在已使用场次
        /// <summary>
        /// 
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="limitType">类型[1、每日；2、每周、4、每月]</param>
        /// <param name="timeStamp">日期戳</param>
        /// <returns></returns>
        public async Task<ActCycleSessionLimitStatistics> GetByUserIDAndType(long actID,long mallID,long userId,int limitType,long timeStamp)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.UserID,userId),
                                Filter.Eq(x => x.ActID, actID),
                                Filter.Eq(x => x.LimitType,limitType),
                                Filter.Eq(x => x.DayStamp,timeStamp)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 增加统计限制次数
        /// <summary>
        /// 增加统计限制次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="useCount"></param>
        /// <param name="limitCount"></param>
        /// <returns></returns>
        public async Task<bool> PlusUseCount(long id, int useCount, int limitCount, bool isUseLimit, List<SessionLimitItemModel> limitItemModels)
        {
            var filter = Filter.Eq(x => x.ID,id);
            // 数据库中存储的次数必须小于等于 限制次数-使用次数
            if (isUseLimit)
            {
                filter = Filter.And(
                                filter,
                                Filter.Lte(x => x.Count, limitCount - useCount)
                );
            }
            List<long> sessionIDList = limitItemModels.Select(o => o.SessionID).ToList();
            var update = Update.Inc(x => x.Count, useCount).Set(x => x.SessionIdList, sessionIDList).Set(x => x.SessionLimitItems,limitItemModels);
            var upEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return upEntity != null && upEntity.ID > 0;
        }

        public async Task ReduceUseCount(long id, int useCount, List<long> sessionIDList, List<SessionLimitItemModel> limitItemModels)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Inc(x => x.Count, useCount).Set(x => x.SessionIdList, sessionIDList).Set(x => x.SessionLimitItems, limitItemModels);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sessionLimitItems"></param>
        /// <returns></returns>
        public async Task PlusUseSessionLimitItemInit(long id, List<SessionLimitItemModel> sessionLimitItems)
        {
            var filter = Filter.Eq(x => x.ID,id);
            var update = Update.Set(x => x.SessionLimitItems, sessionLimitItems);
            await base.FindOneAndUpdateAsync(filter:filter, update: update);
        }

       /* public async Task PlusUseSessionLimitItem(long id, long sessionID,int count)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }*/

        #region 回滚增加的限制统计
        /// <summary>
        /// 增加统计限制次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="useCount"></param>
        /// <param name="sessionIDList"></param>
        /// <returns></returns>
       /* public async Task<bool> ReduceUseCount(long id, int useCount, List<long> sessionIDList)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Inc(x => x.Count, -useCount).Set(x => x.SessionIdList, sessionIDList);
            var upEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return upEntity != null && upEntity.ID > 0;
        }*/
        #endregion
    }
}
