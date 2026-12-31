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
        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> ReserveRetryBatchFilter(
            long taskId, string token, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.IsActive &&
                (t.Status == 20 || t.Status == 21 || t.Status == 22) && t.CurrentStep != 5 &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.RetryBatchID == null &&
                (t.RetryBatch == null || t.RetryBatch.Count == 0);

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> RetryBatchHolderFilter(
            long taskId, string token, string batchId, long detailId, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.IsActive &&
                (t.Status == 20 || t.Status == 21 || t.Status == 22) && t.CurrentStep != 5 &&
                t.DispatchLease == token && t.LeaseExpiresAt > now && t.RetryBatchID == batchId &&
                t.RetryBatch.Contains(detailId);

        public async Task<bool> ReserveRetryBatchAsync(long taskId, string token, List<long> detailIds, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(token) || detailIds == null || detailIds.Count == 0 ||
                detailIds.Count > 200 || detailIds.Any(id => id <= 0) ||
                detailIds.Distinct().Count() != detailIds.Count)
                throw new ArgumentException("Retry batch must contain 1 to 200 distinct detail IDs", nameof(detailIds));
            foreach (var id in detailIds)
            {
                var detail = await GetDetailAsync(id);
                if (detail == null || detail.TaskID != taskId || detail.ProcessState != ProcessState.Fail ||
                    detail.StatisticsPending || (detail.PendingStatistics?.Count ?? 0) != 0) return false;
            }
            return await ChangeTaskAsync(ReserveRetryBatchFilter(taskId, token, now),
                TaskUpdate.Set(t => t.RetryBatchID, Guid.NewGuid().ToString("N"))
                    .Set(t => t.RetryBatch, detailIds.ToList()).Set(t => t.UpdateTime, now));
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> ReservedRetryDetailFilter(
            long taskId, AliPayCardUpgradeDetail detail) =>
            d => d.ID == detail.ID && d.TaskID == taskId && d.ProcessState == ProcessState.Fail &&
                d.ReceiptSequence == detail.ReceiptSequence && !d.StatisticsPending &&
                d.PendingStatistics.Count == 0;

        public static AliPayCardUpgradeStatistics RetryReceipt(AliPayCardUpgradeDetail detail) =>
            new AliPayCardUpgradeStatistics
            {
                ID = detail.ID + ":" + (detail.ReceiptSequence + 1),
                Sequence = detail.ReceiptSequence + 1, Fail = -1
            };

        public static UpdateDefinition<AliPayCardUpgradeDetail> ReservedRetryDetailUpdate(
            AliPayCardUpgradeDetail detail, DateTime now, string batchId = null) =>
            DetailUpdate.Set(d => d.ProcessState, ProcessState.NotProcess)
                .Set(d => d.IsLocked, false).Set(d => d.AttemptCount, 0L)
                .Set(d => d.Outcome, "Retry").Set(d => d.NextRetryTime, null)
                .Set(d => d.PushLease, null).Set(d => d.ProcessLease, null)
                .Set(d => d.StatisticsPending, true).Set(d => d.LastRetryBatchID, batchId)
                .Inc(d => d.ReceiptSequence, 1).Push(d => d.PendingStatistics, RetryReceipt(detail))
                .Set(d => d.UpdateTime, now);

        public async Task<bool> RetryReservedDetailAsync(long taskId, string token, long detailId, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            var batchId = task?.RetryBatchID;
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrEmpty(batchId) ||
                !task.RetryBatch.Contains(detailId) ||
                !await RetryHolderStillHeldAsync(taskId, token, batchId, detailId)) return false;
            var detail = await GetDetailAsync(detailId);
            if (detail?.TaskID != taskId) return false;
            if (detail.LastRetryBatchID == batchId) return true;
            if (detail.ProcessState != ProcessState.Fail || detail.StatisticsPending ||
                (detail.PendingStatistics?.Count ?? 0) != 0) return false;
            if (!await RetryHolderStillHeldAsync(taskId, token, batchId, detailId)) return false;
            return await DetailChangedAsync(ReservedRetryDetailFilter(taskId, detail),
                ReservedRetryDetailUpdate(detail, now, batchId));
        }

        private async Task<bool> RetryHolderStillHeldAsync(long taskId, string token, string batchId, long detailId)
        {
            var owner = await tasks.GetAsync(RetryBatchHolderFilter(taskId, token, batchId, detailId, DateTime.Now),
                readPreference: ReadPreference.Primary);
            return owner != null;
        }

        public async Task<bool> ClearRetryBatchAsync(long taskId, string token, DateTime now)
        {
            var task = await GetTaskAsync(taskId);
            if (task == null || string.IsNullOrEmpty(task.RetryBatchID) || task.RetryBatch == null ||
                task.RetryBatch.Count == 0 || task.RetryBatch.Count > 200 ||
                task.StatisticsBatch != null || task.DispatchLease != token ||
                task.LeaseExpiresAt <= DateTime.Now) return false;
            var batchId = task.RetryBatchID;
            foreach (var id in task.RetryBatch)
            {
                var detail = await GetDetailAsync(id);
                if (detail == null || detail.TaskID != taskId || detail.LastRetryBatchID != batchId ||
                    detail.StatisticsPending || (detail.PendingStatistics?.Count ?? 0) != 0) return false;
            }
            return await ChangeTaskAsync(ClearRetryBatchFilter(taskId, token, batchId,
                task.RetryBatch.Count, task.Status, DateTime.Now),
                ClearRetryBatchUpdate(task.Status, now));
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> ClearRetryBatchFilter(
            long taskId, string token, string batchId, int count, int status, DateTime now) =>
            t => t.ID == taskId && t.TaskModelVersion == 2 && t.DispatchLease == token &&
                t.LeaseExpiresAt > now && t.Status == status &&
                t.RetryBatchID == batchId && t.RetryBatch.Count == count &&
                t.StatisticsBatch == null;

        public static UpdateDefinition<AliPayCardUpgradeTask> ClearRetryBatchUpdate(int status, DateTime now)
        {
            var update = TaskUpdate.Set(t => t.RetryBatchID, null)
                .Set(t => t.RetryBatch, new List<long>()).Set(t => t.UpdateTime, now);
            if (status == (int)AliPayCardUpgradeStatus.Failed)
                update = update.Set(t => t.Status, (int)AliPayCardUpgradeStatus.Upgrading)
                    .Set(t => t.NextDispatchTime, now);
            return update;
        }
    }
}
