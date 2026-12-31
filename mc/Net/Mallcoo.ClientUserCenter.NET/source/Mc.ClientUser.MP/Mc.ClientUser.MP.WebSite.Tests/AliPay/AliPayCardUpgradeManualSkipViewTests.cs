using System.Net;
using System.Reflection;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Repository.AliPay;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeManualSkipViewTests
{
    [Theory]
    [InlineData(2, 20, 4, 30, true, true)]
    [InlineData(2, 21, 4, 30, true, true)]
    [InlineData(2, 22, 4, 30, true, true)]
    [InlineData(1, 20, 4, 30, true, false)]
    [InlineData(2, 20, 5, 30, true, false)]
    [InlineData(2, 20, 4, 31, true, false)]
    [InlineData(2, 90, 4, 30, true, false)]
    [InlineData(2, 30, 4, 30, true, false)]
    [InlineData(2, 40, 4, 30, true, false)]
    [InlineData(2, 41, 4, 30, true, false)]
    [InlineData(2, 42, 4, 30, true, false)]
    [InlineData(2, 21, 4, 30, false, false)]
    public async Task Failed_row_shows_skip_only_for_a_current_allowed_task(
        int modelVersion, int status, int step, int version, bool current, bool expected)
    {
        var task = new AliPayCardUpgradeTask
        {
            ID = 7, MallID = 10008, TaskModelVersion = modelVersion, Status = status, CurrentStep = step, IsActive = true
        };
        var config = new AliPayCRMConfig
        {
            MallID = 10008, CardVersion = version, UpgradeTaskID = current ? 7 : 8, UpgradeStatus = status
        };
        var canSkip = AliPayCardUpgradeManualSkipRules.CanControl(task, config);
        canSkip.ShouldBe(expected);
        var html = await RenderFailedAsync(FailedDetail(), canSkip);
        html.Contains("data-skip-detail-id=\"9007199254740993\"").ShouldBe(expected);
        html.ShouldContain("data-detail-id=\"9007199254740993\"");
        foreach (var button in System.Text.RegularExpressions.Regex.Matches(html, "<button[^>]*>"))
        {
            var tag = button.ToString();
            if (tag.Contains("data-skip-detail-id")) tag.ShouldNotContain("data-detail-id=");
        }
    }

    [Fact]
    public async Task Server_display_gate_hides_skip_when_access_is_unavailable()
    {
        var html = await RenderFailedAsync(FailedDetail(), false);
        html.ShouldNotContain("data-skip-detail-id");
        html.ShouldContain("data-detail-id");
        var page = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeDetail",
            new AliPayCardUpgradeTask { ID = 7, MallID = 10008, TaskModelVersion = 2, Status = 21 },
            new Dictionary<string, object> { ["CanSkip"] = false });
        page.ShouldNotContain("id=\"manualSkipModal\"");
    }

    [Theory]
    [InlineData("success")]
    [InlineData("pending")]
    [InlineData("rollback")]
    [InlineData("rollback-failure")]
    [InlineData("statistics")]
    [InlineData("receipt")]
    [InlineData("push-lease")]
    [InlineData("process-lease")]
    [InlineData("unknown-lease-expiry")]
    [InlineData("wrong-task")]
    [InlineData("wrong-mall")]
    public async Task Ineligible_failed_row_keeps_viewing_without_a_skip_button(string condition)
    {
        var detail = FailedDetail();
        switch (condition)
        {
            case "success": detail.ProcessState = ProcessState.Success; break;
            case "pending": detail.ProcessState = ProcessState.NotProcess; break;
            case "rollback": detail.IsRollbackOnly = true; break;
            case "rollback-failure": detail.RollbackState = 4; break;
            case "statistics": detail.StatisticsPending = true; break;
            case "receipt": detail.PendingStatistics.Add(new AliPayCardUpgradeStatistics()); break;
            case "push-lease": detail.PushLease = "owner"; detail.PushLeaseExpiresAt = DateTime.Now.AddMinutes(5); break;
            case "process-lease": detail.ProcessLease = "owner"; detail.ProcessLeaseExpiresAt = DateTime.Now.AddMinutes(5); break;
            case "unknown-lease-expiry": detail.ProcessLease = "owner"; detail.ProcessLeaseExpiresAt = null; break;
            case "wrong-task": detail.TaskID = 8; break;
            case "wrong-mall": detail.MallID = 10009; break;
        }
        var html = await RenderFailedAsync(detail, true);
        html.ShouldNotContain("data-skip-detail-id");
        html.ShouldContain("data-detail-id");
    }

    [Fact]
    public async Task Expired_leases_and_missing_historical_receipts_allow_a_failed_row_to_be_confirmed()
    {
        var detail = FailedDetail();
        detail.PendingStatistics = null;
        detail.PushLease = "expired";
        detail.PushLeaseExpiresAt = DateTime.Now.AddMinutes(-5);
        detail.ProcessLease = "expired";
        detail.ProcessLeaseExpiresAt = DateTime.Now.AddMinutes(-5);
        (await RenderFailedAsync(detail, true)).ShouldContain("data-skip-detail-id");
    }

    [Fact]
    public async Task Pending_parent_retry_batch_hides_skip_while_preserving_context_viewing()
    {
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync("FailedDetailListView",
            new List<AliPayCardUpgradeDetail> { FailedDetail() }, new Dictionary<string, object>
            {
                ["CanSkip"] = true,
                ["UpgradeTask"] = new AliPayCardUpgradeTask { ID = 7, MallID = 10008, RetryBatchID = "retry-batch" }
            });
        html.ShouldNotContain("data-skip-detail-id");
        html.ShouldContain("data-detail-id");
    }

    [Fact]
    public async Task Initial_parent_batch_keeps_the_modal_and_token_ready_until_row_actions_become_available()
    {
        var task = new AliPayCardUpgradeTask
        {
            ID = 7, MallID = 10008, TaskModelVersion = 2, Status = 21, IsActive = true, RetryBatchID = "retry-batch"
        };
        var config = new AliPayCRMConfig { MallID = 10008, UpgradeTaskID = 7, CardVersion = 30, UpgradeStatus = 21 };
        var canControl = AliPayCardUpgradeManualSkipRules.CanControl(task, config);
        canControl.ShouldBeTrue();
        var values = new Dictionary<string, object> { ["Config"] = config, ["CanSkip"] = canControl, ["UpgradeTask"] = task };
        var page = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeDetail", task, values);
        page.ShouldContain("id=\"manualSkipModal\"");
        page.ShouldContain("name=\"__RequestVerificationToken\"");
        var rows = new List<AliPayCardUpgradeDetail> { FailedDetail() };
        (await AliPayCardUpgradeDetailViewTests.RenderAsync("FailedDetailListView", rows, values))
            .ShouldNotContain("data-skip-detail-id");
        task.RetryBatchID = null;
        (await AliPayCardUpgradeDetailViewTests.RenderAsync("FailedDetailListView", rows, values))
            .ShouldContain("data-skip-detail-id");
    }

    [Fact]
    public async Task Skip_modal_contains_an_antiforgery_token_reason_limit_and_explicit_consequences()
    {
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeDetail",
            new AliPayCardUpgradeTask { ID = 7, MallID = 10008, TaskModelVersion = 2, Status = 21 },
            new Dictionary<string, object> { ["CanSkip"] = true });
        html.ShouldContain("id=\"manualSkipModal\"");
        html.ShouldContain("name=\"__RequestVerificationToken\"");
        html.ShouldContain("maxlength=\"500\"");
        html.ShouldContain("required");
        var decoded = WebUtility.HtmlDecode(html);
        decoded.ShouldContain("本轮不再重推");
        decoded.ShouldContain("整批可能切换3.1");
        decoded.ShouldContain("需手动恢复升级");
    }

    [Fact]
    public async Task History_preserves_original_failure_and_encodes_all_operator_supplied_text()
    {
        var detail = FailedDetail();
        detail.ProcessState = ProcessState.Success;
        detail.Outcome = "Skipped";
        detail.SkipReason = "<script>reason</script>";
        detail.LastError = "<script>original</script>";
        detail.ManualOperations = new()
        {
            new()
            {
                ID = "operation-id", LogID = 81, ReceiptID = "receipt-id", OperatorID = 502,
                Operator = "<script>operator</script>", Time = new DateTime(2026, 11, 2, 10, 0, 0),
                Reason = detail.SkipReason, BeforeState = ProcessState.Fail, BeforeOutcome = "<script>Failed</script>",
                AfterState = ProcessState.Success, AfterOutcome = "Skipped", Error = detail.LastError
            }
        };
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailView", detail);
        html.ShouldNotContain("<script>");
        html.ShouldContain("&lt;script&gt;operator&lt;/script&gt;");
        html.ShouldContain("&lt;script&gt;reason&lt;/script&gt;");
        html.ShouldContain("&lt;script&gt;original&lt;/script&gt;");
        html.ShouldContain("&lt;script&gt;Failed&lt;/script&gt;");
        var decoded = WebUtility.HtmlDecode(html);
        decoded.ShouldContain("人工处置历史");
        decoded.ShouldContain("人工跳过");
        decoded.ShouldContain("操作前状态");
        decoded.ShouldContain("操作后状态");
        decoded.ShouldContain("原失败错误");
        decoded.ShouldContain("2026-11-02 10:00:00");
        decoded.ShouldContain("远端尝试次数");
        decoded.ShouldContain("未知");
        var list = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailListView",
            new List<AliPayCardUpgradeDetail> { detail }));
        list.ShouldContain("人工跳过");
        list.ShouldContain("data-detail-id=\"9007199254740993\"");
    }

    [Fact]
    public async Task Automatic_skips_with_missing_history_keep_the_original_label()
    {
        var detail = FailedDetail();
        detail.ProcessState = ProcessState.Success;
        detail.Outcome = "Skipped";
        detail.ManualOperations = null;
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailView", detail));
        html.ShouldContain("跳过");
        html.ShouldNotContain("人工跳过");
        html.ShouldNotContain("人工处置历史");
    }

    [Fact]
    public void Skip_endpoint_uses_post_antiforgery_server_identity_parameters_and_existing_tool_authorization()
    {
        var action = typeof(DevConfigController).GetMethod(nameof(DevConfigController.SkipFailedDetail));
        action.GetCustomAttribute<HttpPostAttribute>().ShouldNotBeNull();
        action.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>().ShouldNotBeNull();
        action.GetParameters().Select(p => p.Name).ToArray().ShouldBe(new[] { "taskId", "detailId", "reason" });
        typeof(DevConfigController).GetCustomAttribute<CheckDevConfigAttribute>().Tool
            .ShouldBe(DevConfigPermissionBusiness.AliPayCardUpgrade);
    }

    private static AliPayCardUpgradeDetail FailedDetail() => new()
    {
        ID = 9007199254740993L, TaskID = 7, MallID = 10008, UserID = 502, RefID = "card-ref",
        ProcessState = ProcessState.Fail, Outcome = "Failed", LastError = "原失败错误"
    };

    private static Task<string> RenderFailedAsync(AliPayCardUpgradeDetail detail, bool canSkip) =>
        AliPayCardUpgradeDetailViewTests.RenderAsync("FailedDetailListView", new List<AliPayCardUpgradeDetail> { detail },
            new Dictionary<string, object>
            {
                ["CanSkip"] = canSkip, ["UpgradeTask"] = new AliPayCardUpgradeTask { ID = 7, MallID = 10008 }
            });
}
