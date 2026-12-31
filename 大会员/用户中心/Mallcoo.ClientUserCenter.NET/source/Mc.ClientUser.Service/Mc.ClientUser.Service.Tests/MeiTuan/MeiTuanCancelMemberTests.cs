using System;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.ClientUser.Service.ContractModel;
using Xunit;

namespace Mc.ClientUser.Service.Tests.MeiTuan;

/// <summary>
/// 需求三：注销解绑（真实 HTTP 入口）。
/// 软删 UserSNSInfo/MallCardSNS/DistributeRecord/His 四类关系、刷 His.UpdateTime 为解绑时间、不动 User；重复注销与未知用户幂等成功。
/// </summary>
[Collection("MeiTuanNotify")]
public class MeiTuanCancelMemberTests : MeiTuanNotifyTestBase
{
    [Fact]
    public async Task CancelSoftDeletesRelationsAndKeepsUser()
    {
        var (open, _, opUserId) = OpenMallCard("MT");
        Assert.Equal(1, open.Code);
        var sns = await UserSnsInfoRepo.GetAsync(opUserId, SNSType.MeiTuanByMT, MallId);
        Assert.NotNull(sns);
        var userId = sns.UserID;
        Assert.NotNull(await MallCardDistributeRecordRepo.GetNormalAsync(userId, MallId, SNSType.MeiTuanByMT));

        var uniqueId = Guid.NewGuid().ToString("N");
        Assert.Equal(1, Client.MemberPointAuth(new MeiTuanMemberPointAuthRequest
        {
            UniqueId = uniqueId,
            MallId = MallId,
            OpUserId = opUserId,
            MemberCard = open.Data.MemberCard,
            Source = "MT",
            OpPoiId = TestMarker + "poi"
        }).Code);
        var hisBefore = await MeiTuanPointAuthHisRepo.GetAsync(MallId, uniqueId);
        Assert.NotNull(hisBefore);
        Assert.Equal(Status.Normal, hisBefore.Status);

        var cancel = Client.CancelMember(new MeiTuanMemberCardCancelRequest
        {
            MallId = MallId,
            OpUserId = opUserId,
            Source = "MT",
            MemberCard = open.Data.MemberCard
        });

        Assert.Equal(1, cancel.Code);
        Assert.Null(await UserSnsInfoRepo.GetAsync(opUserId, SNSType.MeiTuanByMT, MallId));
        Assert.Null(await MallCardDistributeRecordRepo.GetNormalAsync(userId, MallId, SNSType.MeiTuanByMT));

        var hisAfter = await MeiTuanPointAuthHisRepo.GetLatestByUserAsync(MallId, userId, SNSType.MeiTuanByMT);
        Assert.NotNull(hisAfter);
        Assert.Equal(Status.Deleted, hisAfter.Status);
        Assert.True(hisAfter.UpdateTime > hisBefore.UpdateTime);

        var user = await UserRepo.GetAsync(t => t.ID == userId);
        Assert.NotNull(user);
        Assert.Equal(Status.Normal, user.Status);
    }

    [Fact]
    public void RepeatCancelIsIdempotent()
    {
        var (open, _, opUserId) = OpenMallCard("DP");
        Assert.Equal(1, open.Code);

        var cancelSpec = new MeiTuanMemberCardCancelRequest
        {
            MallId = MallId,
            OpUserId = opUserId,
            Source = "DP",
            MemberCard = open.Data.MemberCard
        };

        var first = Client.CancelMember(cancelSpec);
        Assert.Equal(1, first.Code);

        var second = Client.CancelMember(cancelSpec);
        Assert.Equal(1, second.Code);
    }

    [Fact]
    public void CancelUnknownUserReturnsSuccess()
    {
        var result = Client.CancelMember(new MeiTuanMemberCardCancelRequest
        {
            MallId = MallId,
            OpUserId = RandomOpUserId(),
            Source = "MT"
        });

        Assert.Equal(1, result.Code);
    }

    [Fact]
    public void CancelInvalidParamsReturnsParamsError()
    {
        var result = Client.CancelMember(new MeiTuanMemberCardCancelRequest
        {
            MallId = MallId,
            OpUserId = "",
            Source = "MT"
        });

        Assert.Equal(CodeEnum.ParamsError.GetValue(), result.Code);
    }
}
