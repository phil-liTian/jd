using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayProjectFormSynchronizerTests
{
    private const long MallId = 123;

    [Theory]
    [InlineData(31, 0)]
    [InlineData(30, 11)]
    [InlineData(30, 12)]
    public async Task Configured_fields_follow_Alipay_form_api_string_contract(int version, int status)
    {
        var config = new AliPayCRMConfig
        {
            MallID = MallId, CardVersion = version, UpgradeStatus = status,
            AliPayOpenCardFieldList = new()
            {
                Field(AliPayOpenCardField.Mobile, true, true),
                Field(AliPayOpenCardField.Gender, true, false),
                Field(AliPayOpenCardField.UserName, true, true),
                Field(AliPayOpenCardField.Birthday, true, false),
                Field(AliPayOpenCardField.IDNum, true, false),
                Field(AliPayOpenCardField.Email, true, false),
                Field(AliPayOpenCardField.Address, true, false)
            }
        };
        JObject sent = null;
        var response = await Run(config, Project(), request =>
        {
            sent = JObject.Parse(request.BizContent);
            var fields = sent["fields"];
            return Task.FromResult(fields["required"].Type == JTokenType.String
                && fields["optional"].Type == JTokenType.String
                ? new ResponseModel()
                : new ResponseModel { Code = -1, Message = "fields.required and fields.optional must be JSON strings" });
        });

        Assert.True(response.Code == 1, response.Message);
        Assert.Equal("project", (string)sent["template_id"]);
        Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE", "OPEN_FORM_FIELD_NAME" },
            JObject.Parse((string)sent["fields"]["required"])["common_fields"].Values<string>());
        Assert.Equal(new[] { "OPEN_FORM_FIELD_GENDER", "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR", "OPEN_FORM_FIELD_IDCARD",
            "OPEN_FORM_FIELD_EMAIL", "OPEN_FORM_FIELD_ADDRESS" },
            JObject.Parse((string)sent["fields"]["optional"])["common_fields"].Values<string>());
        Assert.Equal(version, config.CardVersion);
        Assert.Equal(status, config.UpgradeStatus);
    }

    [Theory]
    [InlineData(11)]
    [InlineData(12)]
    public async Task Prepared_project_synchronizes_form_while_legacy_version_stays_active(int status)
    {
        var config = new AliPayCRMConfig
        {
            MallID = MallId, CardVersion = 30, UpgradeStatus = status,
            AliPayOpenCardFieldList = new() { Field(AliPayOpenCardField.UserName, true, true) }
        };
        string json = null;
        var response = await Run(config, Project(), request =>
        {
            json = request.BizContent;
            return Task.FromResult(new ResponseModel());
        });

        Assert.Equal(1, response.Code);
        Assert.NotNull(json);
        Assert.Equal("project", (string)JObject.Parse(json)["template_id"]);
        Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE", "OPEN_FORM_FIELD_NAME" },
            JObject.Parse((string)JObject.Parse(json)["fields"]["required"])["common_fields"].Values<string>());
        Assert.Equal(30, config.CardVersion);
        Assert.Equal(status, config.UpgradeStatus);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(90)]
    public async Task Legacy_execution_and_cancellation_do_not_sync_configuration_form(int status)
    {
        var result = await AliPayProjectFormSynchronizer.SyncAsync(MallId,
            _ => Task.FromResult(new AliPayCRMConfig { MallID = MallId, CardVersion = 30, UpgradeStatus = status }),
            _ => throw new Exception("must not load project"),
            _ => throw new Exception("must not send"));
        Assert.Equal(1, result.Code);
    }

    [Fact]
    public async Task LostLeaseBeforeSendingUpgradeFormBlocksRemoteOp()
    {
        var sends = 0;
        var response = await AliPayProjectFormSynchronizer.PrepareUpgradeAsync(MallId, 78, "project",
            _ => Task.FromResult(new AliPayCRMConfig { MallID = MallId, CardVersion = 30,
                UpgradeTaskID = 78, UpgradeStatus = 20 }),
            _ => Task.FromResult(new List<MemberCardConfigSNS> { Project() }),
            _ => { sends++; return Task.FromResult(new ResponseModel()); },
            () => throw new InvalidOperationException("lease lost"));
        Assert.NotEqual(1, response.Code);
        Assert.Equal(0, sends);
    }

    [Fact]
    public async Task MissingProjectDefersWithoutSending()
    {
        var sends = 0;
        var result = await Run(new AliPayCRMConfig { MallID = MallId, CardVersion = 31 }, null,
            _ => { sends++; return Task.FromResult<ResponseModel>(new ResponseModel()); });
        Assert.Equal(1, result.Code);
        Assert.Equal(0, sends);
    }

    [Fact]
    public async Task NullFieldsStillSendRequiredMobile()
    {
        string json = null;
        var result = await Run(new AliPayCRMConfig { MallID = MallId, CardVersion = 31 }, Project(),
            request => { json = request.BizContent; return Task.FromResult<ResponseModel>(new ResponseModel()); });
        Assert.Equal(1, result.Code);
        Assert.Equal("project", (string)JObject.Parse(json)["template_id"]);
        Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE" }, JObject.Parse((string)JObject.Parse(json)["fields"]["required"])["common_fields"].Values<string>());
        Assert.Empty(JObject.Parse((string)JObject.Parse(json)["fields"]["optional"])["common_fields"]);
    }

    [Fact]
    public async Task DisabledMobileAndDuplicateFieldsKeepMandatoryPriority()
    {
        string json = null;
        var config = new AliPayCRMConfig { MallID = MallId, CardVersion = 31, AliPayOpenCardFieldList = new()
        {
            Field(AliPayOpenCardField.Mobile, false, false), Field(AliPayOpenCardField.Gender, true, false),
            Field(AliPayOpenCardField.Gender, true, true), Field(AliPayOpenCardField.Gender, true, false),
            Field(AliPayOpenCardField.Birthday, true, false), Field(AliPayOpenCardField.Email, false, true)
        } };
        var result = await Run(config, Project(), request => { json = request.BizContent; return Task.FromResult<ResponseModel>(new ResponseModel()); });
        Assert.Equal(1, result.Code);
        var fields = JObject.Parse(json)["fields"];
        Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE", "OPEN_FORM_FIELD_GENDER" }, JObject.Parse((string)fields["required"])["common_fields"].Values<string>());
        Assert.Equal(new[] { "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR" }, JObject.Parse((string)fields["optional"])["common_fields"].Values<string>());
    }

    [Theory]
    [InlineData(30)]
    [InlineData(0)]
    public async Task OldOrMissingConfigNeverLoadsProject(int version)
    {
        var reads = 0;
        var result = await AliPayProjectFormSynchronizer.SyncAsync(MallId,
            _ => Task.FromResult(version == 0 ? null : new AliPayCRMConfig { MallID = MallId, CardVersion = version }),
            _ => { reads++; return Task.FromResult(Project()); },
            _ => throw new Exception("should not send"));
        Assert.Equal(1, result.Code);
        Assert.Equal(0, reads);
    }

    [Fact]
    public async Task NullNonSuccessAndExceptionCanRetry()
    {
        var attempts = 0;
        async Task<ResponseModel> Send(Mc.OPService.ContractModel.Ali.AliRequest request)
        {
            attempts++;
            if (attempts == 1) return null;
            if (attempts == 2) return new ResponseModel { Code = 0, Message = "OP error" };
            if (attempts == 3) throw new InvalidOperationException("OP exception");
            return new ResponseModel();
        }
        for (var i = 0; i < 3; i++)
        {
            var failed = await Run(new AliPayCRMConfig { MallID = MallId, CardVersion = 31 }, Project(), Send);
            Assert.NotEqual(1, failed.Code);
            Assert.False(string.IsNullOrWhiteSpace(failed.Message));
        }
        Assert.Equal(1, (await Run(new AliPayCRMConfig { MallID = MallId, CardVersion = 31 }, Project(), Send)).Code);
        Assert.Equal(4, attempts);
    }

    [Fact]
    public async Task GradeNotificationFor31SavesStoredProjectThenSynchronizesForm()
    {
        var steps = new List<string>();
        var stored = new AliPayCRMConfig { MallID = MallId, CardVersion = 31, DiyCardTitle = "latest" };
        var handled = await AlipayObserver.TryUpdateProjectAsync(MallId,
            _ => Task.FromResult(stored),
            (id, config) => { Assert.Same(stored, config); steps.Add("project"); return Task.FromResult<string>(null); },
            _ => { steps.Add("form"); return Task.FromResult(new ResponseModel()); });
        Assert.True(handled);
        Assert.Equal(new[] { "project", "form" }, steps);
    }

    [Fact]
    public async Task GradeNotificationFor30LeavesLegacyFlow()
    {
        var handled = await AlipayObserver.TryUpdateProjectAsync(MallId,
            _ => Task.FromResult(new AliPayCRMConfig { MallID = MallId, CardVersion = 30 }),
            (_, _) => throw new Exception("legacy must handle"),
            _ => throw new Exception("legacy must handle"));
        Assert.False(handled);
    }

    private static MemberCardConfigSNS Project() => new() { MallID = MallId, CardVersion = 31, MemberCardConfigID = 0, RefID = "project", SNSType = Mc.Mall.Enum.SNSType.AliPay };

    [Theory]
    [InlineData(12, true)]
    [InlineData(20, true)]
    [InlineData(21, true)]
    [InlineData(22, true)]
    [InlineData(90, false)]
    public async Task UpgradePreparationRequiresSameRoundAndProject(int status, bool expected)
    {
        var sends = 0;
        var config = new AliPayCRMConfig { MallID = MallId, CardVersion = 30, UpgradeStatus = status, UpgradeTaskID = 78 };
        var response = await AliPayProjectFormSynchronizer.PrepareUpgradeAsync(MallId, 78, "project",
            _ => Task.FromResult(config),
            _ => Task.FromResult(new List<MemberCardConfigSNS> { Project() }),
            request =>
            {
                sends++;
                var fields = JObject.Parse(request.BizContent)["fields"];
                Assert.Equal(JTokenType.String, fields["required"].Type);
                Assert.Equal(JTokenType.String, fields["optional"].Type);
                Assert.Equal(new[] { "OPEN_FORM_FIELD_MOBILE" },
                    JObject.Parse((string)fields["required"])["common_fields"].Values<string>());
                Assert.Empty(JObject.Parse((string)fields["optional"])["common_fields"]);
                return Task.FromResult(new ResponseModel());
            });
        Assert.Equal(expected ? 1 : 0, sends);
        Assert.Equal(expected ? 1 : -1, response.Code);
    }

    [Fact]
    public async Task UpgradePreparationRejectsWrongRoundOrTarget()
    {
        foreach (var taskId in new long[] { 79, 78 })
        {
            var sends = 0;
            var response = await AliPayProjectFormSynchronizer.PrepareUpgradeAsync(MallId, taskId, "other",
                _ => Task.FromResult(new AliPayCRMConfig { MallID = MallId, CardVersion = 30, UpgradeStatus = 20, UpgradeTaskID = 78 }),
                _ => Task.FromResult(new List<MemberCardConfigSNS> { Project() }),
                _ => { sends++; return Task.FromResult(new ResponseModel()); });
            Assert.NotEqual(1, response.Code);
            Assert.Equal(0, sends);
        }
    }
    private static AliPayOpenCardFieldConfig Field(AliPayOpenCardField field, bool open, bool must) => new() { Field = field, IsOpenCard = open, IsMust = must };
    private static Task<ResponseModel> Run(AliPayCRMConfig config, MemberCardConfigSNS template, Func<Mc.OPService.ContractModel.Ali.AliRequest, Task<ResponseModel>> send)
        => AliPayProjectFormSynchronizer.SyncAsync(MallId, _ => Task.FromResult(config), _ => Task.FromResult(template), send);
}
