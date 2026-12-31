using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.TaskService;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json.Linq;
using Xunit;
using System.Reflection;
using System.Net.Http;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.Service.Tests.AliPay;

[Collection("AliPay app lookup")]
public class AliPayCardRollbackExecutorTests
{
    [Fact]
    public async Task ManualSkipRetainsOriginalFailedFactForMissingLocalRollbackRule()
    {
        var ops = MissingLocalOperations();
        var detail = FailedMissingLocalDetail();
        detail.ProcessState = ProcessState.Success;
        detail.Outcome = "Skipped";
        detail.ManualOperations.Add(new()
        {
            ID = "manual-1", BeforeState = ProcessState.Fail, BeforeOutcome = "Failed",
            AfterState = ProcessState.Success, AfterOutcome = "Skipped", Reason = "accepted"
        });
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);
        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Contains("本地会员卡缺失", result.Message);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Null(detail.RemoteAttemptCount);
    }

    [Fact]
    public async Task ManualSkipNeverOverridesExistingMigrationEvidenceInRollback()
    {
        var ops = MissingLocalOperations();
        ops.Card.AliPayMigrationPending = true;
        ops.Card.AliPayRequiredTemplateID = "project-31";
        var detail = FailedMissingLocalDetail();
        detail.ProcessState = ProcessState.Success;
        detail.Outcome = "Skipped";
        detail.ManualOperations.Add(new() { BeforeState = ProcessState.Fail, BeforeOutcome = "Failed",
            AfterState = ProcessState.Success, AfterOutcome = "Skipped" });
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);
        Assert.Equal(-1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
        Assert.True(ops.Card.AliPayMigrationPending);
        Assert.Equal("project-31", ops.Card.AliPayRequiredTemplateID);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("silver-30")]
    public async Task ConfirmedNoRemoteAttemptSkipsEvenWhenLocalCardIsMissing(string actual)
    {
        var ops = new RollbackOperations { Local = null };
        ops.Card.AliPayAppliedTemplateID = actual;
        ops.Card.AliPayMigrationPending = false;
        ops.Card.AliPayMigrationTaskID = 0;
        ops.Card.AliPayRequiredTemplateID = null;
        ops.Card.AliPayNextCompensationTime = null;
        var detail = Detail();
        detail.RemoteAttemptCount = 0;
        detail.AttemptCount = 4;

        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);

        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Contains("未发起远端升级", result.Message);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Equal(0, ops.ConfirmCalls);
        Assert.True(ops.Released);
    }

    [Theory]
    [InlineData(1L, 0L)]
    [InlineData(1L, 3L)]
    public async Task RecordedRemoteUpgradeCannotSkipFromMissingLocalCard(long? remote, long rollback)
    {
        var ops = new RollbackOperations { Local = null };
        ops.Card.AliPayAppliedTemplateID = "silver-30";
        ops.Card.AliPayMigrationPending = false;
        ops.Card.AliPayMigrationTaskID = 0;
        ops.Card.AliPayRequiredTemplateID = null;
        ops.Card.AliPayNextCompensationTime = null;
        var detail = Detail();
        detail.RemoteAttemptCount = remote;
        detail.RollbackAttemptCount = rollback;
        detail.ProcessState = ProcessState.Fail;
        detail.Outcome = "Failed";
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);
        Assert.Equal(-1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
    }

    [Theory]
    [InlineData(null, 0L, null)]
    [InlineData(null, 3L, null)]
    [InlineData(null, 3L, "silver-30")]
    [InlineData(0L, 3L, null)]
    [InlineData(0L, 3L, "silver-30")]
    public async Task FailedUpgradeWithMissingLocalCardAndNoMigrationSkipsAutomatically(
        long? remote, long rollbackAttempts, string actual)
    {
        var ops = MissingLocalOperations();
        ops.Card.AliPayAppliedTemplateID = actual;
        var detail = FailedMissingLocalDetail();
        detail.RemoteAttemptCount = remote;
        detail.RollbackAttemptCount = rollbackAttempts;
        var checks = 0;

        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail,
            () => { checks++; return Task.CompletedTask; });

        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Contains("本地会员卡缺失", result.Message);
        Assert.Contains("无需回滚", result.Message);
        Assert.DoesNotContain("未发起远端升级", result.Message);
        Assert.Equal(1, checks);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Equal(0, ops.ConfirmCalls);
        Assert.Equal(remote, detail.RemoteAttemptCount);
        Assert.Equal(rollbackAttempts, detail.RollbackAttemptCount);
        Assert.Equal(ProcessState.Fail, detail.ProcessState);
        Assert.Equal("本地会员卡缺失", detail.LastError);
        Assert.Equal(actual, ops.Card.AliPayAppliedTemplateID);
        Assert.Null(detail.RollbackTargetTemplateID);
        Assert.True(ops.Released);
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
    public async Task MissingLocalCardNeverOverridesMigrationOrRemoteEvidence(int evidence)
    {
        var ops = MissingLocalOperations();
        var detail = FailedMissingLocalDetail();
        if (evidence == 0) ops.Card.AliPayAppliedTemplateID = "project-31";
        if (evidence == 1) ops.Card.AliPayMigrationPending = true;
        if (evidence == 2) ops.Card.AliPayMigrationTaskID = 79;
        if (evidence == 3) ops.Card.AliPayRequiredTemplateID = "project-31";
        if (evidence == 4) ops.Card.AliPayNextCompensationTime = DateTime.Now;
        if (evidence == 5) ops.Card.AliPaySourceVersion = 31;
        if (evidence == 6) detail.RemoteAttemptCount = 1;
        if (evidence == 7) ops.Card.AliPayAppliedTemplateID = "another-31";

        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);

        Assert.Equal(-1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Equal(0, ops.ConfirmCalls);
        Assert.True(ops.Released);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task MissingLocalSkipRequiresOriginalFailedUpgradeAndMatchingTarget(int problem)
    {
        var ops = MissingLocalOperations();
        var detail = FailedMissingLocalDetail();
        if (problem == 0) detail.ProcessState = ProcessState.Success;
        if (problem == 1) detail.Outcome = "Success";
        if (problem == 2) detail.IsRollbackOnly = true;
        if (problem == 3) detail.TargetTemplateID = "other-31";
        if (problem == 4) detail.ProcessState = ProcessState.NotProcess;

        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);

        Assert.Equal(-1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
        Assert.Equal(0, ops.RemoteCalls);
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
    public async Task MissingLocalSkipRechecksLocalCardConfigurationIdentityAndLease(int change)
    {
        var ops = MissingLocalOperations();
        var detail = FailedMissingLocalDetail();
        var checkedParent = false;

        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, () =>
        {
            checkedParent = true;
            if (change == 0) ops.Local = new MallCard { MallID = 91, UID = 15, CardNo = "restored" };
            if (change == 1) ops.Config.CardVersion = 31;
            if (change == 2) ops.Config.UpgradeTaskID = 80;
            if (change == 3) ops.Card.AliPayCardUpdateVersion++;
            if (change == 4) ops.Card.RefID = "new-card";
            if (change == 5) ops.LeaseValid = false;
            if (change == 6) ops.Card.AliPayAppliedTemplateID = "project-31";
            if (change == 7) ops.Card.AliPayMigrationPending = true;
            return Task.CompletedTask;
        });

        Assert.True(checkedParent);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Equal(0, ops.ConfirmCalls);
        Assert.True(ops.Released);
    }

    [Fact]
    public async Task MissingLocalSkipDefersWhenParentLeaseCheckFails()
    {
        var ops = MissingLocalOperations();
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), FailedMissingLocalDetail(),
            () => throw new InvalidOperationException("父租约已失效"));
        Assert.Equal(2, result.Code);
        Assert.Equal("父租约已失效", result.Message);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.True(ops.Released);
    }

    [Fact]
    public async Task MismatchedLocalIdentityIsNotTreatedAsMissingLocalCard()
    {
        var ops = MissingLocalOperations();
        ops.Local = new MallCard { MallID = 91, UID = 16, CardNo = "other-user" };
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), FailedMissingLocalDetail(), null);
        Assert.Equal(-1, result.Code);
        Assert.Contains("身份不匹配", result.Message);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Fact]
    public async Task MissingLocalUpgradeFailureCompletesThroughTheExistingRollbackPeriod()
    {
        var ops = MissingLocalOperations();
        var f = new AliPayCardRollbackTspServiceTests.Fixture(1, new AliPayCardRollbackExecutor(ops));
        f.Task.ID = 79;
        f.Task.MallID = 91;
        f.Task.SuccessCount = 9;
        f.Task.FailCount = 2;
        var detail = FailedMissingLocalDetail();
        detail.RollbackState = 1;
        f.Details.Clear();
        f.Details.Add(detail);

        Assert.Equal(1, (await f.Service.RollbackAsync()).Code);

        Assert.Equal(3, detail.RollbackState);
        Assert.Contains("本地会员卡缺失", detail.RollbackLastError);
        Assert.Equal(1, f.Statistics.Skipped);
        Assert.Equal(0, f.Statistics.Failed);
        Assert.Equal(0, f.Statistics.Success);
        Assert.Equal(42, f.Finished);
        Assert.Equal(9, f.Task.SuccessCount);
        Assert.Equal(2, f.Task.FailCount);
        Assert.Equal(ProcessState.Fail, detail.ProcessState);
        Assert.Equal("本地会员卡缺失", detail.LastError);
        Assert.Equal(0, ops.RemoteCalls);
    }

    private static RollbackOperations MissingLocalOperations()
    {
        var ops = new RollbackOperations { Local = null };
        ops.Card.AliPayAppliedTemplateID = null;
        ops.Card.AliPaySourceVersion = 0;
        ops.Card.AliPayMigrationPending = false;
        ops.Card.AliPayMigrationTaskID = 0;
        ops.Card.AliPayRequiredTemplateID = null;
        ops.Card.AliPayNextCompensationTime = null;
        return ops;
    }

    private static AliPayCardUpgradeDetail FailedMissingLocalDetail()
    {
        var detail = Detail();
        detail.ProcessState = ProcessState.Fail;
        detail.Outcome = "Failed";
        detail.LastError = "本地会员卡缺失";
        detail.AttemptCount = 4;
        detail.RollbackAttemptCount = 3;
        return detail;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task ZeroRemoteAttemptsNeverOverrideAppliedOrPendingMigrationEvidence(int evidence)
    {
        var ops = new RollbackOperations();
        if (evidence != 0) ops.Card.AliPayAppliedTemplateID = "silver-30";
        if (evidence == 2)
        { ops.Card.AliPayMigrationPending = false; ops.Card.AliPayMigrationTaskID = 0; ops.Card.AliPayRequiredTemplateID = null; }
        var detail = Detail();
        detail.RemoteAttemptCount = 0;
        detail.IsRollbackOnly = evidence == 2;
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);
        Assert.Equal(1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
        Assert.Equal(1, ops.RemoteCalls);
    }

    [Fact]
    public async Task PriorCompensationEvidenceCannotSkipAfterPendingWasCleared()
    {
        var ops = new RollbackOperations { Local = null };
        ops.Card.AliPayAppliedTemplateID = "silver-30";
        ops.Card.AliPayMigrationPending = false;
        ops.Card.AliPayMigrationTaskID = 0;
        ops.Card.AliPayRequiredTemplateID = null;
        var detail = Detail();
        detail.RemoteAttemptCount = 0;
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);
        Assert.Equal(-1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
    }

    [Theory]
    [InlineData("CARD_NOT_EXIT", true)]
    [InlineData("SYSTEM_ERROR", false)]
    [InlineData("CARD_TEMPLATE_NOT_EXIST", false)]
    public async Task CurrentOpMissingCardResponseSkipsOnlyAfterSnapshotConfirmation(string subCode, bool skipped)
    {
        var ops = new RollbackOperations();
        var response = new Mc.OPService.ContractModel.AliResponseModel<string>
        {
            Code = Mc.OPService.Code.CodeEnum.Fail,
            Message = "(ali) Business Failed，会员卡不存在（40004_CARD_NOT_EXIT）",
            Body = new JObject { ["alipay_marketing_card_update_response"] = new JObject
                { ["code"] = "40004", ["sub_code"] = subCode } }.ToString()
        };
        var result = await WithOpResponse(response, async () =>
        {
            ops.SendResult = () => new AliPayCardRollbackOperations().SendAsync(91, "{}");
            return await Execute(ops);
        });

        Assert.Equal(skipped ? 1 : -1, result.Code);
        Assert.Equal(skipped ? 1 : 0, ops.MissingConfirmCalls);
        if (skipped)
        {
            Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
            Assert.Contains("卡不存在", result.Message);
            Assert.Null(ops.Card.AliPayAppliedTemplateID);
            Assert.False(ops.Card.AliPayMigrationPending);
            Assert.Equal(0, ops.Card.AliPayMigrationTaskID);
            Assert.Null(ops.Card.AliPayRequiredTemplateID);
        }
        else Assert.True(ops.Card.AliPayMigrationPending);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingCardWithFailedOrChangedCasRemainsFailure(bool changed)
    {
        var ops = new RollbackOperations { ConfirmSucceeded = changed };
        if (changed) ops.BeforeSend = () => ops.Card.AliPayCardUpdateVersion++;
        var response = new Mc.OPService.ContractModel.AliResponseModel<string>
        { Code = Mc.OPService.Code.CodeEnum.Fail,
            Body = "{\"alipay_marketing_card_update_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}" };
        var result = await WithOpResponse(response, async () =>
        {
            ops.SendResult = () => new AliPayCardRollbackOperations().SendAsync(91, "{}");
            return await Execute(ops);
        });
        Assert.Equal(-1, result.Code);
        Assert.Equal(1, ops.MissingConfirmCalls);
        Assert.True(ops.Card.AliPayMigrationPending);
        Assert.Equal("project-31", ops.Card.AliPayAppliedTemplateID);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-json")]
    [InlineData("{}")]
    [InlineData("{\"alipay_marketing_card_update_response\":{\"code\":\"20000\",\"sub_code\":\"CARD_NOT_EXIT\"}}")]
    [InlineData("{\"other_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}")]
    public async Task ErrorTextAloneOrUnverifiedBodyCannotCountAsMissingCard(string body)
    {
        var ops = new RollbackOperations();
        var response = new Mc.OPService.ContractModel.AliResponseModel<string>
        { Code = Mc.OPService.Code.CodeEnum.Fail, Body = body,
            Message = "(ali) Business Failed，会员卡不存在（40004_CARD_NOT_EXIT）" };
        var result = await WithOpResponse(response, async () =>
        {
            ops.SendResult = () => new AliPayCardRollbackOperations().SendAsync(91, "{}");
            return await Execute(ops);
        });
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, ops.MissingConfirmCalls);
        Assert.True(ops.Card.AliPayMigrationPending);
    }

    [Fact]
    public void MissingCardCasClearsResidualWithoutInventingALegacyTemplateOrDeletingTheRelation()
    {
        var card = new RollbackOperations().Card;
        var update = MallCardSNSRepo.BuildAliPayMissingRollbackUpdate(card, 79)
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).AsBsonDocument;
        var fields = update["$set"].AsBsonDocument;
        Assert.True(fields["AliPayAppliedTemplateID"].IsBsonNull);
        Assert.True(fields["AliPayRequiredTemplateID"].IsBsonNull);
        Assert.False(fields["AliPayMigrationPending"].AsBoolean);
        Assert.Equal(0L, fields["AliPayMigrationTaskID"].ToInt64());
        Assert.DoesNotContain("Status", fields.Names);
        Assert.DoesNotContain("AliPaySourceVersion", fields.Names);
        card.AliPayMigrationTaskID = 80;
        Assert.Throws<ArgumentException>(() => MallCardSNSRepo.BuildAliPayMissingRollbackUpdate(card, 79));
    }

    [Theory]
    [InlineData("{\"alipay_marketing_card_update_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}", true, true)]
    [InlineData("{\"alipay_marketing_card_update_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}", false, false)]
    [InlineData(null, true, false)]
    [InlineData("not-json", true, false)]
    [InlineData("{}", true, false)]
    [InlineData("{\"alipay_marketing_card_update_response\":{\"code\":\"20000\",\"sub_code\":\"CARD_NOT_EXIT\"}}", true, false)]
    [InlineData("{\"alipay_marketing_card_update_response\":{\"code\":\"40004\",\"sub_code\":\"SYSTEM_ERROR\"}}", true, false)]
    [InlineData("{\"other_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}", true, false)]
    public async Task ForwardMissingCardResponseIsPermanentOnlyForVerifiedUpgradeResponse(
        string body, bool migration, bool permanent)
    {
        const string error = "(ali) Business Failed，会员卡不存在（40004_CARD_NOT_EXIT）";
        var response = new Mc.OPService.ContractModel.AliResponseModel<string>
        { Code = Mc.OPService.Code.CodeEnum.Fail, Body = body, Message = error };
        var updates = new ForwardOperations
        { SendResult = () => new AliPayCardRollbackOperations().SendAsync(91, "{}") };
        var result = await WithOpResponse(response, () => AliPayCardUpdateCoordinator.UpdateAsync(
            updates.Card, "project-31", 0, null, migration, updates, 79));

        Assert.Equal(-1, result.Code);
        Assert.Equal(error, result.Message);
        Assert.Equal(permanent, result is AliPayCardUpdateResult { IsPermanentFailure: true });
        Assert.False(result is AliPayCardUpdateResult { IsSkipped: true });
        Assert.Equal(1, updates.RemoteCalls);
        Assert.Equal("silver-30", updates.Card.AliPayAppliedTemplateID);
        Assert.Equal(migration, updates.Card.AliPayMigrationPending);
    }

    private static async Task<ResponseModel> WithOpResponse(
        Mc.OPService.ContractModel.AliResponseModel<string> response, Func<Task<ResponseModel>> action)
    {
        var instance = typeof(Mc.OPService.Client.APIClient).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        var previous = instance.GetValue(null);
        using var rpc = new CardUpdateRpc(response);
        Mc.OPService.Client.APIClient.Init(rpc);
        try { return await action(); }
        finally { instance.SetValue(null, previous); }
    }

    private sealed class CardUpdateRpc : RpcHttpClient
    {
        private readonly Mc.OPService.ContractModel.AliResponseModel<string> response;
        public CardUpdateRpc(Mc.OPService.ContractModel.AliResponseModel<string> response) : base("http://op.test")
            => this.response = response;
        public override Task<TResult> InvokeAsync<TData, TResult>(string url, TData data = default,
            IDictionary<string, string> urlParameters = null, HttpMethod httpMethod = null, int? timeout = null)
            => Task.FromResult((TResult)(object)response);
        public override TResult Invoke<TData, TResult>(string url, TData data = default,
            IDictionary<string, string> urlParameters = null, HttpMethod httpMethod = null, int? timeout = null)
            => (TResult)(object)response;
    }

    [Fact]
    public async Task RollbackUsesCurrentGradeCardNumberAndAbsolutePoints()
    {
        var ops = new RollbackOperations();
        var beforeCalls = 0;
        var detail = Detail();
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, () =>
        {
            beforeCalls++;
            ops.Local.CardTypeID = 2;
            ops.Local.CardNo = "current-456";
            ops.Local.CardTitle = "Gold";
            ops.Local.Bonus = 62.5;
            return Task.CompletedTask;
        });

        Assert.Equal(1, result.Code);
        Assert.Equal(1, beforeCalls);
        Assert.Equal("remote-A", (string)ops.Payload["target_card_no"]);
        Assert.Equal("gold-30", (string)ops.Payload["card_info"]["template_id"]);
        Assert.Equal("current-456", (string)ops.Payload["card_info"]["external_card_no"]);
        Assert.Equal("Gold", (string)ops.Payload["card_info"]["level"]);
        Assert.Equal(62.5, (double)ops.Payload["card_info"]["point"]);
        Assert.Equal("0", (string)ops.Payload["merchant_card_msg_info"]["changed_point"]);
        Assert.Equal("gold-30", ops.Card.AliPayAppliedTemplateID);
        Assert.Equal("gold-30", detail.RollbackTargetTemplateID);
        Assert.Equal(30, ops.Card.AliPaySourceVersion);
        Assert.False(ops.Card.AliPayMigrationPending);
        Assert.Null(ops.Card.AliPayRequiredTemplateID);
        Assert.Equal(0, ops.Card.AliPayMigrationTaskID);
        Assert.True(ops.Released);
    }

    [Fact]
    public async Task RemoteFailureStillReportsTheChosenLegacyTemplateToThePeriod()
    {
        var ops = new RollbackOperations { RemoteSucceeded = false };
        var detail = Detail();
        var result = await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null);
        Assert.Equal(-1, result.Code);
        Assert.Equal("silver-30", detail.RollbackTargetTemplateID);
        Assert.True(detail.RollbackRequired);
        Assert.Equal(0, detail.RollbackAttemptCount);
        Assert.Equal(0, detail.RollbackState);
    }

    [Theory]
    [InlineData(Status.Freezed, true)]
    [InlineData(Status.Normal, false)]
    [InlineData(Status.Freezed, false)]
    public async Task FrozenAndUnboundCardsWithConfirmedNumberStillRollback(Status status, bool bound)
    {
        var ops = new RollbackOperations();
        ops.Local.Status = status;
        ops.Local.IsBindUser = bound;
        var result = await Execute(ops);
        Assert.Equal(1, result.Code);
        Assert.Equal(1, ops.RemoteCalls);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
    }

    [Fact]
    public async Task LateCopiedMigratedCardWithResetRoundCanRollbackAfterTheSameTaskReopens()
    {
        var ops = new RollbackOperations();
        var source = Clone(ops.Card);
        source.AliPayMigrationPending = false;
        source.AliPayRequiredTemplateID = null;
        AliPayCardUpdateCoordinator.ResetCopiedRound(ops.Card, source);
        Assert.Equal(0, ops.Card.AliPayMigrationTaskID);
        Assert.Null(ops.Card.AliPayRequiredTemplateID);
        Assert.Equal("project-31", ops.Card.AliPayAppliedTemplateID);
        Assert.Equal(1, (await Execute(ops)).Code);
        Assert.Equal(1, ops.RemoteCalls);
        Assert.Equal("silver-30", ops.Card.AliPayAppliedTemplateID);
        Assert.Equal(30, ops.Card.AliPaySourceVersion);
    }

    [Theory]
    [InlineData(Status.Deleted, false)]
    [InlineData(Status.Normal, true)]
    public async Task ClearlyDeletedOrLoggedOffLocalCardSkips(Status status, bool loggedOff)
    {
        var ops = new RollbackOperations();
        ops.Local.Status = status;
        ops.Local.IsLoginOff = loggedOff;
        var result = await Execute(ops);
        Assert.Equal(1, result.Code);
        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Contains(loggedOff ? "注销" : "删除", result.Message);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Equal(0, ops.ConfirmCalls);
    }

    [Fact]
    public async Task HistoricalSource31WithClearlyDeletedLocalCardSkipsFromObservedState()
    {
        var ops = new RollbackOperations();
        ops.Card.AliPaySourceVersion = 31;
        ops.Local.Status = Status.Deleted;
        var result = await Execute(ops);
        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Fact]
    public async Task DeletedOriginalSnsRelationSkipsWithoutAcquiringOrReplacingIt()
    {
        var ops = new RollbackOperations();
        ops.Card.Status = Status.Deleted;
        var result = await Execute(ops);
        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Equal(0, ops.AcquireCalls);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task UnknownOrMissingLocalCardNeverCountsAsSuccess(int problem)
    {
        var ops = new RollbackOperations();
        if (problem == 0) ops.Local = null;
        if (problem == 1) ops.Local.Status = (Status)987;
        if (problem == 2) ops.Local.CardNo = " ";
        if (problem == 3) ops.Local.UID = 16;
        var result = await Execute(ops);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task MissingDeletedOrNonLegacyCurrentGradeTemplateFails(int problem)
    {
        var ops = new RollbackOperations();
        if (problem == 0) ops.Grade = null;
        if (problem == 1) ops.Grade.IsDeleted = true;
        if (problem == 2) ops.Grade.CardVersion = 31;
        if (problem == 3) ops.Grade.MemberCardConfigID = 0;
        if (problem == 4) ops.Grade.MallID = 92;
        var result = await Execute(ops);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Theory]
    [InlineData("project-31")]
    [InlineData("silver-30")]
    [InlineData(null)]
    public async Task Native31SourceCannotBeDowngradedEvenWithRoundMetadata(string actual)
    {
        var ops = new RollbackOperations();
        ops.Card.AliPaySourceVersion = 31;
        ops.Card.AliPayAppliedTemplateID = actual;
        var result = await Execute(ops);
        Assert.Equal(-1, result.Code);
        Assert.Contains("来源", result.Message);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Theory]
    [InlineData(80L, "project-31", "project-31")]
    [InlineData(79L, "different-31", "project-31")]
    [InlineData(79L, "project-31", "different-31")]
    public async Task ForeignRoundOrAnother31TargetCannotBeOverwritten(long round, string required, string actual)
    {
        var ops = new RollbackOperations();
        ops.Card.AliPayMigrationTaskID = round;
        ops.Card.AliPayRequiredTemplateID = required;
        ops.Card.AliPayAppliedTemplateID = actual;
        Assert.Equal(-1, (await Execute(ops)).Code);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.Equal(actual, ops.Card.AliPayAppliedTemplateID);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(0, "silver-30")]
    [InlineData(30, "silver-30")]
    public async Task PersistedRollbackIntentAlwaysSendsEvenIfLocalTemplateIsAlready30(int source, string actual)
    {
        var ops = new RollbackOperations();
        ops.Card.AliPaySourceVersion = source;
        ops.Card.AliPayAppliedTemplateID = actual;
        ops.Card.AliPayMigrationTaskID = 0;
        ops.Card.AliPayMigrationPending = false;
        ops.Card.AliPayRequiredTemplateID = null;
        var detail = Detail();
        detail.RollbackRequired = true;
        detail.RollbackAttemptCount = 2;
        Assert.Equal(1, (await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null)).Code);
        Assert.Equal(1, ops.RemoteCalls);
        Assert.Equal(source, ops.Card.AliPaySourceVersion);
        Assert.True(detail.RollbackRequired);
        Assert.Equal(2, detail.RollbackAttemptCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FailedOpDoesNotConfirmOrClearMigration(bool throws)
    {
        var ops = new RollbackOperations { RemoteSucceeded = false, RemoteThrows = throws };
        Assert.Equal(-1, (await Execute(ops)).Code);
        Assert.Equal(0, ops.ConfirmCalls);
        Assert.True(ops.Card.AliPayMigrationPending);
        Assert.Equal("project-31", ops.Card.AliPayAppliedTemplateID);
        Assert.True(ops.Released);
    }

    [Fact]
    public async Task RemoteSuccessAndFailedConfirmationRemainRetryable()
    {
        var ops = new RollbackOperations { ConfirmSucceeded = false };
        Assert.Equal(-1, (await Execute(ops)).Code);
        Assert.Equal(1, ops.RemoteCalls);
        Assert.True(ops.Card.AliPayMigrationPending);
        ops.ConfirmSucceeded = true;
        Assert.Equal(1, (await Execute(ops)).Code);
        Assert.Equal(2, ops.RemoteCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Already30CardRepeatsAbsoluteUpdateAfterRemoteOrConfirmationFailure(bool confirmationFails)
    {
        var ops = new RollbackOperations();
        ops.Card.AliPayAppliedTemplateID = "silver-30";
        ops.RemoteSucceeded = confirmationFails;
        ops.ConfirmSucceeded = !confirmationFails;
        Assert.Equal(-1, (await Execute(ops)).Code);
        Assert.Equal("silver-30", ops.Card.AliPayAppliedTemplateID);
        Assert.True(ops.Card.AliPayMigrationPending);
        ops.RemoteSucceeded = true;
        ops.ConfirmSucceeded = true;
        Assert.Equal(1, (await Execute(ops)).Code);
        Assert.Equal(2, ops.RemoteCalls);
        Assert.Equal("silver-30", (string)ops.Payload["card_info"]["template_id"]);
        Assert.Equal(37.5, (double)ops.Payload["card_info"]["point"]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task IdentityLeaseTemplateAndRoundChangesBeforeRemoteBlockOp(int change)
    {
        var ops = new RollbackOperations();
        var result = await Execute(ops, () =>
        {
            if (change == 0) ops.Card.RefID = "new-card";
            if (change == 1) ops.LeaseValid = false;
            if (change == 2) ops.Card.AliPayAppliedTemplateID = "different-31";
            if (change == 3) ops.Card.AliPayMigrationTaskID = 80;
            if (change == 4) ops.Card.AliPayCardUpdateVersion++;
            return Task.CompletedTask;
        });
        Assert.NotEqual(1, result.Code);
        Assert.Equal(0, ops.RemoteCalls);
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
    public async Task RemoteSuccessCannotConfirmAgainstChangedSnapshot(int change)
    {
        var ops = new RollbackOperations();
        ops.BeforeSend = () =>
        {
            if (change == 0) ops.Card.AliPayAppliedTemplateID = "different-31";
            if (change == 1) ops.Card.AliPayCardUpdateVersion++;
            if (change == 2) ops.Card.AliPayMigrationTaskID = 80;
            if (change == 3) ops.LeaseValid = false;
            if (change == 4) ops.Card.AliPayRequiredTemplateID = "different-31";
            if (change == 5) ops.Card.AliPayMigrationPending = false;
            if (change == 6) ops.Card.AliPaySourceVersion = 31;
            if (change == 7) ops.Card.AliPayNextCompensationTime = DateTime.Now.AddHours(1);
        };
        Assert.Equal(-1, (await Execute(ops)).Code);
        Assert.Equal(1, ops.RemoteCalls);
        Assert.Equal(change != 5, ops.Card.AliPayMigrationPending);
    }

    [Theory]
    [InlineData(31, 79L)]
    [InlineData(30, 80L)]
    public async Task ConfigurationSwitchBeforeRemoteBlocksDowngrade(int version, long round)
    {
        var ops = new RollbackOperations();
        Assert.NotEqual(1, (await Execute(ops, () =>
        {
            ops.Config.CardVersion = version;
            ops.Config.UpgradeTaskID = round;
            return Task.CompletedTask;
        })).Code);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Fact]
    public async Task ParentFenceFailureDoesNotCallRemoteAndReleasesCardLease()
    {
        var ops = new RollbackOperations();
        var result = await Execute(ops, () => throw new AliPayCardUpdateDeferredException("父租约失效"));
        Assert.Equal(2, result.Code);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.True(ops.Released);
    }

    [Fact]
    public async Task PeriodBudgetOrParentLeaseExceptionDefersWithoutConsumingAnAutomaticFailure()
    {
        var ops = new RollbackOperations();
        var result = await Execute(ops, () => throw new InvalidOperationException("父租约失效"));
        Assert.Equal(2, result.Code);
        Assert.Equal(0, ops.RemoteCalls);
        Assert.True(ops.Released);
    }

    [Fact]
    public async Task SnsRelationDeletedAfterClaimSkipsTheExplicitlyInvalidatedOriginalCard()
    {
        var ops = new RollbackOperations();
        var result = await Execute(ops, () =>
        { ops.Card.Status = Status.Deleted; return Task.CompletedTask; });
        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Fact]
    public async Task UnclaimedDetailCannotSendOrChangeRollbackState()
    {
        var ops = new RollbackOperations();
        var detail = Detail();
        detail.RollbackRequired = false;
        Assert.Equal(-1, (await new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), detail, null)).Code);
        Assert.Equal(0, ops.AcquireCalls);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Fact]
    public async Task BusyCardDefersWithoutInvokingParentFence()
    {
        var ops = new RollbackOperations { Busy = true };
        var called = false;
        Assert.Equal(2, (await Execute(ops, () => { called = true; return Task.CompletedTask; })).Code);
        Assert.False(called);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Fact]
    public void RollbackCasIncludesLeaseVersionOriginalActualAndAllMigrationMetadata()
    {
        var card = new RollbackOperations().Card;
        card.AliPayCardUpdateVersion = 8;
        var now = DateTime.Now;
        var rendered = MallCardSNSRepo.BuildAliPayRollbackConfirmFilter(card, "lease-8", 79, now)
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry);
        var filter = rendered.ToJson();
        foreach (var field in new[] { "MallID", "UserID", "_id", "RefID", "SNSType", "Status",
            "AliPayCardUpdateToken", "AliPayCardUpdateExpiresAt", "AliPayCardUpdateVersion",
            "AliPayAppliedTemplateID", "AliPayMigrationTaskID", "AliPayRequiredTemplateID",
            "AliPayMigrationPending", "AliPaySourceVersion", "AliPayNextCompensationTime" })
            Assert.Contains(field, filter);
        Assert.Contains("lease-8", filter);
        Assert.Contains("project-31", filter);
        Assert.Contains("$gt", filter);
        var clauses = Conjuncts(rendered).ToList();
        Assert.Equal(91, clauses.Single(t => t.Contains("MallID"))["MallID"].ToInt64());
        Assert.Equal(15, clauses.Single(t => t.Contains("UserID"))["UserID"].ToInt64());
        Assert.Equal(23, clauses.Single(t => t.Contains("_id"))["_id"].ToInt64());
        Assert.Equal("remote-A", clauses.Single(t => t.Contains("RefID"))["RefID"].AsString);
        Assert.Equal("project-31", clauses.Single(t => t.Contains("AliPayAppliedTemplateID"))["AliPayAppliedTemplateID"].AsString);
        Assert.Equal(8, clauses.Single(t => t.Contains("AliPayCardUpdateVersion"))["AliPayCardUpdateVersion"].ToInt64());
        Assert.Equal(79, clauses.Single(t => t.Contains("AliPayMigrationTaskID"))["AliPayMigrationTaskID"].ToInt64());
        Assert.Equal("project-31", clauses.Single(t => t.Contains("AliPayRequiredTemplateID"))["AliPayRequiredTemplateID"].AsString);
        Assert.Equal(30, clauses.Single(t => t.Contains("AliPaySourceVersion"))["AliPaySourceVersion"].ToInt32());
        Assert.True(clauses.Single(t => t.Contains("AliPayMigrationPending"))["AliPayMigrationPending"].AsBoolean);
        Assert.Equal(new BsonDateTime(now), clauses.Single(t => t.Contains("AliPayCardUpdateExpiresAt"))["AliPayCardUpdateExpiresAt"]["$gt"]);

        static IEnumerable<BsonDocument> Conjuncts(BsonDocument document)
        {
            yield return document;
            if (document.TryGetValue("$and", out var parts))
                foreach (var part in parts.AsBsonArray)
                    foreach (var clause in Conjuncts(part.AsBsonDocument)) yield return clause;
        }
    }

    [Fact]
    public void RollbackCasSupportsMissingLegacyFieldsAndPreservesSourceAndHistory()
    {
        var card = new RollbackOperations().Card;
        card.AliPaySourceVersion = 0;
        card.AliPayMigrationTaskID = 0;
        card.AliPayRequiredTemplateID = null;
        card.AliPayMigrationPending = false;
        var filter = MallCardSNSRepo.BuildAliPayRollbackConfirmFilter(card, "lease", 79, DateTime.Now)
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("$exists", filter);
        var update = MallCardSNSRepo.BuildAliPayRollbackConfirmUpdate(card, "silver-30", 79)
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("silver-30", update);
        Assert.DoesNotContain("AliPaySourceVersion", update);
        Assert.DoesNotContain("CreateTime", update);
    }

    [Fact]
    public void RollbackUpdateCannotClearAnotherRoundsMigrationHistory()
    {
        var card = new RollbackOperations().Card;
        card.AliPayMigrationTaskID = 80;
        Assert.Throws<ArgumentException>(() => MallCardSNSRepo.BuildAliPayRollbackConfirmUpdate(card, "silver-30", 79));
        Assert.Equal(80, card.AliPayMigrationTaskID);
        Assert.Equal("project-31", card.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task ForwardMigrationPersistsIntentBeforeParentFenceAndLeavesItAfterLocalFailure()
    {
        var ops = new ForwardOperations { ConfirmSucceeded = false };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(ops.Card, "project-31", 0, () =>
        {
            Assert.Equal(1, ops.PreserveCalls);
            Assert.True(ops.Card.AliPayMigrationPending);
            Assert.Equal(79, ops.Card.AliPayMigrationTaskID);
            Assert.Equal("project-31", ops.Card.AliPayRequiredTemplateID);
            return Task.CompletedTask;
        }, true, ops, 79);
        Assert.Equal(-1, result.Code);
        Assert.Equal(1, ops.RemoteCalls);
        Assert.True(ops.Card.AliPayMigrationPending);
        Assert.Equal("silver-30", ops.Card.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task ForwardMigrationDoesNotSendWhenPreservingIntentFails()
    {
        var ops = new ForwardOperations { PreserveSucceeded = false };
        var beforeCalls = 0;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(ops.Card, "project-31", 0,
            () => { beforeCalls++; return Task.CompletedTask; }, true, ops, 79);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, beforeCalls);
        Assert.Equal(0, ops.RemoteCalls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExplicitMigrationWithoutRoundAlwaysPreservesIntentBeforeSend(bool preserveFails)
    {
        var ops = new ForwardOperations { PreserveSucceeded = !preserveFails };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(ops.Card, "project-31", 0,
            null, true, ops);
        Assert.Equal(preserveFails ? -1 : 1, result.Code);
        Assert.Equal(1, ops.PreserveCalls);
        Assert.Equal(preserveFails ? 0 : 1, ops.RemoteCalls);
        if (!preserveFails)
        {
            Assert.True(ops.Card.AliPayMigrationPending);
            Assert.Equal("project-31", ops.Card.AliPayRequiredTemplateID);
            var detail = Detail();
            detail.RemoteAttemptCount = 0;
            Assert.False(Mc.ClientUser.Repository.AliPay.AliPayCardRollbackRules.HasNoRemoteAttempt(Round(), ops.Card, detail));
        }
    }

    [Fact]
    public async Task ForwardMigrationPreservesTheAcquiredActualTemplateInsteadOfTheStaleInput()
    {
        var ops = new ForwardOperations();
        var old = Clone(ops.Card);
        ops.Card.AliPayAppliedTemplateID = "different-30";
        ops.Card.AliPayCardUpdateVersion = 8;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(old, "project-31", 0,
            null, true, ops, 79);
        Assert.Equal(1, result.Code);
        Assert.Equal(1, ops.PreserveCalls);
        Assert.Equal(1, ops.RemoteCalls);
    }

    private static AliPayCardUpgradeTask Round() => new()
    { ID = 79, MallID = 91, Status = 40, TaskModelVersion = 2, TargetTemplateID = "project-31" };

    private static AliPayCardUpgradeDetail Detail() => new()
    { ID = 101, TaskID = 79, MallID = 91, UserID = 15, MallCardSNSID = 23,
        RefID = "remote-A", TargetTemplateID = "project-31", RollbackRequired = true };

    private static Task<ResponseModel> Execute(RollbackOperations ops, Func<Task> beforeRemote = null)
        => new AliPayCardRollbackExecutor(ops).ExecuteAsync(Round(), Detail(), beforeRemote);

    private static MallCardSNS Clone(MallCardSNS card)
        => card == null ? null : BsonSerializer.Deserialize<MallCardSNS>(card.ToBsonDocument());

    private sealed class RollbackOperations : IAliPayCardRollbackOperations
    {
        public MallCardSNS Card { get; } = new()
        { ID = 23, MallID = 91, UserID = 15, RefID = "remote-A", SNSType = SNSType.AliPay,
            AliPayAppliedTemplateID = "project-31", AliPaySourceVersion = 30,
            AliPayMigrationTaskID = 79, AliPayRequiredTemplateID = "project-31",
            AliPayMigrationPending = true, AliPayNextCompensationTime = DateTime.Now.AddMinutes(5) };
        public MallCard Local { get; set; } = new()
        { ID = 99, MallID = 91, UID = 15, Status = Status.Normal, IsBindUser = true,
            CardTypeID = 1, CardNo = "local-123", CardTitle = "Silver", Bonus = 37.5 };
        public AliPayCRMConfig Config { get; } = new()
        { MallID = 91, CardVersion = 30, UpgradeTaskID = 79, UpgradeStatus = 40 };
        public MemberCardConfigSNS Grade { get; set; } = new()
        { MallID = 91, SNSType = SNSType.AliPay, MemberCardConfigID = 1, CardVersion = 30, RefID = "silver-30" };
        public bool Busy { get; set; }
        public bool LeaseValid { get; set; } = true;
        public bool RemoteSucceeded { get; set; } = true;
        public bool RemoteThrows { get; set; }
        public bool ConfirmSucceeded { get; set; } = true;
        public Func<Task<bool>> SendResult { get; set; }
        public int MissingConfirmCalls { get; private set; }
        public Action BeforeSend { get; set; }
        public int AcquireCalls { get; private set; }
        public int RemoteCalls { get; private set; }
        public int ConfirmCalls { get; private set; }
        public bool Released { get; private set; }
        public JObject Payload { get; private set; }

        public Task<AliPayCRMConfig> LoadConfigAsync(long mallId) => Task.FromResult(Config);
        public Task<MallCardSNS> LoadCardAsync(long mallId, long userId, long snsId, string refId)
            => Task.FromResult(Card.MallID == mallId && Card.UserID == userId && Card.ID == snsId && Card.RefID == refId
                ? Clone(Card) : null);
        public Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now)
        {
            AcquireCalls++;
            if (Busy) return Task.FromResult<MallCardSNS>(null);
            Card.AliPayCardUpdateToken = token;
            Card.AliPayCardUpdateExpiresAt = now.AddMinutes(15);
            Card.AliPayCardUpdateVersion++;
            return Task.FromResult(Clone(Card));
        }
        public Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now)
            => Task.FromResult(LeaseValid && Card.AliPayCardUpdateToken == token);
        public Task<MallCard> LoadLocalAsync(MallCardSNS card) => Task.FromResult(Local);
        public Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId)
            => Task.FromResult(new MemberCardConfigSNS
            { MallID = mallId, SNSType = SNSType.AliPay, RefID = templateId,
                CardVersion = templateId.EndsWith("-30") ? 30 : 31,
                MemberCardConfigID = templateId.EndsWith("-30") ? 1 : 0 });
        public Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId)
            => Task.FromResult(cardTypeId == 2 ? new MemberCardConfigSNS
            { MallID = mallId, SNSType = SNSType.AliPay, MemberCardConfigID = 2, CardVersion = 30, RefID = "gold-30" } : Grade);
        public Task<bool> SendAsync(long mallId, string payload)
        {
            RemoteCalls++;
            Payload = JObject.Parse(payload);
            BeforeSend?.Invoke();
            if (SendResult != null) return SendResult();
            if (RemoteThrows) throw new InvalidOperationException("OP拒绝回退");
            return Task.FromResult(RemoteSucceeded);
        }
        public Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
        {
            ConfirmCalls++;
            var live = Clone(Card);
            if (!ConfirmSucceeded || !LeaseValid || Card.RefID != card.RefID
                || Card.AliPayCardUpdateToken != token || !(Card.AliPayCardUpdateExpiresAt > now)
                || Card.AliPayCardUpdateVersion != card.AliPayCardUpdateVersion
                || Card.AliPayAppliedTemplateID != card.AliPayAppliedTemplateID
                || Card.AliPayMigrationTaskID != card.AliPayMigrationTaskID
                || Card.AliPayRequiredTemplateID != card.AliPayRequiredTemplateID
                || Card.AliPayMigrationPending != card.AliPayMigrationPending
                || Card.AliPaySourceVersion != card.AliPaySourceVersion
                || live.AliPayNextCompensationTime != card.AliPayNextCompensationTime)
                return Task.FromResult(false);
            Card.AliPayAppliedTemplateID = templateId;
            Card.AliPayMigrationPending = false;
            Card.AliPayMigrationTaskID = 0;
            Card.AliPayRequiredTemplateID = null;
            Card.AliPayNextCompensationTime = null;
            return Task.FromResult(true);
        }
        public Task ReleaseAsync(MallCardSNS card, string token)
        {
            Released = true;
            if (Card.AliPayCardUpdateToken == token)
            { Card.AliPayCardUpdateToken = null; Card.AliPayCardUpdateExpiresAt = null; }
            return Task.CompletedTask;
        }

        public Task<bool> ConfirmMissingAsync(MallCardSNS card, string token, long taskId, DateTime now)
        {
            MissingConfirmCalls++;
            return ConfirmAsync(card, token, null, taskId, now);
        }
    }

    private sealed class ForwardOperations : IAliPayCardUpdateOperations
    {
        public MallCardSNS Card { get; } = new()
        { ID = 23, MallID = 91, UserID = 15, RefID = "remote-A", SNSType = SNSType.AliPay,
            AliPayAppliedTemplateID = "silver-30", AliPaySourceVersion = 30 };
        public int PreserveCalls { get; private set; }
        public int RemoteCalls { get; private set; }
        public Func<Task<bool>> SendResult { get; set; }
        public bool PreserveSucceeded { get; set; } = true;
        public bool ConfirmSucceeded { get; set; } = true;
        public Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now)
        {
            Card.AliPayCardUpdateToken = token;
            Card.AliPayCardUpdateExpiresAt = now.AddMinutes(15);
            Card.AliPayCardUpdateVersion++;
            return Task.FromResult(Clone(Card));
        }
        public Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now) => Task.FromResult(true);
        public Task<MallCardSNS> LoadCardAsync(MallCardSNS card) => Task.FromResult(Clone(Card));
        public Task<MallCard> LoadLocalAsync(MallCardSNS card) => Task.FromResult(new MallCard
        { MallID = 91, UID = 15, CardNo = "local-123", IsBindUser = true, CardTypeID = 1 });
        public Task<MallCard> LoadLocalStateAsync(MallCardSNS card) => LoadLocalAsync(card);
        public Task<string> LoadCardTitleAsync(long mallId, long? cardTypeId) => Task.FromResult("银卡");
        public Task<string> LoadLocalChangeReasonAsync(MallCard local) => Task.FromResult<string>(null);
        public Task<bool> PreserveMigrationAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
        {
            PreserveCalls++;
            Assert.Equal(Card.AliPayCardUpdateVersion, card.AliPayCardUpdateVersion);
            Assert.Equal(Card.AliPayAppliedTemplateID, card.AliPayAppliedTemplateID);
            Assert.Equal(Card.AliPayCardUpdateToken, card.AliPayCardUpdateToken);
            if (!PreserveSucceeded) return Task.FromResult(false);
            Card.AliPayMigrationPending = true;
            Card.AliPayMigrationTaskID = taskId;
            Card.AliPayRequiredTemplateID = templateId;
            return Task.FromResult(true);
        }
        public Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId)
            => Task.FromResult(new MemberCardConfigSNS { MallID = mallId, RefID = templateId, CardVersion = 31 });
        public Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId)
            => Task.FromResult(new MemberCardConfigSNS { MallID = mallId, RefID = "silver-30", CardVersion = 30 });
        public Task<bool> SendAsync(long mallId, string payload)
        { RemoteCalls++; return SendResult?.Invoke() ?? Task.FromResult(true); }
        public Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
            => Task.FromResult(ConfirmSucceeded);
        public Task<bool> ConfirmRoutineAsync(MallCardSNS card, string token, string expectedTemplateId, string templateId, DateTime now)
            => Task.FromResult(true);
        public Task ReleaseAsync(MallCardSNS card, string token) => Task.CompletedTask;
    }
}
