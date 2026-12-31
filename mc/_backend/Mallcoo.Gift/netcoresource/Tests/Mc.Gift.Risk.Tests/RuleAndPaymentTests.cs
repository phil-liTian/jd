using Mc.Gift.ClientApp.Service.Risk;
using Mc.Gift.Entity;
using Mc.Gift.MP.ContractModel.Gift.Model.Risk;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using Xunit;

namespace Mc.Gift.Risk.Tests;
public class RuleAndPaymentTests
{
    [Theory]
    [InlineData("ALLOWED", null)]
    [InlineData("VERIFY", null)]
    [InlineData("BLOCKED", "历史拦截文案")]
    public void RecordMappingOnlyIncludesBlockedDescriptionIncludingHistoricalRecords(string disposal, string expected)
    {
        var record = new GiftRiskRecord { DisposalType = disposal, BlockMessage = "历史拦截文案" };
        var mapper = typeof(Mc.Gift.MP.Service.Gift.GiftRiskRecordService).GetMethod("ToModel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var model = (GiftRiskRecordModel)mapper.Invoke(null, new object[] { record });
        Assert.Equal(expected, model.BlockMessage);
        Assert.Equal("历史拦截文案", record.BlockMessage);
    }

    private static GiftRiskRuleModel Model() => new GiftRiskRuleModel
    {
        StartTime = DateTime.Today,
        EndTime = DateTime.Today.AddDays(1),
        Gifts = new()
        {
            new()
            {
                GiftID = 9
            }
        },
        Levels = Enumerable.Range(1, 5).Select(x => new GiftRiskLevelModel { RiskLevel = x, DisposalType = "ALLOWED" }).ToList()
    };
    [Theory]
    [InlineData(null, true)]
    [InlineData("0", true)]
    [InlineData("12.34", true)]
    [InlineData("-0.01", false)]
    [InlineData("0.001", false)]
    public void LossAmountRequiresNonnegativeCents(string amount, bool valid)
    {
        var model = Model();
        model.Gifts[0].LossAmount = amount == null ? null : decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(valid, GiftRiskRuleService.Validate(model) == null);
    }

    [Fact]
    public void DisabledRuleStillNeedsFiveLevelsAndBlockedMessage()
    {
        var model = Model();
        model.IsEnabled = false;
        model.Levels.RemoveAt(0);
        Assert.NotNull(GiftRiskRuleService.Validate(model));
        model = Model();
        model.Levels[0].DisposalType = "BLOCKED";
        Assert.NotNull(GiftRiskRuleService.Validate(model));
    }

    [Fact]
    public void QueryFilterUsesMallAndExclusiveUpperTime()
    {
        var request = new GiftRiskRecordPageRequest
        {
            MallID = 42,
            EventID = "gift-x",
            HasResponse = false,
            QueryEndTime = DateTime.Today
        };
        var filter = Mc.Gift.MP.Service.Gift.GiftRiskRecordService.CreateFilter(request);
        var rendered = filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<GiftRiskRecord>(), BsonSerializer.SerializerRegistry);
        Assert.Equal(42, rendered["MallID"].AsInt64);
        Assert.Equal("gift-x", rendered["_id"].AsString);
        Assert.False(rendered["HasResponse"].AsBoolean);
        Assert.True(rendered["QueryTime"].AsBsonDocument.Contains("$lt"));
    }

    [Fact]
    public void RecordFilterSupportsQueryIdAndLiteralGiftName()
    {
        var request = new GiftRiskRecordPageRequest
        {
            MallID = 11358,
            QueryID = "query-123",
            GiftName = "礼品(限量)+"
        };
        var filter = Mc.Gift.MP.Service.Gift.GiftRiskRecordService.CreateFilter(request);
        var rendered = filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<GiftRiskRecord>(), BsonSerializer.SerializerRegistry);
        Assert.Equal(11358, rendered["MallID"].AsInt64);
        Assert.Equal("query-123", rendered["QueryID"].AsString);
        var pattern = rendered["GiftName"].AsBsonRegularExpression.Pattern;
        Assert.True(System.Text.RegularExpressions.Regex.IsMatch("测试礼品(限量)+装", pattern));
        Assert.False(System.Text.RegularExpressions.Regex.IsMatch("测试礼品限量装", pattern));
    }

    [Fact]
    public void ConflictFilterIncludesDisabledRulesAndAllowsAdjacentIntervals()
    {
        var filter = Mc.Gift.Repository.GiftRiskRuleRepo.CreateOverlapFilter(7, 10, DateTime.Today, DateTime.Today.AddDays(1));
        var rendered = filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<GiftRiskRule>(), BsonSerializer.SerializerRegistry);
        Assert.False(rendered.Contains("IsEnabled"));
        Assert.False(rendered["IsDeleted"].AsBoolean);
        Assert.True(rendered["StartTime"].AsBsonDocument.Contains("$lt"));
        Assert.True(rendered["EndTime"].AsBsonDocument.Contains("$gt"));
        Assert.Equal(10, rendered["_id"]["$ne"].AsInt64);
    }

    [Fact]
    public void MongoRoundTripPreservesLocalTimesAndDecimalAmounts()
    {
        var time = new DateTime(2026, 10, 14, 12, 30, 0, DateTimeKind.Local);
        var record = new GiftRiskRecord
        {
            ID = "gift-bson",
            FirstRequestTime = time,
            QueryTime = time,
            ResponseTime = time,
            DisposalTime = time,
            PaidMoney = 12.34m,
            LossAmount = 0.01m
        };
        var bson = record.ToBsonDocument();
        Assert.Equal(BsonType.Decimal128, bson["PaidMoney"].BsonType);
        var restored = BsonSerializer.Deserialize<GiftRiskRecord>(bson);
        Assert.Equal(DateTimeKind.Local, restored.FirstRequestTime.Kind);
        Assert.Equal(time, restored.FirstRequestTime);
        Assert.Equal(time, restored.ResponseTime);
        Assert.Equal(12.34m, restored.PaidMoney);
        var rule = BsonSerializer.Deserialize<GiftRiskRule>(new GiftRiskRule { StartTime = time, EndTime = time.AddHours(1) }.ToBson());
        Assert.Equal(DateTimeKind.Local, rule.StartTime.Kind);
        Assert.Equal(time, rule.StartTime);
    }

    [Fact]
    public async Task PaidFieldsWaitForActualAmountsAndUseSetNotAccumulation()
    {
        var repo = new RiskFlowTests.FakeRecords();
        var service = new Mc.Gift.ClientApp.Service.Risk.GiftRiskRecordService(repo);
        var order = new GiftOrder
        {
            ID = 1,
            RiskEventID = "gift-paid",
            RealFee = 0
        };
        await service.SetPaidBonusAsync(order);
        await service.SetPaidMoneyAsync(order, 0);
        Assert.Null(repo.PaidBonus);
        Assert.Null(repo.PaidMoney);
        order.RealFee = 100;
        await service.SetPaidBonusAsync(order);
        await service.SetPaidMoneyAsync(order, 2.5);
        await service.SetPaidMoneyAsync(order, 2.5);
        Assert.Equal(100m, repo.PaidBonus);
        Assert.Equal(2.5m, repo.PaidMoney);
    // Refund handling does not call these setters, so the original paid values remain.
    }

    [Fact]
    public async Task StorageFailureAfterOrderDoesNotEscape()
    {
        var repo = new RiskFlowTests.FakeRecords
        {
            FailPaid = true
        };
        var service = new Mc.Gift.ClientApp.Service.Risk.GiftRiskRecordService(repo);
        var order = new GiftOrder
        {
            RiskEventID = "gift-failure",
            RealFee = 100
        };
        await service.AssociateOrderAsync(order);
        await service.SetPaidBonusAsync(order);
        await service.SetPaidMoneyAsync(order, 5);
    }
    [Fact]
    public async Task CandidateGiftsDoNotRequireRuleOrEffectiveTime()
    {
        var gifts = new CandidateGiftRepo();
        var service = new GiftRiskRuleService(null, gifts, null)
        {
            CurrentUser = new Mc.Gift.MP.Service.BaseService.User { IdentityType = 1 }
        };
        var response = await service.GetGiftPageList(new GiftRiskGiftPageRequest { MallID = 7, PageIndex = 1, PageSize = 20 });
        Assert.Equal(1, response.Code);
        Assert.Equal(2, response.Count);
        Assert.All(response.Data, item => Assert.True(item.CanSelect));
        var filter = gifts.LastFilter.Render(BsonSerializer.SerializerRegistry.GetSerializer<GiftInfo>(), BsonSerializer.SerializerRegistry);
        Assert.Equal(7, filter["MallID"].AsInt64);
        Assert.True(filter.Contains("Status"));
        Assert.False(filter.Contains("StartTime"));
        Assert.False(filter.Contains("EndTime"));
    }

    [Theory]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void BlockMessageHasHundredCharacterLimit(int length, bool valid)
    {
        var model = Model();
        model.Levels[4].DisposalType = "BLOCKED";
        model.Levels[4].BlockMessage = new string('字', length);
        Assert.Equal(valid, GiftRiskRuleService.Validate(model) == null);
    }

    [Fact]
    public async Task CandidateTimeMarksOccupiedGiftsWithoutRemovingRows()
    {
        var rules = new CandidateRules();
        var service = new GiftRiskRuleService(rules, new CandidateGiftRepo(), null)
        {
            CurrentUser = new Mc.Gift.MP.Service.BaseService.User { IdentityType = 1 }
        };
        var start = DateTime.Today;
        var response = await service.GetGiftPageList(new GiftRiskGiftPageRequest { MallID = 7, ID = 42, StartTime = start, EndTime = start.AddDays(1), PageIndex = 1, PageSize = 20 });
        Assert.Equal(2, response.Count);
        Assert.Equal(2, response.Data.Count);
        Assert.False(response.Data[0].CanSelect);
        Assert.True(response.Data[1].CanSelect);
        Assert.Equal((7L, (long?)42, start, start.AddDays(1)), rules.LastQuery);
        var gift = response.Data[0];
        Assert.Equal("美食", gift.GiftCategoryName);
        Assert.Equal(8, gift.CouponCount);
        Assert.Equal("混合支付", gift.PayTypeName);
        Assert.Equal(100, gift.Bonus);
        Assert.Equal(5, gift.PayMoney);
        Assert.Equal("已过期", gift.StatusName);
        Assert.Equal("冻结中", response.Data[1].StatusName);
    }

    [Fact]
    public async Task RuleDetailReadsCurrentGiftDataAndPreservesConfiguredLoss()
    {
        var rules = new CandidateRules();
        var service = new GiftRiskRuleService(rules, new CandidateGiftRepo(), null)
        {
            CurrentUser = new Mc.Gift.MP.Service.BaseService.User { IdentityType = 1 }
        };
        var response = await service.GetInfo(new Mc.Gift.MP.ContractModel.Base.BaseIDRequest { MallID = 7, ID = 42 });
        Assert.Equal("礼品一", response.Data.Gifts[0].GiftName);
        Assert.Equal(8, response.Data.Gifts[0].CouponCount);
        Assert.Equal("已过期", response.Data.Gifts[0].StatusName);
        Assert.Equal(12.5m, response.Data.Gifts[0].LossAmount);
        Assert.Equal("creator", response.Data.Creator);
        Assert.Equal("editor", response.Data.Updator);
        Assert.Equal(22, response.Data.UpdatorID);
        Assert.Equal("已移除的礼品", response.Data.Gifts[1].GiftName);
        Assert.Null(response.Data.Gifts[1].CouponCount);
    }

    private class CandidateRules : Mc.Gift.Repository.GiftRiskRuleRepo
    {
        public (long, long?, DateTime, DateTime) LastQuery;
        public CandidateRules() : base(null, null) { }
        public override Task<List<GiftRiskRule>> GetOverlappingAsync(long mallID, long? excludedID, DateTime start, DateTime end)
        {
            LastQuery = (mallID, excludedID, start, end);
            return Task.FromResult(new List<GiftRiskRule> { new() { IsEnabled = false, Gifts = new() { new() { GiftID = 1 } } } });
        }
        public override Task<GiftRiskRule> GetRuleAsync(long mallID, long id) => Task.FromResult(new GiftRiskRule
        {
            ID = id, MallID = mallID, Creator = "creator", CreatorID = 11, Updator = "editor", UpdatorID = 22,
            Gifts = new() { new() { GiftID = 1, GiftName = "旧名称", LossAmount = 12.5m }, new() { GiftID = 99, GiftName = "已移除的礼品" } }
        });
    }

    private class CandidateGiftRepo : Mc.Gift.Repository.GiftInfoRepo
    {
        public MongoDB.Driver.FilterDefinition<GiftInfo> LastFilter;
        public override Task<long> CountAsync(MongoDB.Driver.FilterDefinition<GiftInfo> filter) => Task.FromResult(2L);
        public override Task<List<GiftInfo>> GetListAsync(MongoDB.Driver.FilterDefinition<GiftInfo> filter,
            MongoDB.Driver.SortDefinition<GiftInfo> sort = null, int? skip = null, int? limit = null)
        {
            LastFilter = filter;
            return Task.FromResult(new List<GiftInfo>
            {
                new GiftInfo { ID = 1, Name = "礼品一", GiftCategoryName = "美食", CouponCount = 8, Bonus = 100, PayMoney = 5, PayType = Mc.Gift.Enum.GiftPayType.MixedPayment, Status = Mc.Gift.Enum.GiftStatus.Normal, OfflineTime = DateTime.Today.AddDays(-1) },
                new GiftInfo { ID = 2, Name = "礼品二", Status = Mc.Gift.Enum.GiftStatus.Freezed }
            });
        }
    }

}
