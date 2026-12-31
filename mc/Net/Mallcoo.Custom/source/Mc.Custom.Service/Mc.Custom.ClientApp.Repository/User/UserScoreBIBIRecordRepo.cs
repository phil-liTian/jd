using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.User;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.User
{
    public class UserScoreBIRecordRepo : CustomBaseRepository_Mongo<UserScoreBIRecord, long>
    {

        public async Task<UserScoreBIRecord> GetBIImportData(long mallId, long shopId, DateTime time, string tradeSerialNo, string posId)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.ShopId == shopId && o.ConsumeTime == time);
            if (!string.IsNullOrWhiteSpace(tradeSerialNo))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.TradeSerialNo, tradeSerialNo));
            }
            if (!string.IsNullOrWhiteSpace(posId))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.PosID, posId));
            }
            return await GetAsync(filter);
        }

        public async Task ReturnByBIImportData(long mallId, long shopId, long id, string returnTradeID, double returnAmount, DateTime returnTime)
        {
            var filter = Filter.Where(o => o.ID == id && o.MallID == mallId && o.ShopId == shopId);
            await UpdateOneAsync(filter, Update.Set(o => o.ReturnTime, returnTime).Set(o => o.ReturnAmount, returnAmount).Set(o => o.ReturnTradeID, returnTradeID).Set(o => o.IsReturn, true));
        }
    }
}
