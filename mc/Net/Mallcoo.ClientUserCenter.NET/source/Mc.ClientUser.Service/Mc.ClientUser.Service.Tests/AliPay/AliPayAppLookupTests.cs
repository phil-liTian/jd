using System.Net.Http;
using System.Reflection;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util.AliPay;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;
using Newtonsoft.Json.Linq;
using Raven.Rpc.HttpProtocol;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

[CollectionDefinition("AliPay app lookup", DisableParallelization = true)]
public class AliPayAppLookupCollection
{
}

[Collection("AliPay app lookup")]
public class AliPayAppLookupTests
{
    [Theory]
    [InlineData(true, AliAppBizType.MemberCard)]
    [InlineData(false, AliAppBizType.MemberCard)]
    [InlineData(true, AliAppBizType.MallGroupMemberCard)]
    [InlineData(false, AliAppBizType.MallGroupMemberCard)]
    public async Task Template_create_and_modify_use_selected_isv_app_id(bool isCreate, AliAppBizType business)
    {
        var app = App("merchant-app", business);
        app.ISVAppID = "spi-isv-app";
        var spiAppId = await Resolve(Success(app));
        var request = JObject.Parse(AliPayTemplateBizContentBuilder.Build(new AliPayTemplateBuildInput
        {
            IsCreate = isCreate, TemplateId = "T31", SpiAppId = spiAppId,
            BrandName = "商场", CardShowName = "会员卡", BackgroundId = "background", LogoId = "logo",
            WriteOffType = "qrcode",
            Levels = new() { new() { Level = "金卡", LevelShowName = "金卡", LevelDesc = "金卡" } }
        }));

        Assert.Equal("spi-isv-app", (string)request["spi_app_id"]);
        Assert.Equal(isCreate ? null : "T31", (string)request["template_id"]);
        Assert.Equal("merchant-app", app.AuthAppId);
        Assert.Null(request["open_card_conf"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Selected_group_without_isv_does_not_use_merchant_or_other_authorization(string isvAppId)
    {
        var member = App("merchant-app", AliAppBizType.MemberCard);
        member.ISVAppID = "member-isv-app";
        var group = App("group-merchant-app", AliAppBizType.MallGroupMemberCard);
        group.ISVAppID = isvAppId;

        Assert.Null(await Resolve(Success(group, member)));
    }

    [Theory]
    [InlineData(AliAppBizType.MemberCard)]
    [InlineData(AliAppBizType.MallGroupMemberCard)]
    public async Task Current_business_list_identifies_member_card_application(AliAppBizType business)
    {
        var app = App("current", AliAppBizType.H5);
        app.AppTypes = new() { AliAppBizType.H5, business };

        Assert.Equal("current", await Resolve(Success(app)));
    }

    [Fact]
    public async Task Group_card_has_priority_over_member_regardless_of_obsolete_type()
    {
        var group = App("group", AliAppBizType.MemberCard);
        group.AppTypes = new() { AliAppBizType.MallGroupMemberCard };
        var member = App("member", AliAppBizType.H5);
        member.AppTypes = new() { AliAppBizType.MemberCard };

        Assert.Equal("group", await Resolve(Success(group, member)));
    }

    [Fact]
    public async Task Current_business_list_overrides_stale_member_card_type()
    {
        var app = App("h5", AliAppBizType.MemberCard);
        app.AppTypes = new() { AliAppBizType.H5 };

        Assert.Null(await Resolve(Success(app)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Empty_member_app_id_falls_back_to_usable_group(string appId)
    {
        Assert.Equal("group", await Resolve(Success(
            App(appId, AliAppBizType.MemberCard), App("group", AliAppBizType.MallGroupMemberCard))));
    }

    [Fact]
    public async Task Empty_first_member_app_id_does_not_hide_later_member()
    {
        Assert.Equal("member", await Resolve(Success(
            App(null, AliAppBizType.MemberCard), App("member", AliAppBizType.MemberCard))));
    }

    [Theory]
    [InlineData(AliAppBizType.MemberCard)]
    [InlineData(AliAppBizType.MallGroupMemberCard)]
    public async Task Legacy_response_without_business_list_remains_supported(AliAppBizType business)
    {
        Assert.Equal("legacy", await Resolve(Success(App("legacy", business))));
    }

    [Fact]
    public async Task Inactive_applications_are_excluded()
    {
        var app = App("inactive", AliAppBizType.MemberCard);
        app.Actived = false;

        Assert.Null(await Resolve(Success(app)));
    }

    [Fact]
    public async Task Abnormal_applications_are_excluded()
    {
        var app = App("abnormal", AliAppBizType.MemberCard);
        app.Status = (Status)(-1);

        Assert.Null(await Resolve(Success(app)));
    }

    [Fact]
    public async Task Null_records_do_not_hide_usable_applications()
    {
        Assert.Equal("member", await Resolve(Success(null, App("member", AliAppBizType.MemberCard))));
    }

    [Fact]
    public async Task Successful_empty_response_reports_no_application()
    {
        Assert.Null(await Resolve(Success()));
    }

    [Fact]
    public async Task Failed_op_query_preserves_failure_reason()
    {
        var response = Success();
        response.Code = (Mc.OPService.Code.CodeEnum)(-1);
        response.Message = "OP rejected";

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Resolve(response));
        Assert.Contains("查询支付宝会员卡应用失败", error.Message);
        Assert.Contains("OP rejected", error.Message);
    }

    [Fact]
    public async Task Missing_op_response_reports_query_failure()
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Resolve(null));
        Assert.Contains("查询支付宝会员卡应用失败", error.Message);
        Assert.Contains("无响应", error.Message);
    }

    private static AppAuthDTO App(string appId, AliAppBizType business) => new()
    {
        AuthAppId = appId, ISVAppID = appId, AppType = business, Status = Status.Normal, Actived = true
    };

    private static AliResponseModel<List<AppAuthDTO>> Success(params AppAuthDTO[] apps) => new()
    {
        Code = Mc.OPService.Code.CodeEnum.Success, Data = apps.ToList()
    };

    private static async Task<string> Resolve(AliResponseModel<List<AppAuthDTO>> response)
    {
        var instance = typeof(Mc.OPService.Client.APIClient).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        var previous = instance.GetValue(null);
        using var rpc = new AppQueryRpc(response);
        Mc.OPService.Client.APIClient.Init(rpc);
        try
        {
            var resolve = typeof(AliPayProjectTemplateSaver).GetMethod("ResolveSpiAppIdAsync", BindingFlags.Static | BindingFlags.NonPublic);
            return await (Task<string>)resolve.Invoke(null, new object[] { 10276L });
        }
        finally
        {
            instance.SetValue(null, previous);
        }
    }

    private sealed class AppQueryRpc : RpcHttpClient
    {
        private readonly AliResponseModel<List<AppAuthDTO>> response;

        public AppQueryRpc(AliResponseModel<List<AppAuthDTO>> response) : base("http://op.test")
        {
            this.response = response;
        }

        public override Task<TResult> InvokeAsync<TData, TResult>(string url, TData data = default,
            IDictionary<string, string> urlParameters = null, HttpMethod httpMethod = null, int? timeout = null)
        {
            Assert.Equal("/ALI/AliApi/GetAppAuthList", url, ignoreCase: true);
            var request = Assert.IsType<GetAppAuthListRequest>(data);
            Assert.Equal(10276L, request.MallID);
            Assert.Contains(AliAppBizType.MemberCard, request.AppTypes);
            Assert.Contains(AliAppBizType.MallGroupMemberCard, request.AppTypes);
            return Task.FromResult((TResult)(object)response);
        }
    }
}
