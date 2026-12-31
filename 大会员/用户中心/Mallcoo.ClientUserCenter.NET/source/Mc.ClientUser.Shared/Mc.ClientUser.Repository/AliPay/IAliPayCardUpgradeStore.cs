using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;

namespace Mc.ClientUser.Repository.AliPay
{
    public interface IAliPayCardUpgradeStore
    {
        Task DeleteAliPayBonusClearSendMeassgeTaskAsync(long id);
        Task<List<AliPayBonusClearSendMeassgeTask>> AliPayBonusClearSendMeassgeTaskListAsync(int limit);
        Task<List<AliPayCardUpgradeTask>> GetDispatchAsync(DateTime now, int limit);
        Task<List<AliPayCardUpgradeTask>> GetMaintenanceAsync(DateTime now, int limit);
        Task<AliPayCardUpgradeTask> GetTaskAsync(long id);
        Task<AliPayCardUpgradeDetail> GetDetailAsync(long id);
        Task<AliPayCardUpgradeTask> AcquireTaskAsync(long id, string token, DateTime now, DateTime expiresAt);
        Task<AliPayCardUpgradeTask> AcquireCompensationRoundAsync(long id, string token, DateTime now, DateTime expiresAt);
        Task<bool> RenewTaskAsync(long id, string token, DateTime now, DateTime expiresAt);
        Task ReleaseTaskAsync(long id, string token, DateTime now);
        Task<long> GetSourceUpperAsync(long mallId);
        Task<bool> CaptureSourceBoundaryAsync(long taskId, string token, long upperId, DateTime now);
        Task<long> CountSourceAsync(long mallId, long upperId);
        Task<List<MallCardSNS>> GetSourcePageAsync(long mallId, long afterId, long upperId, int limit);
        Task<bool> ReserveSourceBatchAsync(long taskId, string token, long afterId, List<MallCardSNS> page, DateTime now);
        Task<bool> InitializeAsync(long taskId, string token, long upperId, long initialCount, string targetTemplateId, DateTime now);
        Task<bool> SaveScanAsync(long taskId, string token, long oldCursor, long newCursor, bool completed, DateTime now);
        Task<AliPayCardUpgradeBacklog> GetBacklogAsync(long taskId, int batchLimit, DateTime now);
        Task<List<AliPayCardUpgradeDetail>> GetUnsentAsync(long taskId, DateTime now, int limit);
        Task<List<AliPayCardUpgradeDetail>> CreateDetailsAsync(AliPayCardUpgradeTask task, IReadOnlyList<MallCardSNS> page, DateTime now);
        Task<List<AliPayCardUpgradeDetail>> AcquirePushBatchAsync(long taskId, IReadOnlyList<long> ids, string token, DateTime now, DateTime expiresAt);
        Task<int> EnqueueSuccessBatchAsync(IReadOnlyList<AliPayCardUpgradeDetail> batch, string token, DateTime now);
        Task<int> EnqueueFailBatchAsync(IReadOnlyList<AliPayCardUpgradeDetail> batch, string token, string error, DateTime now);
        Task<AliPayCardUpgradeDetail> DequeueAsync(long id, string token, DateTime now, DateTime expiresAt);
        Task<AliPayCardUpgradeDetail> BeginAttemptAsync(long id, string token, DateTime now, bool remote = false);
        Task<bool> RenewProcessAsync(long id, string token, DateTime now, DateTime expiresAt);
        Task<bool> SettleAsync(AliPayCardUpgradeDetail detail, string token, string outcome, string error, DateTime now);
        Task<bool> UnDequeueAsync(AliPayCardUpgradeDetail detail, string token, string error, DateTime nextRetryTime, DateTime now);
        Task<int> RecoverAsync(long taskId, string token, DateTime now, int limit, Func<Task<bool>> canContinue);
        Task<List<AliPayCardUpgradeDetail>> GetStatisticsAsync(long taskId, int limit);
        Task<bool> PrepareStatisticsAsync(long taskId, string token, AliPayCardUpgradeStatisticsBatch batch, DateTime now);
        Task<bool> ApplyStatisticsAsync(long taskId, string token, string batchId, DateTime now);
        Task<bool> AcknowledgeStatisticsAsync(AliPayCardUpgradeStatisticsBatch batch, string token, int limit, DateTime now);
        Task<bool> ClearStatisticsAsync(long taskId, string token, string batchId, DateTime now);
        Task<bool> AdvancePushCursorAsync(long taskId, string token, int limit, DateTime now);
        Task<bool> ReserveRetryBatchAsync(long taskId, string token, List<long> detailIds, DateTime now);
        Task<bool> RetryReservedDetailAsync(long taskId, string token, long detailId, DateTime now);
        Task<bool> ClearRetryBatchAsync(long taskId, string token, DateTime now);
        Task<bool> HasPendingAsync(long taskId);
        Task<bool> FinalizeTotalAsync(long taskId, string token, DateTime now);
        Task<bool> SetTaskStatusAsync(long taskId, string token, int status, int step, string error, DateTime now);
        Task<bool> SynchronizeConfigAsync(AliPayCardUpgradeTask task, int targetStatus, bool switchVersion, DateTime now);
    }
}
