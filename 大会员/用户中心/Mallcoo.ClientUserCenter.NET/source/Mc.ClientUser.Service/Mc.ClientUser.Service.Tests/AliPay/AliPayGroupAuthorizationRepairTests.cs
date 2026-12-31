using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayGroupAuthorizationRepairTests
{
    private static readonly DateTime Now = new(2026, 11, 26, 10, 0, 0, DateTimeKind.Local);

    private static MallCardSNS Card() => new()
    {
        ID = 123, MallID = 10276, UserID = 7, OpenID = "uid", RefID = "biz",
        SNSType = SNSType.AliPay, AliPayAppliedTemplateID = "template",
        CreateTime = Now.AddDays(-1), UpdateTime = Now.AddHours(-1)
    };

    [Fact]
    public void Candidate_query_selects_current_identity_even_when_old_rows_are_first()
    {
        var oldUid = Card(); oldUid.OpenID = "previous-uid";
        var oldTemplate = Card(); oldTemplate.AliPayAppliedTemplateID = "previous-template";
        var oldMerchant = Card(); oldMerchant.AliPayAuthAppID = "previous-merchant";
        var current = Card();
        var predicate = MallCardSNSRepo.AliPayRestoreCurrentCandidate(10276, 7, "uid", "merchant", "isv", "template");
        var selected = new[] { oldUid, oldTemplate, oldMerchant, current }.Where(predicate.Compile()).ToList();
        Assert.Same(current, Assert.Single(selected));
        var rendered = Render(new ExpressionFilterDefinition<MallCardSNS>(predicate));
        Assert.True(Matches(current.ToBsonDocument(), rendered));
        Assert.False(Matches(oldUid.ToBsonDocument(), rendered));
        Assert.False(Matches(oldTemplate.ToBsonDocument(), rendered));
        Assert.False(Matches(oldMerchant.ToBsonDocument(), rendered));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("merchant", null)]
    [InlineData(null, "isv")]
    public void Repair_filter_accepts_legacy_documents_with_absent_migration_and_lease_fields(string merchant, string isv)
    {
        var card = Card();
        card.AliPayAuthAppID = merchant;
        card.AliPayISVAppID = isv;
        var stored = card.ToBsonDocument();
        foreach (var field in new[] { "AliPayMigrationPending", "AliPayMigrationTaskID", "AliPayRequiredTemplateID",
            "AliPayCardUpdateVersion", "AliPayCardUpdateToken", "AliPayCardUpdateExpiresAt" }) stored.Remove(field);
        if (merchant == null) stored.Remove("AliPayAuthAppID");
        if (isv == null) stored.Remove("AliPayISVAppID");
        var snapshot = BsonSerializer.Deserialize<MallCardSNS>(stored);
        Assert.True(Matches(stored, Render(MallCardSNSRepo.BuildAliPayAuthorizationRepairFilter(snapshot, Now))));
    }

    [Theory]
    [InlineData("_id")]
    [InlineData("MallID")]
    [InlineData("UserID")]
    [InlineData("OpenID")]
    [InlineData("RefID")]
    [InlineData("SNSType")]
    [InlineData("Status")]
    [InlineData("CreateTime")]
    [InlineData("UpdateTime")]
    [InlineData("AliPayAuthAppID")]
    [InlineData("AliPayISVAppID")]
    [InlineData("AliPayAppliedTemplateID")]
    [InlineData("AliPayMigrationPending")]
    [InlineData("AliPayMigrationTaskID")]
    [InlineData("AliPayRequiredTemplateID")]
    [InlineData("AliPayCardUpdateVersion")]
    [InlineData("AliPayCardUpdateToken")]
    [InlineData("AliPayCardUpdateExpiresAt")]
    public void Repair_filter_rejects_concurrent_changes_to_identity_or_migration(string field)
    {
        var card = Card();
        var stored = card.ToBsonDocument();
        var filter = Render(MallCardSNSRepo.BuildAliPayAuthorizationRepairFilter(card, Now));
        Assert.True(Matches(stored, filter));
        stored[field] = field switch
        {
            "_id" or "MallID" or "UserID" or "AliPayMigrationTaskID" or "AliPayCardUpdateVersion" => 999L,
            "Status" => (int)Status.Deleted,
            "SNSType" => 999,
            "AliPayMigrationPending" => true,
            "CreateTime" or "UpdateTime" or "AliPayCardUpdateExpiresAt" => new BsonDateTime(Now.AddMinutes(1)),
            _ => "changed"
        };
        Assert.False(Matches(stored, filter));
    }

    [Theory]
    [InlineData(-1, true)]
    [InlineData(1, false)]
    public void Repair_filter_checks_lease_expiry_even_when_the_snapshot_matches(int minutes, bool allowed)
    {
        var card = Card();
        card.AliPayCardUpdateToken = "previous-update";
        card.AliPayCardUpdateExpiresAt = Now.AddMinutes(minutes);
        var filter = Render(MallCardSNSRepo.BuildAliPayAuthorizationRepairFilter(card, Now));
        Assert.Equal(allowed, Matches(card.ToBsonDocument(), filter));
    }

    [Fact]
    public void Failed_reopen_accepts_legacy_missing_fields_but_rejects_changed_migration_or_lease()
    {
        var card = Card();
        card.AliPayMigrationPending = true;
        card.AliPayMigrationTaskID = 35;
        card.AliPayRequiredTemplateID = "target";
        card.AliPayCardUpdateVersion = 4;
        var stored = card.ToBsonDocument();
        foreach (var field in new[] { "AliPayAuthAppID", "AliPayISVAppID", "AliPayAppliedTemplateID",
            "AliPayCardUpdateToken", "AliPayCardUpdateExpiresAt", "AliPaySourceVersion" }) stored.Remove(field);
        var snapshot = BsonSerializer.Deserialize<MallCardSNS>(stored);
        var filter = Render(MallCardSNSRepo.FailedReopenSnapshot(snapshot, Now));
        Assert.True(Matches(stored, filter));
        foreach (var change in new BsonDocument { { "AliPayMigrationPending", false }, { "AliPayMigrationTaskID", 36L },
            { "AliPayCardUpdateVersion", 5L }, { "AliPayRequiredTemplateID", "other" }, { "AliPayAuthAppID", "other" },
            { "AliPayCardUpdateToken", "new-lease" }, { "AliPayCardUpdateExpiresAt", Now.AddMinutes(1) } })
        {
            var modified = stored.DeepClone().AsBsonDocument;
            modified[change.Name] = change.Value;
            Assert.False(Matches(modified, filter));
        }
    }

    private static BsonDocument Render(FilterDefinition<MallCardSNS> filter)
        => filter.Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry);

    // 仅校验本用例用到的 Mongo 谓词和缺字段语义，不代替真实 Mongo 集成测试。
    private static bool Matches(BsonDocument document, BsonDocument filter)
    {
        foreach (var element in filter)
        {
            if (element.Name == "$and")
            {
                if (!element.Value.AsBsonArray.All(f => Matches(document, f.AsBsonDocument))) return false;
                continue;
            }
            if (element.Name == "$or")
            {
                if (!element.Value.AsBsonArray.Any(f => Matches(document, f.AsBsonDocument))) return false;
                continue;
            }
            var exists = document.TryGetValue(element.Name, out var actual);
            if (!element.Value.IsBsonDocument)
            {
                if (element.Value.IsBsonNull ? exists && !actual.IsBsonNull : !exists || Compare(actual, element.Value) != 0)
                    return false;
                continue;
            }
            foreach (var op in element.Value.AsBsonDocument)
            {
                var matches = op.Name switch
                {
                    "$exists" => exists == op.Value.AsBoolean,
                    "$lte" => exists && Compare(actual, op.Value) <= 0,
                    _ => throw new NotSupportedException(op.Name)
                };
                if (!matches) return false;
            }
        }
        return true;
    }

    private static int Compare(BsonValue left, BsonValue right)
        => left.IsNumeric && right.IsNumeric ? left.ToDecimal().CompareTo(right.ToDecimal()) : left.CompareTo(right);
}
