using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Shouldly;
using Mc.ClientUser.Repository.AliPay;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeManualSkipBusinessTests
{
    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    public async Task SuccessfulSkipKeepsParentStatusAndSavesServerIdentityAndOriginalError(int status)
    {
        var store = new StoreStub(status);
        var error = await new AliPayCardUpgradeManualSkipBusiness(store).SkipAsync(7, 11, "  accepted  ", 9, "operator");
        error.ShouldBeNull();
        store.Task.Status.ShouldBe(status);
        store.Config.CardVersion.ShouldBe(30);
        store.Operation.Reason.ShouldBe("accepted");
        store.Operation.OperatorID.ShouldBe(9);
        store.Operation.Error.ShouldBe("original failure");
        store.Saves.ShouldBe(1);
        store.Releases.ShouldBe(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public async Task StaleConfigurationBusyBatchesForeignDetailsAndConcurrentRetryAreRejected(int problem)
    {
        var store = new StoreStub(22);
        if (problem == 0) store.Config.UpgradeTaskID = 8;
        if (problem == 1) store.Task.RetryBatchID = "reserved";
        if (problem == 2) store.Detail.TaskID = 8;
        if (problem == 3) store.Detail.ProcessState = ProcessState.NotProcess;
        if (problem == 4) store.Detail.StatisticsPending = true;
        if (problem == 5) store.CanSave = false;
        (await new AliPayCardUpgradeManualSkipBusiness(store).SkipAsync(7, 11, "accepted", 9, "operator")).ShouldNotBeNull();
        if (problem != 5) store.Saves.ShouldBe(0);
        store.Releases.ShouldBe(problem == 0 ? 0 : 1);
    }

    [Fact]
    public async Task RepeatedSkipCannotAppendAnotherOperationOrReceipt()
    {
        var store = new StoreStub(22);
        var business = new AliPayCardUpgradeManualSkipBusiness(store);
        (await business.SkipAsync(7, 11, "first", 9, "operator")).ShouldBeNull();
        (await business.SkipAsync(7, 11, "second", 10, "another")).ShouldContain("已人工跳过");
        store.Saves.ShouldBe(1);
        store.Allocations.ShouldBe(1);
        store.Detail.ManualOperations.Count.ShouldBe(1);
        store.Detail.ManualOperations[0].Reason.ShouldBe("first");
        store.Releases.ShouldBe(2);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyReasonIsRejectedBeforeStorage(string reason)
    {
        var store = new StoreStub(22);
        (await new AliPayCardUpgradeManualSkipBusiness(store).SkipAsync(7, 11, reason, 9, "operator")).ShouldContain("原因");
        store.Reads.ShouldBe(0);
        store.Releases.ShouldBe(0);
    }

    [Fact]
    public async Task LongReasonAndMissingServerOperatorAreRejectedBeforeStorage()
    {
        var store = new StoreStub(22);
        var business = new AliPayCardUpgradeManualSkipBusiness(store);
        (await business.SkipAsync(7, 11, new string('x', 501), 9, "operator")).ShouldContain("500");
        (await business.SkipAsync(7, 11, "accepted", 0, "operator")).ShouldContain("操作人");
        store.Reads.ShouldBe(0);
        (await business.SkipAsync(7, 11, new string('x', 500), 9, "operator")).ShouldBeNull();
    }

    [Fact]
    public async Task LeaseIsReleasedWhenPersistenceThrowsAndHistoryIsNotPretendedSaved()
    {
        var store = new StoreStub(22) { ThrowOnSave = true };
        await Should.ThrowAsync<IOException>(() => new AliPayCardUpgradeManualSkipBusiness(store).SkipAsync(7, 11, "accepted", 9, "operator"));
        store.Releases.ShouldBe(1);
        store.Detail.ManualOperations.ShouldBeEmpty();
    }

    private sealed class StoreStub : IAliPayCardUpgradeManualSkipStore
    {
        public AliPayCardUpgradeTask Task;
        public AliPayCRMConfig Config;
        public AliPayCardUpgradeDetail Detail = new() { ID = 11, TaskID = 7, MallID = 10008,
            ProcessState = ProcessState.Fail, Outcome = "Failed", ReceiptSequence = 2, LastError = "original failure" };
        public AliPayCardUpgradeManualOperation Operation;
        public int Reads, Saves, Releases, Allocations;
        public bool CanSave = true, ThrowOnSave;
        public StoreStub(int status)
        {
            Task = new() { ID = 7, MallID = 10008, TaskModelVersion = 2, IsActive = true, Status = status, CurrentStep = 4 };
            Config = new() { MallID = 10008, UpgradeTaskID = 7, CardVersion = 30, UpgradeStatus = status };
        }
        public Task<AliPayCardUpgradeTask> GetTaskAsync(long id) { Reads++; return System.Threading.Tasks.Task.FromResult(Task); }
        public Task<AliPayCRMConfig> GetManualSkipConfigAsync(long mallId) => System.Threading.Tasks.Task.FromResult(Config);
        public Task<AliPayCardUpgradeDetail> GetDetailAsync(long id) => System.Threading.Tasks.Task.FromResult(Detail);
        public Task<AliPayCardUpgradeTask> AcquireTaskAsync(long id, string token, DateTime now, DateTime expiresAt)
        {
            Task.DispatchLease = token; Task.LeaseExpiresAt = expiresAt; Task.LeaseVersion++;
            return System.Threading.Tasks.Task.FromResult(Task);
        }
        public Task ReleaseTaskAsync(long id, string token, DateTime now) { Releases++; return System.Threading.Tasks.Task.CompletedTask; }
        public Task<long> AllocateManualLogIdAsync() { Allocations++; return System.Threading.Tasks.Task.FromResult(101L); }
        public Task<bool> SkipFailedDetailAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail,
            AliPayCardUpgradeManualOperation operation, string token, DateTime now)
        {
            Saves++;
            if (ThrowOnSave) throw new IOException("database error");
            if (CanSave)
            {
                Operation = operation; Detail.ManualOperations.Add(operation);
                Detail.ProcessState = ProcessState.Success; Detail.Outcome = "Skipped";
            }
            return System.Threading.Tasks.Task.FromResult(CanSave);
        }
    }

    [Fact]
    public void ManuallySkippedDetailsAreDistinguishedFromAutomaticSkips()
    {
        var detail = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(new BsonDocument
        {
            { "_id", 7L }, { "ProcessState", (int)ProcessState.Success }, { "Outcome", "Skipped" },
            { "ManualOperations", new BsonArray { new BsonDocument
                {
                    { "ID", "operation-1" }, { "LogID", 42L }, { "ReceiptID", "7:2" },
                    { "OperatorID", 9L }, { "BeforeState", (int)ProcessState.Fail },
                    { "BeforeOutcome", "Failed" }, { "AfterState", (int)ProcessState.Success },
                    { "AfterOutcome", "Skipped" }
                } } }
        });
        AliPayCardUpgradeDetailQuery.StatusName(detail, true).ShouldBe("人工跳过");
        AliPayCardUpgradeDetailQuery.StatusName(new() { ProcessState = ProcessState.Success, Outcome = "Skipped" }, true)
            .ShouldBe("跳过");
        AliPayCardUpgradeDetailQuery.StatusKey(detail, true).ShouldBe("skipped");
    }
}
