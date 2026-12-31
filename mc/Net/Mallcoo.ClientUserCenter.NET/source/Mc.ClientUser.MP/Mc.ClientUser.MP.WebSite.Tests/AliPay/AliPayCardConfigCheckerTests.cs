using Mc.ClientUser.MP.Business.AliPay;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardConfigCheckerTests
{
    [Fact]
    public void Check_returns_empty_when_all_items_pass()
    {
        AliPayCardConfigChecker.Check(Valid()).ShouldBeEmpty();
    }

    [Fact]
    public void Check_reports_each_failed_item()
    {
        var input = Valid();
        input.UnifiedBackgroundImage = "";
        input.BackgroundReachable = false;
        input.IsDiyCardTitle = true;
        input.DiyCardTitle = "";
        input.CardNoShowWays = 0;
        input.ProjectTemplateCount = 2;
        var codes = AliPayCardConfigChecker.Check(input).Select(t => t.Code).ToArray();
        codes.ShouldBe(new[] { "C-1", "C-2", "C-3", "C-5" });
    }

    [Fact]
    public void Check_passes_when_effective_title_is_10_chars()
    {
        var input = Valid();
        input.MallName = new string('商', 10);
        AliPayCardConfigChecker.Check(input).ShouldBeEmpty();
    }

    [Fact]
    public void Check_reports_effective_title_longer_than_10_chars()
    {
        var input = Valid();
        input.MallName = new string('商', 11);
        var item = AliPayCardConfigChecker.Check(input).Single();
        item.Code.ShouldBe("C-2");
        item.Reason.ShouldBe("请设置不超过10字的卡title");
    }

    [Fact]
    public void Check_uses_diy_title_when_configured()
    {
        var input = Valid();
        input.MallName = new string('商', 11);
        input.IsDiyCardTitle = true;
        input.DiyCardTitle = new string('卡', 10);
        AliPayCardConfigChecker.Check(input).ShouldBeEmpty();
    }

    [Fact]
    public void Check_reports_missing_template()
    {
        var input = Valid();
        input.ProjectTemplateCount = 0;
        AliPayCardConfigChecker.Check(input).Single().Code.ShouldBe("C-4");
    }

    private static AliPayCardCheckInput Valid()
    {
        return new AliPayCardCheckInput
        {
            UnifiedBackgroundImage = "https://img/a.png",
            BackgroundReachable = true,
            IsDiyCardTitle = false,
            MallName = "商场",
            CardNoShowWays = 1,
            ProjectTemplateCount = 1,
            ProjectTemplateRefId = "T1"
        };
    }
}
