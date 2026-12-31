using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository.AliPay
{
    public partial class AliPayCardUpgradeStore : IAliPayCardUpgradeManualSkipStore
    {
        public Task<AliPayCRMConfig> GetManualSkipConfigAsync(long mallId) =>
            configs.GetAsync(c => c.MallID == mallId, readPreference: ReadPreference.Primary);

        public async Task<long> AllocateManualLogIdAsync()
        {
            var log = new AliPayCardUpgradeLog();
            await new AliPayCardUpgradeLogRepo().CreateIncIDAsync(log);
            return log.ID;
        }

        public static FilterDefinition<AliPayCardUpgradeDetail> ManualSkipFilter(
            AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail, DateTime now)
        {
            var f = Builders<AliPayCardUpgradeDetail>.Filter;
            return f.Eq(d => d.ID, detail.ID) & f.Eq(d => d.TaskID, task.ID) & f.Eq(d => d.MallID, task.MallID)
                & f.Eq(d => d.ProcessState, ProcessState.Fail) & f.Ne(d => d.IsRollbackOnly, true)
                & f.Ne(d => d.Outcome, "RollbackOnly") & f.Eq(d => d.Outcome, detail.Outcome)
                & (f.Eq(d => d.RollbackState, 0) | f.Exists(d => d.RollbackState, false))
                & (f.Eq(d => d.StatisticsPending, false) | f.Exists(d => d.StatisticsPending, false))
                & (f.Size(d => d.PendingStatistics, 0) | f.Eq(d => d.PendingStatistics, null))
                & (f.Size(d => d.ManualOperations, 0) | f.Eq(d => d.ManualOperations, null))
                & (detail.ReceiptSequence == 0
                    ? f.Eq(d => d.ReceiptSequence, 0) | f.Exists(d => d.ReceiptSequence, false)
                    : f.Eq(d => d.ReceiptSequence, detail.ReceiptSequence))
                & (detail.LeaseVersion == 0
                    ? f.Eq(d => d.LeaseVersion, 0) | f.Exists(d => d.LeaseVersion, false)
                    : f.Eq(d => d.LeaseVersion, detail.LeaseVersion))
                & (f.Eq(d => d.PushLease, null) | f.Ne(d => d.PushLeaseExpiresAt, null) & f.Lte(d => d.PushLeaseExpiresAt, now))
                & (f.Eq(d => d.ProcessLease, null) | f.Ne(d => d.ProcessLeaseExpiresAt, null) & f.Lte(d => d.ProcessLeaseExpiresAt, now));
        }

        public static UpdateDefinition<AliPayCardUpgradeDetail> ManualSkipUpdate(
            AliPayCardUpgradeDetail detail, AliPayCardUpgradeManualOperation operation, DateTime now)
        {
            var receipt = new AliPayCardUpgradeStatistics
            {
                ID = operation.ReceiptID, Sequence = detail.ReceiptSequence + 1, Fail = -1, Skipped = 1
            };
            return DetailUpdate.Set(d => d.ProcessState, ProcessState.Success).Set(d => d.IsLocked, true)
                .Set(d => d.Outcome, "Skipped").Set(d => d.SkipReason, operation.Reason)
                .Set(d => d.EndTime, now).Set(d => d.UpdateTime, now).Set(d => d.NextRetryTime, null)
                .Set(d => d.PushLease, null).Set(d => d.PushLeaseExpiresAt, null)
                .Set(d => d.ProcessLease, null).Set(d => d.ProcessLeaseExpiresAt, null)
                .Set(d => d.DeliveryWaitExpiresAt, null).Set(d => d.StatisticsPending, true)
                .Set(d => d.ReceiptSequence, detail.ReceiptSequence + 1)
                .Set(d => d.PendingStatistics, new[] { receipt }.ToList())
                .Set(d => d.ManualOperations, new[] { operation }.ToList());
        }

        public static System.Linq.Expressions.Expression<Func<AliPayCardUpgradeTask, bool>> ManualSkipParentFilter(
            AliPayCardUpgradeTask snapshot, string token, DateTime now) =>
            t => t.ID == snapshot.ID && t.MallID == snapshot.MallID && t.TaskModelVersion == 2 && t.IsActive &&
                (t.Status == 20 || t.Status == 21 || t.Status == 22) && t.Status == snapshot.Status &&
                t.CurrentStep != 5 && t.CurrentStep == snapshot.CurrentStep &&
                t.DispatchLease == token && t.LeaseVersion == snapshot.LeaseVersion && t.LeaseExpiresAt > now &&
                t.StatisticsBatch == null && t.RetryBatchID == null && (t.RetryBatch == null || t.RetryBatch.Count == 0);

        public static async Task<bool> CommitManualSkipAsync(IClientSessionHandle session,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeParent,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeConfig,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeDetail)
        {
            try
            {
                return await session.WithTransactionAsync(async (transaction, cancellation) =>
                {
                    if (!await writeParent(transaction, cancellation) || !await writeConfig(transaction, cancellation) ||
                        !await writeDetail(transaction, cancellation)) throw new ManualSkipChangedException();
                    return true;
                }, new TransactionOptions(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority));
            }
            catch (ManualSkipChangedException) { return false; }
        }

        private sealed class ManualSkipChangedException : Exception { }

        public async Task<bool> SkipFailedDetailAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail,
            AliPayCardUpgradeManualOperation operation, string token, DateTime now)
        {
            if (task == null || detail == null || operation == null || string.IsNullOrWhiteSpace(token) ||
                operation.LogID <= 0 || string.IsNullOrWhiteSpace(operation.ID) || operation.OperatorID <= 0 ||
                operation.BeforeState != detail.ProcessState || operation.BeforeOutcome != detail.Outcome ||
                operation.AfterState != ProcessState.Success || operation.AfterOutcome != "Skipped" ||
                operation.ReceiptID != detail.ID + ":" + (detail.ReceiptSequence + 1) ||
                AliPayCardUpgradeManualSkipRules.ValidateReason(operation.Reason) != null ||
                !AliPayCardUpgradeManualSkipRules.CanSkip(task, detail, now)) return false;

            var parentCollection = tasks.GetCollection(ReadPreference.Primary);
            var client = parentCollection.Database.Client;
            var configNamespace = configs.GetCollection(ReadPreference.Primary).CollectionNamespace;
            var detailNamespace = details.GetCollection(ReadPreference.Primary).CollectionNamespace;
            var configCollection = client.GetDatabase(configNamespace.DatabaseNamespace.DatabaseName)
                .GetCollection<AliPayCRMConfig>(configNamespace.CollectionName);
            var detailCollection = client.GetDatabase(detailNamespace.DatabaseNamespace.DatabaseName)
                .GetCollection<AliPayCardUpgradeDetail>(detailNamespace.CollectionName);
            using var session = await client.StartSessionAsync();
            var f = Builders<AliPayCRMConfig>.Filter;
            return await CommitManualSkipAsync(session,
                async (transaction, cancellation) =>
                    (await parentCollection.UpdateOneAsync(transaction, ManualSkipParentFilter(task, token, DateTime.Now),
                        TaskUpdate.Inc(t => t.ManualOperationRevision, 1).Set(t => t.UpdateTime, now),
                        cancellationToken: cancellation)).ModifiedCount == 1,
                async (transaction, cancellation) =>
                    (await configCollection.UpdateOneAsync(transaction, f.Eq(c => c.MallID, task.MallID)
                            & f.Eq(c => c.UpgradeTaskID, task.ID) & f.Eq(c => c.CardVersion, 30)
                            & f.In(c => c.UpgradeStatus, new[] { 20, 21, 22 }) & ConfigFenceFilter(task.ID, task.LeaseVersion),
                        Builders<AliPayCRMConfig>.Update.Set(c => c.UpgradeLeaseVersion, task.LeaseVersion),
                        cancellationToken: cancellation)).MatchedCount == 1,
                async (transaction, cancellation) =>
                    (await detailCollection.UpdateOneAsync(transaction, ManualSkipFilter(task, detail, DateTime.Now),
                        ManualSkipUpdate(detail, operation, now), cancellationToken: cancellation)).ModifiedCount == 1);
        }

        public static AliPayCardUpgradeLog ManualOperationLog(AliPayCardUpgradeTask task,
            AliPayCardUpgradeDetail detail, AliPayCardUpgradeManualOperation operation) => new AliPayCardUpgradeLog
            {
                ID = operation.LogID, MallID = task.MallID, TaskID = task.ID, ManualOperationID = operation.ID,
                LogType = 4, Level = 2, Step = task.CurrentStep,
                Message = $"人工跳过失败明细 {detail.ID}（用户 {detail.UserID}）",
                Detail = $"商场：{task.MallID}\n任务：{task.ID}\n明细：{detail.ID}\n用户：{detail.UserID}\n卡关联：{detail.RefID}\n"
                    + $"处置：{operation.BeforeState}/{operation.BeforeOutcome} → {operation.AfterState}/{operation.AfterOutcome}\n"
                    + $"跳过原因：{operation.Reason}\n原错误：{operation.Error}",
                OperatorID = operation.OperatorID, Operator = operation.Operator, CreateTime = operation.Time
            };

        public static UpdateDefinition<AliPayCardUpgradeLog> ManualOperationLogUpdate(AliPayCardUpgradeLog log)
        {
            var u = Builders<AliPayCardUpgradeLog>.Update;
            return u.SetOnInsert(x => x.ID, log.ID).SetOnInsert(x => x.MallID, log.MallID)
                .SetOnInsert(x => x.TaskID, log.TaskID).SetOnInsert(x => x.ManualOperationID, log.ManualOperationID)
                .SetOnInsert(x => x.LogType, log.LogType).SetOnInsert(x => x.Level, log.Level)
                .SetOnInsert(x => x.Step, log.Step).SetOnInsert(x => x.Message, log.Message)
                .SetOnInsert(x => x.Detail, log.Detail).SetOnInsert(x => x.OperatorID, log.OperatorID)
                .SetOnInsert(x => x.Operator, log.Operator).SetOnInsert(x => x.CreateTime, log.CreateTime);
        }

        private async Task EnsureManualOperationLogAsync(AliPayCardUpgradeTask task,
            AliPayCardUpgradeDetail detail, string receiptId)
        {
            var operation = detail.ManualOperations?.SingleOrDefault(o => o.ReceiptID == receiptId);
            if (operation == null) return;
            if (operation.LogID <= 0 || string.IsNullOrWhiteSpace(operation.ID))
                throw new InvalidOperationException("人工处置日志标识缺失，保留回执等待核查");
            var log = ManualOperationLog(task, detail, operation);
            var f = Builders<AliPayCardUpgradeLog>.Filter;
            var collection = new AliPayCardUpgradeLogRepo().GetCollection(ReadPreference.Primary)
                .WithWriteConcern(WriteConcern.WMajority);
            await collection.UpdateOneAsync(f.Eq(x => x.ID, log.ID) & f.Eq(x => x.ManualOperationID, operation.ID)
                    & f.Eq(x => x.TaskID, task.ID) & f.Eq(x => x.MallID, task.MallID),
                ManualOperationLogUpdate(log), new UpdateOptions { IsUpsert = true });
        }
    }
}
