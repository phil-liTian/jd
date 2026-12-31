using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Xunit;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayConfigSaveBusinessTests
{
    [Theory]
    [InlineData(1, 30)]
    [InlineData(1, 31)]
    [InlineData(2, 30)]
    [InlineData(2, 31)]
    public async Task Third_party_CRM_save_turns_off_both_advanced_options_before_persistence(int tab, int version)
    {
        var config = new AliPayCRMConfig
        {
            MallID = 11358, CardVersion = version,
            EnableAliPayPointMultiple = true, EnableAliPayPointExpireNotify = true
        };
        var persisted = false;

        var error = await AliPayConfigSaveBusiness.SaveAsync(config, tab, new() { MallID = config.MallID },
            () =>
            {
                config.EnableAliPayPointMultiple.ShouldBeFalse();
                config.EnableAliPayPointExpireNotify.ShouldBeFalse();
                persisted = true;
                return Task.FromResult<string>(null);
            }, _ => Task.FromResult(new ResponseModel()), isThirdCRM: true);

        error.ShouldBeNull();
        persisted.ShouldBeTrue();
        config.CardVersion.ShouldBe(version);
        config.UpgradeStatus.ShouldBe(0);
    }

    [Theory]
    [InlineData(1, 3)]
    [InlineData(2, 3)]
    [InlineData(1, 4)]
    [InlineData(2, 4)]
    [InlineData(1, 5)]
    [InlineData(2, 5)]
    [InlineData(1, 6)]
    [InlineData(2, 6)]
    public async Task Mallcoo_CRM_save_preserves_enabled_advanced_options(int tab, int crmType)
    {
        var setting = new MallCardSetting { CRMType = crmType, IsThirdCRM = true };
        var config = new AliPayCRMConfig
        {
            MallID = 11358, CardVersion = 31,
            EnableAliPayPointMultiple = true, EnableAliPayPointExpireNotify = true
        };

        var error = await AliPayConfigSaveBusiness.SaveAsync(config, tab, new() { MallID = config.MallID },
            () =>
            {
                config.EnableAliPayPointMultiple.ShouldBeTrue();
                config.EnableAliPayPointExpireNotify.ShouldBeTrue();
                return Task.FromResult<string>(null);
            }, _ => Task.FromResult(new ResponseModel()), isThirdCRM: AliPayAdvancedConfigRules.IsThirdCRM(setting));

        error.ShouldBeNull();
    }

    [Theory]
    [InlineData(1, 11)]
    [InlineData(1, 12)]
    [InlineData(2, 11)]
    [InlineData(2, 12)]
    public async Task Upgrade_preparation_saves_and_synchronizes_project_form_without_switching_version(int tab, int status)
    {
        var config = new AliPayCRMConfig { MallID = 11358, CardVersion = 30, UpgradeStatus = status };
        var calls = new List<string>();
        var error = await AliPayConfigSaveBusiness.SaveAsync(config, tab,
            new() { MallID = config.MallID },
            () => { calls.Add("persist"); return Task.FromResult<string>(null); },
            request =>
            {
                calls.Add(request.AliPayConfigType == 2 ? "template" : "form");
                return Task.FromResult(new ResponseModel());
            });

        Assert.Null(error);
        Assert.Equal(tab == 2 ? new[] { "template", "persist", "form" } : new[] { "persist", "form" }, calls);
        Assert.Equal(30, config.CardVersion);
        Assert.Equal(status, config.UpgradeStatus);
    }

    [Fact]
    public void First_open_card_save_ignores_submitted_image_snapshots_and_upgrade_fields()
    {
        var submitted = new AliPayCRMConfig
        {
            MallID = 10001, ID = 99, CardVersion = 30, UpgradeStatus = 20, UpgradeTaskID = 7,
            UpgradeLeaseVersion = 13, UnifiedBackgroundImage = "https://i1-t.mallcoo.cn/sp_mall/card.png",
            UploadedBackgroundImageUrl = "https://i1-t.mallcoo.cn/sp_mall/card.png",
            UploadedBackgroundImageId = "forged-background", UploadedBackgroundImageHash = "real-hash",
            UploadedBackgroundImageTime = DateTime.Now,
            UploadedLogoImageUrl = "https://i1-t.mallcoo.cn/sp_mall/logo.png",
            UploadedLogoImageId = "forged-logo", UploadedLogoImageHash = "real-hash",
            UploadedLogoImageTime = DateTime.Now,
            RedirectUrl = "https://mall.example/after-open",
            AliPayOpenCardFieldList = new() { new() { Field = AliPayOpenCardField.UserName, IsMust = true, IsOpenCard = true } }
        };

        var saved = AliPayConfigSaveBusiness.CreateOpenCardConfig(submitted);

        Assert.NotSame(submitted, saved);
        Assert.Equal(10001, saved.MallID);
        Assert.Equal(0, saved.ID);
        Assert.Equal(31, saved.CardVersion);
        Assert.Equal(0, saved.UpgradeStatus);
        Assert.Equal(0, saved.UpgradeTaskID);
        Assert.Equal(0, saved.UpgradeLeaseVersion);
        Assert.Null(saved.UnifiedBackgroundImage);
        Assert.Null(saved.UploadedBackgroundImageUrl);
        Assert.Null(saved.UploadedBackgroundImageId);
        Assert.Null(saved.UploadedBackgroundImageHash);
        Assert.Null(saved.UploadedBackgroundImageTime);
        Assert.Null(saved.UploadedLogoImageUrl);
        Assert.Null(saved.UploadedLogoImageId);
        Assert.Null(saved.UploadedLogoImageHash);
        Assert.Null(saved.UploadedLogoImageTime);
        Assert.Equal(submitted.RedirectUrl, saved.RedirectUrl);
        Assert.Equal(AliPayOpenCardField.UserName, Assert.Single(saved.AliPayOpenCardFieldList).Field);
    }

    [Fact]
    public void Existing_open_card_save_preserves_server_image_snapshots()
    {
        var saved = new AliPayCRMConfig { MallID = 10001, CardVersion = 31, UploadedLogoImageId = "trusted-logo" };
        AliPayConfigSaveBusiness.MergeOpenCardFields(saved, new AliPayCRMConfig
        {
            MallID = 10001, UploadedLogoImageId = "forged-logo", RedirectUrl = "https://mall.example/after-open"
        });
        Assert.Equal("trusted-logo", saved.UploadedLogoImageId);
        Assert.Equal("https://mall.example/after-open", saved.RedirectUrl);
    }

    [Fact]
    public void Card_save_preserves_mallcoo_source_and_uploaded_image_ids()
    {
        var target = new AliPayCRMConfig { MallID = 10001, RedirectUrl = "https://mall.example/after-open" };
        var submitted = new AliPayCRMConfig { MallID = 10001, UnifiedBackgroundImage = "https://i1-t.mallcoo.cn/sp_mall/card.png" };
        var values = new Dictionary<string, string>
        {
            ["UploadedBackgroundImageUrl"] = submitted.UnifiedBackgroundImage,
            ["UploadedBackgroundImageId"] = "A*background",
            ["UploadedLogoImageUrl"] = "https://i1-t.mallcoo.cn/sp_mall/logo.png",
            ["UploadedLogoImageId"] = "A*logo"
        };
        foreach (var value in values)
        {
            var property = typeof(AliPayCRMConfig).GetProperty(value.Key);
            Assert.NotNull(property);
            property.SetValue(submitted, value.Value);
        }

        AliPayConfigSaveBusiness.MergeCardDetailFields(target, submitted, true, null, null, null);

        Assert.Equal(submitted.UnifiedBackgroundImage, target.UnifiedBackgroundImage);
        foreach (var value in values)
            Assert.Equal(value.Value, typeof(AliPayCRMConfig).GetProperty(value.Key).GetValue(target));
        Assert.Equal("https://mall.example/after-open", target.RedirectUrl);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 1)]
    public async Task Both_save_orders_reuse_config_and_preserve_other_tab(int firstTab, int secondTab)
    {
        AliPayCRMConfig stored = null;
        var hasTemplate = false;
        var forms = new List<List<AliPayOpenCardFieldConfig>>();
        var inserts = 0;
        var notifications = new List<int>();

        async Task SaveTab(int tab)
        {
            // Both pages were opened before the first save, so both submit ID=0.
            var submitted = new AliPayCRMConfig
            {
                MallID = 10001,
                UnifiedBackgroundImage = tab == 2 ? "https://img.example/card.png" : null,
                AliPayOpenCardFieldList = tab == 1 ? new()
                {
                    new() { Field = AliPayOpenCardField.UserName, IsMust = true, IsOpenCard = true }
                } : null,
                RedirectUrl = tab == 1 ? "https://mall.example/after-open" : null
            };
            var (existing, resolveError) = await AliPayConfigSaveBusiness.ResolveAsync(submitted,
                (mallId, id) => Task.FromResult(stored != null && stored.MallID == mallId
                    && (id == 0 || id == stored.ID) ? stored : null));
            Assert.Null(resolveError);
            var target = existing ?? (tab == 1 ? AliPayConfigSaveBusiness.CreateOpenCardConfig(submitted) : submitted);
            if (existing != null)
            {
                if (tab == 1) AliPayConfigSaveBusiness.MergeOpenCardFields(target, submitted);
                else AliPayConfigSaveBusiness.MergeCardDetailFields(target, submitted, true, null, null, null);
            }
            var result = await AliPayConfigSaveBusiness.SaveAsync(target, tab,
                new SaveAliPayProjectTemplateRequest { MallID = 10001, UnifiedBackgroundImage = submitted.UnifiedBackgroundImage },
                () =>
                {
                    if (stored == null) { inserts++; target.ID = 7; }
                    stored = target;
                    return Task.FromResult<string>(null);
                }, request =>
                {
                    notifications.Add(request.AliPayConfigType);
                    Assert.Equal(0, request.MemberCardConfigID);
                    Assert.Equal(10001, request.MallID);
                    if (request.AliPayConfigType == 2) hasTemplate = true;
                    else if (hasTemplate) forms.Add(stored.AliPayOpenCardFieldList);
                    return Task.FromResult(new ResponseModel());
                });
            Assert.Null(result);
        }

        await SaveTab(firstTab);
        await SaveTab(secondTab);
        Assert.Equal(1, inserts);
        Assert.Equal(31, stored.CardVersion);
        Assert.Equal(0, stored.UpgradeStatus);
        Assert.Equal("https://img.example/card.png", stored.UnifiedBackgroundImage);
        Assert.Equal("https://mall.example/after-open", stored.RedirectUrl);
        Assert.Equal(AliPayOpenCardField.UserName, Assert.Single(stored.AliPayOpenCardFieldList).Field);
        Assert.NotEmpty(forms);
        Assert.Same(stored.AliPayOpenCardFieldList, forms.Last());
        Assert.Equal(1, notifications.Count(t => t == 2));
        Assert.Equal(2, notifications.Count(t => t == 1));
    }

    [Fact]
    public async Task Missing_nonzero_id_is_rejected_and_cannot_become_insert()
    {
        var submitted = new AliPayCRMConfig { MallID = 10001, ID = 99 };
        var (_, error) = await AliPayConfigSaveBusiness.ResolveAsync(submitted,
            (_, _) => Task.FromResult<AliPayCRMConfig>(null));
        Assert.Equal("配置不存在，请刷新页面后重试", error);
        Assert.Equal(99, submitted.ID);
    }

    [Fact]
    public async Task Config_from_other_mall_is_rejected()
    {
        var (_, error) = await AliPayConfigSaveBusiness.ResolveAsync(new() { MallID = 10001, ID = 7 },
            (_, _) => Task.FromResult(new AliPayCRMConfig { MallID = 10002, ID = 7 }));
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Stale_zero_id_uses_stored_version_and_status()
    {
        var submitted = new AliPayCRMConfig { MallID = 10001, CardVersion = 31 };
        var stored = new AliPayCRMConfig { MallID = 10001, ID = 7, CardVersion = 30, UpgradeStatus = 11 };
        var (existing, error) = await AliPayConfigSaveBusiness.ResolveAsync(submitted, (_, _) => Task.FromResult(stored));
        Assert.Null(error);
        Assert.Same(stored, existing);
        Assert.Equal(7, submitted.ID);
        var types = new List<int>();
        var result = await AliPayConfigSaveBusiness.SaveAsync(existing, 2, new() { MallID = 10001 },
            () => Task.FromResult<string>(null), request =>
            {
                types.Add(request.AliPayConfigType);
                return Task.FromResult(new ResponseModel());
            });
        Assert.Null(result);
        Assert.Equal(new[] { 2, 1 }, types);
        Assert.Equal(30, stored.CardVersion);
        Assert.Equal(11, stored.UpgradeStatus);
    }

    [Fact]
    public async Task Save_blocked_config_is_rejected()
    {
        var (_, error) = await AliPayConfigSaveBusiness.ResolveAsync(new() { MallID = 10001 },
            (_, _) => Task.FromResult(new AliPayCRMConfig { MallID = 10001, ID = 7, UpgradeStatus = 20 }));
        Assert.Equal("升级处理中，暂不能保存", error);
    }

    [Theory]
    [InlineData("template", "failed", false)]
    [InlineData("template", null, false)]
    [InlineData("persist", "failed", true)]
    [InlineData("form", "failed", true)]
    public async Task Failure_stops_following_steps(string failureAt, string message, bool expectedPersist)
    {
        var persisted = false;
        var calls = new List<string>();
        var error = await AliPayConfigSaveBusiness.SaveAsync(new() { MallID = 10001, CardVersion = 31 }, 2,
            new() { MallID = 10001 }, () =>
            {
                calls.Add("persist"); persisted = true;
                return Task.FromResult(failureAt == "persist" ? "failed" : null);
            }, request =>
            {
                var step = request.AliPayConfigType == 2 ? "template" : "form";
                calls.Add(step);
                return Task.FromResult(step != failureAt ? new ResponseModel() : message == null ? null
                    : new ResponseModel { Code = -1, Message = message });
            });
        Assert.NotNull(error);
        Assert.Equal(expectedPersist, persisted);
        Assert.Equal(failureAt == "template" ? new[] { "template" }
            : failureAt == "persist" ? new[] { "template", "persist" }
            : new[] { "template", "persist", "form" }, calls);
        if (failureAt == "form") Assert.StartsWith("配置已保存，但开卡表单同步失败：", error);
    }

    [Fact]
    public async Task Form_exception_is_reported_and_retry_sends_again()
    {
        var attempts = 0;
        var saves = 0;
        Task<ResponseModel> Notify(MemberCardConfigNotifyRequest request)
        {
            Assert.Equal(1, request.AliPayConfigType);
            if (++attempts == 1) throw new InvalidOperationException("OP unavailable");
            return Task.FromResult(new ResponseModel());
        }
        Task<string> Persist() { saves++; return Task.FromResult<string>(null); }
        var config = new AliPayCRMConfig { MallID = 10001, CardVersion = 31 };
        var failed = await AliPayConfigSaveBusiness.SaveAsync(config, 1, null, Persist, Notify);
        Assert.Contains("配置已保存", failed);
        var retry = await AliPayConfigSaveBusiness.SaveAsync(config, 1, null, Persist, Notify);
        Assert.Null(retry);
        Assert.Equal(2, attempts);
        Assert.Equal(2, saves);
    }

    [Fact]
    public async Task Effective_30_open_tab_preserves_legacy_notification_path()
    {
        var calls = 0;
        var result = await AliPayConfigSaveBusiness.SaveAsync(new() { MallID = 10001, CardVersion = 30 }, 1,
            null, () => Task.FromResult<string>(null), _ => { calls++; return Task.FromResult(new ResponseModel()); });
        Assert.Null(result);
        Assert.Equal(0, calls);
    }
}
