using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public static class AliPayConfigSaveBusiness
    {
        public static async Task<(AliPayCRMConfig Config, string Error)> ResolveAsync(
            AliPayCRMConfig model, Func<long, long, Task<AliPayCRMConfig>> load)
        {
            var existing = await load(model.MallID, model.ID);
            if ((model.ID > 0 && existing == null)
                || (existing != null && (existing.MallID != model.MallID || existing.ID <= 0
                    || (model.ID > 0 && model.ID != existing.ID))))
            {
                return (null, "配置不存在，请刷新页面后重试");
            }
            if (existing != null && AliPayCardRules.IsSaveBlocked(existing.UpgradeStatus))
            {
                return (null, "升级处理中，暂不能保存");
            }
            if (existing != null) model.ID = existing.ID;
            else
            {
                model.CardVersion = (int)AliPayCardVersion.V3_1;
                model.UpgradeStatus = (int)AliPayCardUpgradeStatus.None;
            }
            return (existing, null);
        }

        public static async Task<string> SaveAsync(AliPayCRMConfig config, int tab,
            SaveAliPayProjectTemplateRequest template, Func<Task<string>> persist,
            Func<MemberCardConfigNotifyRequest, Task<ResponseModel>> notify, bool isThirdCRM = false)
        {
            if (tab == 2 && AliPayCardRules.IsNewUi(config.CardVersion, config.UpgradeStatus))
            {
                var templateError = await NotifyAsync(notify, new MemberCardConfigNotifyRequest
                {
                    MallID = config.MallID, Act = 2, AliPayConfigType = 2, AliPayProjectTemplate = template
                });
                if (templateError != null) return templateError;
            }
            AliPayAdvancedConfigRules.ApplyForSave(config, isThirdCRM);
            var writeError = await persist();
            if (writeError != null) return writeError;
            if (AliPayCardRules.IsNewUi(config.CardVersion, config.UpgradeStatus)
                && !AliPayCardRules.IsSaveBlocked(config.UpgradeStatus))
            {
                var formError = await NotifyAsync(notify, new MemberCardConfigNotifyRequest
                {
                    MallID = config.MallID, Act = 2, AliPayConfigType = 1
                });
                if (formError != null) return "配置已保存，但开卡表单同步失败：" + formError;
            }
            return null;
        }

        private static async Task<string> NotifyAsync(Func<MemberCardConfigNotifyRequest, Task<ResponseModel>> notify,
            MemberCardConfigNotifyRequest request)
        {
            try
            {
                var response = await notify(request);
                return response != null && response.Code == 1 ? null
                    : string.IsNullOrWhiteSpace(response?.Message) ? "支付宝配置同步失败，请重新保存后重试" : response.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝配置同步失败。MallID=" + request.MallID + " " + ex);
                return string.IsNullOrWhiteSpace(ex.Message) ? "支付宝配置同步失败，请重新保存后重试" : ex.Message;
            }
        }

        public static AliPayCRMConfig MergeCardDetailFields(AliPayCRMConfig target, AliPayCRMConfig model,
            bool isNewCardUi, List<SysFunctionRes> sysList, List<SysFunctionRes> sysActionList,
            List<SysFunctionResPrivilege> sysPrivilegeList)
        {
            target.CardNoShowWays = model.CardNoShowWays;
            target.IsShowInfoBar = model.IsShowInfoBar;
            target.InfoShowContent = model.InfoShowContent;
            target.SysFunctionResList = sysList;
            target.SysFunctionResActionList = sysActionList;
            target.SysFunctionResPrivilegeList = sysPrivilegeList;
            target.IsDiyCardTitile = model.IsDiyCardTitile;
            target.DiyCardTitle = model.DiyCardTitle;
            if (isNewCardUi)
            {
                target.UnifiedBackgroundImage = model.UnifiedBackgroundImage;
                AliPayTemplateImageBusiness.CopyUploads(model, target);
            }
            return target;
        }

        public static AliPayCRMConfig CreateOpenCardConfig(AliPayCRMConfig model)
            => MergeOpenCardFields(new AliPayCRMConfig
            {
                MallID = model.MallID,
                CardVersion = (int)AliPayCardVersion.V3_1,
                UpgradeStatus = (int)AliPayCardUpgradeStatus.None
            }, model);

        public static AliPayCRMConfig MergeOpenCardFields(AliPayCRMConfig target, AliPayCRMConfig model)
        {
            target.KouBeiOpenCardRedirect = model.KouBeiOpenCardRedirect;
            target.RedirectUrl = model.RedirectUrl;
            target.CloudMallOpenCardRedirect = model.CloudMallOpenCardRedirect;
            target.CloudMallRedirectUrl = model.CloudMallRedirectUrl;
            target.AliPayOpenCardFieldList = model.AliPayOpenCardFieldList;
            return target;
        }
    }
}
