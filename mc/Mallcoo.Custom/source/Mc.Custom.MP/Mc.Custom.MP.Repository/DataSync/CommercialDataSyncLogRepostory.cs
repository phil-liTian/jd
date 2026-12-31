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
    public class CommercialDataSyncLogRepostory : CustomBaseRepository_Mongo<CommercialDataSyncLog, long>
    {
        public async Task CreateSyncLogS(List<CommercialDataSyncLog> syncLogs)
        {
            await InsertBatchAsync(syncLogs);
        }

        public async Task<CommercialDataSyncLog> GetSyncLog(long mallID, string commercialCode)
        {
            return await GetAsync(s => s.MallID == mallID && s.CommercialCode == commercialCode);
        }

        public async Task<Tuple<List<CommercialDataSyncLog>, long>> GetCommercialDataSyncLogs(long? mallID, string commercialName, string commercialCode, string commercialLevel, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, commercialName, commercialCode, commercialLevel, offlineSyncStatus, onlineSyncStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.LastSyncTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<CommercialDataSyncLog>, long>(list, count);
        }

        private FilterDefinition<CommercialDataSyncLog> GetFilter(long? mallID, string commercialName, string commercialCode, string commercialLevel, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID.Value));
            }
            if (!string.IsNullOrWhiteSpace(commercialName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CommercialName.Contains(commercialName)));
            }
            if (!string.IsNullOrWhiteSpace(commercialCode))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CommercialCode.Equals(commercialCode)));
            }
            if (!string.IsNullOrWhiteSpace(commercialLevel))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CommercialLevel.Equals(commercialLevel)));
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

        public async Task UpdateSyncLog(CommercialDataSyncLog dataSyncLog)
        {
            await UpdateOneAsync(s => s.ID == dataSyncLog.ID, dataSyncLog);
        }
    }
}
