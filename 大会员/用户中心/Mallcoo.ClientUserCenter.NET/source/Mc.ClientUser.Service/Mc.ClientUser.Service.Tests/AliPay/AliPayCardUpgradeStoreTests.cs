using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository.AliPay;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Bson;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardUpgradeStoreTests
{
    [Fact]
    public async Task BatchAcknowledgmentGroupsReceiptsAndUsesConstantLeaseChecks()
    {
        var fixture = new StatisticsBatchFixture(25, 4);
        Assert.True(await fixture.Acknowledge());
        Assert.Equal(1, fixture.WriteCalls);
        Assert.Equal(25, fixture.WrittenModels);
        Assert.Equal(3, fixture.LeaseChecks);
        Assert.Equal(1, fixture.ClearCalls);
        Assert.All(fixture.Owners, d => { Assert.Empty(d.PendingStatistics); Assert.False(d.StatisticsPending); });
    }

    [Fact]
    public async Task BatchAcknowledgmentPreservesConcurrentReceiptsAndOtherFields()
    {
        var fixture = new StatisticsBatchFixture(1, 3);
        fixture.BeforeWrite = () => fixture.Owners[0].PendingStatistics.Add(new() { ID = "11:4", Success = 1 });
        Assert.True(await fixture.Acknowledge());
        Assert.Equal("11:4", Assert.Single(fixture.Owners[0].PendingStatistics).ID);
        Assert.True(fixture.Owners[0].StatisticsPending);
        fixture.BeforeWrite = null;
        Assert.True(await fixture.Acknowledge());
        Assert.Equal(1, fixture.WriteCalls);
        Assert.Equal("11:4", Assert.Single(fixture.Owners[0].PendingStatistics).ID);
    }

    [Fact]
    public async Task BatchAcknowledgmentResumesAfterPartialBulkWrite()
    {
        var fixture = new StatisticsBatchFixture(2, 2) { FailAfterModels = 1 };
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Acknowledge());
        Assert.Empty(fixture.Owners[0].PendingStatistics);
        Assert.True(fixture.Owners[0].StatisticsPending);
        Assert.Equal(2, fixture.Owners[1].PendingStatistics.Count);
        Assert.Equal(0, fixture.ClearCalls);
        fixture.FailAfterModels = 0;
        Assert.True(await fixture.Acknowledge());
        Assert.Equal(2, fixture.WrittenModels);
        Assert.All(fixture.Owners, d => { Assert.Empty(d.PendingStatistics); Assert.False(d.StatisticsPending); });
    }

    [Fact]
    public async Task BatchReplayRepairsEmptyFlagsWithoutRepeatingBulkWrite()
    {
        var fixture = new StatisticsBatchFixture(2, 2) { FailClear = true };
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Acknowledge());
        Assert.All(fixture.Owners, d => { Assert.Empty(d.PendingStatistics); Assert.True(d.StatisticsPending); });
        fixture.FailClear = false;
        Assert.True(await fixture.Acknowledge());
        Assert.Equal(1, fixture.WriteCalls);
        Assert.All(fixture.Owners, d => Assert.False(d.StatisticsPending));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task BatchAcknowledgmentStopsAtLeaseLossAndCanResume(int loseAt)
    {
        var fixture = new StatisticsBatchFixture(2, 2) { LoseLeaseAt = loseAt };
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Acknowledge());
        Assert.Equal(loseAt == 3 ? 1 : 0, fixture.WriteCalls);
        Assert.Equal(0, fixture.ClearCalls);
        fixture.LoseLeaseAt = 0;
        Assert.True(await fixture.Acknowledge());
        Assert.All(fixture.Owners, d => Assert.False(d.StatisticsPending));
    }

    [Fact]
    public async Task BatchAcknowledgmentHonorsReducedLimitAcrossDetailBoundaries()
    {
        var fixture = new StatisticsBatchFixture(2, 3);
        Assert.False(await fixture.Acknowledge(4));
        Assert.Empty(fixture.Owners[0].PendingStatistics);
        Assert.Equal(new[] { "12:2", "12:3" }, fixture.Owners[1].PendingStatistics.Select(r => r.ID));
        Assert.False(fixture.Owners[0].StatisticsPending);
        Assert.True(fixture.Owners[1].StatisticsPending);
        Assert.False(await fixture.Acknowledge(1));
        Assert.True(await fixture.Acknowledge(1));
        Assert.All(fixture.Owners, d => Assert.False(d.StatisticsPending));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BatchAcknowledgmentRejectsMissingOrForeignDetailBeforeWriting(bool foreign)
    {
        var fixture = new StatisticsBatchFixture(2, 1);
        if (foreign) fixture.Owners[1].TaskID = 6;
        else fixture.Owners.RemoveAt(1);
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Acknowledge());
        Assert.Equal(0, fixture.WriteCalls);
        Assert.Equal(0, fixture.ClearCalls);
        Assert.Single(fixture.Owners[0].PendingStatistics);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ManualLogFailureOrLostLeaseRetainsReceiptsBeforeOrdinaryBulkWrite(bool loseLease)
    {
        var fixture = new StatisticsBatchFixture(2, 1);
        fixture.Owners[1].ManualOperations = new() { new() { ReceiptID = "12:1", LogID = 100, ID = "manual" } };
        fixture.FailManualLog = !loseLease;
        if (loseLease) fixture.AfterManualLog = () => fixture.LeaseHeld = false;
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Acknowledge());
        Assert.Equal(0, fixture.WriteCalls);
        Assert.All(fixture.Owners, d => Assert.Single(d.PendingStatistics));
        fixture.FailManualLog = false;
        fixture.LeaseHeld = true;
        fixture.AfterManualLog = null;
        Assert.True(await fixture.Acknowledge());
        Assert.Single(fixture.ManualLogs);
        Assert.Equal(1, fixture.WrittenModels);
        Assert.All(fixture.Owners, d => Assert.False(d.StatisticsPending));
    }

    private sealed class StatisticsBatchFixture
    {
        public readonly List<AliPayCardUpgradeDetail> Owners = new();
        public readonly AliPayCardUpgradeStatisticsBatch Batch = new() { ID = "statistics", Applied = true, Receipts = new() };
        public readonly HashSet<string> ManualLogs = new();
        public int WriteCalls, WrittenModels, ClearCalls, LeaseChecks, LoseLeaseAt, FailAfterModels;
        public bool FailClear, FailManualLog, LeaseHeld = true;
        public Action BeforeWrite, AfterManualLog;

        public StatisticsBatchFixture(int details, int receipts)
        {
            for (var i = 0; i < details; i++)
            {
                var owner = new AliPayCardUpgradeDetail { ID = 11 + i, TaskID = 5, StatisticsPending = true, PendingStatistics = new() };
                for (var j = 1; j <= receipts; j++)
                {
                    var receipt = new AliPayCardUpgradeStatistics { ID = owner.ID + ":" + j, Sequence = j, Generated = 1 };
                    owner.PendingStatistics.Add(receipt);
                    Batch.Receipts.Add(receipt);
                }
                Owners.Add(owner);
            }
        }

        private Task<bool> Held() => Task.FromResult(++LeaseChecks != LoseLeaseAt && LeaseHeld);

        public Task<bool> Acknowledge(int limit = 100) => AliPayCardUpgradeStore.AcknowledgeStatisticsBatchAsync(
            5, Batch, Owners.Select(d => BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(d.ToBson())).ToList(),
            limit, DateTime.Now, Held,
            (snapshot, receiptId) => AliPayCardUpgradeStore.AcknowledgeReceiptAsync(snapshot, receiptId, Held,
                () => Task.FromResult(Owners.Single(d => d.ID == snapshot.ID).PendingStatistics.RemoveAll(r => r.ID == receiptId) > 0),
                () => { ClearFlags(); return Task.CompletedTask; },
                () =>
                {
                    if (FailManualLog) throw new InvalidOperationException("manual log unavailable");
                    ManualLogs.Add(receiptId);
                    AfterManualLog?.Invoke();
                    return Task.CompletedTask;
                }),
            writes =>
            {
                WriteCalls++;
                BeforeWrite?.Invoke();
                var count = 0;
                foreach (var write in writes)
                {
                    var model = Assert.IsType<UpdateOneModel<AliPayCardUpgradeDetail>>(write);
                    var filter = model.Filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>(),
                        BsonSerializer.SerializerRegistry);
                    Assert.Equal(5, filter["TaskID"].ToInt64());
                    var update = RenderUpdate(model.Update);
                    Assert.Equal(new[] { "$pull", "$set" }, update.Names);
                    Assert.Equal(new[] { "UpdateTime" }, update["$set"].AsBsonDocument.Names);
                    var ids = update["$pull"]["PendingStatistics"]["ID"]["$in"].AsBsonArray.Select(v => v.AsString).ToHashSet();
                    var owner = Owners.Single(d => d.ID == filter["_id"].ToInt64());
                    owner.PendingStatistics.RemoveAll(r => ids.Contains(r.ID));
                    WrittenModels++;
                    if (++count == FailAfterModels) throw new InvalidOperationException("partial bulk write");
                }
                return Task.CompletedTask;
            },
            () =>
            {
                ClearCalls++;
                if (FailClear) throw new InvalidOperationException("flag cleanup interrupted");
                ClearFlags();
                return Task.CompletedTask;
            });

        private void ClearFlags()
        {
            foreach (var owner in Owners)
                if (AliPayCardUpgradeStore.EmptyStatisticsFilter(owner.ID).Compile()(owner)) owner.StatisticsPending = false;
        }
    }

    [Theory]
    [InlineData(500)]
    [InlineData(5000)]
    public void GeneratedBatchHasStableDistinctIdsAndOneInitialReceiptPerDetail(int count)
    {
        var task = new AliPayCardUpgradeTask { ID = 5, MallID = 10001, TargetTemplateID = "target" };
        var page = Enumerable.Range(1, count).Select(i => new Mc.ClientUser.Entity.MallCardSNS
            { ID = i, MallID = task.MallID, UserID = i + 1000, RefID = $"card{i}", OpenID = $"uid{i}" }).ToList();
        var batch = AliPayCardUpgradeStore.CreateGeneratedDetails(task, page, 10001, DateTime.Now);
        Assert.Equal(count, batch.Select(d => d.ID).Distinct().Count());
        Assert.Equal(10001, batch.First().ID);
        Assert.Equal(10000 + count, batch.Last().ID);
        foreach (var d in batch)
        {
            var saved = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(d.ToBson());
            Assert.Equal(ProcessState.NotProcess, saved.ProcessState);
            Assert.False(saved.IsLocked);
            Assert.Equal(0, saved.RemoteAttemptCount);
            Assert.Equal(1, saved.ReceiptSequence);
            Assert.True(saved.StatisticsPending);
            var receipt = Assert.Single(saved.PendingStatistics);
            Assert.Equal($"{d.ID}:1", receipt.ID);
            Assert.Equal(1, receipt.Generated);
            Assert.Equal(0, receipt.Pushed);
            Assert.Equal("target", saved.TargetTemplateID);
            Assert.Equal($"card{d.MallCardSNSID}", saved.RefID);
        }
    }

    [Fact]
    public void FiveThousandSourceIdentitiesHaveABoundedSerializedSnapshot()
    {
        var task = new AliPayCardUpgradeTask
        {
            ID = 5, MallID = 10001,
            SourceBatch = Enumerable.Range(1, 5000).Select(i => new Mc.ClientUser.Entity.MallCardSNS
            {
                ID = i, MallID = 10001, UserID = i + 1000,
                RefID = i.ToString("D28"), OpenID = "2088000000000001",
                SNSType = Mc.Mall.Enum.SNSType.AliPay, Status = Mc.Mall.Enum.Status.Normal
            }).ToList()
        };
        var bytes = task.ToBson();
        Assert.InRange(bytes.Length, 1, 4 * 1024 * 1024);
        Assert.Equal(5000, BsonSerializer.Deserialize<AliPayCardUpgradeTask>(bytes).SourceBatch.Count);
    }

    [Fact]
    public void BulkClaimFilterKeepsTaskBoundaryAndAllSingleClaimGuards()
    {
        var now = DateTime.Now;
        var filter = AliPayCardUpgradeStore.AcquirePushBatchFilter(5, new long[] { 1, 2 }, now);
        var bson = RenderDetailFilter(filter);
        var clauses = bson.Contains("$and") ? bson["$and"].AsBsonArray : new BsonArray { bson };
        Assert.Contains(clauses, c => c.AsBsonDocument.TryGetValue("TaskID", out var value) && value.ToInt64() == 5);
        Assert.Contains(clauses, c => c.AsBsonDocument.TryGetValue("_id", out var value)
            && value["$in"].Equals(new BsonArray(new long[] { 1, 2 })));
        var matches = filter.Compile();
        var d = new AliPayCardUpgradeDetail { ID = 1, TaskID = 5, ReceiptSequence = 1 };
        Assert.True(matches(d));
        d.TaskID = 6; Assert.False(matches(d)); d.TaskID = 5;
        d.ID = 3; Assert.False(matches(d)); d.ID = 1;
        d.IsLocked = true; Assert.False(matches(d)); d.IsLocked = false;
        d.ProcessState = ProcessState.Success; Assert.False(matches(d)); d.ProcessState = ProcessState.NotProcess;
        d.ReceiptSequence = 0; Assert.False(matches(d)); d.ReceiptSequence = 1;
        d.NextRetryTime = now.AddSeconds(1); Assert.False(matches(d)); d.NextRetryTime = now;
        d.PushLease = "other"; d.PushLeaseExpiresAt = now.AddSeconds(1); Assert.False(matches(d));
        d.PushLeaseExpiresAt = now; Assert.True(matches(d));
        d.StatisticsPending = true; d.Outcome = "Retry"; Assert.False(matches(d));
        d.Outcome = "Failed"; Assert.False(matches(d));
    }

    [Fact]
    public void BulkConfirmationPreservesFirstDeliveryReceiptAndConsumptionEvidence()
    {
        var now = DateTime.Now;
        var d = new AliPayCardUpgradeDetail { ID = 10, ReceiptSequence = 1 };
        var first = RenderUpdate(AliPayCardUpgradeStore.EnqueueSuccessUpdate(d, now));
        Assert.Equal("10:2", first["$push"]["PendingStatistics"]["ID"].AsString);
        Assert.Equal(1, first["$inc"]["ReceiptSequence"].ToInt32());
        d.FirstDeliveredAt = now.AddMinutes(-1);
        var repeated = RenderUpdate(AliPayCardUpgradeStore.EnqueueSuccessUpdate(d, now));
        Assert.False(repeated.Contains("$push"));
        Assert.False(repeated["$set"].AsBsonDocument.Contains("FirstDeliveredAt"));
        var fail = RenderUpdate(AliPayCardUpgradeStore.EnqueueFailUpdate("rejected", now));
        Assert.False(fail.Contains("$push"));
        Assert.False(fail["$set"].AsBsonDocument.Contains("ProcessState"));
        Assert.False(fail["$set"].AsBsonDocument.Contains("Outcome"));
        Assert.False(fail["$set"].AsBsonDocument.Contains("FirstDeliveredAt"));
        Assert.Equal("rejected", fail["$set"]["LastPushError"].AsString);
    }

    [Fact]
    public void RemoteAttemptEvidenceStaysUnknownForHistoricalDocuments()
    {
        var historical = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(new BsonDocument("_id", 7L));
        Assert.Null(historical.RemoteAttemptCount);
        var detail = new AliPayCardUpgradeDetail { RemoteAttemptCount = 0 };
        Assert.Equal(0L, BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(detail.ToBson()).RemoteAttemptCount);
        var remote = RenderUpdate(AliPayCardUpgradeStore.AttemptUpdate(detail, DateTime.Now, true));
        Assert.Equal(1L, remote["$inc"]["RemoteAttemptCount"].ToInt64());
        Assert.Equal(1L, remote["$inc"]["AttemptCount"].ToInt64());
        Assert.False(RenderUpdate(AliPayCardUpgradeStore.AttemptUpdate(detail, DateTime.Now, false))["$inc"]
            .AsBsonDocument.Contains("RemoteAttemptCount"));
        Assert.False(RenderUpdate(AliPayCardUpgradeStore.AttemptUpdate(historical, DateTime.Now, true))["$inc"]
            .AsBsonDocument.Contains("RemoteAttemptCount"));
    }

    [Fact]
    public void NewDetailUsesNotProcessAndLegacyStatesAreMappedExplicitly()
    {
        Assert.Equal(ProcessState.NotProcess, new AliPayCardUpgradeDetail().ProcessState);
        Assert.Equal(1, new AliPayCardUpgradeTask().TaskModelVersion);
        Assert.Equal(Tuple.Create(ProcessState.NotProcess, false), AliPayCardUpgradeDetail.ConvertLegacyState(0));
        Assert.Equal(Tuple.Create(ProcessState.NotProcess, true), AliPayCardUpgradeDetail.ConvertLegacyState(1));
        Assert.Equal(Tuple.Create(ProcessState.Success, true), AliPayCardUpgradeDetail.ConvertLegacyState(2));
        Assert.Equal(Tuple.Create(ProcessState.Fail, true), AliPayCardUpgradeDetail.ConvertLegacyState(3));
        Assert.Throws<ArgumentOutOfRangeException>(() => AliPayCardUpgradeDetail.ConvertLegacyState(4));
    }

    [Fact]
    public void SourcePageFilterIncludesMallPlatformNormalAndBothBounds()
    {
        var filter = AliPayCardUpgradeSourceRepo.PageFilter(7, 10, 99);
        var serializer = BsonSerializer.SerializerRegistry.GetSerializer<Mc.ClientUser.Entity.MallCardSNS>();
        var rendered = filter.Render(serializer, BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("MallID", rendered);
        Assert.Contains("SNSType", rendered);
        Assert.Contains("Status", rendered);
        Assert.Contains("$gt", rendered);
        Assert.Contains("$lte", rendered);
        Assert.Contains("99", rendered);
    }

    [Fact]
    public void ReceiptIdsRemainStableAcrossStatisticsBatchReplay()
    {
        var receipt = new AliPayCardUpgradeStatistics { ID = "123:2", Sequence = 2, Pushed = 1 };
        var batch = new AliPayCardUpgradeStatisticsBatch { ID = "batch", Receipts = new() { receipt } };
        Assert.Equal("123:2", batch.Receipts.Single().ID);
        Assert.False(batch.Applied);
    }

    [Fact]
    public void FirstDeliveryCanCreateOnlyOneReceiptAcrossCallbackAndPushConfirmation()
    {
        var detail = new AliPayCardUpgradeDetail { ID = 123, ReceiptSequence = 1 };
        var first = detail.FirstDeliveryReceipt();
        Assert.Equal("123:2", first.ID);
        Assert.Equal(1, first.Pushed);
        detail.FirstDeliveredAt = DateTime.UtcNow;
        detail.ReceiptSequence = first.Sequence;
        Assert.Null(detail.FirstDeliveryReceipt());
    }

    private static BsonDocument RenderDetailFilter(System.Linq.Expressions.Expression<Func<AliPayCardUpgradeDetail, bool>> filter) =>
        new ExpressionFilterDefinition<AliPayCardUpgradeDetail>(filter).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry);

    [Theory]
    [InlineData(true, "PushLease")]
    [InlineData(false, "ProcessLease")]
    public void DetailLeaseReadFilterTranslatesToMongoWithOnlyTheSelectedLease(bool push, string leaseField)
    {
        const string token = "511a4512929048f98e55ba721cab2b61";
        var filter = AliPayCardUpgradeStore.DetailLeaseFilter(12, token, push);
        var rendered = RenderDetailFilter(filter);
        Assert.Equal(new BsonDocument { { "_id", 12L }, { leaseField, token } }, rendered);

        var matches = filter.Compile();
        var detail = new AliPayCardUpgradeDetail { ID = 12, PushLease = "other", ProcessLease = "other" };
        Assert.False(matches(detail));
        if (push) detail.PushLease = token;
        else detail.ProcessLease = token;
        Assert.True(matches(detail));
        detail.ID = 13;
        Assert.False(matches(detail));
        detail.ID = 12;
        detail.PushLease = push ? null : token;
        detail.ProcessLease = push ? token : null;
        Assert.False(matches(detail));
    }

    private static BsonDocument RenderUpdate(UpdateDefinition<AliPayCardUpgradeDetail> update) =>
        update.Render(BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry).AsBsonDocument;

    private static BsonDocument RenderTaskUpdate(UpdateDefinition<AliPayCardUpgradeTask> update) =>
        update.Render(BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(), BsonSerializer.SerializerRegistry).AsBsonDocument;

    [Fact]
    public void TaskClaimExcludesOldModelAndRequiresExpiredPreviousLease()
    {
        var filter = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.AcquireTaskFilter(123, DateTime.UtcNow)).Render(
                BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(), BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("TaskModelVersion", filter);
        Assert.Contains("DispatchLease", filter);
        Assert.Contains("LeaseExpiresAt", filter);
        Assert.Contains("$lte", filter);
        Assert.Contains("21", filter);
        Assert.Contains("22", filter);
    }

    [Fact]
    public void DispatchAndMaintenancePagesSkipTasksWithUnexpiredParentLease()
    {
        var now = DateTime.Now;
        var dispatch = AliPayCardUpgradeStore.DispatchCandidateFilter(now).Compile();
        var maintenance = AliPayCardUpgradeStore.MaintenanceCandidateFilter(now).Compile();
        var task = new AliPayCardUpgradeTask
        {
            TaskModelVersion = 2, IsActive = true, Status = 20,
            NextDispatchTime = now.AddMinutes(-1), NextMaintenanceTime = now.AddMinutes(-1),
            DispatchLease = "busy", LeaseExpiresAt = now.AddMinutes(5)
        };
        Assert.False(dispatch(task));
        Assert.False(maintenance(task));

        task.LeaseExpiresAt = now;
        Assert.True(dispatch(task));
        Assert.True(maintenance(task));
        task.DispatchLease = null;
        task.LeaseExpiresAt = now.AddMinutes(5);
        Assert.True(dispatch(task));
        Assert.True(maintenance(task));

        task.Status = 21;
        Assert.False(dispatch(task));
        Assert.True(maintenance(task));
        task.TaskModelVersion = 1;
        Assert.False(maintenance(task));

        var serializer = BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>();
        var dispatchBson = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.DispatchCandidateFilter(now)).Render(serializer, BsonSerializer.SerializerRegistry).ToString();
        var maintenanceBson = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.MaintenanceCandidateFilter(now)).Render(serializer, BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("LeaseExpiresAt", dispatchBson);
        Assert.Contains("$lte", dispatchBson);
        Assert.Contains("LeaseExpiresAt", maintenanceBson);
        Assert.Contains("$lte", maintenanceBson);
    }

    [Fact]
    public void LatePushConfirmationCannotOverwriteClaimedProcessingOrExpiredToken()
    {
        var filter = RenderDetailFilter(AliPayCardUpgradeStore.EnqueueResultFilter(
            new AliPayCardUpgradeDetail { ID = 12, ReceiptSequence = 2 }, "push-1", DateTime.UtcNow)).ToString();
        Assert.Contains("PushLeaseExpiresAt", filter);
        Assert.Contains("$gt", filter);
        Assert.Contains("ProcessState", filter);
        Assert.Contains("ReceiptSequence", filter);
        Assert.Contains("FirstDeliveredAt", filter);
        Assert.Contains("push-1", filter);
    }

    [Fact]
    public void RetryReceiptBlocksReacquisitionUntilStatisticsAreAcknowledged()
    {
        var filter = RenderDetailFilter(AliPayCardUpgradeStore.AcquirePushBatchFilter(5, new long[] { 12 }, DateTime.UtcNow)).ToString();
        Assert.Contains("StatisticsPending", filter);
        Assert.Contains("Outcome", filter);
        Assert.Contains("NextRetryTime", filter);
        Assert.Contains("PushLeaseExpiresAt", filter);
        Assert.Contains("$gt", filter);
        Assert.Contains("ReceiptSequence", filter);
    }

    [Fact]
    public void CrashBetweenInsertAndGeneratedReceiptBlocksPushUntilRecovery()
    {
        var acquire = RenderDetailFilter(AliPayCardUpgradeStore.AcquirePushBatchFilter(5, new long[] { 123 }, DateTime.UtcNow)).ToString();
        var repairFilter = RenderDetailFilter(AliPayCardUpgradeStore.GenerationRepairFilter(123)).ToString();
        var repair = RenderUpdate(AliPayCardUpgradeStore.GenerationRepairUpdate(123));
        Assert.Contains("ReceiptSequence", acquire);
        Assert.Contains("$gt", acquire);
        Assert.Contains("ReceiptSequence", repairFilter);
        Assert.Contains("$push", repair.ToString());
        Assert.Equal("123:1", repair["$push"]["PendingStatistics"]["ID"].AsString);
        Assert.Equal(1, repair["$push"]["PendingStatistics"]["Generated"].ToInt64());
    }

    [Theory]
    [InlineData(0, false, 0, 0)]
    [InlineData(1, true, 1, 0)]
    [InlineData(4, true, 0, 1)]
    public void ExpiredProcessCountsOnlyStartedAttemptsAndStopsAfterFourth(long attempts,
        bool started, long retries, long failures)
    {
        var detail = new AliPayCardUpgradeDetail
        {
            ID = 12, AttemptCount = attempts, MaxRetry = 3, ReceiptSequence = 2,
            StartTime = started ? DateTime.UtcNow.AddMinutes(-20) : null
        };
        var (update, receipt) = AliPayCardUpgradeStore.ExpiredProcessChange(detail, DateTime.UtcNow);
        var rendered = RenderUpdate(update).ToString();
        Assert.Contains("ProcessState", rendered);
        if (!started) Assert.Null(receipt);
        else
        {
            Assert.Equal(retries, receipt.Retry);
            Assert.Equal(failures, receipt.Fail);
            Assert.Equal(1, receipt.FailureAttempt);
            Assert.Contains("PendingStatistics", rendered);
        }
    }

    [Fact]
    public void StatisticsApplyIsGuardedByUnappliedBatchAndUpdatesCountersTogether()
    {
        var batch = new AliPayCardUpgradeStatisticsBatch
        {
            ID = "batch-1",
            Receipts = new()
            {
                new() { ID = "11:1", Sequence = 1, Generated = 1, Pushed = 1 },
                new() { ID = "11:2", Sequence = 2, Fail = 1, FailureAttempt = 2 },
                new() { ID = "11:3", Sequence = 3, Fail = -1 },
                new() { ID = "12:1", Sequence = 1, Skipped = 1 }
            }
        };
        var guard = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.ApplyBatchFilter(5, "owner", "batch-1", DateTime.UtcNow)).Render(
                BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(), BsonSerializer.SerializerRegistry).ToString();
        var update = RenderTaskUpdate(AliPayCardUpgradeStore.ApplyBatchUpdate(batch, DateTime.UtcNow));
        Assert.Contains("StatisticsBatch.Applied", guard);
        Assert.Contains("batch-1", guard);
        Assert.Contains("DispatchLease", guard);
        Assert.Equal(0, update["$inc"]["FailCount"].ToInt64());
        Assert.Equal(1, update["$inc"]["ProcessedCount"].ToInt64());
        Assert.Equal(2, update["$inc"]["FailureAttemptCount"].ToInt64());
        Assert.True(update["$set"]["StatisticsBatch.Applied"].ToBoolean());
    }

    [Fact]
    public void AcknowledgmentPullsOnlyTheSpecifiedReceiptAndClearsFlagOnlyWhenArrayEmpty()
    {
        var guard = RenderDetailFilter(AliPayCardUpgradeStore.AcknowledgeFilter(11, "11:2")).ToString();
        var update = RenderUpdate(AliPayCardUpgradeStore.AcknowledgeUpdate("11:2", DateTime.UtcNow)).ToString();
        var clearGuard = RenderDetailFilter(AliPayCardUpgradeStore.EmptyStatisticsFilter(11)).ToString();
        Assert.Contains("11:2", guard);
        Assert.Contains("$pull", update);
        Assert.Contains("11:2", update);
        Assert.Contains("PendingStatistics", clearGuard);
        Assert.Contains("$size", clearGuard);
        Assert.Contains("StatisticsPending", clearGuard);
    }

    [Fact]
    public void SourceBoundaryMustBePersistedBeforeInitializationAndRemainsStable()
    {
        var capture = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.CaptureBoundaryFilter(5, "owner", DateTime.UtcNow)).Render(
                BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(), BsonSerializer.SerializerRegistry).ToString();
        var initialize = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.InitializeFilter(5, "owner", 77, DateTime.UtcNow)).Render(
                BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(), BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("SourceBoundaryCaptured", capture);
        Assert.Contains("DispatchLease", capture);
        Assert.Contains("SourceBoundaryCaptured", initialize);
        Assert.Contains("SourceUpperID", initialize);
        Assert.Contains("77", initialize);
    }

    [Fact]
    public void SourceReservationRequiresActiveOwnerAndEmptyBatchAtTheSameCursor()
    {
        var filter = new ExpressionFilterDefinition<AliPayCardUpgradeTask>(
            AliPayCardUpgradeStore.ReserveSourceFilter(5, "lease-1", 40, DateTime.UtcNow)).Render(
                BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeTask>(),
                BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("DispatchLease", filter);
        Assert.Contains("lease-1", filter);
        Assert.Contains("LeaseExpiresAt", filter);
        Assert.Contains("ScanCursor", filter);
        Assert.Contains("SourceBatch", filter);
        Assert.Contains("ScanCompleted", filter);
    }

    [Fact]
    public async Task AcknowledgmentReplayClearsOrphanFlagWithoutPullingOrChargingAnotherReceipt()
    {
        var owner = new AliPayCardUpgradeDetail
        {
            ID = 11, StatisticsPending = true,
            PendingStatistics = new() { new() { ID = "11:2" } }
        };
        var pulled = 0;
        var leaseChecks = 0;
        var crash = true;
        async Task<bool> Acknowledge() => await AliPayCardUpgradeStore.AcknowledgeReceiptAsync(
            owner, "11:2",
            () => { leaseChecks++; return Task.FromResult(true); },
            () =>
            {
                pulled++;
                owner.PendingStatistics.RemoveAll(r => r.ID == "11:2");
                return Task.FromResult(true);
            },
            () =>
            {
                if (crash) throw new InvalidOperationException("crash after pull");
                if (AliPayCardUpgradeStore.EmptyStatisticsFilter(owner.ID).Compile()(owner))
                    owner.StatisticsPending = false;
                return Task.CompletedTask;
            });

        await Assert.ThrowsAsync<InvalidOperationException>(Acknowledge);
        Assert.Empty(owner.PendingStatistics);
        Assert.True(owner.StatisticsPending);
        crash = false;
        Assert.False(await Acknowledge());
        Assert.False(owner.StatisticsPending);
        Assert.Equal(1, pulled);
        Assert.Equal(2, leaseChecks);
    }

    [Fact]
    public async Task AcknowledgmentReplayPreservesNewReceiptAndRequiresLeaseForFlagCleanup()
    {
        var owner = new AliPayCardUpgradeDetail
        {
            ID = 11, StatisticsPending = true,
            PendingStatistics = new() { new() { ID = "11:3" } }
        };
        var leaseHeld = false;
        Task<bool> Replay() => AliPayCardUpgradeStore.AcknowledgeReceiptAsync(owner, "11:2",
            () => Task.FromResult(leaseHeld),
            () => throw new Exception("already pulled receipt cannot be pulled twice"),
            () =>
            {
                if (AliPayCardUpgradeStore.EmptyStatisticsFilter(owner.ID).Compile()(owner))
                    owner.StatisticsPending = false;
                return Task.CompletedTask;
            });
        await Assert.ThrowsAsync<InvalidOperationException>(Replay);
        leaseHeld = true;
        Assert.False(await Replay());
        Assert.True(owner.StatisticsPending);
        Assert.Single(owner.PendingStatistics);
    }

    [Fact]
    public void PushCursorCannotAdvanceBeyondConfirmedScanCursor()
    {
        var page = AliPayCardUpgradeStore.PushCursorPageFilter(7, 40, 50).Compile();
        Assert.False(page(new AliPayCardUpgradeDetail { TaskID = 7, MallCardSNSID = 40 }));
        Assert.True(page(new AliPayCardUpgradeDetail { TaskID = 7, MallCardSNSID = 50 }));
        Assert.False(page(new AliPayCardUpgradeDetail { TaskID = 7, MallCardSNSID = 51, FirstDeliveredAt = DateTime.UtcNow }));
        Assert.False(page(new AliPayCardUpgradeDetail { TaskID = 8, MallCardSNSID = 42 }));
        var bson = RenderDetailFilter(AliPayCardUpgradeStore.PushCursorPageFilter(7, 40, 50)).ToString();
        Assert.Contains("MallCardSNSID", bson);
        Assert.Contains("$lte", bson);
        Assert.Contains("$gt", bson);

        var parent = AliPayCardUpgradeStore.AdvancePushCursorFilter(7, "lease", 40, 50, DateTime.UtcNow).Compile();
        Assert.False(parent(new AliPayCardUpgradeTask { ID = 7, TaskModelVersion = 2, DispatchLease = "lease", PushCursor = 40, ScanCursor = 49, LeaseExpiresAt = DateTime.UtcNow.AddMinutes(1) }));
        Assert.True(parent(new AliPayCardUpgradeTask { ID = 7, TaskModelVersion = 2, DispatchLease = "lease", PushCursor = 40, ScanCursor = 50, LeaseExpiresAt = DateTime.UtcNow.AddMinutes(1) }));
    }

    [Fact]
    public void MongoRoundTripKeepsAllTaskAndDetailDatesInLocalTime()
    {
        var future = DateTime.Now.AddMinutes(15);
        var task = new AliPayCardUpgradeTask
        {
            LeaseExpiresAt = future, NextDispatchTime = future, NextMaintenanceTime = future,
            GenerateLeaseTime = future, StartTime = future, EndTime = future,
            CreateTime = future, UpdateTime = future
        };
        var detail = new AliPayCardUpgradeDetail
        {
            FirstDeliveredAt = future, DeliveryWaitExpiresAt = future,
            PushLeaseExpiresAt = future, ProcessLeaseExpiresAt = future, NextRetryTime = future,
            StartTime = future, EndTime = future, CreateTime = future, UpdateTime = future
        };
        var taskCopy = BsonSerializer.Deserialize<AliPayCardUpgradeTask>(task.ToBson());
        var detailCopy = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(detail.ToBson());
        foreach (var value in new[]
        {
            taskCopy.LeaseExpiresAt, taskCopy.NextDispatchTime, taskCopy.NextMaintenanceTime,
            taskCopy.GenerateLeaseTime, taskCopy.StartTime, taskCopy.EndTime, taskCopy.CreateTime, taskCopy.UpdateTime,
            detailCopy.FirstDeliveredAt, detailCopy.DeliveryWaitExpiresAt, detailCopy.PushLeaseExpiresAt,
            detailCopy.ProcessLeaseExpiresAt, detailCopy.NextRetryTime, detailCopy.StartTime, detailCopy.EndTime,
            detailCopy.CreateTime, detailCopy.UpdateTime
        })
        {
            Assert.Equal(DateTimeKind.Local, value!.Value.Kind);
            Assert.True(value > DateTime.Now);
            Assert.InRange(Math.Abs((value.Value - future).TotalMilliseconds), 0, 1);
        }
    }

    [Fact]
    public void RetryReservationAndTerminalStateRequireAnEmptyDurableBatch()
    {
        var now = DateTime.Now;
        var reserve = AliPayCardUpgradeStore.ReserveRetryBatchFilter(7, "holder", now).Compile();
        var finish = AliPayCardUpgradeStore.TerminalStatusFilter(7, "holder", 20, 2, now).Compile();
        var task = new AliPayCardUpgradeTask
        {
            ID = 7, TaskModelVersion = 2, IsActive = true, Status = 20, CurrentStep = 2,
            DispatchLease = "holder", LeaseExpiresAt = now.AddMinutes(10)
        };
        Assert.True(reserve(task));
        Assert.True(finish(task));
        task.RetryBatchID = "retry-1";
        task.RetryBatch = new() { 11 };
        Assert.False(reserve(task));
        Assert.False(finish(task));
        task.DispatchLease = "stale";
        Assert.False(AliPayCardUpgradeStore.RetryBatchHolderFilter(7, "holder", "retry-1", 11, now).Compile()(task));
        task.DispatchLease = "holder";
        Assert.True(AliPayCardUpgradeStore.RetryBatchHolderFilter(7, "holder", "retry-1", 11, now).Compile()(task));
        Assert.False(AliPayCardUpgradeStore.RetryBatchHolderFilter(7, "holder", "retry-1", 12, now).Compile()(task));
        task.LeaseExpiresAt = now;
        Assert.False(AliPayCardUpgradeStore.RetryBatchHolderFilter(7, "holder", "retry-1", 11, now).Compile()(task));
    }

    [Fact]
    public void ReservedRetryWritesExactNegativeReceiptAndCannotDuplicateIt()
    {
        var now = DateTime.Now;
        var detail = new AliPayCardUpgradeDetail { ID = 11, TaskID = 7, ProcessState = ProcessState.Fail,
            ReceiptSequence = 3, PendingStatistics = new(), StatisticsPending = false };
        var filter = AliPayCardUpgradeStore.ReservedRetryDetailFilter(7, detail).Compile();
        Assert.True(filter(detail));
        var receipt = AliPayCardUpgradeStore.RetryReceipt(detail);
        Assert.Equal("11:4", receipt.ID);
        Assert.Equal(-1, receipt.Fail);
        var update = RenderUpdate(AliPayCardUpgradeStore.ReservedRetryDetailUpdate(detail, now, "retry-1"));
        Assert.Equal("11:4", update["$push"]["PendingStatistics"]["ID"].AsString);
        Assert.Equal("retry-1", update["$set"]["LastRetryBatchID"].AsString);
        detail.ProcessState = ProcessState.NotProcess;
        Assert.False(filter(detail));
    }

    [Fact]
    public void ConfigFenceRejectsOlderParentLeaseEvenWhenStatusMatches()
    {
        var filter = AliPayCardUpgradeStore.ConfigFenceFilter(7, 9);
        var rendered = filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<AliPayCRMConfig>(),
            BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("UpgradeTaskID", rendered);
        Assert.Contains("UpgradeLeaseVersion", rendered);
        Assert.Contains("$exists", rendered);
        Assert.Contains("$lte", rendered);
    }

    [Fact]
    public void CompensationCanLeaseItsOwnCompletedRoundButNeverPausedCanceledOrBusyRound()
    {
        var now = DateTime.Now;
        var filter = AliPayCardUpgradeStore.AcquireCompensationRoundFilter(7, now).Compile();
        var task = new AliPayCardUpgradeTask
        {
            ID = 7, TaskModelVersion = 2, Status = 30, IsActive = false,
            DispatchLease = null
        };
        Assert.True(filter(task));
        task.DispatchLease = "held";
        task.LeaseExpiresAt = now.AddMinutes(1);
        Assert.False(filter(task));
        task.LeaseExpiresAt = now;
        Assert.True(filter(task));
        task.Status = 21;
        Assert.False(filter(task));
        task.Status = 90;
        Assert.False(filter(task));
        task.Status = 20;
        task.IsActive = true;
        Assert.True(filter(task));
        task.IsActive = false;
        Assert.False(filter(task));
    }

    [Fact]
    public async Task RecoveryStopsBeforeDetailCasWhenCallbackOrParentOwnershipIsLost()
    {
        var calls = 0;
        var ownerChecks = 0;
        var active = true;
        Task<bool> Continue() => Task.FromResult(++calls < 3);
        Task<bool> Owned() => Task.FromResult(++ownerChecks == 1 && active);

        Assert.True(await AliPayCardUpgradeStore.RecoverCanContinueAsync(Continue, Owned));
        active = false;
        Assert.False(await AliPayCardUpgradeStore.RecoverCanContinueAsync(Continue, Owned));
        Assert.False(await AliPayCardUpgradeStore.RecoverCanContinueAsync(Continue, Owned));
        Assert.Equal(3, calls);
        Assert.Equal(2, ownerChecks);
    }

    [Fact]
    public void RetryBatchCannotClearBeforeAppliedStatisticsBatchIsAcknowledged()
    {
        var now = DateTime.Now;
        var filter = AliPayCardUpgradeStore.ClearRetryBatchFilter(7, "holder", "retry-1", 1, 22, now).Compile();
        var task = new AliPayCardUpgradeTask
        {
            ID = 7, TaskModelVersion = 2, Status = 22, DispatchLease = "holder", LeaseExpiresAt = now.AddMinutes(1),
            RetryBatchID = "retry-1", RetryBatch = new() { 11 },
            StatisticsBatch = new AliPayCardUpgradeStatisticsBatch { ID = "stats-1", Applied = true }
        };
        Assert.False(filter(task));
        task.StatisticsBatch = null;
        Assert.True(filter(task));
        task.RetryBatchID = "another-batch";
        Assert.False(filter(task));
    }

    [Fact]
    public void ClearingRetryBatchResumesFailedTaskInTheSameParentCasButKeepsPausedTaskPaused()
    {
        var now = DateTime.Now;
        var failed = new AliPayCardUpgradeTask
        {
            ID = 7, TaskModelVersion = 2, Status = 22, DispatchLease = "holder",
            LeaseExpiresAt = now.AddMinutes(1), RetryBatchID = "retry-1", RetryBatch = new() { 11 }
        };
        var guard = AliPayCardUpgradeStore.ClearRetryBatchFilter(7, "holder", "retry-1", 1, failed.Status, now).Compile();
        Assert.True(guard(failed));
        failed.Status = 21;
        Assert.False(guard(failed));

        var resumed = RenderTaskUpdate(AliPayCardUpgradeStore.ClearRetryBatchUpdate(22, now));
        Assert.Equal(20, resumed["$set"]["Status"].ToInt32());
        var expectedMilliseconds = (now.ToUniversalTime().Ticks - DateTime.UnixEpoch.Ticks) / TimeSpan.TicksPerMillisecond;
        Assert.Equal(expectedMilliseconds, resumed["$set"]["NextDispatchTime"].AsBsonDateTime.MillisecondsSinceEpoch);
        Assert.True(resumed["$set"]["RetryBatchID"].IsBsonNull);
        Assert.Empty(resumed["$set"]["RetryBatch"].AsBsonArray);

        var paused = RenderTaskUpdate(AliPayCardUpgradeStore.ClearRetryBatchUpdate(21, now));
        Assert.False(paused["$set"].AsBsonDocument.Contains("Status"));
        Assert.False(paused["$set"].AsBsonDocument.Contains("NextDispatchTime"));
        Assert.True(paused["$set"]["RetryBatchID"].IsBsonNull);
        Assert.Empty(paused["$set"]["RetryBatch"].AsBsonArray);
    }
}
