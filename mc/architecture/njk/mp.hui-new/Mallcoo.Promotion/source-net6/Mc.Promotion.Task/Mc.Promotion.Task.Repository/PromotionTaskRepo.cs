using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 任务管理
    /// </summary>
    public class PromotionTaskRepo : MallSPBaseRepository_Mongo<PromotionTask, long>
    {
        #region 查询是否存在待执行的任务数据
        /// <summary>
        /// 查询是否存在待执行的任务数据
        /// </summary>
        /// <returns></returns>
        public async Task<long> IsSendCouponExists()
        {
            var filter = Filter.Eq(nameof(PromotionTask.Status), PromotionTaskStatus.Queue) & Filter.Eq(nameof(PromotionTask.ActionType), ActionType.SendCoupon);
            return await base.CountAsync(filter);
        }

        /// <summary>
        /// 非发券
        /// </summary>
        /// <returns></returns>
        public async Task<long> IsNoSendCouponExists()
        {
            var filter = Filter.Eq(nameof(PromotionTask.Status), PromotionTaskStatus.Queue) & Filter.Ne(nameof(PromotionTask.ActionType), ActionType.SendCoupon);
            return await base.CountAsync(filter);
        }
        #endregion

        #region 查询一条待执行的任务数据
        /// <summary>
        /// 查询一条待执行的发券的任务数据
        /// </summary>
        /// <returns></returns>
        public async Task<PromotionTask> GetSendCouponQueueTask()
        {
            var filter = Filter.Eq(nameof(PromotionTask.Status), PromotionTaskStatus.Queue) & Filter.Gt(nameof(PromotionTask.RetryOverCount), 0)
                       & Filter.Eq(nameof(PromotionTask.ActionType), ActionType.SendCoupon);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Executing).Inc(nameof(PromotionTask.RetryOverCount), -1);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 查询一条待执行的非发券的任务数据
        /// </summary>
        /// <returns></returns>
        public async Task<PromotionTask> GetQueueTask()
        {
            var filter = Filter.Eq(nameof(PromotionTask.Status), PromotionTaskStatus.Queue) & Filter.Gt(nameof(PromotionTask.RetryOverCount), 0)
                       & Filter.Ne(nameof(PromotionTask.ActionType), ActionType.SendCoupon) & Filter.Lt(x=> x.CreateTime,DateTime.Now);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Executing).Inc(nameof(PromotionTask.RetryOverCount), -1);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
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
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Queue).Set(nameof(PromotionTask.Desc), msg);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 重启任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns></returns>
        public async Task ResetBonusTask(long id, string msg)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Queue).Set(nameof(PromotionTask.Desc), msg).Set(x => x.CreateTime,DateTime.Now.AddSeconds(2));
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 把任务改为完成
        public async Task CompleteTask(long id, PromotionTaskStatus taskStatus)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), taskStatus);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 根据taskNo查询数据
        /// <summary>
        /// 根据taskNo查询数据
        /// </summary>
        /// <param name="taskNo">taskNo</param>
        /// <returns></returns>
        public async Task<PromotionTask> GetPromotionTaskByOrderID(string taskNo)
        {
            var filter = Filter.Eq(nameof(PromotionTask.TaskNo), taskNo);
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 更改任务
        /// <summary>
        /// 更改任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="msg">描述</param>
        /// <returns></returns>
        public async Task<PromotionTask> ModifyStatus(long id, string msg)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Failure)
                .Set(nameof(PromotionTask.Desc), msg);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion
        #region 把任务改为完成
        public async Task CompleteTask(long id)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Success);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion
    }
}
