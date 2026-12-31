using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 后台发券调用发券接口请求任务表 - 异步仓储
    /// </summary>
    public class MPSendRequestTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<MPSendRequestTask, string>
    {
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
