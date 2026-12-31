using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Enum;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using System.Collections.Concurrent;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public partial class AliPayController
    {
        private static readonly ConcurrentDictionary<long, SemaphoreSlim> ImageUploadGates = new();
        private static readonly Raven.Rpc.HttpProtocol.RpcHttpClient AliPayConfigClient =
            new(WebConfig.SiteDomain_UserCenterSevice, timeout: 30000);

        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        public async Task<JsonResult> UploadAliPayTemplateImages(long mallId, string backgroundUrl)
        {
            if (mallId <= 0 || !CheckLoginUtil.CheckCurrentUserHasMallPermission(mallId, Identity.CMSUser))
                return Json(new { success = false, err = "没有权限" });
            try
            {
                var result = await PrepareTemplateImagesAsync(mallId, backgroundUrl);
                if (result.Error != null) return Json(new { success = false, err = result.Error });
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        backgroundUrl = result.Config.UploadedBackgroundImageUrl,
                        backgroundImageId = result.Config.UploadedBackgroundImageId
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝图片预上传失败。MallID=" + mallId + " " + ex);
                return Json(new { success = false, err = "支付宝图片上传失败，请重新选择图片重试" });
            }
        }

        private async Task<(AliPayCRMConfig Config, string Error)> PrepareTemplateImagesAsync(long mallId, string backgroundUrl)
        {
            var gate = ImageUploadGates.GetOrAdd(mallId, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                var config = await LoadConfigForSaveAsync(mallId, 0) ?? new AliPayCRMConfig
                {
                    MallID = mallId, CardVersion = (int)AliPayCardVersion.V3_1,
                    UpgradeStatus = (int)AliPayCardUpgradeStatus.None,
                    CreatorID = Identity.CMSUser.ID, Creator = Identity.CMSUser.Name,
                    CreateTime = DateTime.Now, UpdateTime = DateTime.Now
                };
                if (!AliPayCardRules.IsNewUi(config.CardVersion, config.UpgradeStatus)) return (config, "当前商场未启用3.1会员卡");
                if (AliPayCardRules.IsSaveBlocked(config.UpgradeStatus)) return (config, "升级处理中，暂不能上传图片");
                var mall = await RepositoryContainer.Resolve<MallRepo>().GetAsync(t => t.ID == mallId);
                if (mall == null || string.IsNullOrWhiteSpace(mall.Logo)) return (config, "请先配置商场 Logo");
                var logoUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo, 500, 1, PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
                return await AliPayTemplateImageBusiness.PrepareAsync(config, async isLogo =>
                {
                    var cached = new AliPayTemplateImageUpload
                    {
                        SourceUrl = isLogo ? config.UploadedLogoImageUrl : config.UploadedBackgroundImageUrl,
                        ImageId = isLogo ? config.UploadedLogoImageId : config.UploadedBackgroundImageId,
                        ContentHash = isLogo ? config.UploadedLogoImageHash : config.UploadedBackgroundImageHash,
                        UploadedAt = (isLogo ? config.UploadedLogoImageTime : config.UploadedBackgroundImageTime) ?? default
                    };
                    var image = await AliPayTemplateImageUploader.ResolveAsync(isLogo ? logoUrl : backgroundUrl, isLogo,
                        WebConfig.DynamicImagePath, cached, AliPayTemplateImageUploader.DownloadAsync,
                        url => UploadTemplateImageAsync(mallId, url));
                    return (image.SourceUrl, image.ImageId, image.ContentHash, image.UploadedAt, image.Error);
                },
                    uploaded => PersistTemplateImagesAsync(config, uploaded));
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<string> PersistTemplateImagesAsync(AliPayCRMConfig expected, AliPayCRMConfig uploaded)
        {
            const string changed = "配置状态已变化，请重新选择图片重试";
            if (expected.ID == 0)
            {
                await aliPayCRMConfigRepo.CreateIncIDAsync(uploaded);
                try
                {
                    await aliPayCRMConfigRepo.UpdateOneAsync(t => t.MallID == uploaded.MallID,
                    Builders<AliPayCRMConfig>.Update
                        .SetOnInsert(t => t.ID, uploaded.ID)
                        .SetOnInsert(t => t.MallID, uploaded.MallID)
                        .SetOnInsert(t => t.CardVersion, uploaded.CardVersion)
                        .SetOnInsert(t => t.UpgradeStatus, uploaded.UpgradeStatus)
                        .SetOnInsert(t => t.CreatorID, uploaded.CreatorID)
                        .SetOnInsert(t => t.Creator, uploaded.Creator)
                        .SetOnInsert(t => t.CreateTime, uploaded.CreateTime)
                        .SetOnInsert(t => t.UpdateTime, uploaded.UpdateTime)
                        .SetOnInsert(t => t.UploadedBackgroundImageUrl, uploaded.UploadedBackgroundImageUrl)
                        .SetOnInsert(t => t.UploadedBackgroundImageId, uploaded.UploadedBackgroundImageId)
                        .SetOnInsert(t => t.UploadedBackgroundImageHash, uploaded.UploadedBackgroundImageHash)
                        .SetOnInsert(t => t.UploadedBackgroundImageTime, uploaded.UploadedBackgroundImageTime)
                        .SetOnInsert(t => t.UploadedLogoImageUrl, uploaded.UploadedLogoImageUrl)
                        .SetOnInsert(t => t.UploadedLogoImageId, uploaded.UploadedLogoImageId)
                        .SetOnInsert(t => t.UploadedLogoImageHash, uploaded.UploadedLogoImageHash)
                        .SetOnInsert(t => t.UploadedLogoImageTime, uploaded.UploadedLogoImageTime), isUpsert: true);
                }
                catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
                {
                    System.Diagnostics.Trace.WriteLine("支付宝图片预上传遇到并发配置创建，重读配置。MallID=" + uploaded.MallID);
                }
                var current = await LoadConfigForSaveAsync(uploaded.MallID, 0);
                if (current == null) return changed;
                if (current.ID == uploaded.ID) return null;
                if (AliPayCardRules.IsNewUi(current.CardVersion, current.UpgradeStatus)
                    && !AliPayCardRules.IsSaveBlocked(current.UpgradeStatus)
                    && current.UploadedBackgroundImageUrl == uploaded.UploadedBackgroundImageUrl
                    && current.UploadedBackgroundImageHash == uploaded.UploadedBackgroundImageHash
                    && !string.IsNullOrWhiteSpace(current.UploadedBackgroundImageId)
                    && current.UploadedLogoImageUrl == uploaded.UploadedLogoImageUrl
                    && current.UploadedLogoImageHash == uploaded.UploadedLogoImageHash
                    && !string.IsNullOrWhiteSpace(current.UploadedLogoImageId))
                {
                    uploaded.ID = current.ID;
                    AliPayTemplateImageBusiness.CopyUploads(current, uploaded);
                    return null;
                }
                return changed;
            }
            return await aliPayCRMConfigRepo.SaveUploadedImagesAsync(expected, uploaded) ? null : changed;
        }

        private static async Task<(string ImageId, string Error)> UploadTemplateImageAsync(long mallId, string imageUrl)
        {
            var result = await Mc.OPService.Client.APIClient.GetInstance.ImageUploadAsync(new Mc.OPService.ContractModel.Ali.AliImageUploadRequest
            {
                MallID = mallId, ImageUrl = imageUrl, ImageName = "", ImageType = ""
            });
            return result != null && result.Code == Mc.OPService.Code.CodeEnum.Success && !string.IsNullOrWhiteSpace(result.Data?.ImageID)
                ? (result.Data.ImageID, null)
                : (null, string.IsNullOrWhiteSpace(result?.Message) ? "支付宝图片上传失败" : result.Message);
        }

        private static Task<ResponseModel> NotifyAliPayConfigAsync(MemberCardConfigNotifyRequest request) =>
            AliPayConfigClient.PostAsync<MemberCardConfigNotifyRequest, ResponseModel>("MemberCardConfig/MemberCardConfigNotify", request);
    }
}
