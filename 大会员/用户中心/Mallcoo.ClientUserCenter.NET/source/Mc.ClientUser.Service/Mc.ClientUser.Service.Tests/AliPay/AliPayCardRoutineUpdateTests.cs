using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardRoutineUpdateTests
{
    [Theory]
    [InlineData("silver-30")]
    [InlineData("project-31")]
    public async Task Consume_order_reaches_remote_payload_and_survives_failed_send(string applied)
    {
        var operations = new CardOperations(applied) { RemoteSucceeded = false };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), null, 12.5,
            null, false, operations, tradeNo: "alipay-order");
        Assert.Equal(-1, result.Code);
        Assert.Equal("alipay-order", (string)JObject.Parse((string)operations.Payload["ext_info"])["trade_no"]);
        Assert.Equal("12.5", (string)operations.Payload["merchant_card_msg_info"]["changed_point"]);

        operations.RemoteSucceeded = true;
        result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), null, 12.5,
            null, false, operations, tradeNo: "alipay-order");
        Assert.Equal(1, result.Code);
        Assert.Equal(2, operations.RemoteCalls);
        Assert.Equal("alipay-order", (string)JObject.Parse((string)operations.Payload["ext_info"])["trade_no"]);
        Assert.Equal(37.5, (double)operations.Payload["card_info"]["point"]);
    }

    [Fact]
    public async Task Rewrite_ignores_trade_context_and_point_change()
    {
        var operations = new CardOperations("project-31");
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "project-31", 12.5,
            null, false, operations, rewriteExternalCardNo: true, tradeNo: "unrelated-order");
        Assert.Equal(1, result.Code);
        Assert.Null(operations.Payload["ext_info"]);
        Assert.Null(operations.Payload["merchant_card_msg_info"]);
    }

    [Fact]
    public async Task Migration_does_not_send_a_consume_order()
    {
        var operations = new CardOperations("silver-30") { PreserveMigrationSucceeded = true };
        operations.Local.MallID = operations.State.MallID;
        operations.Local.UID = operations.State.UserID;
        operations.Local.Status = Status.Normal;
        operations.Local.IsBindUser = true;
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "project-31", 0,
            null, true, operations, tradeNo: "unrelated-order");
        Assert.Equal(1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Null(operations.Payload["ext_info"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Project_card_update_and_rewrite_use_current_grade_title(bool rewrite)
    {
        var operations = new CardOperations("project-31");
        operations.Local.CardTitle = "体验卡";
        operations.CardTitle = "金卡";

        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "project-31", 0,
            null, false, operations, rewriteExternalCardNo: rewrite);

        Assert.Equal(1, result.Code);
        Assert.Equal("金卡", (string)operations.Payload["card_info"]["level"]);
        Assert.Equal("体验卡", operations.Local.CardTitle);
        Assert.Equal(1, operations.TitleReads);

        operations.CardTitle = "铂金卡";
        result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "project-31", 0,
            null, false, operations, rewriteExternalCardNo: rewrite);
        Assert.Equal(1, result.Code);
        Assert.Equal("铂金卡", (string)operations.Payload["card_info"]["level"]);
        Assert.Equal(2, operations.TitleReads);
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(false, " ")]
    [InlineData(true, null)]
    [InlineData(true, " ")]
    public async Task Missing_current_grade_title_blocks_project_update_and_rewrite(bool rewrite, string title)
    {
        var operations = new CardOperations("project-31") { CardTitle = title };

        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "project-31", 0,
            null, false, operations, rewriteExternalCardNo: rewrite);

        Assert.NotEqual(1, result.Code);
        Assert.Contains("等级配置", result.Message);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Equal("project-31", operations.State.AliPayAppliedTemplateID);
        Assert.Null(operations.State.AliPayCardUpdateToken);
    }

    [Fact]
    public async Task Legacy_update_keeps_existing_title_source()
    {
        var operations = new CardOperations("silver-30") { CardTitle = null };

        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(1, result.Code);
        Assert.Equal(operations.Local.CardTitle, (string)operations.Payload["card_info"]["level"]);
        Assert.Equal(0, operations.TitleReads);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task LegacyCardWithoutAppliedTemplateUpdatesAndRecordsTheSuccessfulTemplate(string applied)
    {
        var operations = new CardOperations(applied);
        var result = await UpdateAsync(operations, "gold-30");

        Assert.Equal(1, result.Code);
        Assert.Equal("gold-30", (string)operations.Payload["card_info"]["template_id"]);
        Assert.Equal("gold-30", operations.State.AliPayAppliedTemplateID);
        Assert.Equal(0, operations.MigrationConfirmCalls);
    }

    [Fact]
    public async Task MissingBsonFieldAllowsRepeatedRoutineUpdates()
    {
        var operations = new CardOperations(null);
        var document = operations.State.ToBsonDocument();
        document.Remove("AliPayAppliedTemplateID");
        operations.State = BsonSerializer.Deserialize<MallCardSNS>(document);

        Assert.Equal(1, (await UpdateAsync(operations, "gold-30")).Code);
        Assert.Equal(1, (await UpdateAsync(operations, "gold-30")).Code);
        Assert.Equal(2, operations.RemoteCalls);
        Assert.Equal("gold-30", operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task GradeChangeReplacesTheOld30TemplateAndPreservesMigrationMetadata()
    {
        var operations = new CardOperations("silver-30");
        var nextTime = operations.State.AliPayNextCompensationTime;
        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(1, result.Code);
        Assert.Equal("gold-30", (string)operations.Payload["card_info"]["template_id"]);
        Assert.Equal("金卡", (string)operations.Payload["card_info"]["level"]);
        Assert.Equal("gold-30", operations.State.AliPayAppliedTemplateID);
        Assert.True(operations.State.AliPayMigrationPending);
        Assert.Equal("project-31", operations.State.AliPayRequiredTemplateID);
        Assert.Equal(79, operations.State.AliPayMigrationTaskID);
        Assert.Equal(30, operations.State.AliPaySourceVersion);
        Assert.Equal(nextTime, operations.State.AliPayNextCompensationTime);
        Assert.Equal(0, operations.MigrationConfirmCalls);
    }

    [Fact]
    public async Task MigrationCompletedBeforeAcquisitionUsesTheLockedProjectTemplate()
    {
        var operations = new CardOperations("silver-30");
        operations.BeforeAcquire = () => operations.State.AliPayAppliedTemplateID = "project-31";

        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(1, result.Code);
        Assert.Equal("project-31", (string)operations.Payload["card_info"]["template_id"]);
        Assert.Equal("project-31", operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task AppliedProjectIsKeptEvenWhenSourceVersionIs30()
    {
        var operations = new CardOperations("project-31");
        var result = await UpdateAsync(operations, "project-31");

        Assert.Equal(1, result.Code);
        Assert.Equal("project-31", (string)operations.Payload["card_info"]["template_id"]);
        Assert.Equal(30, operations.State.AliPaySourceVersion);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(null, true)]
    [InlineData("silver-30", false)]
    [InlineData("silver-30", true)]
    public async Task RemoteFailureDoesNotRecordTheTargetTemplate(string applied, bool throws)
    {
        var operations = new CardOperations(applied) { RemoteSucceeded = false, RemoteThrows = throws };
        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(-1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Equal(applied, operations.State.AliPayAppliedTemplateID);
        Assert.True(operations.State.AliPayMigrationPending);
    }

    [Fact]
    public async Task TemplateChangeBeforeRemoteDefersWithoutSending()
    {
        var operations = new CardOperations("silver-30");
        var result = await UpdateAsync(operations, "silver-30",
            () => { operations.State.AliPayAppliedTemplateID = "project-31"; return Task.CompletedTask; });

        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Equal("project-31", operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task TemplateChangeDuringRemoteCannotBeConfirmedAsRoutineSuccess()
    {
        var operations = new CardOperations("silver-30");
        operations.BeforeSend = () => operations.State.AliPayAppliedTemplateID = "project-31";

        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(-1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Equal("project-31", operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task LeaseLossBeforeRemoteDoesNotSendOrConfirm()
    {
        var operations = new CardOperations("silver-30") { LeaseValid = false };
        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Equal("silver-30", operations.State.AliPayAppliedTemplateID);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("silver-30")]
    public async Task LeaseLossDuringRemoteLeavesAppliedAndMigrationMetadataUnchanged(string applied)
    {
        var operations = new CardOperations(applied);
        operations.BeforeSend = () => operations.State.AliPayCardUpdateExpiresAt = DateTime.Now.AddSeconds(-1);

        var result = await UpdateAsync(operations, "gold-30");

        Assert.Equal(-1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Equal(applied, operations.State.AliPayAppliedTemplateID);
        Assert.True(operations.State.AliPayMigrationPending);
        Assert.Equal("project-31", operations.State.AliPayRequiredTemplateID);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ClearedLeaseOrReplacedHolderDuringRemoteCannotConfirmTheRoutineTarget(bool clearedLease)
    {
        var operations = new CardOperations(null);
        operations.BeforeSend = () =>
        {
            if (clearedLease) operations.State.AliPayCardUpdateExpiresAt = null;
            else operations.State.AliPayCardUpdateToken = "new-holder";
        };

        var result = await UpdateAsync(operations, "gold-30");

        Assert.Equal(-1, result.Code);
        Assert.Equal(1, operations.RemoteCalls);
        Assert.Null(operations.State.AliPayAppliedTemplateID);
        Assert.True(operations.State.AliPayMigrationPending);
        if (!clearedLease) Assert.Equal("new-holder", operations.State.AliPayCardUpdateToken);
    }

    [Fact]
    public async Task GradeIsSelectedAfterAcquisition()
    {
        var operations = new CardOperations("silver-30");
        operations.Local.CardTypeID = 1;
        operations.BeforeAcquire = () => operations.Local.CardTypeID = 2;

        var result = await UpdateAsync(operations, "silver-30");

        Assert.Equal(1, result.Code);
        Assert.Equal("gold-30", (string)operations.Payload["card_info"]["template_id"]);
    }

    [Fact]
    public async Task MissingGradeTemplateDoesNotGuessThePreparedProjectTemplate()
    {
        var operations = new CardOperations(null) { GradeTemplateAvailable = false };
        var result = await UpdateAsync(operations, "project-31");

        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Null(operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task MissingAppliedProjectRecordDoesNotFallBackTo30()
    {
        var operations = new CardOperations("project-31") { AppliedTemplateAvailable = false };
        var result = await UpdateAsync(operations, "project-31");

        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Equal("project-31", operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task Source31WithoutAppliedTemplateCannotBeRewrittenTo30()
    {
        var operations = new CardOperations(null);
        operations.State.AliPaySourceVersion = 31;
        var result = await UpdateAsync(operations, "gold-30");

        Assert.Equal(-1, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
        Assert.Null(operations.State.AliPayAppliedTemplateID);
    }

    [Fact]
    public async Task CardNoRewriteKeepsTheAppliedTemplateAndMigrationMetadata()
    {
        var operations = new CardOperations("project-31") { GradeTemplateAvailable = false };
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "project-31", 0,
            null, false, operations, rewriteExternalCardNo: true);

        Assert.Equal(1, result.Code);
        Assert.Equal("project-31", (string)operations.Payload["card_info"]["template_id"]);
        Assert.Equal("local-123", (string)operations.Payload["card_info"]["external_card_no"]);
        Assert.Matches(@"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$", (string)operations.Payload["occur_time"] ?? "");
        Assert.Null(operations.Payload["merchant_card_msg_info"]);
        Assert.Null(operations.Payload["ext_info"]);
        Assert.Equal("project-31", operations.State.AliPayAppliedTemplateID);
        Assert.True(operations.State.AliPayMigrationPending);
        Assert.Equal(79, operations.State.AliPayMigrationTaskID);
        Assert.Equal(0, operations.MigrationConfirmCalls);
    }

    [Fact]
    public async Task CardNoRewriteCannotSendWithAStaleAppliedTemplate()
    {
        var operations = new CardOperations("silver-30");
        operations.BeforeAcquire = () => operations.State.AliPayAppliedTemplateID = "project-31";
        var result = await AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), "silver-30", 0,
            null, false, operations, rewriteExternalCardNo: true);

        Assert.Equal(2, result.Code);
        Assert.Equal(0, operations.RemoteCalls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("silver-30")]
    public void RoutineConfirmationRequiresExactIdentityLiveLeaseAndOriginalAppliedValue(string applied)
    {
        var now = new DateTime(2026, 10, 27, 8, 0, 0, DateTimeKind.Utc);
        var filter = MallCardSNSRepo.BuildAliPayRoutineConfirmFilter(91, 15, 23, "remote-A", "holder", applied, now)
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry);

        Assert.Equal(91, filter["MallID"].ToInt64());
        Assert.Equal(15, filter["UserID"].ToInt64());
        Assert.Equal(23, filter["_id"].ToInt64());
        Assert.Equal("remote-A", filter["RefID"].AsString);
        Assert.Equal((int)SNSType.AliPay, filter["SNSType"].ToInt32());
        Assert.Equal((int)Status.Normal, filter["Status"].ToInt32());
        Assert.Equal("holder", filter["AliPayCardUpdateToken"].AsString);
        Assert.Equal(new BsonDateTime(now), filter["AliPayCardUpdateExpiresAt"]["$gt"]);
        Assert.Equal(applied == null ? BsonNull.Value : new BsonString(applied), filter["AliPayAppliedTemplateID"]);
        Assert.False(filter.Contains("AliPayMigrationTaskID"));
        Assert.False(filter.Contains("AliPayMigrationPending"));
    }

    private static Task<ResponseModel> UpdateAsync(CardOperations operations, string templateId,
        Func<Task> beforeRemote = null)
        => AliPayCardUpdateCoordinator.UpdateAsync(Clone(operations.State), templateId, 0,
            beforeRemote, false, operations);

    private static MallCardSNS Clone(MallCardSNS card)
        => BsonSerializer.Deserialize<MallCardSNS>(card.ToBsonDocument());

    private sealed class CardOperations : IAliPayCardUpdateOperations
    {
        public MallCardSNS State { get; set; }
        public bool RemoteSucceeded { get; set; } = true;
        public bool RemoteThrows { get; set; }
        public bool LeaseValid { get; set; } = true;
        public bool AppliedTemplateAvailable { get; set; } = true;
        public bool GradeTemplateAvailable { get; set; } = true;
        public bool PreserveMigrationSucceeded { get; set; }
        public string CardTitle { get; set; } = "金卡";
        public int TitleReads { get; private set; }
        public MallCard Local { get; } = new()
        {
            CardNo = "local-123", CardTypeID = 2, CardTitle = "金卡", Bonus = 37.5
        };
        public Action BeforeAcquire { get; set; }
        public Action BeforeSend { get; set; }
        public int RemoteCalls { get; private set; }
        public int MigrationConfirmCalls { get; private set; }
        public JObject Payload { get; private set; }

        public CardOperations(string applied)
        {
            State = new MallCardSNS
            {
                ID = 23, MallID = 91, UserID = 15, RefID = "remote-A", SNSType = SNSType.AliPay,
                AliPayAppliedTemplateID = applied, AliPaySourceVersion = 30,
                AliPayMigrationPending = true, AliPayMigrationTaskID = 79,
                AliPayRequiredTemplateID = "project-31", AliPayNextCompensationTime = DateTime.Now.AddHours(1)
            };
        }

        public Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now)
        {
            BeforeAcquire?.Invoke();
            State.AliPayCardUpdateToken = token;
            State.AliPayCardUpdateExpiresAt = now.AddMinutes(15);
            return Task.FromResult(Clone(State));
        }

        public Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now)
            => Task.FromResult(LeaseValid);
        public Task<MallCardSNS> LoadCardAsync(MallCardSNS card) => Task.FromResult(Clone(State));
        public Task<MallCard> LoadLocalAsync(MallCardSNS card) => Task.FromResult(Local);
        public Task<string> LoadCardTitleAsync(long mallId, long? cardTypeId)
        {
            Assert.Equal(State.MallID, mallId);
            Assert.Equal(Local.CardTypeID, cardTypeId);
            TitleReads++;
            return Task.FromResult(CardTitle);
        }
        public Task<MallCard> LoadLocalStateAsync(MallCardSNS card) => Task.FromResult(Local);
        public Task<string> LoadLocalChangeReasonAsync(MallCard local) => Task.FromResult<string>(null);
        public Task<bool> PreserveMigrationAsync(MallCardSNS card, string token, string templateId,
            long taskId, DateTime now) => Task.FromResult(PreserveMigrationSucceeded);
        public Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId)
            => Task.FromResult(!AppliedTemplateAvailable ? null : new MemberCardConfigSNS
            {
                MallID = mallId, RefID = templateId, CardVersion = templateId == "project-31" ? 31 : 30
            });
        public Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId)
            => Task.FromResult(!GradeTemplateAvailable ? null : new MemberCardConfigSNS
            {
                MallID = mallId, RefID = cardTypeId == 1 ? "silver-30" : "gold-30",
                MemberCardConfigID = cardTypeId, CardVersion = 30
            });
        public Task<bool> SendAsync(long mallId, string payload)
        {
            Payload = JObject.Parse(payload);
            RemoteCalls++;
            BeforeSend?.Invoke();
            if (RemoteThrows) throw new InvalidOperationException("支付宝改卡失败");
            return Task.FromResult(RemoteSucceeded);
        }
        public Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
        {
            MigrationConfirmCalls++;
            return Task.FromResult(true);
        }
        public Task<bool> ConfirmRoutineAsync(MallCardSNS card, string token, string expectedTemplateId,
            string templateId, DateTime now)
        {
            if (!LeaseValid || State.AliPayCardUpdateToken != token || !(State.AliPayCardUpdateExpiresAt > now)
                || State.AliPayAppliedTemplateID != expectedTemplateId)
                return Task.FromResult(false);
            State.AliPayAppliedTemplateID = templateId;
            return Task.FromResult(true);
        }
        public Task ReleaseAsync(MallCardSNS card, string token)
        {
            if (State.AliPayCardUpdateToken == token)
            {
                State.AliPayCardUpdateToken = null;
                State.AliPayCardUpdateExpiresAt = null;
            }
            return Task.CompletedTask;
        }
    }
}
