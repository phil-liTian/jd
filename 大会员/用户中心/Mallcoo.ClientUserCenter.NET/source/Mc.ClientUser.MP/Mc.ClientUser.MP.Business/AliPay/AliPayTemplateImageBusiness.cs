using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public static class AliPayTemplateImageBusiness
    {
        public static async Task<(AliPayCRMConfig Config, string Error)> PrepareAsync(AliPayCRMConfig config,
            Func<bool, Task<(string SourceUrl, string ImageId, string ContentHash, DateTime UploadedAt, string Error)>> resolve,
            Func<AliPayCRMConfig, Task<string>> persist)
        {
            if (config == null || !AliPayCardRules.IsNewUi(config.CardVersion, config.UpgradeStatus))
                return (config, "当前商场未启用3.1会员卡");
            if (AliPayCardRules.IsSaveBlocked(config.UpgradeStatus)) return (config, "升级处理中，暂不能上传图片");

            var backgroundTask = resolve(false);
            var logoTask = resolve(true);
            await Task.WhenAll(backgroundTask, logoTask);
            var background = await backgroundTask;
            var logo = await logoTask;
            var prepared = JsonConvert.DeserializeObject<AliPayCRMConfig>(JsonConvert.SerializeObject(config));
            var changed = false;
            if (background.Error == null)
            {
                changed = config.UploadedBackgroundImageUrl != background.SourceUrl
                    || config.UploadedBackgroundImageId != background.ImageId
                    || config.UploadedBackgroundImageHash != background.ContentHash;
                prepared.UploadedBackgroundImageUrl = background.SourceUrl;
                prepared.UploadedBackgroundImageId = background.ImageId;
                prepared.UploadedBackgroundImageHash = background.ContentHash;
                prepared.UploadedBackgroundImageTime = background.UploadedAt;
            }
            if (logo.Error == null)
            {
                changed |= config.UploadedLogoImageUrl != logo.SourceUrl || config.UploadedLogoImageId != logo.ImageId
                    || config.UploadedLogoImageHash != logo.ContentHash;
                prepared.UploadedLogoImageUrl = logo.SourceUrl;
                prepared.UploadedLogoImageId = logo.ImageId;
                prepared.UploadedLogoImageHash = logo.ContentHash;
                prepared.UploadedLogoImageTime = logo.UploadedAt;
            }
            if (changed)
            {
                var writeError = await persist(prepared);
                if (writeError != null) return (prepared, writeError);
            }
            return (prepared, background.Error ?? logo.Error);
        }

        public static void CopyUploads(AliPayCRMConfig source, AliPayCRMConfig target)
        {
            target.UploadedBackgroundImageUrl = source.UploadedBackgroundImageUrl;
            target.UploadedBackgroundImageId = source.UploadedBackgroundImageId;
            target.UploadedBackgroundImageHash = source.UploadedBackgroundImageHash;
            target.UploadedBackgroundImageTime = source.UploadedBackgroundImageTime;
            target.UploadedLogoImageUrl = source.UploadedLogoImageUrl;
            target.UploadedLogoImageId = source.UploadedLogoImageId;
            target.UploadedLogoImageHash = source.UploadedLogoImageHash;
            target.UploadedLogoImageTime = source.UploadedLogoImageTime;
        }
    }
}
