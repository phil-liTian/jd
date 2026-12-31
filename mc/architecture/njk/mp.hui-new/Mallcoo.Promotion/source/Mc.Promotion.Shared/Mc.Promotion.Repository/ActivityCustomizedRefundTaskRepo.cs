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
    public class ActivityCustomizedRefundTaskRepo : MallSPBaseRepository_Mongo<ActivityCustomizedRefundTask, long>
    {

        #region 查询是否存在待执行的任务数据
        /// <summary>
        /// 查询是否存在待执行的任务数据
        /// </summary>
        /// <returns></returns>
        public async Task<long> IsExists()
        {
            var filter = Filter.And(
                                Filter.Eq(nameof(ActivityCustomizedRefundTask.Status), PromotionTaskStatus.Queue),
                                Filter.Gt(x => x.RetryOverCount, 0)
                );
            return await base.CountAsync(filter);
        }

        #endregion

        #region 查询一条待执行的任务数据
        /// <summary>
        /// 查询一条待执行的任务数据
        /// </summary>
        /// <returns></returns>
        public async Task<ActivityCustomizedRefundTask> GetQueueTask()
        {
            var filter = Filter.And(
                                Filter.Eq(nameof(ActivityCustomizedRefundTask.Status), PromotionTaskStatus.Queue),
                                Filter.Gt(nameof(ActivityCustomizedRefundTask.RetryOverCount), 0)
                );
            var update = Update.Set(nameof(ActivityCustomizedRefundTask.Status), PromotionTaskStatus.Executing).Inc(nameof(ActivityCustomizedRefundTask.RetryOverCount), -1);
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
            var filter = Filter.Eq(nameof(ActivityCustomizedRefundTask.ID), id);
            var update = Update.Set(nameof(ActivityCustomizedRefundTask.Status), PromotionTaskStatus.Queue).Set(nameof(ActivityCustomizedRefundTask.Desc), msg);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 把任务改为完成
        public async Task CompleteTask(long id, PromotionTaskStatus taskStatus)
        {
            var filter = Filter.Eq(nameof(ActivityCustomizedRefundTask.ID), id);
            var update = Update.Set(nameof(ActivityCustomizedRefundTask.Status), taskStatus);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 更改描述
        /// <summary>
        /// 更改描述
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async Task ModifyDesc(long id, string desc)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Desc, desc);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion
    }
}
