using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 支付宝项目级会员卡模板
    /// </summary>
    public static class AliPayProjectTemplateService
    {
        /// <summary>
        /// 保存项目级会员卡模板
        /// </summary>
        public static async Task<SaveAliPayProjectTemplateResponse> SaveProjectTemplate(SaveAliPayProjectTemplateRequest request)
        {
            return await SaveProjectTemplate(request,
                mallId => RepositoryContainer.Resolve<AliPayCRMConfigRepo>()
                    .GetAsync(t => t.MallID == mallId, readPreference: ReadPreference.PrimaryPreferred),
                AliPayProjectTemplateSaver.SaveAsync);
        }

        public static async Task<SaveAliPayProjectTemplateResponse> SaveProjectTemplate(SaveAliPayProjectTemplateRequest request,
            Func<long, Task<AliPayCRMConfig>> loadConfig, Func<long, AliPayCRMConfig, Task<string>> saveTemplate)
        {
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.UnifiedBackgroundImage))
            {
                return new SaveAliPayProjectTemplateResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }

            var storedConfig = await loadConfig(request.MallID);
            if (storedConfig != null && !AliPayCardRules.IsNewUi(storedConfig.CardVersion, storedConfig.UpgradeStatus))
            {
                return new SaveAliPayProjectTemplateResponse
                {
                    Code = CodeEnum.Error.GetValue(),
                    Message = "当前商场未启用3.1会员卡"
                };
            }

            if (storedConfig != null && AliPayCardRules.IsSaveBlocked(storedConfig.UpgradeStatus))
            {
                return new SaveAliPayProjectTemplateResponse
                {
                    Code = CodeEnum.Error.GetValue(),
                    Message = "升级进行中，暂不能保存模板"
                };
            }

            var config = new AliPayCRMConfig
            {
                MallID = request.MallID,
                UnifiedBackgroundImage = request.UnifiedBackgroundImage,
                CardNoShowWays = request.CardNoShowWays,
                IsDiyCardTitile = request.IsDiyCardTitile,
                DiyCardTitle = request.DiyCardTitle,
                IsShowInfoBar = request.IsShowInfoBar,
                InfoShowContent = request.InfoShowContent,
                SysFunctionResList = MapFunctions(request.SysFunctionResList),
                SysFunctionResActionList = MapFunctions(request.SysFunctionResActionList),
                ID = storedConfig?.ID ?? 0,
                CardVersion = storedConfig?.CardVersion ?? (int)AliPayCardVersion.V3_0,
                UpgradeStatus = storedConfig?.UpgradeStatus ?? (int)AliPayCardUpgradeStatus.None,
                UpgradeTaskID = storedConfig?.UpgradeTaskID ?? 0,
                UpgradeLeaseVersion = storedConfig?.UpgradeLeaseVersion ?? 0,
                UploadedBackgroundImageUrl = storedConfig?.UploadedBackgroundImageUrl,
                UploadedBackgroundImageId = storedConfig?.UploadedBackgroundImageId,
                UploadedBackgroundImageHash = storedConfig?.UploadedBackgroundImageHash,
                UploadedBackgroundImageTime = storedConfig?.UploadedBackgroundImageTime,
                UploadedLogoImageUrl = storedConfig?.UploadedLogoImageUrl,
                UploadedLogoImageId = storedConfig?.UploadedLogoImageId,
                UploadedLogoImageHash = storedConfig?.UploadedLogoImageHash,
                UploadedLogoImageTime = storedConfig?.UploadedLogoImageTime
            };

            var error = await saveTemplate(request.MallID, config);
            var res = new SaveAliPayProjectTemplateResponse();
            if (error != null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = error;
            }

            return res;
        }

        private static List<SysFunctionRes> MapFunctions(List<SysFunctionResModel> models)
        {
            if (models == null)
            {
                return null;
            }

            return models.Select(t => new SysFunctionRes
            {
                ID = t.ID,
                SysfunctionResID = t.SysfunctionResID,
                Name = t.Name,
                ResDesc = t.ResDesc
            }).ToList();
        }
    }
}
