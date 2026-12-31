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
    /// 后台发券调用发券接口请求任务表 异步仓储
    /// </summary>
    public class MPSendRequestTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<MPSendRequestTask, string>
    {
        #region 获取指定待处理的任务
        /// <summary>
        /// 获取指定待处理的任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MPSendRequestTask> GetByLock(string id)
        {
            var filter = Filter.Where(x => x.ID == id && (!x.IsLock || x.LockTime <= DateTime.Now.AddSeconds(-30)));
            var update = Update.Set(x => x.IsLock, true).Set(x => x.LockTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 完成任务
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

        #region 任务执行失败
        /// <summary>
        /// 任务执行失败
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task Fail(MPSendRequestTask entity)
        {
            var filter = Filter.Where(x => x.ID == entity.ID);
            var update = Update.Set(x => x.IsLock, false)
                .Set(x => x.IsSuccess, false)
                .Set(x => x.CouponResponseJson, entity.CouponResponseJson);

            await UpdateOneAsync(filter, update);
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

        /// <summary>
        /// 推送到hangfire中失败的任务批量处理
        /// </summary>
        /// <param name="ids">任务ID集合</param>
        /// <returns></returns>
        public async Task PushToHFError(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.IsHFError, true).Inc(x => x.PushHFCount, 1);
            await UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 推送到hangfire中成功的任务批量处理（将失败的任务重新更新为成功）
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task PushToHFSuccess(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.IsHFError);
            var update = Update.Set(x => x.IsHFError, false).Inc(x => x.PushHFCount, 1);
            await UpdateManyAsync(filter, update);
        }

        #region 后台发券任务相关操作方法
        /// <summary>
        /// 批量新增后台发券任务
        /// </summary>
        /// <param name="sendTaskList">实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<MPSendRequestTask> sendTaskList)
        {
            await InsertBatchAsync(sendTaskList, WriteConcern.Acknowledged);
        }
        #endregion

        #region 推送到hangfire中失败的任务重试 相关操作方法
        public async Task<List<MPSendRequestTask>> GetListByHFError()
        {
            /**
             * 注：
             * 1. MPPICRID:[138151,138353,152947]，这几条失败的任务没有重试，是因为商场没找，如果直接重试可能会有问题（造成重发或者券已过期）
             * 2. MMPICRID:[155044]是商场找的需要重试的任务
             * 3. IsHFError == true 是正常流程中，把任务压入hangfire失败后需要重试的数据
             */

            //var filter = Filter.Where(x => x.IsHFError || x.MPPutInCouponRuleID == 155044);
            var filter = Filter.Where(x => x.IsHFError);
            return await GetListAsync(filter: filter, limit: 300);
        }
        #endregion
    }
}
