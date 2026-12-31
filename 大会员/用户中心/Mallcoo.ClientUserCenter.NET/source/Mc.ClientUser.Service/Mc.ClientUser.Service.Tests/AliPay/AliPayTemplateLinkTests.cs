using System.Net.Http;
using System.Reflection;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json.Linq;
using Raven.Rpc.HttpProtocol;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

[Collection("AliPay app lookup")]
public class AliPayTemplateLinkTests
{
    private const string MiniAppId = "2021001234567890";

    [Theory]
    [InlineData(true, "https://m.mallcoo.cn/10001/point?a=1&b=2#详情", "https://m.mallcoo.cn/10001/point?a=1&b=2#详情")]
    [InlineData(false, "https://m.mallcoo.cn/10001/point?a=1&b=2#详情", "https://m.mallcoo.cn/10001/point?a=1&b=2#详情")]
    [InlineData(true, "http://m.mallcoo.cn/10001/point?redirect=%2Fmember", "http://m.mallcoo.cn/10001/point?redirect=%2Fmember")]
    [InlineData(false, "http://m.mallcoo.cn/10001/point?redirect=%2Fmember", "http://m.mallcoo.cn/10001/point?redirect=%2Fmember")]
    [InlineData(true, "//m.mallcoo.cn/10001/point?a=1&b=2", "http://m.mallcoo.cn/10001/point?a=1&b=2")]
    [InlineData(false, "//m.mallcoo.cn/10001/point?a=1&b=2", "http://m.mallcoo.cn/10001/point?a=1&b=2")]
    public void Project_template_create_and_modify_use_mini_app_links(bool isCreate, string sourceUrl, string h5Url)
    {
        var instance = typeof(Mc.Mall.Client.APIClient).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(instance);
        var previous = instance.GetValue(null);
        using var rpc = new FunctionUrlRpc(sourceUrl);
        Mc.Mall.Client.APIClient.Init(rpc);
        try
        {
            var config = new AliPayCRMConfig
            {
                MallID = 10001, CardVersion = 31,
                IsShowInfoBar = true, InfoShowContent = new() { 1, 2 },
                SysFunctionResList = new() { new() { SysfunctionResID = 101, Name = "补录积分" } },
                SysFunctionResActionList = new() { new() { SysfunctionResID = 102, Name = "停车缴费" } }
            };
            var input = new AliPayTemplateBuildInput
            {
                IsCreate = isCreate, TemplateId = "T31", SpiAppId = "app",
                BrandName = "商场", CardShowName = "会员卡", BackgroundId = "background", LogoId = "logo",
                WriteOffType = "qrcode", Levels = new() { new() { Level = "金卡", LevelShowName = "金卡", LevelDesc = "金卡" } },
                ColumnInfoList = BuildEntries("BuildColumns", config),
                CardActionList = BuildEntries("BuildActions", config)
            };

            var request = JObject.Parse(AliPayTemplateBizContentBuilder.Build(input));

            Assert.Equal("miniAppUrl", (string)request["card_action_list"][0]["url_type"]);
            var page = (string)request["card_action_list"][0]["mini_app_url"]["mini_page_param"];
            Assert.StartsWith("v/index/index?url=", page);
            Assert.Equal(h5Url, System.Web.HttpUtility.ParseQueryString(page.Substring("v/index/index?".Length))["url"]);
            Assert.Equal(MiniAppId, (string)request["card_action_list"][0]["mini_app_url"]["mini_app_id"]);
            Assert.Null(request["card_action_list"][0]["url"]);
            Assert.Null(request["card_action_list"][0]["mini_app_url"]["mini_query_param"]);
            var columnUrl = (string)request["column_info_list"][2]["more_info"]["url"];
            var prefix = $"alipays://platformapi/startapp?appId={MiniAppId}&page=";
            Assert.StartsWith(prefix, columnUrl);
            Assert.Equal(page, Uri.UnescapeDataString(columnUrl.Substring(prefix.Length)));
            Assert.Null(request["column_info_list"][2]["more_info"]["mini_app_url"]);
            Assert.Equal("openWeb", (string)request["column_info_list"][2]["operate_type"]);
            Assert.Equal("补录积分", (string)request["column_info_list"][2]["title"]);
            Assert.Equal("停车缴费", (string)request["card_action_list"][0]["text"]);
            foreach (var column in request["column_info_list"].Take(2))
            {
                Assert.Equal("staticinfo", (string)column["operate_type"]);
                Assert.Null(column["more_info"]);
            }
            Assert.Equal(isCreate ? null : "T31", (string)request["template_id"]);
            Assert.Equal(new long[] { 101, 102 }, rpc.RequestedIds);
            Assert.Equal(31, config.CardVersion);
        }
        finally
        {
            instance.SetValue(null, previous);
        }
    }

    private static List<object> BuildEntries(string methodName, AliPayCRMConfig config)
    {
        var method = typeof(AliPayProjectTemplateSaver).GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(method);
        return (List<object>)method.Invoke(null, new object[] { config.MallID, config, MiniAppId });
    }

    [Fact]
    public async Task Link_target_uses_mini_application_lookup()
    {
        Assert.Equal(MiniAppId, await ResolveMiniApp(new Mc.OPService.ContractModel.ResponseModel<string>
        {
            Code = Mc.OPService.Code.CodeEnum.Success, Data = MiniAppId
        }));
    }

    [Fact]
    public async Task Missing_mini_application_does_not_fall_back_to_member_card_app()
    {
        Assert.Null(await ResolveMiniApp(new Mc.OPService.ContractModel.ResponseModel<string>
        {
            Code = Mc.OPService.Code.CodeEnum.Success
        }));
    }

    [Fact]
    public async Task Mini_application_lookup_preserves_op_failure()
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ResolveMiniApp(
            new Mc.OPService.ContractModel.ResponseModel<string> { Code = 0, Message = "OP rejected" }));
        Assert.Contains("OP rejected", error.Message);
    }

    [Fact]
    public async Task Mini_application_lookup_rejects_missing_op_response()
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ResolveMiniApp(null));
        Assert.Contains("查询支付宝小程序应用失败", error.Message);
    }

    private static async Task<string> ResolveMiniApp(Mc.OPService.ContractModel.ResponseModel<string> response)
    {
        var instance = typeof(Mc.OPService.Client.APIClient).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(instance);
        var previous = instance.GetValue(null);
        using var rpc = new MiniAppRpc(response);
        Mc.OPService.Client.APIClient.Init(rpc);
        try
        {
            var method = typeof(AliPayProjectTemplateSaver).GetMethod("ResolveMiniAppIdAsync", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(method);
            return await (Task<string>)method.Invoke(null, new object[] { 10001L });
        }
        finally
        {
            instance.SetValue(null, previous);
        }
    }

    private sealed class MiniAppRpc : RpcHttpClient
    {
        private readonly Mc.OPService.ContractModel.ResponseModel<string> response;

        public MiniAppRpc(Mc.OPService.ContractModel.ResponseModel<string> response) : base("http://op.test") => this.response = response;

        public override Task<TResult> InvokeAsync<TData, TResult>(string url, TData data = default,
            IDictionary<string, string> urlParameters = null, HttpMethod httpMethod = null, int? timeout = null)
        {
            var request = Assert.IsType<Mc.OPService.ContractModel.GetAppIdRequest>(data);
            Assert.Equal(10001L, request.MallID);
            Assert.Equal(Mc.OPService.Enum.PlatForm.Ali, request.PlatForm);
            Assert.Equal(Mc.OPService.Enum.AliAppBizType.Mini, request.AppType);
            return Task.FromResult((TResult)(object)response);
        }
    }

    private sealed class FunctionUrlRpc : RpcHttpClient
    {
        private readonly string sourceUrl;
        public List<long> RequestedIds { get; } = new();

        public FunctionUrlRpc(string sourceUrl) : base("http://mall.test") => this.sourceUrl = sourceUrl;

        public override TResult Invoke<TData, TResult>(string url, TData data = default,
            IDictionary<string, string> urlParameters = null, HttpMethod httpMethod = null, int? timeout = null)
        {
            var request = Assert.IsType<GetSysfunctionUrlListRequest>(data);
            Assert.Equal(10001L, request.MallID);
            RequestedIds.AddRange(request.SysfunctionResIDList);
            var result = Activator.CreateInstance<TResult>();
            typeof(TResult).GetProperty("Code").SetValue(result, 1);
            var dataProperty = typeof(TResult).GetProperty("Data");
            dataProperty.SetValue(result, JArray.FromObject(new[] { new { Url = sourceUrl } }).ToObject(dataProperty.PropertyType));
            return result;
        }
    }
}
