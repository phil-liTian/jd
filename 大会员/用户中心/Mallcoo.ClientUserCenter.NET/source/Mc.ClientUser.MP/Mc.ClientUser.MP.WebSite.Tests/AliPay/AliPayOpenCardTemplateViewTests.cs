using System.Net;
using System.Text.RegularExpressions;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayOpenCardTemplateViewTests
{
    [Theory]
    [InlineData(0, 11)]
    [InlineData(30, 10)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    [InlineData(30, 20)]
    [InlineData(30, 21)]
    [InlineData(30, 22)]
    public async Task Prepared_template_does_not_hide_or_replace_current_grade_templates(int version, int status)
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = version, UpgradeStatus = status });
        html.ShouldContain("当前使用：3.0 等级模板");
        foreach (var id in new[] { "grade-30-basic", "grade-30-gold" })
            Row(html, id).ShouldContain("当前生效");
        Project(html).ShouldContain("project-31");
        Project(html).ShouldContain("待生效");
        Project(html).ShouldNotContain("当前生效");
    }

    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(30)]
    [InlineData(0)]
    public async Task Effective_version_31_retains_old_ids_and_marks_only_the_project_template_current(int status)
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31, UpgradeStatus = status });
        html.ShouldContain("当前使用：3.1 合并模板");
        foreach (var id in new[] { "grade-30-basic", "grade-30-gold" })
        {
            Row(html, id).ShouldContain("已停用");
            Row(html, id).ShouldNotContain("当前生效");
        }
        Project(html).ShouldContain("当前生效");
        Project(html).ShouldNotContain("待生效");
    }

    [Fact]
    public async Task No_config_uses_legacy_templates_even_when_a_project_template_exists()
    {
        var html = await RenderAsync(null);
        html.ShouldContain("当前使用：3.0 等级模板");
        Row(html, "grade-30-basic").ShouldContain("当前生效");
        Project(html).ShouldContain("未生效");
    }

    [Fact]
    public async Task Canceling_preparation_keeps_old_templates_current_and_the_project_template_inactive()
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 30, UpgradeStatus = 90 });
        Row(html, "grade-30-basic").ShouldContain("当前生效");
        Project(html).ShouldContain("未生效");
        Project(html).ShouldNotContain("待生效");
    }

    [Fact]
    public async Task Missing_current_project_template_is_not_reported_as_current_or_pending()
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31, UpgradeStatus = 11 }, "");
        Project(html).ShouldContain("未创建");
        Project(html).ShouldContain("卡详情配置");
        Project(html).ShouldNotContain("当前生效");
        Project(html).ShouldNotContain("待生效");
    }

    [Fact]
    public async Task Missing_grade_id_is_not_reported_as_an_effective_template()
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 30, UpgradeStatus = 11 });
        Row(html, "白金卡会员").ShouldContain("未配置");
        Row(html, "白金卡会员").ShouldNotContain("当前生效");
    }

    [Fact]
    public async Task Empty_legacy_templates_and_untrusted_ids_have_explicit_safe_output()
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31 }, "<script>bad</script>",
            new List<MemberCardConfig>(), decode: false);
        html.ShouldNotContain("aliPayLegacyTemplateTitle");
        html.ShouldContain("&lt;script&gt;");
        html.ShouldNotContain("<script>");
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("project-31", 0)]
    [InlineData("project-31", 30)]
    public async Task Version_31_without_old_templates_shows_only_project_configuration(string projectId, int status)
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31, UpgradeStatus = status }, projectId,
            templates: new List<MemberCardConfigSNS>());
        html.ShouldContain("当前使用：3.1 合并模板");
        html.ShouldNotContain("aliPayLegacyTemplateTitle");
        html.ShouldNotContain("name=\"divAlipayCardTemplateID\"");
        Project(html).ShouldContain(string.IsNullOrEmpty(projectId) ? "未创建" : "当前生效");
    }

    [Fact]
    public async Task Unsaved_new_configuration_shows_the_default_project_version_without_claiming_it_is_effective()
    {
        var html = await RenderAsync(null, "", templates: new List<MemberCardConfigSNS>());
        html.ShouldContain("默认配置：3.1 合并模板");
        html.ShouldNotContain("当前使用：3.1");
        html.ShouldNotContain("aliPayLegacyTemplateTitle");
        Project(html).ShouldContain("未创建");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(30, 0)]
    [InlineData(30, 10)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    [InlineData(30, 20)]
    [InlineData(30, 21)]
    [InlineData(30, 22)]
    [InlineData(30, 90)]
    public async Task Legacy_configuration_without_a_project_hides_the_empty_project_block(int version, int status)
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = version, UpgradeStatus = status }, "");
        html.ShouldContain("当前使用：3.0 等级模板");
        Row(html, "grade-30-basic").ShouldContain("当前生效");
        html.ShouldNotContain("aliPayProjectTemplate");
        html.ShouldNotContain("尚未创建合并模板");
    }

    [Fact]
    public async Task Legacy_template_editor_keeps_its_existing_form_and_row_bindings()
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 30 }, "", isNewUi: false);
        html.ShouldContain("id=\"aEditAlipayTemplate\"");
        html.ShouldContain("id=\"aSaveAlipayTemplate\"");
        html.ShouldContain("name=\"divAlipayCardTemplateID\"");
        html.ShouldContain("data-MemberCardConfigSNSID=\"101\"");
        html.ShouldContain("data-MemberCardConfigID=\"71\"");
        html.ShouldContain("data-AlipayCardTemplateID=\"grade-30-basic\"");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(30, 0)]
    [InlineData(0, 10)]
    [InlineData(0, 11)]
    [InlineData(0, 12)]
    [InlineData(30, 10)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    public async Task Eligible_legacy_configuration_shows_an_empty_project_editor_without_changing_the_effective_version(int version, int status)
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = version, UpgradeStatus = status }, "",
            canEditProjectTemplate: true, hasProjectTemplateEditPermission: true, projectTemplateUpgradeTaskId: 9007199254740997);
        html.ShouldContain("当前使用：3.0 等级模板");
        Row(html, "grade-30-basic").ShouldContain("当前生效");
        var project = Project(html);
        project.ShouldContain("id=\"aEditAlipayProjectTemplate\"");
        project.ShouldContain("id=\"aSaveAlipayProjectTemplate\"");
        project.ShouldContain("id=\"AliPayProjectTemplateID\"");
        project.ShouldContain("data-record-id=\"0\"");
        project.ShouldContain("data-template-id=\"\"");
        project.ShouldContain("data-upgrade-task-id=\"9007199254740997\"");
        project.ShouldNotContain("name=\"__RequestVerificationToken\"");
        project.ShouldNotContain("<form");
        project.ShouldNotContain("name=\"divAlipayCardTemplateID\"");
        project.ShouldNotContain("当前生效");
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(30, true)]
    [InlineData(0, false)]
    [InlineData(30, false)]
    public async Task Eligible_effective_project_template_can_edit_an_existing_long_id_in_either_layout(int status, bool isNewUi)
    {
        const string templateId = "922337203685477580712345";
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31, UpgradeStatus = status }, templateId,
            isNewUi: isNewUi, canEditProjectTemplate: true, hasProjectTemplateEditPermission: true,
            projectTemplateRecordId: 9223372036854775806);
        var project = Project(html);
        project.ShouldContain("当前生效");
        project.ShouldContain("data-record-id=\"9223372036854775806\"");
        project.ShouldContain($"data-template-id=\"{templateId}\"");
        project.ShouldContain($"value=\"{templateId}\"");
        project.ShouldContain("id=\"aEditAlipayProjectTemplate\"");
        project.ShouldContain("id=\"aSaveAlipayProjectTemplate\"");
        project.ShouldContain("集团共用卡请填写统一的 3.1 模板 ID");
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public async Task Project_template_is_read_only_without_both_state_eligibility_and_permission(bool eligible, bool permission)
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31 }, canEditProjectTemplate: eligible,
            hasProjectTemplateEditPermission: permission, projectTemplateEditError: "模板已锁定，请刷新核对");
        var project = Project(html);
        project.ShouldContain("project-31");
        project.ShouldContain("模板已锁定，请刷新核对");
        project.ShouldNotContain("id=\"aEditAlipayProjectTemplate\"");
        project.ShouldNotContain("id=\"aSaveAlipayProjectTemplate\"");
        project.ShouldNotContain("id=\"AliPayProjectTemplateID\"");
    }

    [Fact]
    public async Task Eligible_empty_project_region_remains_visible_without_edit_permission()
    {
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 30, UpgradeStatus = 10 }, "",
            canEditProjectTemplate: true, hasProjectTemplateEditPermission: false);
        Project(html).ShouldContain("尚未创建合并模板");
        Project(html).ShouldNotContain("id=\"aEditAlipayProjectTemplate\"");
    }

    [Fact]
    public async Task Unsaved_configuration_guides_saving_configuration_before_editing_the_project_id()
    {
        var html = await RenderAsync(null, "", templates: new List<MemberCardConfigSNS>(),
            hasProjectTemplateEditPermission: true);
        Project(html).ShouldContain("请先保存开卡配置");
        Project(html).ShouldNotContain("id=\"aEditAlipayProjectTemplate\"");
        Project(html).ShouldNotContain("id=\"AliPayProjectTemplateID\"");
    }

    [Fact]
    public async Task Project_editor_encodes_template_snapshot_input_and_error_before_rendering()
    {
        const string templateId = "\"><script>bad</script>&'";
        var html = await RenderAsync(new AliPayCRMConfig { CardVersion = 31 }, templateId, decode: false,
            canEditProjectTemplate: true, hasProjectTemplateEditPermission: true,
            projectTemplateEditError: "<img src=x onerror=alert(1)>");
        var project = Project(html);
        var expected = System.Text.Encodings.Web.HtmlEncoder.Default.Encode(templateId);
        project.ShouldContain($"data-template-id=\"{expected}\"");
        project.ShouldContain($"value=\"{expected}\"");
        project.ShouldContain("&lt;img");
        project.ShouldNotContain("<script>");
        project.ShouldNotContain("<img");
    }

    private static string Row(string html, string text) => Regex.Matches(html, "<tr\\b[^>]*>[\\s\\S]*?</tr>")
        .Select(m => m.Value).Single(r => r.Contains(text));

    private static string Project(string html) => html.Substring(html.IndexOf("id=\"aliPayProjectTemplate\"", StringComparison.Ordinal));

    private static async Task<string> RenderAsync(AliPayCRMConfig config, string projectId = "project-31",
        List<MemberCardConfig> cards = null, bool isNewUi = true, bool decode = true, List<MemberCardConfigSNS> templates = null,
        bool canEditProjectTemplate = false, bool hasProjectTemplateEditPermission = false, long projectTemplateRecordId = 0,
        long projectTemplateUpgradeTaskId = 0, string projectTemplateEditError = null)
    {
        var html = await AliPayCardUpgradeDetailViewTests.RenderAsync<object>(
            "/Views/AliPay/_AliPayCardTemplates.cshtml", null, new Dictionary<string, object>
            {
                ["AliPayCRMConfig"] = config,
                ["IsNewUi"] = isNewUi,
                ["ProjectTemplateId"] = projectId,
                ["ProjectTemplateRecordId"] = projectTemplateRecordId,
                ["CanEditProjectTemplate"] = canEditProjectTemplate,
                ["ProjectTemplateEditError"] = projectTemplateEditError,
                ["ProjectTemplateUpgradeTaskId"] = projectTemplateUpgradeTaskId,
                ["HasProjectTemplateEditPermission"] = hasProjectTemplateEditPermission,
                ["MemberCardConfigList"] = cards ?? new List<MemberCardConfig>
                {
                    new() { ID = 71, Title = "初始会员卡" },
                    new() { ID = 72, Title = "金卡会员" },
                    new() { ID = 73, Title = "白金卡会员" }
                },
                ["MemberCardConfigSNSList"] = templates ?? new List<MemberCardConfigSNS>
                {
                    new() { ID = 101, MemberCardConfigID = 71, RefID = "grade-30-basic" },
                    new() { ID = 102, MemberCardConfigID = 72, RefID = "grade-30-gold" }
                }
            });
        return decode ? WebUtility.HtmlDecode(html) : html;
    }
}
