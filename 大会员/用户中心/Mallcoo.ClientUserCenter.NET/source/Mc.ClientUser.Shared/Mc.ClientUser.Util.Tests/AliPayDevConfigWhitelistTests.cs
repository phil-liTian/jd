using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayDevConfigWhitelistTests
{
    [Theory]
    [InlineData("mc_sj610348", "mc_sj610348", true)]
    [InlineData("mc_sj610348,other", "other", true)]
    [InlineData("mc_sj610348", "nobody", false)]
    [InlineData("", "mc_sj610348", false)]
    [InlineData(null, "mc_sj610348", false)]
    public void IsAllowed_parses_csv_accounts(string csv, string account, bool expected)
    {
        AliPayDevConfigWhitelist.IsAllowed(csv, account).ShouldBe(expected);
    }
}
