using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository.AliPay
{
    public partial class AliPayCardUpgradeStore
    {
        public static (UpdateDefinition<AliPayCardUpgradeDetail> Update, AliPayCardUpgradeStatistics Receipt)
            ExpiredProcessChange(AliPayCardUpgradeDetail d, DateTime now)
        {
            var attempted = d.StartTime != null;
            var terminal = attempted && d.AttemptCount > d.MaxRetry;
            var update = DetailUpdate.Set(x => x.ProcessState, terminal ? ProcessState.Fail : ProcessState.NotProcess)
                .Set(x => x.IsLocked, terminal).Set(x => x.ProcessLease, null)
                .Set(x => x.ProcessLeaseExpiresAt, null).Set(x => x.NextRetryTime, now)
                .Set(x => x.StartTime, null).Set(x => x.LastError, "业务执行租约超时")
                .Set(x => x.UpdateTime, now);
            AliPayCardUpgradeStatistics receipt = null;
            if (attempted)
            {
                receipt = Receipt(d, d.ReceiptSequence + 1,
                    fail: terminal ? 1 : 0, retry: terminal ? 0 : 1, failure: 1);
                update = update.Set(x => x.StatisticsPending, true)
                    .Set(x => x.Outcome, terminal ? "Failed" : "Retry")
                    .Inc(x => x.ReceiptSequence, 1).Push(x => x.PendingStatistics, receipt);
                if (!terminal) update = update.Inc(x => x.RetryCount, 1);
            }
            return (update, receipt);
        }

        public async Task<int> RecoverAsync(long taskId, string token, DateTime now, int limit,
            Func<Task<bool>> canContinue)
        {
            RequireLimit(limit);
            if (canContinue == null) throw new ArgumentNullException(nameof(canContinue));
            if (string.IsNullOrWhiteSpace(token)) return 0;
            if (!await RecoverCanContinueAsync(canContinue, () => TaskLeaseStillHeldAsync(taskId, token))) return 0;
            var stale = await details.GetListAsync(d => d.TaskID == taskId &&
                ((d.ProcessState == ProcessState.NotProcess && d.IsLocked && d.DeliveryWaitExpiresAt <= now) ||
                 (d.ProcessState == ProcessState.Processing && d.ProcessLeaseExpiresAt <= now) ||
                 (d.ProcessState == ProcessState.NotProcess && d.PushLease != null && d.PushLeaseExpiresAt <= now)),
                null, d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending, limit, 0,
                readPreference: ReadPreference.Primary);
            if (!await RecoverCanContinueAsync(canContinue, () => TaskLeaseStillHeldAsync(taskId, token))) return 0;
            var recovered = 0;
            foreach (var d in stale)
            {
                if (!await RecoverCanContinueAsync(canContinue, () => TaskLeaseStillHeldAsync(taskId, token))) break;
                if (d.ProcessState == ProcessState.Processing)
                {
                    var change = ExpiredProcessChange(d, now);
                    if (await DetailChangedAsync(x => x.ID == d.ID && x.ProcessState == ProcessState.Processing &&
                        x.ProcessLease == d.ProcessLease && x.LeaseVersion == d.LeaseVersion &&
                        x.ReceiptSequence == d.ReceiptSequence && x.StartTime == d.StartTime &&
                        x.ProcessLeaseExpiresAt <= now,
                        change.Update)) recovered++;
                }
                else if (d.IsLocked)
                {
                    if (await DetailChangedAsync(x => x.ID == d.ID && x.ProcessState == ProcessState.NotProcess &&
                        x.IsLocked && x.LeaseVersion == d.LeaseVersion && x.DeliveryWaitExpiresAt <= now,
                        DetailUpdate.Set(x => x.IsLocked, false).Set(x => x.DeliveryWaitExpiresAt, null)
                            .Set(x => x.UpdateTime, now))) recovered++;
                }
                else if (await DetailChangedAsync(x => x.ID == d.ID && x.ProcessState == ProcessState.NotProcess &&
                    x.PushLease == d.PushLease && x.LeaseVersion == d.LeaseVersion && x.PushLeaseExpiresAt <= now,
                    DetailUpdate.Set(x => x.PushLease, null).Set(x => x.PushLeaseExpiresAt, null)
                        .Set(x => x.UpdateTime, now))) recovered++;
            }
            return recovered;
        }

        public static async Task<bool> RecoverCanContinueAsync(Func<Task<bool>> canContinue,
            Func<Task<bool>> leaseStillHeld) =>
            await canContinue() && await leaseStillHeld();

        public Task<List<AliPayCardUpgradeDetail>> GetStatisticsAsync(long taskId, int limit)
        {
            RequireLimit(limit);
            return details.GetListAsync(d => d.TaskID == taskId && d.StatisticsPending,
                null, d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending,
                Math.Min(100, limit), 0, readPreference: ReadPreference.Primary);
        }

        public Task<bool> PrepareStatisticsAsync(long taskId, string token, AliPayCardUpgradeStatisticsBatch batch, DateTime now)
        {
            if (batch == null || string.IsNullOrEmpty(batch.ID) || batch.Receipts == null ||
                batch.Receipts.Count == 0 || batch.Receipts.Count > 100 ||
                batch.Receipts.Select(r => r.ID).Distinct().Count() != batch.Receipts.Count)
                throw new ArgumentException("Invalid statistics batch", nameof(batch));
            batch.Applied = false;
            return ChangeTaskAsync(t => t.ID == taskId && t.TaskModelVersion == 2 &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.StatisticsBatch == null,
                TaskUpdate.Set(t => t.StatisticsBatch, batch).Set(t => t.UpdateTime, now));
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> ApplyBatchFilter(
            long taskId, string token, string batchId, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.DispatchLease == token &&
                t.LeaseExpiresAt > now && t.StatisticsBatch.ID == batchId && !t.StatisticsBatch.Applied;

        public static UpdateDefinition<AliPayCardUpgradeTask> ApplyBatchUpdate(
            AliPayCardUpgradeStatisticsBatch batch, DateTime now)
        {
            var receipts = batch.Receipts;
            var generated = receipts.Sum(r => r.Generated);
            var pushed = receipts.Sum(r => r.Pushed);
            var success = receipts.Sum(r => r.Success);
            var skipped = receipts.Sum(r => r.Skipped);
            var fail = receipts.Sum(r => r.Fail);
            var retry = receipts.Sum(r => r.Retry);
            var failure = receipts.Sum(r => r.FailureAttempt);
            return TaskUpdate.Inc(t => t.GeneratedCount, generated).Inc(t => t.PushedCount, pushed)
                .Inc(t => t.SuccessCount, success).Inc(t => t.SkippedCount, skipped)
                .Inc(t => t.FailCount, fail).Inc(t => t.ProcessedCount, success + skipped + fail)
                .Inc(t => t.RetryCount, retry).Inc(t => t.FailureAttemptCount, failure)
                .Set(t => t.StatisticsBatch.Applied, true).Set(t => t.UpdateTime, now);
        }

        public async Task<bool> ApplyStatisticsAsync(long taskId, string token, string batchId, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task?.StatisticsBatch == null || task.StatisticsBatch.ID != batchId || task.StatisticsBatch.Applied ||
                task.DispatchLease != token || task.LeaseExpiresAt <= now) return false;
            return await ChangeTaskAsync(ApplyBatchFilter(taskId, token, batchId, now),
                ApplyBatchUpdate(task.StatisticsBatch, now));
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> AcknowledgeFilter(
            long detailId, string receiptId) =>
            d => d.ID == detailId && d.PendingStatistics.Any(r => r.ID == receiptId);

        public static UpdateDefinition<AliPayCardUpgradeDetail> AcknowledgeUpdate(string receiptId, DateTime now) =>
            DetailUpdate.PullFilter(d => d.PendingStatistics, r => r.ID == receiptId).Set(d => d.UpdateTime, now);

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> EmptyStatisticsFilter(
            long detailId) =>
            d => d.ID == detailId && d.StatisticsPending && d.PendingStatistics.Count == 0;

        public static async Task<bool> AcknowledgeReceiptAsync(AliPayCardUpgradeDetail owner, string receiptId,
            Func<Task<bool>> leaseStillHeld, Func<Task<bool>> pullReceipt, Func<Task> clearEmptyFlag,
            Func<Task> ensureManualLog = null)
        {
            if (!await leaseStillHeld())
                throw new InvalidOperationException("Statistics task lease expired during acknowledgment");
            var pending = owner.PendingStatistics?.Any(r => r.ID == receiptId) == true;
            if (pending && ensureManualLog != null)
            {
                await ensureManualLog();
                if (!await leaseStillHeld())
                    throw new InvalidOperationException("Statistics task lease expired during manual log projection");
            }
            if (pending && !await pullReceipt())
                throw new InvalidOperationException("Statistics receipt acknowledgment failed");
            await clearEmptyFlag();
            return pending;
        }

        public async Task<bool> AcknowledgeStatisticsAsync(AliPayCardUpgradeStatisticsBatch batch, string token, int limit, DateTime now)
        {
            if (batch == null) throw new ArgumentNullException(nameof(batch));
            RequireLimit(limit);
            if (batch.Receipts == null || batch.Receipts.Count == 0) return true;
            var ownerIds = batch.Receipts.Select(r => StatisticsReceiptOwner(r.ID)).Distinct().ToList();
            var owners = await details.GetListAsync(d => ownerIds.Contains(d.ID),
                readPreference: ReadPreference.Primary);
            var detail = owners.FirstOrDefault(d => d.ID == ownerIds[0]);
            var task = detail == null ? null : await GetTaskAsync(detail.TaskID);
            if (task?.StatisticsBatch?.ID != batch.ID || !task.StatisticsBatch.Applied)
                throw new InvalidOperationException("Statistics batch must be applied before acknowledgment");
            if (string.IsNullOrWhiteSpace(token) || task.DispatchLease != token || task.LeaseExpiresAt <= DateTime.Now)
                throw new InvalidOperationException("Statistics task lease expired before acknowledgment");
            return await AcknowledgeStatisticsBatchAsync(task.ID, task.StatisticsBatch, owners, limit, now,
                () => TaskLeaseStillHeldAsync(task.ID, token),
                (owner, receiptId) => AcknowledgeReceiptAsync(owner, receiptId,
                    () => TaskLeaseStillHeldAsync(task.ID, token),
                    () => DetailChangedAsync(AcknowledgeFilter(owner.ID, receiptId), AcknowledgeUpdate(receiptId, now)),
                    async () => { await DetailChangedAsync(EmptyStatisticsFilter(owner.ID),
                        DetailUpdate.Set(d => d.StatisticsPending, false).Set(d => d.UpdateTime, now)); },
                    () => EnsureManualOperationLogAsync(task, owner, receiptId)),
                async writes =>
                {
                    var result = await details.GetCollection(WriteConcern.Acknowledged)
                        .BulkWriteAsync(writes, new BulkWriteOptions { IsOrdered = false });
                    if (result.MatchedCount != writes.Count)
                        throw new InvalidOperationException("Statistics receipt acknowledgment incomplete");
                },
                async () => { await details.GetCollection(WriteConcern.Acknowledged).UpdateManyAsync(
                    d => d.TaskID == task.ID && ownerIds.Contains(d.ID) && d.StatisticsPending && d.PendingStatistics.Count == 0,
                    DetailUpdate.Set(d => d.StatisticsPending, false).Set(d => d.UpdateTime, now)); });
        }

        private static long StatisticsReceiptOwner(string receiptId)
        {
            var separator = receiptId?.IndexOf(':') ?? -1;
            if (separator < 1 || !long.TryParse(receiptId.Substring(0, separator), out var id) || id <= 0)
                throw new ArgumentException("Invalid receipt ID", nameof(receiptId));
            return id;
        }

        public static async Task<bool> AcknowledgeStatisticsBatchAsync(long taskId,
            AliPayCardUpgradeStatisticsBatch batch, IReadOnlyList<AliPayCardUpgradeDetail> owners, int limit, DateTime now,
            Func<Task<bool>> leaseStillHeld, Func<AliPayCardUpgradeDetail, string, Task> acknowledgeManual,
            Func<IReadOnlyList<WriteModel<AliPayCardUpgradeDetail>>, Task> write, Func<Task> clearEmptyFlags)
        {
            RequireLimit(limit);
            if (batch?.Applied != true || batch.Receipts == null || batch.Receipts.Count == 0 ||
                batch.Receipts.Count > 100 || batch.Receipts.Select(r => r.ID).Distinct().Count() != batch.Receipts.Count)
                throw new ArgumentException("Invalid applied statistics batch", nameof(batch));
            var byId = owners.ToDictionary(d => d.ID);
            var pending = new List<AliPayCardUpgradeStatistics>();
            foreach (var receipt in batch.Receipts)
            {
                if (!byId.TryGetValue(StatisticsReceiptOwner(receipt.ID), out var owner) || owner.TaskID != taskId)
                    throw new InvalidOperationException("Statistics receipt belongs to another task");
                if (owner.PendingStatistics?.Any(r => r.ID == receipt.ID) == true) pending.Add(receipt);
            }
            if (!await leaseStillHeld()) throw new InvalidOperationException("Statistics task lease expired during acknowledgment");
            var ordinary = new List<AliPayCardUpgradeStatistics>();
            foreach (var receipt in pending.Take(limit))
            {
                var owner = byId[StatisticsReceiptOwner(receipt.ID)];
                if (owner.ManualOperations?.Any(o => o.ReceiptID == receipt.ID) == true)
                    await acknowledgeManual(owner, receipt.ID);
                else ordinary.Add(receipt);
            }
            if (ordinary.Count > 0)
            {
                var writes = ordinary.GroupBy(r => StatisticsReceiptOwner(r.ID)).Select(group =>
                {
                    var id = group.Key;
                    var ids = group.Select(r => r.ID).ToList();
                    return (WriteModel<AliPayCardUpgradeDetail>)new UpdateOneModel<AliPayCardUpgradeDetail>(
                        new ExpressionFilterDefinition<AliPayCardUpgradeDetail>(d => d.ID == id && d.TaskID == taskId),
                        DetailUpdate.PullFilter(d => d.PendingStatistics, r => ids.Contains(r.ID)).Set(d => d.UpdateTime, now));
                }).ToList();
                if (!await leaseStillHeld()) throw new InvalidOperationException("Statistics task lease expired before batch acknowledgment");
                await write(writes);
            }
            if (!await leaseStillHeld()) throw new InvalidOperationException("Statistics task lease expired before flag cleanup");
            await clearEmptyFlags();
            return pending.Count <= limit;
        }

        private async Task<bool> TaskLeaseStillHeldAsync(long taskId, string token)
        {
            var owner = await GetTaskAsync(taskId);
            return owner != null && owner.DispatchLease == token && owner.LeaseExpiresAt > DateTime.Now;
        }

        public async Task<bool> ClearStatisticsAsync(long taskId, string token, string batchId, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task?.StatisticsBatch == null || task.StatisticsBatch.ID != batchId ||
                !task.StatisticsBatch.Applied || task.DispatchLease != token || task.LeaseExpiresAt <= now) return false;
            var receiptIds = new HashSet<string>(task.StatisticsBatch.Receipts.Select(r => r.ID));
            var ownerIds = receiptIds.Select(StatisticsReceiptOwner).Distinct().ToList();
            var owners = await details.GetListAsync(d => d.TaskID == taskId && ownerIds.Contains(d.ID),
                d => new { d.ID, d.PendingStatistics, d.StatisticsPending }, readPreference: ReadPreference.Primary);
            if (owners.Count != ownerIds.Count || owners.Any(d =>
                d.PendingStatistics?.Any(r => receiptIds.Contains(r.ID)) == true ||
                (d.StatisticsPending && (d.PendingStatistics?.Count ?? 0) == 0))) return false;
            now = DateTime.Now;
            return await ChangeTaskAsync(t => t.ID == taskId && t.TaskModelVersion == 2 &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.StatisticsBatch.ID == batchId &&
                t.StatisticsBatch.Applied,
                TaskUpdate.Set(t => t.StatisticsBatch, null).Set(t => t.UpdateTime, now));
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> PushCursorPageFilter(
            long taskId, long pushCursor, long scanCursor) =>
            d => d.TaskID == taskId && d.MallCardSNSID > pushCursor && d.MallCardSNSID <= scanCursor;

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> AdvancePushCursorFilter(
            long taskId, string token, long oldCursor, long newCursor, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.DispatchLease == token &&
                t.LeaseExpiresAt > now && t.PushCursor == oldCursor && t.ScanCursor >= newCursor;

        public async Task<bool> AdvancePushCursorAsync(long taskId, string token, int limit, DateTime now)
        {
            RequireLimit(limit, MaxEnqueueLimit);
            var task = await GetTaskAsync(taskId);
            if (task == null || task.DispatchLease != token || task.LeaseExpiresAt <= now) return false;
            var page = await details.GetListAsync(PushCursorPageFilter(taskId, task.PushCursor, task.ScanCursor),
                d => new { d.MallCardSNSID, d.FirstDeliveredAt }, d => d.MallCardSNSID,
                MallCoo.Framework.MongoDB.SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);
            var cursor = task.PushCursor;
            foreach (var d in page)
            {
                if (d.FirstDeliveredAt == null) break;
                cursor = d.MallCardSNSID;
            }
            if (cursor == task.PushCursor) return false;
            return await ChangeTaskAsync(AdvancePushCursorFilter(taskId, token, task.PushCursor, cursor, now),
                TaskUpdate.Set(t => t.PushCursor, cursor).Set(t => t.UpdateTime, now));
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> TerminalStatusFilter(
            long taskId, string token, int status, int step, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.DispatchLease == token &&
                t.LeaseExpiresAt > now && t.Status == status && t.CurrentStep == step &&
                (t.RetryBatch == null || t.RetryBatch.Count == 0) && t.RetryBatchID == null;

        public async Task<bool> HasPendingAsync(long taskId)
        {
            var task = await GetTaskAsync(taskId);
            if (task?.RetryBatchID != null || (task?.RetryBatch?.Count ?? 0) != 0) return true;
            var rows = await details.GetListAsync(d => d.TaskID == taskId &&
                (d.StatisticsPending || d.ProcessState == ProcessState.NotProcess ||
                 d.ProcessState == ProcessState.Processing), d => new { d.ID }, d => d.ID,
                MallCoo.Framework.MongoDB.SortType.Ascending, 1, 0, readPreference: ReadPreference.Primary);
            return rows.Count != 0;
        }

        public async Task<bool> FinalizeTotalAsync(long taskId, string token, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task == null || task.DispatchLease != token || task.LeaseExpiresAt <= now ||
                !task.ScanCompleted || (task.SourceBatch?.Count ?? 0) != 0 ||
                task.StatisticsBatch != null || task.RetryBatchID != null ||
                (task.RetryBatch?.Count ?? 0) != 0) return false;
            var pending = await details.GetListAsync(d => d.TaskID == taskId && d.StatisticsPending,
                d => new { d.ID }, d => d.ID, MallCoo.Framework.MongoDB.SortType.Ascending, 1, 0,
                readPreference: ReadPreference.Primary);
            if (pending.Count != 0) return false;
            return await ChangeTaskAsync(t => t.ID == taskId && t.TaskModelVersion == 2 &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.ScanCompleted &&
                (t.SourceBatch == null || t.SourceBatch.Count == 0) &&
                t.StatisticsBatch == null && t.RetryBatchID == null &&
                (t.RetryBatch == null || t.RetryBatch.Count == 0) && t.GeneratedCount == task.GeneratedCount,
                TaskUpdate.Set(t => t.TotalCount, task.GeneratedCount).Set(t => t.UpdateTime, now));
        }

        public async Task<bool> SetTaskStatusAsync(long taskId, string token, int status, int step, string error, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task == null || task.DispatchLease != token || task.LeaseExpiresAt <= now) return false;
            var finished = status == (int)AliPayCardUpgradeStatus.Completed ||
                status == (int)AliPayCardUpgradeStatus.Canceled;
            var stepName = step switch
            {
                (int)AliPayCardUpgradeStep.Initializing => "初始化",
                (int)AliPayCardUpgradeStep.Pushing => "推送明细",
                (int)AliPayCardUpgradeStep.ApplyingVersion => "切换版本",
                (int)AliPayCardUpgradeStep.Finished => "已结束",
                _ => task.CurrentStepName
            };
            var update = TaskUpdate.Set(t => t.Status, status).Set(t => t.CurrentStep, step)
                .Set(t => t.CurrentStepName, stepName).Set(t => t.LastError, error)
                .Set(t => t.IsActive, !finished).Set(t => t.UpdateTime, now);
            if (finished) update = update.Set(t => t.EndTime, now)
                .Set(t => t.ElapsedMs, task.StartTime.HasValue
                    ? Math.Max(0L, (long)(now - task.StartTime.Value).TotalMilliseconds) : 0L);
            if (finished && (task.RetryBatchID != null || (task.RetryBatch?.Count ?? 0) > 0)) return false;
            return await ChangeTaskAsync(finished
                ? TerminalStatusFilter(taskId, token, task.Status, task.CurrentStep, now)
                : t => t.ID == taskId && t.TaskModelVersion == 2 && t.DispatchLease == token &&
                    t.LeaseExpiresAt > now && t.Status == task.Status && t.CurrentStep == task.CurrentStep,
                update);
        }

        public async Task<bool> SynchronizeConfigAsync(AliPayCardUpgradeTask task, int targetStatus,
            bool switchVersion, DateTime now)
        {
            if (task == null || task.TaskModelVersion != 2 || string.IsNullOrWhiteSpace(task.DispatchLease)) return false;
            var current = await GetTaskAsync(task.ID);
            if (current == null || current.MallID != task.MallID ||
                current.DispatchLease != task.DispatchLease || current.LeaseExpiresAt <= DateTime.Now ||
                (current.Status != 20 && current.Status != 21 && current.Status != 22)) return false;
            var config = await configs.GetAsync(c => c.MallID == task.MallID && c.UpgradeTaskID == task.ID,
                readPreference: ReadPreference.Primary);
            if (config == null) return false;
            if (switchVersion && (config.CardVersion == 31 && config.UpgradeStatus != targetStatus ||
                config.CardVersion == 30 && config.UpgradeStatus != 20)) return false;
            var update = Builders<AliPayCRMConfig>.Update.Set(c => c.UpgradeStatus, targetStatus)
                .Set(c => c.UpgradeLeaseVersion, current.LeaseVersion)
                .Set(c => c.UpdateTime, now);
            if (switchVersion) update = update.Set(c => c.CardVersion, 31);
            var expectedVersion = switchVersion && config.CardVersion == 31 ? 31 : 30;
            var expectedStatus = switchVersion ? expectedVersion == 31 ? targetStatus : 20 : config.UpgradeStatus;
            var guard = Builders<AliPayCRMConfig>.Filter.Where(c => c.ID == config.ID &&
                c.MallID == task.MallID && c.UpgradeTaskID == task.ID &&
                c.CardVersion == expectedVersion && c.UpgradeStatus == expectedStatus)
                & ConfigFenceFilter(task.ID, current.LeaseVersion);
            var result = await configs.UpdateOneAsync(guard, update, writeConcern: WriteConcern.Acknowledged);
            return result != null && result.MatchedCount > 0;
        }

        public static FilterDefinition<AliPayCRMConfig> ConfigFenceFilter(long taskId, long leaseVersion) =>
            Builders<AliPayCRMConfig>.Filter.Eq(c => c.UpgradeTaskID, taskId) &
            (Builders<AliPayCRMConfig>.Filter.Exists(c => c.UpgradeLeaseVersion, false) |
             Builders<AliPayCRMConfig>.Filter.Lte(c => c.UpgradeLeaseVersion, leaseVersion));
    }
}
