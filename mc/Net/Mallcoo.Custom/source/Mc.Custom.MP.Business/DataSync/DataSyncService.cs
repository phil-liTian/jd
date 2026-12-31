using Mc.Custom.Entity.DataSync;
using Mc.Custom.Entity.YXCMEGA;
using Mc.Custom.Enum.DataSync;
using Mc.Custom.MP.Repository.DataSync;
using Mc.Custom.MP.Repository.YXCMEGA;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.DataSync
{
    public class DataSyncService : BaseBusiness
    {
        private static ProjectDataSyncLogRepostory ProjectDataSync => RepositoryContainer.Resolve<ProjectDataSyncLogRepostory>();

        private static CommercialDataSyncLogRepostory CommercialDataSync => RepositoryContainer.Resolve<CommercialDataSyncLogRepostory>();

        private static ShopDataSyncLogRepostory ShopDataSyncLog => RepositoryContainer.Resolve<ShopDataSyncLogRepostory>();

        private static GradeChangeDataSyncRepostory GradeChangeDataSyncRepostory => RepositoryContainer.Resolve<GradeChangeDataSyncRepostory>();

        public async Task<Tuple<List<ProjectDataSyncLog>, long>> GetProjectDataSyncLogs(long? mallID, long? privateMid, string projectCode, string projectName, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, int pageindex, int pagesize)
        {
            return await ProjectDataSync.GetProjectDataSyncLogs(mallID, privateMid, projectCode, projectName, offlineSyncStatus, onlineSyncStatus, pageindex, pagesize);
        }

        public async Task<Tuple<List<ShopDataSyncLog>, long>> GetShopDataSyncLog(long? mallID, string shopName, string shopCode, string commercialName, string commercialCode, string commercialID, string parentCommercialName, string parentCommercialCode, string parentOnlineCommercialID, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, int pageindex, int pagesize)
        {
            return await ShopDataSyncLog.GetShopDataSyncLogs(mallID, shopName, shopCode, commercialName, commercialCode, commercialID, parentCommercialName, parentCommercialCode, parentOnlineCommercialID, offlineSyncStatus, onlineSyncStatus, pageindex, pagesize);
        }

        public async Task<Tuple<List<CommercialDataSyncLog>, long>> GetCommercialDataSyncLogs(long? mallID, string commercialName, string commercialCode, string commercialLevel, DataSyncStatus? offlineSyncStatus, DataSyncStatus? onlineSyncStatus, int pageindex, int pagesize)
        {
            return await CommercialDataSync.GetCommercialDataSyncLogs(mallID, commercialName, commercialCode, commercialLevel, offlineSyncStatus, onlineSyncStatus, pageindex, pagesize);
        }

        public async Task<Tuple<List<GradeChangeDataSync>, long>> GetGradeChangeDataSyncLogs(long mallID, string mobile, string memberId, string beforeGradeID, string afterGradeID, string beforeGradeName, string afterGradeName, DateTime? startTime, DateTime? endTime, DataSyncStatus? syncStatus, int pageindex, int pagesize)
        {
            return await GradeChangeDataSyncRepostory.GetGradeChangeDataSyncLogs(mallID, mobile, memberId, beforeGradeID, afterGradeID, beforeGradeName, afterGradeName, startTime, endTime, syncStatus, pageindex, pagesize);
        }
    }
}
