using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayGroupNotificationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(999)]
    [InlineData(10276)]
    public async Task Notification_routes_to_actual_record_mall_instead_of_transport_mall(long incomingMall)
    {
        var f = new Fixture(); f.Request.MallID = incomingMall;
        Assert.Equal(1, (await f.Handle()).Code);
        Assert.Equal(11358, Assert.Single(f.Handled).MallID);
        Assert.Equal("merchant", f.Handled[0].AuthAppID);
    }

    [Fact]
    public async Task Shared_card_records_notify_each_mall_and_unbound_runs_once_for_the_group()
    {
        var f = new Fixture(); f.Records.Add(f.Record(10276));
        Assert.Equal(1, (await f.Handle()).Code);
        Assert.Equal(2, f.Handled.Count);
        Assert.Equal(1, f.ScopeLoads);
        f.Handled.Clear(); f.Request.Card_Status = "UNBUND";
        Assert.Equal(1, (await f.Handle()).Code);
        Assert.Single(f.Handled);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("uid")]
    [InlineData("merchant")]
    [InlineData("isv")]
    [InlineData("template")]
    [InlineData("unaccepted")]
    [InlineData("deleted")]
    public async Task Unresolved_notifications_request_retry_and_do_not_write_sns(string reason)
    {
        var f = new Fixture();
        switch (reason)
        {
            case "missing": f.Records.Clear(); break;
            case "uid": f.Records[0].OpenID = "other"; break;
            case "merchant": f.Request.AuthAppID = "other"; break;
            case "isv": f.Request.ISVAppID = "other"; break;
            case "template": f.Request.TemplateID = "other"; break;
            case "unaccepted": f.Records[0].AliPayLastOpenAcceptedAt = null; break;
            case "deleted": f.Records[0].Status = Status.Deleted; break;
        }
        Assert.NotEqual(1, (await f.Handle()).Code);
        Assert.Empty(f.Handled);
    }

    [Fact]
    public async Task Old_op_without_isv_cannot_fall_back_to_first_group_mall()
    {
        var f = new Fixture(); f.Request.MallID = 10276; f.Request.ISVAppID = null;
        Assert.NotEqual(1, (await f.Handle()).Code);
        Assert.Empty(f.Handled);
    }

    [Theory]
    [InlineData("template")]
    [InlineData(null)]
    public async Task V30_notification_keeps_legacy_handler(string template)
    {
        var f = new Fixture(); f.Request.MallID = 10276; f.Records.Clear();
        f.Request.TemplateID = template;
        f.Operations.LoadScope = _ => Task.FromResult<AliPayCardScope>(null);
        Assert.Null(await f.Handle());
        Assert.Empty(f.Handled);
    }

    [Fact]
    public async Task Group_notification_without_template_cannot_use_legacy_handler()
    {
        var f = new Fixture(); f.Request.MallID = 10276; f.Request.TemplateID = null;
        Assert.NotEqual(1, (await f.Handle()).Code);
        Assert.Empty(f.Handled);
    }

    [Fact]
    public async Task Handler_failure_is_not_acknowledged_as_success()
    {
        var f = new Fixture();
        f.Operations.Handle = (_, _) => Task.FromResult(new ResponseModel { Code = -1 });
        Assert.NotEqual(1, (await f.Handle()).Code);
    }

    [Fact]
    public async Task Same_template_and_biz_number_cannot_route_across_merchants()
    {
        var f = new Fixture(); f.Records.Add(f.Record(10276));
        f.Records[1].AliPayAuthAppID = "other-merchant";
        f.Operations.LoadScope = mall =>
        {
            var scope = AliPayGroupCardTests.Scope(mall);
            if (mall == 10276) scope.AuthAppID = "other-merchant";
            return Task.FromResult(scope);
        };
        Assert.NotEqual(1, (await f.Handle()).Code);
        Assert.Empty(f.Handled);
    }

    private sealed class Fixture
    {
        public ApliUserCardNotifyRequest Request = new() { MallID = 0, ISVAppID = "isv", TemplateID = "template",
            Biz_Card_No = "biz", AlipyUID = "uid", Event_Code = "CARD_STATUS_CHANGE", Card_Status = "NORMAL" };
        public List<MallCardDistributeRecord> Records = new();
        public List<ApliUserCardNotifyRequest> Handled = new();
        public int ScopeLoads;
        public AliPayCardNotificationService.Operations Operations;
        public Fixture()
        {
            Records.Add(Record(11358));
            Operations = new()
            {
                LoadRecords = _ => Task.FromResult(Records),
                LoadScope = mall => { ScopeLoads++; return Task.FromResult(AliPayGroupCardTests.Scope(mall)); },
                Query = (_, _) => Task.FromResult(AliPayCardScope.RemoteCardState.Present),
                Handle = (_, request) => { Handled.Add(request); return Task.FromResult(new ResponseModel()); }
            };
        }
        public MallCardDistributeRecord Record(long mall) => new()
        {
            MallID = mall, UserID = 7, SNSType = SNSType.AliPay, MsgID = "biz", OpenID = "uid",
            AliPayAuthAppID = "merchant", AliPayISVAppID = "isv", AliPayTemplateID = "template",
            AliPayLastOpenAcceptedAt = DateTime.Now
        };
        public Task<ResponseModel> Handle() => AliPayCardNotificationService.TryHandleAsync(Request, Operations);
    }
}
