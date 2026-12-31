using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Util.AliPay;
using Xunit;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayTemplateImageBusinessTests
{
    private const string ImageBase = "https://i1-t.mallcoo.cn/";
    private const string Background = ImageBase + "sp_mall/background.png";
    private const string Logo = ImageBase + "sp_mall/logo.png";

    [Theory]
    [InlineData(30, 0)]
    [InlineData(31, 20)]
    [InlineData(31, 21)]
    [InlineData(31, 22)]
    public async Task Old_card_and_executing_upgrade_cannot_upload_images(int version, int status)
    {
        var result = await Prepare(new AliPayCRMConfig { MallID = 10001, CardVersion = version, UpgradeStatus = status },
            _ => throw new Exception("must not upload"), _ => throw new Exception("must not persist"));
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task Two_images_are_uploaded_concurrently_and_preserve_active_background()
    {
        var existing = new AliPayCRMConfig { MallID = 10001, ID = 7, CardVersion = 31, UnifiedBackgroundImage = ImageBase + "sp_mall/active.png" };
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var count = 0;
        var saved = 0;
        var pending = Prepare(existing, async url =>
        {
            if (Interlocked.Increment(ref count) == 2) started.TrySetResult(true);
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            return (url == Background ? "A*background" : "A*logo", null);
        }, config =>
        {
            saved++;
            Assert.Equal(existing.UnifiedBackgroundImage, config.UnifiedBackgroundImage);
            Assert.Equal(Background, config.UploadedBackgroundImageUrl);
            Assert.Equal(Logo, config.UploadedLogoImageUrl);
            return Task.FromResult<string>(null);
        });
        var result = await pending;
        Assert.Null(result.Error);
        Assert.Equal(2, count);
        Assert.Equal(1, saved);
        Assert.Equal("A*background", result.Config.UploadedBackgroundImageId);
        Assert.Equal("A*logo", result.Config.UploadedLogoImageId);
        Assert.Null(existing.UploadedBackgroundImageId);
        Assert.Null(existing.UploadedLogoImageId);
    }

    [Fact]
    public async Task Unchanged_images_do_not_upload_or_write_again()
    {
        var first = await Prepare(new AliPayCRMConfig { MallID = 10001, CardVersion = 31 },
            url => Task.FromResult((url, (string)null)), _ => Task.FromResult<string>(null));
        var second = await Prepare(first.Config, _ => throw new Exception("must not upload twice"),
            _ => throw new Exception("must not write unchanged cache"));
        Assert.Null(second.Error);
        Assert.Equal(first.Config.UploadedBackgroundImageId, second.Config.UploadedBackgroundImageId);
    }

    [Fact]
    public async Task Failed_logo_keeps_successful_background_for_retry()
    {
        var saved = 0;
        var result = await Prepare(new AliPayCRMConfig { MallID = 10001, CardVersion = 31 },
            url => Task.FromResult(url == Background ? ("A*background", (string)null) : (null, "logo failed")),
            config => { saved++; return Task.FromResult<string>(null); });
        Assert.NotNull(result.Error);
        Assert.Equal("A*background", result.Config.UploadedBackgroundImageId);
        Assert.Null(result.Config.UploadedLogoImageId);
        Assert.Equal(1, saved);
    }

    [Fact]
    public async Task Cache_write_failure_is_reported_instead_of_success()
    {
        var result = await Prepare(new AliPayCRMConfig { MallID = 10001, CardVersion = 31 },
            _ => Task.FromResult(("A*uploaded", (string)null)), _ => Task.FromResult("配置状态已变化"));
        Assert.Equal("配置状态已变化", result.Error);
    }

    private static Task<(AliPayCRMConfig Config, string Error)> Prepare(AliPayCRMConfig config,
        Func<string, Task<(string ImageId, string Error)>> upload, Func<AliPayCRMConfig, Task<string>> persist)
        => AliPayTemplateImageBusiness.PrepareAsync(config, async isLogo =>
        {
            var cached = new AliPayTemplateImageUpload
            {
                SourceUrl = isLogo ? config.UploadedLogoImageUrl : config.UploadedBackgroundImageUrl,
                ImageId = isLogo ? config.UploadedLogoImageId : config.UploadedBackgroundImageId,
                ContentHash = isLogo ? config.UploadedLogoImageHash : config.UploadedBackgroundImageHash,
                UploadedAt = (isLogo ? config.UploadedLogoImageTime : config.UploadedBackgroundImageTime) ?? default
            };
            var image = await AliPayTemplateImageUploader.ResolveAsync(isLogo ? Logo : Background, isLogo, ImageBase, cached,
                url => Task.FromResult(Png(url == Logo ? 500 : 1020, url == Logo ? 500 : 643)), upload);
            return (image.SourceUrl, image.ImageId, image.ContentHash, image.UploadedAt, image.Error);
        }, persist);

    private static byte[] Png(int width, int height)
    {
        var bytes = new byte[24];
        Array.Copy(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }, bytes, 8);
        Array.Copy(new byte[] { (byte)'I', (byte)'H', (byte)'D', (byte)'R' }, 0, bytes, 12, 4);
        for (var i = 0; i < 4; i++)
        {
            bytes[16 + i] = (byte)(width >> (24 - 8 * i));
            bytes[20 + i] = (byte)(height >> (24 - 8 * i));
        }
        return bytes;
    }
}
