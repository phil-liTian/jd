using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class CouponSyncErrorRecordRepo<T> : MLong_CustomRepostory<CouponSyncErrorRecord<T>>
    {
        public CouponSyncErrorRecordRepo() : base(nameof(CouponSyncErrorRecord))
        {

        }
        public async Task<List<CouponSyncErrorRecord<T>>> GetListAsync(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            return await GetListAsync(filter, limit: pageSize, skip: ((pageIndex - 1) * pageSize));
        }
    }
}
