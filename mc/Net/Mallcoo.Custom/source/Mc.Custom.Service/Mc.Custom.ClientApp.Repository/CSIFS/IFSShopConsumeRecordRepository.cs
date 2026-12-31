using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangShaIFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CSIFS
{
    public class IFSShopConsumeRecordRepository : CustomBaseRepository_Mongo<IFSShopConsumeRecord, long>
    {
        public async Task InsertShopConsume(IFSShopConsumeRecord record)
        {
            var time = record.TradeDateTime.Value;
            record.TradeDate = new DateTime(time.Year, time.Month, time.Day);
            await base.InsertAsync(record);
        }

        public async Task<List<IFSShopConsumeRecord>> GetShopConsumes(long mallId, long userId, List<long> shopIds, DateTime? time)
        {
            var tradeTime = new DateTime(time.Value.Year, time.Value.Month, time.Value.Day);
            return await base.GetListAsync(s => s.MallID == mallId && s.UserID == userId && shopIds.Contains(s.ShopID) && tradeTime == s.TradeDate);
        }

    }
}
