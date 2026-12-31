using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayConfigDiffTests
{
    [Fact]
    public void Collect_skips_unchanged_fields()
    {
        var changes = AliPayConfigDiff.Collect(new[]
        {
            ("RedirectUrl", "跳转地址", "https://a", "https://a"),
            ("DiyCardTitle", "卡标题", "旧", "新")
        });
        changes.Count.ShouldBe(1);
        changes[0].Field.ShouldBe("DiyCardTitle");
        changes[0].FieldLabel.ShouldBe("卡标题");
        changes[0].Before.ShouldBe("旧");
        changes[0].After.ShouldBe("新");
    }
}
