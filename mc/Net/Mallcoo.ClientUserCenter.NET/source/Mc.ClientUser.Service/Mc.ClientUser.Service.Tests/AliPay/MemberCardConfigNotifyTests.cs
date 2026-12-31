using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class MemberCardConfigNotifyTests
{
    [Theory]
    [InlineData(0, "broadcast")]
    [InlineData(1, "form")]
    [InlineData(2, "template")]
    public async Task Notification_type_routes_once_to_correct_channel(int type, string expected)
    {
        var calls = new List<string>();
        var request = new MemberCardConfigNotifyRequest
        {
            MallID = 10001, Act = 2, AliPayConfigType = type,
            MemberCardConfigID = type == 0 ? 7 : 0,
            AliPayProjectTemplate = type == 2 ? new() { MallID = 10001 } : null
        };
        var result = await MemberCardConfigSerivce.MemberCardConfigNotify(request,
            r => { Assert.Same(request, r); calls.Add("broadcast"); return Task.CompletedTask; },
            mallId => { Assert.Equal(10001, mallId); calls.Add("form"); return Task.FromResult(new ResponseModel()); },
            r => { Assert.Same(request.AliPayProjectTemplate, r); calls.Add("template"); return Task.FromResult(new SaveAliPayProjectTemplateResponse()); });
        Assert.Equal(1, result.Code);
        Assert.Equal(new[] { expected }, calls);
    }

    [Theory]
    [InlineData(3, 0, 10001)]
    [InlineData(1, 7, 10001)]
    [InlineData(2, 7, 10001)]
    [InlineData(2, 0, 10002)]
    [InlineData(2, 0, 0)]
    public async Task Invalid_project_requests_do_not_dispatch(int type, long gradeId, long templateMallId)
    {
        var calls = 0;
        var response = await MemberCardConfigSerivce.MemberCardConfigNotify(new()
        {
            MallID = 10001, MemberCardConfigID = gradeId, AliPayConfigType = type,
            AliPayProjectTemplate = templateMallId == 0 ? null : new() { MallID = templateMallId }
        }, _ => { calls++; return Task.CompletedTask; },
            _ => { calls++; return Task.FromResult(new ResponseModel()); },
            _ => { calls++; return Task.FromResult(new SaveAliPayProjectTemplateResponse()); });
        Assert.NotEqual(1, response.Code);
        Assert.Equal(0, calls);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Dedicated_push_errors_are_returned_to_caller(int type)
    {
        var response = await MemberCardConfigSerivce.MemberCardConfigNotify(new()
        {
            MallID = 10001, AliPayConfigType = type, AliPayProjectTemplate = new() { MallID = 10001 }
        }, _ => throw new Exception("must not broadcast"),
            _ => Task.FromResult(new ResponseModel { Code = -1, Message = "OP rejected" }),
            _ => Task.FromResult(new SaveAliPayProjectTemplateResponse { Code = -1, Message = "OP rejected" }));
        Assert.Equal(-1, response.Code);
        Assert.Equal("OP rejected", response.Message);
    }

    [Fact]
    public async Task Dedicated_push_exception_is_failure()
    {
        var response = await MemberCardConfigSerivce.MemberCardConfigNotify(new() { MallID = 10001, AliPayConfigType = 1 },
            _ => throw new Exception("must not broadcast"), _ => throw new InvalidOperationException("OP unavailable"),
            _ => throw new Exception("must not save"));
        Assert.NotEqual(1, response.Code);
        Assert.Contains("OP unavailable", response.Message);
    }
}
