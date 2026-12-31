using System;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.ClientUser.Service.ContractModel;
using Xunit;

namespace Mc.ClientUser.Service.Tests.MeiTuan;

/// <summary>
/// 需求四（数据面）：无感积分授权记录（真实 HTTP 入口）。
/// 授权落 Normal His；同 UniqueId 拒绝重复；GetLatestByUserAsync 取最新（客服台展示数据源）。
/// </summary>
[Collection("MeiTuanNotify")]
public class MeiTuanPointAuthTests : MeiTuanNotifyTestBase
{
    [Fact]
    public async Task PointAuthPersistsNormalHis()
    {
        var (open, _, opUserId) = OpenMallCard("MT");
        Assert.Equal(1, open.Code);

        var uniqueId = Guid.NewGuid().ToString("N");
        var result = Client.MemberPointAuth(new MeiTuanMemberPointAuthRequest
        {
            UniqueId = uniqueId,
            MallId = MallId,
            OpUserId = opUserId,
            MemberCard = open.Data.MemberCard,
            Source = "MT",
            OpPoiId = TestMarker + "poi",
            PlanShopExternalCode = TestMarker + "shop"
        });

        Assert.Equal(1, result.Code);

        var his = await MeiTuanPointAuthHisRepo.GetAsync(MallId, uniqueId);
        Assert.NotNull(his);
        Assert.Equal(Status.Normal, his.Status);
        Assert.Equal(opUserId, his.OpUserId);
        Assert.Equal(open.Data.MemberCard, his.MemberCard);
        Assert.Equal(SNSType.MeiTuanByMT, his.SNSType);
        Assert.True(his.UserID > 0);
    }

    [Fact]
    public async Task DuplicateUniqueIdIsRejected()
    {
        var (open, _, opUserId) = OpenMallCard("MT");
        Assert.Equal(1, open.Code);

        var uniqueId = Guid.NewGuid().ToString("N");
        var spec = new MeiTuanMemberPointAuthRequest
        {
            UniqueId = uniqueId,
            MallId = MallId,
            OpUserId = opUserId,
            MemberCard = open.Data.MemberCard,
            Source = "MT",
            OpPoiId = TestMarker + "poi"
        };

        var first = Client.MemberPointAuth(spec);
        Assert.Equal(1, first.Code);
        var firstHis = await MeiTuanPointAuthHisRepo.GetAsync(MallId, uniqueId);
        Assert.NotNull(firstHis);

        var second = Client.MemberPointAuth(spec);
        Assert.Equal(CodeEnum.Fail.GetValue(), second.Code);
        Assert.Contains("请勿重复授权", second.Message);

        var secondHis = await MeiTuanPointAuthHisRepo.GetAsync(MallId, uniqueId);
        Assert.Equal(firstHis.ID, secondHis.ID);
    }

    [Fact]
    public async Task LatestHisByUserReturnsNewest()
    {
        var (open, _, opUserId) = OpenMallCard("MT");
        Assert.Equal(1, open.Code);
        var sns = await UserSnsInfoRepo.GetAsync(opUserId, SNSType.MeiTuanByMT, MallId);
        Assert.NotNull(sns);

        var firstUniqueId = Guid.NewGuid().ToString("N");
        Assert.Equal(1, Client.MemberPointAuth(BuildAuthSpec(firstUniqueId, opUserId, open.Data.MemberCard)).Code);

        // 保证 CreateTime 严格递增，GetLatestByUserAsync 按 CreateTime 倒序
        await Task.Delay(200);

        var secondUniqueId = Guid.NewGuid().ToString("N");
        Assert.Equal(1, Client.MemberPointAuth(BuildAuthSpec(secondUniqueId, opUserId, open.Data.MemberCard)).Code);

        var latest = await MeiTuanPointAuthHisRepo.GetLatestByUserAsync(MallId, sns.UserID, SNSType.MeiTuanByMT);
        Assert.NotNull(latest);
        Assert.Equal(secondUniqueId, latest.UniqueId);
        Assert.Equal(Status.Normal, latest.Status);
    }

    [Fact]
    public async Task DualPlatformAuthIsIsolatedBySource()
    {
        var (mtOpen, phone, mtOpUserId) = OpenMallCard("MT");
        Assert.Equal(1, mtOpen.Code);
        var mtSns = await UserSnsInfoRepo.GetAsync(mtOpUserId, SNSType.MeiTuanByMT, MallId);
        Assert.NotNull(mtSns);

        // 同手机号开卡受 UniqueIndexCache(MallID+Mobile) 2s 锁保护，等锁释放再开另一平台
        await Task.Delay(2500);

        var dpOpUserId = RandomOpUserId();
        var dpOpen = Client.CreateMember(new MeiTuanMemberCardCreateRequest
        {
            UniqueId = Guid.NewGuid().ToString("N"),
            MallId = MallId,
            OpUserId = dpOpUserId,
            Phone = phone,
            Source = "DP",
            Name = TestMarker + "MeiTuanSync"
        });
        Assert.True(new[] { 1, 307, 407 }.Contains(dpOpen.Code), $"DP 开卡失败: Code={dpOpen.Code}, Message={dpOpen.Message}");
        var dpSns = await UserSnsInfoRepo.GetAsync(dpOpUserId, SNSType.MeiTuanByDP, MallId);
        Assert.NotNull(dpSns);
        Assert.Equal(mtSns.UserID, dpSns.UserID);

        var mtUniqueId = Guid.NewGuid().ToString("N");
        Assert.Equal(1, Client.MemberPointAuth(new MeiTuanMemberPointAuthRequest
        {
            UniqueId = mtUniqueId,
            MallId = MallId,
            OpUserId = mtOpUserId,
            MemberCard = mtOpen.Data.MemberCard,
            Source = "MT",
            OpPoiId = TestMarker + "poi"
        }).Code);

        var dpUniqueId = Guid.NewGuid().ToString("N");
        Assert.Equal(1, Client.MemberPointAuth(new MeiTuanMemberPointAuthRequest
        {
            UniqueId = dpUniqueId,
            MallId = MallId,
            OpUserId = dpOpUserId,
            MemberCard = dpOpen.Data?.MemberCard ?? mtOpen.Data.MemberCard,
            Source = "DP",
            OpPoiId = TestMarker + "poi"
        }).Code);

        var mtHis = await MeiTuanPointAuthHisRepo.GetLatestByUserAsync(MallId, mtSns.UserID, SNSType.MeiTuanByMT);
        var dpHis = await MeiTuanPointAuthHisRepo.GetLatestByUserAsync(MallId, mtSns.UserID, SNSType.MeiTuanByDP);
        Assert.NotNull(mtHis);
        Assert.NotNull(dpHis);
        Assert.Equal("MT", mtHis.Source);
        Assert.Equal(SNSType.MeiTuanByMT, mtHis.SNSType);
        Assert.Equal(Status.Normal, mtHis.Status);
        Assert.Equal("DP", dpHis.Source);
        Assert.Equal(SNSType.MeiTuanByDP, dpHis.SNSType);
        Assert.Equal(Status.Normal, dpHis.Status);

        var cancel = Client.CancelMember(new MeiTuanMemberCardCancelRequest
        {
            MallId = MallId,
            OpUserId = mtOpUserId,
            Source = "MT",
            MemberCard = mtOpen.Data.MemberCard
        });
        Assert.Equal(1, cancel.Code);

        Assert.Null(await UserSnsInfoRepo.GetAsync(mtOpUserId, SNSType.MeiTuanByMT, MallId));
        Assert.NotNull(await UserSnsInfoRepo.GetAsync(dpOpUserId, SNSType.MeiTuanByDP, MallId));
        Assert.Equal(Status.Deleted, (await MeiTuanPointAuthHisRepo.GetLatestByUserAsync(MallId, mtSns.UserID, SNSType.MeiTuanByMT)).Status);
        Assert.Equal(Status.Normal, (await MeiTuanPointAuthHisRepo.GetLatestByUserAsync(MallId, mtSns.UserID, SNSType.MeiTuanByDP)).Status);
    }

    private MeiTuanMemberPointAuthRequest BuildAuthSpec(string uniqueId, string opUserId, string memberCard)
    {
        return new MeiTuanMemberPointAuthRequest
        {
            UniqueId = uniqueId,
            MallId = MallId,
            OpUserId = opUserId,
            MemberCard = memberCard,
            Source = "MT",
            OpPoiId = TestMarker + "poi"
        };
    }
}
