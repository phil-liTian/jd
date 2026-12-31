using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动提醒
    /// </summary>
    public class ActivityRemindRepo : MallSPBaseRepository_Mongo<ActivityRemind, long>
    {
        #region 数据是否存在
        /// <summary>
        /// 提醒数据是否存在[报名开始提醒]
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="isTimely">是否及时通知【报名成功Or失败为及时通知】</param>
        /// <param name="remindType">提醒类型【1、报名开始提醒；2、活动开始提醒；3、报名成功提醒；4、报名失败提醒；】</param>
        /// <param name="isNeedSign">是否需要报名</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long activityID, long userID, long sessionID,
                                         bool isTimely, int remindType, bool isNeedSign)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.ActivityID, activityID),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.IsTimely, isTimely),
                                Filter.Eq(x => x.RemindType, remindType),
                                Filter.Eq(x => x.IsNeedSign, isNeedSign)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 增加活动开始提醒成功次数
        /// <summary>
        /// 增加活动开始提醒成功次数
        /// </summary>
        /// <param name="activityID"></param>
        /// <param name="userID"></param>
        /// <param name="sessionID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<ActivityRemind> PlusSuccessCount(long activityID, long userID, long sessionID, int count)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.ActivityID, activityID),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.IsTimely, false),
                                Filter.Eq(x => x.RemindType, 2)
                );
            if (count < 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gt(x => x.RemindCount, -count));
            }
            var update = Update.Inc(x => x.RemindCount, count);
            if (count > 0)
            {
                update = update.Inc(x => x.TotalCount, count);
            }
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 减少活动开始提醒成功次数
        /// <summary>
        /// 减少活动开始提醒成功次数
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="count">报名成功次数</param>
        /// <returns></returns>
        public async Task<ActivityRemind> ReduceSuccessCount(long activityID, long userID, long sessionID, int count = -1)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.ActivityID, activityID),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.IsTimely, false),
                                Filter.Eq(x => x.RemindType, 2)
                );
            if (count < 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gt(x => x.RemindCount, -count));
            }
            var update = Update.Inc(x => x.RemindCount, count);
            if (count > 0)
            {
                update = update.Inc(x => x.TotalCount, count);
            }
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据条件查询活动开始提醒数据
        /// <summary>
        /// 根据条件查询活动开始提醒数据
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <returns></returns>
        public async Task<ActivityRemind> GetRemind(long activityID, long userID, long sessionID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.ActivityID, activityID),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.IsTimely, false),
                                Filter.Eq(x => x.RemindType, 2)
                );
            var projection = Projection.Include(x => x.ID);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 更改为执行完成
        /// <summary>
        /// 更改为执行完成
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task CompleteTask(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.IsExcuteComplete, true);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 不需要报名的活动开始提醒数据是否存在
        /// <summary>
        /// 不需要报名的活动开始提醒数据是否存在
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<bool> IsActivityStartRemindExists(long activityID, long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.ActivityID, activityID),
                                Filter.Eq(x => x.SessionID, 0),
                                Filter.Eq(x => x.IsTimely, false),
                                Filter.Eq(x => x.IsNeedSign, false),
                                Filter.Eq(x => x.RemindType, 2)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion
    }
}
