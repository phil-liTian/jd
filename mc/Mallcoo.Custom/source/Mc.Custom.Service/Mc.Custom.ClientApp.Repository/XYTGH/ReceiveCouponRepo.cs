using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BirthdayGift;
using Mc.Custom.Entity.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XYTGH
{
    public class ReceiveCouponRepo : CustomBaseRepository_Mongo<ReceiveCouponRecord, long>
    {
        public async Task<List<ReceiveCouponRecord>> GetReceiveCouponRecord(long mallID, long? uid, long? couponChannel)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.UID == uid));
            }
            if (couponChannel.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CouponChannel == couponChannel));
            }
            //if (birthday.HasValue)
            //{
                var year = DateTime.Now.Year;
                var month = DateTime.Now.Month;
                DateTime start = new DateTime(year, 1, 1);
                DateTime end = start.AddYears(1).AddSeconds(-1);
                filter = Filter.And(filter, Filter.Gte(o => o.CreateTime, start));
                filter = Filter.And(filter, Filter.Lte(o => o.CreateTime, end));
            //}

            return await base.GetListAsync(filter);
        }

        public async Task<List<ReceiveCouponRecord>> GetReceiveCouponRecordByCardID(long mallID, long? uid, long? couponChannel, long? cardID)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.UID == uid));
            }
            if (couponChannel.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CouponChannel == couponChannel));
            }
            if (cardID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CardID == cardID));
            }

            return await base.GetListAsync(filter);
        }

        public async Task<List<ReceiveCouponRecord>> GetReceiveCouponRecordByGroupID(long mallID, long? uid, long? couponChannel, long? groupID)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.UID == uid));
            }
            if (couponChannel.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CouponChannel == couponChannel));
                //生日礼，增加时间校验
                //今年的领取记录；未领过
                if (couponChannel.Value == 27)
                {
                    var year = DateTime.Now.Year;
                    var month = DateTime.Now.Month;
                    DateTime start = new DateTime(year, 1, 1);
                    DateTime end = start.AddYears(1).AddSeconds(-1);
                    filter = Filter.And(filter, Filter.Gte(o => o.CreateTime, start));
                    filter = Filter.And(filter, Filter.Lte(o => o.CreateTime, end));
                }

            }
            if (groupID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CouponGroupID == groupID));
            }

            return await base.GetListAsync(filter);
        }

    }

}
