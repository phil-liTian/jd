using Mc.ClientUser.MP.WebSite.Util;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;
using Newtonsoft.Json;
using Shouldly;
using OpCode = Mc.OPService.Code.CodeEnum;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayAppAuthQueryTests
{
    [Fact]
    public async Task Query_uses_the_task_mall_and_both_member_card_business_types()
    {
        var result = await AliPayAppAuthQuery.LoadAsync(10008, request =>
        {
            request.MallID.ShouldBe(10008);
            request.AppTypes.ShouldBe(new[] { AliAppBizType.MemberCard, AliAppBizType.MallGroupMemberCard });
            request.Status.ShouldBeNull();
            return Task.FromResult(Success(new List<AppAuthDTO>()));
        });
        result.Error.ShouldBeNull();
        result.Model.MallID.ShouldBe(10008);
        result.Model.Authorizations.ShouldBeEmpty();
    }

    [Fact]
    public async Task Projection_keeps_paired_identifiers_and_inactive_group_authorization_without_credentials()
    {
        var result = await AliPayAppAuthQuery.LoadAsync(10008, _ => Task.FromResult(Success(new List<AppAuthDTO>
        {
            new()
            {
                ID = 1, MallID = 10008, AuthAppId = "2026000000000001", ISVAppID = "2026000000000091",
                AppType = AliAppBizType.MemberCard, Status = Status.Normal, Actived = true,
                AppAuthToken = "secret-auth-token", AppRefreshToken = "secret-refresh-token"
            },
            new()
            {
                ID = 2, MallID = 999, AuthAppId = "2026000000000002", ISVAppID = "2026000000000092",
                AppTypes = new() { AliAppBizType.MallGroupMemberCard }, Status = Status.Freezed, Actived = false
            },
            new() { ID = 3, AppTypes = new() { (AliAppBizType)3 }, AuthAppId = "unrelated-app" },
            null
        })));
        result.Error.ShouldBeNull();
        result.Model.Authorizations.Count.ShouldBe(2);
        var member = result.Model.Authorizations.Single(a => a.ID == 1);
        member.AuthAppID.ShouldBe("2026000000000001");
        member.ISVAppID.ShouldBe("2026000000000091");
        member.BusinessType.ShouldBe("会员卡");
        member.StatusName.ShouldBe("正常");
        member.Actived.ShouldBeTrue();
        var group = result.Model.Authorizations.Single(a => a.ID == 2);
        group.AuthAppID.ShouldBe("2026000000000002");
        group.ISVAppID.ShouldBe("2026000000000092");
        group.BusinessType.ShouldBe("集团会员卡");
        group.StatusName.ShouldBe("已冻结");
        group.Actived.ShouldBeFalse();
        JsonConvert.SerializeObject(result.Model).ShouldNotContain("secret-");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Failed_or_missing_OP_data_is_an_error_instead_of_an_empty_authorization_list(int failure)
    {
        var response = failure == 0 ? null : new ResponseModel<List<AppAuthDTO>>
        {
            Code = failure == 1 ? (OpCode)(-1) : OpCode.Success,
            Data = failure == 1 ? new List<AppAuthDTO>() : null
        };
        var result = await AliPayAppAuthQuery.LoadAsync(10008, _ => Task.FromResult(response));
        result.Model.ShouldBeNull();
        result.Error.ShouldContain("OP 授权信息查询失败");
    }

    [Fact]
    public async Task Invalid_mall_does_not_call_OP()
    {
        var called = false;
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => AliPayAppAuthQuery.LoadAsync(0, _ =>
        {
            called = true;
            return Task.FromResult(Success(new List<AppAuthDTO>()));
        }));
        called.ShouldBeFalse();
    }

    private static ResponseModel<List<AppAuthDTO>> Success(List<AppAuthDTO> apps) => new()
        { Code = OpCode.Success, Data = apps };
}
