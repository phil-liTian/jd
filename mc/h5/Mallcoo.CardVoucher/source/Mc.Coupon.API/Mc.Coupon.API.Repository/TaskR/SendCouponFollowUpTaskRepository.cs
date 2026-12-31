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
    /// 发券接口后续流程补全任务 - 异步仓储
    /// </summary>
    public class SendCouponFollowUpTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponFollowUpTask, string>
    {
        /// <summary>
        /// 添加一条任务
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task Add(SendCouponFollowUpTask entity)
        {
            await InsertAsync(entity);
        }
    }
}
