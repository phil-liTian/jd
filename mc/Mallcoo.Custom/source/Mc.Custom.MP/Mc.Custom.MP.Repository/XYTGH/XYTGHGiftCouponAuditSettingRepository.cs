using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class XYTGHGiftCouponAuditSettingRepository : CustomBaseRepository_Mongo<XYTGHGiftCouponAuditSetting, long>
    {
        public async Task SaveOne(XYTGHGiftCouponAuditSetting entity)
        {
            var now = DateTime.Now;
            entity.UpdateTime = now;
            if (entity.ID == 0)
            {
                entity.CreateTime = now;
                entity.Creator = entity.Updator;
                entity.CreatorID = entity.UpdatorID;
                await InsertAsync(entity);
            }
            else
            {
                await UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }

        public async Task DeleteOne(XYTGHGiftCouponAuditSetting entity)
        {
            entity.UpdateTime = DateTime.Now;
            var filter = Filter.Where(o => o.MallID == entity.MallID);
            if (entity.ID == 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.XYTGHGiftCouponSettingID == entity.XYTGHGiftCouponSettingID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(o => o.ID == entity.ID));
            }
            await UpdateOneAsync(filter, Update.Set(o => o.IsDel, true).Set(o => o.UpdateTime, entity.UpdateTime).Set(o => o.Updator, entity.Updator).Set(o => o.UpdatorID, entity.UpdatorID));
        }

        public async Task<Tuple<long, List<XYTGHGiftCouponAuditSetting>>> GetListAsync(long mallId, string cardVoucherRuleID, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            var sort = Sort.Descending(o => o.ID);

            if (!string.IsNullOrEmpty(cardVoucherRuleID))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.CardVoucherRuleNo, cardVoucherRuleID));
            }
            if (!string.IsNullOrEmpty(couponName))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.CouponName, couponName));
            }
            if (!string.IsNullOrEmpty(activityId))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ActivityID, activityId));
            }
            if (!string.IsNullOrEmpty(activityName))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ActivityName, activityName));
            }
            if (!string.IsNullOrEmpty(giftId))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.GiftID, giftId));
            }
            if (!string.IsNullOrEmpty(giftName))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.GiftName, giftName));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.StartTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.EndTime <= endTime.Value));
            }

            var count = await CountAsync(filter);
            var list = await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<XYTGHGiftCouponAuditSetting>>(count, list);
        }

        public async Task<List<XYTGHGiftCouponAuditSetting>> GetListAsync(long mallId, IEnumerable<long> ids)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            filter = Filter.And(filter, Filter.In(o => o.XYTGHGiftCouponSettingID, ids));
            return await GetListAsync(filter: filter);
        }
    }
}
