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
    /// 卡券用户信息补全任务
    /// </summary>
    [Obsolete("改为使用CouponUserComplementTaskRepository")]
    public class MakeCouponUserTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<MakeCouponUserTask, string>
    {
        public async Task Add(MakeCouponUserTask entity)
        {
            await InsertAsync(entity);
        }

        public async Task AddBatch(List<MakeCouponUserTask> mctList)
        {
            await InsertBatchAsync(mctList);
        }
    }
}
