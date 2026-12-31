using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DataSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.DataSync
{

    public class CommercialDataSyncLogRepostory : CustomBaseRepository_Mongo<CommercialDataSyncLog, long>
    {
        public async Task CreateSyncLogS(List<CommercialDataSyncLog> syncLogs)
        {
            await InsertBatchAsync(syncLogs);
        }

        public async Task<CommercialDataSyncLog> GetSyncLog(long mallID, string commercialCode,string CommercialLevel)
        {
            return await GetAsync(s => s.MallID == mallID && s.CommercialCode == commercialCode 
                && s.OnlineSyncStatus == Enum.DataSync.DataSyncStatus.Success
                && s.CommercialLevel == CommercialLevel);
        }

        public async Task<CommercialDataSyncLog> GetSyncLog(long mallID, string commercialCode)
        {
            return await GetAsync(s => s.MallID == mallID && s.CommercialCode == commercialCode);
        }

        public async Task UpdateSyncLog(CommercialDataSyncLog dataSyncLog)
        {
            dataSyncLog.LastSyncTime = DateTime.Now;
            await UpdateOneAsync(s => s.ID == dataSyncLog.ID, dataSyncLog);
        }
    }
}
