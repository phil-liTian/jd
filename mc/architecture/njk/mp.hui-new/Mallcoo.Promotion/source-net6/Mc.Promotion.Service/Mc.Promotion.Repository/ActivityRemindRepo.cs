using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    public class ActivityRemindRepo : MallSPBaseRepository_Mongo<ActivityRemind, long>
    {
        #region 减少活动开始提醒成功次数
        /// <summary>
        /// 减少活动开始提醒成功次数
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="count">报名成功次数</param>
        /// <returns></returns>
        public async Task<ActivityRemind> ReduceSuccessCount(long activityID, long userID, long sessionID, int count=-1)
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
        public async Task CompleteTask(long id, PromotionTaskStatus status= PromotionTaskStatus.Success,string mess="")
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.IsExcuteComplete, true)
                               .Set(x => x.Status, status);
            if(status == PromotionTaskStatus.Success)
            {
                update = update.Set(x => x.SendTime,DateTime.Now);
            }
            if(!string.IsNullOrEmpty(mess))
            {
                update = update.Set(x => x.Desc,mess);
            }
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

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

        #region 查询是否有及时消息
        /// <summary>
        /// 查询是否有及时消息[活动报名成功or失败]
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsHasTimelyData()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.IsTimely,true),
                                Filter.Eq(x => x.Status, PromotionTaskStatus.Queue),
                                Filter.Eq(x => x.IsExcuteComplete,false)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 找到一条及时消息
        /// <summary>
        /// 找到一条需要发送及时提醒的消息数据[活动报名成功or失败]
        /// </summary>
        /// <returns></returns>
        public async Task<ActivityRemind> GetTimelyData()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, PromotionTaskStatus.Queue),
                                Filter.Eq(x => x.IsTimely, true),
                                Filter.Eq(x => x.IsExcuteComplete, false)
                );
            var update = Update.Set(x => x.Status, PromotionTaskStatus.Executing);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(x => x.ID));
        }
        #endregion

        #region 查找是否有非及时消息
        /// <summary>
        /// 查询定时消息数据是否存在【活动报名提醒，活动开始提醒】
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsHasDelayedData()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.IsTimely, false),
                                Filter.Eq(x => x.Status, PromotionTaskStatus.Queue),
                                Filter.Eq(x => x.IsExcuteComplete, false),
                                Filter.Gt(x => x.RemindCount, 0),
                                Filter.Ne(x => x.EstimateTime, null),
                                Filter.Lte(x => x.EstimateTime, DateTime.Now)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 找到一条非及时消息记录
        /// <summary>
        /// 查询一条定时消息数据【活动报名提醒，活动开始提醒】
        /// </summary>
        /// <returns></returns>
        public async Task<ActivityRemind> GetDelayedRemind()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.IsTimely, false),
                                Filter.Eq(x => x.Status, PromotionTaskStatus.Queue),
                                Filter.Eq(x => x.IsExcuteComplete, false),
                                Filter.Gt(x => x.RemindCount, 0),
                                Filter.Ne(x => x.EstimateTime, null),
                                Filter.Lte(x => x.EstimateTime, DateTime.Now)
                );
            var update = Update.Set(x => x.Status, PromotionTaskStatus.Executing);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(x => x.ID));
        }
        #endregion

        #region 找到商场下所有未执行  且待执行时间大于当前时间10分钟的非及时消息数据
        /// <summary>
        /// 根据商场ID查询未执行的非及时消息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<List<ActivityRemind>> GetMallActivityNoticeList(long mallId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, PromotionTaskStatus.Queue),
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.Eq(x => x.IsTimely,false),
                                Filter.Gt(x => x.EstimateTime,DateTime.Now.AddMinutes(10))
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 根据ID修改时间
        /// <summary>
        /// 根据ID修改时间
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="pushTime">推送时间</param>
        /// <param name="mess">消息</param>
        /// <returns></returns>
        public async Task ModifyPushTime(long id,DateTime pushTime,string mess)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.EstimateTime, pushTime)
                               .Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion
    }
}
