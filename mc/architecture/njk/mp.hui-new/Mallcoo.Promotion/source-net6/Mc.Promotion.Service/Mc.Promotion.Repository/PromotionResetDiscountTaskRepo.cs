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
    public class PromotionResetDiscountTaskRepo : MallSPBaseRepository_Mongo<PromotionResetDiscountTask, long>
    {
        #region 是否存在待处理数据
        /// <summary>
        /// 是否存在待处理的任务数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue);
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 查询待处理的数据
        /// <summary>
        /// 查询一条待处理的数据
        /// </summary>
        /// <returns></returns>
        public async Task<PromotionResetDiscountTask> GetQueueTask()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue),
                                Filter.Gt(x => x.RetryOverCount,0));
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                               .Inc(x => x.RetryOverCount, -1);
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
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Status, PromotionTaskStatus.Queue).Set(x => x.Desc, msg).Set(x => x.ResetTime,DateTime.Now);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 处理完成
        /// <summary>
        /// 处理完成
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>
        public async Task ExecuteComplete(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Success);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        #endregion
    }
}
