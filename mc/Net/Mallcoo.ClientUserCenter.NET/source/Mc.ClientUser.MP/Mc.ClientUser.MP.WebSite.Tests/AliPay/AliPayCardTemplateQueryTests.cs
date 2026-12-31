using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardTemplateQueryTests
{
    [Fact]
    public void All_versions_are_scoped_to_this_mall_and_alipay_and_include_deleted_records()
    {
        var filter = Render(null);
        filter.ShouldBe(new BsonDocument { { "MallID", 10008L }, { "SNSType", (int)SNSType.AliPay } });
        filter.Contains("CardVersion").ShouldBeFalse();
        filter.Contains("IsDeleted").ShouldBeFalse();
    }

    [Fact]
    public void Legacy_filter_includes_explicit_30_zero_and_missing_or_null_versions()
    {
        var filter = Render("30");
        filter["MallID"].AsInt64.ShouldBe(10008);
        filter["CardVersion"]["$in"].AsBsonArray.ShouldBe(new BsonArray { 0, 30, BsonNull.Value });
    }

    [Fact]
    public void New_version_filter_does_not_exclude_historical_or_deleted_templates()
    {
        var filter = Render("31");
        filter["CardVersion"].AsInt32.ShouldBe(31);
        filter.Contains("IsDeleted").ShouldBeFalse();
        filter.Contains("MemberCardConfigID").ShouldBeFalse();
    }

    [Fact]
    public void Unknown_versions_are_kept_separate_from_legacy_records()
    {
        Render("other")["CardVersion"]["$nin"].AsBsonArray
            .ShouldBe(new BsonArray { 0, 30, 31, BsonNull.Value });
        AliPayCardTemplateQuery.VersionName(32).ShouldBe("未知（32）");
    }

    [Theory]
    [InlineData(0, "3.0")]
    [InlineData(30, "3.0")]
    [InlineData(31, "3.1")]
    public void Saved_versions_are_displayed_consistently(int version, string expected)
    {
        AliPayCardTemplateQuery.VersionName(version).ShouldBe(expected);
    }

    [Fact]
    public void Invalid_version_or_mall_is_rejected()
    {
        AliPayCardTemplateQuery.IsValidVersion("32").ShouldBeFalse();
        Should.Throw<ArgumentOutOfRangeException>(() => AliPayCardTemplateQuery.CreateFilter(0, null));
        Should.Throw<ArgumentOutOfRangeException>(() => AliPayCardTemplateQuery.CreateFilter(10008, "bad"));
    }

    [Fact]
    public void Null_legacy_version_and_deletion_flag_are_normalized_before_entity_deserialization()
    {
        var document = new BsonDocument
        {
            { "_id", 9007199254740993L }, { "MallID", 10008L }, { "CardVersion", BsonNull.Value },
            { "IsDeleted", BsonNull.Value }, { "MemberCardConfigID", 71L }, { "RefID", "legacy-30" }
        };
        Should.Throw<FormatException>(() => BsonSerializer.Deserialize<MemberCardConfigSNS>(document));
        var record = AliPayCardTemplateQuery.ReadTemplate(document);
        record.CardVersion.ShouldBe(30);
        record.IsDeleted.ShouldBeFalse();
        record.ID.ShouldBe(9007199254740993L);
        record.RefID.ShouldBe("legacy-30");
        document["CardVersion"].ShouldBe(BsonNull.Value);
    }

    [Fact]
    public void Missing_version_and_explicit_unknown_deleted_records_keep_their_meaning()
    {
        AliPayCardTemplateQuery.ReadTemplate(new BsonDocument("_id", 1L)).CardVersion.ShouldBe(30);
        var record = AliPayCardTemplateQuery.ReadTemplate(new BsonDocument
            { { "_id", 2L }, { "CardVersion", 32 }, { "IsDeleted", true } });
        record.CardVersion.ShouldBe(32);
        record.IsDeleted.ShouldBeTrue();
    }

    private static BsonDocument Render(string version) => AliPayCardTemplateQuery.CreateFilter(10008, version)
        .Render(BsonSerializer.SerializerRegistry.GetSerializer<MemberCardConfigSNS>(), BsonSerializer.SerializerRegistry);
}
