using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using Mc.Custom.Enum.DataSync;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.YXCMEGA
{
    public class GradeChangeDataSyncRepostory : CustomBaseRepository_Mongo<GradeChangeDataSync, string>
    {
        public async Task<Tuple<List<GradeChangeDataSync>, long>> GetGradeChangeDataSyncLogs(long mallID, string mobile, string memberId, string beforeGradeID, string afterGradeID, string beforeGradeName, string afterGradeName, DateTime? startTime, DateTime? endTime, DataSyncStatus? syncStatus, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, mobile, memberId, beforeGradeID, afterGradeID, beforeGradeName, afterGradeName, startTime, endTime, syncStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.SyncDatetime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<GradeChangeDataSync>, long>(list, count);
        }

        private FilterDefinition<GradeChangeDataSync> GetFilter(long mallID, string mobile, string memberId, string beforeGradeID, string afterGradeID, string beforeGradeName, string afterGradeName, DateTime? startTime, DateTime? endTime, DataSyncStatus? syncStatus)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile.Equals(mobile)));
            }
            if (!string.IsNullOrWhiteSpace(memberId))
            {
                filter = Filter.And(filter, Filter.Where(x => x.MemberId.Equals(memberId)));
            }
            if (!string.IsNullOrWhiteSpace(beforeGradeID))
            {
                filter = Filter.And(filter, Filter.Where(x => x.BeforeGradeID.Equals(beforeGradeID)));
            }
            if (!string.IsNullOrWhiteSpace(beforeGradeName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.BeforeGradeName.Contains(beforeGradeName)));
            }
            if (!string.IsNullOrWhiteSpace(afterGradeID))
            {
                filter = Filter.And(filter, Filter.Where(x => x.AfterGradeID.Equals(afterGradeID)));
            }
            if (!string.IsNullOrWhiteSpace(afterGradeName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.AfterGradeName.Contains(afterGradeName)));
            }
            if (syncStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SyncStatus == syncStatus.Value));
            }
            if (startTime.HasValue && endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ChangeDatetime >= startTime.Value && x.ChangeDatetime <= endTime.Value));
            }
            return filter;
        }
    }
}
