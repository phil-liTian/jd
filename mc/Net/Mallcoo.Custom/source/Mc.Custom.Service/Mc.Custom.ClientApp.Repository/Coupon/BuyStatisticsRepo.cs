using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.Coupons.Package;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class BuyStatisticsRepo : CustomBaseRepository_Mongo<BuyStatistics, string>
    {
        public async Task<BuyStatistics> UpdateBuyStatistics(BuyStatistics statics, int maxCount, int operCount = 1)
        {
            var query = Filter.Where(e => e.RuleID == statics.RuleID && e.UID == statics.UID);
            if(await ExistsAsync(query))
            {
                var u_query = Filter.And(query, Filter.Where(e => e.Count <= (maxCount - operCount)));
                var update = Builders<BuyStatistics>.Update.Inc(s => s.Count, operCount).Set(g => g.UpdateTime, DateTime.Now);
                return await FindOneAndUpdateAsync(u_query, update);
            }
            
            var insert = Builders<BuyStatistics>.Update.Set(g => g.UID, statics.UID)
                .Set(g => g.RuleID, statics.RuleID)
                .Set(g => g.Channel, statics.Channel)
                .Set(g => g.MallID, statics.MallID)
                .Inc(s => s.Count, operCount)
                .Set(g => g.UpdateTime, DateTime.Now);
            var new_statics = await FindOneAndUpdateAsync(query, insert, true);
            if (new_statics.Count > maxCount)
            {
                await FindOneAndUpdateAsync(e => e.ID == new_statics.ID, Builders<BuyStatistics>.Update.Inc(s => s.Count, -operCount));
                return null;
            }
            return new_statics;
        }

        public async Task ResetBuyStatisticsByUID(long uid,long ruleId, int count)
        {
            await FindOneAndUpdateAsync(e => e.UID == uid && e.RuleID == ruleId, 
                Builders<BuyStatistics>.Update.Inc(s => s.Count, -count));
        }

        public async  Task ResetBuyStatistics(string limitID, int count)
        {
            await FindOneAndUpdateAsync(e => e.ID == limitID, Builders<BuyStatistics>.Update.Inc(s => s.Count, -count));
        }
    }
}
