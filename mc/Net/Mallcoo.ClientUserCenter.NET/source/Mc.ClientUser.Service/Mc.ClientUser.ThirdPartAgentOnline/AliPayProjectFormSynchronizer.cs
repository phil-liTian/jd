using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class AliPayProjectFormSynchronizer
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public static Task<ResponseModel> SyncAsync(long mallId)
        {
            return SyncAsync(mallId,
                id => RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == id, readPreference: ReadPreference.Primary),
                id => RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAsync(t => t.MallID == id
                    && t.SNSType == SNSType.AliPay && t.CardVersion == 31
                    && t.MemberCardConfigID == 0 && t.IsDeleted == false, readPreference: ReadPreference.Primary),
                async request =>
                {
                    var result = await Mc.OPService.Client.APIClient.GetInstance.CardFormTemplateSetAsync(request);
                    return result == null ? null : new ResponseModel { Code = (int)result.Code, Message = result.Message };
                });
        }

        public static Task<ResponseModel> PrepareUpgradeAsync(long mallId, long taskId, string templateId,
            Func<Task> beforeRemote = null)
            => PrepareUpgradeAsync(mallId, taskId, templateId,
                id => RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == id, readPreference: ReadPreference.Primary),
                id => RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAliPayProjectTemplatesAsync(id),
                async request =>
                {
                    var result = await Mc.OPService.Client.APIClient.GetInstance.CardFormTemplateSetAsync(request);
                    return result == null ? null : new ResponseModel { Code = (int)result.Code, Message = result.Message };
                }, beforeRemote);

        public static async Task<ResponseModel> PrepareUpgradeAsync(long mallId, long taskId, string templateId,
            Func<long, Task<AliPayCRMConfig>> loadConfig,
            Func<long, Task<List<MemberCardConfigSNS>>> loadProjects,
            Func<Mc.OPService.ContractModel.Ali.AliRequest, Task<ResponseModel>> send,
            Func<Task> beforeRemote = null)
        {
            var config = await loadConfig(mallId);
            if (config == null || config.MallID != mallId || config.CardVersion != 30
                || config.UpgradeTaskID != taskId || taskId <= 0
                || (config.UpgradeStatus != 12 && config.UpgradeStatus != 20
                    && config.UpgradeStatus != 21 && config.UpgradeStatus != 22))
                return new ResponseModel { Code = -1, Message = "升级轮次或状态无效" };
            var projects = await loadProjects(mallId);
            if (projects == null || projects.Count != 1 || projects[0].MallID != mallId
                || projects[0].SNSType != SNSType.AliPay || projects[0].CardVersion != 31
                || projects[0].MemberCardConfigID != 0 || projects[0].IsDeleted
                || string.IsNullOrWhiteSpace(templateId) || projects[0].RefID != templateId)
                return new ResponseModel { Code = -1, Message = "升级目标模板不唯一或不匹配" };
            return await SyncCoreAsync(mallId, config, projects[0], async request =>
            {
                var current = await loadConfig(mallId);
                if (current == null || current.MallID != mallId || current.CardVersion != 30
                    || current.UpgradeTaskID != taskId
                    || (current.UpgradeStatus != 12 && current.UpgradeStatus != 20
                        && current.UpgradeStatus != 21 && current.UpgradeStatus != 22))
                    return new ResponseModel { Code = -1, Message = "升级轮次或状态已改变" };
                var currentProjects = await loadProjects(mallId);
                if (currentProjects == null || currentProjects.Count != 1
                    || currentProjects[0].MallID != mallId || currentProjects[0].RefID != templateId
                    || currentProjects[0].SNSType != SNSType.AliPay || currentProjects[0].CardVersion != 31
                    || currentProjects[0].MemberCardConfigID != 0 || currentProjects[0].IsDeleted)
                    return new ResponseModel { Code = -1, Message = "升级目标模板已改变" };
                if (beforeRemote != null) await beforeRemote();
                return await send(request);
            });
        }

        public static async Task<ResponseModel> SyncAsync(long mallId,
            Func<long, Task<AliPayCRMConfig>> loadConfig,
            Func<long, Task<MemberCardConfigSNS>> loadTemplate,
            Func<Mc.OPService.ContractModel.Ali.AliRequest, Task<ResponseModel>> send)
        {
            MemberCardConfigSNS template = null;
            try
            {
                var config = await loadConfig(mallId);
                if (config == null || config.MallID != mallId)
                {
                    return new ResponseModel();
                }

                var cardVersion = AliPayCardRules.ResolveCardVersion(true, config.CardVersion);
                if (cardVersion != (int)AliPayCardVersion.V3_1
                    && !(cardVersion == (int)AliPayCardVersion.V3_0 && AliPayCardRules.CanAutoRecheck(config.UpgradeStatus)))
                {
                    return new ResponseModel();
                }

                template = await loadTemplate(mallId);
                if (template == null)
                {
                    return new ResponseModel();
                }
                if (template.MallID != mallId || template.SNSType != SNSType.AliPay || template.CardVersion != 31
                    || template.MemberCardConfigID != 0 || template.IsDeleted || string.IsNullOrWhiteSpace(template.RefID))
                {
                    return Failure(mallId, template, "支付宝项目模板无效");
                }

                return await SyncCoreAsync(mallId, config, template, send);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"支付宝开卡表单同步异常 MallID={mallId} TemplateID={template?.RefID}");
                return new ResponseModel { Code = -1, Message = $"支付宝开卡表单同步失败：{ex.Message}" };
            }
        }

        private static async Task<ResponseModel> SyncCoreAsync(long mallId, AliPayCRMConfig config, MemberCardConfigSNS template,
            Func<Mc.OPService.ContractModel.Ali.AliRequest, Task<ResponseModel>> send)
        {
            try
            {
                var required = new List<string> { "OPEN_FORM_FIELD_MOBILE" };
                var optional = new List<string>();
                var fields = config.AliPayOpenCardFieldList ?? new List<AliPayOpenCardFieldConfig>();
                foreach (var item in fields.Where(t => t != null && t.IsOpenCard))
                {
                    var name = FieldName(item.Field);
                    if (name == null || name == "OPEN_FORM_FIELD_MOBILE") continue;
                    if (item.IsMust && !required.Contains(name)) required.Add(name);
                    else if (!item.IsMust && !optional.Contains(name)) optional.Add(name);
                }
                optional.RemoveAll(required.Contains);

                var request = new Mc.OPService.ContractModel.Ali.AliRequest
                {
                    MallID = mallId,
                    BizContent = JsonConvert.SerializeObject(new
                    {
                        template_id = template.RefID,
                        fields = new
                        {
                            required = JsonConvert.SerializeObject(new { common_fields = required }),
                            optional = JsonConvert.SerializeObject(new { common_fields = optional })
                        }
                    })
                };
                var response = await send(request);
                if (response == null || response.Code != 1)
                {
                    return Failure(mallId, template, response?.Message ?? "支付宝开卡表单同步失败");
                }
                return new ResponseModel();
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"支付宝开卡表单同步异常 MallID={mallId} TemplateID={template?.RefID}");
                return new ResponseModel { Code = -1, Message = $"支付宝开卡表单同步失败：{ex.Message}" };
            }
        }

        private static ResponseModel Failure(long mallId, MemberCardConfigSNS template, string reason)
        {
            Logger.Error($"支付宝开卡表单同步失败 MallID={mallId} TemplateID={template?.RefID} Error={reason}");
            return new ResponseModel { Code = -1, Message = string.IsNullOrWhiteSpace(reason) ? "支付宝开卡表单同步失败" : reason };
        }

        private static string FieldName(AliPayOpenCardField field) => field switch
        {
            AliPayOpenCardField.Mobile => "OPEN_FORM_FIELD_MOBILE",
            AliPayOpenCardField.Gender => "OPEN_FORM_FIELD_GENDER",
            AliPayOpenCardField.UserName => "OPEN_FORM_FIELD_NAME",
            AliPayOpenCardField.Birthday => "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR",
            AliPayOpenCardField.IDNum => "OPEN_FORM_FIELD_IDCARD",
            AliPayOpenCardField.Email => "OPEN_FORM_FIELD_EMAIL",
            AliPayOpenCardField.Address => "OPEN_FORM_FIELD_ADDRESS",
            _ => null
        };
    }
}
