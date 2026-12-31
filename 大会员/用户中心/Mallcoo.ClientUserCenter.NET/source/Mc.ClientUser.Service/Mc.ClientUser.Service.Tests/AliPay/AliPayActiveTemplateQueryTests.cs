using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayActiveTemplateQueryTests
{
    [Theory]
    [InlineData(null, 0)]
    [InlineData(0, 0)]
    [InlineData(30, 0)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    [InlineData(30, 20)]
    [InlineData(30, 21)]
    [InlineData(30, 22)]
    [InlineData(30, 90)]
    public async Task Legacy_effective_version_never_loads_prepared_project(int? version, int status)
    {
        var config = version.HasValue
            ? new AliPayCRMConfig { MallID = 11358, CardVersion = version.Value, UpgradeStatus = status } : null;
        var legacy = new MemberCardConfigSNS { MallID = 11358, MemberCardConfigID = 7, RefID = "legacy-default" };
        var projectReads = 0;
        var result = await MemberCardConfigSNSRepo.GetAliPayTemplateList(11358, 7, SNSType.AliPay,
            id => { Assert.Equal(11358, id); return Task.FromResult(config); },
            _ => { projectReads++; return Task.FromResult(Project()); },
            (id, gradeId, type) =>
            {
                Assert.Equal(11358, id);
                Assert.Equal(7, gradeId);
                Assert.Equal(SNSType.AliPay, type);
                return Task.FromResult(new List<MemberCardConfigSNS> { legacy });
            });

        Assert.Same(legacy, Assert.Single(result));
        Assert.Equal(0, projectReads);
        if (config != null) Assert.Equal(version, config.CardVersion);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(7L)]
    public async Task Effective_31_reads_project_without_loading_legacy_grades(long? gradeId)
    {
        var project = Project();
        var result = await MemberCardConfigSNSRepo.GetAliPayTemplateList(11358, gradeId, SNSType.AliPay,
            _ => Task.FromResult(new AliPayCRMConfig { MallID = 11358, CardVersion = 31 }),
            _ => Task.FromResult(project),
            (_, _, _) => throw new Exception("must not load legacy grades"));
        Assert.Same(project, Assert.Single(result));
    }

    [Theory]
    [InlineData(31)]
    [InlineData(32)]
    public async Task Nonlegacy_version_does_not_fall_back_to_legacy_grades(int version)
    {
        var legacyReads = 0;
        var result = await MemberCardConfigSNSRepo.GetAliPayTemplateList(11358, null, SNSType.AliPay,
            _ => Task.FromResult(new AliPayCRMConfig { MallID = 11358, CardVersion = version }),
            _ => Task.FromResult<MemberCardConfigSNS>(null),
            (_, _, _) => { legacyReads++; return Task.FromResult(new List<MemberCardConfigSNS> { new() { RefID = "legacy" } }); });
        Assert.Empty(result);
        Assert.Equal(0, legacyReads);
    }

    [Fact]
    public async Task Other_platform_uses_existing_query_without_reading_alipay_config()
    {
        var record = new MemberCardConfigSNS { SNSType = SNSType.WeiXin, RefID = "other-platform" };
        var result = await MemberCardConfigSNSRepo.GetAliPayTemplateList(11358, 7, SNSType.WeiXin,
            _ => throw new Exception("must not load alipay config"),
            _ => throw new Exception("must not load alipay project"),
            (_, gradeId, type) =>
            {
                Assert.Equal(7, gradeId);
                Assert.Equal(SNSType.WeiXin, type);
                return Task.FromResult(new List<MemberCardConfigSNS> { record });
            });
        Assert.Same(record, Assert.Single(result));
    }

    private static MemberCardConfigSNS Project() => new()
    {
        MallID = 11358, CardVersion = 31, MemberCardConfigID = 0, SNSType = SNSType.AliPay,
        RefID = "20261027000000006503350000300314"
    };
}
