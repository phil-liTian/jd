using System.Net.Http;
using System.Reflection;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Raven.Rpc.HttpProtocol;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

[Collection("AliPay app lookup")]
public class AliPayGroupCardQueryTests
{
    [Theory]
    [InlineData("biz", "template", "alipays://card/detail", AliPayCardScope.RemoteCardState.Present)]
    [InlineData("biz", null, "alipays://card/detail", AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData("biz", "other", "alipays://card/detail", AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData("other", "template", "alipays://card/detail", AliPayCardScope.RemoteCardState.Unknown)]
    [InlineData("biz", "template", null, AliPayCardScope.RemoteCardState.CardNumberOnly)]
    public void Reopening_card_requires_number_template_and_detail_url(string number, string template, string url,
        AliPayCardScope.RemoteCardState expected)
    {
        var response = Success(template, url);
        response.Data.CardInfo.BizCardNo = number;
        using var rpc = new CardQueryRpc(response);
        Assert.Equal(expected, AliPayGroupCardTests.Scope().Query("biz", requireTemplate: true));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("template")]
    public void Active_card_with_detail_url_does_not_require_query_template(string template)
    {
        using var rpc = new CardQueryRpc(Success(template, "alipays://card/detail"));
        Assert.Equal(AliPayCardScope.RemoteCardState.Present, AliPayGroupCardTests.Scope().Query("biz"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Card_numbers_without_detail_url_are_not_global_missing_or_present_evidence(string schemaUrl)
    {
        using var rpc = new CardQueryRpc(Success(null, schemaUrl));
        Assert.Equal(AliPayCardScope.RemoteCardState.CardNumberOnly, AliPayGroupCardTests.Scope().Query("biz"));
    }

    [Theory]
    [InlineData("biz", "other", null)]
    [InlineData("biz", "other", "alipays://card/detail")]
    [InlineData("other", null, null)]
    [InlineData("other", "template", "alipays://card/detail")]
    [InlineData(null, null, null)]
    public void Query_identity_conflicts_cannot_be_used_for_restore_or_unbound(string biz, string template, string schemaUrl)
    {
        var response = Success(template, schemaUrl);
        response.Data.CardInfo.BizCardNo = biz;
        using var rpc = new CardQueryRpc(response);
        Assert.Equal(AliPayCardScope.RemoteCardState.Unknown, AliPayGroupCardTests.Scope().Query("biz"));
    }

    [Theory]
    [InlineData("response")]
    [InlineData("data")]
    [InlineData("card")]
    [InlineData("error")]
    public void Incomplete_or_failed_query_remains_unknown(string missing)
    {
        var response = Success(null, null);
        switch (missing)
        {
            case "response": response = null; break;
            case "data": response.Data = null; break;
            case "card": response.Data.CardInfo = null; break;
            case "error": response.Code = (Mc.OPService.Code.CodeEnum)(-1); break;
        }
        using var rpc = new CardQueryRpc(response);
        Assert.Equal(AliPayCardScope.RemoteCardState.Unknown, AliPayGroupCardTests.Scope().Query("biz"));
    }

    [Fact]
    public void Explicit_original_missing_card_response_still_confirms_missing()
    {
        using var rpc = new CardQueryRpc(new AliResponseModel<CardQueryDTO>
        {
            Code = (Mc.OPService.Code.CodeEnum)(-1),
            Body = "{\"alipay_marketing_card_query_response\":{\"code\":\"40004\",\"sub_code\":\"CARD_NOT_EXIT\"}}"
        });
        Assert.Equal(AliPayCardScope.RemoteCardState.Missing, AliPayGroupCardTests.Scope().Query("biz"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Verified_notification_with_trace_query_shape_cleans_only_when_not_reopened(bool reopened)
    {
        using var rpc = new CardQueryRpc(Success(null, reopened ? "alipays://card/detail" : null));
        var scope = AliPayGroupCardTests.Scope();
        var processTime = DateTime.Now.AddMinutes(-3);
        var request = new ApliUserCardNotifyRequest
        {
            MallID = 11358, AuthAppID = scope.AuthAppID, ISVAppID = scope.ISVAppID, TemplateID = scope.TemplateID,
            AlipyUID = "uid", Biz_Card_No = "biz", Event_Code = "CARD_STATUS_CHANGE", Card_Status = "UNBUND",
            Process_Time = processTime, SignatureVerified = true
        };
        var cards = scope.MallIDs.Select((mall, index) => new MallCardSNS
        {
            ID = index + 1, MallID = mall, UserID = 7, OpenID = "uid", RefID = "biz", SNSType = SNSType.AliPay,
            Status = Status.Normal, CreateTime = reopened ? processTime.AddMinutes(1) : processTime.AddMinutes(-1),
            AliPayAuthAppID = scope.AuthAppID, AliPayISVAppID = scope.ISVAppID, AliPayAppliedTemplateID = scope.TemplateID
        }).ToList();
        var retired = new List<long>();
        var cleanups = 0;
        var lifecycle = new AliPayGroupCardCoordinator.LifecycleOperations
        {
            LoadReferences = () => Task.FromResult(cards.Where(t => t.Status == Status.Normal).ToList()),
            Query = () => Task.FromResult(scope.Query("biz")),
            HasNewAcceptance = since =>
            {
                Assert.Equal(processTime, since);
                return Task.FromResult(reopened);
            },
            Retire = card => { retired.Add(card.ID); card.Status = Status.Deleted; return Task.FromResult(true); },
            ClearBindings = () => { Assert.All(cards, card => Assert.Equal(Status.Deleted, card.Status)); cleanups++; return Task.CompletedTask; }
        };
        var operations = new AliPayCardNotificationService.Operations
        {
            LoadRecords = _ => Task.FromResult(new List<MallCardDistributeRecord>
            {
                new() { MallID = scope.MallID, UserID = 7, OpenID = "uid", MsgID = "biz", SNSType = SNSType.AliPay,
                    Status = Status.Normal, AliPayAuthAppID = scope.AuthAppID, AliPayISVAppID = scope.ISVAppID,
                    AliPayTemplateID = scope.TemplateID, AliPayLastOpenAcceptedAt = processTime.AddMinutes(reopened ? 1 : -1) }
            }),
            LoadScope = _ => Task.FromResult(scope),
            Handle = (target, notification) => AliPayGroupCardCoordinator.UnboundAsync(target, notification, lifecycle)
        };

        Assert.Equal(1, (await AliPayCardNotificationService.TryHandleAsync(request, operations)).Code);
        Assert.Equal(reopened ? 0 : 2, retired.Count);
        Assert.Equal(reopened ? 0 : 1, cleanups);
        Assert.Equal(1, (await AliPayCardNotificationService.TryHandleAsync(request, operations)).Code);
        Assert.Equal(reopened ? 0 : 2, retired.Count);
    }

    private static AliResponseModel<CardQueryDTO> Success(string template, string schemaUrl)
    {
        var card = new JObject { ["biz_card_no"] = "biz", ["external_card_no"] = "external" };
        if (template != null) card["template_id"] = template;
        var query = new JObject { ["code"] = "10000", ["msg"] = "Success", ["card_info"] = card };
        if (schemaUrl != null) query["schema_url"] = schemaUrl;
        return new AliResponseModel<CardQueryDTO>
        {
            Code = Mc.OPService.Code.CodeEnum.Success,
            Body = new JObject { ["alipay_marketing_card_query_response"] = query }.ToString(Formatting.None),
            Data = new CardQueryDTO
            {
                CardInfo = new MerchantCardDTO { BizCardNo = "biz", ExternalCardNo = "external", TemplateId = template },
                SchemaUrl = schemaUrl
            }
        };
    }

    private sealed class CardQueryRpc : RpcHttpClient, IDisposable
    {
        private readonly AliResponseModel<CardQueryDTO> response;
        private readonly FieldInfo instance = typeof(Mc.OPService.Client.APIClient).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        private readonly object previous;

        public CardQueryRpc(AliResponseModel<CardQueryDTO> response) : base("http://op.test")
        {
            this.response = response;
            previous = instance.GetValue(null);
            Mc.OPService.Client.APIClient.Init(this);
        }

        public override TResult Invoke<TData, TResult>(string url, TData data = default,
            IDictionary<string, string> urlParameters = null, HttpMethod httpMethod = null, int? timeout = null)
        {
            Assert.Equal("/ALI/Card/CardQuery", url, ignoreCase: true);
            var request = Assert.IsType<AliRequest>(data);
            Assert.Equal(10276L, request.MallID);
            Assert.Equal("merchant", request.AppId);
            var content = JObject.Parse(request.BizContent);
            Assert.Equal("biz", (string)content["target_card_no"]);
            Assert.Equal("BIZ_CARD", (string)content["target_card_no_type"]);
            return (TResult)(object)response;
        }

        public new void Dispose()
        {
            instance.SetValue(null, previous);
            base.Dispose();
        }
    }
}
