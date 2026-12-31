using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayProjectTemplateServiceTests
{
    [Theory]
    [InlineData(31, 0)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    public async Task Effective_config_copies_all_image_snapshots_from_trusted_database(int version, int status)
    {
        var stored = UploadedConfig();
        stored.CardVersion = version;
        stored.UpgradeStatus = status;
        AliPayCRMConfig effective = null;

        var response = await AliPayProjectTemplateService.SaveProjectTemplate(
            new SaveAliPayProjectTemplateRequest
            {
                MallID = stored.MallID, UnifiedBackgroundImage = stored.UnifiedBackgroundImage,
                IsDiyCardTitile = true, DiyCardTitle = "New title"
            },
            _ => Task.FromResult(stored), (_, config) =>
            {
                effective = config;
                return Task.FromResult<string>(null);
            });

        Assert.Equal(1, response.Code);
        Assert.NotSame(stored, effective);
        Assert.Equal("New title", effective.DiyCardTitle);
        Assert.Equal(stored.ID, effective.ID);
        Assert.Equal(stored.CardVersion, effective.CardVersion);
        Assert.Equal(stored.UpgradeStatus, effective.UpgradeStatus);
        Assert.Equal(stored.UpgradeTaskID, effective.UpgradeTaskID);
        Assert.Equal(stored.UpgradeLeaseVersion, effective.UpgradeLeaseVersion);
        Assert.Equal(stored.UploadedBackgroundImageUrl, effective.UploadedBackgroundImageUrl);
        Assert.Equal(stored.UploadedBackgroundImageId, effective.UploadedBackgroundImageId);
        Assert.Equal(stored.UploadedBackgroundImageHash, effective.UploadedBackgroundImageHash);
        Assert.Equal(stored.UploadedBackgroundImageTime, effective.UploadedBackgroundImageTime);
        Assert.Equal(stored.UploadedLogoImageUrl, effective.UploadedLogoImageUrl);
        Assert.Equal(stored.UploadedLogoImageId, effective.UploadedLogoImageId);
        Assert.Equal(stored.UploadedLogoImageHash, effective.UploadedLogoImageHash);
        Assert.Equal(stored.UploadedLogoImageTime, effective.UploadedLogoImageTime);
        Assert.Equal("Old title", stored.DiyCardTitle);
        Assert.Equal(version, stored.CardVersion);
        Assert.Equal(status, stored.UpgradeStatus);
    }

    [Fact]
    public async Task Changed_background_does_not_relabel_trusted_snapshot_as_new_source()
    {
        var stored = UploadedConfig();
        const string changed = "https://img.example/new-card.png";

        var response = await AliPayProjectTemplateService.SaveProjectTemplate(
            new SaveAliPayProjectTemplateRequest { MallID = stored.MallID, UnifiedBackgroundImage = changed },
            _ => Task.FromResult(stored), (_, config) =>
            {
                Assert.Equal(changed, config.UnifiedBackgroundImage);
                Assert.Equal(stored.UploadedBackgroundImageUrl, config.UploadedBackgroundImageUrl);
                Assert.NotEqual(config.UnifiedBackgroundImage, config.UploadedBackgroundImageUrl);
                Assert.Equal(stored.UploadedBackgroundImageId, config.UploadedBackgroundImageId);
                return Task.FromResult<string>(null);
            });

        Assert.Equal(1, response.Code);
        Assert.Equal("https://img.example/card.png", stored.UnifiedBackgroundImage);
    }

    [Fact]
    public async Task New_config_has_no_image_ids_without_a_trusted_database_record()
    {
        var response = await AliPayProjectTemplateService.SaveProjectTemplate(
            new SaveAliPayProjectTemplateRequest { MallID = 10001, UnifiedBackgroundImage = "https://img.example/card.png" },
            _ => Task.FromResult<AliPayCRMConfig>(null), (_, config) =>
            {
                Assert.Null(config.UploadedBackgroundImageUrl);
                Assert.Null(config.UploadedBackgroundImageId);
                Assert.Null(config.UploadedBackgroundImageHash);
                Assert.Null(config.UploadedBackgroundImageTime);
                Assert.Null(config.UploadedLogoImageUrl);
                Assert.Null(config.UploadedLogoImageId);
                Assert.Null(config.UploadedLogoImageHash);
                Assert.Null(config.UploadedLogoImageTime);
                return Task.FromResult<string>(null);
            });
        Assert.Equal(1, response.Code);
    }

    private static AliPayCRMConfig UploadedConfig() => new()
    {
        ID = 7, MallID = 10001, CardVersion = 31, UpgradeTaskID = 9, UpgradeLeaseVersion = 3, DiyCardTitle = "Old title",
        UnifiedBackgroundImage = "https://img.example/card.png",
        UploadedBackgroundImageUrl = "https://img.example/card.png",
        UploadedBackgroundImageId = "trusted-background", UploadedBackgroundImageHash = "background-hash",
        UploadedBackgroundImageTime = new DateTime(2026, 10, 22, 10, 0, 0),
        UploadedLogoImageUrl = "https://img.example/logo.png",
        UploadedLogoImageId = "trusted-logo", UploadedLogoImageHash = "logo-hash",
        UploadedLogoImageTime = new DateTime(2026, 10, 22, 11, 0, 0)
    };

    [Theory]
    [InlineData(null, 0, true)]
    [InlineData(31, 0, true)]
    [InlineData(30, 11, true)]
    [InlineData(30, 12, true)]
    [InlineData(30, 0, false)]
    [InlineData(31, 20, false)]
    [InlineData(31, 21, false)]
    [InlineData(31, 22, false)]
    [InlineData(30, 20, false)]
    [InlineData(30, 21, false)]
    [InlineData(30, 22, false)]
    public async Task Admission_allows_new_mall_and_preserves_existing_upgrade_guards(int? version, int status, bool allowed)
    {
        var calls = 0;
        var stored = version.HasValue ? new AliPayCRMConfig { MallID = 10001, CardVersion = version.Value, UpgradeStatus = status } : null;
        var response = await AliPayProjectTemplateService.SaveProjectTemplate(
            new SaveAliPayProjectTemplateRequest { MallID = 10001, UnifiedBackgroundImage = "https://img.example/card.png" },
            _ => Task.FromResult(stored), (mallId, config) =>
            {
                calls++;
                Assert.Equal(10001, mallId);
                Assert.Equal("https://img.example/card.png", config.UnifiedBackgroundImage);
                return Task.FromResult<string>(null);
            });
        Assert.Equal(allowed, response.Code == 1);
        Assert.Equal(allowed ? 1 : 0, calls);
        if (stored != null) Assert.Equal(version.Value, stored.CardVersion);
    }
}
