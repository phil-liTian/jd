using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayLegacyTemplateQueryTests
{
    [Fact]
    public void Exact_template_lookup_accepts_legacy_soft_delete_defaults()
    {
        var filter = MemberCardConfigSNSRepo.BuildAliPayTemplateByRefFilter(11358L, "legacy-template");
        var bson = filter.Render(BsonSerializer.LookupSerializer<MemberCardConfigSNS>(), BsonSerializer.SerializerRegistry);
        Assert.Equal(4, bson.ElementCount);
        Assert.Equal(new BsonInt64(11358), bson["MallID"]);
        Assert.Equal(BsonValue.Create((int)SNSType.AliPay), bson["SNSType"]);
        Assert.Equal("legacy-template", bson["RefID"].AsString);
        Assert.Equal(new BsonDocument("$in", new BsonArray { false, BsonNull.Value }), bson["IsDeleted"]);
    }

    [Theory]
    [InlineData(123L, 5)]
    [InlineData(null, 4)]
    public void Legacy_filter_limits_mall_grade_channel_version_and_soft_delete(long? gradeId, int clauseCount)
    {
        var filter = MemberCardConfigSNSRepo.BuildAliPayGradeTemplateFilter(456L, gradeId);
        var bson = filter.Render(BsonSerializer.LookupSerializer<MemberCardConfigSNS>(), BsonSerializer.SerializerRegistry);
        Assert.Equal(clauseCount, bson.ElementCount);
        Assert.Equal(new BsonInt64(456), bson["MallID"]);
        Assert.Equal(BsonValue.Create((int)SNSType.AliPay), bson["SNSType"]);
        if (gradeId.HasValue)
            Assert.Equal(new BsonInt64(gradeId.Value), bson["MemberCardConfigID"]);
        else
            Assert.False(bson.Contains("MemberCardConfigID"));

        Assert.Equal(new BsonArray { 30, BsonNull.Value }, bson["CardVersion"]["$in"]);
        Assert.Equal(new BsonArray { false, BsonNull.Value }, bson["IsDeleted"]["$in"]);
    }
}
