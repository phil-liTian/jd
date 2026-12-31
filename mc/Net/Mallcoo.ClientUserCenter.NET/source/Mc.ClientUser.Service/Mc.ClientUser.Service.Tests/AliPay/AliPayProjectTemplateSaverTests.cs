using System.Reflection;
using System.Security.Cryptography;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util.AliPay;
using Mc.Web.Util;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

[Collection("AliPay app lookup")]
public class AliPayProjectTemplateSaverTests
{
    private readonly Xunit.Abstractions.ITestOutputHelper output;

    public AliPayProjectTemplateSaverTests(Xunit.Abstractions.ITestOutputHelper output) => this.output = output;

    private const string ImageBase = "https://i1-t.mallcoo.cn/";
    private const string Background = ImageBase + "sp_mall/background.png";
    private const string Logo = ImageBase + "sp_mall/logo_500x1_3_0_100.png";

    [Theory]
    [InlineData("sp_mall/logo.png")]
    [InlineData("mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8.png")]
    public void Actual_logo_resize_url_can_be_canonicalized_without_query(string source)
    {
        var imageBase = typeof(ImageUtility).GetField("_photoResizePath", BindingFlags.Static | BindingFlags.NonPublic);
        var previous = imageBase.GetValue(null);
        imageBase.SetValue(null, ImageBase);
        try
        {
            var resized = ImageUtility.GetPhotoByUrl(source, 500, 1, PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
            var canonical = AliPayTemplateImageUploader.GetSourceUrl(resized, ImageBase);
            output.WriteLine($"Source={source}; Resized={resized}; Canonical={canonical}");
            Assert.NotNull(canonical);
            Assert.Equal(resized, canonical);
            Assert.Contains("_500x1_", resized);
            Assert.EndsWith("_100.png", resized);
            Assert.DoesNotContain("?", resized);
            Assert.DoesNotContain("#", resized);
        }
        finally
        {
            imageBase.SetValue(null, previous);
        }
    }

    [Fact]
    public async Task Matching_database_snapshots_skip_both_download_and_op_upload()
    {
        var config = CachedConfig();
        var images = await Resolve(config, Logo,
            _ => throw new Exception("cached image must not download"),
            _ => throw new Exception("cached image must not upload"));

        Assert.Null(images.Background.Error);
        Assert.Null(images.Logo.Error);
        Assert.Equal(config.UploadedBackgroundImageId, images.Background.ImageId);
        Assert.Equal(config.UploadedLogoImageId, images.Logo.ImageId);
        Assert.Equal(config.UploadedBackgroundImageTime, images.Background.UploadedAt);
        Assert.Equal(config.UploadedLogoImageTime, images.Logo.UploadedAt);
    }

    [Fact]
    public async Task Snapshot_with_id_and_hash_can_be_reused_when_legacy_upload_time_is_missing()
    {
        var config = CachedConfig();
        config.UploadedBackgroundImageTime = null;
        config.UploadedLogoImageTime = null;
        var images = await Resolve(config, Logo, _ => throw new Exception("must not download"),
            _ => throw new Exception("must not upload"));
        Assert.Null(images.Background.Error);
        Assert.Null(images.Logo.Error);
        Assert.Equal("trusted-background", images.Background.ImageId);
        Assert.Equal("trusted-logo", images.Logo.ImageId);
    }

    [Fact]
    public void Already_reused_images_do_not_trigger_snapshot_write()
    {
        var config = CachedConfig();
        var background = Uploaded(Background, config.UploadedBackgroundImageId);
        var logo = Uploaded(Logo, config.UploadedLogoImageId);
        Assert.Null(SnapshotChange(config, config, background, logo));
    }

    [Fact]
    public void Background_only_fallback_preserves_all_existing_logo_snapshot_fields()
    {
        var config = CachedConfig();
        config.UploadedBackgroundImageId = null;
        var uploaded = SnapshotChange(config, config, Uploaded(Background, "background"), null);
        Assert.Equal(config.UploadedLogoImageUrl, uploaded.UploadedLogoImageUrl);
        Assert.Equal(config.UploadedLogoImageId, uploaded.UploadedLogoImageId);
        Assert.Equal(config.UploadedLogoImageHash, uploaded.UploadedLogoImageHash);
        Assert.Equal(config.UploadedLogoImageTime, uploaded.UploadedLogoImageTime);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Snapshot_cas_loss_or_database_failure_does_not_invalidate_successful_upload(bool throws)
    {
        var config = EmptyConfig();
        var calls = 0;
        AliPayCRMConfig capturedExpected = null;
        AliPayCRMConfig capturedUploaded = null;
        Func<AliPayCRMConfig, AliPayCRMConfig, Task<bool>> save = (expected, uploaded) =>
        {
            calls++;
            capturedExpected = expected;
            capturedUploaded = uploaded;
            return throws ? Task.FromException<bool>(new InvalidOperationException("database failed")) : Task.FromResult(false);
        };
        await (Task)Method("PersistImageSnapshotsAsync").Invoke(null,
            new object[] { config.MallID, config, config, Uploaded(Background, "background"), Uploaded(Logo, "logo"), save, ImageBase });
        Assert.Equal(1, calls);
        Assert.Same(config, capturedExpected);
        Assert.Equal("background", capturedUploaded.UploadedBackgroundImageId);
        Assert.Equal("logo", capturedUploaded.UploadedLogoImageId);
        Assert.Null(config.UploadedBackgroundImageId);
        Assert.Null(config.UploadedLogoImageId);
    }

    [Fact]
    public async Task Logo_uses_same_canonical_source_as_mp_for_protocol_relative_url()
    {
        var images = await Resolve(CachedConfig(), "//i1-t.mallcoo.cn/sp_mall/logo_500x1_3_0_100.png",
            _ => throw new Exception("canonical logo must reuse"),
            _ => throw new Exception("canonical logo must reuse"));
        Assert.Equal("trusted-logo", images.Logo.ImageId);
        Assert.Equal(Logo, images.Logo.SourceUrl);
        Assert.Null(images.Logo.Error);
    }

    [Fact]
    public async Task Changed_background_downloads_validates_and_uploads_only_new_background()
    {
        var config = CachedConfig();
        config.UnifiedBackgroundImage = ImageBase + "sp_mall/new-background.png";
        var downloads = new List<string>();
        var uploads = new List<string>();
        var bytes = Png();
        var images = await Resolve(config, Logo,
            url => { downloads.Add(url); return Task.FromResult(bytes); },
            url => { uploads.Add(url); return Task.FromResult(("new-background", (string)null)); });

        Assert.Equal(new[] { config.UnifiedBackgroundImage }, downloads);
        Assert.Equal(downloads, uploads);
        Assert.Equal("new-background", images.Background.ImageId);
        Assert.Equal(config.UnifiedBackgroundImage, images.Background.SourceUrl);
        Assert.Equal(Convert.ToHexString(SHA256.HashData(bytes)), images.Background.ContentHash);
        Assert.Equal("trusted-logo", images.Logo.ImageId);
    }

    [Theory]
    [InlineData("https://legacy.example/card.png")]
    [InlineData("https://i1-t.mallcoo.cn/card.png?legacy=1")]
    [InlineData("https://i1-t.mallcoo.cn:8080/card.png")]
    public async Task Legacy_noncanonical_background_can_upload_but_cannot_reuse_or_write_snapshot(string source)
    {
        var config = CachedConfig();
        config.UnifiedBackgroundImage = source;
        config.UploadedBackgroundImageUrl = source;
        var downloads = 0;
        var uploads = 0;
        var images = await Resolve(config, Logo, url =>
        {
            downloads++;
            Assert.Equal(source, url);
            return Task.FromResult(Png());
        }, url =>
        {
            uploads++;
            Assert.Equal(source, url);
            return Task.FromResult(("legacy-fallback", (string)null));
        });
        Assert.Equal(1, downloads);
        Assert.Equal(1, uploads);
        Assert.Null(images.Background.Error);
        Assert.Null(images.Background.SourceUrl);
        Assert.Equal("legacy-fallback", images.Background.ImageId);
        Assert.Null(SnapshotChange(config, config, images.Background, images.Logo));
    }

    [Fact]
    public void Noncanonical_uploaded_source_cannot_be_written_as_a_background_snapshot()
    {
        var config = EmptyConfig();
        config.UnifiedBackgroundImage = "https://legacy.example/card.png";
        Assert.Null(SnapshotChange(config, config, Uploaded(config.UnifiedBackgroundImage, "legacy"), null));
    }

    [Fact]
    public async Task Background_cache_matches_canonical_source_without_changing_original_url()
    {
        var config = CachedConfig();
        config.UnifiedBackgroundImage = "//i1-t.mallcoo.cn/sp_mall/background.png";
        var images = await Resolve(config, Logo, _ => throw new Exception("canonical cache must not download"),
            _ => throw new Exception("canonical cache must not upload"));
        Assert.Null(images.Background.Error);
        Assert.Equal("trusted-background", images.Background.ImageId);
        Assert.Equal(Background, images.Background.SourceUrl);
        Assert.Equal("//i1-t.mallcoo.cn/sp_mall/background.png", config.UnifiedBackgroundImage);
    }

    [Theory]
    [InlineData(null, "hash")]
    [InlineData(" ", "hash")]
    [InlineData("old-id", null)]
    [InlineData("old-id", " ")]
    public async Task Incomplete_background_snapshot_falls_back(string id, string hash)
    {
        var config = CachedConfig();
        config.UploadedBackgroundImageId = id;
        config.UploadedBackgroundImageHash = hash;
        var uploads = 0;
        var images = await Resolve(config, Logo, _ => Task.FromResult(Png()), _ =>
        {
            uploads++;
            return Task.FromResult(("fallback", (string)null));
        });
        Assert.Equal(1, uploads);
        Assert.Equal("fallback", images.Background.ImageId);
    }

    [Fact]
    public async Task Legacy_fallback_keeps_background_validation_and_does_not_limit_logo_size()
    {
        var config = EmptyConfig();
        var images = await Resolve(config, Logo,
            url => Task.FromResult(url == Background ? Png() : new byte[] { 1 }),
            url => Task.FromResult((url == Background ? "background" : "small-logo", (string)null)));
        Assert.Null(images.Background.Error);
        Assert.Null(images.Logo.Error);
        Assert.Equal("small-logo", images.Logo.ImageId);
        Assert.Equal(64, images.Logo.ContentHash.Length);
    }

    [Fact]
    public async Task Invalid_background_is_not_uploaded_and_successful_logo_can_still_be_cached()
    {
        var config = EmptyConfig();
        var uploaded = new List<string>();
        var images = await Resolve(config, Logo, _ => Task.FromResult(new byte[] { 1 }), url =>
        {
            uploaded.Add(url);
            return Task.FromResult(("logo", (string)null));
        });
        Assert.Equal("仅支持 PNG 或 JPG", images.Background.Error);
        Assert.Equal(new[] { Logo }, uploaded);
        var change = SnapshotChange(config, config, images.Background, images.Logo);
        Assert.Null(change.UploadedBackgroundImageId);
        Assert.Equal("logo", change.UploadedLogoImageId);
    }

    [Fact]
    public async Task Missing_logo_hash_download_does_not_fail_a_successful_legacy_op_upload()
    {
        var config = CachedConfig();
        config.UploadedLogoImageId = null;
        var images = await Resolve(config, Logo,
            _ => throw new HttpRequestException("legacy logo cannot be downloaded locally"),
            _ => Task.FromResult(("legacy-logo", (string)null)));
        Assert.Null(images.Logo.Error);
        Assert.Equal("legacy-logo", images.Logo.ImageId);
        Assert.Null(images.Logo.ContentHash);
        Assert.Null(SnapshotChange(config, config, null, images.Logo));
    }

    [Fact]
    public async Task Legacy_background_and_logo_op_uploads_can_progress_concurrently()
    {
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var pending = Resolve(EmptyConfig(), Logo, _ => Task.FromResult(Png()), async url =>
        {
            if (Interlocked.Increment(ref calls) == 2) started.TrySetResult(true);
            await release.Task;
            return (url == Background ? "background" : "logo", (string)null);
        });
        try
        {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(3));
            Assert.False(pending.IsCompleted);
        }
        finally
        {
            release.TrySetResult(true);
        }
        var images = await pending;
        Assert.Null(images.Background.Error);
        Assert.Null(images.Logo.Error);
    }

    [Theory]
    [InlineData(31, 0, 0)]
    [InlineData(31, 30, 7)]
    [InlineData(30, 11, 7)]
    [InlineData(30, 12, 7)]
    [InlineData(30, 20, 7)]
    [InlineData(30, 21, 7)]
    [InlineData(30, 22, 7)]
    public void Fallback_snapshot_is_prepared_for_valid_configs_without_changing_formal_config(int version, int status, long taskId)
    {
        var config = EmptyConfig();
        config.CardVersion = version;
        config.UpgradeStatus = status;
        config.UpgradeTaskID = taskId;
        config.UpgradeLeaseVersion = 13;
        var change = SnapshotChange(config, config, Uploaded(Background, "background"), Uploaded(Logo, "logo"));
        Assert.NotNull(change);
        Assert.Equal(Background, change.UploadedBackgroundImageUrl);
        Assert.Equal("background", change.UploadedBackgroundImageId);
        Assert.Equal("hash", change.UploadedBackgroundImageHash);
        Assert.Equal(Uploaded(Background, "background").UploadedAt, change.UploadedBackgroundImageTime);
        Assert.Equal(Logo, change.UploadedLogoImageUrl);
        Assert.Equal("logo", change.UploadedLogoImageId);
        Assert.Equal("hash", change.UploadedLogoImageHash);
        Assert.Equal(Uploaded(Logo, "logo").UploadedAt, change.UploadedLogoImageTime);
        Assert.Equal(version, config.CardVersion);
        Assert.Equal(status, config.UpgradeStatus);
        Assert.Equal(taskId, config.UpgradeTaskID);
        Assert.Equal(13, config.UpgradeLeaseVersion);
        Assert.Equal(Background, config.UnifiedBackgroundImage);
        Assert.Null(config.UploadedBackgroundImageId);
        Assert.Null(config.UploadedLogoImageId);
    }

    [Theory]
    [InlineData(30, 0, 0)]
    [InlineData(30, 10, 7)]
    [InlineData(30, 90, 7)]
    [InlineData(31, 90, 7)]
    [InlineData(30, 20, 0)]
    [InlineData(30, 21, 0)]
    [InlineData(30, 22, 0)]
    public void Ineligible_rounds_do_not_write_image_snapshots(int version, int status, long taskId)
    {
        var config = EmptyConfig();
        config.CardVersion = version;
        config.UpgradeStatus = status;
        config.UpgradeTaskID = taskId;
        var change = SnapshotChange(config, config, Uploaded(Background, "background"), Uploaded(Logo, "logo"));
        Assert.Null(change);
    }

    [Theory]
    [InlineData("id")]
    [InlineData("version")]
    [InlineData("status")]
    [InlineData("task")]
    [InlineData("lease")]
    [InlineData("snapshot")]
    public void Stale_caller_cannot_cache_upload_under_a_new_config_snapshot(string changed)
    {
        var caller = EmptyConfig();
        var current = EmptyConfig();
        switch (changed)
        {
            case "id": current.ID++; break;
            case "version": current.CardVersion = 30; current.UpgradeStatus = 12; break;
            case "status": current.UpgradeStatus = 30; break;
            case "task": current.UpgradeTaskID++; break;
            case "lease": current.UpgradeLeaseVersion++; break;
            case "snapshot": current.UploadedBackgroundImageId = "mp-new-upload"; break;
        }
        var change = SnapshotChange(current, caller, Uploaded(Background, "stale"), Uploaded(Logo, "stale"));
        Assert.Null(change);
    }

    [Fact]
    public void Unsaved_background_source_cannot_overwrite_current_background_snapshot()
    {
        var current = EmptyConfig();
        var caller = EmptyConfig();
        caller.UnifiedBackgroundImage = ImageBase + "sp_mall/unsaved.png";
        var change = SnapshotChange(current, caller, Uploaded(caller.UnifiedBackgroundImage, "new"), Uploaded(Logo, "logo"));
        Assert.Null(change.UploadedBackgroundImageId);
        Assert.Equal("logo", change.UploadedLogoImageId);
    }

    [Theory]
    [InlineData("https://i1.mallcoo.cn/", "http://i1.mallcoo.cn/")]
    [InlineData("http://i1.mallcoo.cn/", "https://i1.mallcoo.cn/")]
    public async Task Production_protocol_difference_reuses_both_images_without_download_or_op(string storedBase, string serviceBase)
    {
        var config = CachedConfig();
        config.UnifiedBackgroundImage = storedBase + "sp_mall/background.png";
        config.UploadedBackgroundImageUrl = config.UnifiedBackgroundImage;
        config.UploadedLogoImageUrl = storedBase + "sp_mall/logo_500x1_3_0_100.png";
        var images = await Resolve(config, serviceBase + "sp_mall/logo_500x1_3_0_100.png",
            _ => throw new Exception("protocol difference must not download"),
            _ => throw new Exception("protocol difference must not upload"), serviceBase);
        Assert.Null(images.Background.Error);
        Assert.Null(images.Logo.Error);
        Assert.Equal("trusted-background", images.Background.ImageId);
        Assert.Equal("trusted-logo", images.Logo.ImageId);
        Assert.Equal("https://i1.mallcoo.cn/sp_mall/background.png", images.Background.SourceUrl);
        Assert.Equal("https://i1.mallcoo.cn/sp_mall/logo_500x1_3_0_100.png", images.Logo.SourceUrl);
    }

    private static AliPayCRMConfig EmptyConfig() => new()
    {
        ID = 1, MallID = 10001, CardVersion = 31, UnifiedBackgroundImage = Background
    };

    private static AliPayCRMConfig CachedConfig()
    {
        var config = EmptyConfig();
        config.UploadedBackgroundImageUrl = Background;
        config.UploadedBackgroundImageId = "trusted-background";
        config.UploadedBackgroundImageHash = "background-hash";
        config.UploadedBackgroundImageTime = new DateTime(2026, 10, 22, 10, 0, 0);
        config.UploadedLogoImageUrl = Logo;
        config.UploadedLogoImageId = "trusted-logo";
        config.UploadedLogoImageHash = "logo-hash";
        config.UploadedLogoImageTime = new DateTime(2026, 10, 22, 11, 0, 0);
        return config;
    }

    private static AliPayTemplateImageUpload Uploaded(string source, string id) => new()
    {
        SourceUrl = source, ImageId = id, ContentHash = "hash", UploadedAt = new DateTime(2026, 10, 23, 10, 0, 0)
    };

    private static Task<(AliPayTemplateImageUpload Background, AliPayTemplateImageUpload Logo)> Resolve(AliPayCRMConfig config,
        string logo, Func<string, Task<byte[]>> download, Func<string, Task<(string ImageId, string Error)>> upload, string imageBase = ImageBase)
        => (Task<(AliPayTemplateImageUpload Background, AliPayTemplateImageUpload Logo)>)Method("ResolveImagesAsync")
            .Invoke(null, new object[] { config, logo, imageBase, download, upload });

    private static AliPayCRMConfig SnapshotChange(
        AliPayCRMConfig current, AliPayCRMConfig caller, AliPayTemplateImageUpload background, AliPayTemplateImageUpload logo)
        => (AliPayCRMConfig)Method("BuildUploadedImageSnapshot")
            .Invoke(null, new object[] { 10001L, current, caller, background, logo, ImageBase });

    private static MethodInfo Method(string name)
    {
        var method = typeof(AliPayProjectTemplateSaver).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(method);
        return method;
    }

    private static byte[] Png()
    {
        var bytes = new byte[24];
        bytes[0] = 0x89; bytes[1] = 0x50; bytes[2] = 0x4e; bytes[3] = 0x47;
        bytes[18] = 3; bytes[19] = 252;
        bytes[22] = 2; bytes[23] = 131;
        return bytes;
    }
}
