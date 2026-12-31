using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.Mall.Entity.PageBuild;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository.AliPay
{
    public partial class AliPayCardUpgradeStore : IAliPayCardUpgradeStore
    {
        private readonly AliPayCardUpgradeTaskRepo tasks;
        private readonly AliPayCardUpgradeDetailRepo details;
        private readonly AliPayCardUpgradeSourceRepo sources;
        private readonly AliPayBonusClearSendMeassgeTaskRepo aliPayBonusClearSendMeassgeTaskRepo;
        private readonly AliPayCRMConfigRepo configs;
        private static readonly UpdateDefinitionBuilder<AliPayCardUpgradeTask> TaskUpdate = Builders<AliPayCardUpgradeTask>.Update;
        private static readonly UpdateDefinitionBuilder<AliPayCardUpgradeDetail> DetailUpdate = Builders<AliPayCardUpgradeDetail>.Update;

        public AliPayCardUpgradeStore() : this(new AliPayBonusClearSendMeassgeTaskRepo(), new AliPayCardUpgradeTaskRepo(), new AliPayCardUpgradeDetailRepo(),
            new AliPayCardUpgradeSourceRepo(), new AliPayCRMConfigRepo()) { }

        public AliPayCardUpgradeStore(AliPayBonusClearSendMeassgeTaskRepo _AliPayBonusClearSendMeassgeTaskRepo, AliPayCardUpgradeTaskRepo tasks, AliPayCardUpgradeDetailRepo details,
            AliPayCardUpgradeSourceRepo sources, AliPayCRMConfigRepo configs)
        {
            this.tasks = tasks;
            this.details = details;
            this.sources = sources;
            this.configs = configs;
            this.aliPayBonusClearSendMeassgeTaskRepo = _AliPayBonusClearSendMeassgeTaskRepo;
        }

        public Task<List<AliPayBonusClearSendMeassgeTask>> AliPayBonusClearSendMeassgeTaskListAsync(int limit)
        {
            if (limit < 1 || limit > 1000) throw new ArgumentOutOfRangeException(nameof(limit));
            return aliPayBonusClearSendMeassgeTaskRepo.GetListAsync(g => g.ID > 0, null,
               t => t.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
               limit, 0, readPreference: ReadPreference.Primary);
        }

        public Task DeleteAliPayBonusClearSendMeassgeTaskAsync(long id)
        {
            return aliPayBonusClearSendMeassgeTaskRepo.DeleteOneAsync(g => g.ID == id, writeConcern: WriteConcern.Acknowledged);
        }

        private static void RequireLimit(int limit)
        {
            if (limit < 1 || limit > 500) throw new ArgumentOutOfRangeException(nameof(limit));
        }

        public Task<List<AliPayCardUpgradeTask>> GetDispatchAsync(DateTime now, int limit)
        {
            RequireLimit(limit);
            return tasks.GetListAsync(DispatchCandidateFilter(now), null,
                t => t.NextDispatchTime, MallCoo.Framework.MongoDB.SortType.Ascending,
                limit, 0, readPreference: ReadPreference.Primary);
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> DispatchCandidateFilter(DateTime now) =>
            t => t.TaskModelVersion == 2 && t.IsActive && t.Status == 20 &&
                (t.NextDispatchTime == null || t.NextDispatchTime <= now) &&
                (t.DispatchLease == null || t.LeaseExpiresAt <= now);

        public Task<List<AliPayCardUpgradeTask>> GetMaintenanceAsync(DateTime now, int limit)
        {
            RequireLimit(limit);
            return tasks.GetListAsync(MaintenanceCandidateFilter(now), null,
                t => t.NextMaintenanceTime, MallCoo.Framework.MongoDB.SortType.Ascending,
                limit, 0, readPreference: ReadPreference.Primary);
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> MaintenanceCandidateFilter(DateTime now) =>
            t => t.TaskModelVersion == 2 && t.IsActive &&
                (t.Status == 20 || t.Status == 21 || t.Status == 22 || t.CurrentStep == 5) &&
                (t.NextMaintenanceTime == null || t.NextMaintenanceTime <= now) &&
                (t.DispatchLease == null || t.LeaseExpiresAt <= now);

        public Task<AliPayCardUpgradeTask> GetTaskAsync(long id) =>
            tasks.GetAsync(t => t.ID == id && t.TaskModelVersion == 2, readPreference: ReadPreference.Primary);

        public Task<AliPayCardUpgradeDetail> GetDetailAsync(long id) =>
            details.GetAsync(d => d.ID == id, readPreference: ReadPreference.Primary);

        private async Task<AliPayCardUpgradeTask> UpdatedTaskAsync(System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> filter,
            UpdateDefinition<AliPayCardUpgradeTask> update, long id, string token)
        {
            var old = await tasks.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
            return old == null ? null : await tasks.GetAsync(t => t.ID == id && t.DispatchLease == token,
                readPreference: ReadPreference.Primary);
        }

        private async Task<AliPayCardUpgradeDetail> UpdatedDetailAsync(System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> filter,
            UpdateDefinition<AliPayCardUpgradeDetail> update, long id, string token, bool push = false)
        {
            var old = await details.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
            return old == null ? null : await details.GetAsync(DetailLeaseFilter(id, token, push),
                readPreference: ReadPreference.Primary);
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> DetailLeaseFilter(
            long id, string token, bool push) =>
            push ? d => d.ID == id && d.PushLease == token
                 : d => d.ID == id && d.ProcessLease == token;

        private Task<bool> ChangeTaskAsync(System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> filter,
            UpdateDefinition<AliPayCardUpgradeTask> update) => TaskChangedAsync(filter, update);

        private async Task<bool> TaskChangedAsync(System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> filter,
            UpdateDefinition<AliPayCardUpgradeTask> update) =>
            await tasks.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged) != null;

        private async Task<bool> DetailChangedAsync(System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> filter,
            UpdateDefinition<AliPayCardUpgradeDetail> update) =>
            await details.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged) != null;

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> AcquireTaskFilter(long id, DateTime now) =>
            t => t.ID == id && t.TaskModelVersion == 2 && t.IsActive &&
                (t.Status == 20 || t.Status == 21 || t.Status == 22) &&
                (t.DispatchLease == null || t.LeaseExpiresAt <= now);

        public Task<AliPayCardUpgradeTask> AcquireTaskAsync(long id, string token, DateTime now, DateTime expiresAt) =>
            UpdatedTaskAsync(AcquireTaskFilter(id, now),
                TaskUpdate.Set(t => t.DispatchLease, token).Set(t => t.LeaseExpiresAt, expiresAt)
                    .Inc(t => t.LeaseVersion, 1).Set(t => t.UpdateTime, now), id, token);

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> AcquireCompensationRoundFilter(
            long id, DateTime now) =>
            t => t.ID == id && t.TaskModelVersion == 2 &&
                (t.Status == 20 && t.IsActive || t.Status == 30 && !t.IsActive) &&
                (t.DispatchLease == null || t.LeaseExpiresAt <= now);

        public Task<AliPayCardUpgradeTask> AcquireCompensationRoundAsync(long id, string token, DateTime now,
            DateTime expiresAt) => string.IsNullOrWhiteSpace(token) || expiresAt <= now
                ? Task.FromResult<AliPayCardUpgradeTask>(null)
                : UpdatedTaskAsync(AcquireCompensationRoundFilter(id, now),
                    TaskUpdate.Set(t => t.DispatchLease, token).Set(t => t.LeaseExpiresAt, expiresAt)
                        .Inc(t => t.LeaseVersion, 1).Set(t => t.UpdateTime, now), id, token);

        public Task<bool> RenewTaskAsync(long id, string token, DateTime now, DateTime expiresAt) =>
            ChangeTaskAsync(t => t.ID == id && t.TaskModelVersion == 2 && t.DispatchLease == token && t.LeaseExpiresAt > now,
                TaskUpdate.Set(t => t.LeaseExpiresAt, expiresAt).Set(t => t.UpdateTime, now));

        public async Task ReleaseTaskAsync(long id, string token, DateTime now) =>
            await ChangeTaskAsync(t => t.ID == id && t.DispatchLease == token,
                TaskUpdate.Set(t => t.DispatchLease, null).Set(t => t.LeaseExpiresAt, null)
                    .Set(t => t.NextDispatchTime, now.AddSeconds(1)).Set(t => t.NextMaintenanceTime, now.AddSeconds(1))
                    .Set(t => t.UpdateTime, now));

        public Task<long> GetSourceUpperAsync(long mallId) => sources.GetUpperAsync(mallId);
        public Task<bool> CaptureSourceBoundaryAsync(long taskId, string token, long upperId, DateTime now) =>
            ChangeTaskAsync(CaptureBoundaryFilter(taskId, token, now),
                TaskUpdate.Set(t => t.SourceUpperID, upperId).Set(t => t.SourceBoundaryCaptured, true)
                    .Set(t => t.UpdateTime, now));

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> CaptureBoundaryFilter(
            long taskId, string token, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && !t.Initialized &&
                !t.SourceBoundaryCaptured && t.DispatchLease == token && t.LeaseExpiresAt > now;
        public Task<long> CountSourceAsync(long mallId, long upperId) => sources.CountSourceAsync(mallId, upperId);
        public Task<List<MallCardSNS>> GetSourcePageAsync(long mallId, long afterId, long upperId, int limit)
        {
            RequireLimit(limit);
            return sources.GetPageAsync(mallId, afterId, upperId, limit);
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> ReserveSourceFilter(
            long taskId, string token, long afterId, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.Initialized && t.Status == 20 &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.ScanCursor == afterId &&
                (t.SourceBatch == null || t.SourceBatch.Count == 0) && !t.ScanCompleted;

        public Task<bool> ReserveSourceBatchAsync(long taskId, string token, long afterId,
            List<MallCardSNS> page, DateTime now)
        {
            if (page == null || page.Count == 0 || page.Count > 500 ||
                page.Any(c => c == null || c.ID <= afterId || c.MallID <= 0 ||
                    c.SNSType != Mc.Mall.Enum.SNSType.AliPay || c.Status != Mc.Mall.Enum.Status.Normal) ||
                page.Select(c => c.ID).Distinct().Count() != page.Count ||
                !page.Select(c => c.ID).SequenceEqual(page.Select(c => c.ID).OrderBy(id => id)))
                throw new ArgumentException("Invalid bounded source batch", nameof(page));
            return ReserveValidatedAsync(taskId, token, afterId, page, now);
        }

        private async Task<bool> ReserveValidatedAsync(long taskId, string token, long afterId,
            List<MallCardSNS> page, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task == null || task.MallID != page[0].MallID || task.SourceUpperID < page[page.Count - 1].ID ||
                page.Any(c => c.MallID != task.MallID)) return false;
            var identities = page.Select(c => new MallCardSNS
            {
                ID = c.ID, MallID = c.MallID, UserID = c.UserID, RefID = c.RefID,
                OpenID = c.OpenID, SNSType = c.SNSType, Status = c.Status
            }).ToList();
            return await ChangeTaskAsync(t => t.ID == taskId && t.TaskModelVersion == 2 &&
                t.Initialized && t.Status == 20 && t.MallID == task.MallID &&
                t.SourceUpperID >= page[page.Count - 1].ID &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.ScanCursor == afterId &&
                (t.SourceBatch == null || t.SourceBatch.Count == 0) && !t.ScanCompleted,
                TaskUpdate.Set(t => t.SourceBatch, identities).Set(t => t.UpdateTime, now));
        }

        public Task<bool> InitializeAsync(long taskId, string token, long upperId, long initialCount,
            string targetTemplateId, DateTime now) =>
            ChangeTaskAsync(InitializeFilter(taskId, token, upperId, now),
                TaskUpdate.Set(t => t.Initialized, true).Set(t => t.SourceUpperID, upperId)
                    .Set(t => t.InitialTotalCount, initialCount).Set(t => t.TargetTemplateID, targetTemplateId)
                    .Set(t => t.CurrentStep, 2).Set(t => t.CurrentStepName, "推送明细")
                    .Set(t => t.UpdateTime, now));

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> InitializeFilter(
            long taskId, string token, long upperId, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && !t.Initialized &&
                t.SourceBoundaryCaptured && t.SourceUpperID == upperId &&
                t.DispatchLease == token && t.LeaseExpiresAt > now;

        public async Task<bool> SaveScanAsync(long taskId, string token, long oldCursor, long newCursor,
            bool completed, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task == null || task.ScanCursor != oldCursor || newCursor < oldCursor ||
                task.SourceUpperID < newCursor || (completed && (task.SourceBatch?.Count ?? 0) != 0)) return false;
            var batch = task.SourceBatch ?? new List<MallCardSNS>();
            if (newCursor > oldCursor && (batch.Count == 0 || !batch.Any(c => c.ID == newCursor) ||
                batch.Any(c => c.ID <= oldCursor))) return false;
            if (newCursor == oldCursor && batch.Count != 0) return false;
            var update = TaskUpdate.Set(t => t.ScanCursor, newCursor).Set(t => t.ScanCompleted, completed)
                .Set(t => t.UpdateTime, now);
            if (newCursor > oldCursor) update = update.PullFilter(t => t.SourceBatch, c => c.ID <= newCursor);
            return await ChangeTaskAsync(t => t.ID == taskId && t.TaskModelVersion == 2 && t.Initialized &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.ScanCursor == oldCursor &&
                t.SourceUpperID >= newCursor && t.Status == 20 &&
                (newCursor == oldCursor || t.SourceBatch.Any(c => c.ID == newCursor)) &&
                (!completed || t.SourceBatch.Count == 0), update);
        }

        public async Task<AliPayCardUpgradeBacklog> GetBacklogAsync(long taskId, int batchLimit, DateTime now)
        {
            RequireLimit(batchLimit);
            var threshold = batchLimit * 2;
            var unsent = await details.GetListAsync(d => d.TaskID == taskId && d.ProcessState == ProcessState.NotProcess && !d.IsLocked,
                d => new { d.ID }, d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
                batchLimit + 1, 0, readPreference: ReadPreference.Primary);
            var inflight = await details.GetListAsync(d => d.TaskID == taskId &&
                ((d.ProcessState == ProcessState.NotProcess && d.IsLocked) ||
                 d.ProcessState == ProcessState.Processing ||
                 (d.ProcessState == ProcessState.NotProcess && d.PushLease != null && d.PushLeaseExpiresAt > now)),
                d => new { d.ID }, d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
                threshold + 1, 0, readPreference: ReadPreference.Primary);
            return new AliPayCardUpgradeBacklog { Unsent = unsent.Count, InFlight = inflight.Count };
        }

        public async Task<List<AliPayCardUpgradeDetail>> GetUnsentAsync(long taskId, DateTime now, int limit)
        {
            RequireLimit(limit);
            var failed = await details.GetListAsync(d => d.TaskID == taskId && d.ProcessState == ProcessState.NotProcess &&
                !d.IsLocked && !(d.StatisticsPending && d.Outcome == "Retry") &&
                d.LastPushError != null &&
                (d.NextRetryTime == null || d.NextRetryTime <= now) &&
                (d.PushLease == null || d.PushLeaseExpiresAt <= now), null,
                d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
                limit, 0, readPreference: ReadPreference.Primary);
            var ready = failed;
            if (failed.Count < limit)
            {
                var other = await details.GetListAsync(d => d.TaskID == taskId &&
                    d.ProcessState == ProcessState.NotProcess && !d.IsLocked && d.LastPushError == null &&
                    !(d.StatisticsPending && d.Outcome == "Retry") &&
                    (d.NextRetryTime == null || d.NextRetryTime <= now) &&
                    (d.PushLease == null || d.PushLeaseExpiresAt <= now), null,
                    d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
                    limit - failed.Count, 0, readPreference: ReadPreference.Primary);
                ready.AddRange(other);
            }
            for (var i = 0; i < ready.Count; i++)
            {
                if (ready[i].ReceiptSequence == 0) ready[i] = await EnsureGeneratedAsync(ready[i]);
            }
            return ready;
        }

        public async Task<AliPayCardUpgradeDetail> CreateDetailAsync(AliPayCardUpgradeTask task, MallCardSNS card, DateTime now)
        {
            if (task.TaskModelVersion != 2 || !task.Initialized || task.MallID != card.MallID ||
                card.SNSType != Mc.Mall.Enum.SNSType.AliPay || card.Status != Mc.Mall.Enum.Status.Normal ||
                card.ID > task.SourceUpperID || card.ID <= 0) throw new ArgumentException("Source does not belong to the upgrade task");
            var parent = await GetTaskAsync(task.ID);
            if (parent == null || parent.Status != 20 || parent.DispatchLease == null ||
                parent.DispatchLease != task.DispatchLease || parent.LeaseExpiresAt <= now ||
                parent.ScanCursor != task.ScanCursor || parent.TargetTemplateID != task.TargetTemplateID ||
                parent.SourceBatch?.Any(c => c.ID == card.ID && c.MallID == card.MallID &&
                    c.UserID == card.UserID && c.RefID == card.RefID && c.OpenID == card.OpenID) != true)
                return null;
            var existing = await details.GetAsync(d => d.TaskID == task.ID && d.MallCardSNSID == card.ID,
                readPreference: ReadPreference.Primary);
            if (existing != null) return await EnsureGeneratedAsync(existing);
            var detail = new AliPayCardUpgradeDetail
            {
                TaskID = task.ID, MallID = card.MallID, MallCardSNSID = card.ID,
                UserID = card.UserID, RefID = card.RefID, OpenID = card.OpenID,
                TargetTemplateID = task.TargetTemplateID, RemoteAttemptCount = 0, CreateTime = now, UpdateTime = now
            };
            try { await details.InsertAsync(detail); }
            catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                detail = await details.GetAsync(d => d.TaskID == task.ID && d.MallCardSNSID == card.ID,
                    readPreference: ReadPreference.Primary);
                if (detail == null) throw;
            }
            return await EnsureGeneratedAsync(detail);
        }

        private async Task<AliPayCardUpgradeDetail> EnsureGeneratedAsync(AliPayCardUpgradeDetail detail)
        {
            if (detail.ReceiptSequence != 0) return detail;
            await DetailChangedAsync(GenerationRepairFilter(detail.ID), GenerationRepairUpdate(detail.ID));
            return await GetDetailAsync(detail.ID);
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> GenerationRepairFilter(long id) =>
            d => d.ID == id && d.ReceiptSequence == 0;

        public static UpdateDefinition<AliPayCardUpgradeDetail> GenerationRepairUpdate(long id) =>
            DetailUpdate.Set(d => d.ReceiptSequence, 1).Set(d => d.StatisticsPending, true)
                .Push(d => d.PendingStatistics, new AliPayCardUpgradeStatistics
                {
                    ID = $"{id}:1", Sequence = 1, Generated = 1
                });

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> AcquirePushFilter(long id, DateTime now) =>
            d => d.ID == id && d.ProcessState == ProcessState.NotProcess && !d.IsLocked &&
                d.ReceiptSequence > 0 &&
                !(d.StatisticsPending && d.Outcome == "Retry") &&
                !(d.StatisticsPending && d.Outcome == "Failed") &&
                (d.NextRetryTime == null || d.NextRetryTime <= now) &&
                (d.PushLease == null || d.PushLeaseExpiresAt <= now);

        public Task<AliPayCardUpgradeDetail> AcquirePushAsync(long id, string token, DateTime now, DateTime expiresAt) =>
            AcquirePushWithParentAsync(id, token, now, expiresAt);

        private async Task<AliPayCardUpgradeDetail> AcquirePushWithParentAsync(long id, string token,
            DateTime now, DateTime expiresAt)
        {
            var detail = await GetDetailAsync(id);
            if (detail == null) return null;
            var task = await GetTaskAsync(detail.TaskID);
            if (task == null || task.Status != 20 || task.CurrentStep == (int)AliPayCardUpgradeStep.ApplyingVersion ||
                task.DispatchLease != token || task.LeaseExpiresAt <= DateTime.Now) return null;
            return await UpdatedDetailAsync(AcquirePushFilter(id, DateTime.Now),
                DetailUpdate.Set(d => d.PushLease, token).Set(d => d.PushLeaseExpiresAt, expiresAt)
                    .Inc(d => d.PushAttemptCount, 1).Inc(d => d.LeaseVersion, 1).Set(d => d.UpdateTime, now), id, token, true);
        }

        private static AliPayCardUpgradeStatistics Receipt(AliPayCardUpgradeDetail d, long sequence,
            long pushed = 0, long success = 0, long skipped = 0, long fail = 0, long retry = 0, long failure = 0) =>
            new AliPayCardUpgradeStatistics { ID = $"{d.ID}:{sequence}", Sequence = sequence,
                Pushed = pushed, Success = success, Skipped = skipped, Fail = fail, Retry = retry, FailureAttempt = failure };

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> EnqueueResultFilter(
            AliPayCardUpgradeDetail detail, string token, DateTime now) =>
            d => d.ID == detail.ID && d.PushLease == token && d.PushLeaseExpiresAt > now &&
                d.ProcessState == ProcessState.NotProcess && !d.IsLocked &&
                d.FirstDeliveredAt == detail.FirstDeliveredAt && d.ReceiptSequence == detail.ReceiptSequence;

        public async Task<bool> EnqueueSuccessAsync(AliPayCardUpgradeDetail detail, string token, DateTime now)
        {
            var firstReceipt = detail.FirstDeliveryReceipt();
            var update = DetailUpdate.Set(d => d.IsLocked, true).Set(d => d.PushLease, null)
                .Set(d => d.PushLeaseExpiresAt, null).Set(d => d.LastPushError, null)
                .Set(d => d.DeliveryWaitExpiresAt, now.AddMinutes(30)).Set(d => d.UpdateTime, now);
            if (firstReceipt != null) update = update.Set(d => d.FirstDeliveredAt, now)
                .Inc(d => d.ReceiptSequence, 1).Set(d => d.StatisticsPending, true)
                .Push(d => d.PendingStatistics, firstReceipt);
            return await DetailChangedAsync(EnqueueResultFilter(detail, token, now), update);
        }

        public Task<bool> EnqueueFailAsync(AliPayCardUpgradeDetail detail, string token, string error, DateTime now) =>
            DetailChangedAsync(EnqueueResultFilter(detail, token, now),
                DetailUpdate.Set(d => d.PushLease, null).Set(d => d.PushLeaseExpiresAt, null)
                    .Set(d => d.LastPushError, error).Set(d => d.NextRetryTime, now.AddSeconds(30))
                    .Set(d => d.UpdateTime, now));

        public async Task<AliPayCardUpgradeDetail> DequeueAsync(long id, string token, DateTime now, DateTime expiresAt)
        {
            var detail = await GetDetailAsync(id);
            if (detail == null || detail.ProcessState != ProcessState.NotProcess || detail.ReceiptSequence == 0 ||
                (detail.StatisticsPending && (detail.Outcome == "Retry" || detail.Outcome == "Failed")) ||
                (detail.NextRetryTime != null && detail.NextRetryTime > now)) return null;
            var firstReceipt = detail.FirstDeliveryReceipt();
            var update = DetailUpdate.Set(d => d.ProcessState, ProcessState.Processing)
                .Set(d => d.IsLocked, true).Set(d => d.ProcessLease, token)
                .Set(d => d.ProcessLeaseExpiresAt, expiresAt).Set(d => d.PushLease, null)
                .Set(d => d.PushLeaseExpiresAt, null).Set(d => d.StartTime, null)
                .Inc(d => d.LeaseVersion, 1).Set(d => d.UpdateTime, now);
            if (firstReceipt != null) update = update.Set(d => d.FirstDeliveredAt, now).Inc(d => d.ReceiptSequence, 1)
                .Set(d => d.StatisticsPending, true)
                .Push(d => d.PendingStatistics, firstReceipt);
            return await UpdatedDetailAsync(d => d.ID == id && d.ProcessState == ProcessState.NotProcess &&
                d.ReceiptSequence > 0 &&
                d.ReceiptSequence == detail.ReceiptSequence &&
                d.FirstDeliveredAt == detail.FirstDeliveredAt &&
                !(d.StatisticsPending && d.Outcome == "Retry") &&
                (d.NextRetryTime == null || d.NextRetryTime <= now), update, id, token);
        }

        public async Task<AliPayCardUpgradeDetail> BeginAttemptAsync(long id, string token, DateTime now, bool remote = false)
        {
            var detail = await GetDetailAsync(id);
            if (detail == null || (detail.StatisticsPending && detail.Outcome == "Retry")) return null;
            return await UpdatedDetailAsync(d => d.ID == id && d.ProcessState == ProcessState.Processing &&
                d.ProcessLease == token && d.ProcessLeaseExpiresAt > now &&
                d.LeaseVersion == detail.LeaseVersion && d.StartTime == null,
                AttemptUpdate(detail, now, remote), id, token);
        }

        public static UpdateDefinition<AliPayCardUpgradeDetail> AttemptUpdate(AliPayCardUpgradeDetail detail,
            DateTime now, bool remote)
        {
            var update = DetailUpdate.Inc(d => d.AttemptCount, 1).Set(d => d.StartTime, now)
                .Set(d => d.UpdateTime, now);
            return remote && detail.RemoteAttemptCount.HasValue
                ? update.Inc(d => d.RemoteAttemptCount, 1L) : update;
        }

        public Task<bool> RenewProcessAsync(long id, string token, DateTime now, DateTime expiresAt) =>
            DetailChangedAsync(d => d.ID == id && d.ProcessState == ProcessState.Processing &&
                d.ProcessLease == token && d.ProcessLeaseExpiresAt > now,
                DetailUpdate.Set(d => d.ProcessLeaseExpiresAt, expiresAt).Set(d => d.UpdateTime, now));

        public async Task<bool> SettleAsync(AliPayCardUpgradeDetail detail, string token, string outcome, string error, DateTime now)
        {
            if (detail == null || (detail.StatisticsPending && detail.Outcome == "Retry")) return false;
            if (outcome != "Success" && outcome != "Skipped" && outcome != "Retry" && outcome != "Failed")
                throw new ArgumentOutOfRangeException(nameof(outcome));
            if (outcome == "Retry" && detail.AttemptCount > detail.MaxRetry) outcome = "Failed";
            var success = outcome == "Success";
            var skipped = outcome == "Skipped";
            var failed = outcome == "Failed";
            var retry = outcome == "Retry";
            var receipt = Receipt(detail, detail.ReceiptSequence + 1, success: success ? 1 : 0,
                skipped: skipped ? 1 : 0, fail: failed ? 1 : 0, retry: retry ? 1 : 0,
                failure: failed || retry ? 1 : 0);
            var update = DetailUpdate.Set(d => d.ProcessState,
                    retry ? ProcessState.NotProcess : failed ? ProcessState.Fail : ProcessState.Success)
                .Set(d => d.IsLocked, !retry).Set(d => d.ProcessLease, null)
                .Set(d => d.ProcessLeaseExpiresAt, null).Set(d => d.Outcome, outcome)
                .Set(d => d.LastError, error).Set(d => d.UpdateTime, now)
                .Set(d => d.EndTime, now).Set(d => d.StatisticsPending, true)
                .Inc(d => d.ReceiptSequence, 1).Push(d => d.PendingStatistics, receipt);
            if (retry) update = update.Inc(d => d.RetryCount, 1)
                .Set(d => d.NextRetryTime, now.AddMinutes(Math.Min(30, Math.Pow(2, detail.AttemptCount))));
            return await DetailChangedAsync(d => d.ID == detail.ID && d.ProcessState == ProcessState.Processing &&
                d.ProcessLease == token && d.ProcessLeaseExpiresAt > now &&
                d.ReceiptSequence == detail.ReceiptSequence && d.AttemptCount == detail.AttemptCount, update);
        }

        public Task<bool> UnDequeueAsync(AliPayCardUpgradeDetail detail, string token, string error,
            DateTime nextRetryTime, DateTime now) =>
            DetailChangedAsync(d => d.ID == detail.ID && d.ProcessState == ProcessState.Processing &&
                d.ProcessLease == token && d.ProcessLeaseExpiresAt > now && d.AttemptCount == detail.AttemptCount,
                DetailUpdate.Set(d => d.ProcessState, ProcessState.NotProcess).Set(d => d.IsLocked, false)
                    .Set(d => d.ProcessLease, null).Set(d => d.ProcessLeaseExpiresAt, null)
                    .Set(d => d.NextRetryTime, nextRetryTime).Set(d => d.LastError, error)
                    .Set(d => d.UpdateTime, now));
    }
}
