using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Enum;
using Mc.Web.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class AliPayProjectTemplateSaver
    {
        private static readonly ConcurrentDictionary<long, SemaphoreSlim> MallGates = new ConcurrentDictionary<long, SemaphoreSlim>();
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        public static async Task<string> SaveAsync(long mallId, AliPayCRMConfig config)
        {
            var gate = MallGates.GetOrAdd(mallId, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                return await SaveCoreAsync(mallId, config);
            }
            finally
            {
                gate.Release();
            }
        }

        private static async Task<string> SaveCoreAsync(long mallId, AliPayCRMConfig config)
        {
            var mallRepo = RepositoryContainer.Resolve<MallRepo>();
            var mall = await mallRepo.GetAsync(t => t.ID == mallId);
            if (mall == null || string.IsNullOrWhiteSpace(mall.Name))
            {
                return "未找到商场名称";
            }

            var logoUrl = ImageUtility.GetPhotoByUrl(mall.Logo, 500, 1, PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
            var imageBaseUrl = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
            var canonicalLogoUrl = AliPayTemplateImageUploader.GetSourceUrl(logoUrl, imageBaseUrl);
            var hasBackground = CanReuseImage(AliPayTemplateImageUploader.GetSourceUrl(config.UnifiedBackgroundImage, imageBaseUrl), AliPayTemplateImageUploader.GetSourceUrl(config.UploadedBackgroundImageUrl, imageBaseUrl),
                config.UploadedBackgroundImageId, config.UploadedBackgroundImageHash);
            var hasLogo = CanReuseImage(canonicalLogoUrl, AliPayTemplateImageUploader.GetSourceUrl(config.UploadedLogoImageUrl, imageBaseUrl),
                config.UploadedLogoImageId, config.UploadedLogoImageHash);
            var expected = hasBackground && hasLogo ? null : await LoadImageSnapshotAsync(mallId);
            var images = await ResolveImagesAsync(config, logoUrl, imageBaseUrl, DownloadAsync,
                url => UploadImageAsync(mallId, url));
            await PersistImageSnapshotsAsync(mallId, expected, config, images.Background, images.Logo,
                (snapshot, uploaded) => RepositoryContainer.Resolve<AliPayCRMConfigRepo>().SaveUploadedImagesAsync(snapshot, uploaded), imageBaseUrl);
            if (images.Background.Error != null)
            {
                return images.Background.Error;
            }
            if (images.Logo.Error != null)
            {
                return images.Logo.Error;
            }

            var snsRepo = RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            var project = await snsRepo.GetAliPayProjectTemplateAsync(mallId);
            var exists = project != null && project.MemberCardConfigID == 0 && project.CardVersion == 31 && !string.IsNullOrWhiteSpace(project.RefID);

            var spiAppId = await ResolveSpiAppIdAsync(mallId);
            if (string.IsNullOrWhiteSpace(spiAppId))
            {
                return "未找到支付宝会员卡SPI服务商应用";
            }

            var hasMiniAppLinks = config.SysFunctionResList?.Count > 0 || config.SysFunctionResActionList?.Count > 0;
            var miniAppId = hasMiniAppLinks ? await ResolveMiniAppIdAsync(mallId) : null;
           

            var cardRepo = RepositoryContainer.Resolve<MemberCardConfigRepo>();
            var cards = await cardRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal);
            var levels = new List<AliPayTemplateLevelInput>();
            if (cards != null)
            {
                foreach (var card in cards)
                {
                    levels.Add(new AliPayTemplateLevelInput
                    {
                        Level = card.Title,
                        LevelShowName = card.Title,
                        LevelDesc = card.Title
                    });
                }
            }

            var cardShowName = config.IsDiyCardTitile ? config.DiyCardTitle : mall.Name;
            string bizContent;
            try
            {
                bizContent = AliPayTemplateBizContentBuilder.Build(new AliPayTemplateBuildInput
                {
                    IsCreate = !exists,
                    TemplateId = exists ? project.RefID : null,
                    SpiAppId = spiAppId,
                    BrandName = mall.Name,
                    CardShowName = cardShowName,
                    BackgroundId = images.Background.ImageId,
                    LogoId = images.Logo.ImageId,
                    WriteOffType = config.CardNoShowWays == 2 ? "barcode" : "qrcode",
                    Levels = levels,
                    ColumnInfoList = BuildColumns(mallId, config, miniAppId),
                    CardActionList = BuildActions(mallId, config, miniAppId)
                });
            }
            catch (ArgumentException ex)
            {
                return ex.Message;
            }

            var ali = new OPService.ContractModel.Ali.AliRequest { BizContent = bizContent, MallID = mallId };
            var result = exists
                ? Mc.OPService.Client.APIClient.GetInstance.CardTemplateModify(ali)
                : Mc.OPService.Client.APIClient.GetInstance.CardTemplateCreate(ali);
            if (result == null || result.Code != OPService.Code.CodeEnum.Success || string.IsNullOrWhiteSpace(result.Data))
            {
                return string.IsNullOrWhiteSpace(result?.Message) ? "支付宝模板保存失败" : result.Message;
            }

            if (!exists)
            {
                var error = await InsertProjectAsync(snsRepo, mallId, result.Data);
                if (error != null)
                {
                    return error;
                }
            }

            return null;
        }

        private static async Task<string> InsertProjectAsync(MemberCardConfigSNSRepo snsRepo, long mallId, string templateId)
        {
            try
            {
                await snsRepo.InsertAsync(new MemberCardConfigSNS
                {
                    MallID = mallId,
                    MemberCardConfigID = 0,
                    SNSType = SNSType.AliPay,
                    CardVersion = 31,
                    IsDeleted = false,
                    RefID = templateId,
                    CreateTime = DateTime.Now
                });
                return null;
            }
            catch (Exception ex)
            {
                var again = await snsRepo.GetAliPayProjectTemplateAsync(mallId);
                if (again != null && again.MemberCardConfigID == 0 && again.CardVersion == 31 && !string.IsNullOrWhiteSpace(again.RefID))
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogError(ex, "支付宝项目级模板已存在，改为下次修改。MallID=" + mallId);
                    return null;
                }
                Mc.ClientUser.Util.Loger.GetInstance.LogError(ex, "支付宝项目级模板写入失败。MallID=" + mallId);
                return "模板已在支付宝创建，本地记录写入失败，请再次保存";
            }
        }

        private static bool CanReuseImage(string sourceUrl, string uploadedUrl, string imageId, string hash)
            => !string.IsNullOrWhiteSpace(sourceUrl) && string.Equals(sourceUrl, uploadedUrl, StringComparison.Ordinal)
                && !string.IsNullOrWhiteSpace(imageId) && !string.IsNullOrWhiteSpace(hash);

        private static async Task<(AliPayTemplateImageUpload Background, AliPayTemplateImageUpload Logo)> ResolveImagesAsync(
            AliPayCRMConfig config, string logoUrl, string imageBaseUrl, Func<string, Task<byte[]>> download,
            Func<string, Task<(string ImageId, string Error)>> upload)
        {
            var background = ResolveImageAsync(config.UnifiedBackgroundImage,
                AliPayTemplateImageUploader.GetSourceUrl(config.UnifiedBackgroundImage, imageBaseUrl), false,
                AliPayTemplateImageUploader.GetSourceUrl(config.UploadedBackgroundImageUrl, imageBaseUrl), config.UploadedBackgroundImageId, config.UploadedBackgroundImageHash,
                config.UploadedBackgroundImageTime, download, upload);
            var logo = ResolveImageAsync(logoUrl, AliPayTemplateImageUploader.GetSourceUrl(logoUrl, imageBaseUrl), true,
                AliPayTemplateImageUploader.GetSourceUrl(config.UploadedLogoImageUrl, imageBaseUrl), config.UploadedLogoImageId, config.UploadedLogoImageHash,
                config.UploadedLogoImageTime, download, upload);
            await Task.WhenAll(background, logo);
            return (await background, await logo);
        }

        private static async Task<AliPayTemplateImageUpload> ResolveImageAsync(string imageUrl, string sourceUrl, bool isLogo,
            string uploadedUrl, string imageId, string hash, DateTime? uploadedAt, Func<string, Task<byte[]>> download,
            Func<string, Task<(string ImageId, string Error)>> upload)
        {
            var result = new AliPayTemplateImageUpload { SourceUrl = sourceUrl };
            if (CanReuseImage(sourceUrl, uploadedUrl, imageId, hash))
            {
                result.ImageId = imageId;
                result.ContentHash = hash;
                result.UploadedAt = uploadedAt ?? default;
                return result;
            }

            try
            {
                imageUrl = sourceUrl ?? imageUrl;
                byte[] bytes = null;
                if (!isLogo)
                {
                    bytes = await download(imageUrl);
                    result.Error = AliPayImageChecker.Validate(bytes);
                    if (result.Error != null) return result;
                }
                var uploaded = await upload(imageUrl);
                result.Error = uploaded.Error;
                if (result.Error == null && string.IsNullOrWhiteSpace(uploaded.ImageId)) result.Error = "图片上传失败";
                if (result.Error != null) return result;
                result.ImageId = uploaded.ImageId;
                result.UploadedAt = DateTime.Now;
                if (isLogo && sourceUrl != null)
                {
                    try
                    {
                        bytes = await download(sourceUrl);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("支付宝 Logo 上传成功，图片摘要获取失败。SourceUrl=" + sourceUrl + " " + ex);
                    }
                }
                if (bytes?.Length > 0)
                {
                    using (var sha = SHA256.Create()) result.ContentHash = Convert.ToHexString(sha.ComputeHash(bytes));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝模板图片上传失败。SourceUrl=" + imageUrl + " " + ex);
                result.Error = "图片上传失败：" + ex.Message;
            }
            return result;
        }

        private static async Task<AliPayCRMConfig> LoadImageSnapshotAsync(long mallId)
        {
            try
            {
                return await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == mallId,
                    readPreference: ReadPreference.Primary);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝图片快照读取失败。MallID=" + mallId + " " + ex);
                return null;
            }
        }

        private static async Task PersistImageSnapshotsAsync(long mallId, AliPayCRMConfig expected, AliPayCRMConfig config,
            AliPayTemplateImageUpload background, AliPayTemplateImageUpload logo,
            Func<AliPayCRMConfig, AliPayCRMConfig, Task<bool>> save, string imageBaseUrl)
        {
            var uploaded = BuildUploadedImageSnapshot(mallId, expected, config, background, logo, imageBaseUrl);
            if (uploaded == null) return;
            try
            {
                if (!await save(expected, uploaded))
                    System.Diagnostics.Trace.TraceWarning("支付宝图片快照已变化，跳过回写。MallID=" + mallId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝图片上传成功，快照回写失败。MallID=" + mallId + " " + ex);
            }
        }

        private static AliPayCRMConfig BuildUploadedImageSnapshot(long mallId, AliPayCRMConfig expected, AliPayCRMConfig config,
            AliPayTemplateImageUpload background, AliPayTemplateImageUpload logo, string imageBaseUrl)
        {
            if (expected == null || expected.ID <= 0 || expected.MallID != mallId || config.MallID != mallId
                || expected.ID != config.ID || expected.CardVersion != config.CardVersion
                || expected.UpgradeStatus != config.UpgradeStatus || expected.UpgradeTaskID != config.UpgradeTaskID
                || expected.UpgradeLeaseVersion != config.UpgradeLeaseVersion
                || expected.UploadedBackgroundImageUrl != config.UploadedBackgroundImageUrl
                || expected.UploadedBackgroundImageId != config.UploadedBackgroundImageId
                || expected.UploadedBackgroundImageHash != config.UploadedBackgroundImageHash
                || expected.UploadedBackgroundImageTime != config.UploadedBackgroundImageTime
                || expected.UploadedLogoImageUrl != config.UploadedLogoImageUrl
                || expected.UploadedLogoImageId != config.UploadedLogoImageId
                || expected.UploadedLogoImageHash != config.UploadedLogoImageHash
                || expected.UploadedLogoImageTime != config.UploadedLogoImageTime) return null;

            var executing = expected.UpgradeStatus >= 20 && expected.UpgradeStatus <= 22 && expected.UpgradeTaskID > 0;
            if ((expected.CardVersion != 30 && expected.CardVersion != 31) || expected.UpgradeStatus == 90
                || !(executing || AliPayCardRules.IsNewUi(expected.CardVersion, expected.UpgradeStatus)
                    && !AliPayCardRules.IsSaveBlocked(expected.UpgradeStatus))) return null;

            var backgroundSource = AliPayTemplateImageUploader.GetSourceUrl(config.UnifiedBackgroundImage, imageBaseUrl);
            var saveBackground = background?.Error == null && background?.SourceUrl == backgroundSource
                && expected.UnifiedBackgroundImage == config.UnifiedBackgroundImage
                && CanReuseImage(background?.SourceUrl, background?.SourceUrl, background?.ImageId, background?.ContentHash)
                && !CanReuseImage(backgroundSource, AliPayTemplateImageUploader.GetSourceUrl(config.UploadedBackgroundImageUrl, imageBaseUrl),
                    config.UploadedBackgroundImageId, config.UploadedBackgroundImageHash);
            var saveLogo = logo?.Error == null
                && CanReuseImage(logo?.SourceUrl, AliPayTemplateImageUploader.GetSourceUrl(logo?.SourceUrl, imageBaseUrl), logo?.ImageId, logo?.ContentHash)
                && !CanReuseImage(logo.SourceUrl, AliPayTemplateImageUploader.GetSourceUrl(config.UploadedLogoImageUrl, imageBaseUrl), config.UploadedLogoImageId, config.UploadedLogoImageHash);
            if (!saveBackground && !saveLogo) return null;

            return new AliPayCRMConfig
            {
                ID = expected.ID, MallID = expected.MallID,
                UploadedBackgroundImageUrl = saveBackground ? background.SourceUrl : expected.UploadedBackgroundImageUrl,
                UploadedBackgroundImageId = saveBackground ? background.ImageId : expected.UploadedBackgroundImageId,
                UploadedBackgroundImageHash = saveBackground ? background.ContentHash : expected.UploadedBackgroundImageHash,
                UploadedBackgroundImageTime = saveBackground ? background.UploadedAt : expected.UploadedBackgroundImageTime,
                UploadedLogoImageUrl = saveLogo ? logo.SourceUrl : expected.UploadedLogoImageUrl,
                UploadedLogoImageId = saveLogo ? logo.ImageId : expected.UploadedLogoImageId,
                UploadedLogoImageHash = saveLogo ? logo.ContentHash : expected.UploadedLogoImageHash,
                UploadedLogoImageTime = saveLogo ? logo.UploadedAt : expected.UploadedLogoImageTime
            };
        }

        private static async Task<(string ImageId, string Error)> UploadImageAsync(long mallId, string imageUrl)
        {
            var uploaded = await Mc.OPService.Client.APIClient.GetInstance.ImageUploadAsync(new OPService.ContractModel.Ali.AliImageUploadRequest
            {
                ImageName = "",
                ImageType = "",
                MallID = mallId,
                ImageUrl = imageUrl
            });
            if (uploaded == null || uploaded.Code != OPService.Code.CodeEnum.Success || uploaded.Data == null || string.IsNullOrWhiteSpace(uploaded.Data.ImageID))
            {
                return (null, string.IsNullOrWhiteSpace(uploaded?.Message) ? "图片上传失败" : uploaded.Message);
            }
            return (uploaded.Data.ImageID, null);
        }

        private static async Task<string> ResolveSpiAppIdAsync(long mallId)
        {
            var appAuthRes = await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(new OPService.ContractModel.Ali.GetAppAuthListRequest
            {
                MallID = mallId,
                AppTypes = new List<OPService.Enum.AliAppBizType>
                {
                    OPService.Enum.AliAppBizType.MallGroupMemberCard,
                    OPService.Enum.AliAppBizType.MemberCard
                }
            });
            if (appAuthRes == null || appAuthRes.Code != OPService.Code.CodeEnum.Success || appAuthRes.Data == null)
            {
                var reason = appAuthRes == null ? "OP服务无响应"
                    : !string.IsNullOrWhiteSpace(appAuthRes.Message) ? appAuthRes.Message
                    : appAuthRes.Code != OPService.Code.CodeEnum.Success ? $"OP返回错误码：{appAuthRes.Code}" : "OP响应数据为空";
                throw new InvalidOperationException("查询支付宝会员卡应用失败：" + reason);
            }
            var auth = AliPayCardScope.SelectAuthorization(appAuthRes.Data);
            return string.IsNullOrWhiteSpace(auth?.ISVAppID) ? null : auth.ISVAppID;
        }

        private static async Task<byte[]> DownloadAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }
            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            using (var response = await Http.SendAsync(request))
            {
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }
                return await response.Content.ReadAsByteArrayAsync();
            }
        }

        private static async Task<string> ResolveMiniAppIdAsync(long mallId)
        {
            var response = await Mc.OPService.Client.APIClient.GetInstance.GetAppIDAsync(new OPService.ContractModel.GetAppIdRequest
            {
                MallID = mallId,
                PlatForm = OPService.Enum.PlatForm.Ali,
                AppType = OPService.Enum.AliAppBizType.Mini
            });
            if (response == null || response.Code != OPService.Code.CodeEnum.Success)
            {
                return "";
                //throw new InvalidOperationException("查询支付宝小程序应用失败：" +
                    //(string.IsNullOrWhiteSpace(response?.Message) ? "OP服务无有效响应" : response.Message));
            }
            return response.Data;
        }

        private static string BuildMiniAppPage(string url)
        {
            url = url ?? "";
            return "v/index/index?url=" + Uri.EscapeDataString(url.StartsWith("//") ? "http:" + url : url);
        }

        private static List<object> BuildColumns(long mallId, AliPayCRMConfig config, string miniAppId)
        {
            var columns = new List<object>();
            if (config.IsShowInfoBar && config.InfoShowContent != null)
            {
                if (config.InfoShowContent.Contains(2))
                {
                    columns.Add(new { code = "POINT", title = "积分", operate_type = "staticinfo" });
                }
                if (config.InfoShowContent.Contains(1))
                {
                    columns.Add(new { code = "LEVEL", title = "等级", operate_type = "staticinfo" });
                }
            }
            AppendWebColumns(columns, mallId, config.SysFunctionResList, miniAppId);
            return columns;
        }

        private static List<object> BuildActions(long mallId, AliPayCRMConfig config, string miniAppId)
        {
            var actions = new List<object>();
            if (config.SysFunctionResActionList == null || config.SysFunctionResActionList.Count == 0)
            {
                return actions;
            }
            var ids = config.SysFunctionResActionList.Select(t => t.SysfunctionResID).ToList();
            var resUrl = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest { SysfunctionResIDList = ids, MallID = mallId });
            if (resUrl.Code != 1 || resUrl.Data == null)
            {
                return actions;
            }
            for (var i = 0; i < config.SysFunctionResActionList.Count && i < resUrl.Data.Count; i++)
            {
                var url = resUrl.Data[i].Url ?? "";
                if (resUrl.Data[i].CmsType == CmsType.CustomUrl|| string.IsNullOrWhiteSpace(miniAppId))
                {
                    actions.Add(new
                    {
                        code = config.SysFunctionResActionList[i].Name,
                        text = config.SysFunctionResActionList[i].Name,
                        url_type = "miniAppUrl",
                        mini_app_url = new
                        {
                            mini_app_id = miniAppId,
                            mini_page_param = resUrl.Data[i].Url.StartsWith("//") ? ("http:" + resUrl.Data[i].Url) : resUrl.Data[i].Url
                        }
                    });
                }
                else
                {
                    actions.Add(new
                    {
                        code = config.SysFunctionResActionList[i].Name,
                        text = config.SysFunctionResActionList[i].Name,
                        url_type = "miniAppUrl",
                        mini_app_url = new
                        {
                            mini_app_id = miniAppId,
                            mini_page_param = BuildMiniAppPage(url)
                        }
                    });
                }
            }
            return actions;
        }

        private static void AppendWebColumns(List<object> columns, long mallId, List<SysFunctionRes> entries, string miniAppId)
        {
            if (entries == null || entries.Count == 0)
            {
                return;
            }
            var ids = entries.Select(t => t.SysfunctionResID).ToList();
            var resUrl = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest { SysfunctionResIDList = ids, MallID = mallId });
            if (resUrl.Code != 1 || resUrl.Data == null)
            {
                return;
            }
            for (var i = 0; i < entries.Count && i < resUrl.Data.Count; i++)
            {
                var url = resUrl.Data[i].Url ?? "";
                if (resUrl.Data[i].CmsType == CmsType.CustomUrl || string.IsNullOrWhiteSpace(miniAppId))
                {
                    columns.Add(new
                    {
                        code = entries[i].Name,
                        title = entries[i].Name,
                        operate_type = "openWeb",
                        more_info = new
                        {
                            title = entries[i].Name,
                            url = resUrl.Data[i].Url.StartsWith("//") ? ("http:" + resUrl.Data[i].Url) : resUrl.Data[i].Url
                        }
                    });
                }
                else
                {
                    columns.Add(new
                    {
                        code = entries[i].Name,
                        title = entries[i].Name,
                        operate_type = "openWeb",
                        more_info = new
                        {
                            title = entries[i].Name,
                            url = $"alipays://platformapi/startapp?appId={miniAppId}&page={Uri.EscapeDataString(BuildMiniAppPage(url))}"
                        }
                    });
                }


            }
        }
    }
}
