using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DataSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.DataSync
{
    public class ProjectDataSyncLogRepostory : CustomBaseRepository_Mongo<ProjectDataSyncLog, long>
    {
        public async Task CreateSyncLog(ProjectDataSyncLog syncLog)
        {
            await InsertAsync(syncLog);
        }

        public async Task<ProjectDataSyncLog> GetSyncLog(string projectCode)
        {
            return await GetAsync(s => s.ProjectCode == projectCode);
        }

        public async Task<ProjectDataSyncLog> GetSyncLog(long mallID)
        {
            return await GetAsync(s => s.MallID == mallID);
        }

        public async Task UpdateSyncLog(ProjectDataSyncLog syncLog)
        {
            syncLog.LastSyncTime = DateTime.Now;
            await UpdateOneAsync(s => s.ID == syncLog.ID, syncLog);
        }
    }
}
