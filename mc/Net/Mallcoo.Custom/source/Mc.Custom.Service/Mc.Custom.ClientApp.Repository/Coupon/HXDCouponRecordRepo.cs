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
    public class HXDCouponRecordRepo : CustomBaseRepository_Mongo<HXDCouponRecord, long>
    {
        public async Task<List<HXDCouponRecord>> GetCouponRecordAsync(long mallID, long userID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == userID);
            var sort = Sort.Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort);
            return list;
        }

        public async Task<HXDCouponRecord> GetCouponRecordByTradeSerialNo(long mallID, string tradeSerialNo)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.TradeSerialNo == tradeSerialNo);
            var record = await base.GetAsync(filter);
            return record;
        }
        public async Task<HXDCouponRecord> GetCouponRecordByRefundTradeSerialNo(long mallID, string tradeSerialNo)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.RefundTradeSerialNo == tradeSerialNo);
            var record = await base.GetAsync(filter);
            return record;
        }


        public async Task<List<HXDCouponRecord>> GetCouponRecordBySingleDay(long mallID, long userID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == userID);

            var nowDate = DateTime.Now;
            var startTime = nowDate.Date;
            var endTime = startTime.AddDays(1).AddSeconds(-1);

            filter = Filter.And(filter, Filter.Lte(e => e.CreatTime, endTime));
            filter = Filter.And(filter, Filter.Gte(e => e.CreatTime, startTime));
            var sort = Sort.Descending(x => x.ID);
            return await GetListAsync(filter, null, sort);
        }

        public async Task<List<HXDCouponRecord>> GetCouponRecordByPeriod(long mallID, long userID, DateTime? startTime, DateTime? endTime)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == userID);
            filter = Filter.And(filter, Filter.Lte(e => e.CreatTime, endTime.Value));
            filter = Filter.And(filter, Filter.Gte(e => e.CreatTime, startTime.Value));
            var sort = Sort.Descending(x => x.ID);
            return await GetListAsync(filter, null, sort);
        }








    }
}
