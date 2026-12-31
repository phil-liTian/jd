using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardMigrationTests
{
    [Fact]
    public async Task Migration_uses_current_grade_title_with_the_fixed_target_template()
    {
        var operations = new CardOperations { CardTitle = "新金卡" };
        operations.Local.CardTitle = "体验卡";

        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations, 79);

        Assert.Equal(1, result.Code);
        Assert.Equal("新金卡", (string)operations.Payload["card_info"]["level"]);
        Assert.Equal("project-31", (string)operations.Payload["card_info"]["template_id"]);
        Assert.Equal("体验卡", operations.Local.CardTitle);
        Assert.Equal(1, operations.TitleReads);
    }

    [Fact]
    public async Task Missing_grade_title_does_not_send_or_permanently_fail_migration()
    {
        var operations = new CardOperations { CardTitle = null };
        var beforeCalls = 0;

        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            () => { beforeCalls++; return Task.CompletedTask; }, true, operations, 79);

        Assert.NotEqual(1, result.Code);
        Assert.Contains("等级配置", result.Message);
        Assert.False(result is AliPayCardUpdateResult update && update.IsPermanentFailure);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Equal(0, beforeCalls);
        Assert.False(operations.Confirmed);
    }

    [Fact]
    public void PendingRecoveryIsBoundedToCurrentMallNormalAliPay()
    {
        var filter = MallCardSNSRepo.BuildAliPayPendingFilter(91, 13);
        var json = filter.Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("MallID", json);
        Assert.Contains("91", json);
        Assert.Contains("AliPayMigrationPending", json);
        Assert.Contains("ID", json);
        Assert.Contains("13", json);
        Assert.Contains("SNSType", json);
        Assert.Contains("Status", json);
    }

    [Theory]
    [InlineData(79, true)]
    [InlineData(0, false)]
    [InlineData(80, false)]
    public void BoundPendingDoesNotLoseRecoveryBecauseOfItsSourceVersion(long taskId, bool expected)
    {
        var card = Card();
        card.AliPaySourceVersion = 31;
        card.AliPayMigrationTaskID = taskId;
        card.AliPayRequiredTemplateID = "project-31";
        Assert.Equal(expected, MallCardSNSRepo.PendingCandidate(91, 0, DateTime.Now, 79).Compile()(card));
    }

    [Fact]
    public void CardIdentityIncludesOriginalRefAndUser()
    {
        var filter = MallCardSNSRepo.BuildAliPayIdentityFilter(91, 15, 23, "remote-1");
        var json = filter.Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("remote-1", json);
        Assert.Contains("15", json);
        Assert.Contains("23", json);
        Assert.Contains("MallID", json);
    }

    [Fact]
    public async Task PreparingProjectTemplateDoesNotRedirectLegacyOpen()
    {
        var grade = new MemberCardConfigSNS { RefID = "legacy-grade", CardVersion = 30 };
        var project = new MemberCardConfigSNS { RefID = "project-31", CardVersion = 31 };
        Assert.Same(grade, await AlipayHelper.SelectOpenTemplateAsync(30,
            () => Task.FromResult(grade), () => Task.FromResult(project)));
        Assert.Same(project, await AlipayHelper.SelectOpenTemplateAsync(31,
            () => Task.FromResult(grade), () => Task.FromResult(project)));
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(-5, "-5")]
    public void ExactUpdateUsesCardRefAndAbsoluteCurrentValues(double bonusChange, string expectedChange)
    {
        var body = AlipayHelper.BuildExactCardUpdate("remote-A", "project-31", "local-123",
            37.5, "Gold", new DateTime(2024, 1, 2), bonusChange);
        var json = JObject.Parse(body);
        Assert.Equal("remote-A", (string)json["target_card_no"]);
        Assert.Equal("project-31", (string)json["card_info"]["template_id"]);
        Assert.Equal("local-123", (string)json["card_info"]["external_card_no"]);
        Assert.Equal(37.5, (double)json["card_info"]["point"]);
        Assert.Equal(expectedChange, (string)json["merchant_card_msg_info"]["changed_point"]);
    }

    [Theory]
    [InlineData(-100, 0)]
    [InlineData(-0.5, 0)]
    [InlineData(0, 0)]
    [InlineData(0.5, 0.5)]
    [InlineData(37.5, 37.5)]
    public async Task Migration_sends_nonnegative_bonus_without_changing_local_balance(double balance, double expectedPoint)
    {
        var operations = new CardOperations();
        operations.Local.Bonus = balance;

        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations, 79);

        Assert.Equal(1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Equal(expectedPoint, (double)operations.Payload["card_info"]["point"]);
        Assert.Equal("0", (string)operations.Payload["merchant_card_msg_info"]["changed_point"]);
        Assert.Equal(balance, operations.Local.Bonus);
        Assert.True(operations.Confirmed);
    }

    [Fact]
    public async Task BusyCardNeverCallsRemoteOrBeforeRemote()
    {
        var operations = new CardOperations { Busy = true };
        var called = false;
        var response = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            () => { called = true; return Task.CompletedTask; }, true, operations);
        Assert.Equal(2, response.Code);
        Assert.False(called);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task LostDetailLeaseBlocksRemoteAndLeavesPending()
    {
        var operations = new CardOperations();
        var response = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            () => throw new InvalidOperationException("detail lease lost"), true, operations);
        Assert.NotEqual(1, response.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.False(operations.Confirmed);
    }

    [Fact]
    public async Task SuccessConfirmsOnlyExactIdentityAfterRemote()
    {
        var operations = new CardOperations();
        var beforeCalls = 0;
        var response = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            () => { beforeCalls++; return Task.CompletedTask; }, true, operations);
        Assert.Equal(1, response.Code);
        Assert.Equal(1, beforeCalls);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.True(operations.Confirmed);
        Assert.Equal("remote-A", operations.ConfirmedRefId);
    }

    [Theory]
    [InlineData(Status.Freezed, true, false, "已冻结")]
    [InlineData(Status.Deleted, true, false, "已删除")]
    [InlineData(Status.Normal, false, false, "已解绑")]
    [InlineData(Status.Normal, true, true, "已注销")]
    public async Task ChangedLocalCardStateSkipsMigrationAndRecordsTheObservedReason(
        Status status, bool bound, bool loggedOff, string reason)
    {
        var operations = new CardOperations();
        operations.Local.Status = status;
        operations.Local.IsBindUser = bound;
        operations.Local.IsLoginOff = loggedOff;
        operations.ChangeReason = "CRM状态同步";
        var card = Card();
        card.AliPayMigrationPending = false;
        var beforeCalls = 0;

        var result = await AliPayCardUpdateCoordinator.UpdateAsync(card, "project-31", 0,
            () => { beforeCalls++; return Task.CompletedTask; }, true, operations, 79);

        Assert.Equal(1, result.Code);
        Assert.Contains(reason, result.Message);
        Assert.Contains("MallCardID=101", result.Message);
        if (status != Status.Normal) Assert.Contains("CRM状态同步", result.Message);
        else Assert.DoesNotContain("CRM状态同步", result.Message);
        Assert.True(Assert.IsType<AliPayCardUpdateResult>(result).IsSkipped);
        Assert.Equal(status == Status.Normal && loggedOff ? 0 : 1, operations.StateReads);
        Assert.Equal(0, beforeCalls);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.False(operations.Confirmed);
        Assert.Equal("grade-30", card.AliPayAppliedTemplateID);
        if (!loggedOff && status != Status.Deleted)
        {
            Assert.True(card.AliPayMigrationPending);
            Assert.Equal(79, card.AliPayMigrationTaskID);
            Assert.Equal("project-31", card.AliPayRequiredTemplateID);
            Assert.NotNull(card.AliPayNextCompensationTime);
        }
    }

    [Theory]
    [InlineData(Status.Freezed, true)]
    [InlineData(Status.Normal, false)]
    public async Task RecoverableStateCannotSkipBeforePendingIsPersisted(Status status, bool bound)
    {
        var operations = new CardOperations { PreserveSucceeded = false };
        operations.Local.Status = status;
        operations.Local.IsBindUser = bound;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations, 79);

        Assert.Equal(-1, result.Code);
        Assert.Contains("补偿", result.Message);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Theory]
    [InlineData(Status.Freezed, true, 0)]
    [InlineData(Status.Freezed, true, 30)]
    [InlineData(Status.Freezed, true, 31)]
    [InlineData(Status.Normal, false, 0)]
    [InlineData(Status.Normal, false, 30)]
    [InlineData(Status.Normal, false, 31)]
    public async Task RestoredLocalCardCompletesThePreservedMigration(Status status, bool bound, int sourceVersion)
    {
        var operations = new CardOperations();
        operations.Local.Status = status;
        operations.Local.IsBindUser = bound;
        var card = Card();
        card.AliPayMigrationPending = false;
        card.AliPaySourceVersion = sourceVersion;

        Assert.Equal(1, (await AliPayCardUpdateCoordinator.UpdateAsync(card, "project-31", 0,
            null, true, operations, 79)).Code);
        Assert.True(MallCardSNSRepo.PendingCandidate(91, 0, DateTime.Now.AddMinutes(10), 79).Compile()(card));
        Assert.Equal("grade-30", card.AliPayAppliedTemplateID);

        operations.Local.Status = Status.Normal;
        operations.Local.IsBindUser = true;
        Assert.Equal(1, (await AliPayCardUpdateCoordinator.UpdateAsync(card, "project-31", 0,
            null, true, operations, 79)).Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Equal("project-31", card.AliPayAppliedTemplateID);
        Assert.False(card.AliPayMigrationPending);
    }

    [Fact]
    public async Task RecheckUsesTheRestoredNormalLocalCard()
    {
        var operations = new CardOperations { MissingOnFirstRead = true };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations);
        Assert.Equal(1, result.Code);
        Assert.Equal(1, operations.StateReads);
        Assert.Equal(1, operations.RemoteCalls);
    }

    [Fact]
    public async Task MissingLocalRecordIsStillAnError()
    {
        var operations = new CardOperations { Local = null };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations);
        Assert.Equal(-1, result.Code);
        Assert.Equal("本地会员卡缺失", result.Message);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task NormalLocalCardWithoutCardNumberIsStillAnError(string cardNo)
    {
        var operations = new CardOperations();
        operations.Local.CardNo = cardNo;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.StateReads);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task UnknownLocalStatusDoesNotCountAsAnObservedStateChange()
    {
        var operations = new CardOperations();
        operations.Local.Status = (Status)987;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task LocalStateRecheckMustMatchTheOriginalMallAndUser()
    {
        var operations = new CardOperations();
        operations.Local.MallID = 92;
        operations.Local.Status = Status.Freezed;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task RoutineUpdateDoesNotTreatMissingLocalCardAsSuccessfulMigration()
    {
        var operations = new CardOperations();
        operations.Local.Status = Status.Freezed;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "grade-30", 0,
            null, false, operations);
        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.StateReads);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task MissingHistoryStillRecordsOnlyTheObservedLocalState()
    {
        var operations = new CardOperations { ChangeReason = null };
        operations.Local.Status = Status.Deleted;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations);
        Assert.Equal(1, result.Code);
        Assert.Contains("已删除", result.Message);
        Assert.DoesNotContain("CRM", result.Message);
    }

    [Theory]
    [InlineData(80, "project-31")]
    [InlineData(79, "other-31")]
    public async Task StateChangeCannotOverwriteAnotherRoundOrFixedTarget(long taskId, string target)
    {
        var operations = new CardOperations();
        operations.Local.Status = Status.Freezed;
        var card = Card();
        card.AliPayMigrationTaskID = taskId;
        card.AliPayRequiredTemplateID = target;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(card, "project-31", 0,
            null, true, operations, 79);
        Assert.Equal(-1, result.Code);
        Assert.Equal(taskId, card.AliPayMigrationTaskID);
        Assert.Equal(target, card.AliPayRequiredTemplateID);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Equal(0, operations.PreserveCalls);
    }

    [Fact]
    public async Task PendingUsesTheAcquiredSnapshotRatherThanTheEarlierCardRead()
    {
        var card = Card();
        var acquired = BsonSerializer.Deserialize<MallCardSNS>(card.ToBsonDocument());
        acquired.AliPayAppliedTemplateID = "different-30";
        acquired.AliPayCardUpdateVersion = 8;
        var operations = new CardOperations { AcquiredCard = acquired };
        operations.Local.Status = Status.Freezed;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(card, "project-31", 0,
            null, true, operations, 79);
        Assert.Equal(1, result.Code);
        Assert.Same(acquired, operations.PreservedCard);
        Assert.Equal("different-30", acquired.AliPayAppliedTemplateID);
        Assert.Equal("grade-30", card.AliPayAppliedTemplateID);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task StateReadOrPendingWriteExceptionCannotSettleAsSkipped(bool pendingWrite)
    {
        var operations = new CardOperations { StateReadThrows = !pendingWrite, PreserveThrows = pendingWrite };
        operations.Local.Status = Status.Freezed;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            null, true, operations, 79);
        Assert.Equal(-1, result.Code);
        Assert.IsNotType<AliPayCardUpdateResult>(result);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public void PreservingMigrationRequiresExactLeaseSnapshotAndDoesNotReplaceRemoteTemplate()
    {
        var card = Card();
        card.AliPayCardUpdateVersion = 8;
        var bson = MallCardSNSRepo.BuildAliPayMigrationPreserveFilter(card, "lease-8", "project-31", 79, DateTime.Now)
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry);
        var clauses = Conjuncts(bson).ToList();
        Assert.Equal("remote-A", clauses.Single(t => t.Contains("RefID"))["RefID"]);
        Assert.Equal("lease-8", clauses.Single(t => t.Contains("AliPayCardUpdateToken"))["AliPayCardUpdateToken"]);
        Assert.Equal(8, clauses.Single(t => t.Contains("AliPayCardUpdateVersion"))["AliPayCardUpdateVersion"].ToInt64());
        Assert.Equal("grade-30", clauses.Single(t => t.Contains("AliPayAppliedTemplateID"))["AliPayAppliedTemplateID"]);
        Assert.True(clauses.Single(t => t.Contains("AliPayCardUpdateExpiresAt"))["AliPayCardUpdateExpiresAt"].AsBsonDocument.Contains("$gt"));
        var json = bson.ToJson();
        Assert.Contains("AliPayRequiredTemplateID", json);
        Assert.Contains("project-31", json);
        Assert.Contains("$exists", json);

        static IEnumerable<BsonDocument> Conjuncts(BsonDocument filter)
        {
            yield return filter;
            if (filter.TryGetValue("$and", out var parts))
                foreach (var part in parts.AsBsonArray)
                    foreach (var clause in Conjuncts(part.AsBsonDocument)) yield return clause;
        }
    }

    [Fact]
    public void CompensationBindingProtectsTheExistingFixedTargetAndLegacyRoundFields()
    {
        var json = MallCardSNSRepo.BuildAliPayRequiredTemplateFilter(91, 15, 23, "remote-A", 79, "project-31")
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("AliPayRequiredTemplateID", json);
        Assert.Contains("project-31", json);
        Assert.Contains("AliPayMigrationTaskID", json);
        Assert.Contains("$exists", json);
    }

    [Fact]
    public async Task RoutineUpdateRechecksTemplateThroughInjectedOperations()
    {
        var operations = new CardOperations { LiveTemplate = "new-31" };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "grade-30", 0,
            null, false, operations);
        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Theory]
    [InlineData(20, 20, 30, 0)]
    [InlineData(30, 30, 31, 0)]
    [InlineData(21, 21, 30, 2)]
    [InlineData(22, 22, 30, 2)]
    [InlineData(90, 90, 30, 3)]
    public void CompensationUsesTheCurrentBoundRound(int configStatus, int taskStatus,
        int version, int expected)
    {
        var config = new AliPayCRMConfig { MallID = 91, UpgradeTaskID = 79,
            UpgradeStatus = configStatus, CardVersion = version };
        var round = new AliPayCardUpgradeTask { ID = 79, MallID = 91, Status = taskStatus,
            TargetTemplateID = "project-31", TaskModelVersion = 2 };
        Assert.Equal(expected, (int)AliPayCardMigrationBusiness.CheckCompensationRound(
            91, 79, "project-31", config, round));
        Assert.Equal(1, (int)AliPayCardMigrationBusiness.CheckCompensationRound(
            91, 79, "other-31", config, round));
        config.UpgradeTaskID = 80;
        Assert.Equal(configStatus == 90 ? 3 : 1, (int)AliPayCardMigrationBusiness.CheckCompensationRound(
            91, 79, "project-31", config, round));
    }

    [Fact]
    public void CopiedCardKeepsActualTemplateButDropsForeignRound()
    {
        var source = Card();
        source.AliPayRequiredTemplateID = "source-31";
        source.AliPayMigrationTaskID = 79;
        source.AliPaySourceVersion = 30;
        var copy = new MallCardSNS { AliPayRequiredTemplateID = "source-31", AliPayMigrationTaskID = 79,
            AliPayNextCompensationTime = DateTime.Now.AddDays(1) };
        AliPayCardUpdateCoordinator.ResetCopiedRound(copy, source);
        Assert.Equal("grade-30", copy.AliPayAppliedTemplateID);
        Assert.Null(copy.AliPayRequiredTemplateID);
        Assert.Equal(0, copy.AliPayMigrationTaskID);
        Assert.True(copy.AliPayMigrationPending);
        Assert.Null(copy.AliPayNextCompensationTime);
    }

    [Fact]
    public void ClearPendingRequiresSameRoundAndExpectedTarget()
    {
        var json = MallCardSNSRepo.BuildAliPayPendingClearFilter(91, 15, 23,
            "remote-A", 79, "project-31")
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("AliPayMigrationTaskID", json);
        Assert.Contains("79", json);
        Assert.Contains("AliPayRequiredTemplateID", json);
        Assert.Contains("project-31", json);
    }

    [Fact]
    public void DeferredForeignCardLetsNextCardReceiveNextCyclesSingleSlot()
    {
        var now = new DateTime(2026, 10, 22, 10, 0, 0);
        var cards = new[]
        {
            new MallCardSNS { ID = 10, MallID = 91, SNSType = SNSType.AliPay,
                AliPayMigrationPending = true, AliPaySourceVersion = 30,
                AliPayMigrationTaskID = 78, AliPayRequiredTemplateID = "old-31" },
            new MallCardSNS { ID = 11, MallID = 91, SNSType = SNSType.AliPay,
                AliPayMigrationPending = true, AliPaySourceVersion = 30,
                AliPayMigrationTaskID = 77, AliPayRequiredTemplateID = "older-31" }
        };
        var first = cards.Where(MallCardSNSRepo.ForeignPendingCandidate(91, 79, now).Compile())
            .OrderBy(c => c.ID).Take(1).Single();
        Assert.Equal(10, first.ID);
        first.AliPayNextCompensationTime = now.AddMinutes(5);
        var next = cards.Where(MallCardSNSRepo.ForeignPendingCandidate(91, 79, now.AddMinutes(1)).Compile())
            .OrderBy(c => c.ID).Take(1).Single();
        Assert.Equal(11, next.ID);
        var filter = MallCardSNSRepo.BuildForeignRoundDeferFilter(91, 15, 10,
            "remote-A", 78, "old-31")
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("AliPayMigrationTaskID", filter);
        Assert.Contains("78", filter);
        Assert.Contains("AliPayRequiredTemplateID", filter);
        Assert.Contains("old-31", filter);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(79L)]
    public void ResetForeignAppliedCardDoesNotConsumeEverySingleSlotCycle(long oldTaskId)
    {
        var now = new DateTime(2026, 10, 23, 10, 0, 0);
        var cards = new[]
        {
            new MallCardSNS { ID = 10, MallID = 91, SNSType = SNSType.AliPay,
                AliPayMigrationPending = true, AliPaySourceVersion = 30,
                AliPayMigrationTaskID = oldTaskId, AliPayAppliedTemplateID = "project-31" },
            new MallCardSNS { ID = 11, MallID = 91, SNSType = SNSType.AliPay,
                AliPayMigrationPending = true, AliPaySourceVersion = 30,
                AliPayMigrationTaskID = 0, AliPayAppliedTemplateID = "grade-30" }
        };
        var candidate = MallCardSNSRepo.PendingCandidate(91, 0, now, 79).Compile();
        var first = cards.Where(candidate).OrderBy(c => c.ID).Take(1).Single();
        Assert.Equal(10, first.ID);
        var filter = MallCardSNSRepo.BuildUnboundAppliedPendingClearFilter(91, first.UserID,
            first.ID, first.RefID, oldTaskId, "project-31")
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("AliPayAppliedTemplateID", filter);
        Assert.Contains("project-31", filter);
        Assert.Contains("AliPayMigrationTaskID", filter);
        Assert.Contains(oldTaskId.ToString(), filter);
        Assert.Contains("AliPayRequiredTemplateID", filter);
        Assert.Contains("AliPayMigrationPending", filter);
        Assert.DoesNotContain("$or", filter);
        first.AliPayMigrationPending = false;
        Assert.Equal(11, cards.Where(MallCardSNSRepo.PendingCandidate(91, 0,
                now.AddMinutes(1), 79).Compile()).OrderBy(c => c.ID).Take(1).Single().ID);
    }

    [Fact]
    public async Task PausedBeforeRemoteDoesNotCallOpAndDoesNotConfirmPending()
    {
        var operations = new CardOperations();
        var response = await AliPayCardUpdateCoordinator.UpdateAsync(Card(), "project-31", 0,
            () => throw new AliPayCardUpdateDeferredException("轮次已暂停"), true, operations);
        Assert.Equal(2, response.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.False(operations.Confirmed);
    }

    [Theory]
    [InlineData(AliPayCardMigrationBusiness.CompensationRoundState.Obsolete, 1, "Skipped", false)]
    [InlineData(AliPayCardMigrationBusiness.CompensationRoundState.Deferred, 2, "升级轮次暂停或待恢复", false)]
    [InlineData(AliPayCardMigrationBusiness.CompensationRoundState.Canceled, 1, "Skipped", true)]
    public async Task QueuedCompensationCannotMigrateAfterRoundStops(
        AliPayCardMigrationBusiness.CompensationRoundState state, int code, string message, bool cleared)
    {
        var operations = new CompensationOperations { State = state, Card = Card() };
        operations.Card.AliPayMigrationTaskID = 79;
        operations.Card.AliPayRequiredTemplateID = "project-31";
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(code, result.Code);
        Assert.Equal(message, result.Message);
        Assert.Equal(cleared, operations.Cleared);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task QueuedCompensationChecksRoundAgainImmediatelyBeforeRemote()
    {
        var operations = new CompensationOperations { State = AliPayCardMigrationBusiness.CompensationRoundState.Active,
            Card = Card() };
        operations.Card.AliPayMigrationTaskID = 79;
        operations.Card.AliPayRequiredTemplateID = "project-31";
        operations.OnSecondRead = () => operations.State = AliPayCardMigrationBusiness.CompensationRoundState.Deferred;
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.True(operations.Card.AliPayMigrationPending);
    }

    [Fact]
    public async Task QueuedCompensationRejectsChangedCardTarget()
    {
        var operations = new CompensationOperations { State = AliPayCardMigrationBusiness.CompensationRoundState.Active,
            Card = Card() };
        operations.Card.AliPayMigrationTaskID = 79;
        operations.Card.AliPayRequiredTemplateID = "project-31";
        operations.OnThirdRead = () => operations.Card.AliPayRequiredTemplateID = "next-round";
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Fact]
    public async Task ParentLeaseBusyDoesNotBeginMigration()
    {
        var operations = ActiveCompensation();
        operations.ParentBusy = true;
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.False(operations.ParentReleased);
        Assert.True(operations.Card.AliPayMigrationPending);
    }

    [Fact]
    public async Task CancelCannotStartWhileCompensationHoldsParentLease()
    {
        var operations = ActiveCompensation();
        operations.BeforeSend = () =>
        {
            Assert.True(operations.ParentHeld);
            Assert.False(operations.TryCancelParent());
        };
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.True(operations.ParentReleased);
    }

    [Fact]
    public async Task ExpiredParentLeaseStopsOpEvenWhenRoundReadsActive()
    {
        var operations = ActiveCompensation();
        operations.OnThirdRead = () => operations.ParentRenewable = false;
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.True(operations.ParentReleased);
    }

    private static CompensationOperations ActiveCompensation()
    {
        var operations = new CompensationOperations { State = AliPayCardMigrationBusiness.CompensationRoundState.Active,
            Card = Card() };
        operations.Card.AliPayMigrationTaskID = 79;
        operations.Card.AliPayRequiredTemplateID = "project-31";
        return operations;
    }

    [Theory]
    [InlineData(ProcessState.Fail, "Failed", 1)]
    [InlineData(ProcessState.Fail, null, 1)]
    [InlineData(ProcessState.Processing, null, 2)]
    public async Task QueuedCompensationCannotBypassFailedOrExecutingUpgradeDetail(
        ProcessState processState, string outcome, int code)
    {
        var operations = ActiveCompensation();
        operations.UpgradeDetail = new AliPayCardUpgradeDetail
            { ProcessState = processState, Outcome = outcome };

        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);

        Assert.Equal(code, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.False(operations.ParentHeld);
        Assert.True(operations.Card.AliPayMigrationPending);
        Assert.Equal("project-31", operations.Card.AliPayRequiredTemplateID);
        Assert.Equal("grade-30", operations.Card.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task CompensationRechecksUpgradeFailureBeforeRemoteAndAllowsManualRetry()
    {
        var operations = ActiveCompensation();
        operations.UpgradeDetail = new AliPayCardUpgradeDetail { ProcessState = ProcessState.NotProcess };
        operations.OnThirdRead = () =>
        {
            operations.UpgradeDetail.ProcessState = ProcessState.Fail;
            operations.UpgradeDetail.Outcome = "Failed";
        };
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.True(operations.Card.AliPayMigrationPending);

        operations.UpgradeDetail.ProcessState = ProcessState.NotProcess;
        operations.UpgradeDetail.Outcome = "Retry";
        result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
    }

    [Fact]
    public async Task ManualSkipRetainsMigrationEvidenceAndBlocksQueuedCompensation()
    {
        var operations = ActiveCompensation();
        operations.UpgradeDetail = new AliPayCardUpgradeDetail
        {
            ProcessState = ProcessState.Success, Outcome = "Skipped",
            ManualOperations = new()
            {
                new() { BeforeState = ProcessState.Fail, BeforeOutcome = "Failed",
                    AfterState = ProcessState.Success, AfterOutcome = "Skipped" }
            }
        };
        var result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.True(operations.Card.AliPayMigrationPending);

        operations.UpgradeDetail.ManualOperations.Clear();
        result = await AliPayCardMigrationBusiness.ExecuteCompensationAsync(91, 15, 23,
            "remote-A", "project-31", 79, operations);
        Assert.Equal(1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
    }

    private sealed class CompensationOperations : IAliPayCompensationOperations
    {
        public AliPayCardMigrationBusiness.CompensationRoundState State { get; set; }
        public MallCardSNS Card { get; set; }
        public AliPayCardUpgradeDetail UpgradeDetail { get; set; }
        public Task<AliPayCardUpgradeDetail> GetUpgradeDetailAsync(long mallId, long userId, long snsId,
            string refId, string templateId, long taskId) => Task.FromResult(UpgradeDetail);
        public Action OnSecondRead { get; set; }
        public Action OnThirdRead { get; set; }
        public Action BeforeSend { get; set; }
        public bool ParentBusy { get; set; }
        public bool ParentRenewable { get; set; } = true;
        public bool ParentHeld { get; private set; }
        public bool ParentReleased { get; private set; }
        public bool TryCancelParent() => !ParentHeld;
        public int RemoteCalls { get; private set; }
        public bool Cleared { get; private set; }
        private int reads;
        public Task<AliPayCardMigrationBusiness.CompensationRoundState> GetRoundStateAsync(long mallId,
            long taskId, string templateId)
        {
            if (++reads == 2) OnSecondRead?.Invoke();
            if (reads == 3) OnThirdRead?.Invoke();
            return Task.FromResult(State);
        }
        public Task<bool> AcquireParentAsync(long mallId, long taskId, string templateId, string token)
        {
            ParentHeld = !ParentBusy;
            return Task.FromResult(ParentHeld);
        }
        public Task<bool> RenewParentAsync(long mallId, long taskId, string templateId, string token)
            => Task.FromResult(ParentHeld && ParentRenewable);
        public Task ReleaseParentAsync(long taskId, string token)
        {
            ParentHeld = false;
            ParentReleased = true;
            return Task.CompletedTask;
        }
        public Task<MallCardSNS> GetCardAsync(long mallId, long userId, long snsId, string refId)
            => Task.FromResult(Card);
        public Task ClearCanceledAsync(MallCardSNS card, long taskId, string templateId)
        {
            Cleared = true;
            card.AliPayMigrationPending = false;
            return Task.CompletedTask;
        }
        public async Task<ResponseModel> MigrateAsync(long mallId, long userId, long snsId, string refId,
            string templateId, long taskId, Func<Task> beforeRemote)
        {
            try { await beforeRemote(); }
            catch (AliPayCardUpdateDeferredException ex) { return new ResponseModel { Code = 2, Message = ex.Message }; }
            BeforeSend?.Invoke();
            RemoteCalls++;
            return new ResponseModel();
        }
    }

    private static MallCardSNS Card() => new()
    {
        ID = 23, MallID = 91, UserID = 15, RefID = "remote-A", SNSType = SNSType.AliPay,
        AliPayAppliedTemplateID = "grade-30", AliPayMigrationPending = true
    };

    internal sealed class CardOperations : IAliPayCardUpdateOperations
    {
        public bool Busy { get; set; }
        public int RemoteCalls { get; private set; }
        public Exception SendError { get; set; }
        public bool Confirmed { get; private set; }
        public string ConfirmedRefId { get; private set; }
        public string LiveTemplate { get; set; }
        public MallCard Local { get; set; } = new()
        {
            ID = 101, MallID = 91, UID = 15, IsBindUser = true,
            CardTypeID = 2, CardNo = "local-123", CardTitle = "Gold", Bonus = 37.5
        };
        public string CardTitle { get; set; } = "Gold";
        public int TitleReads { get; private set; }
        public JObject Payload { get; private set; }
        public bool MissingOnFirstRead { get; set; }
        public bool PreserveSucceeded { get; set; } = true;
        public bool PreserveThrows { get; set; }
        public bool StateReadThrows { get; set; }
        public MallCardSNS AcquiredCard { get; set; }
        public MallCardSNS PreservedCard { get; private set; }
        public int PreserveCalls { get; private set; }
        public string ChangeReason { get; set; }
        public int StateReads { get; private set; }
        public Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now)
        {
            card = AcquiredCard ?? card;
            card.AliPayCardUpdateToken = token;
            card.AliPayCardUpdateExpiresAt = now.AddMinutes(15);
            card.AliPayCardUpdateVersion++;
            return Task.FromResult(Busy ? null : card);
        }
        public Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now) => Task.FromResult(true);
        public Task<MallCardSNS> LoadCardAsync(MallCardSNS card) => Task.FromResult(new MallCardSNS
        {
            AliPayAppliedTemplateID = LiveTemplate ?? card.AliPayAppliedTemplateID
        });
        public Task<MallCard> LoadLocalAsync(MallCardSNS card)
            => Task.FromResult(MissingOnFirstRead || Local?.Status != Status.Normal || !Local.IsBindUser
                ? null : Local);
        public Task<MallCard> LoadLocalStateAsync(MallCardSNS card)
        {
            StateReads++;
            if (StateReadThrows) throw new InvalidOperationException("state read failed");
            return Task.FromResult(Local);
        }
        public Task<string> LoadLocalChangeReasonAsync(MallCard local) => Task.FromResult(ChangeReason);
        public Task<string> LoadCardTitleAsync(long mallId, long? cardTypeId)
        {
            Assert.Equal(91, mallId);
            Assert.Equal(Local.CardTypeID, cardTypeId);
            TitleReads++;
            return Task.FromResult(CardTitle);
        }
        public Task<bool> PreserveMigrationAsync(MallCardSNS card, string token, string templateId,
            long taskId, DateTime now)
        {
            PreserveCalls++;
            PreservedCard = card;
            if (PreserveThrows) throw new InvalidOperationException("pending write failed");
            if (!PreserveSucceeded) return Task.FromResult(false);
            card.AliPayMigrationPending = true;
            card.AliPayMigrationTaskID = taskId;
            card.AliPayRequiredTemplateID = templateId;
            card.AliPayNextCompensationTime = now.AddMinutes(5);
            return Task.FromResult(true);
        }
        public Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId)
            => Task.FromResult(new MemberCardConfigSNS { MallID = mallId, RefID = templateId,
                CardVersion = templateId == "project-31" ? 31 : 30 });
        public Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId)
            => Task.FromResult(new MemberCardConfigSNS { MallID = mallId, RefID = "grade-30" });
        public Task<bool> SendAsync(long mallId, string payload)
        {
            Payload = JObject.Parse(payload);
            RemoteCalls++;
            if (SendError != null) throw SendError;
            return Task.FromResult(true);
        }
        public Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
        {
            Confirmed = true;
            ConfirmedRefId = card.RefID;
            card.AliPayAppliedTemplateID = templateId;
            card.AliPayMigrationPending = false;
            return Task.FromResult(true);
        }
        public Task<bool> ConfirmRoutineAsync(MallCardSNS card, string token, string expectedTemplateId,
            string templateId, DateTime now) => Task.FromResult(true);
        public Task ReleaseAsync(MallCardSNS card, string token) => Task.CompletedTask;
    }
}
