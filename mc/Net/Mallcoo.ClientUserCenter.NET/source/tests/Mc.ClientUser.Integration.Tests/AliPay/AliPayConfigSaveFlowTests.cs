using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Mc.ClientUser.Integration.Tests.AliPay;

public class AliPayConfigSaveFlowTests
{
    [Theory]
    [InlineData(11)]
    [InlineData(12)]
    public async Task Prepared_legacy_mall_creates_form_and_open_tab_updates_latest_fields(int status)
    {
        var fixture = new SaveFixture
        {
            Stored = new AliPayCRMConfig { ID = 7, MallID = 10001, CardVersion = 30, UpgradeStatus = status }
        };
        Assert.Null(await fixture.Save(2));
        Assert.Equal("project", (string)Assert.Single(fixture.SentForms)["template_id"]);
        Assert.Null(await fixture.Save(1));
        Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE", "OPEN_FORM_FIELD_NAME" },
            JObject.Parse((string)fixture.SentForms.Last()["fields"]["required"])["common_fields"].Values<string>());
        Assert.Equal(30, fixture.Stored.CardVersion);
        Assert.Equal(status, fixture.Stored.UpgradeStatus);
        Assert.Equal(1, fixture.TemplateCreates);
        Assert.Equal(0, fixture.Broadcasts);
    }

    [Fact]
    public async Task Prepared_legacy_mall_reports_form_failure_and_can_retry_existing_project()
    {
        var fixture = new SaveFixture
        {
            Stored = new AliPayCRMConfig { ID = 7, MallID = 10001, CardVersion = 30, UpgradeStatus = 11 },
            FormFails = true
        };
        Assert.StartsWith("配置已保存，但开卡表单同步失败：", await fixture.Save(2));
        fixture.FormFails = false;
        Assert.Null(await fixture.Save(2));
        Assert.Equal(1, fixture.TemplateCreates);
        Assert.Equal(1, fixture.TemplateModifies);
        Assert.Equal(2, fixture.SentForms.Count);
        Assert.Equal(30, fixture.Stored.CardVersion);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 1)]
    public async Task Both_orders_use_service_dispatch_and_sync_latest_stored_fields(int firstTab, int secondTab)
    {
        var fixture = new SaveFixture();
        Assert.Null(await fixture.Save(firstTab));
        Assert.Null(await fixture.Save(secondTab));
        Assert.Equal(1, fixture.InsertCount);
        Assert.Equal(1, fixture.TemplateCreates);
        Assert.Equal(0, fixture.TemplateModifies);
        Assert.Equal(0, fixture.Broadcasts);
        Assert.Equal(31, fixture.Stored.CardVersion);
        Assert.Equal(0, fixture.Stored.UpgradeStatus);
        Assert.Equal("https://img.example/card.png", fixture.Stored.UnifiedBackgroundImage);
        var fields = fixture.SentForms.Last()["fields"];
        Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE", "OPEN_FORM_FIELD_NAME" }, JObject.Parse((string)fields["required"])["common_fields"].Values<string>());
        Assert.Equal(new[] { "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR" }, JObject.Parse((string)fields["optional"])["common_fields"].Values<string>());
        Assert.Equal(firstTab == 2 ? 2 : 1, fixture.SentForms.Count);
    }

    [Fact]
    public async Task Template_failure_keeps_new_config_absent()
    {
        var fixture = new SaveFixture { TemplateFails = true };
        Assert.NotNull(await fixture.Save(2));
        Assert.Null(fixture.Stored);
        Assert.Null(fixture.Project);
        Assert.Equal(0, fixture.InsertCount);
        Assert.Empty(fixture.SentForms);
    }

    [Fact]
    public async Task Persistence_failure_keeps_template_and_retry_modifies_it()
    {
        var fixture = new SaveFixture { PersistenceFails = true };
        Assert.NotNull(await fixture.Save(2));
        Assert.Null(fixture.Stored);
        Assert.NotNull(fixture.Project);
        Assert.Empty(fixture.SentForms);
        fixture.PersistenceFails = false;
        Assert.Null(await fixture.Save(2));
        Assert.Equal(1, fixture.TemplateCreates);
        Assert.Equal(1, fixture.TemplateModifies);
        Assert.Equal(1, fixture.InsertCount);
    }

    [Fact]
    public async Task Form_failure_preserves_config_and_other_tab_can_retry_without_template_upload()
    {
        var fixture = new SaveFixture { FormFails = true };
        Assert.StartsWith("配置已保存，但开卡表单同步失败：", await fixture.Save(2));
        Assert.NotNull(fixture.Stored);
        Assert.NotNull(fixture.Project);
        fixture.FormFails = false;
        Assert.Null(await fixture.Save(1));
        Assert.Equal(1, fixture.InsertCount);
        Assert.Equal(1, fixture.TemplateCreates);
        Assert.Equal(0, fixture.TemplateModifies);
        Assert.Equal(2, fixture.SentForms.Count);
    }

    private sealed class SaveFixture
    {
        public AliPayCRMConfig Stored;
        public MemberCardConfigSNS Project;
        public int InsertCount, TemplateCreates, TemplateModifies, Broadcasts;
        public bool TemplateFails, PersistenceFails, FormFails;
        public List<JObject> SentForms = new();

        public async Task<string> Save(int tab)
        {
            var submitted = new AliPayCRMConfig
            {
                MallID = 10001,
                UnifiedBackgroundImage = tab == 2 ? "https://img.example/card.png" : null,
                AliPayOpenCardFieldList = tab == 1 ? new()
                {
                    new() { Field = AliPayOpenCardField.UserName, IsOpenCard = true, IsMust = true },
                    new() { Field = AliPayOpenCardField.Birthday, IsOpenCard = true, IsMust = false }
                } : null
            };
            var (existing, resolveError) = await AliPayConfigSaveBusiness.ResolveAsync(submitted,
                (_, _) => Task.FromResult(Clone(Stored)));
            if (resolveError != null) return resolveError;
            var target = existing ?? submitted;
            return await AliPayConfigSaveBusiness.SaveAsync(target, tab,
                new() { MallID = 10001, UnifiedBackgroundImage = submitted.UnifiedBackgroundImage },
                () =>
                {
                    if (PersistenceFails) return Task.FromResult("Mongo write failed");
                    if (tab == 1) AliPayConfigSaveBusiness.MergeOpenCardFields(target, submitted);
                    else AliPayConfigSaveBusiness.MergeCardDetailFields(target, submitted, true, null, null, null);
                    if (Stored == null) { InsertCount++; target.ID = 7; }
                    Stored = Clone(target);
                    return Task.FromResult<string>(null);
                }, Notify);
        }

        private Task<ResponseModel> Notify(MemberCardConfigNotifyRequest request)
            => MemberCardConfigSerivce.MemberCardConfigNotify(request,
                _ => { Broadcasts++; return Task.CompletedTask; },
                mallId => AliPayProjectFormSynchronizer.SyncAsync(mallId,
                    _ => Task.FromResult(Clone(Stored)), _ => Task.FromResult(Project),
                    op =>
                    {
                        var form = JObject.Parse(op.BizContent);
                        Assert.Equal(JTokenType.String, form["fields"]["required"].Type);
                        Assert.Equal(JTokenType.String, form["fields"]["optional"].Type);
                        SentForms.Add(form);
                        return Task.FromResult(new ResponseModel { Code = FormFails ? -1 : 1, Message = FormFails ? "OP rejected" : null });
                    }),
                model => AliPayProjectTemplateService.SaveProjectTemplate(model,
                    _ => Task.FromResult(Clone(Stored)), (mallId, config) =>
                    {
                        if (TemplateFails) return Task.FromResult("Template rejected");
                        if (Project == null)
                        {
                            TemplateCreates++;
                            Project = new() { MallID = mallId, MemberCardConfigID = 0, CardVersion = 31,
                                SNSType = Mc.Mall.Enum.SNSType.AliPay, RefID = "project" };
                        }
                        else TemplateModifies++;
                        return Task.FromResult<string>(null);
                    }));

        private static AliPayCRMConfig Clone(AliPayCRMConfig config)
            => config == null ? null : JsonConvert.DeserializeObject<AliPayCRMConfig>(JsonConvert.SerializeObject(config));
    }
}
