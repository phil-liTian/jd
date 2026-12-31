using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Driver.Core;
using MongoDB.Driver.Builders;

namespace Mc.Custom.MP.Repository
{
    public class XYTGHGiftCouponSettingRepository : CustomBaseRepository_Mongo<XYTGHGiftCouponSetting, long>
    {
        public async Task SaveOne(XYTGHGiftCouponSetting entity)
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

        public async Task<Tuple<long, List<XYTGHGiftCouponSetting>>> GetListAsync(long mallId, string cardVoucherRuleID, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.IsDel == false);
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
            if (startStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.StartTime >= startStartTime.Value));
            }
            if (endStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.StartTime <= endStartTime.Value));
            }
            if (startEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.EndTime >= startEndTime.Value));
            }
            if (endEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.EndTime <= endEndTime.Value));
            }

            var count = await CountAsync(filter);
            var list = await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<XYTGHGiftCouponSetting>>(count, list);
        }

        public async Task<Tuple<long, List<XYTGHGiftCouponSetting>>> GetListGroupByActivityAsync(long mallId, string cardVoucherRuleID, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.IsDel == false);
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
            if (startStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.StartTime >= startStartTime.Value));
            }
            if (endStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.StartTime <= endStartTime.Value));
            }
            if (startEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.EndTime >= startEndTime.Value));
            }
            if (endEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.EndTime <= endEndTime.Value));
            }

            //var count = await CountAsync(filter,);

            //var data = await GetCollection().Aggregate().Match(filter).Group( o => o.ActivityID, p => new XYTGHGiftCouponSetting{
            //    ActivityID = p.Select(o => o.ActivityID).First(),
            //}).ToListAsync();

            var allDatas = await GetListAsync(filter: filter, sort: sort);

            var allDataDic = new Dictionary<string, XYTGHGiftCouponSetting>();
            foreach (var item in allDatas)
            {
                var _key = $"{item.ActivityID}_{item.StartTime}_{item.EndTime}";
                if (!allDataDic.ContainsKey(_key))
                {
                    allDataDic.Add(_key, item);
                }
            }

            //var data = await GetCollection().Aggregate().Match(filter).Group().ToListAsync();

            //ProjectionDefinition<XYTGHGiftCouponSetting,object> group = "{'_id':{ActivityID:'$ActivityID',StartTime:'$StartTime',EndTime:'$EndTime'}}";
            //var data2 = AggregateAsync<object>(filter, group);

            //var group = Projection.


            //var list = await AggregateAsync<XYTGHGiftCouponSetting, long>(filter: filter, group: p, sortExp: o => o.ActivityID, sortType: MongoDB.Repository.SortType.Descending, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            //var list = await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var result = new Tuple<long, List<XYTGHGiftCouponSetting>>(allDataDic.Count, allDataDic.Values.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList());


            return result;
        }

        public async Task<List<XYTGHGiftCouponSetting>> GetListBySameActivityAsync(long mallId, XYTGHGiftCouponSetting entity)
        {
            return await GetListAsync(o => o.MallID == mallId && o.ActivityID == entity.ActivityID && o.StartTime == entity.StartTime && o.EndTime == entity.EndTime);
        }
    }
}
