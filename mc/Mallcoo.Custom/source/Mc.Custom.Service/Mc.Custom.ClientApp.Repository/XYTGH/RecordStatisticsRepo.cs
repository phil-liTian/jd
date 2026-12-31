using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BirthdayGift;
using Mc.Custom.Entity.Deposit;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XYTGH
{
    public class RecordStatisticsRepo : CustomBaseRepository_Mongo<RecordStatistics, string>
    {

        public async Task<RecordStatistics> UpdateExchangedCount(long gid, long uid, long couponChannel)
        {
            var query = Filter.Where(e => e.CouponGroupID == gid && e.UID == uid);
            //生日礼，增加时间校验
            //今年的领取记录；未领过
            if (couponChannel == 27)
            {
                var year = DateTime.Now.Year;
                var month = DateTime.Now.Month;
                DateTime start = new DateTime(year, 1, 1);
                DateTime end = start.AddYears(1).AddSeconds(-1);
                query = Filter.And(query, Filter.Gte(o => o.LastExchangeTime, start));
                query = Filter.And(query, Filter.Lte(o => o.LastExchangeTime, end));
            }

            var statics = await base.GetAsync(query);
            if (statics != null)
            {
                query = Filter.And(query, Filter.Where(e => e.Count <= 0));
                var update = Builders<RecordStatistics>.Update.Inc(s => s.Count, 1).Set(g => g.LastExchangeTime, DateTime.Now);
                statics = await FindOneAndUpdateAsync(query, update);
                return statics;
            }
            else
            {
                var insert = Builders<RecordStatistics>.Update.Set(g => g.UID, uid)
                    .Set(g => g.CouponGroupID, gid)
                    .Inc(s => s.Count, 1)
                    .Set(g => g.FirstExchangeTime, DateTime.Now)
                    .Set(g => g.LastExchangeTime, DateTime.Now);

                statics = await FindOneAndUpdateAsync(query, insert, true);
                if (statics.Count > 1)
                {
                    return null;//已领取 不能再领
                }
                return statics;
            }
        }

        public async Task<RecordStatistics> UpdateExchangedCountByID(string id, int count)
        {
            var query = Filter.Where(e => e.ID == id);
            var update = Builders<RecordStatistics>.Update.Inc(s => s.Count, count);
            return await FindOneAndUpdateAsync(query, update);
        }
    }

}
