using System.Net;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;
using Shouldly;
using OpCode = Mc.OPService.Code.CodeEnum;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayNativeOpenCardLinkTests
{
    [Theory]
    [InlineData(0, 11)]
    [InlineData(30, 0)]
    [InlineData(30, 10)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    [InlineData(30, 20)]
    [InlineData(30, 21)]
    [InlineData(30, 22)]
    [InlineData(30, 90)]
    [InlineData(31, 0)]
    [InlineData(31, 20)]
    [InlineData(31, 21)]
    [InlineData(31, 30)]
    public async Task Link_uses_only_the_effective_version_and_its_default_template(int version, int status)
    {
        var result = await BuildAsync(new AliPayCRMConfig { CardVersion = version, UpgradeStatus = status });
        result.CardVersion.ShouldBe(version == 0 ? 30 : version);
        result.CanCopy.ShouldBeTrue();
        result.Addresses.Select(a => a.DataSource).ShouldBe(new[] { 21, 27 });
        foreach (var address in result.Addresses)
            Query(address.Url)["template_id"].ShouldBe(version == 31 ? "project-31" : "default-30");
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public async Task Each_version_has_two_four_segment_addresses_with_separate_sources(int version)
    {
        var result = await BuildAsync(new AliPayCRMConfig { CardVersion = version });
        result.Addresses.Select(a => a.DataSource).ShouldBe(new[] { 21, 27 });
        result.Addresses.Select(a => a.SourceName).ShouldBe(new[] { "支付宝小程序", "支付宝 NFC" });
        foreach (var address in result.Addresses)
        {
            var query = Query(address.Url);
            new Uri(address.Url).GetLeftPart(UriPartial.Path).ShouldBe("https://memberprod.alipay.com/account/openform/activecard.htm");
            query["app_id"].ShouldBe("mall-app");
            query["isv_app_id"].ShouldBe("isv-app");
            query["callback"].ShouldBe("https://m.mallcoo.cn/api/user/Alipay/OpenCardFromAli");
            query["webview_options"].ShouldBe("canPullDown=NO&transparentTitle=auto");
            query["out_string"].ShouldBe($"13295$10004$支付宝会员卡${address.DataSource}");
            query["out_string"].Split('$').Length.ShouldBe(4);
        }
        var smallProgram = Query(result.Addresses[0].Url);
        var nfc = Query(result.Addresses[1].Url);
        foreach (var key in smallProgram.Keys.Where(k => k != "out_string"))
            smallProgram[key].ShouldBe(nfc[key]);
        ((int)Mc.Mall.Enum.DataSource.MiniAliPay).ShouldBe(21);
        ((int)Mc.Mall.Enum.DataSource.AliPayNFC).ShouldBe(27);
    }

    [Fact]
    public async Task No_config_keeps_both_addresses_on_the_default_legacy_template()
    {
        var result = await BuildAsync(null);
        result.CardVersion.ShouldBe(30);
        foreach (var address in result.Addresses)
            Query(address.Url)["template_id"].ShouldBe("default-30");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Missing_default_grade_or_its_template_never_uses_another_grade(bool missingTemplate)
    {
        var cards = Cards();
        if (!missingTemplate) cards.Single(c => c.IsDefault).IsDefault = false;
        var templates = Templates();
        if (missingTemplate) templates.RemoveAll(t => t.MemberCardConfigID == 72);
        var result = await BuildAsync(new AliPayCRMConfig { CardVersion = 30 }, cards, templates);
        result.CanCopy.ShouldBeFalse();
        result.Addresses.ShouldAllBe(a => string.IsNullOrWhiteSpace(a.Url));
        result.Error.ShouldContain(missingTemplate ? "默认等级卡模板" : "默认会员卡等级");
    }

    [Theory]
    [InlineData(31, "")]
    [InlineData(99, "project-31")]
    public async Task Missing_project_or_unknown_version_never_falls_back_to_legacy(int version, string projectId)
    {
        var result = await BuildAsync(new AliPayCRMConfig { CardVersion = version }, projectId: projectId);
        result.CanCopy.ShouldBeFalse();
        result.Addresses.ShouldAllBe(a => string.IsNullOrWhiteSpace(a.Url));
        result.Error.ShouldContain(version == 31 ? "3.1 项目模板" : "版本");
    }

    [Fact]
    public async Task Authorization_request_queries_both_card_types_for_this_mall()
    {
        var calls = 0;
        var result = await BuildAsync(null, query: request =>
        {
            calls++;
            request.MallID.ShouldBe(13295);
            request.Status.ShouldBe((int)Status.Normal);
            request.AppTypes.ShouldBe(new[] { AliAppBizType.MemberCard, AliAppBizType.MallGroupMemberCard });
            return Task.FromResult(Success(new List<AppAuthDTO> { App() }));
        });
        result.CanCopy.ShouldBeTrue();
        calls.ShouldBe(1);
    }

    [Fact]
    public async Task Member_card_authorization_wins_and_keeps_the_mall_and_ISV_pair()
    {
        var group = App("group-mall", "group-isv", AliAppBizType.MallGroupMemberCard);
        var result = await WithApps(group, App());
        foreach (var address in result.Addresses)
        {
            Query(address.Url)["app_id"].ShouldBe("mall-app");
            Query(address.Url)["isv_app_id"].ShouldBe("isv-app");
        }
    }

    [Fact]
    public async Task Group_card_is_used_when_no_active_normal_member_card_is_available()
    {
        var inactive = App();
        inactive.Actived = false;
        var frozen = App();
        frozen.Status = Status.Freezed;
        var empty = App("");
        var group = App("group-mall", "group-isv");
        group.AppTypes = new() { AliAppBizType.MallGroupMemberCard };
        var result = await WithApps(inactive, frozen, empty, null, group);
        foreach (var address in result.Addresses)
        {
            Query(address.Url)["app_id"].ShouldBe("group-mall");
            Query(address.Url)["isv_app_id"].ShouldBe("group-isv");
        }
    }

    [Fact]
    public async Task Missing_ISV_of_selected_member_card_does_not_borrow_another_authorization()
    {
        var result = await WithApps(App(isv: ""), App("group", "another-isv", AliAppBizType.MallGroupMemberCard));
        result.CanCopy.ShouldBeFalse();
        result.Addresses.ShouldAllBe(a => string.IsNullOrWhiteSpace(a.Url));
        result.Error.ShouldContain("服务商 AppID");
    }

    [Fact]
    public async Task No_valid_card_authorization_has_an_actionable_message()
    {
        var result = await WithApps(App(type: (AliAppBizType)3));
        result.CanCopy.ShouldBeFalse();
        result.Addresses.ShouldAllBe(a => string.IsNullOrWhiteSpace(a.Url));
        result.Error.ShouldContain("会员卡授权");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task OP_failure_disables_copy_instead_of_breaking_the_page(int failure)
    {
        var result = await BuildAsync(null, query: _ => failure == 3
            ? Task.FromException<ResponseModel<List<AppAuthDTO>>>(new IOException("OP unavailable"))
            : Task.FromResult(failure == 0 ? null : new ResponseModel<List<AppAuthDTO>>
            {
                Code = failure == 1 ? (OpCode)(-1) : OpCode.Success,
                Data = failure == 1 ? new() : null
            }));
        result.CanCopy.ShouldBeFalse();
        result.Addresses.ShouldAllBe(a => string.IsNullOrWhiteSpace(a.Url));
        result.Error.ShouldContain("授权信息查询失败");
    }

    [Fact]
    public async Task Every_dynamic_query_value_is_encoded_as_one_parameter()
    {
        const string untrusted = "id&extra=1#value\"<script>";
        var result = await BuildAsync(new AliPayCRMConfig { CardVersion = 31 }, projectId: untrusted,
            query: _ => Task.FromResult(Success(new List<AppAuthDTO> { App(untrusted, untrusted) })));
        foreach (var address in result.Addresses)
        {
            var query = Query(address.Url);
            query.Count.ShouldBe(6);
            query["app_id"].ShouldBe(untrusted);
            query["template_id"].ShouldBe(untrusted);
            query["isv_app_id"].ShouldBe(untrusted);
            address.Url.ShouldNotContain("<script>");
        }
    }

    [Fact]
    public async Task Link_view_shows_readonly_address_and_metadata_without_save_fields()
    {
        var model = await BuildAsync(new AliPayCRMConfig { CardVersion = 31 });
        var html = await RenderAsync(model);
        WebUtility.HtmlDecode(html).ShouldContain("原生开卡地址");
        WebUtility.HtmlDecode(html).ShouldContain("3.1 合并模板");
        WebUtility.HtmlDecode(html).ShouldContain("商场 AppID");
        WebUtility.HtmlDecode(html).ShouldContain("支付宝小程序");
        WebUtility.HtmlDecode(html).ShouldContain("支付宝 NFC");
        foreach (var source in new[] { 21, 27 })
        {
            html.ShouldContain($"id=\"aliPayNativeOpenCardUrl{source}\"");
            html.ShouldContain($"id=\"btnCopyAliPayNativeOpenCardUrl{source}\"");
            html.ShouldContain($"id=\"aliPayNativeOpenCardCopyStatus{source}\"");
        }
        System.Text.RegularExpressions.Regex.Matches(html, "<textarea").Count.ShouldBe(2);
        html.ShouldContain("readonly");
        html.ShouldContain("type=\"button\"");
        html.ShouldNotContain("name=");
        html.ShouldContain("mall-app");
        html.ShouldContain("project-31");
    }

    [Fact]
    public async Task Missing_configuration_view_disables_copy_and_escapes_the_error()
    {
        var html = await RenderAsync(new AliPayNativeOpenCardLinkModel { CardVersion = 30, Error = "<script>bad</script>" });
        System.Text.RegularExpressions.Regex.Matches(html, "<button[^>]*disabled").Count.ShouldBe(2);
        WebUtility.HtmlDecode(html).ShouldContain("支付宝小程序");
        WebUtility.HtmlDecode(html).ShouldContain("支付宝 NFC");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
        html.ShouldNotContain("<textarea");
    }

    private static Task<string> RenderAsync(AliPayNativeOpenCardLinkModel model) =>
        AliPayCardUpgradeDetailViewTests.RenderAsync("/Views/AliPay/_AliPayNativeOpenCardLink.cshtml", model);

    private static Task<AliPayNativeOpenCardLinkModel> WithApps(params AppAuthDTO[] apps) =>
        BuildAsync(null, query: _ => Task.FromResult(Success(apps.ToList())));

    private static Task<AliPayNativeOpenCardLinkModel> BuildAsync(AliPayCRMConfig config,
        List<MemberCardConfig> cards = null, List<MemberCardConfigSNS> templates = null, string projectId = "project-31",
        Func<GetAppAuthListRequest, Task<ResponseModel<List<AppAuthDTO>>>> query = null) =>
        AliPayNativeOpenCardLinkBuilder.BuildAsync(13295, config, cards ?? Cards(), templates ?? Templates(), projectId,
            query ?? (_ => Task.FromResult(Success(new List<AppAuthDTO> { App() }))));

    private static List<MemberCardConfig> Cards() => new()
    {
        new() { ID = 71, MallID = 13295, Title = "金卡", CardLevel = (Mc.ClientUser.Enum.CardLevel)1 },
        new() { ID = 72, MallID = 13295, Title = "普通会员", CardLevel = (Mc.ClientUser.Enum.CardLevel)2, IsDefault = true }
    };

    private static List<MemberCardConfigSNS> Templates() => new()
    {
        new() { ID = 101, MallID = 13295, MemberCardConfigID = 71, RefID = "first-30" },
        new() { ID = 102, MallID = 13295, MemberCardConfigID = 72, RefID = "default-30" }
    };

    private static AppAuthDTO App(string mall = "mall-app", string isv = "isv-app", AliAppBizType type = AliAppBizType.MemberCard) =>
        new() { AuthAppId = mall, ISVAppID = isv, AppType = type, Actived = true, Status = Status.Normal };

    private static ResponseModel<List<AppAuthDTO>> Success(List<AppAuthDTO> apps) =>
        new() { Code = OpCode.Success, Data = apps };

    private static Dictionary<string, string> Query(string url) => new Uri(url).Query.TrimStart('?').Split('&')
        .Select(part => part.Split('=', 2)).ToDictionary(pair => WebUtility.UrlDecode(pair[0]), pair => WebUtility.UrlDecode(pair[1]));
}
