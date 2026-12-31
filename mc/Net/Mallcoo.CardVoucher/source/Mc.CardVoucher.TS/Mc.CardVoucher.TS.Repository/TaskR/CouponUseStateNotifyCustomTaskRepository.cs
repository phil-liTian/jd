using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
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
    /// 定制的券状态变更通知任务表
    /// 用于及时处理特定通知（比如薛彦要求的功能：接收某个指定商场的所有停车券的发券mq，然后去调用第三方接口发券让用户车辆出场可用）
    /// </summary>
    public class CouponUseStateNotifyCustomTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponUseStateNotifyCustomTask, string>
    {
        private readonly List<CouponChangeType> changeTypeReceive = new List<CouponChangeType>() { CouponChangeType.Receive };

        /// <summary>
        /// 获取一批待处理的任务（发券）
        /// </summary>
        /// <returns></returns>
        public async Task<List<CouponUseStateNotifyCustomTask>> GetPendingReceive(int limit)
        {
            var filter = GetPendingFilter(changeTypeReceive);
            return await GetListAsync(filter: filter, limit: limit);
        }

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="ids">任务主键集合</param>
        /// <returns></returns>
        public async Task Finish(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            await DeleteManyAsync(filter);
        }

        /// <summary>
        /// 获取待处理任务的查询条件
        /// </summary>
        /// <param name="changeTypes">券变更类别集合</param>
        /// <returns></returns>
        private FilterDefinition<CouponUseStateNotifyCustomTask> GetPendingFilter(IEnumerable<CouponChangeType> changeTypes)
        {
            //仅处理 5 秒前的任务，防止数据刚生成就去处理任务，会因为主从同步延迟导致的推送消息数据不全的情况
            var filter = Filter.Where(x => changeTypes.Contains(x.ChangeType) && x.CreateTime <= DateTime.Now.AddSeconds(-5));
            return filter;
        }
        #endregion

        #region 批量新增数据
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList">实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponUseStateNotifyCustomTask> entityList)
        {
            await InsertBatchAsync(entityList);
        }
        #endregion
    }
}
