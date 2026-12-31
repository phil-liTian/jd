using System.Net;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.MP.WebSite.Tests.AliPay;
using Mc.Mall.Enum;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.MeiTuan;

public class MeiTuanPointAuthViewTests
{
    private const string ViewPath = "/Views/Shared/_MeiTuanPointAuthBlock.cshtml";

    [Fact]
    public async Task Normal_auth_shows_platform_status_and_separate_fields()
    {
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync(ViewPath,
            new MeiTuanMemberPointAuthHis
            {
                Source = "MT",
                SNSType = SNSType.MeiTuanByMT,
                Status = Status.Normal,
                CreateTime = new DateTime(2026, 12, 2, 13, 39, 54),
                MemberCard = "MT20261200000000297",
                OpPoiId = "AUTOTEST_poi",
                PlanShopExternalCode = "AUTOTEST_shop",
                UniqueId = "655e4a15baa24b52a754eb4ed76c3cb1"
            }));

        html.ShouldContain("授权平台：");
        html.ShouldContain("美团（MT）");
        html.ShouldContain("积分授权状态：");
        html.ShouldContain("已授权");
        html.ShouldNotContain("已解绑");
        html.ShouldNotContain("解绑时间：");
        html.ShouldContain("授权时间：");
        html.ShouldNotContain("卡号：");
        html.ShouldNotContain("门店 OpPoiId：");
        html.ShouldNotContain("门店编码：");
        html.ShouldNotContain("UniqueId：");
        html.ShouldNotContain("AUTOTEST_poi");
        html.ShouldNotContain("AUTOTEST_shop");
        html.ShouldNotContain("655e4a15baa24b52a754eb4ed76c3cb1");
        html.ShouldNotContain("；卡号");
        html.ShouldNotContain("；门店OpPoiId");
    }

    [Fact]
    public async Task Deleted_auth_shows_unbound_status_and_unbind_time()
    {
        var unbindTime = new DateTime(2026, 12, 2, 14, 5, 6);
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync(ViewPath,
            new MeiTuanMemberPointAuthHis
            {
                Source = "DP",
                SNSType = SNSType.MeiTuanByDP,
                Status = Status.Deleted,
                CreateTime = new DateTime(2026, 12, 2, 13, 39, 54),
                UpdateTime = unbindTime,
                MemberCard = "MT20261200000000297",
                UniqueId = "655e4a15baa24b52a754eb4ed76c3cb1"
            }));

        html.ShouldContain("大众点评（DP）");
        html.ShouldContain("积分授权状态：");
        html.ShouldContain("已解绑");
        html.ShouldContain("解绑时间：");
        html.ShouldContain(unbindTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
    }

    [Fact]
    public async Task Unbound_card_block_renders_identity_once_and_reuses_auth_block()
    {
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync(
            "/Views/Shared/_MeiTuanSNSCardBlock.cshtml",
            (new List<Mc.ClientUser.Entity.UserSNSInfo>(), "MT20261200000000297", new MeiTuanMemberPointAuthHis
            {
                Source = "MT",
                SNSType = SNSType.MeiTuanByMT,
                Status = Status.Deleted,
                CreateTime = new DateTime(2026, 12, 2, 13, 39, 54),
                UpdateTime = new DateTime(2026, 12, 2, 14, 5, 6),
                OpUserId = "AUTOTEST_op",
                MemberCard = "MT20261200000000297",
                UniqueId = "655e4a15baa24b52a754eb4ed76c3cb1"
            })));

        html.ShouldContain("AUTOTEST_op");
        html.ShouldContain("已解绑");
        html.ShouldContain("解绑时间：");
        System.Text.RegularExpressions.Regex.Matches(html, "卡号：").Count.ShouldBe(1);
        System.Text.RegularExpressions.Regex.Matches(html, "授权时间：").Count.ShouldBe(1);
    }

    [Fact]
    public async Task Bound_card_without_auth_still_shows_card_no_once()
    {
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync(
            "/Views/Shared/_MeiTuanSNSCardBlock.cshtml",
            (new List<Mc.ClientUser.Entity.UserSNSInfo>
            {
                new Mc.ClientUser.Entity.UserSNSInfo
                {
                    OauthID = "AUTOTEST_op",
                    CreateTime = new DateTime(2026, 12, 2, 13, 39, 54)
                }
            }, "MT20261200000000297", (MeiTuanMemberPointAuthHis)null)));

        html.ShouldContain("AUTOTEST_op");
        html.ShouldContain("MT20261200000000297");
        System.Text.RegularExpressions.Regex.Matches(html, "卡号：").Count.ShouldBe(1);
        html.ShouldContain("未授权");
    }

    [Fact]
    public async Task Empty_card_no_falls_back_to_auth_member_card_once()
    {
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync(
            "/Views/Shared/_MeiTuanSNSCardBlock.cshtml",
            (new List<Mc.ClientUser.Entity.UserSNSInfo>
            {
                new Mc.ClientUser.Entity.UserSNSInfo
                {
                    OauthID = "AUTOTEST_op",
                    CreateTime = new DateTime(2026, 12, 2, 13, 39, 54)
                }
            }, "", new MeiTuanMemberPointAuthHis
            {
                Source = "DP",
                SNSType = SNSType.MeiTuanByDP,
                Status = Status.Normal,
                CreateTime = new DateTime(2026, 12, 2, 16, 2, 16),
                MemberCard = "MT20261200000000323"
            })));

        html.ShouldContain("MT20261200000000323");
        System.Text.RegularExpressions.Regex.Matches(html, "卡号：").Count.ShouldBe(1);
        html.ShouldNotContain("<p class=\"form-control-static\"></p>");
    }

    [Fact]
    public async Task Missing_auth_shows_explicit_unauthorized_status()
    {
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync<MeiTuanMemberPointAuthHis>(ViewPath, null));

        html.ShouldContain("积分授权状态：");
        html.ShouldContain("未授权");
        html.ShouldNotContain("授权平台：");
    }
}
