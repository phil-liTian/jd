using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    /// <summary>
    /// 券撤销核销记录 - 业务处理完成后应删除。
    /// </summary>
    public class CouponCancelUseRecordRepo : CustomBaseRepository_Mongo<CouponCancelUseRecord, long>
    {
        public async Task SaveOne(CouponCancelUseRecord entity)
        {
            var old = await GetAsync(o => o.MallID == entity.MallID && o.CouponID == entity.CouponID);
            if (old != null)
            {
                old.UseCancelTime = entity.UseCancelTime;
                await UpdateOneAsync(o => o.ID == old.ID, update: Update.Set(o => o.UseCancelTime, old.UseCancelTime));
            }
            else
            {
                await InsertAsync(entity);
            }
        }
    }
}
