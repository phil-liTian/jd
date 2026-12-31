using System.Diagnostics;
using System.Net;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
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

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeDetailViewTests
{
    [Theory]
    [InlineData(2, 0, 4, false, false, false, -1)]
    [InlineData(2, 10, 4, false, false, false, 0)]
    [InlineData(2, 11, 4, false, false, false, 0)]
    [InlineData(2, 12, 4, false, false, false, 1)]
    [InlineData(2, 20, 4, false, false, false, 2)]
    [InlineData(2, 20, 2, true, false, false, 3)]
    [InlineData(2, 20, 2, true, true, false, 4)]
    [InlineData(2, 20, 5, true, true, false, 5)]
    [InlineData(2, 21, 4, false, false, false, 2)]
    [InlineData(2, 21, 2, true, false, false, 3)]
    [InlineData(2, 21, 2, true, true, false, 4)]
    [InlineData(2, 22, 3, true, true, false, 4)]
    [InlineData(2, 90, 4, false, false, false, 0)]
    [InlineData(2, 90, 2, true, false, false, 3)]
    [InlineData(2, 90, 2, true, true, false, 4)]
    [InlineData(2, 30, 3, false, false, false, 7)]
    [InlineData(1, 20, 1, false, false, false, 3)]
    [InlineData(1, 20, 2, false, false, true, 4)]
    [InlineData(1, 22, 3, false, false, true, 4)]
    public async Task Workflow_preserves_real_progress_through_preparation_processing_and_terminal_states(
        int modelVersion, int status, int step, bool initialized, bool scanCompleted, bool detailGenerated, int current)
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("AliPayCardUpgradeDetail", new AliPayCardUpgradeTask
        {
            ID = 7, MallID = 10008, TaskModelVersion = modelVersion, Status = status, CurrentStep = step,
            Initialized = initialized, ScanCompleted = scanCompleted, DetailGenerated = detailGenerated
        }));
        var workflow = System.Text.RegularExpressions.Regex.Match(html, "<ol\\b[^>]*id=\"upgradeSteps\"[^>]*>[\\s\\S]*?</ol>").Value;
        var nodes = System.Text.RegularExpressions.Regex.Matches(workflow, "<li\\b[^>]*>[\\s\\S]*?</li>")
            .Select(match => match.Value).ToList();
        var labels = new[] { "检查配置", "开始升级", "初始化", "生成明细", "推送处理", "切换版本", "升级完成" };
        nodes.Count.ShouldBe(labels.Length);
        html.IndexOf("id=\"upgradeSteps\"", StringComparison.Ordinal).ShouldBeGreaterThan(html.IndexOf("devcfg-title", StringComparison.Ordinal));
        html.IndexOf("id=\"upgradeSteps\"", StringComparison.Ordinal).ShouldBeLessThan(html.IndexOf("role=\"tablist\"", StringComparison.Ordinal));
        for (var index = 0; index < nodes.Count; index++)
        {
            nodes[index].ShouldContain(labels[index]);
            nodes[index].ShouldContain(index == current ? "is-current" : index < current ? "is-complete" : "is-pending");
            if (index == current) nodes[index].ShouldContain("aria-current=\"step\"");
            else nodes[index].ShouldNotContain("aria-current");
        }
        if (status == 21 || status == 22 || status == 90)
            nodes[current].ShouldContain(DevConfigController.StatusName(status));
    }

    [Fact]
    public async Task All_details_show_success_failure_and_skipped_rows_with_individual_actions()
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("UpgradeDetailListView", new List<AliPayCardUpgradeDetail>
        {
            new() { ID = 1, UserID = 501, ProcessState = ProcessState.Success },
            new() { ID = 2, UserID = 502, ProcessState = ProcessState.Fail },
            new() { ID = 3, UserID = 503, ProcessState = ProcessState.Success, Outcome = "Skipped" }
        }));
        html.ShouldContain("成功");
        html.ShouldContain("失败");
        html.ShouldContain("跳过");
        foreach (var id in new[] { 1, 2, 3 }) html.ShouldContain($"data-detail-id=\"{id}\"");
    }

    [Fact]
    public async Task Individual_detail_preserves_identifiers_and_escapes_error_content()
    {
        var html = await RenderAsync("UpgradeDetailView", new AliPayCardUpgradeDetail
        {
            ID = 9007199254740993L, UserID = 502, MallID = 10008, RefID = "card-ref",
            OpenID = "alipay-open-id", TargetTemplateID = "template-31", ProcessState = ProcessState.Fail,
            LastError = "<script>alert(1)</script>", LastPushError = "push-error", RetryCount = 3
        });
        html.ShouldContain("9007199254740993");
        html.ShouldContain("card-ref");
        html.ShouldContain("alipay-open-id");
        html.ShouldContain("template-31");
        html.ShouldContain("push-error");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
    }

    [Fact]
    public async Task Long_log_keeps_the_complete_message_and_detail_inside_an_expandable_cell()
    {
        var message = "本批推送中断 " + new string('x', 300);
        var html = await RenderAsync("UpgradeLogListView", new List<AliPayCardUpgradeLog>
        {
            new() { Message = message, Detail = "完整错误\n<script>alert(1)</script>", Level = 3, Operator = "system" }
        });
        WebUtility.HtmlDecode(html).ShouldContain(message);
        html.ShouldContain("<details");
        html.ShouldContain("devcfg-logs");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
    }

    [Fact]
    public async Task No_matches_explains_how_to_change_the_search()
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("UpgradeDetailListView", new List<AliPayCardUpgradeDetail>()));
        html.ShouldContain("修改用户 ID 或重置筛选");
    }

    [Fact]
    public async Task Template_list_shows_both_versions_without_treating_a_prepared_project_template_as_current()
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("AliPayCardTemplateListView", new AliPayCardTemplateListModel
        {
            CurrentVersion = 30,
            TargetTemplateID = "prepared-31",
            CardNames = new() { [71] = "金卡" },
            Templates = new()
            {
                new() { ID = 1, CardVersion = 0, MemberCardConfigID = 71, RefID = "grade-30" },
                new() { ID = 2, CardVersion = 31, MemberCardConfigID = 0, RefID = "prepared-31" }
            }
        }));
        html.ShouldContain("项目当前使用 3.0");
        html.ShouldContain("金卡");
        html.ShouldContain("grade-30");
        html.ShouldContain("项目合并模板");
        html.ShouldContain("本轮目标");
        var rows = System.Text.RegularExpressions.Regex.Matches(html, "<tr\\b[^>]*>[\\s\\S]*?</tr>").Select(m => m.Value).ToList();
        rows.Single(r => r.Contains("grade-30")).ShouldContain("当前版本");
        rows.Single(r => r.Contains("prepared-31")).ShouldNotContain("当前版本");
    }

    [Fact]
    public async Task Template_list_keeps_deleted_and_unknown_records_and_escapes_identifiers()
    {
        var html = await RenderAsync("AliPayCardTemplateListView", new AliPayCardTemplateListModel
        {
            CurrentVersion = 31,
            Templates = new()
            {
                new() { ID = 9007199254740993L, CardVersion = 31, IsDeleted = true, RefID = "<script>bad</script>" },
                new() { ID = 3, CardVersion = 32, MemberCardConfigID = 72, RefID = null }
            }
        });
        html.ShouldContain("9007199254740993");
        WebUtility.HtmlDecode(html).ShouldContain("已删除");
        WebUtility.HtmlDecode(html).ShouldContain("未知（32）");
        WebUtility.HtmlDecode(html).ShouldContain("未保存模板 ID");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
    }

    [Fact]
    public async Task Filtered_empty_template_list_explains_how_to_find_other_versions()
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("AliPayCardTemplateListView", new AliPayCardTemplateListModel
            { Filtered = true }));
        html.ShouldContain("选择全部版本");
    }

    [Fact]
    public async Task Template_tab_is_visible_on_the_initial_page_when_restored_from_the_url()
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("AliPayCardUpgradeDetail", new AliPayCardUpgradeTask
            { ID = 7, MallID = 10008, TaskModelVersion = 2 }, new Dictionary<string, object> { ["ActivePanel"] = "templates" }));
        html.ShouldContain("id=\"tab-templates\"");
        html.ShouldContain("aria-controls=\"templates\"");
        System.Text.RegularExpressions.Regex.Match(html, "<button[^>]+id=\"tab-templates\"[^>]*>").Value
            .ShouldContain("aria-selected=\"true\"");
        System.Text.RegularExpressions.Regex.Match(html, "<div[^>]+id=\"templates\"[^>]*>").Value.ShouldNotContain("hidden");
        html.ShouldContain("id=\"ddlTemplateVersion\"");
    }

    [Fact]
    public async Task Authorization_tab_is_visible_when_restored_from_the_url()
    {
        var html = WebUtility.HtmlDecode(await RenderAsync("AliPayCardUpgradeDetail", new AliPayCardUpgradeTask
            { ID = 7, MallID = 10008, TaskModelVersion = 2 }, new Dictionary<string, object> { ["ActivePanel"] = "auth" }));
        html.ShouldContain("授权信息");
        System.Text.RegularExpressions.Regex.Match(html, "<button[^>]+id=\"tab-auth\"[^>]*>").Value
            .ShouldContain("aria-selected=\"true\"");
        System.Text.RegularExpressions.Regex.Match(html, "<div[^>]+id=\"auth\"[^>]*>").Value.ShouldNotContain("hidden");
        html.ShouldContain("id=\"btnAuthRefresh\"");
    }

    [Fact]
    public async Task Authorization_list_displays_each_app_pair_and_escapes_OP_content()
    {
        var html = await RenderAsync("AliPayAppAuthListView", new AliPayAppAuthListModel
        {
            MallID = 10008, QueriedAt = new DateTime(2026, 10, 28, 10, 0, 0),
            Authorizations = new()
            {
                new() { BusinessType = "会员卡", AuthAppID = "2026000000000001", ISVAppID = "2026000000000091", StatusName = "正常", Actived = true },
                new() { BusinessType = "集团会员卡", AuthAppID = "<script>bad</script>", ISVAppID = "2026000000000092", StatusName = "已冻结", Actived = false }
            }
        });
        var decoded = WebUtility.HtmlDecode(html);
        decoded.ShouldContain("授权 AppID");
        decoded.ShouldContain("ISV AppID");
        decoded.ShouldContain("已激活");
        decoded.ShouldContain("未激活");
        decoded.ShouldContain("2026-10-28 10:00:00");
        var rows = System.Text.RegularExpressions.Regex.Matches(html, "<tr\\b[^>]*>[\\s\\S]*?</tr>").Select(m => m.Value).ToList();
        rows.Single(r => r.Contains("2026000000000001")).ShouldContain("2026000000000091");
        rows.Single(r => r.Contains("2026000000000092")).ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
    }

    [Fact]
    public async Task Authorization_empty_list_and_missing_identifiers_have_explicit_messages()
    {
        var empty = WebUtility.HtmlDecode(await RenderAsync("AliPayAppAuthListView", new AliPayAppAuthListModel()));
        empty.ShouldContain("OP 未查询到本商场的会员卡授权信息");
        var missing = WebUtility.HtmlDecode(await RenderAsync("AliPayAppAuthListView", new AliPayAppAuthListModel
        {
            Authorizations = new() { new() { BusinessType = "会员卡", StatusName = "正常" } }
        }));
        missing.ShouldContain("未提供");
    }

    internal static async Task<string> RenderAsync<T>(string viewName, T model, IDictionary<string, object> values = null)
    {
        var services = new ServiceCollection();
        var environment = new ViewEnvironment();
        services.AddSingleton<IWebHostEnvironment>(environment);
        services.AddSingleton<IHostEnvironment>(environment);
        services.AddLogging();
        services.AddSingleton<DiagnosticListener>(new DiagnosticListener("Microsoft.AspNetCore"));
        services.AddSingleton<DiagnosticSource>(s => s.GetRequiredService<DiagnosticListener>());
        services.AddControllersWithViews().AddApplicationPart(typeof(DevConfigController).Assembly);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var http = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        var action = new ActionContext(http, new RouteData(), new ActionDescriptor());
        var view = scope.ServiceProvider.GetRequiredService<IRazorViewEngine>()
            .GetView(null, viewName.StartsWith("/") ? viewName : $"/Views/DevConfig/{viewName}.cshtml", false);
        view.Success.ShouldBeTrue(string.Join(", ", view.SearchedLocations ?? Array.Empty<string>()));
        var data = new ViewDataDictionary<T>(new EmptyModelMetadataProvider(), new ModelStateDictionary()) { Model = model };
        data["Modern"] = true;
        data["Filtered"] = true;
        if (values != null)
        {
            foreach (var pair in values) data[pair.Key] = pair.Value;
        }
        using var writer = new StringWriter();
        await view.View.RenderAsync(new ViewContext(action, view.View, data,
            new TempDataDictionary(http, new EmptyTempDataProvider()), writer, new HtmlHelperOptions()));
        return writer.ToString();
    }

    private sealed class ViewEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = typeof(DevConfigController).Assembly.GetName().Name;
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
