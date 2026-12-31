using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Util;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Raven.Serializer.WithMsgPackCli;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayDeleteNotificationContractTests
{
    [Fact]
    public void Legacy_notification_has_no_delete_task_time()
    {
        var serializer = new MsgPackCliSerializer();
        var request = new LegacyNotifyRequest { MallID = 10276, UserID = 5028176, Act = 3 };

        var current = serializer.Deserialize<MallCardNotifyRequest>(serializer.Serialize(request));

        Assert.Equal(request.MallID, current.MallID);
        Assert.Equal(request.UserID, current.UserID);
        Assert.Equal(3, current.Act);
        Assert.Null(current.AliPayDeleteTaskCreateTime);
    }

    [Fact]
    public void Delete_task_time_survives_msgpack_notification()
    {
        var serializer = new MsgPackCliSerializer();
        var created = new DateTime(2026, 11, 3, 20, 27, 0, DateTimeKind.Local);
        var request = new MallCardNotifyRequest { MallID = 10276, Act = 3, AliPayDeleteTaskCreateTime = created };

        var current = serializer.Deserialize<MallCardNotifyRequest>(serializer.Serialize(request));

        Assert.True(current.AliPayDeleteTaskCreateTime.HasValue);
        Assert.Equal(created.ToUniversalTime(), current.AliPayDeleteTaskCreateTime.Value.ToUniversalTime());
    }

    [Fact]
    public void Platform_clone_keeps_task_time_and_isolates_selected_card()
    {
        var request = new MallCardNotifyRequest
        {
            MallID = 10276, UserID = 5028176, Act = 3,
            AliPayDeleteTaskCreateTime = new DateTime(2026, 11, 3, 20, 27, 0, DateTimeKind.Local)
        };

        var aliPay = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);
        aliPay.MallCardSNSID = 9116;
        aliPay.RefID = "old-card";
        var other = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);

        Assert.Equal(request.AliPayDeleteTaskCreateTime, aliPay.AliPayDeleteTaskCreateTime);
        Assert.Equal(request.AliPayDeleteTaskCreateTime, other.AliPayDeleteTaskCreateTime);
        Assert.Equal(0, request.MallCardSNSID);
        Assert.Equal(0, other.MallCardSNSID);
        Assert.Null(request.RefID);
        Assert.Null(other.RefID);
    }

    [Fact]
    public void Legacy_open_record_has_no_accepted_time()
    {
        var legacy = new MallCardDistributeRecord().ToBsonDocument();
        legacy.Remove(nameof(MallCardDistributeRecord.AliPayLastOpenAcceptedAt));

        var current = BsonSerializer.Deserialize<MallCardDistributeRecord>(legacy);

        Assert.Null(current.AliPayLastOpenAcceptedAt);
    }

    [Fact]
    public void Accepted_time_survives_bson_round_trip()
    {
        var acceptedAt = new DateTime(2026, 11, 3, 20, 27, 17, DateTimeKind.Local);
        var record = new MallCardDistributeRecord { AliPayLastOpenAcceptedAt = acceptedAt };

        var current = BsonSerializer.Deserialize<MallCardDistributeRecord>(record.ToBson());

        Assert.Equal(acceptedAt, current.AliPayLastOpenAcceptedAt);
        Assert.Equal(DateTimeKind.Local, current.AliPayLastOpenAcceptedAt.Value.Kind);
    }

    [Fact]
    public void Binding_delete_request_keeps_task_time_in_msgpack()
    {
        var serializer = new MsgPackCliSerializer();
        var request = new AliPayCardNotifyRequest
        {
            MallID = 10276, UserID = 5028176, Act = 3, MallCardSNSID = 9116,
            RefID = "same-card", AliPayDeleteTaskCreateTime = new DateTime(2026, 11, 3, 20, 27, 0, DateTimeKind.Local)
        };

        var current = serializer.Deserialize<AliPayCardNotifyRequest>(serializer.Serialize(request));

        Assert.Equal(request.AliPayDeleteTaskCreateTime.Value.ToUniversalTime(), current.AliPayDeleteTaskCreateTime.Value.ToUniversalTime());
        Assert.Equal(request.MallCardSNSID, current.MallCardSNSID);
        Assert.Equal(request.RefID, current.RefID);
    }

    public class LegacyNotifyRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public int Act { get; set; }
    }
}
