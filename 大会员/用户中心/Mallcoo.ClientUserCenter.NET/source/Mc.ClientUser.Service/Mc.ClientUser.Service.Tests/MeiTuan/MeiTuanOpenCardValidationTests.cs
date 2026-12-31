using System;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.ClientUser.Service.ContractModel;
using Xunit;

namespace Mc.ClientUser.Service.Tests.MeiTuan;

/// <summary>
/// 需求二：开卡字段校验（真实 HTTP 入口）。
/// Phone 必填（去 RequiredFields 硬拦后入口校验）；同 UniqueId 重试幂等（不重建分发记录、两次返回同一 MemberCard、不落 Creator）。
/// </summary>
[Collection("MeiTuanNotify")]
public class MeiTuanOpenCardValidationTests : MeiTuanNotifyTestBase
{
    [Fact]
    public void OpenCardWithoutPhoneReturnsParamsError()
    {
        var result = Client.CreateMember(new MeiTuanMemberCardCreateRequest
        {
            UniqueId = Guid.NewGuid().ToString("N"),
            MallId = MallId,
            OpUserId = RandomOpUserId(),
            Phone = "",
            Source = "MT"
        });

        Assert.Equal(CodeEnum.ParamsError.GetValue(), result.Code);
    }

    [Fact]
    public async Task DuplicateOpenCardIsIdempotent()
    {
        var phone = RandomPhone();
        var opUserId = RandomOpUserId();
        var msgId = Guid.NewGuid().ToString("N");
        var spec = new MeiTuanMemberCardCreateRequest
        {
            UniqueId = msgId,
            MallId = MallId,
            OpUserId = opUserId,
            Phone = phone,
            Source = "MT",
            Name = TestMarker + "MeiTuanSync"
        };

        var first = Client.CreateMember(spec);
        Assert.Equal(1, first.Code);
        Assert.False(string.IsNullOrEmpty(first.Data.MemberCard));

        // UniqueIndexCache 防重锁 LockTake TTL 2 秒且不主动释放，间隔需大于 2 秒
        await Task.Delay(2500);

        var second = Client.CreateMember(spec);
        Assert.True(
            second.Code == CodeEnum.Success.GetValue()
            || second.Code == CodeEnum.UserIsMember.GetValue()
            || second.Code == CodeEnum.MallCardOpenProcessing.GetValue(),
            $"重试开卡被拒: Code={second.Code}, Message={second.Message}");
        Assert.NotNull(second.Data);
        Assert.Equal(first.Data.MemberCard, second.Data.MemberCard);

        var sns = await UserSnsInfoRepo.GetAsync(opUserId, SNSType.MeiTuanByMT, MallId);
        Assert.NotNull(sns);

        var distribute = await MallCardDistributeRecordRepo.GetNormalAsync(sns.UserID, MallId, SNSType.MeiTuanByMT);
        Assert.NotNull(distribute);
        Assert.Equal(msgId, distribute.MsgID);

        // 美团链路不落开卡操作人（需求一守卫反侧）。
        // 不断言 AddMember 只有一条：首次异步开卡可能尚未产出 MallCard，重试会再落一条 AddMember，
        // 属既有异步开卡链路时序行为，与本需求无关；需求二只要求 API 幂等（两次 MemberCard 一致）。
        var addMembers = await AddMemberRepo.GetList(MallId, sns.UserID, phone, null);
        Assert.NotEmpty(addMembers);
        Assert.All(addMembers, m =>
        {
            Assert.Equal(0, m.CreatorID);
            Assert.True(string.IsNullOrEmpty(m.Creator));
        });
    }
}
