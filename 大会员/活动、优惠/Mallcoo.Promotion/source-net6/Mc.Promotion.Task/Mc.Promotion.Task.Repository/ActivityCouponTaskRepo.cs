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
    /// 获取券适用方任务
    /// </summary>
    public class ActivityCouponTaskRepo : MallSPBaseRepository_Mongo<ActivityCouponTask, long>
    {
        #region 查询是否存在数据
        /// <summary>
        /// 查询是否存在数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue),
                                Filter.Lte(x => x.TryCount,10)
                );
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 查询一批数据
        /// <summary>
        ///  查询一批数据
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<ActivityCouponTask>> GetList(int limit)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue),
                               Filter.Lte(x => x.TryCount, 10)
               );
            var sort = Sort.Ascending(x => x.ID);
            return await base.GetListAsync(filter: filter, sort: sort, limit: limit);
        }
        #endregion

        #region 执行其中某一条
        /// <summary>
        /// 执行其中某一条（排队中 --> 执行中）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActivityCouponTask> ExecuteOne(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                               .Inc(x => x.TryCount, 1);
            return await base.FindOneAndUpdateAsync(filter:filter,update:update);
        }
        #endregion

        #region 执行超时重置 待下次处理
        /// <summary>
        /// 执行其中某一条（执行中 --> 排队中）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActivityCouponTask> ResetExecuteOne(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 执行失败
        /// <summary>
        /// 执行失败（执行中 --> 失败）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActivityCouponTask> ExecuteFail(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Failure);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 执行成功  成功后删除数据
        /// <summary>
        /// 执行成功（执行中 --> 成功(完成)）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActivityCouponTask> ExecuteSuccess(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Success);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DelExecuteSuccess(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            await base.DeleteOneAsync(filter: filter);
        }
        #endregion

    }
}
