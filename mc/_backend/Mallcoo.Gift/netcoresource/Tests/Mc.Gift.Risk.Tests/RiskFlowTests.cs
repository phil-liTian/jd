using System.Net;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.Service.Risk;
using Mc.Gift.Entity;
using Mc.Gift.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Mc.Gift.Risk.Tests;
[CollectionDefinition("Risk serial", DisableParallelization = true)]
public class SerialCollection
{
}

[Collection("Risk serial")]
public class RiskFlowTests
{
    private static ExchangeRequest Request() => new ExchangeRequest
    {
        MallID = 7,
        UID = 8,
        GID = 9,
        Count = 2,
        BlackBox = "test-box",
        IP = "203.0.113.10"
    };
    private static GiftInfo Gift() => new GiftInfo
    {
        ID = 9,
        Name = "test gift",
        MarketPrice = 12.34
    };
    private static GiftRiskRule Rule(string disposal = "VERIFY") => new GiftRiskRule
    {
        ID = 3,
        MallID = 7,
        Gifts = new()
        {
            new()
            {
                GiftID = 9,
                LossAmount = 5.25m
            }
        },
        Levels = Enumerable.Range(1, 5).Select(level => new GiftRiskRuleLevel { RiskLevel = level, DisposalType = disposal, BlockMessage = "blocked" }).ToList()
    };
    [Fact]
    public async Task UnmatchedRuleDoesNotCreateQueryOrReport()
    {
        var fixture = new Fixture(null);
        var result = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", DateTime.Now);
        Assert.Null(result.Record);
        Assert.Null(result.Response);
        Assert.Equal(0, fixture.Records.Creates);
        Assert.Equal(0, fixture.Client.Calls);
        Assert.Empty(fixture.Reports.Messages);
    }

    [Theory]
    [InlineData(null, "token")]
    [InlineData(" ", null)]
    public async Task MissingCredentialsStopBeforeCreate(string box, string token)
    {
        var fixture = new Fixture(Rule());
        var request = Request();
        request.BlackBox = box;
        request.BehaviorToken = token;
        var result = await fixture.Control.EvaluateAsync(request, Gift(), "123", DateTime.Now);
        Assert.Equal(0, result.Response.Code);
        Assert.Equal(0, fixture.Records.Creates);
        Assert.Equal(0, fixture.Client.Calls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("optional-token")]
    public async Task BehaviorTokenIsOptionalAndOmittedWhenEmpty(string token)
    {
        var fixture = new Fixture(Rule());
        var request = Request();
        request.BehaviorToken = token;
        var result = await fixture.Control.EvaluateAsync(request, Gift(), "123", DateTime.Now);
        Assert.NotNull(result.Record);
        Assert.Equal(1, fixture.Client.Calls);
        var json = JObject.Parse(JsonConvert.SerializeObject(fixture.Client.Request));
        if (string.IsNullOrWhiteSpace(token))
            Assert.Null(json["behavior_token"]);
        else
            Assert.Equal(token, json["behavior_token"].Value<string>());
    }

    [Fact]
    public async Task InitialStorageFailureStopsQuery()
    {
        var fixture = new Fixture(Rule());
        fixture.Records.FailCreate = true;
        var result = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", DateTime.Now);
        Assert.Equal("系统繁忙，请稍后重试", result.Response.Message);
        Assert.Equal(0, fixture.Client.Calls);
    }

    [Theory]
    [InlineData(1, "ALLOWED")]
    [InlineData(2, "VERIFY")]
    [InlineData(3, "BLOCKED")]
    [InlineData(4, "ALLOWED")]
    [InlineData(5, "VERIFY")]
    public async Task UsesFirstRiskLevelAndConfiguredDisposition(int level, string disposal)
    {
        var fixture = new Fixture(Rule(disposal));
        fixture.Client.Level = level;
        var result = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", DateTime.Now);
        Assert.Equal(level, result.Record.RiskLevel);
        Assert.Equal(disposal, result.Record.DisposalType);
        Assert.Equal(disposal == "BLOCKED" ? "blocked" : null, result.Record.BlockMessage);
        Assert.Equal(disposal == "ALLOWED", result.Response == null);
        Assert.Equal(disposal == "BLOCKED" ? 10.5m : 0m, result.Record.BlockedLossAmount);
        Assert.Single(fixture.Reports.Messages);
    }

    [Fact]
    public async Task FailFailPassKeepsFirstEventAndReportsFourMessages()
    {
        var fixture = new Fixture(Rule());
        var request = Request();
        var first = await fixture.Control.EvaluateAsync(request, Gift(), "123", DateTime.Now);
        request.RiskEventID = first.Record.ID;
        fixture.Rules.Rule = Rule("BLOCKED"); // editing a rule must not change a pending event
        var record = await fixture.Control.GetVerificationEventAsync(request);
        Assert.Equal(414, (await fixture.Control.SubmitVerificationResultAsync(record, new VerifySlideTokenCRequest { VerifyToken = "rejected-token" })).Code);
        Assert.Equal(10.5m, record.BlockedLossAmount);
        await fixture.Control.SubmitVerificationResultAsync(record, new VerifySlideTokenCRequest { VerifyToken = "rejected-token" });
        Assert.Null(await fixture.Control.SubmitVerificationResultAsync(record, new VerifySlideTokenCRequest { VerifyToken = "accepted-token" }));
        Assert.Equal(0m, record.BlockedLossAmount);
        Assert.Equal("PASS", record.VerifyResult);
        Assert.Equal(4, fixture.Reports.Messages.Count);
        Assert.Equal(1, fixture.Client.Calls);
        Assert.Equal(1, fixture.Rules.Matches);
        Assert.All(fixture.Reports.Messages, message => Assert.Equal(record.ID, message.BusinessID));
        Assert.Null(fixture.Reports.Messages[0].VerificationResult);
        Assert.Equal("无结果", fixture.Reports.Messages[1].VerificationResult);
        Assert.Equal(10.5m, fixture.Reports.Messages[1].LossAmount);
        Assert.Equal("通过", fixture.Reports.Messages[3].VerificationResult);
        Assert.Null(fixture.Reports.Messages[3].LossAmount);
        Assert.Equal(4, fixture.Records.Saves);
    }

    [Fact]
    public async Task MissingCredentialsDoNotReuseStoredPassOrReport()
    {
        var fixture = new Fixture(Rule());
        var first = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", DateTime.Now);
        await fixture.Control.SubmitVerificationResultAsync(first.Record, new VerifySlideTokenCRequest { VerifyToken = "accepted-token" });
        var calls = fixture.SlideCaptcha.Calls;
        var result = await fixture.Control.SubmitVerificationResultAsync(first.Record, null);
        Assert.Equal(calls, fixture.SlideCaptcha.Calls);
        Assert.Equal(414, result.Code);
        Assert.Equal(2, fixture.Reports.Messages.Count);
        Assert.Equal("PASS", first.Record.VerifyResult);
    }

    [Fact]
    public async Task OtherUserCannotContinueEvent()
    {
        var fixture = new Fixture(Rule());
        var first = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", DateTime.Now);
        var request = Request();
        request.RiskEventID = first.Record.ID;
        request.UID = 99;
        await Assert.ThrowsAsync<ArgumentException>(() => fixture.Control.GetVerificationEventAsync(request));
    }

    [Fact]
    public async Task QueryPayloadUsesCentsAndSamePreOrderEventID()
    {
        var fixture = new Fixture(Rule());
        var first = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", new DateTime(2026, 10, 14, 12, 30, 0));
        var query = fixture.Client.Request;
        Assert.Equal(2468, query.OrderAmount);
        Assert.Equal(first.Record.ID, query.OrderID);
        Assert.Equal(query.OrderID, query.BusinessID);
        var json = JObject.Parse(JsonConvert.SerializeObject(query));
        Assert.Equal("GIFT", json["businessType"]);
        Assert.Equal("ORDER_SUBMIT_FOR_USER", json["businessScene"]);
        Assert.Equal("test-box", json["blackBox"]);
        Assert.Null(json["black_box"]);
        Assert.Null(json["behavior_token"]);
        Assert.Equal("203.0.113.10", json["ip"]);
        Assert.Equal(JTokenType.String, json["merchandiseInfo"].Type);
        Assert.Equal("2026-10-14 12:30:00", json["orderTime"]);
    }

    [Fact]
    public void PublisherUsesRouteThenExchangeAndSwallowsFailure()
    {
        var publisher = new GiftRiskReportService(new GiftRiskOptions());
        var record = new GiftRiskRecord
        {
            ID = "gift-test",
            DisposalType = "BLOCKED",
            DisposalMethod = "拦截提交",
            DisposalTime = DateTime.Now,
            Count = 1
        };
        publisher.Publish(record);
        Assert.Equal("mbp.riskcenter.topic", GiftMangerService.mqclient.Exchange);
        Assert.Equal("mbp.riskcenter.RISK_DISPOSAL_RESULT", GiftMangerService.mqclient.Route);
        Assert.Equal(0m, JObject.Parse(GiftMangerService.mqclient.Message)["lossAmount"].Value<decimal>());
        GiftMangerService.mqclient.Fail = true;
        try
        {
            publisher.Publish(record);
        }
        finally
        {
            GiftMangerService.mqclient.Fail = false;
        }
    }

    internal class FakeRules : GiftRiskRuleRepo
    {
        public GiftRiskRule Rule;
        public int Matches;
        public FakeRules(GiftRiskRule rule) : base(null, null)
        {
            Rule = rule;
        }

        public override Task<GiftRiskRule> MatchAsync(long mall, long gift, DateTime time)
        {
            Matches++;
            return Task.FromResult(Rule);
        }
    }

    internal class FakeRecords : GiftRiskRecordRepo
    {
        public GiftRiskRecord Record;
        public int Creates, Saves;
        public bool FailCreate, FailPaid;
        public decimal? PaidBonus, PaidMoney;
        public FakeRecords() : base(null, null)
        {
        }

        public override Task CreateAsync(GiftRiskRecord record)
        {
            Creates++;
            if (FailCreate)
            {
                throw new IOException();
            }

            Record = record;
            return Task.CompletedTask;
        }

        public override Task SaveDisposalAsync(GiftRiskRecord record)
        {
            Saves++;
            Record = record;
            return Task.CompletedTask;
        }

        public override Task<GiftRiskRecord> GetEventAsync(string id, long mall, long uid) => Task.FromResult(Record?.ID == id && Record.MallID == mall && Record.UID == uid ? Record : null);
        public override Task<bool> SetPaidBonusAsync(string id, decimal value)
        {
            if (FailPaid)
            {
                throw new IOException();
            }

            PaidBonus = value;
            return Task.FromResult(true);
        }

        public override Task<bool> SetPaidMoneyAsync(string id, decimal value)
        {
            if (FailPaid)
            {
                throw new IOException();
            }

            PaidMoney = value;
            return Task.FromResult(true);
        }

        public override Task<bool> AssociateOrderAsync(string id, long orderID, string orderNo)
        {
            if (FailPaid)
            {
                throw new IOException();
            }

            return Task.FromResult(true);
        }
    }

    internal class FakeClient : RiskCenterClient
    {
        public int Calls, Level = 1;
        public RiskQueryRequest Request;
        public FakeClient() : base(null, new GiftRiskOptions())
        {
        }

        public override Task QueryAsync(RiskQueryRequest request, GiftRiskRecord record)
        {
            Calls++;
            Request = request;
            record.RiskLevel = Level;
            return Task.CompletedTask;
        }
    }

    internal class FakeReports : GiftRiskReportService
    {
        public List<RiskDispositionMessage> Messages = new();
        public FakeReports() : base(new GiftRiskOptions())
        {
        }

        public override void Publish(GiftRiskRecord record) => Messages.Add(RiskDispositionMessage.FromRecord(record));
    }

    internal class FakeSlideCaptcha : SlideCaptchaClient
    {
        public int Calls;
        public FakeSlideCaptcha() : base(null, new GiftRiskOptions()) { }

        public override Task<string> VerifyAsync(VerifySlideTokenCRequest request, string eventID)
        {
            Calls++;
            return Task.FromResult(request.VerifyToken == "accepted-token" ? "PASS" :
                request.VerifyToken == "rejected-token" ? "FAIL" : null);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("rejected-token")]
    [InlineData("accepted-token")]
    public async Task UnavailableVerificationKeepsLatestResultAndDoesNotSaveOrReport(string previousToken)
    {
        var fixture = new Fixture(Rule());
        var first = await fixture.Control.EvaluateAsync(Request(), Gift(), "123", DateTime.Now);
        if (previousToken != null)
            await fixture.Control.SubmitVerificationResultAsync(first.Record, new VerifySlideTokenCRequest { VerifyToken = previousToken });
        var saves = fixture.Records.Saves;
        var reports = fixture.Reports.Messages.Count;
        var previousResult = first.Record.VerifyResult;
        var previousTime = first.Record.DisposalTime;
        var previousLoss = first.Record.BlockedLossAmount;

        var response = await fixture.Control.SubmitVerificationResultAsync(first.Record, new VerifySlideTokenCRequest());

        Assert.Equal(414, response.Code);
        Assert.Equal("VERIFY", response.RiskDisposalType);
        Assert.Equal(first.Record.ID, response.RiskEventID);
        Assert.Equal("验证服务暂不可用，请稍后重试", response.Message);
        Assert.Equal(previousResult, response.RiskVerifyResult);
        Assert.Equal(previousTime, first.Record.DisposalTime);
        Assert.Equal(previousLoss, first.Record.BlockedLossAmount);
        Assert.Equal(saves, fixture.Records.Saves);
        Assert.Equal(reports, fixture.Reports.Messages.Count);
        Assert.Null(await fixture.Control.SubmitVerificationResultAsync(first.Record,
            new VerifySlideTokenCRequest { VerifyToken = "accepted-token" }));
        Assert.Equal(reports + 1, fixture.Reports.Messages.Count);
    }

    private class Fixture
    {
        public FakeRules Rules;
        public FakeRecords Records = new();
        public FakeClient Client = new();
        public FakeReports Reports = new();
        public FakeSlideCaptcha SlideCaptcha = new();
        public GiftRiskControlService Control;
        public Fixture(GiftRiskRule rule)
        {
            Rules = new FakeRules(rule);
            Control = new GiftRiskControlService(Rules, Records, Client, Reports, SlideCaptcha);
        }
    }
}
