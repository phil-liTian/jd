using System.Net;
using System.Text.RegularExpressions;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardRollbackViewTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    public async Task Historical_no_response_text_is_hidden_only_for_confirmed_rollback_success(int state, bool visible)
    {
        var detail = new AliPayCardUpgradeDetail { ID = 13, RollbackState = state, RollbackLastError = "回滚无响应" };
        foreach (var raw in new[] {
            await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailListView", new List<AliPayCardUpgradeDetail> { detail }),
            await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailView", detail) })
        {
            WebUtility.HtmlDecode(raw).Contains("回滚无响应").ShouldBe(visible);
        }
        detail.RollbackLastError.ShouldBe("回滚无响应");
    }

    [Theory]
    [InlineData(ProcessState.Success, "Success", false)]
    [InlineData(ProcessState.Success, "Skipped", true)]
    [InlineData(ProcessState.Fail, "Failed", true)]
    public async Task Historical_no_response_text_is_hidden_only_for_confirmed_upgrade_success(
        ProcessState state, string outcome, bool visible)
    {
        var detail = new AliPayCardUpgradeDetail { ID = 13, ProcessState = state, Outcome = outcome, LastError = "改卡无响应" };
        var html = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailView", detail));
        html.Contains("改卡无响应").ShouldBe(visible);
        detail.LastError.ShouldBe("改卡无响应");
    }

    [Theory]
    [InlineData(21, 30, 81, "回滚", true, false)]
    [InlineData(22, 30, 81, "回滚", true, false)]
    [InlineData(90, 30, 81, "回滚", true, true)]
    [InlineData(40, 30, 81, "重试同步", true, false)]
    [InlineData(41, 30, 81, "重试回滚", true, false)]
    [InlineData(42, 30, 81, "回滚完成", false, true)]
    [InlineData(21, 31, 81, "已暂停", false, false)]
    [InlineData(40, 31, 81, "回滚中", false, false)]
    [InlineData(41, 31, 81, "回滚失败", false, false)]
    [InlineData(42, 31, 81, "回滚完成", false, false)]
    [InlineData(41, 30, 82, "回滚失败", false, false)]
    [InlineData(42, 30, 82, "回滚完成", false, false)]
    public async Task List_and_detail_expose_only_allowed_rollback_and_readd_actions(
        int status, int version, long current, string label, bool rollback, bool readd)
    {
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = status, CurrentStep = 4 };
        var config = new AliPayCRMConfig { MallID = task.MallID, CardVersion = version, UpgradeTaskID = current };
        var values = new Dictionary<string, object>
        {
            ["Config"] = config, ["Versions"] = new Dictionary<long, int> { [task.MallID] = version },
            ["UpgradeTaskIds"] = new Dictionary<long, long> { [task.MallID] = current }
        };
        var list = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeListView", new List<AliPayCardUpgradeTask> { task }, values);
        var detail = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeDetail", task, values);
        foreach (var html in new[] { list, detail })
        {
            WebUtility.HtmlDecode(html).ShouldContain(label);
            html.Contains("UpgradeList.rollback(").ShouldBe(rollback);
            html.Contains("UpgradeList.readd(").ShouldBe(readd);
            if (status is 40 or 41 or 42)
            {
                html.ShouldNotContain("UpgradeList.start(");
                html.ShouldNotContain("UpgradeList.cancel(");
                html.ShouldNotContain("UpgradeList.pause(");
                html.ShouldNotContain("UpgradeList.check(");
                html.ShouldNotContain("id=\"btnRetry\"");
            }
        }
    }

    [Fact]
    public async Task List_and_detail_preserve_upgrade_statistics_and_show_independent_rollback_progress()
    {
        var task = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 41,
            TotalCount = 107, SuccessCount = 103, ProcessedCount = 105, FailCount = 2, ScanCompleted = true, Initialized = true,
            RollbackTotalCount = 53, RollbackSuccessCount = 43, RollbackSkippedCount = 7, RollbackFailCount = 3,
            RollbackStartTime = new DateTime(2026, 10, 31, 12, 1, 0), RollbackEndTime = new DateTime(2026, 10, 31, 12, 9, 0),
            RollbackCursor = 9007199254740993L, RollbackUpperID = 9007199254740999L,
            RollbackScanCompleted = true, RollbackLastError = "<script>rollback-error</script>", LastError = "original-upgrade-error" };
        var list = WebUtility.HtmlDecode(await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeListView", new List<AliPayCardUpgradeTask> { task }));
        list.ShouldContain("105 / 107");
        list.ShouldContain("回滚");
        list.ShouldContain("43");
        list.ShouldContain("53");
        list.ShouldContain("rollback-error");
        var raw = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeDetail", task);
        var detail = WebUtility.HtmlDecode(raw);
        foreach (var text in new[] { "103", "107", "回滚总量", "回滚成功", "回滚跳过", "回滚失败", "43", "53", "9007199254740993", "9007199254740999", "2026-10-31 12:01", "2026-10-31 12:09" })
            detail.ShouldContain(text);
        raw.ShouldContain("&lt;script&gt;");
        raw.ShouldNotContain("<script>rollback-error");
        detail.ShouldContain("original-upgrade-error");
        Regex.Match(detail, "<ol\\b[^>]*id=\"upgradeSteps\"[^>]*>[\\s\\S]*?</ol>").Value.ShouldNotContain("is-current");
    }

    [Theory]
    [InlineData(0, "未回滚")]
    [InlineData(1, "待回滚")]
    [InlineData(2, "回滚成功")]
    [InlineData(3, "回滚跳过")]
    [InlineData(4, "回滚失败")]
    public async Task Detail_result_and_modal_show_independent_rollback_fields_and_escape_errors(int state, string label)
    {
        var detail = new AliPayCardUpgradeDetail { ID = 9007199254740993L, UserID = 502,
            ProcessState = ProcessState.Success, TargetTemplateID = "template31", RetryCount = 2,
            RollbackState = state, RollbackAttemptCount = 3, RollbackTargetTemplateID = "current-grade-template30",
            RollbackLastError = "<script>rollback-failure</script>", RollbackTime = new DateTime(2026, 10, 31, 12, 9, 0) };
        var list = await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailListView", new List<AliPayCardUpgradeDetail> { detail });
        var modal = await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailView", detail);
        foreach (var raw in new[] { list, modal })
        {
            var decoded = WebUtility.HtmlDecode(raw);
            decoded.ShouldContain(label);
            decoded.ShouldContain("current-grade-template30");
            decoded.ShouldContain("2026-10-31 12:09");
            raw.ShouldContain("&lt;script&gt;");
            raw.ShouldNotContain("<script>");
            raw.ShouldContain("9007199254740993");
        }
        WebUtility.HtmlDecode(modal).ShouldContain("template31");
        WebUtility.HtmlDecode(modal).ShouldContain("回滚尝试次数");
    }

    [Fact]
    public async Task All_details_include_an_independent_rollback_filter()
    {
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync("AliPayCardUpgradeDetail",
            new AliPayCardUpgradeTask { ID = 81, TaskModelVersion = 2, Status = 41 });
        html.ShouldContain("id=\"ddlRollbackStatus\"");
        WebUtility.HtmlDecode(html).ShouldContain("回滚状态");
        foreach (var key in new[] { "none", "pending", "success", "skipped", "failed" })
            Regex.Match(html, "<select[^>]+id=\"ddlRollbackStatus\"[^>]*>[\\s\\S]*?</select>").Value.ShouldContain($"value=\"{key}\"");
    }

    [Theory]
    [InlineData(true, "RollbackOnly")]
    [InlineData(false, "RollbackOnly")]
    [InlineData(true, null)]
    public async Task Rollback_only_details_do_not_present_a_successful_original_upgrade(bool marker, string outcome)
    {
        var detail = new AliPayCardUpgradeDetail { ID = 81, ProcessState = ProcessState.Success,
            IsRollbackOnly = marker, Outcome = outcome, RollbackState = 2 };
        AliPayCardUpgradeDetailQuery.StatusName(detail, true).ShouldBe("未参与本轮升级");
        foreach (var html in new[] {
            await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailListView", new List<AliPayCardUpgradeDetail> { detail }),
            await AliPayCardUpgradeDetailViewTests.RenderAsync("UpgradeDetailView", detail) })
        {
            WebUtility.HtmlDecode(html).ShouldContain("未参与本轮升级");
            html.ShouldNotContain("is-success");
        }
    }
}
