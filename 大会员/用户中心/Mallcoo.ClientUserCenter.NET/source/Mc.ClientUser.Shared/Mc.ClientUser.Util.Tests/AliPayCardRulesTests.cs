using Mc.ClientUser.Enum;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayCardRulesTests
{
    [Theory]
    [InlineData(31, 0, true)]
    [InlineData(30, 11, true)]
    [InlineData(30, 22, true)]
    [InlineData(30, 0, false)]
    [InlineData(30, 10, false)]
    [InlineData(30, 90, false)]
    public void IsNewUi_uses_version_or_status_band(int version, int status, bool expected)
    {
        AliPayCardRules.IsNewUi(version, status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(20, true)]
    [InlineData(21, true)]
    [InlineData(22, true)]
    [InlineData(11, false)]
    [InlineData(12, false)]
    [InlineData(30, false)]
    [InlineData(90, false)]
    public void IsSaveBlocked_only_during_execution(int status, bool expected)
    {
        AliPayCardRules.IsSaveBlocked(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(11, true)]
    [InlineData(12, true)]
    [InlineData(10, false)]
    [InlineData(20, false)]
    public void CanAutoRecheck_only_for_11_and_12(int status, bool expected)
    {
        AliPayCardRules.CanAutoRecheck(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(22, true)]
    [InlineData(0, false)]
    [InlineData(30, false)]
    [InlineData(90, false)]
    public void ShowsUpgradeBanner_for_10_through_22(int status, bool expected)
    {
        AliPayCardRules.ShowsUpgradeBanner(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(false, 0, 30)]
    [InlineData(true, 0, 30)]
    [InlineData(true, 30, 30)]
    [InlineData(true, 31, 31)]
    [InlineData(true, 32, 32)]
    public void ResolveCardVersion_treats_missing_config_and_zero_as_v30(bool hasConfig, int stored, int expected)
    {
        AliPayCardRules.ResolveCardVersion(hasConfig, stored).ShouldBe(expected);
    }
}
