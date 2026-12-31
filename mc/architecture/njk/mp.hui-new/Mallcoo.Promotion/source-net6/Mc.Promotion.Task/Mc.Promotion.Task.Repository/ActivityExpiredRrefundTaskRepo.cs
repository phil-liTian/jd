using Mc.Mall.Entity;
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
    /// 过期退任务
    /// </summary>
    public class ActivityExpiredRrefundTaskRepo : MallSPBaseRepository_Mongo<ActivityExpiredRrefundTask, long>
    {
        #region 查询是否存在需要退款的任务
        /// <summary>
        /// 查询是否存在需要退款的任务
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue),
                                Filter.Lte(x => x.AutoExpiredTime,DateTime.Now)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 查询一批数据
        /// <summary>
        /// 查询一批数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<ActivityExpiredRrefundTask>> GetBatchTaskList()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue),
                                Filter.Lte(x => x.AutoExpiredTime, DateTime.Now)
                );
            return await base.GetListAsync(filter: filter, sort: Sort.Ascending(x => x.ID), limit: 20);
        }
        #endregion

        #region 修改任务状态
        /// <summary>
        /// 把任务状态从等待中改为执行中
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActivityExpiredRrefundTask> GetQueueTask(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue)
                                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 任务删除
        /// <summary>
        /// 任务删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DelTask(long id)
        {
            var filter = Filter.Eq(x => x.ID , id);
            await base.DeleteOneAsync(filter: filter);
        }
        #endregion

        #region 查询是否存在任务
        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public bool IsExists(long mallID,long orderID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID,orderID),
                                Filter.Eq(x => x.MallID,mallID)
                );
            return base.Exists(filter: filter);
        }
        #endregion
    }
}
