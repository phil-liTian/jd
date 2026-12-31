using System.Diagnostics;
using System.Net;
using Mc.ClientUser.Entity.DevConfig;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.DevConfig;

public class DevConfigPermissionViewTests
{
    [Fact]
    public async Task Reimplementation_page_renders_three_independent_actions_and_confirmation_token()
    {
        var html = await RenderAsync<object>("MemberReimplementation/List", null);
        html.ShouldContain("data-operation=\"1\"");
        html.ShouldContain("data-operation=\"2\"");
        html.ShouldContain("data-operation=\"3\"");
        html.ShouldContain("__RequestVerificationToken");
        WebUtility.HtmlDecode(html).ShouldContain("当前已放开执行时间");
        WebUtility.HtmlDecode(html).ShouldContain("完整输入上方项目名称");
        WebUtility.HtmlDecode(html).ShouldContain("全角或半角");
        WebUtility.HtmlDecode(html).ShouldContain("预览30分钟内有效");
        WebUtility.HtmlDecode(html).ShouldContain("同一项目同一时间只能有一个未结束任务");
        html.ShouldContain("reimplementationExpiry");
    }

    [Fact]
    public async Task Reimplementation_rows_escape_project_operator_reason_and_keep_failure_visible()
    {
        var html = await RenderAsync("MemberReimplementation/ListView", new List<Mc.ClientUser.Entity.MemberReimplementationTask>
        {
            new() { ID = "task", MallID = 10435, MallName = "<script>project</script>", Operator = "<script>operator</script>",
                State = Mc.ClientUser.Entity.MemberReimplementationState.CompletedWithErrors, LogoutFailed = 2,
                FailedUserSamples = new() { 9007199254740993 }, Actions = new() { new() { Reason = "<script>reason</script>" } } }
        });
        html.ShouldNotContain("<script>");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldContain("9007199254740993");
        WebUtility.HtmlDecode(html).ShouldContain("退出登录有失败");
    }

    [Fact]
    public async Task Management_list_has_protected_administrators_editor_and_antiforgery_token()
    {
        var html = await RenderAsync("DevConfigPermission/List", new DevConfigPermissionListModel { Administrators = new() { "admin<script>" } });
        var decoded = WebUtility.HtmlDecode(html);
        decoded.ShouldContain("配置管理员");
        decoded.ShouldContain("受保护");
        decoded.ShouldContain("添加已有账号");
        decoded.ShouldContain("每页 20 条");
        html.ShouldContain("__RequestVerificationToken");
        html.ShouldContain("permissionEditor");
        html.ShouldContain("admin&lt;script&gt;");
    }

    [Fact]
    public async Task Ordinary_rows_keep_exact_ID_revision_and_escape_account_attributes()
    {
        var html = await RenderAsync("DevConfigPermission/ListView", new DevConfigAccountPage
        {
            PageIndex = 2, HasNextPage = true, Items = new()
            {
                new() { ID = 9007199254740993L, Revision = 9007199254740995L, Account = "\"<script>alert(1)</script>",
                    Tools = new() { DevConfigPermissionBusiness.AliPayCardUpgrade }, CreatedBy = "admin", Enabled = false }
            }
        });
        html.ShouldContain("data-user-id=\"9007199254740993\"");
        html.ShouldContain("data-revision=\"9007199254740995\"");
        html.ShouldContain("data-has-next-page=\"true\"");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
        WebUtility.HtmlDecode(html).ShouldContain("已停用");
        WebUtility.HtmlDecode(html).ShouldContain("授权记录");
    }

    [Fact]
    public async Task History_shows_operator_before_after_state_and_escapes_text()
    {
        var html = await RenderAsync("DevConfigPermission/HistoryView", new DevConfigAccount
        {
            Changes = new() { new()
            {
                Action = "停用授权", Operator = "<script>admin</script>", BeforeEnabled = true, AfterEnabled = false,
                BeforeTools = new() { DevConfigPermissionBusiness.AliPayCardUpgrade }, AfterTools = new() { DevConfigPermissionBusiness.AliPayCardUpgrade }
            } }
        });
        var decoded = WebUtility.HtmlDecode(html);
        decoded.ShouldContain("变更前");
        decoded.ShouldContain("变更后");
        decoded.ShouldContain("已启用");
        decoded.ShouldContain("已停用");
        html.ShouldNotContain("<script>");
        html.ShouldContain("&lt;script&gt;");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Home_management_entry_is_visible_only_to_configured_administrators(bool admin)
    {
        var html = await RenderAsync<object>("DevConfig/Index", null, new DevConfigAccess
        {
            IsAdministrator = admin, Tools = new() { DevConfigPermissionBusiness.AliPayCardUpgrade }
        });
        html.Contains("/DevConfigPermission/List").ShouldBe(admin);
        html.ShouldContain("/DevConfig/AliPayCardUpgradeList");
    }

    private static async Task<string> RenderAsync<T>(string viewName, T model, DevConfigAccess access = null)
    {
        var services = new ServiceCollection();
        var environment = new ViewEnvironment();
        services.AddSingleton<IWebHostEnvironment>(environment);
        services.AddSingleton<IHostEnvironment>(environment);
        services.AddLogging();
        services.AddSingleton<DiagnosticListener>(new DiagnosticListener("Microsoft.AspNetCore"));
        services.AddSingleton<DiagnosticSource>(s => s.GetRequiredService<DiagnosticListener>());
        services.AddControllersWithViews().AddApplicationPart(typeof(DevConfigPermissionController).Assembly);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var http = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        var action = new ActionContext(http, new RouteData(), new ActionDescriptor());
        var view = scope.ServiceProvider.GetRequiredService<IRazorViewEngine>().GetView(null, $"/Views/{viewName}.cshtml", false);
        view.Success.ShouldBeTrue(string.Join(", ", view.SearchedLocations ?? Array.Empty<string>()));
        var data = new ViewDataDictionary<T>(new EmptyModelMetadataProvider(), new ModelStateDictionary()) { Model = model };
        data["DevConfigAccess"] = access;
        data["PageIndex"] = 1;
        data["HasNext"] = false;
        using var writer = new StringWriter();
        await view.View.RenderAsync(new ViewContext(action, view.View, data,
            new TempDataDictionary(http, new EmptyTempDataProvider()), writer, new HtmlHelperOptions()));
        return writer.ToString();
    }

    private sealed class ViewEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = typeof(DevConfigPermissionController).Assembly.GetName().Name;
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public string WebRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }

    private sealed class EmptyTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
