using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Raven.Serializer.WithMsgPackCli;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayH5OpenCardContinuationTests
{
    [Fact]
    public void First_H5_registration_preserves_open_intent_after_local_membership_creation()
    {
        var member = ModelConverter.ConvertObject<MallCardPostCModel, AddMember>(new MallCardPostCModel
        {
            MallID = 10276, UID = 5028176, SNSType = SNSType.AliPay,
            OauthID = "alipay-user", Access_Token = "h5-token"
        });

        var task = AliPayH5OpenCardContinuation.CreateMemberSyncTask(10276, 5028176, member);

        Assert.Equal("alipay-user", task.AliPayH5OpenID);
        Assert.Equal("h5-token", task.AuthToken);
        Assert.Equal(2, task.Act);
        Assert.Equal((SNSType)0, task.SNSType);
        Assert.Null(task.OpenID);
    }

    [Fact]
    public async Task Open_intent_survives_queue_and_notification_without_changing_other_platforms()
    {
        var queued = AliPayH5OpenCardContinuation.CreateMemberSyncTask(10276, 5028176, Member());
        var task = BsonSerializer.Deserialize<MallCardSNSTask>(queued.ToBson());
        var serializer = new MsgPackCliSerializer();
        var request = serializer.Deserialize<MallCardNotifyRequest>(serializer.Serialize(new MallCardNotifyRequest
        {
            MallID = task.MallID, UserID = task.UserID, Act = task.Act,
            AuthToken = task.AuthToken, AliPayH5OpenID = task.AliPayH5OpenID
        }));
        var aliPayRequest = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);
        var otherRequest = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);

        var prepared = await AliPayH5OpenCardContinuation.TryPrepareOpenAsync(aliPayRequest, 31, false,
            (mallId, userId, openId) =>
            {
                Assert.Equal(10276, mallId);
                Assert.Equal(5028176, userId);
                Assert.Equal("alipay-user", openId);
                return Task.FromResult(Binding());
            });

        Assert.True(prepared);
        Assert.Equal(1, aliPayRequest.Act);
        Assert.Equal("h5-token", aliPayRequest.AuthToken);
        Assert.Equal(2, request.Act);
        Assert.Equal(2, otherRequest.Act);
        Assert.Null(otherRequest.OpenID);
        Assert.Equal((SNSType)0, otherRequest.SNSType);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Component_SPI_without_H5_token_keeps_normal_sync(string token)
    {
        var member = Member();
        member.Access_Token = token;
        var task = AliPayH5OpenCardContinuation.CreateMemberSyncTask(10276, 5028176, member);

        Assert.Null(task.AliPayH5OpenID);
        var request = Request();
        request.AliPayH5OpenID = task.AliPayH5OpenID;
        request.AuthToken = task.AuthToken;
        Assert.False(await AliPayH5OpenCardContinuation.TryPrepareOpenAsync(request, 31, false, UnexpectedRead));
        Assert.Equal(2, request.Act);
    }

    [Theory]
    [InlineData("mall")]
    [InlineData("user")]
    [InlineData("platform")]
    [InlineData("deleted")]
    [InlineData("openid")]
    public void Unrelated_or_incomplete_registration_does_not_authorize_H5_open(string mismatch)
    {
        var member = Member();
        switch (mismatch)
        {
            case "mall": member.MallID++; break;
            case "user": member.UID++; break;
            case "platform": member.SNSType = SNSType.WeiXin; break;
            case "deleted": member.Status = Status.Deleted; break;
            case "openid": member.OauthID = " "; break;
        }

        var task = AliPayH5OpenCardContinuation.CreateMemberSyncTask(10276, 5028176, member);

        Assert.Null(task.AliPayH5OpenID);
        Assert.Equal(2, task.Act);
    }

    [Fact]
    public void Offline_CRM_creation_without_registration_keeps_normal_broadcast()
    {
        var task = AliPayH5OpenCardContinuation.CreateMemberSyncTask(10276, 5028176, null);

        Assert.Null(task.AliPayH5OpenID);
        Assert.Equal("", task.AuthToken);
        Assert.Equal(2, task.Act);
    }

    [Theory]
    [InlineData(0, false, 2)]
    [InlineData(30, false, 2)]
    [InlineData(31, true, 2)]
    [InlineData(31, false, 3)]
    [InlineData(31, false, 1)]
    public async Task Legacy_version_existing_card_and_other_actions_are_unchanged(int version, bool hasCard, int act)
    {
        var request = Request();
        request.Act = act;

        Assert.False(await AliPayH5OpenCardContinuation.TryPrepareOpenAsync(request, version, hasCard, UnexpectedRead));
        Assert.Equal(act, request.Act);
    }

    [Theory]
    [InlineData("intent")]
    [InlineData("token")]
    [InlineData("platform")]
    [InlineData("snsid")]
    [InlineData("migration")]
    public async Task Ordinary_sync_and_targeted_migration_never_become_open_requests(string reason)
    {
        var request = Request();
        switch (reason)
        {
            case "intent": request.AliPayH5OpenID = null; break;
            case "token": request.AuthToken = " "; break;
            case "platform": request.SNSType = SNSType.WeiXin; break;
            case "snsid": request.MallCardSNSID = 9116; break;
            case "migration": request.AliPayTargetTemplateID = "project-31"; break;
        }

        Assert.False(await AliPayH5OpenCardContinuation.TryPrepareOpenAsync(request, 31, false, UnexpectedRead));
        Assert.Equal(2, request.Act);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("mall")]
    [InlineData("user")]
    [InlineData("openid")]
    [InlineData("platform")]
    [InlineData("deleted")]
    public async Task Changed_binding_does_not_open_card_for_another_identity(string mismatch)
    {
        var binding = Binding();
        switch (mismatch)
        {
            case "missing": binding = null; break;
            case "mall": binding.MallID++; break;
            case "user": binding.UserID++; break;
            case "openid": binding.OauthID = "another-user"; break;
            case "platform": binding.SNSEnum = SNSType.WeiXin; break;
            case "deleted": binding.Status = Status.Deleted; break;
        }
        var request = Request();

        Assert.False(await AliPayH5OpenCardContinuation.TryPrepareOpenAsync(request, 31, false,
            (_, _, _) => Task.FromResult(binding)));
        Assert.Equal(2, request.Act);
    }

    [Fact]
    public async Task Binding_read_failure_is_propagated_for_task_retry()
    {
        var request = Request();

        await Assert.ThrowsAsync<InvalidOperationException>(() => AliPayH5OpenCardContinuation.TryPrepareOpenAsync(
            request, 31, false, (_, _, _) => throw new InvalidOperationException("database unavailable")));
        Assert.Equal(2, request.Act);
    }

    [Fact]
    public void Historical_task_and_notification_have_no_H5_intent()
    {
        var document = new MallCardSNSTask { MallID = 10276, UserID = 5028176, Act = 2 }.ToBsonDocument();
        Assert.False(document.Contains(nameof(MallCardSNSTask.AliPayH5OpenID)));
        Assert.Null(BsonSerializer.Deserialize<MallCardSNSTask>(document).AliPayH5OpenID);

        var serializer = new MsgPackCliSerializer();
        var legacy = new AliPayDeleteNotificationContractTests.LegacyNotifyRequest
        {
            MallID = 10276, UserID = 5028176, Act = 2
        };
        Assert.Null(serializer.Deserialize<MallCardNotifyRequest>(serializer.Serialize(legacy)).AliPayH5OpenID);
    }

    private static AddMember Member() => new()
    {
        MallID = 10276, UID = 5028176, SNSType = SNSType.AliPay, Status = Status.Normal,
        OauthID = "alipay-user", Access_Token = "h5-token"
    };

    private static MallCardNotifyRequest Request() => new()
    {
        MallID = 10276, UserID = 5028176, Act = 2,
        AliPayH5OpenID = "alipay-user", AuthToken = "h5-token"
    };

    private static UserSNSInfo Binding() => new()
    {
        MallID = 10276, UserID = 5028176, SNSEnum = SNSType.AliPay,
        OauthID = "alipay-user", Status = Status.Normal
    };

    private static Task<UserSNSInfo> UnexpectedRead(long mallId, long userId, string openId)
        => throw new InvalidOperationException("This request must not read a binding");
}
