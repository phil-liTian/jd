using Mc.ClientUser.Service.ContractModel;
using Raven.Serializer.WithMsgPackCli;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class MemberCardConfigNotifySerializationTests
{
    [Fact]
    public void Existing_msgpack_request_defaults_to_grade_broadcast()
    {
        var serializer = new MsgPackCliSerializer();
        var old = new LegacyNotifyRequest { MallID = 10001, MemberCardConfigID = 7, Act = 2 };
        var current = serializer.Deserialize<MemberCardConfigNotifyRequest>(serializer.Serialize(old));
        Assert.Equal(10001, current.MallID);
        Assert.Equal(7, current.MemberCardConfigID);
        Assert.Equal(2, current.Act);
        Assert.Equal(0, current.AliPayConfigType);
        Assert.Null(current.AliPayProjectTemplate);
    }

    [Fact]
    public void Project_notification_roundtrip_keeps_unsaved_details()
    {
        var serializer = new MsgPackCliSerializer();
        var request = new MemberCardConfigNotifyRequest
        {
            MallID = 10001, Act = 2, AliPayConfigType = 2,
            AliPayProjectTemplate = new()
            {
                MallID = 10001, UnifiedBackgroundImage = "https://img.example/card.png", CardNoShowWays = 2,
                IsDiyCardTitile = true, DiyCardTitle = "Mall Card", IsShowInfoBar = true,
                InfoShowContent = new() { 1, 2 },
                SysFunctionResList = new() { new() { ID = 7, SysfunctionResID = 11, Name = "积分", ResDesc = "积分明细" } }
            }
        };
        var current = serializer.Deserialize<MemberCardConfigNotifyRequest>(serializer.Serialize(request));
        Assert.Equal(2, current.AliPayConfigType);
        Assert.Equal(0, current.MemberCardConfigID);
        Assert.Equal(current.MallID, current.AliPayProjectTemplate.MallID);
        Assert.Equal(request.AliPayProjectTemplate.UnifiedBackgroundImage, current.AliPayProjectTemplate.UnifiedBackgroundImage);
        Assert.Equal(2, current.AliPayProjectTemplate.CardNoShowWays);
        Assert.True(current.AliPayProjectTemplate.IsDiyCardTitile);
        Assert.Equal("Mall Card", current.AliPayProjectTemplate.DiyCardTitle);
        Assert.Equal(new[] { 1, 2 }, current.AliPayProjectTemplate.InfoShowContent);
        Assert.Equal("积分明细", Assert.Single(current.AliPayProjectTemplate.SysFunctionResList).ResDesc);
    }

    public class LegacyNotifyRequest : RequestModel
    {
        public long MallID { get; set; }
        public long MemberCardConfigID { get; set; }
        public int Act { get; set; }
    }
}
