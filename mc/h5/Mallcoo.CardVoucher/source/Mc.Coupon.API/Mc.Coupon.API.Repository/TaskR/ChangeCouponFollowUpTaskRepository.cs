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
    /// 券变更（核销/核销回滚/作废）后续流程补全任务 - 异步仓储
    /// </summary>
    public class ChangeCouponFollowUpTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<ChangeCouponFollowUpTask, string>
    {
        /// <summary>
        /// 添加一条任务
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task Add(ChangeCouponFollowUpTask entity)
        {
            await InsertAsync(entity);
        }
    }
}
