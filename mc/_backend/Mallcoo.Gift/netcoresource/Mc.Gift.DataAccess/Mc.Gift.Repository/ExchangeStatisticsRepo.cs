using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class ExchangeStatisticsRepo : GiftBaseRepository_Mongo<ExchangeStatistics, string>
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExchangeStatisticsRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        public async Task<ExchangeStatistics> UpdateExchangedCount(long mallId,long gid, long uid, int operCount, int maxCount, DateTime? startTime, DateTime? endTime)
        {
            var query = Filter.Where(e => e.GiftID == gid && e.UID == uid);
            if (startTime.HasValue)
            {
                query = Filter.And(query, Filter.Where(e => e.LastExchangeTime >= startTime));
            }
            if (endTime.HasValue)
            {
                query = Filter.And(query, Filter.Where(e => e.LastExchangeTime < endTime));
            }

            var statics = await base.GetAsync(query);
            if (statics != null)
            {
                query = Filter.And(query, Filter.Where(e => e.Count <= (maxCount - operCount)));
                var update = Builders<ExchangeStatistics>.Update.Inc(s => s.Count, operCount).Set(g => g.LastExchangeTime, DateTime.Now).Set(g=>g.MallID, mallId);
                statics = await FindOneAndUpdateAsync(query, update);
                return statics;
            }
            else
            {
                var insert = Builders<ExchangeStatistics>.Update.Set(g => g.UID, uid)
                    .Set(g => g.GiftID, gid)
                    .Inc(s => s.Count, operCount)
                    .Set(g => g.FirstExchangeTime, DateTime.Now)
                    .Set(g => g.LastExchangeTime, DateTime.Now).Set(g => g.MallID, mallId);

                statics =  await FindOneAndUpdateAsync(query, insert, true);
                if(statics.Count > maxCount)
                {
                    await FindOneAndUpdateAsync(e => e.ID == statics.ID, Builders<ExchangeStatistics>.Update.Inc(s => s.Count, -operCount));
                    return null;
                }
                return statics;
            }
        }

        public async Task<ExchangeStatistics> UpdateExchangedCountByID(string id,int count)
        {
            return await FindOneAndUpdateAsync(e => e.ID == id, Builders<ExchangeStatistics>.Update.Inc(s => s.Count, count));
        }
    }
}
