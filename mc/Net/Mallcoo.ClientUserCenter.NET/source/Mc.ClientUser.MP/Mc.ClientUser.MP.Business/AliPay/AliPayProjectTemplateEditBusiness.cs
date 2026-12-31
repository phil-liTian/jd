using System;
using System.Threading.Tasks;
using Mc.ClientUser.Repository.AliPay;
using Mc.Mall.Enum;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public class AliPayProjectTemplateEditRequest
    {
        public long MallID { get; set; }
        public long MemberCardConfigSNSID { get; set; }
        public string ExpectedTemplateID { get; set; }
        public string TemplateID { get; set; }
        public long UpgradeTaskID { get; set; }
    }

    public class AliPayProjectTemplateEditBusiness
    {
        private readonly IAliPayProjectTemplateEditStore store;
        public AliPayProjectTemplateEditBusiness(IAliPayProjectTemplateEditStore store) => this.store = store;

        public async Task<string> SaveAsync(AliPayProjectTemplateEditRequest request, long operatorId, string operatorName)
        {
            const string changed = "配置或模板ID已变化，请刷新后重试";
            if (request == null || request.MallID <= 0 || request.MemberCardConfigSNSID < 0
                || request.UpgradeTaskID < 0 || operatorId <= 0) return "参数错误";
            var templateId = request.TemplateID?.Trim();
            if (string.IsNullOrWhiteSpace(templateId) || templateId.Length > 256) return "请填写有效的3.1模板ID（最多256字符）";
            foreach (var character in templateId)
                if (char.IsWhiteSpace(character) || char.IsControl(character)) return "模板ID不能包含空白或控制字符";
            var config = await store.GetConfigAsync(request.MallID);
            if (config == null) return "请先保存开卡配置";
            if (config.MallID != request.MallID || config.UpgradeTaskID != request.UpgradeTaskID) return changed;
            var task = config.UpgradeTaskID == 0 ? null : await store.GetTaskAsync(config.UpgradeTaskID);
            var error = AliPayProjectTemplateEditRules.ValidateState(config, task, DateTime.Now);
            if (error != null) return error;
            string token = null;
            try
            {
                if (AliPayProjectTemplateEditRules.IsPreparation(config))
                {
                    token = Guid.NewGuid().ToString("N");
                    task = await store.AcquireControlAsync(config.UpgradeTaskID, token);
                    if (task == null) { token = null; return "任务正在调度中，请稍后重试"; }
                    config = await store.GetConfigAsync(request.MallID);
                    if (config == null || config.MallID != request.MallID || config.UpgradeTaskID != request.UpgradeTaskID) return changed;
                    error = AliPayProjectTemplateEditRules.ValidateState(config, task, DateTime.Now);
                    if (error != null || !AliPayProjectTemplateEditRules.IsPreparation(config)) return error ?? changed;
                }
                var templates = await store.GetTemplatesAsync(request.MallID);
                if (templates == null || templates.Count > 1) return "项目模板关联异常，请先核对重复记录";
                var template = templates.Count == 0 ? null : templates[0];
                if (template != null && (template.MallID != request.MallID || template.SNSType != SNSType.AliPay
                    || template.CardVersion != 31 || template.MemberCardConfigID != 0 || template.IsDeleted)) return changed;
                if ((template?.ID ?? 0) != request.MemberCardConfigSNSID
                    || (template?.RefID ?? "") != (request.ExpectedTemplateID ?? "")) return changed;
                return await store.SaveAsync(config, task, template, templateId, token, operatorId, operatorName)
                    ? null : changed;
            }
            finally
            {
                if (token != null) await store.ReleaseControlAsync(request.UpgradeTaskID, token);
            }
        }
    }
}
