using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Repository
{
    public class GiftExchangeRecordLogRepo : GiftBaseRepository_Mongo<GiftExchangeRecordLog, string>
    {
     
        /// <summary>
        /// 添加兑礼记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task AddModel(GiftExchangeRecordLog model)
        {
            await InsertAsync(model);
        }

        public async Task<GiftExchangeRecordLog> GetModel(long rid)
        {
            return await GetAsync(Filter.Where(e=>e.RecordID == rid));
        }

        public async Task UpdateModel(GiftExchangeRecordLog model)
        {
            await UpdateOneAsync(Filter.Where(e=>e.ID == model.ID),model);
        }
    }
}
