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
            await UpdateOneAsync(s => s.ID == syncLog.ID, syncLog);
        }

        public async Task<Tuple<List<ProjectDataSyncLog>, long>> GetProjectDataSyncLogs(long? mallID, long? privateMid, string projectCode, string projectName, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, privateMid, projectCode, projectName, offlineSyncStatus, onlineSyncStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.LastSyncTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<ProjectDataSyncLog>, long>(list, count);
        }

        private FilterDefinition<ProjectDataSyncLog> GetFilter(long? mallID, long? privateMid, string projectCode, string projectName, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID.Value));
            }
            if (privateMid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.PrivateMid == privateMid.Value));
            }
            if (!string.IsNullOrWhiteSpace(projectCode))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ProjectCode.Equals(projectCode)));
            }
            if (!string.IsNullOrWhiteSpace(projectName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ProjectName.Contains(projectName)));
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
