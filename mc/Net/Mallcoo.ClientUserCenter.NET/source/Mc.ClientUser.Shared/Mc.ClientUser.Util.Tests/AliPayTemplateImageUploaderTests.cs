using Mc.ClientUser.Util.AliPay;
using Xunit;

namespace Mc.ClientUser.Util.Tests;

public class AliPayTemplateImageUploaderTests
{
    private const string ImageBase = "https://i1-t.mallcoo.cn/";
    private const string Background = ImageBase + "sp_mall/background.png";

    [Theory]
    [InlineData("sp_mall/background.png")]
    [InlineData("/sp_mall/background.png")]
    public void Relative_mallcoo_source_is_saved_as_absolute_url(string source)
    {
        Assert.Equal(Background, AliPayTemplateImageUploader.GetSourceUrl(source, ImageBase));
    }

    [Theory]
    [InlineData("http://i1.mallcoo.cn/", "sp_mall/logo.png")]
    [InlineData("https://i1.mallcoo.cn/", "http://i1.mallcoo.cn/sp_mall/logo.png")]
    public void Different_mp_and_service_protocols_produce_the_same_https_source(string imageBase, string source)
    {
        Assert.Equal("https://i1.mallcoo.cn/sp_mall/logo.png",
            AliPayTemplateImageUploader.GetSourceUrl(source, imageBase));
    }

    [Fact]
    public async Task Existing_http_snapshot_reuses_id_when_content_is_unchanged()
    {
        var cached = await Resolve(Background, false, null);
        cached.SourceUrl = Background.Replace("https://", "http://");
        var result = await Resolve(Background, false, cached, _ => throw new Exception("must not upload again for a protocol change"));
        Assert.Null(result.Error);
        Assert.Equal(cached.ImageId, result.ImageId);
        Assert.Equal(Background, result.SourceUrl);
        Assert.Equal(cached.UploadedAt, result.UploadedAt);
    }

    [Fact]
    public async Task Upload_keeps_mallcoo_source_hash_and_alipay_id()
    {
        var result = await Resolve(Background, false, null);
        Assert.Null(result.Error);
        Assert.Equal(Background, result.SourceUrl);
        Assert.Equal("A*uploaded", result.ImageId);
        Assert.Equal(64, result.ContentHash.Length);
        Assert.NotEqual(default, result.UploadedAt);
    }

    [Fact]
    public async Task Unchanged_image_reuses_id_and_original_upload_time()
    {
        var cached = await Resolve(Background, false, null);
        var result = await Resolve(Background, false, cached, _ => throw new Exception("must not upload twice"));
        Assert.Null(result.Error);
        Assert.Equal(cached.ImageId, result.ImageId);
        Assert.Equal(cached.UploadedAt, result.UploadedAt);
    }

    [Fact]
    public async Task Same_url_with_changed_content_is_uploaded_again()
    {
        var cached = await Resolve(Background, false, null);
        var changed = Png(1200, 800);
        var result = await AliPayTemplateImageUploader.ResolveAsync(Background, false, ImageBase, cached,
            _ => Task.FromResult(changed), _ => Task.FromResult(("A*changed", (string)null)));
        Assert.Null(result.Error);
        Assert.NotEqual(cached.ContentHash, result.ContentHash);
        Assert.Equal("A*changed", result.ImageId);
    }

    [Fact]
    public async Task Cache_from_other_source_is_not_reused()
    {
        var cached = await Resolve(Background, false, null);
        var result = await Resolve(ImageBase + "sp_mall/new.png", false, cached,
            _ => Task.FromResult(("A*new", (string)null)));
        Assert.Null(result.Error);
        Assert.Equal("A*new", result.ImageId);
    }

    [Fact]
    public async Task Failed_cached_upload_is_not_reused()
    {
        var cached = await Resolve(Background, false, null);
        cached.Error = "failed";
        var result = await Resolve(Background, false, cached, _ => Task.FromResult(("A*retry", (string)null)));
        Assert.Null(result.Error);
        Assert.Equal("A*retry", result.ImageId);
    }

    [Theory]
    [InlineData("https://other.example/card.png")]
    [InlineData("https://i1-t.mallcoo.cn.other.example/card.png")]
    [InlineData("https://i1-t.mallcoo.cn@other.example/card.png")]
    [InlineData("https://i1-t.mallcoo.cn:8080/card.png")]
    [InlineData("file:///tmp/card.png")]
    [InlineData("https://i1-t.mallcoo.cn/card.png?redirect=other")]
    [InlineData("https://i1-t.mallcoo.cn/card.png#fragment")]
    [InlineData(null)]
    public async Task Invalid_source_is_rejected_before_download_or_upload(string url)
    {
        var result = await AliPayTemplateImageUploader.ResolveAsync(url, false, ImageBase, null,
            _ => throw new Exception("must not download"), _ => throw new Exception("must not upload"));
        Assert.Equal("图片必须使用猫酷图片服务地址", result.Error);
        Assert.Null(result.ImageId);
    }

    [Fact]
    public async Task Empty_logo_is_rejected_before_upload()
    {
        var result = await AliPayTemplateImageUploader.ResolveAsync(Background, true, ImageBase, null,
            _ => Task.FromResult(Array.Empty<byte>()), _ => throw new Exception("must not upload"));
        Assert.Equal("商场 Logo 图片为空", result.Error);
    }

    [Theory]
    [InlineData(null, "OP failure", "OP failure")]
    [InlineData(null, null, "图片上传无有效图片 ID")]
    public async Task Upload_error_does_not_create_reusable_id(string id, string error, string expected)
    {
        var result = await Resolve(Background, false, null, _ => Task.FromResult((id, error)));
        Assert.Equal(expected, result.Error);
        Assert.Null(result.ImageId);
    }

    private static Task<AliPayTemplateImageUpload> Resolve(string source, bool logo, AliPayTemplateImageUpload cached,
        Func<string, Task<(string ImageId, string Error)>> upload = null)
        => AliPayTemplateImageUploader.ResolveAsync(source, logo, ImageBase, cached,
            _ => Task.FromResult(Png(1020, 643)), upload ?? (_ => Task.FromResult(("A*uploaded", (string)null))));

    private static byte[] Png(int width, int height)
    {
        var bytes = new byte[24];
        byte[] header = { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a };
        Array.Copy(header, bytes, header.Length);
        Array.Copy(new byte[] { (byte)'I', (byte)'H', (byte)'D', (byte)'R' }, 0, bytes, 12, 4);
        for (var i = 0; i < 4; i++)
        {
            bytes[16 + i] = (byte)(width >> (24 - 8 * i));
            bytes[20 + i] = (byte)(height >> (24 - 8 * i));
        }
        return bytes;
    }
}
