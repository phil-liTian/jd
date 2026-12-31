using Mc.ClientUser.API.HostCore;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Xunit;

namespace Mallcoo.ClientUser.WebApi.Tests;

public class AlipayLoginTests
{
    [Fact]
    public void Unregistered_user_keeps_light_user_login_compatibility()
    {
        var response = new LoginAliPayMiniResponse
        {
            Code = CodeEnum.UserIsNullForLogin.GetValue(), Message = "用户不存在"
        };
        Assert.Null(AlipayService.GetLoginFailure(response));
    }

    [Theory]
    [InlineData(-1, "支付宝集团卡正在处理，请重试")]
    [InlineData(-1, "支付宝集团现有卡身份不匹配")]
    [InlineData(-1, "Redis timeout")]
    [InlineData((int)CodeEnum.UserIsFreezeForLogin, "用户被冻结")]
    [InlineData((int)CodeEnum.UserIsDeleteForLogin, "用户已删除")]
    [InlineData(0, "登录失败")]
    public void Actual_login_failure_is_not_reported_as_success_with_zero_uid(int code, string message)
    {
        var response = new LoginAliPayMiniResponse { Code = code, Message = message };
        var result = AlipayService.GetLoginFailure(response);
        Assert.NotNull(result);
        Assert.Equal(code, result.Code);
        Assert.Equal(message, result.Message);
        Assert.NotEqual(1, result.Code);
    }

    [Fact]
    public void Missing_service_response_is_an_error()
    {
        var result = AlipayService.GetLoginFailure(null);
        Assert.NotNull(result);
        Assert.NotEqual(1, result.Code);
    }

    [Theory]
    [InlineData("data")]
    [InlineData("uid")]
    [InlineData("mall")]
    [InlineData("token")]
    public void Incomplete_success_response_cannot_become_authenticated_login(string missing)
    {
        var response = Success();
        switch (missing)
        {
            case "data": response.Data = null; break;
            case "uid": response.Data.UserID = 0; break;
            case "mall": response.Data.MallID = 0; break;
            case "token": response.Data.Token = " "; break;
        }
        var result = AlipayService.GetLoginFailure(response);
        Assert.NotNull(result);
        Assert.NotEqual(1, result.Code);
    }

    [Fact]
    public void Valid_identity_and_token_pass_login_response_validation()
        => Assert.Null(AlipayService.GetLoginFailure(Success()));

    private static LoginAliPayMiniResponse Success() => new()
    {
        Code = 1,
        Data = new AliPayMiniUserLoginCModel { UserID = 7, MallID = 11356, Token = "test-token" }
    };
}
