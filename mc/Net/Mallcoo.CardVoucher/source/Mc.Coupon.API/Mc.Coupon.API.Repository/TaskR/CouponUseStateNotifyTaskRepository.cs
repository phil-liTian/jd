using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.TaskR
{
    /// <summary>
    /// 券状态变更通知任务 - 仓储
    /// </summary>
    public class CouponUseStateNotifyTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponUseStateNotifyTask, string>
    {
        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="couponUseStateNotifyTasks">券状态变更通知任务实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponUseStateNotifyTask> couponUseStateNotifyTasks)
        {
            await InsertBatchAsync(couponUseStateNotifyTasks);
        }
    }
}
