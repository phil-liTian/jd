using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Mc.ClientUser.Repository.AliPay;
using System.Reflection;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardUpgradeManualSkipStoreTests
{
    [Theory]
    [InlineData(40)]
    [InlineData(90)]
    public async Task ExpiredSkipCannotCommitAfterAnotherOwnerStartsRollbackOrCancels(int nextStatus)
    {
        var now = DateTime.Now;
        var parent = new AliPayCardUpgradeTask { ID = 7, MallID = 10008, TaskModelVersion = 2,
            IsActive = true, Status = 22, CurrentStep = 4, DispatchLease = "old", LeaseVersion = 3,
            LeaseExpiresAt = now.AddMinutes(10) };
        var snapshot = BsonSerializer.Deserialize<AliPayCardUpgradeTask>(parent.ToBson());
        var transaction = DispatchProxy.Create<IClientSessionHandle, TransactionProxy>();
        var proxy = (TransactionProxy)(object)transaction;
        var configWrites = 0;
        var detailWrites = 0;
        parent.Status = nextStatus;
        parent.DispatchLease = "new";
        parent.LeaseVersion++;
        Assert.False(await AliPayCardUpgradeStore.CommitManualSkipAsync(transaction,
            (_, _) => Task.FromResult(AliPayCardUpgradeStore.ManualSkipParentFilter(snapshot, "old", now.AddMinutes(11)).Compile()(parent)),
            (_, _) => { configWrites++; return Task.FromResult(true); },
            (_, _) => { detailWrites++; return Task.FromResult(true); }));
        Assert.Equal(0, configWrites);
        Assert.Equal(0, detailWrites);
        Assert.False(proxy.Committed);
        Assert.Equal(nextStatus, parent.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task AnyCasMismatchAbortsWholeManualSkipTransaction(int failedStage)
    {
        var transaction = DispatchProxy.Create<IClientSessionHandle, TransactionProxy>();
        var proxy = (TransactionProxy)(object)transaction;
        var calls = 0;
        Task<bool> Write(IClientSessionHandle session, CancellationToken cancellation)
        {
            Assert.Same(transaction, session);
            return Task.FromResult(calls++ != failedStage);
        }
        Assert.False(await AliPayCardUpgradeStore.CommitManualSkipAsync(transaction, Write, Write, Write));
        Assert.Equal(failedStage + 1, calls);
        Assert.False(proxy.Committed);
    }

    [Fact]
    public async Task ParentConfigAndDetailShareOneSnapshotMajorityTransaction()
    {
        var transaction = DispatchProxy.Create<IClientSessionHandle, TransactionProxy>();
        var proxy = (TransactionProxy)(object)transaction;
        var calls = 0;
        Task<bool> Write(IClientSessionHandle session, CancellationToken cancellation)
        {
            Assert.Same(transaction, session);
            calls++;
            return Task.FromResult(true);
        }
        Assert.True(await AliPayCardUpgradeStore.CommitManualSkipAsync(transaction, Write, Write, Write));
        Assert.Equal(3, calls);
        Assert.True(proxy.Committed);
        Assert.Equal(ReadConcern.Snapshot, proxy.Options.ReadConcern);
        Assert.Equal(ReadPreference.Primary, proxy.Options.ReadPreference);
        Assert.Equal(WriteConcern.WMajority, proxy.Options.WriteConcern);
    }

    public class TransactionProxy : DispatchProxy
    {
        public bool Committed;
        public TransactionOptions Options;
        protected override object Invoke(MethodInfo method, object[] args)
        {
            if (method.Name != "WithTransactionAsync") throw new NotSupportedException(method.Name);
            Options = (TransactionOptions)args[1];
            return RunAsync((Func<IClientSessionHandle, CancellationToken, Task<bool>>)args[0], (CancellationToken)args[2]);
        }
        private async Task<bool> RunAsync(Func<IClientSessionHandle, CancellationToken, Task<bool>> callback, CancellationToken cancellation)
        {
            var result = await callback((IClientSessionHandle)(object)this, cancellation);
            Committed = true;
            return result;
        }
    }

    [Theory]
    [InlineData(20, 30, 2, 4, true, 7, true)]
    [InlineData(21, 30, 2, 4, true, 7, true)]
    [InlineData(22, 30, 2, 4, true, 7, true)]
    [InlineData(22, 31, 2, 4, true, 7, false)]
    [InlineData(22, 30, 1, 4, true, 7, false)]
    [InlineData(22, 30, 2, 5, true, 7, false)]
    [InlineData(22, 30, 2, 4, false, 7, false)]
    [InlineData(22, 30, 2, 4, true, 8, false)]
    [InlineData(40, 30, 2, 4, true, 7, false)]
    [InlineData(90, 30, 2, 4, true, 7, false)]
    [InlineData(30, 30, 2, 4, true, 7, false)]
    public void OnlyCurrentActiveModel2UpgradeCanBeControlled(int status, int version, int model,
        int step, bool active, long currentId, bool expected)
    {
        var task = new AliPayCardUpgradeTask { ID = 7, MallID = 10008, TaskModelVersion = model,
            Status = status, CurrentStep = step, IsActive = active };
        var config = new AliPayCRMConfig { MallID = 10008, UpgradeTaskID = currentId, CardVersion = version, UpgradeStatus = 22 };
        Assert.Equal(expected, AliPayCardUpgradeManualSkipRules.CanControl(task, config));
        config.MallID++;
        Assert.False(AliPayCardUpgradeManualSkipRules.CanControl(task, config));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void BusyPendingForeignOrRollbackDetailsCannotBeSkipped(int problem)
    {
        var now = DateTime.Now;
        var task = new AliPayCardUpgradeTask { ID = 7, MallID = 10008 };
        var detail = FailedDetail();
        Assert.True(AliPayCardUpgradeManualSkipRules.CanSkip(task, detail, now));
        if (problem == 0) detail.ProcessState = ProcessState.Processing;
        if (problem == 1) detail.StatisticsPending = true;
        if (problem == 2) detail.PendingStatistics.Add(new() { ID = "11:2" });
        if (problem == 3) { detail.ProcessLease = "busy"; detail.ProcessLeaseExpiresAt = now.AddSeconds(1); }
        if (problem == 4) { detail.PushLease = "busy"; detail.PushLeaseExpiresAt = now.AddSeconds(1); }
        if (problem == 5) detail.TaskID = 8;
        if (problem == 6) detail.IsRollbackOnly = true;
        if (problem == 7) detail.RollbackState = 1;
        Assert.False(AliPayCardUpgradeManualSkipRules.CanSkip(task, detail, now));
    }

    [Fact]
    public void SkipUpdateSavesHistoryAndReceiptTogetherAndPreservesRemoteEvidence()
    {
        var now = DateTime.Now;
        var detail = FailedDetail();
        var operation = AliPayCardUpgradeManualSkipRules.CreateOperation(detail, 101, 9, "operator", "  accepted  ", now);
        var serializer = BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>();
        var update = AliPayCardUpgradeStore.ManualSkipUpdate(detail, operation, now)
            .Render(serializer, BsonSerializer.SerializerRegistry).AsBsonDocument;
        var set = update["$set"].AsBsonDocument;
        Assert.Equal((int)ProcessState.Success, set["ProcessState"].AsInt32);
        Assert.Equal("Skipped", set["Outcome"].AsString);
        Assert.Equal("accepted", set["SkipReason"].AsString);
        Assert.True(set["StatisticsPending"].AsBoolean);
        var history = set["ManualOperations"].AsBsonArray.Single();
        Assert.Equal("original failure", history["Error"].AsString);
        Assert.Equal((int)ProcessState.Fail, history["BeforeState"].AsInt32);
        Assert.Equal("Failed", history["BeforeOutcome"].AsString);
        Assert.Equal(101, history["LogID"].ToInt64());
        Assert.Equal(9, history["OperatorID"].ToInt64());
        var receipt = set["PendingStatistics"].AsBsonArray.Single();
        Assert.Equal("11:3", receipt["ID"].AsString);
        Assert.Equal(-1, receipt["Fail"].ToInt64());
        Assert.Equal(1, receipt["Skipped"].ToInt64());
        Assert.Equal(0, receipt["Success"].ToInt64());
        foreach (var field in new[] { "LastError", "RemoteAttemptCount", "AttemptCount", "RetryCount", "RollbackState", "TargetTemplateID" })
            Assert.False(set.Contains(field), field + " must be preserved");
        var batch = new AliPayCardUpgradeStatisticsBatch { Receipts = new() {
            BsonSerializer.Deserialize<AliPayCardUpgradeStatistics>(receipt.AsBsonDocument) } };
        var counterUpdate = AliPayCardUpgradeStore.ApplyBatchUpdate(batch, now).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(), BsonSerializer.SerializerRegistry).AsBsonDocument;
        Assert.Equal(0, counterUpdate["$inc"]["ProcessedCount"].ToInt64());
        Assert.Equal(0, counterUpdate["$inc"]["FailureAttemptCount"].ToInt64());
    }

    [Fact]
    public void SkipCasIncludesIdentityFailedStateSequenceEmptyHistoryAndHistoricalFieldCompatibility()
    {
        var task = new AliPayCardUpgradeTask { ID = 7, MallID = 10008 };
        var detail = FailedDetail();
        detail.ReceiptSequence = 0;
        var rendered = AliPayCardUpgradeStore.ManualSkipFilter(task, detail, DateTime.Now).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry).ToString();
        foreach (var field in new[] { "_id", "TaskID", "MallID", "ProcessState", "ReceiptSequence", "PendingStatistics",
            "ManualOperations", "PushLeaseExpiresAt", "ProcessLeaseExpiresAt", "StatisticsPending", "$exists", "$size" })
            Assert.Contains(field, rendered);
        detail.ReceiptSequence = 2;
        rendered = AliPayCardUpgradeStore.ManualSkipFilter(task, detail, DateTime.Now).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry).ToString();
        Assert.DoesNotContain("\"ReceiptSequence\" : { \"$exists\"", rendered);
    }

    [Fact]
    public async Task ManualLogFailureRetainsReceiptAndReplayWritesOneStableLogBeforeAcknowledging()
    {
        var owner = FailedDetail();
        var operation = AliPayCardUpgradeManualSkipRules.CreateOperation(owner, 101, 9, "operator", "accepted", DateTime.Now);
        owner.PendingStatistics.Add(new() { ID = operation.ReceiptID });
        owner.ManualOperations.Add(operation);
        owner.StatisticsPending = true;
        var logs = new HashSet<long>();
        var fail = true;
        var pulls = 0;
        Task<bool> Ack() => AliPayCardUpgradeStore.AcknowledgeReceiptAsync(owner, operation.ReceiptID,
            () => Task.FromResult(true), () => {
                pulls++; owner.PendingStatistics.Clear(); return Task.FromResult(true);
            }, () => { owner.StatisticsPending = owner.PendingStatistics.Count > 0; return Task.CompletedTask; },
            () => {
                logs.Add(operation.LogID);
                if (fail) throw new IOException("log reply lost after write");
                return Task.CompletedTask;
            });
        await Assert.ThrowsAsync<IOException>(Ack);
        Assert.Single(owner.PendingStatistics);
        Assert.Single(owner.ManualOperations);
        Assert.True(owner.StatisticsPending);
        Assert.Equal(0, pulls);
        fail = false;
        Assert.True(await Ack());
        Assert.False(await Ack());
        Assert.Single(logs);
        Assert.Equal(1, pulls);
        Assert.False(owner.StatisticsPending);
    }

    [Fact]
    public async Task LosingParentLeaseDuringManualLogProjectionCannotRemoveReceipt()
    {
        var owner = FailedDetail();
        owner.PendingStatistics.Add(new() { ID = "11:3" });
        var held = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => AliPayCardUpgradeStore.AcknowledgeReceiptAsync(owner, "11:3",
            () => Task.FromResult(held), () => throw new Exception("must not pull"), () => Task.CompletedTask,
            () => { held = false; return Task.CompletedTask; }));
        Assert.Single(owner.PendingStatistics);
    }

    [Fact]
    public void ManualLogProjectionUsesOriginalTimeOperatorAndOnlyInsertsOnFirstUpsert()
    {
        var detail = FailedDetail();
        var time = DateTime.Now.AddHours(-1);
        var operation = AliPayCardUpgradeManualSkipRules.CreateOperation(detail, 101, 9, "operator", "accepted", time);
        var log = AliPayCardUpgradeStore.ManualOperationLog(new() { ID = 7, MallID = 10008 }, detail, operation);
        Assert.Equal(time, log.CreateTime);
        Assert.Equal(operation.ID, log.ManualOperationID);
        Assert.Contains("original failure", log.Detail);
        Assert.Contains("card-ref", log.Detail);
        var update = AliPayCardUpgradeStore.ManualOperationLogUpdate(log).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeLog>(), BsonSerializer.SerializerRegistry).AsBsonDocument;
        Assert.Single(update);
        Assert.Equal(101, update["$setOnInsert"]["_id"].ToInt64());
        Assert.Equal(9, update["$setOnInsert"]["OperatorID"].ToInt64());
    }

    private static AliPayCardUpgradeDetail FailedDetail() => new()
    {
        ID = 11, TaskID = 7, MallID = 10008, UserID = 502, RefID = "card-ref",
        ProcessState = ProcessState.Fail, Outcome = "Failed", LastError = "original failure", ReceiptSequence = 2
    };

    [Fact]
    public void ManualHistoryIsRetainedWhenHistoricalDocumentsAreReadAndSaved()
    {
        var document = new BsonDocument
        {
            { "_id", 7L }, { "LastError", "original failure" },
            { "ManualOperations", new BsonArray { new BsonDocument
                {
                    { "ID", "operation-1" }, { "LogID", 42L }, { "ReceiptID", "7:2" },
                    { "OperatorID", 9L }, { "Operator", "operator" }, { "Time", DateTime.UtcNow },
                    { "Reason", "accepted" }, { "BeforeState", (int)ProcessState.Fail },
                    { "BeforeOutcome", "Failed" }, { "AfterState", (int)ProcessState.Success },
                    { "AfterOutcome", "Skipped" }, { "Error", "original failure" }
                } } }
        };
        var detail = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(document);
        var saved = detail.ToBsonDocument();
        Assert.True(saved.Contains("ManualOperations"), "The durable manual history must survive deserialization");
        Assert.Equal("operation-1", saved["ManualOperations"][0]["ID"].AsString);
        Assert.Null(detail.RemoteAttemptCount);
        Assert.Equal("original failure", detail.LastError);
    }
}
