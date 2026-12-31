using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 异步仓储
    /// </summary>
    public class CouponExpireTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponExpireTask, long>
    {
        public async Task AddBatch(List<CouponExpireTask> couponExpireTasks)
        {
            await InsertBatchAsync(couponExpireTasks);
        }
    }
}
