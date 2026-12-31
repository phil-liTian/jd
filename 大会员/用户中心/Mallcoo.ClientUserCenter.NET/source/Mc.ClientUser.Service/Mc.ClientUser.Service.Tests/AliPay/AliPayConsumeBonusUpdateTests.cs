using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json.Linq;
using Raven.Serializer.WithMsgPackCli;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayConsumeBonusUpdateTests
{
    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public async Task Consume_order_survives_queue_rpc_and_platform_clone(int version)
    {
        var task = MallCardSNSTaskBusiness.CreateBonusUpdateTask(10025, 123, 12.5, "consume-id",
            BonusAction.Cost, ConsBonusOrigin.TMallCloudMall, "merchant-order", "alipay-transaction");
        var restored = BsonSerializer.Deserialize<MallCardSNSTask>(task.ToBson());
        var serializer = new MsgPackCliSerializer();
        var request = serializer.Deserialize<MallCardNotifyRequest>(
            serializer.Serialize(MallCardSNSTaskBusiness.CreateNotifyRequest(restored)));
        var alipay = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);
        var other = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);
        JObject payload = null;

        var result = await AlipayObserver.UpdateRoutineCardAsync(alipay, version, Card(),
            () => Task.FromResult(new AliPayRewriteResult()), tradeNo =>
            {
                payload = Payload(alipay.Bonus, tradeNo);
                return Task.FromResult(new ResponseModel());
            });

        Assert.Equal(1, result.Code);
        Assert.Equal(JTokenType.String, payload["ext_info"].Type);
        Assert.Equal("alipay-transaction", (string)JObject.Parse((string)payload["ext_info"])["trade_no"]);
        Assert.Equal("12.5", (string)payload["merchant_card_msg_info"]["changed_point"]);
        Assert.Equal(10025, alipay.MallID);
        Assert.Equal(123, alipay.UserID);
        Assert.Equal("consume-id", alipay.RefID);
        Assert.Equal("merchant-order", alipay.TradeNo);
        Assert.Equal(ConsBonusOrigin.TMallCloudMall, alipay.ConsBonusOrigin);
        Assert.Equal(2, other.Act);
        Assert.Equal((SNSType)0, other.SNSType);
        Assert.Equal(12.5, other.Bonus);
    }

    [Theory]
    [InlineData(BonusAction.Cost)]
    [InlineData(BonusAction.CostScan)]
    [InlineData(BonusAction.CostPhotograph)]
    public void Consume_task_records_the_event_order_and_origin(BonusAction action)
    {
        var task = MallCardSNSTaskBusiness.CreateBonusUpdateTask(10025, 123, 10, "event",
            action, ConsBonusOrigin.TMallCloudMall, "merchant-order", "alipay-order");
        Assert.Equal(ConsBonusOrigin.TMallCloudMall, task.ConsBonusOrigin);
        Assert.Equal("alipay-order", task.TradeSerialNo);
        Assert.Equal("merchant-order", task.TradeNo);
    }

    [Theory]
    [InlineData(BonusAction.SignIn)]
    [InlineData(BonusAction.Manual)]
    [InlineData(BonusAction.NewUser)]
    public async Task Non_consume_action_does_not_treat_channel_number_as_consume_origin(BonusAction action)
    {
        var task = MallCardSNSTaskBusiness.CreateBonusUpdateTask(10025, 123, 10, "event",
            action, ConsBonusOrigin.TMallCloudMall, "unrelated-order", "unrelated-serial");
        Assert.Equal((ConsBonusOrigin)0, task.ConsBonusOrigin);
        Assert.Null(task.TradeSerialNo);
        var request = MallCardSNSTaskBusiness.CreateNotifyRequest(task);
        await AssertNoTradeNo(request);
    }

    public static IEnumerable<object[]> OtherOrigins()
        => System.Enum.GetValues<ConsBonusOrigin>().Where(x => x != ConsBonusOrigin.TMallCloudMall)
            .Append((ConsBonusOrigin)0).Select(x => new object[] { x });

    [Theory]
    [MemberData(nameof(OtherOrigins))]
    public async Task Other_channels_including_legacy_koubei_do_not_send_trade_no(ConsBonusOrigin origin)
    {
        var request = Request();
        request.ConsBonusOrigin = origin;
        await AssertNoTradeNo(request);
    }

    [Theory]
    [InlineData(30, null)]
    [InlineData(30, "")]
    [InlineData(30, " ")]
    [InlineData(31, null)]
    [InlineData(31, "")]
    [InlineData(31, " ")]
    public async Task Missing_alipay_order_continues_update_without_fallback_even_after_rewrite(int version, string serial)
    {
        var request = Request();
        request.TradeSerialNo = serial;
        request.TradeNo = "merchant-order-must-not-be-used";
        var sequence = new List<string>();
        JObject payload = null;
        var result = await AlipayObserver.UpdateRoutineCardAsync(request, version, Card(),
            () =>
            {
                sequence.Add("rewrite");
                return Task.FromResult(new AliPayRewriteResult { Attempted = true, Succeeded = true });
            }, tradeNo =>
            {
                sequence.Add("update");
                Assert.Null(tradeNo);
                payload = Payload(request.Bonus, tradeNo);
                return Task.FromResult(new ResponseModel());
            });

        Assert.Equal(1, result.Code);
        Assert.Equal(version == 31 ? new[] { "rewrite", "update" } : new[] { "update" }, sequence);
        Assert.NotNull(payload);
        Assert.Null(payload["ext_info"]);
        Assert.Equal("10", (string)payload["merchant_card_msg_info"]["changed_point"]);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public async Task Missing_alipay_order_preserves_actual_update_failure(int version)
    {
        var request = Request();
        request.TradeSerialNo = null;
        var failure = new ResponseModel { Code = -1, Message = "remote failure" };
        var result = await AlipayObserver.UpdateRoutineCardAsync(request, version, Card(),
            () => Task.FromResult(new AliPayRewriteResult { Attempted = true, Succeeded = true }),
            tradeNo =>
            {
                Assert.Null(tradeNo);
                return Task.FromResult(failure);
            });

        Assert.Same(failure, result);
    }

    [Fact]
    public async Task Zero_point_change_does_not_require_or_send_an_order()
    {
        var request = Request();
        request.Bonus = 0;
        request.TradeSerialNo = null;
        await AssertNoTradeNo(request);
    }

    [Fact]
    public async Task Historical_tasks_and_rpc_requests_without_origin_remain_ordinary_updates()
    {
        var document = new MallCardSNSTask { MallID = 10025, UserID = 123, Act = 2, Bonus = 10 }.ToBsonDocument();
        document.Remove(nameof(MallCardSNSTask.ConsBonusOrigin));
        document.Remove(nameof(MallCardSNSTask.TradeSerialNo));
        document.Remove(nameof(MallCardSNSTask.TradeNo));
        var oldTask = BsonSerializer.Deserialize<MallCardSNSTask>(document);
        var request = MallCardSNSTaskBusiness.CreateNotifyRequest(oldTask);
        Assert.Equal((ConsBonusOrigin)0, request.ConsBonusOrigin);
        await AssertNoTradeNo(request);

        var serializer = new MsgPackCliSerializer();
        var legacy = new AliPayDeleteNotificationContractTests.LegacyNotifyRequest
        {
            MallID = 10025, UserID = 123, Act = 2
        };
        request = serializer.Deserialize<MallCardNotifyRequest>(serializer.Serialize(legacy));
        Assert.Equal((ConsBonusOrigin)0, request.ConsBonusOrigin);
        await AssertNoTradeNo(request);
    }

    [Fact]
    public async Task Rewrite_success_continues_consume_update_and_retry_keeps_the_same_order()
    {
        var request = Request();
        var sequence = new List<string>();
        var result = await AlipayObserver.UpdateRoutineCardAsync(request, 31, Card(),
            () =>
            {
                sequence.Add("rewrite");
                return Task.FromResult(new AliPayRewriteResult { Attempted = true, Succeeded = true });
            }, tradeNo =>
            {
                sequence.Add(tradeNo);
                return Task.FromResult(new ResponseModel { Code = -1, Message = "remote failure" });
            });
        Assert.Equal(-1, result.Code);
        Assert.Equal("remote failure", result.Message);
        Assert.Equal(new[] { "rewrite", "alipay-order" }, sequence);

        result = await AlipayObserver.UpdateRoutineCardAsync(request, 31, Card(),
            () => Task.FromResult(new AliPayRewriteResult()), tradeNo =>
            {
                sequence.Add(tradeNo);
                return Task.FromResult(new ResponseModel());
            });
        Assert.Equal(1, result.Code);
        Assert.Equal(new[] { "rewrite", "alipay-order", "alipay-order" }, sequence);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 2)]
    public async Task Rewrite_failure_or_busy_defers_the_consume_update(bool busy, int code)
    {
        var result = await AlipayObserver.UpdateRoutineCardAsync(Request(), 31, Card(),
            () => Task.FromResult(new AliPayRewriteResult { Attempted = true, Busy = busy }),
            _ => throw new InvalidOperationException("must not send"));
        Assert.Equal(code, result.Code);
    }

    [Fact]
    public async Task Ordinary_sync_still_finishes_after_successful_rewrite()
    {
        var request = Request();
        request.ConsBonusOrigin = ConsBonusOrigin.WeiXinMall;
        var result = await AlipayObserver.UpdateRoutineCardAsync(request, 31, Card(),
            () => Task.FromResult(new AliPayRewriteResult { Attempted = true, Succeeded = true }),
            _ => throw new InvalidOperationException("must not send another update"));
        Assert.Equal(1, result.Code);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    public void Shared_task_mapping_preserves_open_delete_and_migration_metadata(int act, int expectedAct)
    {
        var task = new MallCardSNSTask
        {
            MallID = 10025, UserID = 123, Act = act, AuthToken = "h5-token", OpenID = "uid",
            AliPayH5OpenID = "h5-uid", MallCardSNSID = 45, RefID = "biz-card", SNSType = SNSType.AliPay,
            AliPayTargetTemplateID = "project-31", AliPayMigrationTaskID = 91
        };
        var request = MallCardSNSTaskBusiness.CreateNotifyRequest(task);
        Assert.Equal(expectedAct, request.Act);
        Assert.Equal(task.AuthToken, request.AuthToken);
        Assert.Equal(task.OpenID, request.OpenID);
        Assert.Equal(task.AliPayH5OpenID, request.AliPayH5OpenID);
        Assert.Equal(task.MallCardSNSID, request.MallCardSNSID);
        Assert.Equal(task.RefID, request.RefID);
        Assert.Equal(task.SNSType, request.SNSType);
        Assert.Equal(task.AliPayTargetTemplateID, request.AliPayTargetTemplateID);
        Assert.Equal(task.AliPayMigrationTaskID, request.AliPayMigrationTaskID);
        Assert.Equal(act == 3 ? task.CreateTime : (DateTime?)null, request.AliPayDeleteTaskCreateTime);
    }

    private static async Task AssertNoTradeNo(MallCardNotifyRequest request)
    {
        var sent = false;
        var result = await AlipayObserver.UpdateRoutineCardAsync(request, 30, Card(), updateCard: tradeNo =>
        {
            sent = true;
            Assert.Null(tradeNo);
            Assert.Null(Payload(request.Bonus, tradeNo)["ext_info"]);
            return Task.FromResult(new ResponseModel());
        });
        Assert.Equal(1, result.Code);
        Assert.True(sent);
    }

    private static MallCardNotifyRequest Request() => new()
    {
        Act = 2, MallID = 10025, UserID = 123, Bonus = 10, RefID = "consume",
        ConsBonusOrigin = ConsBonusOrigin.TMallCloudMall, TradeNo = "merchant-order", TradeSerialNo = "alipay-order"
    };

    private static MallCardSNS Card() => new() { ID = 45, MallID = 10025, UserID = 123, RefID = "biz-card" };

    private static JObject Payload(double bonus, string tradeNo)
        => JObject.Parse(AlipayHelper.BuildExactCardUpdate("biz-card", "template", "local-card", 100,
            "会员", new DateTime(2026, 11, 30), bonus, tradeNo));
}
