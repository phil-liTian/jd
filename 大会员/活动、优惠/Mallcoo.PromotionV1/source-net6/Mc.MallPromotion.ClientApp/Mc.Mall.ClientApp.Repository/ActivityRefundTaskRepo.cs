using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 退款任务表
    /// </summary>
    public class ActivityRefundTaskRepo : MallSPBaseRepository_Mongo<ActivityRefundTask, long>
    {
        #region 查询
        public async Task<ActivityRefundTask> GetTaskData(long orderID, long activityID, long sessionID, long signID, long userID, string refundTaskNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.RefundTaskNo, refundTaskNo),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.SignID, signID),
                                Filter.Eq(x => x.OrderID, orderID),
                                Filter.Eq(x => x.PromotionID, activityID)
                );
            var sort = Sort.Descending(x => x.ID);
            return await base.GetAsync(filter: filter, sort: sort);
        }
        #endregion

        #region 排队中改为失败
        /// <summary>
        /// 排队中改为失败
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns></returns>
        public async Task<ActivityRefundTask> RevertTask(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Queue)
                );
            var update = Update.Set(x => x.Status, Enum.PromotionTaskStatus.Failure)
                               .Set(x => x.Desc, "撤销退款申请");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Descending(x => x.ID));
        }
        #endregion


        #region 根据taskNo查询数据
        /// <summary>
        /// 根据taskNo查询数据
        /// </summary>
        /// <param name="taskNo">taskNo</param>
        /// <returns></returns>
        public async Task<ActivityRefundTask> GetRefundTaskByOrderID(string taskNo)
        {
            var filter = Filter.Eq(nameof(ActivityRefundTask.TaskNo), taskNo);
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 重启任务
        /// <summary>
        /// 重启任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns></returns>
        public async Task ResetTask(long id, string msg)
        {
            var filter = Filter.Eq(nameof(ActivityRefundTask.ID), id);
            var update = Update.Set(nameof(ActivityRefundTask.Status), PromotionTaskStatus.Queue).Set(nameof(ActivityRefundTask.Desc), msg);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 更改任务
        /// <summary>
        /// 更改任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="msg">描述</param>
        /// <returns></returns>
        public async Task<ActivityRefundTask> ModifyStatus(long id, string msg)
        {
            var filter = Filter.Eq(nameof(ActivityRefundTask.ID), id);
            var update = Update.Set(nameof(ActivityRefundTask.Status), PromotionTaskStatus.Failure)
                .Set(nameof(ActivityRefundTask.Desc), msg);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion 
    }
}
