using System.Reflection;
using System.Text.Json;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Models;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService;
using Mc.ClientUser.ThirdPartAgentOnline;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardUpgradeTspServiceTests
{
    [Theory]
    [InlineData("local", 0)]
    [InlineData("local", 2)]
    [InlineData("op", 0)]
    [InlineData("op", 2)]
    [InlineData("card-number", 0)]
    [InlineData("identity", 0)]
    public async Task ConfirmedMissingCardFailsImmediatelyAndMaintenanceCompletesUpgradeWithFailureRetained(
        string failure, int priorAttempts)
    {
        var fixture = new Fixture(0, 1);
        fixture.Detail.RemoteAttemptCount = 0;
        fixture.Operations.ExecuteHandler = (_, _) => Task.FromResult(new ResponseModel
            { Code = -1, Message = "本地校验暂不可用" });
        for (var i = 0; i < priorAttempts; i++)
        {
            Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
            await fixture.Service.MaintainAsync();
            fixture.Now = fixture.Detail.NextRetryTime.Value.AddSeconds(1);
        }
        fixture.Task.ScanCompleted = true;
        var card = new MallCardSNS
        {
            ID = fixture.Detail.MallCardSNSID, MallID = fixture.Detail.MallID,
            UserID = fixture.Detail.UserID, RefID = fixture.Detail.RefID,
            SNSType = Mc.Mall.Enum.SNSType.AliPay, AliPaySourceVersion = 30,
            AliPayAppliedTemplateID = "grade-30"
        };
        var updates = new AliPayCardMigrationTests.CardOperations();
        updates.Local.MallID = card.MallID;
        updates.Local.UID = card.UserID;
        const string opError = "(ali) Business Failed，会员卡不存在（40004_CARD_NOT_EXIT）";
        if (failure == "local") updates.Local = null;
        if (failure == "card-number") updates.Local.CardNo = " ";
        if (failure == "identity") updates.Local.UID++;
        if (failure == "op") updates.SendError = new AliPayCardNotFoundException(opError);
        fixture.Operations.ExecuteHandler = (detail, beforeRemote) =>
            AliPayCardUpdateCoordinator.UpdateAsync(card, detail.TargetTemplateID, 0,
                beforeRemote, true, updates, detail.TaskID);

        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(ProcessState.Fail, fixture.Detail.ProcessState);
        Assert.Equal("Failed", fixture.Detail.Outcome);
        Assert.Equal(failure == "op" ? opError : "本地会员卡缺失", fixture.Detail.LastError);
        Assert.Equal(priorAttempts + 1, fixture.Detail.AttemptCount);
        Assert.Equal(priorAttempts, fixture.Detail.RetryCount);
        Assert.Equal(failure == "op" ? 1 : 0, fixture.Detail.RemoteAttemptCount);
        Assert.Equal(failure == "op" ? 1 : 0, updates.RemoteCalls);
        Assert.False(updates.Confirmed);
        Assert.Equal("grade-30", card.AliPayAppliedTemplateID);
        Assert.Equal(failure == "op", card.AliPayMigrationPending);
        var receipt = Assert.Single(fixture.Detail.PendingStatistics.Where(r => r.Fail == 1));
        Assert.Equal(1, receipt.FailureAttempt);
        Assert.Equal(0, receipt.Retry);
        Assert.Equal(0, receipt.Success);
        Assert.Equal(0, receipt.Skipped);
        Assert.Contains(fixture.Operations.Logs, log => log.Level == 3
            && log.Message == $"明细1：Failed {fixture.Detail.LastError}");

        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(priorAttempts + 1, fixture.Operations.Executions);
        await fixture.Service.MaintainAsync();
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigStatus);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(1, fixture.Task.FailCount);
        Assert.Equal(1, fixture.Task.ProcessedCount);
        Assert.Equal(priorAttempts + 1, fixture.Task.FailureAttemptCount);
        Assert.Equal(priorAttempts, fixture.Task.RetryCount);
        Assert.Equal(0, fixture.Task.SkippedCount);
        Assert.False(fixture.Detail.StatisticsPending);
        Assert.Empty(fixture.Detail.PendingStatistics);
        Assert.Equal(ProcessState.Fail, fixture.Detail.ProcessState);
        Assert.Equal("Failed", fixture.Detail.Outcome);
        Assert.Equal(failure == "op" ? opError : "本地会员卡缺失", fixture.Detail.LastError);
        Assert.Single(fixture.ConfigWrites.Where(write => write.SwitchVersion));
        Assert.Contains(fixture.Operations.Logs, log => log.Level == 2 && log.Message.Contains("保留失败明细 1 条"));
        await fixture.Service.MaintainAsync();
        await fixture.Service.DequeueAsync(1);
        Assert.Equal(1, fixture.Task.FailCount);
        Assert.Equal(priorAttempts + 1, fixture.Task.FailureAttemptCount);
        Assert.Equal(priorAttempts + 1, fixture.Operations.Executions);
        Assert.Single(fixture.ConfigWrites.Where(write => write.SwitchVersion));
    }

    [Fact]
    public async Task MixedSuccessSkippedAndFailedDetailsCompleteUpgradeWithoutChangingTheirOutcomes()
    {
        var fixture = new Fixture(0, 3);
        fixture.Task.ScanCompleted = true;
        await fixture.Service.DequeueAsync(1);
        fixture.Operations.ExecuteResult = new AliPayCardUpdateResult { IsSkipped = true, Message = "本地会员卡已冻结" };
        await fixture.Service.DequeueAsync(2);
        fixture.Details[3].MaxRetry = 0;
        fixture.Operations.ExecuteResult = new ResponseModel { Code = -1, Message = "OP拒绝模板变更" };
        await fixture.Service.DequeueAsync(3);

        await fixture.Service.MaintainAsync();

        Assert.Equal(30, fixture.Task.Status);
        Assert.False(fixture.Task.IsActive);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(30, fixture.ConfigStatus);
        Assert.Equal(3, fixture.Task.TotalCount);
        Assert.Equal(3, fixture.Task.ProcessedCount);
        Assert.Equal(1, fixture.Task.SuccessCount);
        Assert.Equal(1, fixture.Task.SkippedCount);
        Assert.Equal(1, fixture.Task.FailCount);
        Assert.Equal(1, fixture.Task.FailureAttemptCount);
        Assert.Equal("Success", fixture.Details[1].Outcome);
        Assert.Equal("Skipped", fixture.Details[2].Outcome);
        Assert.Equal("本地会员卡已冻结", fixture.Details[2].LastError);
        Assert.Equal("Failed", fixture.Details[3].Outcome);
        Assert.Equal(ProcessState.Fail, fixture.Details[3].ProcessState);
        Assert.Equal("OP拒绝模板变更", fixture.Details[3].LastError);
        Assert.All(fixture.Details.Values, detail => Assert.False(detail.StatisticsPending));
        Assert.Single(fixture.ConfigWrites.Where(write => write.SwitchVersion));
    }

    [Fact]
    public async Task RetainedFailureDoesNotAllowCompletionWhileAnotherDetailAwaitsAutomaticRetry()
    {
        var fixture = new Fixture(0, 2);
        fixture.Task.ScanCompleted = true;
        fixture.Detail.MaxRetry = 0;
        fixture.Operations.ExecuteResult = new ResponseModel { Code = -1, Message = "OP暂不可用" };
        await fixture.Service.DequeueAsync(1);
        await fixture.Service.DequeueAsync(2);

        await fixture.Service.MaintainAsync();

        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.Equal(1, fixture.Task.FailCount);
        Assert.Equal(1, fixture.Task.ProcessedCount);
        Assert.Equal("Retry", fixture.Details[2].Outcome);
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.DoesNotContain(fixture.ConfigWrites, write => write.SwitchVersion);

        fixture.Now = fixture.Details[2].NextRetryTime.Value.AddSeconds(1);
        fixture.Operations.ExecuteResult = new ResponseModel { Code = 1 };
        await fixture.Service.DequeueAsync(2);
        await fixture.Service.MaintainAsync();

        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(2, fixture.Task.ProcessedCount);
        Assert.Equal(1, fixture.Task.SuccessCount);
        Assert.Equal(1, fixture.Task.FailCount);
        Assert.Equal(2, fixture.Task.FailureAttemptCount);
        Assert.Equal(1, fixture.Task.RetryCount);
        Assert.Equal(ProcessState.Fail, fixture.Detail.ProcessState);
        Assert.Equal("OP暂不可用", fixture.Detail.LastError);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RetainedFailuresDoNotBypassPreparationOrConfigurationFailure(bool preparationFailure)
    {
        var fixture = new Fixture(0, 0);
        fixture.SeedFailures(2, 20);
        fixture.Operations.PreparationSuccess = !preparationFailure;
        if (!preparationFailure) fixture.ConfigGate = (_, _, switchVersion) => !switchVersion;

        await fixture.Service.MaintainAsync();

        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.DoesNotContain(30, fixture.StatusWrites);
        Assert.Equal(2, fixture.Task.FailCount);

        fixture.Operations.PreparationSuccess = true;
        fixture.ConfigGate = null;
        fixture.Advance();
        await fixture.Service.MaintainAsync();

        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(2, fixture.Task.FailCount);
        Assert.Equal(2, fixture.Task.ProcessedCount);
        Assert.All(fixture.Details.Values, detail => Assert.Equal(ProcessState.Fail, detail.ProcessState));
        Assert.Equal(0, fixture.Operations.Executions);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task ExistingPausedOrFailedTaskCompletesAfterResumeWithoutClearingFailedDetails(int status)
    {
        var fixture = new Fixture(0, 0);
        fixture.SeedFailures(1, status);
        fixture.Task.CurrentStep = (int)AliPayCardUpgradeStep.Finished;
        fixture.Task.LastError = "存在未解决失败";
        fixture.Detail.LastError = "本地会员卡缺失";

        await fixture.Service.MaintainAsync();
        Assert.Equal(status, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigVersion);

        fixture.Task.Status = 20;
        fixture.Advance();
        await fixture.Service.MaintainAsync();

        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Null(fixture.Task.LastError);
        Assert.Equal(1, fixture.Task.FailCount);
        Assert.Equal(ProcessState.Fail, fixture.Detail.ProcessState);
        Assert.Equal("本地会员卡缺失", fixture.Detail.LastError);
        Assert.Equal(4, fixture.Detail.AttemptCount);
        Assert.Equal(0, fixture.Operations.Executions);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UnconfirmedMissingCardTextOrLocalReadFailureStillSchedulesRetry(bool localReadFailure)
    {
        var fixture = new Fixture(0, 1);
        var updates = new AliPayCardMigrationTests.CardOperations
        {
            MissingOnFirstRead = localReadFailure, StateReadThrows = localReadFailure,
            SendError = new InvalidOperationException("(ali) Business Failed，会员卡不存在（40004_CARD_NOT_EXIT）")
        };
        updates.Local.MallID = fixture.Detail.MallID;
        updates.Local.UID = fixture.Detail.UserID;
        var card = new MallCardSNS
        {
            ID = fixture.Detail.MallCardSNSID, MallID = fixture.Detail.MallID,
            UserID = fixture.Detail.UserID, RefID = fixture.Detail.RefID,
            AliPayAppliedTemplateID = "grade-30", AliPaySourceVersion = 30
        };
        fixture.Operations.ExecuteHandler = (detail, beforeRemote) =>
            AliPayCardUpdateCoordinator.UpdateAsync(card, detail.TargetTemplateID, 0,
                beforeRemote, true, updates, detail.TaskID);

        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal("Retry", fixture.Detail.Outcome);
        Assert.Equal(ProcessState.NotProcess, fixture.Detail.ProcessState);
        Assert.Equal(1, fixture.Detail.AttemptCount);
        Assert.Equal(1, fixture.Detail.RetryCount);
        Assert.Equal(fixture.Now.AddMinutes(2), fixture.Detail.NextRetryTime);
        Assert.DoesNotContain(fixture.Detail.PendingStatistics, r => r.Fail != 0);
    }

    [Theory]
    [InlineData(1, null, null, "Success")]
    [InlineData(1, "改卡成功", null, "Success")]
    [InlineData(-1, null, "支付宝改卡失败", "Retry")]
    [InlineData(-1, "", "支付宝改卡失败", "Retry")]
    [InlineData(-1, "OP拒绝模板变更", "OP拒绝模板变更", "Retry")]
    public async Task UpgradeResultDoesNotTreatAnEmptySuccessMessageAsNoResponse(
        int code, string message, string expectedError, string expectedOutcome)
    {
        var fixture = new Fixture(0, 1);
        fixture.Detail.LastError = "旧失败记录";
        fixture.Operations.ExecuteResult = new ResponseModel { Code = code, Message = message };
        await fixture.Service.DequeueAsync(1);
        Assert.Equal(expectedOutcome, fixture.Detail.Outcome);
        Assert.Equal(expectedError, fixture.Detail.LastError);
    }

    [Fact]
    public async Task MissingUpgradeResponseRetainsNoResponseErrorAndSchedulesRetry()
    {
        var fixture = new Fixture(0, 1);
        fixture.Operations.ExecuteResult = null;
        await fixture.Service.DequeueAsync(1);
        Assert.Equal("Retry", fixture.Detail.Outcome);
        Assert.Equal("改卡无响应", fixture.Detail.LastError);
    }

    [Fact]
    public async Task ObservedLocalStateSettlesAsSkippedWithReasonAndCompletesParentOnlyOnce()
    {
        var fixture = new Fixture(0, 1);
        fixture.Task.ScanCompleted = true;
        const string reason = "本地会员卡已冻结，跳过升级；MallCardID=101；状态变更备注：CRM状态同步";
        fixture.Operations.ExecuteResult = new AliPayCardUpdateResult { IsSkipped = true, Message = reason };

        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal("Skipped", fixture.Detail.Outcome);
        Assert.Equal(ProcessState.Success, fixture.Detail.ProcessState);
        Assert.Equal(reason, fixture.Detail.LastError);
        Assert.Contains(fixture.Detail.PendingStatistics, r => r.Skipped == 1 && r.Success == 0);
        Assert.DoesNotContain(fixture.Detail.PendingStatistics, r => r.Fail != 0 || r.Retry != 0 || r.FailureAttempt != 0);
        Assert.Contains(fixture.Operations.Logs, log => log.Level == 1 && log.Message == $"明细1：Skipped {reason}");
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, fixture.Operations.Executions);

        await fixture.Service.MaintainAsync();
        Assert.Equal(1, fixture.Task.TotalCount);
        Assert.Equal(1, fixture.Task.ProcessedCount);
        Assert.Equal(1, fixture.Task.SkippedCount);
        Assert.Equal(0, fixture.Task.SuccessCount);
        Assert.Equal(0, fixture.Task.FailCount);
        Assert.Equal(0, fixture.Task.RetryCount);
        Assert.Equal(0, fixture.Task.FailureAttemptCount);
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(30, fixture.ConfigStatus);

        fixture.Advance();
        await fixture.Service.DequeueAsync(1);
        await fixture.Service.MaintainAsync();
        Assert.Equal(1, fixture.Task.SkippedCount);
        Assert.Equal(1, fixture.Task.ProcessedCount);
        Assert.Equal(1, fixture.Operations.Executions);
    }

    [Theory]
    [InlineData(199, 150, 100, 0)]
    [InlineData(200, 150, 0, 0)]
    [InlineData(120, 150, 100, 0)]
    [InlineData(80, 50, 100, 1)]
    public async Task BacklogGateKeepsWholeBatchAndPrioritizesExisting(int inFlight, int unsent, int sends, int sourceReads)
    {
        var fixture = new Fixture(inFlight, unsent);
        var result = await fixture.Service.EnqueueAsync();
        Assert.Equal(1, result.Code);
        Assert.Equal(sends, fixture.Dispatcher.Sent.Count);
        Assert.Equal(sourceReads, fixture.SourceReads);
        Assert.Equal(Math.Min(unsent, sends), fixture.Dispatcher.Sent.Count(x => x.ID < 1000));
        Assert.All(fixture.Dispatcher.Sent, x => Assert.Equal(5, x.TaskID));
    }

    [Theory]
    [InlineData(500, false)]
    [InlineData(500, true)]
    [InlineData(501, false)]
    [InlineData(1000, false)]
    [InlineData(1000, true)]
    [InlineData(5000, false)]
    [InlineData(5000, true)]
    public async Task EnqueueUsesOneBatchUpToRequestedLimit(int limit, bool existing)
    {
        var fixture = new Fixture(0, existing ? limit : 0);
        fixture.SourceNewCards.Clear();
        fixture.SourceNewCards.AddRange(Enumerable.Range(1000, limit + 100).Select(id => fixture.SourceCard(id)));
        fixture.Task.ScanCompleted = existing;
        var batches = new List<int>();
        fixture.Dispatcher.DuringSend = details =>
        {
            batches.Add(details.Count);
            return Task.FromResult(new AliPayCardUpgradeDeliveryResult { Succeeded = details.Select(d => d.ID).ToList() });
        };
        var result = await fixture.Service.EnqueueAsync(limit);
        Assert.Equal(limit, Assert.Single(batches));
        Assert.Equal(limit, fixture.Dispatcher.Sent.Select(d => d.ID).Distinct().Count());
        Assert.Single(fixture.Methods.Where(m => m == "AcquirePushBatchAsync"));
        Assert.Single(fixture.Methods.Where(m => m == "EnqueueSuccessBatchAsync"));
        Assert.Equal(existing ? 0 : 1, fixture.Methods.Count(m => m == "CreateDetailsAsync"));
        Assert.DoesNotContain("CreateDetailAsync", fixture.Methods);
        Assert.DoesNotContain("AcquirePushAsync", fixture.Methods);
        Assert.DoesNotContain("EnqueueSuccessAsync", fixture.Methods);
        Assert.InRange(fixture.Methods.Count(m => m == "RenewTaskAsync"), 1, 15);
        Assert.All(fixture.Details.Values, d => Assert.Single(d.PendingStatistics.Where(r => r.Pushed == 1)));
        Assert.Contains($"交付尝试 {limit}，本次确认成功 {limit}，确认失败 0", result.Message);
        Assert.Null(fixture.Task.DispatchLease);
    }

    [Fact]
    public async Task EnqueueFillsOneBatchAfterAShortReservedPage()
    {
        var fixture = new Fixture(0, 0);
        fixture.SourceNewCards.Clear();
        fixture.SourceNewCards.AddRange(Enumerable.Range(1000, 600).Select(id => fixture.SourceCard(id)));
        fixture.Task.SourceBatch = Fixture.Clone(fixture.SourceNewCards.Take(10).ToList());
        var batches = new List<int>();
        fixture.Dispatcher.DuringSend = details =>
        {
            batches.Add(details.Count);
            Assert.Empty(fixture.Task.SourceBatch);
            return Task.FromResult(new AliPayCardUpgradeDeliveryResult { Succeeded = details.Select(d => d.ID).ToList() });
        };
        await fixture.Service.EnqueueAsync(500);
        Assert.Equal(500, Assert.Single(batches));
        Assert.Equal(2, fixture.Methods.Count(m => m == "CreateDetailsAsync"));
        Assert.Equal(1499, fixture.Task.ScanCursor);
        Assert.Equal(1499, fixture.Task.PushCursor);
        Assert.Equal(500, fixture.Details.Count);
    }

    [Fact]
    public async Task PartialGenerationKeepsWholeReservationAndReusesExistingDetailIds()
    {
        var fixture = new Fixture(0, 0) { PartialGenerationAfter = 2 };
        fixture.SourceNewCards.RemoveAll(c => c.ID > 1003);
        await fixture.Service.EnqueueAsync(4);
        Assert.Equal(2, fixture.Details.Count);
        Assert.Equal(0, fixture.Task.ScanCursor);
        Assert.Equal(4, fixture.Task.SourceBatch.Count);
        Assert.Empty(fixture.Dispatcher.Sent);
        var saved = fixture.Details.Values.ToDictionary(d => d.MallCardSNSID, d => d.ID);
        fixture.SourceNewCards.Clear();
        fixture.PartialGenerationAfter = 0;
        fixture.Advance();
        await fixture.Service.EnqueueAsync(4);
        // 已有明细与预留页有重叠，下一轮继续处理剩余源数据。
        fixture.Advance();
        await fixture.Service.EnqueueAsync(4);
        Assert.Equal(4, fixture.Details.Count);
        Assert.Equal(4, fixture.Dispatcher.Sent.Select(d => d.ID).Distinct().Count());
        Assert.Empty(fixture.Task.SourceBatch);
        Assert.Equal(1003, fixture.Task.ScanCursor);
        Assert.All(fixture.Details.Values, d =>
        {
            if (saved.TryGetValue(d.MallCardSNSID, out var id)) Assert.Equal(id, d.ID);
            Assert.Single(d.PendingStatistics.Where(r => r.Generated == 1));
            Assert.Single(d.PendingStatistics.Where(r => r.Pushed == 1));
        });
    }

    [Theory]
    [InlineData("CreateDetailsAsync")]
    [InlineData("AcquirePushBatchAsync")]
    [InlineData("EnqueueSuccessBatchAsync")]
    public async Task ParentLeaseIsHeldUntilTheBatchOperationCompletes(string phase)
    {
        var fixture = new Fixture(0, phase == "CreateDetailsAsync" ? 0 : 50);
        var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        ((StoreProxy)(object)fixture.Store).BeforeInvokeAsync = async (method, _) =>
        {
            if (method.Name != phase) return;
            entered.TrySetResult(true);
            await release.Task;
        };
        var enqueue = fixture.Service.EnqueueAsync(50);
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.False(enqueue.IsCompleted);
            Assert.NotNull(fixture.Task.DispatchLease);
        }
        finally { release.TrySetResult(true); }
        await enqueue;
        Assert.Null(fixture.Task.DispatchLease);
        Assert.Equal(50, fixture.Dispatcher.Sent.Count);
    }

    [Fact]
    public async Task BatchConfirmationHandlesPartialFailedUnknownAndConflictingResultsSeparately()
    {
        var fixture = new Fixture(0, 5);
        fixture.Dispatcher.DuringSend = _ => Task.FromResult(new AliPayCardUpgradeDeliveryResult
            { Succeeded = new long[] { 1, 2, 5 }, Failed = new long[] { 3, 5 }, Error = "rejected" });
        var result = await fixture.Service.EnqueueAsync(5);
        Assert.Contains("本次确认成功 2，确认失败 1", result.Message);
        Assert.All(new[] { 1L, 2L }, id => Assert.NotNull(fixture.Details[id].FirstDeliveredAt));
        Assert.Equal("rejected", fixture.Details[3].LastPushError);
        Assert.Null(fixture.Details[3].PushLease);
        Assert.All(new[] { 4L, 5L }, id => Assert.NotNull(fixture.Details[id].PushLease));
        Assert.Equal(11, fixture.Task.PushCursor);
    }

    [Fact]
    public async Task PartialConfirmationIsRecoverableWithoutDuplicateFirstDeliveryReceipts()
    {
        var fixture = new Fixture(0, 4) { PartialConfirmationAfter = 2 };
        fixture.Task.ScanCompleted = true;
        await fixture.Service.EnqueueAsync(4);
        Assert.Equal(2, fixture.Details.Values.Count(d => d.FirstDeliveredAt != null));
        Assert.Equal(2, fixture.Details.Values.Count(d => d.PushLease != null));
        fixture.PartialConfirmationAfter = 0;
        fixture.Advance(16);
        await fixture.Service.MaintainAsync();
        fixture.Advance();
        await fixture.Service.EnqueueAsync(4);
        Assert.Equal(6, fixture.Dispatcher.Sent.Count);
        Assert.All(fixture.Details.Values, d => Assert.NotNull(d.FirstDeliveredAt));
        Assert.Equal(4, fixture.Task.PushedCount + fixture.Details.Values.Sum(d => d.PendingStatistics.Sum(r => r.Pushed)));
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(4, fixture.Task.PushedCount);
    }

    [Fact]
    public async Task ClaimBatchSendsOnlyRecordsStillEligibleAtClaimTime()
    {
        var fixture = new Fixture(0, 4);
        fixture.AfterCall = method =>
        {
            if (method != "GetUnsentAsync") return;
            fixture.Details[2].ProcessState = ProcessState.Success;
            fixture.Details[3].PushLease = "other";
            fixture.Details[3].PushLeaseExpiresAt = fixture.Now.AddMinutes(15);
            fixture.Details[4].TaskID = 6;
        };
        await fixture.Service.EnqueueAsync(4);
        Assert.Equal(1, Assert.Single(fixture.Dispatcher.Sent).ID);
        Assert.Null(fixture.Details[2].FirstDeliveredAt);
        Assert.Equal("other", fixture.Details[3].PushLease);
        Assert.Null(fixture.Details[4].PushLease);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(5001)]
    [InlineData(int.MaxValue)]
    public async Task InvalidLimitNeverTouchesStore(int limit)
    {
        var fixture = new Fixture(0, 0);
        var result = await fixture.Service.EnqueueAsync(limit);
        Assert.Equal(-1, result.Code);
        Assert.Equal("limit必须为1至5000，默认100", result.Message);
        Assert.Equal(0, fixture.StoreCalls);
    }

    [Theory]
    [InlineData(501)]
    [InlineData(5000)]
    public async Task LargerEnqueueAndMaintenanceLimitsDoNotExpandCompensation(int limit)
    {
        var fixture = new Fixture(0, 0);
        var compensation = await fixture.Service.CompensateAsync(limit);
        Assert.Equal(-1, compensation.Code);
        Assert.Equal("limit必须为1至500，默认100", compensation.Message);
        Assert.Equal(0, fixture.StoreCalls);
        Assert.Equal(0, fixture.Operations.Compensations);
    }

    [Fact]
    public async Task LargerSourceReservationCanResumeWithASmallerLimit()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.SourceBatch = Enumerable.Range(1000, 1200).Select(id => fixture.SourceCard(id)).ToList();
        fixture.SourceNewCards.Clear();
        await fixture.Service.EnqueueAsync(1000);
        Assert.Equal(1000, fixture.Dispatcher.Sent.Count);
        Assert.Equal(200, fixture.Task.SourceBatch.Count);
        Assert.Equal(1999, fixture.Task.ScanCursor);
        fixture.Advance();
        await fixture.Service.EnqueueAsync(200);
        Assert.Equal(1000, fixture.Dispatcher.Sent.Count);
        Assert.Equal(200, fixture.Task.SourceBatch.Count);
        foreach (var detail in fixture.Details.Values) detail.ProcessState = ProcessState.Success;
        fixture.Advance();
        await fixture.Service.EnqueueAsync(200);
        Assert.Equal(1200, fixture.Dispatcher.Sent.Select(d => d.ID).Distinct().Count());
        Assert.Equal(1200, fixture.Details.Count);
        Assert.Empty(fixture.Task.SourceBatch);
        Assert.Equal(2199, fixture.Task.ScanCursor);
        Assert.Equal(2199, fixture.Task.PushCursor);
        Assert.Equal(0, fixture.SourceReads);
        Assert.All(fixture.Details.Values, d => Assert.Single(d.PendingStatistics.Where(r => r.Pushed == 1)));
    }

    [Fact]
    public async Task RepeatedCallbackClaimsOnlyOnceAndNeverQueriesBacklog()
    {
        var fixture = new Fixture(0, 1);
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, fixture.Operations.Executions);
        Assert.Equal(0, fixture.BacklogReads);
        Assert.Equal(0, fixture.SourceReads);
    }

    [Fact]
    public async Task ConfigFailureNeverMarksParentCompleted()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        fixture.ConfigSuccess = false;
        await fixture.Service.MaintainAsync();
        Assert.Equal(20, fixture.Task.Status);
        Assert.DoesNotContain(30, fixture.StatusWrites);
        Assert.DoesNotContain((int)AliPayCardUpgradeStep.ApplyingVersion, fixture.StepWrites);
        Assert.NotEqual((int)AliPayCardUpgradeStep.ApplyingVersion, fixture.Task.CurrentStep);
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.Empty(fixture.ConfigWrites);
    }

    [Fact]
    public async Task ApplyingVersionReprojectsSameRoundPausedConfigurationBeforeSwitchingVersion()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        fixture.Task.CurrentStep = (int)AliPayCardUpgradeStep.ApplyingVersion;
        fixture.ConfigStatus = 21;
        await fixture.Service.MaintainAsync();
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(30, fixture.ConfigStatus);
        Assert.Equal(1, fixture.Operations.Preparations);
        Assert.Collection(fixture.ConfigWrites,
            write => { Assert.Equal(20, write.Status); Assert.False(write.SwitchVersion); },
            write => { Assert.Equal(30, write.Status); Assert.True(write.SwitchVersion); });
        Assert.All(fixture.ConfigWrites, write => Assert.Equal(fixture.Task.LeaseVersion, write.LeaseVersion));
    }

    [Fact]
    public async Task FinishSyncTwentyCasFailureDoesNotEnterStepFiveAndNextMaintenanceCompletes()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        var syncTwentyCalls = 0;
        fixture.ConfigGate = (_, target, switchVersion) =>
            switchVersion || target != 20 || ++syncTwentyCalls != 2;
        await fixture.Service.MaintainAsync();
        Assert.Equal(2, syncTwentyCalls);
        Assert.Equal(20, fixture.Task.Status);
        Assert.DoesNotContain((int)AliPayCardUpgradeStep.ApplyingVersion, fixture.StepWrites);
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.False(Assert.Single(fixture.ConfigWrites).SwitchVersion);
        fixture.ConfigGate = null;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(30, fixture.ConfigStatus);
        Assert.Equal(1, fixture.Operations.Preparations);
        Assert.Single(fixture.ConfigWrites.Where(write => write.SwitchVersion));
    }

    [Fact]
    public async Task LostFenceAfterFinishSyncTwentyPreventsPreparationAndStepFive()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        var syncTwentyCalls = 0;
        fixture.AfterCommit = method =>
        {
            if (method == "SynchronizeConfigAsync" && ++syncTwentyCalls == 2)
                fixture.ParentLeaseValid = false;
        };
        await fixture.Service.MaintainAsync();
        Assert.Equal(2, syncTwentyCalls);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.Empty(fixture.StepWrites);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.DoesNotContain(fixture.ConfigWrites, write => write.SwitchVersion);
    }

    [Fact]
    public async Task FastCallbackThenLateSendFailureCannotUndoSuccess()
    {
        var fixture = new Fixture(0, 1);
        fixture.Dispatcher.DuringSend = async details =>
        {
            await fixture.Service.DequeueAsync(details[0].ID);
            return new AliPayCardUpgradeDeliveryResult { Failed = details.Select(x => x.ID).ToList() };
        };
        await fixture.Service.EnqueueAsync(1);
        Assert.Equal(ProcessState.Success, fixture.Detail.ProcessState);
        Assert.Equal(1, fixture.Operations.Executions);
    }

    [Fact]
    public async Task FastCallbacksAcrossBatchesKeepTheirOwnResults()
    {
        var fixture = new Fixture(0, 100);
        fixture.Task.ScanCompleted = true;
        fixture.Dispatcher.DuringSend = async details =>
        {
            foreach (var detail in details) await fixture.Service.DequeueAsync(detail.ID);
            return new AliPayCardUpgradeDeliveryResult { Succeeded = details.Select(d => d.ID).ToList() };
        };
        await fixture.Service.EnqueueAsync(100);
        Assert.Equal(100, fixture.Dispatcher.Sent.Count);
        Assert.Equal(100, fixture.Operations.Executions);
        Assert.All(fixture.Details.Values, d =>
        {
            Assert.Equal(ProcessState.Success, d.ProcessState);
            Assert.Null(d.PushLease);
            Assert.Single(d.PendingStatistics.Where(r => r.Pushed == 1));
            Assert.Single(d.PendingStatistics.Where(r => r.Success == 1));
        });
    }

    [Fact]
    public async Task OneRequestSharesDeliveryBudgetAcrossMalls()
    {
        var fixture = new Fixture(0, 60);
        fixture.AddTask(6, 10002, 60, 200);
        fixture.EmptySource = true;
        await fixture.Service.EnqueueAsync(100);
        Assert.Equal(100, fixture.Dispatcher.Sent.Count);
        Assert.Equal(2, fixture.Methods.Count(x => x == "AcquireTaskAsync"));
        Assert.Equal(60, fixture.Dispatcher.Sent.Count(x => x.TaskID == 5));
        Assert.Equal(40, fixture.Dispatcher.Sent.Count(x => x.TaskID == 6));
        Assert.Equal(100, fixture.Dispatcher.Sent.Select(x => x.ID).Distinct().Count());
        Assert.All(fixture.Dispatcher.Sent, x => Assert.Equal(x.TaskID == 5 ? 10001L : 10002L, x.MallID));
    }

    [Fact]
    public async Task BacklogPauseNeverMarksScanCompleteOrMovesCursor()
    {
        var fixture = new Fixture(200, 0);
        fixture.Task.ScanCursor = 77;
        await fixture.Service.EnqueueAsync();
        Assert.False(fixture.Task.ScanCompleted);
        Assert.Equal(77, fixture.Task.ScanCursor);
        Assert.DoesNotContain("SaveScanAsync", fixture.Methods);
    }

    [Fact]
    public async Task UnknownDeliveryRetainsReservationsForMaintenance()
    {
        var fixture = new Fixture(0, 2) { EmptySource = true };
        fixture.Dispatcher.DuringSend = _ => System.Threading.Tasks.Task.FromResult(new AliPayCardUpgradeDeliveryResult());
        await fixture.Service.EnqueueAsync();
        Assert.DoesNotContain("EnqueueSuccessBatchAsync", fixture.Methods);
        Assert.DoesNotContain("EnqueueFailBatchAsync", fixture.Methods);
        Assert.Equal(2, fixture.Dispatcher.Sent.Count);
        Assert.All(fixture.Details.Values, d =>
        {
            Assert.NotNull(d.PushLease);
            Assert.True(d.PushLeaseExpiresAt > fixture.Now);
            Assert.False(d.IsLocked);
            Assert.Null(d.FirstDeliveredAt);
        });
    }

    [Fact]
    public async Task ConfigurationWrittenBeforeCrashIsReconciledWithoutRepeatingPreparation()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.CurrentStep = (int)AliPayCardUpgradeStep.ApplyingVersion;
        fixture.ConfigVersion = 31;
        fixture.ConfigStatus = 30;
        fixture.ConfigSuccess = false;
        await fixture.Service.MaintainAsync();
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.DoesNotContain("SynchronizeConfigAsync", fixture.Methods);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task MaintenanceReconcilesPausedAndFailedConfiguration(int status)
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.Status = status;
        await fixture.Service.MaintainAsync();
        Assert.Contains("SynchronizeConfigAsync", fixture.Methods);
        Assert.Equal(status, fixture.Task.Status);
    }

    [Fact]
    public async Task ExhaustedRecoveryBudgetDoesNotStartNewStatisticsScan()
    {
        var fixture = new Fixture(100, 0);
        fixture.Advance(31);
        await fixture.Service.MaintainAsync(100);
        Assert.DoesNotContain("GetStatisticsAsync", fixture.Methods);
        Assert.Equal(100, fixture.Commits.Count(x => x == "RecoverAsync"));
        Assert.All(fixture.Details.Values, d => Assert.False(d.IsLocked));
    }

    [Theory]
    [InlineData("AcknowledgeStatisticsAsync")]
    [InlineData("ClearStatisticsAsync")]
    public async Task AppliedStatisticsBatchResumesWithoutApplyingTwice(string failurePoint)
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(new AliPayCardUpgradeDetail { ID = 7, TaskID = 5, PendingStatistics = new()
            { new AliPayCardUpgradeStatistics { ID = "7:1", Sequence = 1, Generated = 1 } } });
        fixture.FailOnce = failurePoint;
        await fixture.Service.MaintainAsync();
        Assert.NotNull(fixture.Task.StatisticsBatch);
        Assert.True(fixture.Task.StatisticsBatch.Applied);
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal(1, fixture.StatisticApplications);
        Assert.Equal(1, fixture.Task.GeneratedCount);
    }

    [Fact]
    public async Task LostProcessLeasePreventsRemoteUpdate()
    {
        var fixture = new Fixture(0, 1) { ProcessLeaseValid = false };
        Assert.NotEqual(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(0, fixture.Operations.Executions);
        Assert.Equal(0, fixture.Detail.AttemptCount);
    }

    [Fact]
    public async Task ExceptionBeforeRemoteOnLaterRetryConsumesOneAttempt()
    {
        var fixture = new Fixture(0, 1);
        fixture.Detail.AttemptCount = 2;
        fixture.Operations.BeforeExecute = () => throw new InvalidOperationException("validation unavailable");
        await fixture.Service.DequeueAsync(1);
        Assert.Equal(3, fixture.Detail.AttemptCount);
        Assert.Equal(0, fixture.Operations.Executions);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RemoteAttemptEvidenceDistinguishesPreflightFailureFromUnconfirmedSend(bool sends)
    {
        var fixture = new Fixture(0, 1);
        fixture.Detail.RemoteAttemptCount = 0;
        if (sends) fixture.Operations.ExecuteResult = new ResponseModel { Code = -1, Message = "远端结果不确定" };
        else fixture.Operations.BeforeExecute = () => throw new InvalidOperationException("本地会员卡缺失");
        await fixture.Service.DequeueAsync(1);
        Assert.Equal(1, fixture.Detail.AttemptCount);
        Assert.Equal(sends ? 1L : 0L, fixture.Detail.RemoteAttemptCount);
    }

    [Fact]
    public async Task HistoricalRemoteAttemptEvidenceRemainsUnknownAfterPreflightFailure()
    {
        var fixture = new Fixture(0, 1);
        Assert.Null(fixture.Detail.RemoteAttemptCount);
        fixture.Operations.BeforeExecute = () => throw new InvalidOperationException("本地会员卡缺失");
        await fixture.Service.DequeueAsync(1);
        Assert.Null(fixture.Detail.RemoteAttemptCount);
    }

    [Fact]
    public async Task StatisticsAreBoundedByReceiptsWhenEachDetailHasSeveralEvents()
    {
        var fixture = new Fixture(0, 0);
        foreach (var id in Enumerable.Range(1, 100))
            fixture.AddStatistics(new AliPayCardUpgradeDetail { ID = id, TaskID = 5, PendingStatistics = new()
            {
                new AliPayCardUpgradeStatistics { ID = $"{id}:1", Sequence = 1, Generated = 1 },
                new AliPayCardUpgradeStatistics { ID = $"{id}:2", Sequence = 2, Pushed = 1 },
                new AliPayCardUpgradeStatistics { ID = $"{id}:3", Sequence = 3, Success = 1 }
            } });
        await fixture.Service.MaintainAsync(100);
        Assert.Equal(100, fixture.PreparedReceiptCount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(5001)]
    [InlineData(int.MaxValue)]
    public async Task InvalidMaintenanceLimitNeverTouchesStore(int limit)
    {
        var fixture = new Fixture(0, 0);
        var result = await fixture.Service.MaintainAsync(limit);
        Assert.Equal(-1, result.Code);
        Assert.Equal("limit必须为1至5000，默认100", result.Message);
        Assert.Equal(0, fixture.StoreCalls);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(101)]
    [InlineData(500)]
    [InlineData(501)]
    [InlineData(1000)]
    [InlineData(5000)]
    public async Task MaintenanceDrainsConsecutiveBatchesUpToSharedReceiptBudget(int limit)
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, limit + 10));
        var result = await fixture.Service.MaintainAsync(limit);
        Assert.Equal(1, result.Code);
        Assert.Equal(limit, fixture.Task.GeneratedCount);
        Assert.Equal(limit, fixture.Acknowledged);
        Assert.Equal(10, fixture.Details[7].PendingStatistics.Count);
        Assert.Equal((limit + 99) / 100, fixture.StatisticApplications);
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.All(fixture.AckLimits, count => Assert.InRange(count, 1, 100));
    }

    [Fact]
    public async Task MaintenanceReceiptBudgetIsSharedAcrossMalls()
    {
        var fixture = new Fixture(0, 0);
        fixture.AddTask(6, 10002, 0, 1000);
        fixture.AddStatistics(StatisticsDetail(7, 120));
        var other = StatisticsDetail(8, 120);
        other.TaskID = 6;
        fixture.AddStatistics(other);
        await fixture.Service.MaintainAsync(200);
        Assert.Equal(120, fixture.Task.GeneratedCount);
        Assert.Equal(80, fixture.Tasks.Single(t => t.ID == 6).GeneratedCount);
        Assert.Equal(200, fixture.Acknowledged);
        Assert.Equal(40, fixture.Details[8].PendingStatistics.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MaintenanceStopsBetweenStatisticsBatchesOnDeadlineOrLostLease(bool lostLease)
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, 230));
        fixture.AfterCall = method =>
        {
            if (method != "ClearStatisticsAsync") return;
            if (lostLease) fixture.ParentLeaseValid = false;
            else fixture.Now = fixture.Now.AddSeconds(45);
        };
        await fixture.Service.MaintainAsync(5000);
        Assert.Equal(100, fixture.Task.GeneratedCount);
        Assert.Equal(130, fixture.Details[7].PendingStatistics.Count);
        Assert.Single(fixture.Methods.Where(m => m == "GetStatisticsAsync"));
        fixture.AfterCall = null;
        fixture.ParentLeaseValid = true;
        fixture.Advance();
        await fixture.Service.MaintainAsync(5000);
        Assert.Equal(230, fixture.Task.GeneratedCount);
        Assert.Empty(fixture.Details[7].PendingStatistics);
    }

    [Fact]
    public async Task LargeMaintenanceBudgetKeepsRecoveryBoundedAndContinuesStatistics()
    {
        var fixture = new Fixture(600, 0);
        fixture.Advance(31);
        await fixture.Service.MaintainAsync(5000);
        Assert.Equal(500, fixture.Commits.Count(m => m == "RecoverAsync"));
        Assert.Equal(100, fixture.Details.Values.Count(d => d.IsLocked));
        Assert.Equal(600, fixture.Task.GeneratedCount);
        Assert.All(fixture.Details.Values, d => Assert.False(d.StatisticsPending));
    }

    [Fact]
    public async Task DrainingMultipleStatisticsBatchesFinalizesTotalAndCompletesInSameCall()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        foreach (var id in Enumerable.Range(1, 301))
            fixture.AddStatistics(new AliPayCardUpgradeDetail { ID = id, TaskID = 5, PendingStatistics = new()
            {
                new() { ID = id + ":1", Sequence = 1, Generated = 1 },
                new() { ID = id + ":2", Sequence = 2, Pushed = 1 },
                new() { ID = id + ":3", Sequence = 3, Success = 1 }
            } });
        await fixture.Service.MaintainAsync(5000);
        Assert.Equal(301, fixture.Task.TotalCount);
        Assert.Equal(301, fixture.Task.GeneratedCount);
        Assert.Equal(301, fixture.Task.ProcessedCount);
        Assert.Equal(301, fixture.Task.SuccessCount);
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.All(fixture.Details.Values, d => Assert.False(d.StatisticsPending));
    }

    [Fact]
    public async Task PreparationFailureDoesNotCaptureSourceBoundaryOrGenerateDetails()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.Initialized = false;
        fixture.Operations.PreparationSuccess = false;
        await fixture.Service.EnqueueAsync();
        Assert.DoesNotContain("GetSourceUpperAsync", fixture.Methods);
        Assert.DoesNotContain("CountSourceAsync", fixture.Methods);
        Assert.Equal(0, fixture.SourceReads);
        Assert.Empty(fixture.Dispatcher.Sent);
    }

    [Fact]
    public async Task PausedCallbackParksWithoutConsumingBusinessAttempt()
    {
        var fixture = new Fixture(0, 1);
        fixture.Task.Status = 21;
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(0, fixture.Detail.AttemptCount);
        Assert.Equal(0, fixture.Operations.Executions);
        Assert.Contains("UnDequeueAsync", fixture.Methods);
    }

    [Theory]
    [InlineData("AcquirePushBatchAsync")]
    [InlineData("CreateDetailsAsync")]
    [InlineData("EnqueueSuccessBatchAsync")]
    public async Task LostParentLeaseStopsTheNextBatchPhase(string lossPoint)
    {
        var fixture = new Fixture(0, lossPoint == "CreateDetailsAsync" ? 0 : 3);
        if (lossPoint != "CreateDetailsAsync") fixture.Task.ScanCompleted = true;
        fixture.AfterCommit = method => { if (method == lossPoint) fixture.ParentLeaseValid = false; };
        await fixture.Service.EnqueueAsync();
        Assert.Equal(1, fixture.Commits.Count(x => x == lossPoint));
        Assert.DoesNotContain("SaveScanAsync", fixture.Commits);
        if (lossPoint != "EnqueueSuccessBatchAsync") Assert.Empty(fixture.Dispatcher.Sent);
        if (lossPoint == "CreateDetailsAsync")
        {
            Assert.Equal(100, fixture.Details.Count);
            Assert.DoesNotContain("AcquirePushBatchAsync", fixture.Methods);
            Assert.Equal(0, fixture.Task.ScanCursor);
        }
        if (lossPoint == "EnqueueSuccessBatchAsync")
        {
            Assert.Equal(3, fixture.Details.Values.Count(d => d.IsLocked));
            Assert.DoesNotContain(fixture.Details.Values, d => d.PushLease != null);
        }
    }

    [Fact]
    public async Task LostLeaseInsidePreparationPreventsRemoteAndBoundaryWrites()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.Initialized = false;
        fixture.Task.SourceBoundaryCaptured = false;
        fixture.Operations.BeforePrepare = () => fixture.ParentLeaseValid = false;
        await fixture.Service.EnqueueAsync();
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.DoesNotContain("GetSourceUpperAsync", fixture.Methods);
        Assert.DoesNotContain("CaptureSourceBoundaryAsync", fixture.Commits);
        Assert.Empty(fixture.Details);
    }

    [Fact]
    public async Task LostLeaseAfterRemotePreventsSettlement()
    {
        var fixture = new Fixture(0, 1);
        fixture.Operations.AfterRemote = () => { fixture.ProcessLeaseValid = false; return Task.CompletedTask; };
        Assert.NotEqual(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, fixture.Operations.Executions);
        Assert.Equal(ProcessState.Processing, fixture.Detail.ProcessState);
        Assert.DoesNotContain("SettleAsync", fixture.Commits);
    }

    [Fact]
    public async Task DueRetryWithPendingReceiptAcknowledgesCallbackWithoutExecutingAgain()
    {
        var fixture = new Fixture(0, 1);
        fixture.Operations.ExecuteResult = new ResponseModel { Code = -1, Message = "business failure" };
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        var due = fixture.Detail.NextRetryTime.Value;
        fixture.Now = due.AddSeconds(1);
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, fixture.Detail.AttemptCount);
        Assert.Equal(1, fixture.Operations.Executions);
        Assert.Equal("Retry", fixture.Detail.Outcome);
        Assert.True(fixture.Detail.StatisticsPending);
        Assert.Equal(due, fixture.Detail.NextRetryTime);
        Assert.Single(fixture.Detail.PendingStatistics.Where(r => r.Retry == 1));
    }

    [Fact]
    public async Task RetryCommittedBeforeLogFailureStillConfirmsAndDoesNotRepeatRemote()
    {
        var fixture = new Fixture(0, 1);
        fixture.Operations.ExecuteResult = new ResponseModel { Code = -1, Message = "business failure" };
        fixture.Operations.BeforeLog = () => throw new InvalidOperationException("log unavailable");
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal("Retry", fixture.Detail.Outcome);
        Assert.True(fixture.Detail.StatisticsPending);
        Assert.Equal(1, fixture.Detail.AttemptCount);
        Assert.Single(fixture.Detail.PendingStatistics.Where(r => r.Retry == 1));
        fixture.Now = fixture.Detail.NextRetryTime.Value.AddSeconds(1);
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, fixture.Operations.Executions);
        Assert.Equal(1, fixture.Detail.AttemptCount);
        Assert.Single(fixture.Commits.Where(x => x == "SettleAsync"));
    }

    [Fact]
    public async Task BusinessRetryBackoffConsumesFourAttemptsAndThenFails()
    {
        var fixture = new Fixture(0, 1);
        fixture.Operations.ExecuteResult = new ResponseModel { Code = -1, Message = "business failure" };
        for (var attempt = 1; attempt <= 4; attempt++)
        {
            var started = fixture.Now;
            Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
            Assert.Equal(attempt, fixture.Detail.AttemptCount);
            Assert.Equal(attempt <= 3 ? "Retry" : "Failed", fixture.Detail.Outcome);
            if (attempt <= 3)
            {
                Assert.Equal(started.AddMinutes(Math.Pow(2, attempt)), fixture.Detail.NextRetryTime);
                await fixture.Service.MaintainAsync();
                Assert.False(fixture.Detail.StatisticsPending);
                fixture.Now = fixture.Detail.NextRetryTime.Value.AddSeconds(2);
            }
        }
        Assert.Equal(ProcessState.Fail, fixture.Detail.ProcessState);
        Assert.Equal(3, fixture.Detail.RetryCount);
        Assert.Equal(4, fixture.Operations.Executions);
        await fixture.Service.MaintainAsync();
        Assert.Equal(3, fixture.Task.RetryCount);
        Assert.Equal(4, fixture.Task.FailureAttemptCount);
        Assert.Equal(1, fixture.Task.FailCount);
    }

    [Theory]
    [InlineData(1, "Success")]
    [InlineData(1, "Skipped")]
    [InlineData(2, null)]
    public async Task SettlementDistinguishesSuccessSkipAndBusyWithoutBusinessFailure(int code, string outcome)
    {
        var fixture = new Fixture(0, 1);
        fixture.Operations.ExecuteResult = new ResponseModel { Code = code, Message = outcome };
        await fixture.Service.DequeueAsync(1);
        Assert.Equal(outcome, fixture.Detail.Outcome);
        Assert.Equal(0, fixture.Detail.RetryCount);
        Assert.DoesNotContain(fixture.Detail.PendingStatistics, r => r.Fail != 0 || r.Retry != 0);
        if (code == 2)
        {
            Assert.Equal(ProcessState.NotProcess, fixture.Detail.ProcessState);
            Assert.Equal(fixture.Now.AddSeconds(10), fixture.Detail.NextRetryTime);
            Assert.Equal(0, fixture.Detail.AttemptCount);
            Assert.Equal(0, fixture.Operations.Executions);
            Assert.DoesNotContain("BeginAttemptAsync", fixture.Methods);
        }
        else Assert.Equal(ProcessState.Success, fixture.Detail.ProcessState);
        await fixture.Service.MaintainAsync();
        Assert.Equal(outcome == "Success" ? 1 : 0, fixture.Task.SuccessCount);
        Assert.Equal(outcome == "Skipped" ? 1 : 0, fixture.Task.SkippedCount);
    }

    [Theory]
    [InlineData("pre")]
    [InlineData("post")]
    public async Task SettlementInterruptionUsesPersistedSnapshotToChooseRetryOrConfirm(string stage)
    {
        var fixture = new Fixture(0, 1);
        fixture.Inject("SettleAsync", stage);
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(stage == "pre" ? "Retry" : "Success", fixture.Detail.Outcome);
        Assert.Equal(1, fixture.Detail.AttemptCount);
        Assert.Equal(1, fixture.Operations.Executions);
        Assert.Single(fixture.Detail.PendingStatistics.Where(r => r.Success + r.Retry == 1));
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(1, fixture.Operations.Executions);
    }

    [Theory]
    [InlineData("PrepareStatisticsAsync", "pre")]
    [InlineData("PrepareStatisticsAsync", "post")]
    [InlineData("ApplyStatisticsAsync", "pre")]
    [InlineData("ApplyStatisticsAsync", "post")]
    [InlineData("AcknowledgeStatisticsAsync", "pre")]
    [InlineData("AcknowledgeStatisticsAsync", "post")]
    [InlineData("ClearStatisticsAsync", "pre")]
    [InlineData("ClearStatisticsAsync", "post")]
    public async Task StatisticsSagaRecoversEveryPreAndPostCommitInterruption(string method, string stage)
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, 3));
        fixture.Inject(method, stage);
        await fixture.Service.MaintainAsync();
        var applied = method == "AcknowledgeStatisticsAsync" || method == "ClearStatisticsAsync" || (method == "ApplyStatisticsAsync" && stage == "post");
        Assert.Equal(applied ? 3 : 0, fixture.Task.GeneratedCount);
        Assert.Equal(method == "ClearStatisticsAsync" && stage == "post" || method == "PrepareStatisticsAsync" && stage == "pre", fixture.Task.StatisticsBatch == null);
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal(3, fixture.Task.GeneratedCount);
        Assert.Equal(1, fixture.StatisticApplications);
        Assert.Empty(fixture.Details[7].PendingStatistics);
    }

    [Fact]
    public async Task PartialAckRetainsBatchAndOnlyRemovesExactReceipts()
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, 3));
        fixture.PartialAckAfter = 1;
        fixture.AfterCommit = method =>
        {
            if (method != "ApplyStatisticsAsync") return;
            fixture.Details[7].PendingStatistics.Add(new AliPayCardUpgradeStatistics { ID = "7:4", Sequence = 4, Success = 1 });
            fixture.Details[7].ReceiptSequence = 4;
        };
        await fixture.Service.MaintainAsync();
        Assert.True(fixture.Task.StatisticsBatch.Applied);
        Assert.Equal(new[] { "7:2", "7:3", "7:4" }, fixture.Details[7].PendingStatistics.Select(r => r.ID));
        Assert.DoesNotContain("ClearStatisticsAsync", fixture.Methods);
        fixture.AfterCommit = null;
        fixture.Advance();
        await fixture.Service.MaintainAsync(2);
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal("7:4", Assert.Single(fixture.Details[7].PendingStatistics).ID);
        Assert.True(fixture.Details[7].StatisticsPending);
        Assert.Equal(1, fixture.StatisticApplications);
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(3, fixture.Task.GeneratedCount);
        Assert.Equal(1, fixture.Task.SuccessCount);
        Assert.False(fixture.Details[7].StatisticsPending);
    }

    [Fact]
    public async Task OldHundredReceiptBatchAcknowledgesOneAtATimeWithoutReapplying()
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, 100));
        fixture.Inject("AcknowledgeStatisticsAsync", "pre");
        await fixture.Service.MaintainAsync(100);
        for (var i = 1; i <= 100; i++)
        {
            fixture.Advance();
            var acknowledged = fixture.Acknowledged;
            await fixture.Service.MaintainAsync(1);
            Assert.Equal(acknowledged + 1, fixture.Acknowledged);
            Assert.Equal(100 - i, fixture.Details[7].PendingStatistics.Count);
            Assert.Equal(1, fixture.StatisticApplications);
            if (i < 100) Assert.NotNull(fixture.Task.StatisticsBatch);
        }
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal(100, fixture.Task.GeneratedCount);
        Assert.Single(fixture.Methods.Where(x => x == "GetStatisticsAsync"));
        Assert.Equal(0, fixture.Operations.Compensations);
        Assert.All(fixture.AckLimits.Skip(1), limit => Assert.Equal(1, limit));
    }

    [Fact]
    public async Task CountFailureKeepsCapturedUpperBoundaryAcrossEnqueueAndMaintenance()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.Initialized = false;
        fixture.Task.SourceBoundaryCaptured = false;
        fixture.SourceUpper = 1002;
        fixture.Inject("CountSourceAsync", "pre");
        await fixture.Service.EnqueueAsync();
        Assert.True(fixture.Task.SourceBoundaryCaptured);
        Assert.False(fixture.Task.Initialized);
        Assert.Equal(1002, fixture.Task.SourceUpperID);
        Assert.Empty(fixture.Details);
        fixture.SourceUpper = 10000;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.True(fixture.Task.Initialized);
        Assert.Equal(1002, fixture.Task.SourceUpperID);
        Assert.Equal(3, fixture.Task.InitialTotalCount);
        Assert.Single(fixture.Methods.Where(x => x == "GetSourceUpperAsync"));
        Assert.Equal(new[] { 1002L }, fixture.CountBoundaries);
        fixture.Advance();
        await fixture.Service.EnqueueAsync();
        Assert.Equal(new[] { 1000L, 1001L, 1002L }, fixture.Details.Values.Select(d => d.MallCardSNSID).OrderBy(x => x));
        Assert.Single(fixture.CountBoundaries);
    }

    [Theory]
    [InlineData("ReserveSourceBatchAsync", "pre", 0, 2)]
    [InlineData("ReserveSourceBatchAsync", "post", 0, 1)]
    [InlineData("CreateDetailsAsync", "pre", 0, 1)]
    [InlineData("CreateDetailsAsync", "post", 3, 1)]
    public async Task SourceGenerationReentersPersistedBatchAfterPreOrPostCommitCrash(string method, string stage, int committed, int reads)
    {
        var fixture = new Fixture(0, 0);
        fixture.SourceNewCards.RemoveAll(c => c.ID > 1002);
        fixture.Inject(method, stage);
        await fixture.Service.EnqueueAsync();
        Assert.Equal(committed, fixture.Details.Count);
        Assert.Equal(0, fixture.Task.ScanCursor);
        Assert.Empty(fixture.Dispatcher.Sent);
        if (method != "ReserveSourceBatchAsync" || stage == "post")
        {
            Assert.Equal(3, fixture.Task.SourceBatch.Count);
            fixture.SourceNewCards.Clear();
            fixture.SourceNewCards.Add(fixture.SourceCard(9000));
        }
        fixture.Advance();
        await fixture.Service.EnqueueAsync(3);
        if (committed == 3)
        {
            fixture.Advance();
            await fixture.Service.EnqueueAsync(3);
        }
        Assert.Equal(reads, fixture.SourceReads);
        Assert.Equal(3, fixture.Details.Count);
        Assert.Equal(new[] { 1000L, 1001L, 1002L }, fixture.Details.Values.Select(d => d.MallCardSNSID).OrderBy(x => x));
        Assert.Equal(1002, fixture.Task.ScanCursor);
        Assert.Empty(fixture.Task.SourceBatch);
        Assert.All(fixture.Details.Values, d => Assert.Single(d.PendingStatistics.Where(r => r.Generated == 1)));
        Assert.All(fixture.Dispatcher.Sent, d => Assert.NotEqual(d.ID, d.MallCardSNSID));
    }

    [Theory]
    [InlineData("pre")]
    [InlineData("post")]
    public async Task ScanCommitCrashPreservesGeneratedRowsAndRecoversUndeliveredReservations(string stage)
    {
        var fixture = new Fixture(0, 0);
        fixture.SourceNewCards.RemoveAll(c => c.ID > 1002);
        fixture.Inject("SaveScanAsync", stage);
        await fixture.Service.EnqueueAsync();
        Assert.Equal(3, fixture.Details.Count);
        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.Equal(stage == "pre" ? 0 : 1002, fixture.Task.ScanCursor);
        Assert.Equal(stage == "pre" ? 3 : 0, fixture.Task.SourceBatch.Count);
        fixture.Advance(16);
        await fixture.Service.MaintainAsync();
        fixture.Advance();
        await fixture.Service.EnqueueAsync();
        Assert.Equal(3, fixture.Details.Count);
        Assert.Equal(3, fixture.Dispatcher.Sent.Count);
        Assert.Equal(1002, fixture.Task.ScanCursor);
        Assert.Empty(fixture.Task.SourceBatch);
        Assert.All(fixture.Details.Values, d => Assert.Single(d.PendingStatistics.Where(r => r.Pushed == 1)));
    }

    [Fact]
    public async Task ScanOnlyPullsTheGeneratedPrefixOfReservedBatch()
    {
        var fixture = new Fixture(0, 0);
        fixture.SourceNewCards.RemoveAll(c => c.ID > 1002);
        fixture.PartialGenerationAfter = 1;
        await fixture.Service.EnqueueAsync();
        Assert.Single(fixture.Details);
        Assert.Equal(3, fixture.Task.SourceBatch.Count);
        fixture.PartialGenerationAfter = 0;
        fixture.Advance();
        await fixture.Service.EnqueueAsync(2);
        Assert.Equal(1001, fixture.Task.ScanCursor);
        Assert.Equal(1002, Assert.Single(fixture.Task.SourceBatch).ID);
        Assert.Equal(2, fixture.Details.Count);
        Assert.Equal(1, fixture.SourceReads);
    }

    [Fact]
    public async Task StoreReadsAndReservedSourceBatchesAreIndependentSnapshots()
    {
        var fixture = new Fixture(0, 1);
        var acquired = await fixture.Store.AcquireTaskAsync(5, "owner", fixture.Now, fixture.Now.AddMinutes(15));
        acquired.Status = 22;
        acquired.SourceBatch.Add(fixture.SourceCard(9999));
        Assert.Equal(20, fixture.Task.Status);
        Assert.Empty(fixture.Task.SourceBatch);
        var page = new List<MallCardSNS> { fixture.SourceCard(1000) };
        Assert.True(await fixture.Store.ReserveSourceBatchAsync(5, "owner", 0, page, fixture.Now));
        page[0].RefID = "mutated";
        var snapshot = await fixture.Store.GetTaskAsync(5);
        Assert.Equal("card1000", snapshot.SourceBatch[0].RefID);
        snapshot.SourceBatch.Clear();
        Assert.Single(fixture.Task.SourceBatch);
        var detail = await fixture.Store.GetDetailAsync(1);
        detail.PendingStatistics.Clear();
        Assert.Single(fixture.Detail.PendingStatistics);
        Assert.Null(await fixture.Store.GetTaskAsync(999));
        Assert.Null(await fixture.Store.GetDetailAsync(999));
    }

    [Fact]
    public async Task StaleParentTokenCannotCaptureReserveOrAcknowledgeUsingNewOwner()
    {
        var fixture = new Fixture(0, 1);
        await fixture.Store.AcquireTaskAsync(5, "old", fixture.Now, fixture.Now.AddMinutes(1));
        fixture.Advance(2);
        await fixture.Store.AcquireTaskAsync(5, "new", fixture.Now, fixture.Now.AddMinutes(15));
        fixture.Task.Initialized = false;
        fixture.Task.SourceBoundaryCaptured = false;
        Assert.False(await fixture.Store.CaptureSourceBoundaryAsync(5, "old", 5000, fixture.Now));
        fixture.Task.Initialized = true;
        Assert.False(await fixture.Store.ReserveSourceBatchAsync(5, "old", 0, new List<MallCardSNS> { fixture.SourceCard(1000) }, fixture.Now));
        Assert.Empty(await fixture.Store.AcquirePushBatchAsync(5, new long[] { 1 }, "old", fixture.Now, fixture.Now.AddMinutes(15)));
        var batch = new AliPayCardUpgradeStatisticsBatch { ID = "batch", Receipts = Fixture.Clone(fixture.Detail.PendingStatistics) };
        Assert.True(await fixture.Store.PrepareStatisticsAsync(5, "new", batch, fixture.Now));
        batch.Receipts.Clear();
        Assert.Single(fixture.Task.StatisticsBatch.Receipts);
        Assert.True(await fixture.Store.ApplyStatisticsAsync(5, "new", "batch", fixture.Now));
        var saved = Fixture.Clone(fixture.Task.StatisticsBatch);
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await fixture.Store.AcknowledgeStatisticsAsync(saved, "old", 1, fixture.Now));
        Assert.Single(fixture.Detail.PendingStatistics);
        Assert.False(await fixture.Store.ClearStatisticsAsync(5, "new", "batch", fixture.Now));
        Assert.True(await fixture.Store.AcknowledgeStatisticsAsync(saved, "new", 1, fixture.Now));
        Assert.True(await fixture.Store.ClearStatisticsAsync(5, "new", "batch", fixture.Now));
    }

    [Fact]
    public async Task StaleReceiptSnapshotCannotOverwriteFastCallback()
    {
        var fixture = new Fixture(0, 1);
        await fixture.Store.AcquireTaskAsync(5, "push", fixture.Now, fixture.Now.AddMinutes(15));
        var pushed = await fixture.Store.AcquirePushBatchAsync(5, new long[] { 1 }, "push", fixture.Now, fixture.Now.AddMinutes(15));
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(0, await fixture.Store.EnqueueSuccessBatchAsync(pushed, "push", fixture.Now));
        Assert.Equal(0, await fixture.Store.EnqueueFailBatchAsync(pushed, "push", "late", fixture.Now));
        Assert.Equal(ProcessState.Success, fixture.Detail.ProcessState);
        Assert.Null(fixture.Detail.LastPushError);
        Assert.Single(fixture.Detail.PendingStatistics.Where(r => r.Pushed == 1));
    }

    [Fact]
    public async Task ReservedSourceGuardRejectsWrongTypeStatusMallAndIdentity()
    {
        var fixture = new Fixture(0, 0);
        var parent = await fixture.Store.AcquireTaskAsync(5, "owner", fixture.Now, fixture.Now.AddMinutes(15));
        var invalid = fixture.SourceCard(1000);
        invalid.SNSType = default;
        await Assert.ThrowsAsync<ArgumentException>(async () => await fixture.Store.ReserveSourceBatchAsync(5, "owner", 0, new List<MallCardSNS> { invalid }, fixture.Now));
        invalid = fixture.SourceCard(1000);
        invalid.Status = (Mc.Mall.Enum.Status)int.MaxValue;
        await Assert.ThrowsAsync<ArgumentException>(async () => await fixture.Store.ReserveSourceBatchAsync(5, "owner", 0, new List<MallCardSNS> { invalid }, fixture.Now));
        Assert.False(await fixture.Store.ReserveSourceBatchAsync(5, "owner", 0, new List<MallCardSNS> { fixture.SourceCard(1000, 10002) }, fixture.Now));
        Assert.True(await fixture.Store.ReserveSourceBatchAsync(5, "owner", 0, new List<MallCardSNS> { fixture.SourceCard(1000) }, fixture.Now));
        var changed = fixture.SourceCard(1000);
        changed.UserID++;
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Store.CreateDetailsAsync(parent, new[] { changed }, fixture.Now));
        Assert.Empty(fixture.Details);
        Assert.False(await fixture.Store.SaveScanAsync(5, "owner", 0, 1000, false, fixture.Now));
        Assert.Single(fixture.Task.SourceBatch);
        Assert.Single(await fixture.Store.CreateDetailsAsync(parent, new[] { fixture.SourceCard(1000) }, fixture.Now));
        Assert.True(await fixture.Store.SaveScanAsync(5, "owner", 0, 1000, false, fixture.Now));
        Assert.Empty(fixture.Task.SourceBatch);
    }

    [Fact]
    public async Task ConfigurationCasCommittedBeforeParentCrashIsReconciledFromStoredFact()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        fixture.Inject("SetTaskStatusAsync", "pre", 2);
        await fixture.Service.MaintainAsync();
        Assert.Equal(31, fixture.ConfigVersion);
        Assert.Equal(30, fixture.ConfigStatus);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal((int)AliPayCardUpgradeStep.ApplyingVersion, fixture.Task.CurrentStep);
        var preparations = fixture.Operations.Preparations;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(preparations, fixture.Operations.Preparations);
        Assert.DoesNotContain(fixture.StatusWrites.Take(fixture.StatusWrites.Count - 1), status => status == 30);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task FailedConfigurationProjectionReattemptsWithParentStatusPreserved(int status)
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.Status = status;
        fixture.ConfigSuccess = false;
        await fixture.Service.MaintainAsync();
        Assert.Equal(status, fixture.Task.Status);
        Assert.Equal(20, fixture.ConfigStatus);
        fixture.ConfigSuccess = true;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(status, fixture.ConfigStatus);
        Assert.Equal(status, fixture.Task.Status);
        Assert.Empty(fixture.StatusWrites);
    }

    [Theory]
    [InlineData(21, 2)]
    [InlineData(20, 5)]
    public async Task PausedOrApplyingVersionCallbackParksWithoutAttempt(int status, int step)
    {
        var fixture = new Fixture(0, 1);
        fixture.Task.Status = status;
        fixture.Task.CurrentStep = step;
        Assert.Equal(1, (await fixture.Service.DequeueAsync(1)).Code);
        Assert.Equal(0, fixture.Detail.AttemptCount);
        Assert.Equal(0, fixture.Operations.Executions);
        Assert.Equal(ProcessState.NotProcess, fixture.Detail.ProcessState);
        Assert.Null(fixture.Detail.ProcessLease);
    }

    [Fact]
    public async Task CompensationUsesIndependentLimitedEndpoint()
    {
        var fixture = new Fixture(0, 0);
        await fixture.Service.MaintainAsync(1);
        Assert.Equal(0, fixture.Operations.Compensations);
        Assert.NotEqual(1, (await fixture.Service.CompensateAsync(0)).Code);
        Assert.NotEqual(1, (await fixture.Service.CompensateAsync(501)).Code);
        Assert.Equal(1, (await fixture.Service.CompensateAsync()).Code);
        Assert.Equal(100, fixture.Operations.CompensationLimit);
        Assert.Equal(1, (await fixture.Service.CompensateAsync(1)).Code);
        Assert.Equal(1, fixture.Operations.CompensationLimit);
        Assert.Equal(2, fixture.Operations.Compensations);
    }

    [Fact]
    public void MapDeliveryDoesNotConfirmDuplicateOrMissingIds()
    {
        var result = Map(new[] { 10L, 20L }, TSPSendResult<long>.Ok(Request(10)), TSPSendResult<long>.Ok(Request(10)));
        Assert.Empty(result.Succeeded);
        Assert.Empty(result.Failed);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void MapDeliveryConfirmsKnownIdButNeverSubstitutesUnknownIdForMissing()
    {
        var result = Map(new[] { 10L, 20L }, TSPSendResult<long>.Ok(Request(10)), TSPSendResult<long>.Ok(Request(99)));
        Assert.Equal(new[] { 10L }, result.Succeeded);
        Assert.Empty(result.Failed);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void MapDeliveryTreatsNullRequestAndNullRowAsUnknown()
    {
        var aggregate = TSPAggregateSendResult<long>.Of(new List<TSPSendResult<long>> { TSPSendResult<long>.Ok(null) });
        // SDK构造函数会读取每行IsSuccess，因此在构造后注入异常null行。
        aggregate.Results.Add(null);
        var result = AliPayCardUpgradeDispatcher.MapDelivery(new[]
        {
            new AliPayCardUpgradeDetail { ID = 10, MallID = 10001 },
            new AliPayCardUpgradeDetail { ID = 20, MallID = 10001 }
        }, aggregate);
        Assert.Empty(result.Succeeded);
        Assert.Empty(result.Failed);
        Assert.NotNull(result.Error);
        var missing = AliPayCardUpgradeDispatcher.MapDelivery(new[] { new AliPayCardUpgradeDetail { ID = 10, MallID = 10001 } }, null);
        Assert.Empty(missing.Succeeded);
        Assert.NotNull(missing.Error);
    }

    [Theory]
    [InlineData(10002, "/AliPayCardUpgrade/Dequeue")]
    [InlineData(10001, "/wrong-route")]
    public void MapDeliveryRequiresMatchingMallAndRoute(long mall, string route)
    {
        var request = Request(10); request.MallID = mall; request.RouteUrl = route;
        var result = Map(new[] { 10L, 20L }, TSPSendResult<long>.Ok(request), TSPSendResult<long>.Ok(Request(20)));
        Assert.Equal(new[] { 20L }, result.Succeeded);
        Assert.Empty(result.Failed);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void MapDeliveryPreservesOnlyUnambiguousSuccessAndFailureInMixedPartialResults()
    {
        var result = Map(new[] { 10L, 20L, 30L, 40L }, TSPSendResult<long>.Ok(Request(10)),
            TSPSendResult<long>.Bad(Request(20)), TSPSendResult<long>.Ok(Request(30)),
            TSPSendResult<long>.Bad(Request(30)), TSPSendResult<long>.Ok(Request(99)));
        Assert.Equal(new[] { 10L }, result.Succeeded);
        Assert.Equal(new[] { 20L }, result.Failed);
        Assert.NotNull(result.Error);
        var complete = Map(new[] { 10L, 20L }, TSPSendResult<long>.Ok(Request(10)), TSPSendResult<long>.Bad(Request(20)));
        Assert.Equal(new[] { 10L }, complete.Succeeded);
        Assert.Equal(new[] { 20L }, complete.Failed);
        Assert.Null(complete.Error);
    }

    private static StagingRequestInt64 Request(long id) => new() { AppID = "test-app", Data = id,
        MallID = 10001, RouteUrl = "/AliPayCardUpgrade/Dequeue" };
    private static AliPayCardUpgradeDeliveryResult Map(long[] ids, params TSPSendResult<long>[] rows) =>
        AliPayCardUpgradeDispatcher.MapDelivery(ids.Select(id => new AliPayCardUpgradeDetail { ID = id, MallID = 10001 }).ToList(),
            TSPAggregateSendResult<long>.Of(rows.ToList()));
    private static AliPayCardUpgradeDetail StatisticsDetail(long id, int count) => new() { ID = id, TaskID = 5,
        PendingStatistics = Enumerable.Range(1, count).Select(i => new AliPayCardUpgradeStatistics { ID = $"{id}:{i}", Sequence = i, Generated = 1 }).ToList() };

    [Theory]
    [InlineData("GetBacklogAsync", "GetUnsentAsync")]
    [InlineData("GetUnsentAsync", "GetSourcePageAsync")]
    [InlineData("GetSourcePageAsync", "ReserveSourceBatchAsync")]
    public async Task EnqueueDeadlineStopsTheNextPhase(string slowRead, string nextPhase)
    {
        var fixture = new Fixture(0, 0);
        fixture.AfterCall = method => { if (method == slowRead) fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.EnqueueAsync();
        Assert.Contains(slowRead, fixture.Methods);
        Assert.DoesNotContain(nextPhase, fixture.Methods);
        Assert.Empty(fixture.Details);
        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.Null(fixture.Task.DispatchLease);
    }

    [Theory]
    [InlineData("GetSourceUpperAsync", "CaptureSourceBoundaryAsync")]
    [InlineData("CountSourceAsync", "InitializeAsync")]
    public async Task InitializationDeadlineStopsBoundaryOrInitializationCommit(string slowRead, string nextWrite)
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.Initialized = false;
        fixture.Task.SourceBoundaryCaptured = false;
        fixture.AfterCall = method => { if (method == slowRead) fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.EnqueueAsync();
        Assert.Contains(slowRead, fixture.Methods);
        Assert.DoesNotContain(nextWrite, fixture.Methods);
        Assert.False(fixture.Task.Initialized);
        Assert.Equal(slowRead == "CountSourceAsync", fixture.Task.SourceBoundaryCaptured);
        Assert.Empty(fixture.Details);
    }

    [Fact]
    public async Task DeadlineReachedDuringRenewPreventsTheFollowingConfigWrite()
    {
        var fixture = new Fixture(0, 1);
        fixture.AfterCall = method => { if (method == "RenewTaskAsync") fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.EnqueueAsync();
        Assert.DoesNotContain("SynchronizeConfigAsync", fixture.Methods);
        Assert.DoesNotContain("AcquirePushBatchAsync", fixture.Methods);
        Assert.Empty(fixture.Dispatcher.Sent);
    }

    [Theory]
    [InlineData("AcquirePushBatchAsync")]
    [InlineData("CreateDetailsAsync")]
    public async Task DeadlineStopsNextBatchPhaseAndRetainsCommittedReservations(string phase)
    {
        var fixture = new Fixture(0, phase == "AcquirePushBatchAsync" ? 3 : 0);
        fixture.Task.ScanCompleted = phase == "AcquirePushBatchAsync";
        fixture.AfterCommit = method => { if (method == phase) fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.EnqueueAsync();
        Assert.Single(fixture.Commits.Where(x => x == phase));
        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.DoesNotContain("SaveScanAsync", fixture.Commits);
        if (phase == "CreateDetailsAsync")
        {
            Assert.Equal(100, fixture.Details.Count);
            Assert.NotEmpty(fixture.Task.SourceBatch);
            Assert.DoesNotContain("AcquirePushBatchAsync", fixture.Methods);
        }
        else Assert.Equal(3, fixture.Details.Values.Count(d => d.PushLease != null));
    }

    [Fact]
    public async Task SendFinishingAfterDeadlineStillConfirmsExistingEffectsButStartsNoOtherMall()
    {
        var fixture = new Fixture(0, 3) { EmptySource = true };
        fixture.AddTask(6, 10002, 3, 200);
        fixture.Dispatcher.DuringSend = details =>
        {
            fixture.Now = fixture.Now.AddSeconds(45);
            return Task.FromResult(new AliPayCardUpgradeDeliveryResult { Succeeded = details.Select(d => d.ID).ToList() });
        };
        await fixture.Service.EnqueueAsync(100);
        Assert.Equal(3, fixture.Dispatcher.Sent.Count);
        Assert.Single(fixture.Commits.Where(x => x == "EnqueueSuccessBatchAsync"));
        Assert.Single(fixture.Methods.Where(x => x == "AcquireTaskAsync"));
        Assert.All(fixture.Details.Values.Where(d => d.TaskID == 5), d =>
        {
            Assert.True(d.IsLocked);
            Assert.NotNull(d.FirstDeliveredAt);
            Assert.Single(d.PendingStatistics.Where(r => r.Pushed == 1));
        });
        Assert.All(fixture.Details.Values.Where(d => d.TaskID == 6), d => Assert.Null(d.PushLease));
    }

    [Fact]
    public async Task MaintenanceDeadlineAfterConfigurationStartsNoRecoveryStatisticsOrFinish()
    {
        var fixture = new Fixture(3, 0);
        fixture.Advance(31);
        fixture.AfterCall = method => { if (method == "SynchronizeConfigAsync") fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.MaintainAsync();
        Assert.DoesNotContain("RecoverAsync", fixture.Methods);
        Assert.DoesNotContain("GetStatisticsAsync", fixture.Methods);
        Assert.DoesNotContain("AdvancePushCursorAsync", fixture.Methods);
        Assert.All(fixture.Details.Values, d => Assert.True(d.IsLocked));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MaintenanceRecoverStopsPerItemForDeadlineOrLostLease(bool loseLease)
    {
        var fixture = new Fixture(3, 0);
        fixture.Advance(31);
        fixture.AfterCommit = method =>
        {
            if (method != "RecoverItem") return;
            if (loseLease) fixture.ParentLeaseValid = false;
            else fixture.Now = fixture.Now.AddSeconds(45);
        };
        await fixture.Service.MaintainAsync();
        Assert.Single(fixture.Commits.Where(x => x == "RecoverAsync"));
        Assert.Equal(2, fixture.Details.Values.Count(d => d.IsLocked));
        Assert.DoesNotContain("GetStatisticsAsync", fixture.Methods);
        fixture.AfterCommit = null;
        fixture.ParentLeaseValid = true;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.All(fixture.Details.Values, d => Assert.False(d.IsLocked));
        Assert.Equal(3, fixture.Commits.Count(x => x == "RecoverAsync"));
    }

    [Fact]
    public async Task RecoverCanContinueFalseLeavesAllExpiredRowsUntouched()
    {
        var fixture = new Fixture(3, 0);
        fixture.Advance(31);
        await fixture.Store.AcquireTaskAsync(5, "owner", fixture.Now, fixture.Now.AddMinutes(15));
        Assert.Equal(0, await fixture.Store.RecoverAsync(5, "owner", fixture.Now, 100, () => Task.FromResult(false)));
        Assert.All(fixture.Details.Values, d => Assert.True(d.IsLocked));
        Assert.DoesNotContain("RecoverAsync", fixture.Commits);
    }

    [Fact]
    public async Task FinishPreparationDeadlineDoesNotCallRemoteOrCompleteParent()
    {
        var fixture = new Fixture(0, 0);
        fixture.Task.ScanCompleted = true;
        fixture.Operations.BeforePrepare = () => fixture.Now = fixture.Now.AddSeconds(45);
        await fixture.Service.MaintainAsync();
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.Empty(fixture.StatusWrites);
    }

    [Theory]
    [InlineData("GetStatisticsAsync", "PrepareStatisticsAsync")]
    [InlineData("PrepareStatisticsAsync", "ApplyStatisticsAsync")]
    [InlineData("ApplyStatisticsAsync", "AcknowledgeStatisticsAsync")]
    public async Task StatisticsDeadlineRetainsCheckpointForTheNextMaintenance(string phase, string nextPhase)
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, 3));
        fixture.AfterCall = method => { if (method == phase) fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.MaintainAsync();
        Assert.Contains(phase, fixture.Methods);
        Assert.DoesNotContain(nextPhase, fixture.Methods);
        Assert.Equal(phase == "ApplyStatisticsAsync" ? 3 : 0, fixture.Task.GeneratedCount);
        Assert.Equal(3, fixture.Details[7].PendingStatistics.Count);
        fixture.AfterCall = null;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal(3, fixture.Task.GeneratedCount);
        Assert.Equal(1, fixture.StatisticApplications);
        Assert.Empty(fixture.Details[7].PendingStatistics);
    }

    [Fact]
    public async Task CompletedStatisticsAckMayClearAfterDeadlineButStartsNoFurtherPhase()
    {
        var fixture = new Fixture(0, 0);
        fixture.AddStatistics(StatisticsDetail(7, 3));
        fixture.AfterCall = method => { if (method == "AcknowledgeStatisticsAsync") fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.MaintainAsync();
        Assert.Contains("ClearStatisticsAsync", fixture.Commits);
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Empty(fixture.Details[7].PendingStatistics);
        Assert.DoesNotContain("AdvancePushCursorAsync", fixture.Methods);
        Assert.Empty(fixture.StatusWrites);
        Assert.Equal(3, fixture.Task.GeneratedCount);
    }

    [Theory]
    [InlineData("pre")]
    [InlineData("post")]
    public async Task RetryReservationInterruptionExposesOnlyTheCommittedBatch(string stage)
    {
        var fixture = new Fixture(0, 0);
        fixture.SeedFailures(2);
        await fixture.Store.AcquireTaskAsync(5, "owner", fixture.Now, fixture.Now.AddMinutes(15));
        fixture.Inject("ReserveRetryBatchAsync", stage);
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await fixture.Store.ReserveRetryBatchAsync(5, "owner", new List<long> { 1, 2 }, fixture.Now));
        Assert.Equal(stage == "pre", fixture.Task.RetryBatchID == null);
        Assert.Equal(stage == "pre" ? 0 : 2, fixture.Task.RetryBatch.Count);
        await fixture.Store.ReleaseTaskAsync(5, "owner", fixture.Now);
        for (var i = 0; i < 4; i++) { fixture.Advance(); await fixture.Service.MaintainAsync(); }
        Assert.Null(fixture.Task.RetryBatchID);
        Assert.Equal(stage == "pre" ? 22 : 20, fixture.Task.Status);
        Assert.Equal(stage == "pre" ? 2 : 0, fixture.Task.FailCount);
        Assert.All(fixture.Details.Values, d => Assert.Equal(stage == "pre" ? 3 : 4, d.ReceiptSequence));
    }

    [Fact]
    public async Task AtomicRetryClearPostCommitFailureResumesConfigurationFromStatusTwenty()
    {
        var fixture = new Fixture(0, 0);
        await fixture.ReserveFailuresAsync(2);
        fixture.Inject("ClearRetryBatchAsync", "post");
        await fixture.Service.MaintainAsync();
        Assert.Null(fixture.Task.RetryBatchID);
        Assert.Empty(fixture.Task.RetryBatch);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(22, fixture.ConfigStatus);
        Assert.Equal(0, fixture.Task.FailCount);
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(20, fixture.ConfigStatus);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Single(fixture.Commits.Where(x => x == "ClearRetryBatchAsync"));
        Assert.Equal(2, fixture.Commits.Count(x => x == "RetryReservedDetailAsync"));
        Assert.Equal(1, fixture.StatisticApplications);
    }

    [Theory]
    [InlineData("RetryReservedDetailAsync", "pre")]
    [InlineData("RetryReservedDetailAsync", "post")]
    [InlineData("AcknowledgeStatisticsAsync", "pre")]
    [InlineData("AcknowledgeStatisticsAsync", "post")]
    [InlineData("ClearStatisticsAsync", "pre")]
    [InlineData("ClearStatisticsAsync", "post")]
    [InlineData("ClearRetryBatchAsync", "pre")]
    [InlineData("ClearRetryBatchAsync", "post")]
    public async Task ReservedRetrySagaResumesResetStatisticsAndClearWithoutRepeatingReceipts(string phase, string stage)
    {
        var fixture = new Fixture(0, 0);
        var batchId = await fixture.ReserveFailuresAsync(2);
        fixture.Inject(phase, stage);
        await fixture.Service.MaintainAsync();
        Assert.Equal(phase == "ClearRetryBatchAsync" && stage == "post", fixture.Task.RetryBatchID == null);
        if (phase == "ClearRetryBatchAsync" && stage == "post") Assert.Equal(20, fixture.Task.Status);
        if (fixture.Task.RetryBatchID != null) Assert.Equal(22, fixture.Task.Status);
        for (var i = 0; i < 6; i++)
        {
            fixture.Advance();
            await fixture.Service.MaintainAsync();
        }
        Assert.Null(fixture.Task.RetryBatchID);
        Assert.Empty(fixture.Task.RetryBatch);
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal(0, fixture.Task.FailCount);
        Assert.Equal(0, fixture.Task.ProcessedCount);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(20, fixture.ConfigStatus);
        Assert.Equal(2, fixture.Commits.Count(x => x == "RetryReservedDetailAsync"));
        Assert.All(fixture.Details.Values, d =>
        {
            Assert.Equal(batchId, d.LastRetryBatchID);
            Assert.Equal(4, d.ReceiptSequence);
            Assert.Equal(0, d.AttemptCount);
            Assert.Equal(ProcessState.NotProcess, d.ProcessState);
            Assert.False(d.StatisticsPending);
        });
    }

    [Fact]
    public async Task RetryBatchSecondHundredIsNotStarvedByAlreadyResetFirstHundred()
    {
        var fixture = new Fixture(0, 0);
        var batchId = await fixture.ReserveFailuresAsync(200);
        await fixture.Service.MaintainAsync(100);
        Assert.Equal(100, fixture.Details.Values.Count(d => d.LastRetryBatchID == batchId));
        Assert.Equal(100, fixture.Details.Values.Count(d => d.ProcessState == ProcessState.Fail));
        fixture.Advance();
        await fixture.Service.MaintainAsync(100);
        Assert.All(fixture.Details.Values, d => Assert.Equal(batchId, d.LastRetryBatchID));
        Assert.Equal(200, fixture.Commits.Count(x => x == "RetryReservedDetailAsync"));
        Assert.Equal(200, fixture.Task.RetryBatch.Count);
        for (var i = 0; i < 6; i++)
        {
            fixture.Advance();
            await fixture.Service.MaintainAsync(100);
        }
        Assert.Null(fixture.Task.RetryBatchID);
        Assert.Equal(0, fixture.Task.FailCount);
        Assert.Equal(0, fixture.Task.ProcessedCount);
        Assert.Equal(200, fixture.Task.GeneratedCount);
        Assert.Equal(20, fixture.Task.Status);
        Assert.All(fixture.Details.Values, d => Assert.Equal(4, d.ReceiptSequence));
    }

    [Fact]
    public async Task RetryBatchBlocksEnqueueAndFinishUntilStatisticsAreAcknowledged()
    {
        var fixture = new Fixture(0, 0);
        await fixture.ReserveFailuresAsync(2, 20);
        await fixture.Service.EnqueueAsync();
        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.DoesNotContain("GetBacklogAsync", fixture.Methods);
        Assert.Equal(0, fixture.SourceReads);
        fixture.Inject("AcknowledgeStatisticsAsync", "pre");
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.NotNull(fixture.Task.RetryBatchID);
        Assert.DoesNotContain(30, fixture.StatusWrites);
        Assert.Equal(0, fixture.Operations.Preparations);
        Assert.Equal(30, fixture.ConfigVersion);
        fixture.Advance();
        await fixture.Service.EnqueueAsync();
        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.DoesNotContain("AcquirePushBatchAsync", fixture.Methods);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task RetryClearWaitsForExactStatisticsAckAndPreservesPause(int status)
    {
        var fixture = new Fixture(0, 0);
        var batchId = await fixture.ReserveFailuresAsync(2, status);
        fixture.PartialAckAfter = 1;
        await fixture.Service.MaintainAsync();
        Assert.Equal(batchId, fixture.Task.RetryBatchID);
        Assert.Equal(status, fixture.Task.Status);
        Assert.NotNull(fixture.Task.StatisticsBatch);
        Assert.DoesNotContain("ClearRetryBatchAsync", fixture.Commits);
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Null(fixture.Task.RetryBatchID);
        Assert.Null(fixture.Task.StatisticsBatch);
        Assert.Equal(status == 22 ? 20 : 21, fixture.Task.Status);
        Assert.Equal(status == 22 ? 20 : 21, fixture.ConfigStatus);
        Assert.Equal(1, fixture.StatisticApplications);
        Assert.All(fixture.Details.Values, d => Assert.False(d.StatisticsPending));
    }

    [Fact]
    public async Task RetryLoopDeadlinePersistsFirstResetAndResumesRemainingIds()
    {
        var fixture = new Fixture(0, 0);
        var batchId = await fixture.ReserveFailuresAsync(3);
        fixture.AfterCommit = method => { if (method == "RetryReservedDetailAsync") fixture.Now = fixture.Now.AddSeconds(45); };
        await fixture.Service.MaintainAsync();
        Assert.Single(fixture.Details.Values.Where(d => d.LastRetryBatchID == batchId));
        Assert.Equal(2, fixture.Details.Values.Count(d => d.ProcessState == ProcessState.Fail));
        Assert.NotNull(fixture.Task.RetryBatchID);
        Assert.DoesNotContain("RecoverAsync", fixture.Methods);
        fixture.AfterCommit = null;
        for (var i = 0; i < 6; i++) { fixture.Advance(); await fixture.Service.MaintainAsync(); }
        Assert.Null(fixture.Task.RetryBatchID);
        Assert.Equal(3, fixture.Commits.Count(x => x == "RetryReservedDetailAsync"));
        Assert.Equal(0, fixture.Task.FailCount);
        Assert.All(fixture.Details.Values, d => Assert.Equal(4, d.ReceiptSequence));
    }

    [Fact]
    public async Task RetryReservationClonesIdsAndRequiresCurrentTokenThroughClear()
    {
        var fixture = new Fixture(0, 0);
        await fixture.ReserveFailuresAsync(2);
        await fixture.Store.AcquireTaskAsync(5, "owner", fixture.Now, fixture.Now.AddMinutes(15));
        var snapshot = await fixture.Store.GetTaskAsync(5);
        snapshot.RetryBatch.Clear();
        Assert.Equal(2, fixture.Task.RetryBatch.Count);
        Assert.False(await fixture.Store.RetryReservedDetailAsync(5, "old", 1, fixture.Now));
        Assert.False(await fixture.Store.ClearRetryBatchAsync(5, "old", fixture.Now));
        Assert.True(await fixture.Store.RetryReservedDetailAsync(5, "owner", 1, fixture.Now));
        Assert.True(await fixture.Store.RetryReservedDetailAsync(5, "owner", 1, fixture.Now));
        Assert.Single(fixture.Details[1].PendingStatistics);
        Assert.False(await fixture.Store.ClearRetryBatchAsync(5, "owner", fixture.Now));
        Assert.True(await fixture.Store.RetryReservedDetailAsync(5, "owner", 2, fixture.Now));
        var batch = new AliPayCardUpgradeStatisticsBatch { ID = "retry-stats", Receipts =
            fixture.Details.Values.SelectMany(d => d.PendingStatistics).Select(r => Fixture.Clone(r)).ToList() };
        Assert.True(await fixture.Store.PrepareStatisticsAsync(5, "owner", batch, fixture.Now));
        Assert.True(await fixture.Store.ApplyStatisticsAsync(5, "owner", batch.ID, fixture.Now));
        Assert.False(await fixture.Store.AcknowledgeStatisticsAsync(batch, "owner", 1, fixture.Now));
        Assert.False(await fixture.Store.ClearRetryBatchAsync(5, "owner", fixture.Now));
        Assert.True(await fixture.Store.AcknowledgeStatisticsAsync(batch, "owner", 1, fixture.Now));
        Assert.False(await fixture.Store.ClearRetryBatchAsync(5, "owner", fixture.Now));
        Assert.True(await fixture.Store.ClearStatisticsAsync(5, "owner", batch.ID, fixture.Now));
        Assert.True(await fixture.Store.ClearRetryBatchAsync(5, "owner", fixture.Now));
        Assert.Equal(0, fixture.Task.FailCount);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(22)]
    public async Task ManualSkipReceiptRemovesFailureWithoutAutomaticallyResumingParent(int status)
    {
        var fixture = new Fixture(0, 0);
        fixture.SeedFailures(1, status);
        var detail = fixture.Detail;
        detail.ProcessState = ProcessState.Success;
        detail.Outcome = "Skipped";
        detail.StatisticsPending = true;
        detail.PendingStatistics.Add(new() { ID = detail.ID + ":" + (detail.ReceiptSequence + 1),
            Sequence = ++detail.ReceiptSequence, Fail = -1, Skipped = 1 });
        await fixture.Service.MaintainAsync();
        Assert.Equal(status, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.Equal(0, fixture.Task.FailCount);
        Assert.Equal(1, fixture.Task.SkippedCount);
        Assert.Equal(1, fixture.Task.ProcessedCount);
        Assert.Equal(0, fixture.Task.SuccessCount);
        Assert.False(detail.StatisticsPending);
        fixture.Task.Status = 20;
        fixture.ConfigStatus = 20;
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(30, fixture.Task.Status);
        Assert.Equal(31, fixture.ConfigVersion);
    }

    [Fact]
    public async Task ManualSkipWaitingForAcknowledgmentCannotCompleteOrSwitchVersion()
    {
        var fixture = new Fixture(0, 0);
        fixture.SeedFailures(1, 20);
        var detail = fixture.Detail;
        detail.ProcessState = ProcessState.Success;
        detail.Outcome = "Skipped";
        detail.StatisticsPending = true;
        detail.PendingStatistics.Add(new() { ID = detail.ID + ":" + (detail.ReceiptSequence + 1),
            Sequence = ++detail.ReceiptSequence, Fail = -1, Skipped = 1 });
        fixture.Inject("AcknowledgeStatisticsAsync", "pre");
        await fixture.Service.MaintainAsync();
        Assert.Equal(0, fixture.Task.FailCount);
        Assert.Equal(20, fixture.Task.Status);
        Assert.Equal(30, fixture.ConfigVersion);
        Assert.True(detail.StatisticsPending);
        Assert.NotNull(fixture.Task.StatisticsBatch);
        fixture.Advance();
        await fixture.Service.MaintainAsync();
        Assert.Equal(1, fixture.Task.SkippedCount);
        Assert.Equal(1, fixture.StatisticApplications);
        Assert.Equal(31, fixture.ConfigVersion);
    }

    private sealed class Fixture
    {
        private readonly object gate = new();
        private long nextDetailId = 10000;
        public DateTime Now = new(2026, 10, 22, 12, 0, 0, DateTimeKind.Local);
        public AliPayCardUpgradeTask Task => Tasks.Single(x => x.ID == 5);
        public AliPayCardUpgradeDetail Detail => Details[1];
        public readonly List<AliPayCardUpgradeTask> Tasks = new();
        public readonly Dictionary<long, AliPayCardUpgradeDetail> Details = new();
        public readonly List<MallCardSNS> SourceNewCards = new();
        public readonly Dispatcher Dispatcher = new();
        public readonly Operations Operations = new();
        public IAliPayCardUpgradeStore Store { get; }
        public AliPayCardUpgradeTspService Service { get; }
        public int SourceReads, StoreCalls, BacklogReads, StatisticApplications, PreparedReceiptCount;
        public int Acknowledged, ConfigVersion = 30, ConfigStatus = 20;
        public long SourceUpper = 10000;
        public bool EmptySource, ProcessLeaseValid = true, ParentLeaseValid = true, ConfigSuccess = true;
        public Func<AliPayCardUpgradeTask, int, bool, bool> ConfigGate;
        public readonly List<(int Status, bool SwitchVersion, long LeaseVersion)> ConfigWrites = new();
        public int PartialGenerationAfter, PartialConfirmationAfter;
        public string FailOnce;
        public string FaultMethod, FaultStage;
        public int FaultCall = 1, PartialAckAfter;
        public Action<string> AfterCommit, AfterCall;
        public readonly List<string> Methods = new();
        public readonly List<string> Commits = new();
        public readonly List<long> CountBoundaries = new();
        public readonly List<int> StatusWrites = new(), StepWrites = new(), AckLimits = new();

        public Fixture(int inFlight, int unsent)
        {
            AddTask(5, 10001, unsent, 1);
            for (var i = 0; i < inFlight; i++)
            {
                var d = SeedDetail(100000 + i, Task, 2000 + i);
                d.IsLocked = true;
                d.FirstDeliveredAt = Now;
                d.DeliveryWaitExpiresAt = Now.AddMinutes(30);
            }
            SourceNewCards.AddRange(Enumerable.Range(1000, 100).Select(id => SourceCard(id)));
            Store = DispatchProxy.Create<IAliPayCardUpgradeStore, StoreProxy>();
            ((StoreProxy)(object)Store).InvokeHandler = Invoke;
            Operations.VersionCheck = task => ConfigVersion == 31 && ConfigStatus == 30 && Tasks.Any(t => t.ID == task.ID && t.MallID == task.MallID);
            Service = new AliPayCardUpgradeTspService(Store, Dispatcher, Operations, () => Now);
        }

        public void Advance(double minutes = 0) => Now = Now.AddSeconds(2).AddMinutes(minutes);
        public async Task<string> ReserveFailuresAsync(int count, int status = 22)
        {
            SeedFailures(count, status);
            await Store.AcquireTaskAsync(5, "reserve", Now, Now.AddMinutes(15));
            var ids = Enumerable.Range(1, count).Select(id => (long)id).ToList();
            Assert.True(await Store.ReserveRetryBatchAsync(5, "reserve", ids, Now));
            ids.Clear();
            Assert.Equal(count, Task.RetryBatch.Count);
            var batchId = Task.RetryBatchID;
            await Store.ReleaseTaskAsync(5, "reserve", Now);
            Advance();
            return batchId;
        }
        public void SeedFailures(int count, int status = 22)
        {
            Task.Status = status; ConfigStatus = status; Task.ScanCompleted = true;
            Task.GeneratedCount = Task.PushedCount = Task.TotalCount = count;
            Task.FailCount = Task.ProcessedCount = count;
            foreach (var id in Enumerable.Range(1, count))
            {
                var d = SeedDetail(id, Task, 10 + id);
                d.ProcessState = ProcessState.Fail; d.IsLocked = true; d.Outcome = "Failed";
                d.AttemptCount = 4; d.ReceiptSequence = 3; d.FirstDeliveredAt = Now;
                d.PendingStatistics.Clear(); d.StatisticsPending = false;
            }
        }
        public void Inject(string method, string stage, int call = 1)
        {
            FaultMethod = method;
            FaultStage = stage;
            FaultCall = call;
        }
        public AliPayCardUpgradeTask AddTask(long id, long mallId, int unsent, long firstDetailId)
        {
            var task = new AliPayCardUpgradeTask { ID = id, MallID = mallId, TaskModelVersion = 2,
                IsActive = true, Status = 20, Initialized = true, SourceBoundaryCaptured = true,
                TargetTemplateID = id == 5 ? "project" : "other-project", SourceUpperID = SourceUpper };
            Tasks.Add(task);
            for (var i = 0; i < unsent; i++) SeedDetail(firstDetailId + i, task, 10 + i);
            return task;
        }
        private AliPayCardUpgradeDetail SeedDetail(long id, AliPayCardUpgradeTask task, long snsId)
        {
            var detail = new AliPayCardUpgradeDetail { ID = id, TaskID = task.ID, MallID = task.MallID,
                MallCardSNSID = snsId, UserID = id, RefID = $"card{snsId}", TargetTemplateID = task.TargetTemplateID };
            Details.Add(id, detail);
            Append(detail, new AliPayCardUpgradeStatistics { Generated = 1 });
            return detail;
        }
        public MallCardSNS SourceCard(long id, long mallId = 10001) => new() { ID = id, MallID = mallId,
            UserID = id + 9000, RefID = $"card{id}", OpenID = $"open{id}",
            SNSType = Mc.Mall.Enum.SNSType.AliPay, Status = Mc.Mall.Enum.Status.Normal };
        public void AddStatistics(AliPayCardUpgradeDetail detail)
        {
            detail.TaskID = detail.TaskID == 0 ? 5 : detail.TaskID;
            detail.MallID = Tasks.Single(t => t.ID == detail.TaskID).MallID;
            detail.ProcessState = ProcessState.Success;
            detail.StatisticsPending = detail.PendingStatistics.Count > 0;
            detail.ReceiptSequence = detail.PendingStatistics.Select(r => r.Sequence).DefaultIfEmpty().Max();
            Details.Add(detail.ID, detail);
        }
        public static T Clone<T>(T value) => value == null ? default : JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value));
        private AliPayCardUpgradeTask Parent(long id) => Tasks.SingleOrDefault(t => t.ID == id);
        private AliPayCardUpgradeDetail Row(long id) => Details.TryGetValue(id, out var d) ? d : null;
        private bool Held(AliPayCardUpgradeTask t, string token, DateTime now) => ParentLeaseValid && t != null &&
            t.TaskModelVersion == 2 && !string.IsNullOrEmpty(token) && t.DispatchLease == token && t.LeaseExpiresAt > now;
        private bool Processing(AliPayCardUpgradeDetail d, string token, DateTime now) => ProcessLeaseValid && d != null &&
            d.ProcessState == ProcessState.Processing && d.ProcessLease == token && d.ProcessLeaseExpiresAt > now;
        private bool Ready(AliPayCardUpgradeDetail d, DateTime now) => d.ProcessState == ProcessState.NotProcess &&
            !d.IsLocked && !(d.StatisticsPending && (d.Outcome == "Retry" || d.Outcome == "Failed")) &&
            (d.NextRetryTime == null || d.NextRetryTime <= now) && (d.PushLease == null || d.PushLeaseExpiresAt <= now);
        private static void Append(AliPayCardUpgradeDetail d, AliPayCardUpgradeStatistics receipt)
        {
            receipt.Sequence = ++d.ReceiptSequence;
            receipt.ID = $"{d.ID}:{receipt.Sequence}";
            d.PendingStatistics.Add(receipt);
            d.StatisticsPending = true;
        }
        private void FirstDelivery(AliPayCardUpgradeDetail d, DateTime now)
        {
            if (d.FirstDeliveredAt != null) return;
            d.FirstDeliveredAt = now;
            Append(d, new AliPayCardUpgradeStatistics { Pushed = 1 });
        }
        private void Commit(string method) { Commits.Add(method); }
        private object Invoke(MethodInfo method, object[] args)
        {
            lock (gate)
            {
                StoreCalls++;
                Methods.Add(method.Name);
                var injected = FaultMethod == method.Name && --FaultCall <= 0;
                var stage = injected ? FaultStage : null;
                if (injected) { FaultMethod = null; FaultStage = null; }
                if (method.Name == FailOnce) { FailOnce = null; throw new InvalidOperationException("injected before commit"); }
                if (stage == "pre") throw new InvalidOperationException("injected before commit");
                if (method.Name == "RecoverAsync") return RecoverAsync(args, stage);
                var commits = Commits.Count;
                var result = Handle(method.Name, args);
                if (Commits.Count > commits) AfterCommit?.Invoke(method.Name);
                AfterCall?.Invoke(method.Name);
                if (stage == "post") throw new InvalidOperationException("injected after commit");
                return result;
            }
        }
        private object Handle(string method, object[] a)
        {
            switch (method)
            {
                case "GetDispatchAsync":
                    return Clone(Tasks.Where(t => t.IsActive && t.Status == 20 && (t.NextDispatchTime == null || t.NextDispatchTime <= (DateTime)a[0])).Take((int)a[1]).ToList());
                case "GetMaintenanceAsync":
                    return Clone(Tasks.Where(t => t.IsActive && (t.Status == 20 || t.Status == 21 || t.Status == 22 || t.CurrentStep == 5) &&
                        (t.NextMaintenanceTime == null || t.NextMaintenanceTime <= (DateTime)a[0])).Take((int)a[1]).ToList());
                case "GetTaskAsync": return Clone(Parent((long)a[0]));
                case "GetDetailAsync": return Clone(Row((long)a[0]));
                case "AcquireTaskAsync":
                {
                    var t = Parent((long)a[0]); var now = (DateTime)a[2];
                    if (t == null || !t.IsActive || t.TaskModelVersion != 2 || (t.Status != 20 && t.Status != 21 && t.Status != 22) ||
                        (t.DispatchLease != null && t.LeaseExpiresAt > now)) return null;
                    t.DispatchLease = (string)a[1]; t.LeaseExpiresAt = (DateTime)a[3]; t.LeaseVersion++;
                    Commit(method); return Clone(t);
                }
                case "AcquireCompensationRoundAsync":
                {
                    var t = Parent((long)a[0]); var now = (DateTime)a[2];
                    if (t == null || t.TaskModelVersion != 2 || t.Status == 90 ||
                        (t.DispatchLease != null && t.LeaseExpiresAt > now)) return null;
                    t.DispatchLease = (string)a[1]; t.LeaseExpiresAt = (DateTime)a[3]; t.LeaseVersion++;
                    Commit(method); return Clone(t);
                }
                case "RenewTaskAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[2])) return false;
                    t.LeaseExpiresAt = (DateTime)a[3]; return true;
                }
                case "ReleaseTaskAsync":
                {
                    var t = Parent((long)a[0]);
                    if (t?.DispatchLease != (string)a[1]) return null;
                    t.DispatchLease = null; t.LeaseExpiresAt = null;
                    t.NextDispatchTime = t.NextMaintenanceTime = ((DateTime)a[2]).AddSeconds(1);
                    return null;
                }
                case "GetSourceUpperAsync": return SourceUpper;
                case "CaptureSourceBoundaryAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[3]) || t.Initialized || t.SourceBoundaryCaptured) return false;
                    t.SourceUpperID = (long)a[2]; t.SourceBoundaryCaptured = true; Commit(method); return true;
                }
                case "CountSourceAsync":
                    CountBoundaries.Add((long)a[1]);
                    return (long)SourceNewCards.Count(c => c.MallID == (long)a[0] && c.ID <= (long)a[1] && ValidSource(c));
                case "InitializeAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[5]) || t.Initialized || !t.SourceBoundaryCaptured || t.SourceUpperID != (long)a[2]) return false;
                    t.Initialized = true; t.InitialTotalCount = (long)a[3]; t.TargetTemplateID = (string)a[4]; t.CurrentStep = 2;
                    Commit(method); return true;
                }
                case "GetSourcePageAsync":
                    SourceReads++;
                    return Clone(SourceNewCards.Where(c => !EmptySource && c.MallID == (long)a[0] && c.ID > (long)a[1] && c.ID <= (long)a[2] && ValidSource(c))
                        .OrderBy(c => c.ID).Take((int)a[3]).ToList());
                case "ReserveSourceBatchAsync":
                {
                    var t = Parent((long)a[0]); var page = (List<MallCardSNS>)a[3]; var cursor = (long)a[2];
                    if (page == null || page.Count == 0 || page.Count > AliPayCardUpgradeStore.MaxEnqueueLimit || page.Any(c => c == null || c.ID <= cursor || !ValidSource(c)) ||
                        page.Select(c => c.ID).Distinct().Count() != page.Count || !page.Select(c => c.ID).SequenceEqual(page.Select(c => c.ID).OrderBy(id => id)))
                        throw new ArgumentException("Invalid bounded source batch");
                    if (!Held(t, (string)a[1], (DateTime)a[4]) || !t.Initialized || t.Status != 20 || t.ScanCompleted || t.ScanCursor != cursor ||
                        t.SourceBatch.Count != 0 || page.Any(c => c.MallID != t.MallID || c.ID > t.SourceUpperID)) return false;
                    t.SourceBatch = Clone(page); Commit(method); return true;
                }
                case "SaveScanAsync":
                {
                    var t = Parent((long)a[0]); var cursor = (long)a[3]; var completed = (bool)a[4];
                    if (!Held(t, (string)a[1], (DateTime)a[5]) || t.Status != 20 || !t.Initialized || t.ScanCursor != (long)a[2] ||
                        cursor < t.ScanCursor || cursor > t.SourceUpperID || (completed && t.SourceBatch.Count != 0) ||
                        (cursor == t.ScanCursor && t.SourceBatch.Count != 0) ||
                        (cursor > t.ScanCursor && (!t.SourceBatch.Any(c => c.ID == cursor) ||
                            t.SourceBatch.Where(c => c.ID <= cursor).Any(c => !Details.Values.Any(d => d.TaskID == t.ID && d.MallCardSNSID == c.ID))))) return false;
                    t.ScanCursor = cursor; t.ScanCompleted = completed; t.SourceBatch.RemoveAll(c => c.ID <= cursor);
                    Commit(method); return true;
                }
                case "GetBacklogAsync":
                {
                    BacklogReads++; var id = (long)a[0]; var b = (int)a[1]; var now = (DateTime)a[2];
                    return new AliPayCardUpgradeBacklog {
                        Unsent = Details.Values.Count(d => d.TaskID == id && d.ProcessState == ProcessState.NotProcess && !d.IsLocked),
                        InFlight = Math.Min(2 * b + 1, Details.Values.Count(d => d.TaskID == id &&
                            ((d.ProcessState == ProcessState.NotProcess && d.IsLocked) || d.ProcessState == ProcessState.Processing ||
                                (d.ProcessState == ProcessState.NotProcess && d.PushLease != null && d.PushLeaseExpiresAt > now)))) };
                }
                case "GetUnsentAsync":
                    return Clone(Details.Values.Where(d => d.TaskID == (long)a[0] && Ready(d, (DateTime)a[1]))
                        .OrderBy(d => d.LastPushError == null ? 1 : 0).ThenBy(d => d.ID).Take((int)a[2]).ToList());
                case "CreateDetailsAsync":
                {
                    var page = (IReadOnlyList<MallCardSNS>)a[1];
                    var batch = new List<AliPayCardUpgradeDetail>();
                    foreach (var card in page)
                    {
                        var detail = (AliPayCardUpgradeDetail)Handle("CreateDetailAsync", new object[] { a[0], card, a[2] });
                        if (detail == null) throw new InvalidOperationException("generation rejected");
                        batch.Add(detail);
                        if (PartialGenerationAfter > 0 && batch.Count == PartialGenerationAfter)
                            throw new InvalidOperationException("partial generation interrupted");
                    }
                    Commit(method); return batch;
                }
                case "AcquirePushBatchAsync":
                {
                    var ids = (IReadOnlyList<long>)a[1];
                    var batch = ids.Where(id => Row(id)?.TaskID == (long)a[0]).Select(id =>
                        (AliPayCardUpgradeDetail)Handle("AcquirePushAsync", new object[] { id, a[2], a[3], a[4] }))
                        .Where(d => d != null).ToList();
                    Commit(method); return batch;
                }
                case "EnqueueSuccessBatchAsync": case "EnqueueFailBatchAsync":
                {
                    var batch = (IReadOnlyList<AliPayCardUpgradeDetail>)a[0];
                    var matched = 0;
                    foreach (var detail in batch)
                    {
                        var args = (object[])a.Clone(); args[0] = detail;
                        if ((bool)Handle(method == "EnqueueSuccessBatchAsync" ? "EnqueueSuccessAsync" : "EnqueueFailAsync", args)) matched++;
                        if (PartialConfirmationAfter > 0 && matched == PartialConfirmationAfter)
                            throw new InvalidOperationException("partial confirmation interrupted");
                    }
                    Commit(method); return matched;
                }
                case "CreateDetailAsync":
                {
                    var snapshot = (AliPayCardUpgradeTask)a[0]; var card = (MallCardSNS)a[1]; var t = Parent(snapshot.ID); var now = (DateTime)a[2];
                    if (!ValidSource(card) || snapshot.MallID != card.MallID || card.ID > snapshot.SourceUpperID) throw new ArgumentException("Invalid source identity");
                    if (!Held(t, snapshot.DispatchLease, now) || t.Status != 20 || t.ScanCursor != snapshot.ScanCursor || t.TargetTemplateID != snapshot.TargetTemplateID ||
                        !t.SourceBatch.Any(c => c.ID == card.ID && c.MallID == card.MallID && c.UserID == card.UserID && c.RefID == card.RefID && c.OpenID == card.OpenID)) return null;
                    var d = Details.Values.SingleOrDefault(x => x.TaskID == t.ID && x.MallCardSNSID == card.ID);
                    if (d == null)
                    {
                        d = SeedDetail(nextDetailId++, t, card.ID); d.UserID = card.UserID; d.RefID = card.RefID; d.OpenID = card.OpenID;
                        Commit(method);
                    }
                    return Clone(d);
                }
                case "AcquirePushAsync":
                {
                    var d = Row((long)a[0]); var now = (DateTime)a[2]; var token = (string)a[1]; var t = d == null ? null : Parent(d.TaskID);
                    if (!Held(t, token, now) || t.Status != 20 || t.CurrentStep == 5 || d.ReceiptSequence == 0 || !Ready(d, now)) return null;
                    d.PushLease = token; d.PushLeaseExpiresAt = (DateTime)a[3]; d.PushAttemptCount++; d.LeaseVersion++;
                    Commit(method); return Clone(d);
                }
                case "EnqueueSuccessAsync": case "EnqueueFailAsync":
                {
                    var snapshot = (AliPayCardUpgradeDetail)a[0]; var d = Row(snapshot.ID); var token = (string)a[1]; var now = (DateTime)a[method == "EnqueueSuccessAsync" ? 2 : 3];
                    if (d == null || d.PushLease != token || d.PushLeaseExpiresAt <= now || d.ProcessState != ProcessState.NotProcess || d.IsLocked ||
                        d.FirstDeliveredAt != snapshot.FirstDeliveredAt || d.ReceiptSequence != snapshot.ReceiptSequence) return false;
                    d.PushLease = null; d.PushLeaseExpiresAt = null;
                    if (method == "EnqueueSuccessAsync")
                    {
                        FirstDelivery(d, now); d.IsLocked = true; d.DeliveryWaitExpiresAt = now.AddMinutes(30); d.LastPushError = null;
                    }
                    else { d.LastPushError = (string)a[2]; d.NextRetryTime = now.AddSeconds(30); }
                    Commit(method); return true;
                }
                case "DequeueAsync":
                {
                    var d = Row((long)a[0]); var now = (DateTime)a[2];
                    if (d == null || d.ProcessState != ProcessState.NotProcess || d.ReceiptSequence == 0 ||
                        (d.StatisticsPending && (d.Outcome == "Retry" || d.Outcome == "Failed")) || d.NextRetryTime > now) return null;
                    FirstDelivery(d, now); d.ProcessState = ProcessState.Processing; d.IsLocked = true;
                    d.ProcessLease = (string)a[1]; d.ProcessLeaseExpiresAt = (DateTime)a[3]; d.StartTime = null;
                    d.PushLease = null; d.PushLeaseExpiresAt = null; d.LeaseVersion++;
                    Commit(method); return Clone(d);
                }
                case "BeginAttemptAsync":
                {
                    var d = Row((long)a[0]); var now = (DateTime)a[2];
                    if (!Processing(d, (string)a[1], now) || d.StartTime != null || (d.StatisticsPending && d.Outcome == "Retry")) return null;
                    d.AttemptCount++;
                    if ((bool)a[3] && d.RemoteAttemptCount.HasValue) d.RemoteAttemptCount++;
                    d.StartTime = now; Commit(method); return Clone(d);
                }
                case "RenewProcessAsync":
                {
                    var d = Row((long)a[0]);
                    if (!Processing(d, (string)a[1], (DateTime)a[2])) return false;
                    d.ProcessLeaseExpiresAt = (DateTime)a[3]; return true;
                }
                case "SettleAsync":
                {
                    var snapshot = (AliPayCardUpgradeDetail)a[0]; var d = Row(snapshot.ID); var now = (DateTime)a[4]; var outcome = (string)a[2];
                    if (!Processing(d, (string)a[1], now) || d.ReceiptSequence != snapshot.ReceiptSequence || d.AttemptCount != snapshot.AttemptCount ||
                        (d.StatisticsPending && d.Outcome == "Retry")) return false;
                    if (!new[] { "Success", "Skipped", "Retry", "Failed" }.Contains(outcome)) throw new ArgumentOutOfRangeException(nameof(outcome));
                    if (outcome == "Retry" && d.AttemptCount > d.MaxRetry) outcome = "Failed";
                    var retry = outcome == "Retry"; var fail = outcome == "Failed";
                    d.Outcome = outcome; d.ProcessState = retry ? ProcessState.NotProcess : fail ? ProcessState.Fail : ProcessState.Success;
                    d.IsLocked = !retry; d.ProcessLease = null; d.ProcessLeaseExpiresAt = null; d.LastError = (string)a[3]; d.EndTime = now;
                    if (retry) { d.RetryCount++; d.NextRetryTime = now.AddMinutes(Math.Min(30, Math.Pow(2, d.AttemptCount))); }
                    Append(d, new AliPayCardUpgradeStatistics { Success = outcome == "Success" ? 1 : 0, Skipped = outcome == "Skipped" ? 1 : 0,
                        Fail = fail ? 1 : 0, Retry = retry ? 1 : 0, FailureAttempt = retry || fail ? 1 : 0 });
                    Commit(method); return true;
                }
                case "UnDequeueAsync":
                {
                    var snapshot = (AliPayCardUpgradeDetail)a[0]; var d = Row(snapshot.ID);
                    if (!Processing(d, (string)a[1], (DateTime)a[4]) || d.AttemptCount != snapshot.AttemptCount) return false;
                    d.ProcessState = ProcessState.NotProcess; d.IsLocked = false; d.ProcessLease = null; d.ProcessLeaseExpiresAt = null;
                    d.NextRetryTime = (DateTime)a[3]; d.LastError = (string)a[2]; Commit(method); return true;
                }
                case "RecoverAsync": throw new InvalidOperationException("Recovery must use its async handler");
                case "GetStatisticsAsync": return Clone(Details.Values.Where(d => d.TaskID == (long)a[0] && d.StatisticsPending)
                    .OrderBy(d => d.ID).Take(Math.Min(100, (int)a[1])).ToList());
                case "PrepareStatisticsAsync":
                {
                    var t = Parent((long)a[0]); var batch = (AliPayCardUpgradeStatisticsBatch)a[2];
                    if (!Held(t, (string)a[1], (DateTime)a[3]) || t.StatisticsBatch != null) return false;
                    if (batch.Receipts.Count is < 1 or > 100 || batch.Receipts.Select(r => r.ID).Distinct().Count() != batch.Receipts.Count)
                        throw new ArgumentException("Invalid statistics batch");
                    t.StatisticsBatch = Clone(batch); t.StatisticsBatch.Applied = false; PreparedReceiptCount = batch.Receipts.Count;
                    Commit(method); return true;
                }
                case "ApplyStatisticsAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[3]) || t.StatisticsBatch?.ID != (string)a[2] || t.StatisticsBatch.Applied) return false;
                    var rs = t.StatisticsBatch.Receipts;
                    t.GeneratedCount += rs.Sum(r => r.Generated); t.PushedCount += rs.Sum(r => r.Pushed);
                    t.SuccessCount += rs.Sum(r => r.Success); t.SkippedCount += rs.Sum(r => r.Skipped); t.FailCount += rs.Sum(r => r.Fail);
                    t.ProcessedCount += rs.Sum(r => r.Success + r.Skipped + r.Fail); t.RetryCount += rs.Sum(r => r.Retry);
                    t.FailureAttemptCount += rs.Sum(r => r.FailureAttempt); t.StatisticsBatch.Applied = true;
                    StatisticApplications++; Commit(method); return true;
                }
                case "AcknowledgeStatisticsAsync":
                {
                    var batch = (AliPayCardUpgradeStatisticsBatch)a[0]; var token = (string)a[1]; var limit = (int)a[2]; var now = (DateTime)a[3];
                    AckLimits.Add(limit);
                    var t = Tasks.SingleOrDefault(t => t.StatisticsBatch?.ID == batch.ID);
                    if (!Held(t, token, now) || !t.StatisticsBatch.Applied) throw new InvalidOperationException("Stale statistics owner");
                    var changed = 0;
                    foreach (var receipt in batch.Receipts)
                    {
                        var d = ReceiptOwner(receipt.ID);
                        if (d == null || d.TaskID != t.ID) throw new InvalidOperationException("Foreign receipt");
                        if (!d.PendingStatistics.Any(r => r.ID == receipt.ID)) continue;
                        if (changed == limit) return false;
                        if (!Held(t, token, now)) throw new InvalidOperationException("Statistics lease lost");
                        d.PendingStatistics.RemoveAll(r => r.ID == receipt.ID); d.StatisticsPending = d.PendingStatistics.Count != 0;
                        changed++; Acknowledged++; Commit(method); AfterCommit?.Invoke("AckReceipt");
                        if (PartialAckAfter > 0 && changed == PartialAckAfter)
                        { PartialAckAfter = 0; throw new InvalidOperationException("injected after partial receipt ack"); }
                    }
                    return true;
                }
                case "ClearStatisticsAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[3]) || t.StatisticsBatch?.ID != (string)a[2] || !t.StatisticsBatch.Applied ||
                        t.StatisticsBatch.Receipts.Any(r => ReceiptOwner(r.ID)?.PendingStatistics.Any(p => p.ID == r.ID) == true)) return false;
                    t.StatisticsBatch = null; Commit(method); return true;
                }
                case "AdvancePushCursorAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[3])) return false;
                    var cursor = t.PushCursor;
                    foreach (var d in Details.Values.Where(d => d.TaskID == t.ID && d.MallCardSNSID > cursor).OrderBy(d => d.MallCardSNSID).Take((int)a[2]))
                    { if (d.FirstDeliveredAt == null) break; cursor = d.MallCardSNSID; }
                    if (cursor == t.PushCursor) return false;
                    t.PushCursor = cursor; Commit(method); return true;
                }
                case "ReserveRetryBatchAsync":
                {
                    var t = Parent((long)a[0]); var ids = (List<long>)a[2];
                    if (ids == null || ids.Count is < 1 or > 200 || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Count)
                        throw new ArgumentException("Invalid bounded retry batch");
                    if (!Held(t, (string)a[1], (DateTime)a[3]) || !t.IsActive || t.CurrentStep == 5 ||
                        (t.Status != 20 && t.Status != 21 && t.Status != 22) || t.RetryBatchID != null || t.RetryBatch.Count != 0 ||
                        ids.Any(id => Row(id) == null || Row(id).TaskID != t.ID || Row(id).ProcessState != ProcessState.Fail ||
                            Row(id).StatisticsPending || Row(id).PendingStatistics.Count != 0)) return false;
                    t.RetryBatchID = Guid.NewGuid().ToString("N"); t.RetryBatch = ids.ToList(); Commit(method); return true;
                }
                case "RetryReservedDetailAsync":
                {
                    var t = Parent((long)a[0]); var d = Row((long)a[2]);
                    if (!Held(t, (string)a[1], (DateTime)a[3]) || !t.IsActive || t.CurrentStep == 5 ||
                        (t.Status != 20 && t.Status != 21 && t.Status != 22) || string.IsNullOrEmpty(t.RetryBatchID) ||
                        !t.RetryBatch.Contains((long)a[2]) || d?.TaskID != t.ID) return false;
                    if (d.LastRetryBatchID == t.RetryBatchID) return true;
                    if (d.ProcessState != ProcessState.Fail || d.StatisticsPending || d.PendingStatistics.Count != 0) return false;
                    d.ProcessState = ProcessState.NotProcess; d.IsLocked = false; d.AttemptCount = 0;
                    d.Outcome = "Retry"; d.NextRetryTime = null; d.PushLease = null; d.ProcessLease = null;
                    d.LastRetryBatchID = t.RetryBatchID;
                    Append(d, new AliPayCardUpgradeStatistics { Fail = -1 }); Commit(method); return true;
                }
                case "ClearRetryBatchAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[2]) || t.StatisticsBatch != null || string.IsNullOrEmpty(t.RetryBatchID) ||
                        t.RetryBatch.Count is < 1 or > 200 || t.RetryBatch.Any(id => Row(id)?.TaskID != t.ID ||
                            Row(id).LastRetryBatchID != t.RetryBatchID || Row(id).StatisticsPending || Row(id).PendingStatistics.Count != 0)) return false;
                    t.RetryBatchID = null; t.RetryBatch.Clear();
                    if (t.Status == 22) { t.Status = 20; t.NextDispatchTime = (DateTime)a[2]; }
                    Commit(method); return true;
                }
                case "HasPendingAsync": return Parent((long)a[0])?.RetryBatchID != null ||
                    (Parent((long)a[0])?.RetryBatch.Count ?? 0) > 0 || Details.Values.Any(d => d.TaskID == (long)a[0] &&
                        (d.StatisticsPending || d.ProcessState == ProcessState.NotProcess || d.ProcessState == ProcessState.Processing));
                case "FinalizeTotalAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[2]) || !t.ScanCompleted || t.SourceBatch.Count != 0 || t.StatisticsBatch != null ||
                        t.RetryBatchID != null || t.RetryBatch.Count != 0 ||
                        Details.Values.Any(d => d.TaskID == t.ID && d.StatisticsPending)) return false;
                    t.TotalCount = t.GeneratedCount; Commit(method); return true;
                }
                case "SetTaskStatusAsync":
                {
                    var t = Parent((long)a[0]);
                    if (!Held(t, (string)a[1], (DateTime)a[5])) return false;
                    if (((int)a[2] == 30 || (int)a[2] == 90) && (t.RetryBatchID != null || t.RetryBatch.Count != 0)) return false;
                    t.Status = (int)a[2]; t.CurrentStep = (int)a[3]; t.LastError = (string)a[4]; t.IsActive = t.Status != 30 && t.Status != 90;
                    StatusWrites.Add(t.Status); StepWrites.Add(t.CurrentStep); Commit(method); return true;
                }
                case "SynchronizeConfigAsync":
                {
                    var snapshot = (AliPayCardUpgradeTask)a[0]; var t = Parent(snapshot.ID);
                    if (!Held(t, snapshot.DispatchLease, (DateTime)a[3]) || t.MallID != snapshot.MallID || !ConfigSuccess) return false;
                    var target = (int)a[1]; var version = (bool)a[2];
                    if (ConfigGate != null && !ConfigGate(snapshot, target, version)) return false;
                    if (version && ConfigVersion == 31 && ConfigStatus == target) return true;
                    if (ConfigVersion != 30 || (version && ConfigStatus != 20)) return false;
                    ConfigStatus = target; if (version) ConfigVersion = 31;
                    ConfigWrites.Add((target, version, t.LeaseVersion)); Commit(method); return true;
                }
                default: throw new NotSupportedException("Fake store contract not implemented: " + method);
            }
        }
        private async Task<int> RecoverAsync(object[] args, string stage)
        {
            var id = (long)args[0]; var token = (string)args[1]; var now = (DateTime)args[2]; var limit = (int)args[3];
            var canContinue = (Func<Task<bool>>)args[4]; var count = 0;
            if (canContinue == null) throw new ArgumentNullException(nameof(canContinue));
            foreach (var d in Details.Values.Where(d => d.TaskID == id).OrderBy(d => d.ID).ToList())
            {
                if (count == limit || !await canContinue() || !Held(Parent(id), token, Now)) break;
                lock (gate)
                {
                    if (d.ProcessState == ProcessState.Processing && d.ProcessLeaseExpiresAt <= now)
                    {
                        var attempted = d.StartTime != null; var fail = attempted && d.AttemptCount > d.MaxRetry;
                        d.ProcessState = fail ? ProcessState.Fail : ProcessState.NotProcess; d.IsLocked = fail;
                        d.ProcessLease = null; d.ProcessLeaseExpiresAt = null; d.StartTime = null; d.NextRetryTime = now;
                        if (attempted)
                        {
                            d.Outcome = fail ? "Failed" : "Retry"; if (!fail) d.RetryCount++;
                            Append(d, new AliPayCardUpgradeStatistics { Fail = fail ? 1 : 0, Retry = fail ? 0 : 1, FailureAttempt = 1 });
                        }
                    }
                    else if (d.ProcessState == ProcessState.NotProcess && d.IsLocked && d.DeliveryWaitExpiresAt <= now)
                    { d.IsLocked = false; d.DeliveryWaitExpiresAt = null; }
                    else if (d.ProcessState == ProcessState.NotProcess && d.PushLease != null && d.PushLeaseExpiresAt <= now)
                    { d.PushLease = null; d.PushLeaseExpiresAt = null; }
                    else continue;
                    count++; Commit("RecoverAsync"); AfterCommit?.Invoke("RecoverItem");
                }
            }
            if (count > 0) AfterCommit?.Invoke("RecoverAsync");
            AfterCall?.Invoke("RecoverAsync");
            if (stage == "post") throw new InvalidOperationException("injected after recovery commit");
            return count;
        }
        private AliPayCardUpgradeDetail ReceiptOwner(string id) => Row(long.Parse(id.Split(':')[0]));
        private static bool ValidSource(MallCardSNS c) => c != null && c.ID > 0 && c.MallID > 0 &&
            c.SNSType == Mc.Mall.Enum.SNSType.AliPay && c.Status == Mc.Mall.Enum.Status.Normal;
    }

    public class StoreProxy : DispatchProxy
    {
        public Func<MethodInfo, object[], object> InvokeHandler;
        public Func<MethodInfo, object[], Task> BeforeInvokeAsync;
        protected override object Invoke(MethodInfo method, object[] args)
        {
            if (BeforeInvokeAsync != null)
            {
                var resultType = method.ReturnType.IsGenericType ? method.ReturnType.GetGenericArguments()[0] : typeof(object);
                return typeof(StoreProxy).GetMethod(nameof(InvokeAsync), BindingFlags.Instance | BindingFlags.NonPublic)
                    .MakeGenericMethod(resultType).Invoke(this, new object[] { method, args });
            }
            var value = InvokeHandler(method, args);
            if (value is Task asyncResult) return asyncResult;
            if (method.ReturnType == typeof(Task)) return Task.CompletedTask;
            var type = method.ReturnType.GetGenericArguments()[0];
            return typeof(Task).GetMethod(nameof(Task.FromResult)).MakeGenericMethod(type).Invoke(null, new[] { value });
        }
        private async Task<T> InvokeAsync<T>(MethodInfo method, object[] args)
        {
            await BeforeInvokeAsync(method, args);
            var value = InvokeHandler(method, args);
            if (value is Task<T> typed) return await typed;
            if (value is Task task) { await task; return default; }
            return value == null ? default : (T)value;
        }
    }
    private sealed class Dispatcher : IAliPayCardUpgradeDispatcher
    {
        public readonly List<AliPayCardUpgradeDetail> Sent = new();
        public Func<IReadOnlyList<AliPayCardUpgradeDetail>, Task<AliPayCardUpgradeDeliveryResult>> DuringSend;
        public async Task<AliPayCardUpgradeDeliveryResult> SendAsync(IReadOnlyList<AliPayCardUpgradeDetail> details)
        {
            Sent.AddRange(Fixture.Clone(details.ToList()));
            return DuringSend == null ? new AliPayCardUpgradeDeliveryResult { Succeeded = details.Select(x => x.ID).ToList() } : await DuringSend(details);
        }
    }
    private sealed class Operations : IAliPayCardUpgradeOperations
    {
        public int Executions, Preparations, Compensations, CompensationLimit;
        public bool VersionApplied, PreparationSuccess = true;
        public Action BeforeExecute, BeforePrepare, BeforeLog;
        public Func<AliPayCardUpgradeTask, bool> VersionCheck;
        public Func<Task> AfterRemote;
        public Func<AliPayCardUpgradeDetail, Func<Task>, Task<ResponseModel>> ExecuteHandler;
        public ResponseModel ExecuteResult = new() { Code = 1 };
        public readonly List<(int Level, string Message)> Logs = new();
        public async Task<ResponseModel> PrepareAsync(AliPayCardUpgradeTask task, Func<Task> beforeRemote)
        {
            BeforePrepare?.Invoke(); if (beforeRemote != null) await beforeRemote(); Preparations++;
            return new ResponseModel { Code = PreparationSuccess ? 1 : -1 };
        }
        public async Task<ResponseModel> ExecuteAsync(AliPayCardUpgradeDetail detail, Func<Task> beforeRemote)
        {
            BeforeExecute?.Invoke();
            if (ExecuteHandler != null)
            {
                Executions++;
                return await ExecuteHandler(detail, beforeRemote);
            }
            if (ExecuteResult?.Code == 2) return ExecuteResult;
            await beforeRemote(); Executions++;
            if (AfterRemote != null) await AfterRemote();
            return ExecuteResult;
        }
        public Task<bool> IsVersionAppliedAsync(AliPayCardUpgradeTask task) => Task.FromResult(VersionApplied || VersionCheck(task));
        public Task WriteLogAsync(AliPayCardUpgradeTask task, int level, string message)
        {
            BeforeLog?.Invoke(); Logs.Add((level, message)); return Task.CompletedTask;
        }
        public Task<ResponseModel> CompensateAsync(int limit)
        {
            Compensations++; CompensationLimit = limit; return Task.FromResult(new ResponseModel { Code = 1 });
        }
    }
}
