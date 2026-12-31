using System.Net;
using System.Web;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.ClientUser.MP.WebSite.Util;
using SNSType = Mc.Mall.Enum.SNSType;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayOpenCardParametersTests
{
    [Theory]
    [InlineData(30, "default-30", "2", "m.mallcoo.cn")]
    [InlineData(31, "project-31", "2", "m.mallcoo.cn")]
    [InlineData(30, "default-30", "0", "m-t.mallcoo.cn")]
    [InlineData(31, "project-31", "0", "m-t.mallcoo.cn")]
    public async Task VersionsReadTheirOwnSavedTemplateAndAllEightParameters(int version, string templateId,
        string environmentType, string mobileHost)
    {
        var model = await Build(version, environmentType: environmentType);
        model.Errors.ShouldBeEmpty();
        model.Parameters.Count.ShouldBe(8);
        Value(model, "native").ShouldBe(NativeUrl(templateId));
        model.Parameters.Single(p => p.Key == "native").Name.ShouldBe("积分补录入会链接");
        Value(model, "h5").ShouldBe($"https://{mobileHost}/a/passport/10276/ALi/UnionMemberUser");
        model.Parameters.Single(p => p.Key == "callback").Name.ShouldBe("Callback地址（会员付）");
        Value(model, "callback").ShouldBe($"https://{mobileHost}/api/user/Alipay/OpenCardFromAli");
        Value(model, "outString").ShouldBe("10276$10004$支付宝会员卡$27");
        Value(model, "pid").ShouldBe("single-pid");
        Value(model, "appId").ShouldBe("single-app");
        Value(model, "isvAppId").ShouldBe("single-isv");
        Value(model, "mallId").ShouldBe("10017792");
        model.Parameters.Where(p => p.CanRefresh).Select(p => p.Key).ShouldBe(new[] { "native" });
    }

    [Fact]
    public async Task GroupAuthorizationWinsAndUsesRequestedMallInsteadOfFirstMall()
    {
        var group = App(true);
        group.MallInfos.Insert(0, new() { MallID = 11732, AlipayMallID = "wrong-first-mall" });
        var model = await Build(31, apps: new() { App(), group });
        Value(model, "pid").ShouldBe("group-pid");
        Value(model, "appId").ShouldBe("group-app");
        Value(model, "isvAppId").ShouldBe("group-isv");
        Value(model, "mallId").ShouldBe("10017792");
    }

    [Theory]
    [InlineData(30, "default-30", false, "2", "m.mallcoo.cn")]
    [InlineData(31, "project-31", true, "2", "m.mallcoo.cn")]
    [InlineData(30, "default-30", false, "0", "m-t.mallcoo.cn")]
    [InlineData(31, "project-31", true, "0", "m-t.mallcoo.cn")]
    public async Task NativeUrlIsAppliedOnceWithVersionTemplateAndSelectedMerchant(int version, string templateId, bool group,
        string environmentType, string mobileHost)
    {
        var calls = 0;
        var url = "https://memberprod.alipay.com/account/openform/activatecard.htm?ticket=remote%2Btoken&scene=card";
        var model = await Build(version, apps: new() { App(), App(group) }, applyUrl: request =>
        {
            calls++;
            request.MallID.ShouldBe(10276);
            request.PlatForm.ShouldBe(PlatForm.Ali);
            request.AppId.ShouldBe(group ? "group-app" : "single-app");
            var biz = JObject.Parse(request.BizContent);
            biz.Properties().Select(p => p.Name).ShouldBe(new[] { "template_id", "callback", "out_string" });
            ((string)biz["template_id"]).ShouldBe(templateId);
            ((string)biz["callback"]).ShouldBe($"https://{mobileHost}/a/passport/10276/ALi/UnionMemberUser");
            ((string)biz["out_string"]).ShouldBe("10276$5$$21");
            return Task.FromResult(Success(HttpUtility.UrlEncode(url)));
        }, environmentType: environmentType);
        calls.ShouldBe(1);
        Value(model, "native").ShouldBe(url);
    }

    [Theory]
    [InlineData(30, "exception")]
    [InlineData(31, "exception")]
    [InlineData(30, "null")]
    [InlineData(31, "null")]
    [InlineData(30, "error")]
    [InlineData(31, "error")]
    [InlineData(30, "empty")]
    [InlineData(31, "empty")]
    [InlineData(30, "encoded-empty")]
    [InlineData(31, "encoded-empty")]
    public async Task OpFailureLeavesNativeValueBlankWithoutFallbackOrExceptionText(int version, string kind)
    {
        var calls = 0;
        var model = await Build(version, applyUrl: _ =>
        {
            calls++;
            if (kind == "exception") throw new IOException("private-error");
            ResponseModel<string> response = kind switch
            {
                "null" => null,
                "error" => new() { Code = (Mc.OPService.Code.CodeEnum)(-1), Data = "invalid-url", Message = "private-error" },
                "empty" => Success(" "),
                _ => Success("%20")
            };
            return Task.FromResult(response);
        });
        calls.ShouldBe(1);
        Value(model, "native").ShouldBeNull();
        Value(model, "pid").ShouldBe("single-pid");
        model.Errors.ShouldBeEmpty();
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync("/Views/AliPay/_AliPayOpenCardParametersTable.cshtml", model);
        var input = Regex.Match(html, "<input[^>]*id=\"aliPayParameter" + version + "_native\"[^>]*>").Value;
        input.ShouldNotBeNullOrEmpty();
        input.ShouldNotContain("placeholder=");
        Regex.Matches(html, "<button[^>]*disabled").Count.ShouldBe(1);
        html.ShouldNotContain("private-error");
        html.ShouldNotContain("invalid-url");
        var decodedHtml = WebUtility.HtmlDecode(html);
        decodedHtml.ShouldContain("积分补录入会链接");
        decodedHtml.ShouldContain("Callback地址（会员付）");
        decodedHtml.ShouldNotContain("原生开卡地址");
        decodedHtml.ShouldNotContain("领卡Callback地址");
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public async Task MissingTemplateOrAuthorizationDoesNotApplyAnUnscopedUrl(int version)
    {
        var calls = 0;
        Task<ResponseModel<string>> Apply(AliRequest _)
        {
            calls++;
            return Task.FromResult(Success("unexpected"));
        }
        Value(await Build(version, templates: new(), applyUrl: Apply), "native").ShouldBeNull();
        Value(await Build(version, apps: new(), applyUrl: Apply), "native").ShouldBeNull();
        var conflict = App();
        conflict.AuthAppId = "another-merchant";
        Value(await Build(version, apps: new() { App(), conflict }, applyUrl: Apply), "native").ShouldBeNull();
        calls.ShouldBe(0);
    }

    [Fact]
    public async Task LegacySingleMallUsesTopLevelMallAndTMallIdButNeverOldKoubeiId()
    {
        var app = App();
        app.MallInfos = null;
        app.TMallID = "legacy-cloud-mall";
        app.AliMallID = "old-koubei";
        Value(await Build(30, apps: new() { app }), "mallId").ShouldBe("legacy-cloud-mall");
        app.TMallID = null;
        var missing = await Build(30, apps: new() { app });
        Value(missing, "mallId").ShouldBeNull();
        missing.Errors.ShouldContain(e => e.Contains("商圈 ID"));
    }

    [Fact]
    public async Task GroupDoesNotBorrowSingleMallFallbackAndMissingFieldsAreNotBorrowed()
    {
        var group = App(true);
        group.MallInfos[0].AlipayMallID = "";
        group.MallID = 10276;
        group.TMallID = "not-group-mall";
        group.AuthPID = null;
        group.ISVAppID = null;
        var model = await Build(31, apps: new() { App(), group });
        Value(model, "appId").ShouldBe("group-app");
        Value(model, "pid").ShouldBeNull();
        Value(model, "isvAppId").ShouldBeNull();
        Value(model, "mallId").ShouldBeNull();
        model.Errors.Count.ShouldBe(3);
    }

    [Theory]
    [InlineData("merchant")]
    [InlineData("isv")]
    [InlineData("pid")]
    [InlineData("mall")]
    public async Task ConflictingAuthorizationsAreNotSilentlyChosen(string field)
    {
        var second = App(true);
        if (field == "merchant") second.AuthAppId = "different";
        if (field == "isv") second.ISVAppID = "different";
        if (field == "pid") second.AuthPID = "different";
        if (field == "mall") second.MallInfos[0].AlipayMallID = "different";
        var model = await Build(31, apps: new() { App(true), second, App() });
        Value(model, "appId").ShouldBeNull();
        model.Errors.ShouldContain(e => e.Contains("冲突"));
    }

    [Fact]
    public async Task InvalidAndUnrelatedAuthorizationsAreExcluded()
    {
        var frozen = App(true);
        frozen.Status = Status.Freezed;
        var inactive = App(true);
        inactive.Actived = false;
        var unrelated = App(true);
        unrelated.MallID = 10276;
        unrelated.MallInfos[0].MallID = 99;
        var mini = App();
        mini.AppTypes = new() { AliAppBizType.Mini };
        Value(await Build(31, apps: new() { frozen, inactive, unrelated, mini, App(), null }), "appId").ShouldBe("single-app");
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public async Task MissingTemplatesDoNotSwitchVersionsOrPreventIndependentParameters(int version)
    {
        var templates = Templates().Where(t => version == 31 ? t.CardVersion != 31 : t.MemberCardConfigID != 72).ToList();
        var model = await Build(version, templates: templates);
        Value(model, "native").ShouldBeNull();
        Value(model, "appId").ShouldBe("single-app");
        Value(model, "h5").ShouldNotBeNullOrEmpty();
        model.Errors.ShouldContain(e => e.Contains("未配置"));
    }

    [Fact]
    public async Task LegacyTemplateUsesNormalDefaultGradeAndAcceptsMissingVersion()
    {
        var templates = Templates();
        templates.Single(t => t.MemberCardConfigID == 72).CardVersion = 0;
        var cards = Cards();
        cards.Insert(0, new() { ID = 71, MallID = 10276, IsDefault = true, Status = Mc.Mall.Enum.Status.Deleted });
        Value(await Build(30, cards, templates), "native").ShouldEndWith("=default-30");
        cards[1].IsDefault = false;
        Value(await Build(30, cards, templates), "native").ShouldBeNull();
    }

    [Fact]
    public async Task DuplicateDefaultGradesAndDuplicateMappingsAreRejected()
    {
        var cards = Cards();
        cards.Add(new() { ID = 73, MallID = 10276, IsDefault = true, Status = Mc.Mall.Enum.Status.Normal });
        Value(await Build(30, cards), "native").ShouldBeNull();
        var templates = Templates();
        templates.Add(new() { MallID = 10276, SNSType = SNSType.AliPay, MemberCardConfigID = 0, CardVersion = 31, RefID = "other" });
        var model = await Build(31, templates: templates);
        Value(model, "native").ShouldBeNull();
        model.Errors.ShouldContain(e => e.Contains("不唯一"));
    }

    [Theory]
    [InlineData("deleted")]
    [InlineData("foreign")]
    [InlineData("platform")]
    [InlineData("grade")]
    public async Task ProjectTemplateRejectsDeletedForeignPlatformAndGradeMappings(string kind)
    {
        var template = Templates().Single(t => t.CardVersion == 31);
        if (kind == "deleted") template.IsDeleted = true;
        if (kind == "foreign") template.MallID = 99;
        if (kind == "platform") template.SNSType = (SNSType)1;
        if (kind == "grade") template.MemberCardConfigID = 72;
        Value(await Build(31, templates: new() { template }), "native").ShouldBeNull();
    }

    [Fact]
    public async Task QueryIsScopedAndFailureLeavesNativeUrlEmptyWithoutApplying()
    {
        var calls = 0;
        var applyCalls = 0;
        var model = await AliPayOpenCardParametersBuilder.BuildAsync(10276, 31, Cards(), Templates(), "2", request =>
        {
            calls++;
            request.MallID.ShouldBe(10276);
            request.Status.ShouldBe(1);
            request.AppTypes.ShouldBe(new[] { AliAppBizType.MemberCard, AliAppBizType.MallGroupMemberCard });
            return Task.FromException<ResponseModel<List<AppAuthDTO>>>(new IOException("offline"));
        }, _ =>
        {
            applyCalls++;
            return Task.FromResult(Success("unexpected"));
        });
        calls.ShouldBe(1);
        applyCalls.ShouldBe(0);
        Value(model, "appId").ShouldBeNull();
        Value(model, "native").ShouldBeNull();
        model.Errors.ShouldContain(e => e.Contains("查询失败"));
    }

    [Fact]
    public async Task RenderedValuesAreReadonlyEscapedAndNeverIncludeAuthorizationSecrets()
    {
        var app = App();
        app.AuthPID = "\"><script>bad</script>";
        app.AppAuthToken = "secret-access-token";
        app.AppRefreshToken = "secret-refresh-token";
        app.ISVAppID = null;
        var templates = Templates();
        templates.Single(t => t.CardVersion == 31).RefID = "id&extra=1#fragment";
        var model = await Build(31, templates: templates, apps: new() { app });
        Value(model, "native").ShouldEndWith("=id%26extra%3D1%23fragment");
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync("/Views/AliPay/_AliPayOpenCardParametersTable.cshtml", model);
        Regex.Matches(html, "readonly").Count.ShouldBe(8);
        Regex.Matches(html, "<button[^>]*disabled").Count.ShouldBe(1);
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
        html.ShouldNotContain("secret-access-token");
        html.ShouldNotContain("secret-refresh-token");
        html.ShouldNotContain("name=");
        WebUtility.HtmlDecode(html).ShouldContain("OutString（NFC设备会员付）");
    }

    private static Task<AliPayOpenCardParametersModel> Build(int version, List<MemberCardConfig> cards = null,
        List<MemberCardConfigSNS> templates = null, List<AppAuthDTO> apps = null,
        Func<AliRequest, Task<ResponseModel<string>>> applyUrl = null, string environmentType = "2") =>
        AliPayOpenCardParametersBuilder.BuildAsync(10276, version, cards ?? Cards(), templates ?? Templates(), environmentType,
            _ => Task.FromResult(new ResponseModel<List<AppAuthDTO>> { Code = Mc.OPService.Code.CodeEnum.Success, Data = apps ?? new() { App() } }),
            applyUrl ?? (request => Task.FromResult(Success(HttpUtility.UrlEncode(NativeUrl((string)JObject.Parse(request.BizContent)["template_id"]))))));

    private static ResponseModel<string> Success(string url) => new() { Code = Mc.OPService.Code.CodeEnum.Success, Data = url };

    private static string NativeUrl(string templateId) =>
        "https://memberprod.alipay.com/account/openform/returned-by-alipay.htm?ticket=" + Uri.EscapeDataString(templateId);

    private static string Value(AliPayOpenCardParametersModel model, string key) => model.Parameters.Single(p => p.Key == key).Value;

    private static List<MemberCardConfig> Cards() => new()
    {
        new() { ID = 72, MallID = 10276, IsDefault = true, Status = Mc.Mall.Enum.Status.Normal }
    };

    private static List<MemberCardConfigSNS> Templates() => new()
    {
        new() { MallID = 10276, SNSType = SNSType.AliPay, MemberCardConfigID = 71, CardVersion = 30, RefID = "other-grade" },
        new() { MallID = 10276, SNSType = SNSType.AliPay, MemberCardConfigID = 72, CardVersion = 30, RefID = "default-30" },
        new() { MallID = 10276, SNSType = SNSType.AliPay, MemberCardConfigID = 0, CardVersion = 31, RefID = "project-31" }
    };

    private static AppAuthDTO App(bool group = false) => new()
    {
        MallID = group ? 0 : 10276, AuthAppId = group ? "group-app" : "single-app",
        ISVAppID = group ? "group-isv" : "single-isv", AuthPID = group ? "group-pid" : "single-pid",
        Status = Status.Normal, Actived = true,
        AppTypes = new() { group ? AliAppBizType.MallGroupMemberCard : AliAppBizType.MemberCard },
        MallInfos = new() { new() { MallID = 10276, AlipayMallID = "10017792" } }
    };
}
