using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayAdvancedConfigRulesTests
{
    [Fact]
    public void Third_party_CRM_database_update_explicitly_turns_off_both_advanced_options()
    {
        var update = Builders<AliPayCRMConfig>.Update.Set(t => t.Updator, "operator");

        var document = AliPayAdvancedConfigRules.ApplyForSave(update, true).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCRMConfig>(), BsonSerializer.SerializerRegistry);

        document["$set"].AsBsonDocument.Contains("EnableAliPayPointMultiple").ShouldBeTrue();
        document["$set"]["EnableAliPayPointMultiple"].AsBoolean.ShouldBeFalse();
        document["$set"]["EnableAliPayPointExpireNotify"].AsBoolean.ShouldBeFalse();
        document["$set"]["Updator"].AsString.ShouldBe("operator");
    }

    [Fact]
    public void Mallcoo_CRM_database_update_does_not_overwrite_independently_saved_advanced_options()
    {
        var update = Builders<AliPayCRMConfig>.Update.Set(t => t.Updator, "operator");

        var document = AliPayAdvancedConfigRules.ApplyForSave(update, false).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCRMConfig>(), BsonSerializer.SerializerRegistry);

        document["$set"].AsBsonDocument.Contains("EnableAliPayPointMultiple").ShouldBeFalse();
        document["$set"].AsBsonDocument.Contains("EnableAliPayPointExpireNotify").ShouldBeFalse();
        document["$set"]["Updator"].AsString.ShouldBe("operator");
    }

    [Theory]
    [InlineData(3, false)]
    [InlineData(3, true)]
    [InlineData(4, false)]
    [InlineData(4, true)]
    [InlineData(5, false)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    [InlineData(6, true)]
    public void Mallcoo_group_and_private_CRM_allow_advanced_configuration_regardless_of_legacy_flag(
        int crmType, bool isThirdCRM)
    {
        var setting = new MallCardSetting { CRMType = crmType, IsThirdCRM = isThirdCRM };

        AliPayAdvancedConfigRules.IsThirdCRM(setting).ShouldBeFalse();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Explicit_third_party_CRM_rejects_advanced_configuration_regardless_of_legacy_flag(bool isThirdCRM)
    {
        var setting = new MallCardSetting { CRMType = 2, IsThirdCRM = isThirdCRM };

        AliPayAdvancedConfigRules.IsThirdCRM(setting).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(1, true)]
    public void Legacy_CRM_configuration_still_uses_the_third_party_flag(int crmType, bool isThirdCRM)
    {
        var setting = new MallCardSetting { CRMType = crmType, IsThirdCRM = isThirdCRM };

        AliPayAdvancedConfigRules.IsThirdCRM(setting).ShouldBe(isThirdCRM);
    }

    [Fact]
    public void Missing_CRM_configuration_preserves_existing_advanced_configuration_availability()
    {
        AliPayAdvancedConfigRules.IsThirdCRM(null).ShouldBeFalse();
    }
}
