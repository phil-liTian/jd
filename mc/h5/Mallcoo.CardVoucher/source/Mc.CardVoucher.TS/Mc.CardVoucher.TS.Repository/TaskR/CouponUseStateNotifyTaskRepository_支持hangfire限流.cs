using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.TaskR
{
    /// <summary>
    /// 券状态变更通知任务 - 仓储
    /// </summary>
    public class CouponUseStateNotifyTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponUseStateNotifyTask, string>
    {
        #region 批量新增数据
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList">实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponUseStateNotifyTask> entityList)
        {
            await InsertBatchAsync(entityList);
        }
        #endregion

        #region 获取一批待处理的任务
        /// <summary>
        /// 获取一批待处理的任务
        /// </summary>
        /// <returns></returns>
        public async Task<List<CouponUseStateNotifyTask>> GetBatchWait(int limit)
        {
            var filter = Filter.Where(x => !x.IsPressIn);
            return await GetListAsync(filter: filter, limit: limit);
        }
        #endregion

        #region 标记已压入队列任务
        /// <summary>
        /// 标记已压入队列任务
        /// </summary>
        /// <param name="ids">任务主键ID集合</param>
        /// <returns></returns>
        public async Task PressIn(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.IsPressIn, true);

            await UpdateManyAsync(filter, update);
        }
        #endregion

        #region 获取指定待处理的任务
        /// <summary>
        /// 获取指定待处理的任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CouponUseStateNotifyTask> GetByLock(string id)
        {
            var filter = Filter.Where(x => x.ID == id && (!x.IsLock || x.LockTime <= DateTime.Now.AddSeconds(-30)));
            var update = Update.Set(x => x.IsLock, true).Set(x => x.LockTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 根据ID验证对应任务是否还存在
        /// <summary>
        /// 根据ID验证对应任务是否还存在
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<bool> ExistsByID(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            return await ExistsAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="ids">任务主键集合</param>
        /// <returns></returns>
        public async Task Finish(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            await DeleteManyAsync(filter);
        }
        #endregion
    }
}
