using System.Reflection;
using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Mc.ClientUser.MP.WebSite.Tests.DevConfig;

public class MemberReimplementationTests
{
    [Fact]
    public void Every_endpoint_inherits_separate_tool_authorization_and_writes_require_post_and_antiforgery()
    {
        var controller = typeof(MemberReimplementationController);
        Assert.Equal(DevConfigPermissionBusiness.MemberReimplementation, controller.GetCustomAttribute<CheckDevConfigAttribute>().Tool);
        Assert.NotNull(controller.GetCustomAttribute<CheckLoginAttribute>());
        foreach (var name in new[] { "Start", "Resume", "Cancel" })
        {
            var method = controller.GetMethod(name);
            Assert.NotNull(method.GetCustomAttribute<HttpPostAttribute>());
            Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        }
        Assert.False(new DevConfigAccess { Tools = new() { DevConfigPermissionBusiness.AliPayCardUpgrade } }
            .HasTool(DevConfigPermissionBusiness.MemberReimplementation));
        Assert.True(new DevConfigAccess { Tools = new() { DevConfigPermissionBusiness.MemberReimplementation } }
            .HasTool(DevConfigPermissionBusiness.MemberReimplementation));
    }
}
