using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DataSync;
using Mc.Custom.Enum.DataSync;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.DataSync
{
    public class ShopDataSyncLogRepostory : CustomBaseRepository_Mongo<ShopDataSyncLog, long>
    {

        public async Task<ShopDataSyncLog> GetSyncLog(long mallID, string shopCode)
        {
            return await GetAsync(f => f.MallID == mallID && f.ShopCode == shopCode);
        }

        public async Task UpdateSyncLog(ShopDataSyncLog syncLog)
        {
            await UpdateOneAsync(s => s.ID == syncLog.ID, syncLog);
        }

        public async Task<Tuple<List<ShopDataSyncLog>, long>> GetShopDataSyncLogs(long? mallID, string shopName, string shopCode, string commercialName, string commercialCode, string commercialID, string parentCommercialName, string parentCommercialCode, string parentOnlineCommercialID, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, shopName, shopCode, commercialName, commercialCode, commercialID, parentCommercialName, parentCommercialCode, parentOnlineCommercialID, offlineSyncStatus, onlineSyncStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.LastSyncTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<ShopDataSyncLog>, long>(list, count);
        }

        private FilterDefinition<ShopDataSyncLog> GetFilter(long? mallID, string shopName, string shopCode, string commercialName, string commercialCode, string commercialID, string parentCommercialName, string parentCommercialCode, string parentOnlineCommercialID, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus)
        {
            var filter = Filter.Empty;

            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID.Value));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            if (!string.IsNullOrWhiteSpace(shopCode))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopCode.Equals(shopCode)));
            }
            if (!string.IsNullOrWhiteSpace(commercialName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CommercialName.Contains(commercialName)));
            }
            if (!string.IsNullOrWhiteSpace(commercialCode))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CommercialCode.Equals(commercialCode)));
            }
            if (!string.IsNullOrWhiteSpace(commercialID))
            {
                filter = Filter.And(filter, Filter.Where(x => x.OnlineCommercialID.Equals(commercialID)));
            }
            if (!string.IsNullOrWhiteSpace(parentCommercialName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ParentCommercialName.Contains(parentCommercialName)));
            }
            if (!string.IsNullOrWhiteSpace(parentCommercialCode))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ParentCommercialCode.Equals(parentCommercialCode)));
            }
            if (!string.IsNullOrWhiteSpace(parentOnlineCommercialID))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ParentOnlineCommercialID.Equals(parentOnlineCommercialID)));
            }
            if (offlineSyncStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.OfflineSyncStatus == offlineSyncStatus.Value));
            }
            if (onlineSyncStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.OnlineSyncStatus == onlineSyncStatus.Value));
            }
            return filter;
        }

    }
}
