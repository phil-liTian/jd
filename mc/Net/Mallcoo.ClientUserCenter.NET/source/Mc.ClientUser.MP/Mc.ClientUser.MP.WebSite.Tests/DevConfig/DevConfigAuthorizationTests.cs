using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Entity.DevConfig;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;
using MongoDB.Bson.Serialization;
using Mc.ClientUser.Repository;
using MongoDB.Bson;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.DevConfig;

public class DevConfigAuthorizationTests
{
    [Fact]
    public void Development_authorization_runs_after_MP_login_and_identity_setup()
    {
        new CheckDevConfigAttribute().Order.ShouldBe(12);
    }

    [Fact]
    public void Account_management_has_a_separate_administrator_controller()
    {
        typeof(DevConfigController).Assembly.GetType("Mc.ClientUser.MP.WebSite.Controllers.DevConfigPermissionController")
            .ShouldNotBeNull();
    }

    [Theory]
    [InlineData(true, false, false, true)]
    [InlineData(true, true, false, false)]
    [InlineData(false, false, false, false)]
    [InlineData(true, false, true, false)]
    public async Task Filter_executes_next_only_when_the_tool_or_admin_requirement_is_satisfied(
        bool granted, bool adminOnly, bool missingMpPermission, bool expected)
    {
        var identity = new IdentityStub { Permission = !missingMpPermission };
        var store = new GrantStore(granted);
        var business = new DevConfigPermissionBusiness(store, () => "admin");
        var result = await ExecuteFilterAsync(new() { AdminOnly = adminOnly, Tool = DevConfigPermissionBusiness.AliPayCardUpgrade }, business, identity,
            typeof(DevConfigPermissionController), nameof(DevConfigPermissionController.List));
        result.Executed.ShouldBe(expected);
        if (!expected)
        {
            var denied = result.Context.Result.ShouldBeOfType<JsonResult>();
            denied.StatusCode.ShouldBe(403);
        }
    }

    [Fact]
    public async Task Configured_admin_can_access_management_but_still_requires_MP_permission()
    {
        var identity = new IdentityStub { User = new() { ID = 1, Account = "admin" } };
        var business = new DevConfigPermissionBusiness(new GrantStore(false), () => "admin");
        (await ExecuteFilterAsync(new() { AdminOnly = true }, business, identity,
            typeof(DevConfigPermissionController), "List")).Executed.ShouldBeTrue();
        identity.Permission = false;
        (await ExecuteFilterAsync(new() { AdminOnly = true }, business, identity,
            typeof(DevConfigPermissionController), "List")).Executed.ShouldBeFalse();
    }

    [Fact]
    public async Task All_development_tool_actions_inherit_the_tool_guard_and_home_has_current_access()
    {
        var filter = typeof(DevConfigController).GetCustomAttribute<CheckDevConfigAttribute>();
        filter.Tool.ShouldBe(DevConfigPermissionBusiness.AliPayCardUpgrade);
        var result = await ExecuteFilterAsync(filter, new(new GrantStore(true), () => "admin"), new IdentityStub(),
            typeof(DevConfigController), nameof(DevConfigController.Index));
        result.Executed.ShouldBeTrue();
        result.Context.HttpContext.Items[nameof(DevConfigAccess)].ShouldBeOfType<DevConfigAccess>().IsAdministrator.ShouldBeFalse();
        typeof(DevConfigPermissionController).GetCustomAttribute<CheckDevConfigAttribute>().AdminOnly.ShouldBeTrue();
        foreach (var method in new[] { "Add", "Update" })
        {
            var action = typeof(DevConfigPermissionController).GetMethod(method);
            action.GetCustomAttribute<HttpPostAttribute>().ShouldNotBeNull();
            action.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>().ShouldNotBeNull();
        }
    }

    [Fact]
    public async Task Direct_management_write_rejects_nonadmin_before_identity_lookup_or_database_writes()
    {
        var identity = new IdentityStub();
        var store = new GrantStore(false);
        var controller = new DevConfigPermissionController(new(store, () => "admin"), identity, NullLogger<DevConfigPermissionController>.Instance);
        (await controller.Add("target", DevConfigPermissionBusiness.AliPayCardUpgrade)).ShouldBeOfType<JsonResult>().StatusCode.ShouldBe(403);
        (await controller.Update(2, 1, DevConfigPermissionBusiness.AliPayCardUpgrade, false)).ShouldBeOfType<JsonResult>().StatusCode.ShouldBe(403);
        identity.Lookups.ShouldBe(0);
    }

    [Fact]
    public async Task Renamed_configured_administrator_is_protected_by_current_MP_identity()
    {
        var identity = new IdentityStub
        {
            User = new() { ID = 1, Account = "admin" }, Target = new() { ID = 2, Account = "root" }
        };
        var controller = new DevConfigPermissionController(new(new GrantStore(true), () => "admin,root"), identity,
            NullLogger<DevConfigPermissionController>.Instance);
        var result = (await controller.Update(2, 1, DevConfigPermissionBusiness.AliPayCardUpgrade, false)).ShouldBeOfType<JsonResult>();
        result.Value.ToString().ShouldContain("配置管理员");
    }

    [Fact]
    public void Mongo_permission_update_uses_ID_revision_and_atomic_history_in_one_write()
    {
        var serializer = BsonSerializer.SerializerRegistry.GetSerializer<DevConfigAccount>();
        var filter = DevConfigAccountRepo.CreateRevisionFilter(9007199254740993L, 6).Render(serializer, BsonSerializer.SerializerRegistry);
        filter["_id"].AsInt64.ShouldBe(9007199254740993L);
        filter["Revision"].AsInt64.ShouldBe(6);
        var change = new DevConfigPermissionChange { Action = "停用授权", OperatorID = 1, Operator = "admin", Time = DateTime.Now };
        var update = DevConfigAccountRepo.CreatePermissionUpdate(new() { DevConfigPermissionBusiness.AliPayCardUpgrade }, false, change)
            .Render(serializer, BsonSerializer.SerializerRegistry);
        update["$set"]["Enabled"].AsBoolean.ShouldBeFalse();
        update["$inc"]["Revision"].AsInt64.ShouldBe(1);
        update["$push"]["Changes"]["Operator"].AsString.ShouldBe("admin");
        update["$push"]["Changes"]["Action"].AsString.ShouldBe("停用授权");
    }

    private static async Task<(bool Executed, ActionExecutingContext Context)> ExecuteFilterAsync(CheckDevConfigAttribute filter,
        DevConfigPermissionBusiness business, IdentityStub identity, Type controllerType, string method)
    {
        var services = new ServiceCollection();
        services.AddSingleton(business);
        services.AddSingleton<IDevConfigIdentityProvider>(identity);
        using var provider = services.BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = provider };
        http.Request.Headers["X-Requested-With"] = "XMLHttpRequest";
        var descriptor = new ControllerActionDescriptor
        {
            ControllerTypeInfo = controllerType.GetTypeInfo(), MethodInfo = controllerType.GetMethod(method),
            ControllerName = controllerType.Name, ActionName = method
        };
        var action = new ActionContext(http, new RouteData(), descriptor, new ModelStateDictionary());
        var context = new ActionExecutingContext(action, new List<IFilterMetadata>(), new Dictionary<string, object>(), new object());
        var executed = false;
        await filter.OnActionExecutionAsync(context, () =>
        {
            executed = true;
            return Task.FromResult(new ActionExecutedContext(action, new List<IFilterMetadata>(), context.Controller));
        });
        return (executed, context);
    }

    private sealed class IdentityStub : IDevConfigIdentityProvider
    {
        public DevConfigUser User { get; set; } = new() { ID = 2, Account = "member" };
        public DevConfigUser Target { get; set; }
        public bool Permission { get; set; } = true;
        public int Lookups { get; private set; }
        public DevConfigUser GetCurrentUser() => User;
        public bool HasMpPermission() => Permission;
        public DevConfigUser FindByAccount(string account) { Lookups++; return Target; }
        public DevConfigUser FindByID(long userId) { Lookups++; return Target; }
    }

    private sealed class GrantStore : IDevConfigAccountStore
    {
        private readonly bool granted;
        public GrantStore(bool granted) { this.granted = granted; }
        public Task<DevConfigAccount> GetAsync(long userId) => Task.FromResult(new DevConfigAccount
        {
            ID = userId, Account = "member", Revision = 1, Enabled = granted,
            Tools = new() { DevConfigPermissionBusiness.AliPayCardUpgrade }
        });
        public Task<List<DevConfigAccount>> QueryAsync(string keyword, bool? enabled, IReadOnlyCollection<string> administrators, int pageIndex, int pageSize) => throw new NotImplementedException();
        public Task<bool> TryInsertAsync(DevConfigAccount account) => throw new NotImplementedException();
        public Task<bool> TryUpdateAsync(long userId, long revision, List<string> tools, bool enabled, DevConfigPermissionChange change) => throw new NotImplementedException();
    }
}
