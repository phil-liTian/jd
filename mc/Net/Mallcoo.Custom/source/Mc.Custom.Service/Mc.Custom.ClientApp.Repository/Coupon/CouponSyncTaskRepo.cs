using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class CouponSyncTaskRepo<T> : MLong_CustomRepostory<CouponSyncTask<T>>
    {
        public CouponSyncTaskRepo() : base("CouponSyncTask")
        {

        }
        public async Task<List<CouponSyncTask<T>>> GetListBySkipIdAsync(long mallId, long id, int pageSize = 1000)
        {
            var filter = Filter.Where(o => o.ID > id);
            if (mallId != 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.MallID == mallId));
            }
            return await GetListAsync(filter, limit: pageSize, sort: Sort.Ascending(o => o.ID));
        }
        public async Task IncTryNumAsync(long id)
        {
            await UpdateOneAsync(Filter.Where(o => o.ID == id), Update.Set(o => o.LastSyncTime, DateTime.Now).Inc(o => o.TryNum, 1));
        }
    }
    public class CouponSyncTaskRepo : CouponSyncTaskRepo<CouponSyncTaskBaseFuncParam>
    {

    }
}
