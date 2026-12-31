using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DataSync;
using Mc.Custom.Enum.DataSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.DataSync
{
    public class ShopDataSyncLogRepostory : CustomBaseRepository_Mongo<ShopDataSyncLog, long>
    {
        public async Task CreateSyncLog(ShopDataSyncLog syncLog)
        {
            syncLog.DevSyncStatus = Enum.DataSync.DataSyncStatus.None;
            syncLog.SyncTime = DateTime.Now;
            syncLog.LastSyncTime = DateTime.Now;
            await InsertAsync(syncLog);
        }

        public async Task<ShopDataSyncLog> GetSyncLog(long mallID, string shopCode)
        {
            return await GetAsync(f => f.MallID == mallID && f.ShopCode == shopCode && f.OnlineSyncStatus == DataSyncStatus.Success);
        }

        public async Task<List<ShopDataSyncLog>> GetSyncLogs(long mallID)
        {
            return await GetListAsync(f => f.MallID == mallID);
        }

        public async Task<List<ShopDataSyncLog>> GetSyncLogs(long mallID, DataSyncStatus offline, DataSyncStatus online)
        {
            return await GetListAsync(f => f.MallID == mallID && f.OfflineSyncStatus == offline && f.OnlineSyncStatus == online);
        }

        public async Task UpdateSyncLog(ShopDataSyncLog syncLog)
        {
            syncLog.LastSyncTime = DateTime.Now;
            await UpdateOneAsync(s => s.ID == syncLog.ID, syncLog);
        }

    }
}
