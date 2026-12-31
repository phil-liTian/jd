using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class XYTGHGiftCouponRecordRepo : CustomBaseRepository_Mongo<XYTGHGiftCouponRecord, long>
    {
        public async Task SaveOne(XYTGHGiftCouponRecord entity)
        {
            var now = DateTime.Now;
            entity.UpdateTime = now;
            if (entity.ID == 0)
            {
                entity.CreateTime = now;

                //重复数据判断
                var _oldData = await GetAsync(o => o.TraceID == entity.TraceID);
                if (_oldData != null && _oldData.ID != 0)
                {
                    entity.ID = _oldData.ID;
                    await UpdateOneAsync(o => o.ID == entity.ID, entity);
                }
                else
                {
                    await InsertAsync(entity);
                }
            }
            else
            {
                await UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }

        public async Task<XYTGHGiftCouponRecord> GetAsync(long mallId, long uid, string traceId)
        {
            return await GetAsync(o => o.MallID == mallId && o.UID == uid && o.TraceID == traceId);
        }
    }
}
