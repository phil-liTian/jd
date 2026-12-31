using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class XYTGHGiftCouponRecordRepository : CustomBaseRepository_Mongo<XYTGHGiftCouponRecord, long>
    {
        public async Task SaveOne(XYTGHGiftCouponRecord entity)
        {
            var now = DateTime.Now;
            entity.UpdateTime = now;
            if (entity.ID == 0)
            {
                entity.CreateTime = now;
                await InsertAsync(entity);
            }
            else
            {
                await UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }

        public async Task<Tuple<long, List<XYTGHGiftCouponRecord>>> GetListAsync(long mallId, string cardVoucherRuleNo = "", string couponName = "", string activityId = "", string activityName = "", string giftId = "", string giftName = "", DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, string TraceID = "", DateTime? startSendTime = null, DateTime? endSendTime = null, bool? hasSetting = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            var sort = Sort.Descending(o => o.ID);

            if (!string.IsNullOrEmpty(cardVoucherRuleNo))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.CardVoucherRuleNo, cardVoucherRuleNo));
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
            if (startStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityStartTime >= startStartTime));
            }
            if (endStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityStartTime <= endStartTime));
            }
            if (startEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityEndTime >= startEndTime));
            }
            if (endEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityEndTime <= endEndTime));
            }
            if (!string.IsNullOrEmpty(TraceID))
            {
                filter = Filter.And(filter, Filter.Where(o => o.TraceID == TraceID));
            }

            if (startSendTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.SendTime >= startSendTime));
            }
            if (endSendTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.SendTime <= endSendTime));
            }
            if (hasSetting.HasValue)
            {
                if (hasSetting.Value == true)
                {
                    filter = Filter.And(filter, Filter.Ne(o => o.XYTGHGiftCouponSettingID, 0));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Eq(o => o.XYTGHGiftCouponSettingID, 0));
                }
            }

            var count = await CountAsync(filter);
            var list = await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<XYTGHGiftCouponRecord>>(count, list);
        }

        public async Task<Tuple<long, List<XYTGHGiftCouponRecord>>> GetListAsync(long mallId, IEnumerable<long> cardVoucherRuleIds = null, IEnumerable<string> cardVoucherRuleNos = null, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 0)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            var sort = Sort.Descending(o => o.ID);

            if (cardVoucherRuleNos != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.CardVoucherRuleNo, cardVoucherRuleNos));
            }

            if (cardVoucherRuleIds != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.CardVoucherRuleID, cardVoucherRuleIds));
            }

            if (startStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityStartTime >= startStartTime));
            }
            if (endStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityStartTime <= endStartTime));
            }
            if (startEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityEndTime >= startEndTime));
            }
            if (endEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ActivityEndTime <= endEndTime));
            }

            var count = await CountAsync(filter);
            var list = await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<XYTGHGiftCouponRecord>>(count, list);
        }

        public async Task<List<XYTGHGiftCouponRecord>> GetListAsync(long mallId, IEnumerable<long> settingIds)
        {
            var filter = Filter.Where(o => o.MallID == mallId);

            if (settingIds != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.XYTGHGiftCouponSettingID, settingIds));
            }

            return await GetListAsync(filter: filter);
        }

        /// <summary>
        /// 获取有同步配置的券列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startSendTime"></param>
        /// <param name="endSendTime"></param>
        /// <returns></returns>
        public async Task<List<XYTGHGiftCouponRecord>> GetListHasSettingAsync(long mallId, DateTime startSendTime, DateTime endSendTime)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.XYTGHGiftCouponSettingID != 0 && o.SendTime >= startSendTime && o.SendTime <= endSendTime);
            return await GetListAsync(filter: filter);
        }
    }
}
