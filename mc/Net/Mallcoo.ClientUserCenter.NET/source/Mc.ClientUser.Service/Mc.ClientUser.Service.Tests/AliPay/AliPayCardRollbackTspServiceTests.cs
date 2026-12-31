using System.Reflection;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService;
using Mc.ClientUser.ThirdPartAgentOnline;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardRollbackTspServiceTests
{
    [Theory]
    [InlineData(1, null, null, 2)]
    [InlineData(1, "回滚成功", null, 2)]
    [InlineData(-1, null, "支付宝回滚改卡失败", 1)]
    [InlineData(-1, "", "支付宝回滚改卡失败", 1)]
    [InlineData(-1, "OP拒绝模板变更", "OP拒绝模板变更", 1)]
    [InlineData(2, null, "回滚已延后", 1)]
    [InlineData(2, "卡关系忙", "卡关系忙", 1)]
    public async Task RollbackResultDoesNotTreatAnEmptySuccessMessageAsNoResponse(
        int code, string message, string expectedError, int expectedState)
    {
        var f = new Fixture(1);
        f.Details[0].RollbackLastError = "旧失败记录";
        f.Executor.Result = new ResponseModel { Code = code, Message = message };
        await f.Service.RollbackAsync();
        Assert.Equal(expectedState, f.Details[0].RollbackState);
        Assert.Equal(expectedError, f.Details[0].RollbackLastError);
    }

    [Fact]
    public async Task MissingRollbackResponseRetainsNoResponseErrorAndSchedulesRetry()
    {
        var f = new Fixture(1);
        f.Executor.Result = null;
        await f.Service.RollbackAsync();
        Assert.Equal(1, f.Details[0].RollbackState);
        Assert.Equal("回滚无响应", f.Details[0].RollbackLastError);
        Assert.Equal(1, f.Details[0].RollbackAttemptCount);
    }

    [Fact]
    public async Task SkippedRollbackPreservesItsReason()
    {
        var f = new Fixture(1);
        f.Executor.Result = new AliPayCardUpdateResult { IsSkipped = true, Message = "原支付宝卡关系已失效" };
        await f.Service.RollbackAsync();
        Assert.Equal(3, f.Details[0].RollbackState);
        Assert.Equal("原支付宝卡关系已失效", f.Details[0].RollbackLastError);
    }

    [Fact]
    public async Task ResultsRemainIndependentOfForwardStatisticsAndFinishAfterConfigConfirmation()
    {
        var f = new Fixture(2);
        f.Task.SuccessCount = 101;
        f.Task.FailCount = 3;
        Assert.Equal(1, (await f.Service.RollbackAsync()).Code);
        Assert.Equal(2, f.Executor.Calls);
        Assert.Equal(42, f.Finished);
        Assert.Equal(101, f.Task.SuccessCount);
        Assert.Equal(3, f.Task.FailCount);
        Assert.Equal(2, f.Statistics!.Success);
        Assert.Equal(new[] { "config:40", "config:42", "finish:42" }, f.Events);
    }

    [Fact]
    public async Task ConfigurationAlready31BlocksAllRemoteWork()
    {
        var f = new Fixture(1) { ConfigAvailable = false };
        await f.Service.RollbackAsync();
        Assert.Equal(0, f.Executor.Calls);
        Assert.Equal(0, f.Finished);
        Assert.True(f.Released);
    }

    [Theory]
    [InlineData(-1, 0, 1)]
    [InlineData(-1, 2, 4)]
    [InlineData(2, 2, 1)]
    public async Task FailureRetryAndBusyUseSeparateAttemptRules(int code, int attempts, int state)
    {
        var f = new Fixture(1);
        f.Details[0].RollbackAttemptCount = attempts;
        f.Executor.Result = new ResponseModel { Code = code, Message = "failed" };
        await f.Service.RollbackAsync();
        Assert.Equal(state, f.Details[0].RollbackState);
        Assert.Equal(code == 2 ? attempts : attempts + 1, f.Details[0].RollbackAttemptCount);
        Assert.Equal(state == 4 ? 41 : 0, f.Finished);
    }

    [Fact]
    public async Task UnconfirmedLocalResultCannotFinishRollback()
    {
        var f = new Fixture(1) { SaveResultSucceeds = false };
        Assert.Equal(-1, (await f.Service.RollbackAsync()).Code);
        Assert.Equal(1, f.Executor.Calls);
        Assert.Equal(1, f.Details[0].RollbackState);
        Assert.Equal(0, f.Finished);
        Assert.True(f.Released);
        Assert.Equal("回滚结果未可靠保存", f.Task.RollbackLastError);
    }

    [Fact]
    public async Task SharedBudgetAcrossMallsDoesNotExceedLimit()
    {
        var f = new Fixture(3) { MultipleTasks = true };
        await f.Service.RollbackAsync(2);
        Assert.Equal(2, f.Executor.Calls);
        Assert.Equal(0, f.Finished);
    }

    [Fact]
    public async Task ResidualProjectCardsPreventCompletionAndRequireAnotherScan()
    {
        var f = new Fixture(1) { Reconciled = false };
        await f.Service.RollbackAsync();
        Assert.Equal(0, f.Finished);
        Assert.DoesNotContain("config:42", f.Events);
    }

    [Fact]
    public async Task CompletedRoundWithoutLateCardsOnlyUsesOneReconciliationSlot()
    {
        var f = new Fixture(0) { Reactivated = false };
        f.Task.Status = 42;
        await f.Service.RollbackAsync(1);
        Assert.Equal(0, f.Executor.Calls);
        Assert.Empty(f.Events);
        Assert.True(f.Released);
    }

    [Fact]
    public async Task LateCopiedCardReactivatesCompletedRoundBeforeAnyRemoteWork()
    {
        var f = new Fixture(1);
        f.Task.Status = 42;
        await f.Service.RollbackAsync(2);
        Assert.Equal(40, f.Task.Status);
        Assert.Equal(1, f.Executor.Calls);
        Assert.Equal(42, f.Finished);
        Assert.Equal("config:40", f.Events[0]);
    }

    [Fact]
    public async Task FailedConfigCompletionLeavesParentRunning()
    {
        var f = new Fixture(1) { FinishConfigAvailable = false };
        await f.Service.RollbackAsync();
        Assert.Equal(0, f.Finished);
        Assert.Contains("config:42", f.Events);
    }

    [Fact]
    public async Task ScanReservationIsPersistedBeforeDetailsAndCursor()
    {
        var f = new Fixture(0);
        f.Task.RollbackScanCompleted = false;
        f.Page = new List<MallCardSNS> { new() { ID = 9, MallID = 7 } };
        await f.Service.RollbackAsync(1);
        Assert.Equal(new[] { "config:40", "reserve", "prepare:9", "cursor:9" }, f.Events);
        Assert.Equal(9, f.Task.RollbackCursor);
        Assert.Equal(0, f.Executor.Calls);
    }

    [Fact]
    public async Task FailedDetailPreparationRetainsReservationAndDoesNotAdvanceCursor()
    {
        var f = new Fixture(0) { PrepareSucceeds = false };
        f.Task.RollbackScanCompleted = false;
        f.Page = new List<MallCardSNS> { new() { ID = 9, MallID = 7 } };
        await f.Service.RollbackAsync(1);
        Assert.Equal(0, f.Task.RollbackCursor);
        Assert.Single(f.Task.RollbackSourceBatch);
        Assert.True(f.Released);
    }

    [Fact]
    public async Task FailedPageReservationReportsErrorInsteadOfAnUnchangedSuccessfulCycle()
    {
        var f = new Fixture(0) { ReserveSucceeds = false };
        f.Task.RollbackScanCompleted = false;
        f.Page = new List<MallCardSNS> { new() { ID = 9, MallID = 10276 } };
        Assert.Equal(-1, (await f.Service.RollbackAsync()).Code);
        Assert.Equal("回滚扫描页未可靠预留，请检查任务游标、预留字段或租约状态", f.Task.RollbackLastError);
        Assert.Equal(0, f.Task.RollbackCursor);
        Assert.Empty(f.Task.RollbackSourceBatch);
        Assert.True(f.Released);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(501)]
    public async Task InvalidBudgetDoesNotTouchStore(int limit)
    {
        var f = new Fixture(0);
        Assert.Equal(-1, (await f.Service.RollbackAsync(limit)).Code);
        Assert.Empty(f.Events);
    }

    public class StoreProxy : DispatchProxy
    {
        public Fixture Fixture { get; set; } = null!;
        protected override object? Invoke(MethodInfo? method, object?[]? args) => Fixture.Invoke(method!.Name, args!);
    }

    public class Fixture
    {
        public AliPayCardUpgradeTask Task { get; } = new() { ID = 8, MallID = 7, TaskModelVersion = 2,
            Status = 40, RollbackBoundaryCaptured = true, RollbackScanCompleted = true,
            DispatchLease = "holder", LeaseVersion = 2, TargetTemplateID = "project-31" };
        public List<AliPayCardUpgradeDetail> Details { get; }
        public List<MallCardSNS> Page { get; set; } = new();
        public List<string> Events { get; } = new();
        public Executor Executor { get; } = new();
        public AliPayCardRollbackTspService Service { get; }
        public bool ConfigAvailable { get; set; } = true;
        public bool FinishConfigAvailable { get; set; } = true;
        public bool SaveResultSucceeds { get; set; } = true;
        public bool PrepareSucceeds { get; set; } = true;
        public bool ReserveSucceeds { get; set; } = true;
        public bool Reconciled { get; set; } = true;
        public bool MultipleTasks { get; set; }
        public bool Reactivated { get; set; } = true;
        public bool Released { get; private set; }
        public int Finished { get; private set; }
        public AliPayCardRollbackStatistics? Statistics { get; private set; }

        public Fixture(int count, IAliPayCardRollbackExecutor executor = null)
        {
            Details = Enumerable.Range(1, count).Select(i => new AliPayCardUpgradeDetail
                { ID = i, TaskID = 8, MallID = 7, RollbackState = 1 }).ToList();
            var store = DispatchProxy.Create<IAliPayCardRollbackStore, StoreProxy>();
            ((StoreProxy)(object)store).Fixture = this;
            Service = new AliPayCardRollbackTspService(store, executor ?? Executor, () => new DateTime(2026, 10, 31, 12, 0, 0));
        }

        public object Invoke(string method, object?[] args)
        {
            switch (method)
            {
                case "GetCandidatesAsync": return System.Threading.Tasks.Task.FromResult(MultipleTasks
                    ? new List<AliPayCardUpgradeTask> { Task, Task } : new List<AliPayCardUpgradeTask> { Task });
                case "AcquireAsync": case "GetAsync": return System.Threading.Tasks.Task.FromResult(Task);
                case "RenewAsync": return System.Threading.Tasks.Task.FromResult(true);
                case "ReleaseAsync": Released = true; return System.Threading.Tasks.Task.CompletedTask;
                case "SyncConfigAsync": Events.Add("config:" + args[1]); return System.Threading.Tasks.Task.FromResult(ConfigAvailable);
                case "GetPendingAsync": return System.Threading.Tasks.Task.FromResult(Details.Where(d => d.RollbackState == 1)
                    .Take((int)args[2]!).ToList());
                case "ClaimDetailAsync": return System.Threading.Tasks.Task.FromResult((AliPayCardUpgradeDetail)args[1]!);
                case "SaveResultAsync":
                    if (SaveResultSucceeds)
                    {
                        var d = (AliPayCardUpgradeDetail)args[1]!;
                        d.RollbackState = (int)args[2]!;
                        d.RollbackLastError = (string)args[3]!;
                        if ((bool)args[6]!) d.RollbackAttemptCount++;
                    }
                    return System.Threading.Tasks.Task.FromResult(SaveResultSucceeds);
                case "GetStatisticsAsync":
                    return System.Threading.Tasks.Task.FromResult(new AliPayCardRollbackStatistics
                    { Total = Details.Count, Success = Details.Count(d => d.RollbackState == 2),
                        Skipped = Details.Count(d => d.RollbackState == 3), Failed = Details.Count(d => d.RollbackState == 4) });
                case "SaveStatisticsAsync": Statistics = (AliPayCardRollbackStatistics)args[1]!; return System.Threading.Tasks.Task.FromResult(true);
                case "ReconcileAsync": return System.Threading.Tasks.Task.FromResult(Reconciled);
                case "SaveErrorAsync": Task.RollbackLastError = (string)args[1]!; return System.Threading.Tasks.Task.FromResult(true);
                case "ReactivateAsync": if (Reactivated) Task.Status = 40; return System.Threading.Tasks.Task.FromResult(Reactivated);
                case "FinishAsync":
                    Events.Add("config:" + args[1]);
                    if (FinishConfigAvailable) { Finished = (int)args[1]!; Events.Add("finish:" + Finished); }
                    return System.Threading.Tasks.Task.FromResult(FinishConfigAvailable);
                case "GetPageAsync": return System.Threading.Tasks.Task.FromResult(Page);
                case "ReservePageAsync": if (ReserveSucceeds) Task.RollbackSourceBatch = Page;
                    Events.Add("reserve"); return System.Threading.Tasks.Task.FromResult(ReserveSucceeds);
                case "PrepareDetailAsync": Events.Add("prepare:" + ((MallCardSNS)args[1]!).ID); return System.Threading.Tasks.Task.FromResult(PrepareSucceeds);
                case "SaveCursorAsync": Task.RollbackCursor = (long)args[1]!; Task.RollbackScanCompleted = (bool)args[2]!;
                    Task.RollbackSourceBatch = new(); Events.Add("cursor:" + args[1]); return System.Threading.Tasks.Task.FromResult(true);
                default: throw new NotSupportedException(method);
            }
        }
    }

    public class Executor : IAliPayCardRollbackExecutor
    {
        public int Calls { get; private set; }
        public ResponseModel Result { get; set; } = new ResponseModel();
        public async Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail, Func<Task> beforeRemote)
        {
            await beforeRemote();
            Calls++;
            detail.RollbackTargetTemplateID = "current-grade-30";
            return Result;
        }
    }
}
