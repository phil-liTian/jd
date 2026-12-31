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
    /// 发券接口后续流程补全任务 - 异步仓储
    /// </summary>
    public class SendCouponFollowUpTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponFollowUpTask, string>
    {
        #region 发券接口后续流程塞入Hangfire的周期性任务
        /// <summary>
        /// 获取一批待执行的任务
        /// </summary>
        /// <param name="limit">每批次获取的数量</param>
        /// <returns></returns>
        public async Task<List<SendCouponFollowUpTask>> GetWait(int limit)
        {
            var filter = Filter.Where(x => !x.IsPressIn);

            return await GetListAsync(filter, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 标记已压入队列任务
        /// </summary>
        /// <param name="ids">任务主键ID集合</param>
        /// <returns></returns>
        public async Task PressIn(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.IsPressIn, true);

            await UpdateManyAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

        #region 发券接口后续步骤补全
        /// <summary>
        /// 获取指定待处理的任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SendCouponFollowUpTask> GetByLock(string id)
        {
            var filter = Filter.Where(x => x.ID == id && (!x.IsLock || x.LockTime <= DateTime.Now.AddSeconds(-30)));
            var update = Update.Set(x => x.IsLock, true).Set(x => x.LockTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="id">任务主键ID</param>
        /// <returns></returns>
        public async Task Finish(string id)
        {
            await DeleteOneAsync(id);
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
    }
}
