using System.Reflection;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayProjectTemplateEditControllerTests
{
    [Fact]
    public void DedicatedLocalSaveRequiresPostPermissionWithoutAntiforgery()
    {
        var method = typeof(AliPayController).GetMethod("DoEditAlipayProjectTemplateID");
        method.ShouldNotBeNull();
        method.GetCustomAttribute<HttpPostAttribute>().ShouldNotBeNull();
        method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>().ShouldBeNull();
        method.GetCustomAttribute<CheckPermissionAttribute>().ShouldNotBeNull();
        typeof(BaseController).GetCustomAttribute<CheckLoginAttribute>().ShouldNotBeNull();
    }
}
