using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;

namespace Mc.ClientUser.Repository.AliPay
{
    public class AliPayCardRollbackStatistics
    {
        public long Total { get; set; }
        public long Success { get; set; }
        public long Skipped { get; set; }
        public long Failed { get; set; }
        public long Pending => Total - Success - Skipped - Failed;
    }

    public interface IAliPayCardRollbackStore
    {
        Task<List<AliPayCardUpgradeTask>> GetCandidatesAsync(DateTime now, int limit);
        Task<AliPayCardUpgradeTask> AcquireAsync(long id, string token, DateTime now);
        Task<AliPayCardUpgradeTask> GetAsync(long id);
        Task<bool> RenewAsync(AliPayCardUpgradeTask task, DateTime now);
        Task ReleaseAsync(AliPayCardUpgradeTask task, DateTime now);
        Task<bool> SyncConfigAsync(AliPayCardUpgradeTask task, int status, DateTime now);
        Task<bool> CaptureBoundaryAsync(AliPayCardUpgradeTask task, DateTime now);
        Task<List<MallCardSNS>> GetPageAsync(AliPayCardUpgradeTask task, int limit);
        Task<bool> ReservePageAsync(AliPayCardUpgradeTask task, List<MallCardSNS> page, DateTime now);
        Task<bool> PrepareDetailAsync(AliPayCardUpgradeTask task, MallCardSNS card, DateTime now);
        Task<bool> SaveCursorAsync(AliPayCardUpgradeTask task, long cursor, bool completed, DateTime now);
        Task<List<AliPayCardUpgradeDetail>> GetPendingAsync(AliPayCardUpgradeTask task, DateTime now, int limit);
        Task<AliPayCardUpgradeDetail> ClaimDetailAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail, DateTime now);
        Task<bool> SaveResultAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail, int state,
            string error, string templateId, DateTime now, bool attempted = true);
        Task<AliPayCardRollbackStatistics> GetStatisticsAsync(long taskId);
        Task<bool> SaveStatisticsAsync(AliPayCardUpgradeTask task, AliPayCardRollbackStatistics stats, DateTime now);
        Task<bool> ReconcileAsync(AliPayCardUpgradeTask task, DateTime now);
        Task<bool> ReactivateAsync(AliPayCardUpgradeTask task, DateTime now);
        Task<bool> FinishAsync(AliPayCardUpgradeTask task, int status, string error, DateTime now);
        Task<bool> SaveErrorAsync(AliPayCardUpgradeTask task, string error, DateTime now);
    }
}
