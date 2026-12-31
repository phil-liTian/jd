using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public  class ExchangeStatisticsByDayRepo : GiftBaseRepository_Mongo<ExchangeStatisticsByDay, string>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ExchangeStatisticsByDayRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        public async Task<ExchangeStatisticsByDay> UpdateExchangedCount(long gid,  int operCount, DateTime exchangeTime)
        {
            var exchangeDate = exchangeTime.ToString("yyyyMMdd");
            var query = Filter.Where(e => e.GiftID == gid && e.ID == $"{gid}-{exchangeDate}"&&e.Count>-operCount);
            var insert = Builders<ExchangeStatisticsByDay>.Update
                    .Set(g=>g.ID, $"{gid}-{exchangeDate}")
                    .Set(g => g.GiftID, gid)
                    .Inc(s => s.Count, operCount)
                    .Set(g => g.ExchangeData, long.Parse(exchangeDate));
            return await FindOneAndUpdateAsync(query, insert, true);
        }

        /// <summary>
        /// 获取当天的礼品兑换量
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ExchangeStatisticsByDay>> getExchangeStatisticsByDayList(List<long> ids) {
            var query = Filter.Where(e => ids.Contains(e.GiftID) && e.ExchangeData == long.Parse(DateTime.Now.ToString("yyyyMMdd")));
            return await GetListAsync(query);
        }
    }
}
