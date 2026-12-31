using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.TaskR
{
    public class CouponUserComplementTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponUserComplementTask, long>
    {
        public async Task Add(CouponUserComplementTask entity)
        {
            await InsertAsync(entity);
        }

        public async Task AddBatch(List<CouponUserComplementTask> mctList)
        {
            await InsertBatchAsync(mctList);
        }
    }
}
