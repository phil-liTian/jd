using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util.AliPay;
using Newtonsoft.Json;
using Xunit;

namespace Mc.ClientUser.Integration.Tests.AliPay;

public class AliPayTemplateImageFlowTests
{
    private const string ImageBase = "https://i1-t.mallcoo.cn/";
    private const string Active = ImageBase + "mc/active.png";
    private const string Background = ImageBase + "mc/new.png";
    private const string Logo = ImageBase + "mc/logo.png";

    [Fact]
    public async Task Template_failure_keeps_uploaded_images_and_retry_reuses_them_before_form_sync()
    {
        var stored = new AliPayCRMConfig { ID = 7, MallID = 10001, CardVersion = 31, UnifiedBackgroundImage = Active };
        var uploaded = 0;
        var templateFails = true;
        var formNotifications = 0;

        async Task<string> Save()
        {
            var snapshot = Clone(stored);
            var prepared = await AliPayTemplateImageBusiness.PrepareAsync(snapshot, async isLogo =>
            {
                var cached = new AliPayTemplateImageUpload
                {
                    SourceUrl = isLogo ? snapshot.UploadedLogoImageUrl : snapshot.UploadedBackgroundImageUrl,
                    ImageId = isLogo ? snapshot.UploadedLogoImageId : snapshot.UploadedBackgroundImageId,
                    ContentHash = isLogo ? snapshot.UploadedLogoImageHash : snapshot.UploadedBackgroundImageHash,
                    UploadedAt = (isLogo ? snapshot.UploadedLogoImageTime : snapshot.UploadedBackgroundImageTime) ?? default
                };
                var image = await AliPayTemplateImageUploader.ResolveAsync(isLogo ? Logo : Background, isLogo, ImageBase, cached,
                    _ => Task.FromResult(Png()), url =>
                    {
                        uploaded++;
                        return Task.FromResult((url == Background ? "A*background" : "A*logo", (string)null));
                    });
                return (image.SourceUrl, image.ImageId, image.ContentHash, image.UploadedAt, image.Error);
            }, config =>
                {
                    Assert.Equal(Active, config.UnifiedBackgroundImage);
                    stored = Clone(config);
                    return Task.FromResult<string>(null);
                });
            Assert.Null(prepared.Error);
            var submitted = Clone(prepared.Config);
            submitted.UnifiedBackgroundImage = Background;
            return await AliPayConfigSaveBusiness.SaveAsync(Clone(stored), 2,
                new SaveAliPayProjectTemplateRequest { MallID = stored.MallID, UnifiedBackgroundImage = Background },
                () =>
                {
                    AliPayConfigSaveBusiness.MergeCardDetailFields(stored, submitted, true, null, null, null);
                    return Task.FromResult<string>(null);
                }, async request =>
                {
                    if (request.AliPayConfigType == 1)
                    {
                        formNotifications++;
                        Assert.Equal(Background, stored.UnifiedBackgroundImage);
                        return new ResponseModel();
                    }
                    var response = await AliPayProjectTemplateService.SaveProjectTemplate(request.AliPayProjectTemplate,
                        _ => Task.FromResult(Clone(stored)), (_, effective) =>
                        {
                            Assert.Equal(Background, effective.UnifiedBackgroundImage);
                            Assert.Equal(Background, effective.UploadedBackgroundImageUrl);
                            Assert.Equal("A*background", effective.UploadedBackgroundImageId);
                            Assert.Equal(Logo, effective.UploadedLogoImageUrl);
                            Assert.Equal("A*logo", effective.UploadedLogoImageId);
                            return Task.FromResult(templateFails ? "template failed" : null);
                        });
                    return new ResponseModel { Code = response.Code, Message = response.Message };
                });
        }

        Assert.NotNull(await Save());
        Assert.Equal(2, uploaded);
        Assert.Equal(Active, stored.UnifiedBackgroundImage);
        Assert.Equal("A*background", stored.UploadedBackgroundImageId);
        Assert.Equal("A*logo", stored.UploadedLogoImageId);
        Assert.Equal(0, formNotifications);
        templateFails = false;
        Assert.Null(await Save());
        Assert.Equal(2, uploaded);
        Assert.Equal(Background, stored.UnifiedBackgroundImage);
        Assert.Equal(1, formNotifications);
    }

    private static AliPayCRMConfig Clone(AliPayCRMConfig config) =>
        JsonConvert.DeserializeObject<AliPayCRMConfig>(JsonConvert.SerializeObject(config));

    private static byte[] Png()
    {
        var bytes = new byte[24];
        bytes[0] = 0x89; bytes[1] = 0x50; bytes[2] = 0x4e; bytes[3] = 0x47;
        bytes[18] = 3; bytes[19] = 252;
        bytes[22] = 2; bytes[23] = 131;
        return bytes;
    }
}
