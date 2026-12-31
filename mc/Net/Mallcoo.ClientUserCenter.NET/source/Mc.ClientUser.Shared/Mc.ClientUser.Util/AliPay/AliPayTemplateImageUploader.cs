using System;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util.AliPay
{
    public class AliPayTemplateImageUpload
    {
        public string SourceUrl { get; set; }
        public string ImageId { get; set; }
        public string ContentHash { get; set; }
        public DateTime UploadedAt { get; set; }
        public string Error { get; set; }
    }

    public static class AliPayTemplateImageUploader
    {
        private static readonly HttpClient Http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public static string GetSourceUrl(string sourceUrl, string imageBaseUrl)
        {
            if (string.IsNullOrWhiteSpace(sourceUrl)
                || !Uri.TryCreate(imageBaseUrl, UriKind.Absolute, out var imageBase)
                || (imageBase.Scheme != Uri.UriSchemeHttp && imageBase.Scheme != Uri.UriSchemeHttps)) return null;
            Uri source;
            if (sourceUrl.StartsWith("/", StringComparison.Ordinal))
                Uri.TryCreate(imageBase, sourceUrl, out source);
            else if (!Uri.TryCreate(sourceUrl, UriKind.Absolute, out source))
                Uri.TryCreate(imageBase, sourceUrl, out source);
            if (source == null || (source.Scheme != Uri.UriSchemeHttp && source.Scheme != Uri.UriSchemeHttps)
                || !string.Equals(source.Host, imageBase.Host, StringComparison.OrdinalIgnoreCase)
                || !source.IsDefaultPort || !string.IsNullOrEmpty(source.UserInfo)
                || !string.IsNullOrEmpty(source.Query) || !string.IsNullOrEmpty(source.Fragment)
                || !source.AbsolutePath.StartsWith(imageBase.AbsolutePath, StringComparison.Ordinal)) return null;
            return new UriBuilder(source) { Scheme = Uri.UriSchemeHttps, Port = -1 }.Uri.AbsoluteUri;
        }

        public static async Task<AliPayTemplateImageUpload> ResolveAsync(string sourceUrl, bool isLogo,
            string imageBaseUrl, AliPayTemplateImageUpload cached, Func<string, Task<byte[]>> download,
            Func<string, Task<(string ImageId, string Error)>> upload)
        {
            var result = new AliPayTemplateImageUpload { SourceUrl = GetSourceUrl(sourceUrl, imageBaseUrl) };
            if (result.SourceUrl == null)
            {
                result.Error = "图片必须使用猫酷图片服务地址";
                return result;
            }
            try
            {
                var bytes = await download(result.SourceUrl);
                result.Error = isLogo
                    ? bytes == null || bytes.Length == 0 ? "商场 Logo 图片为空"
                        : bytes.Length > 2 * 1024 * 1024 ? "图片不能超过 2MB" : null
                    : AliPayImageChecker.Validate(bytes);
                if (result.Error != null) return result;
                using (var sha = SHA256.Create())
                    result.ContentHash = Convert.ToHexString(sha.ComputeHash(bytes));
                if (cached != null && cached.Error == null && GetSourceUrl(cached.SourceUrl, imageBaseUrl) == result.SourceUrl && cached.ContentHash == result.ContentHash
                    && !string.IsNullOrWhiteSpace(cached.ImageId))
                {
                    result.ImageId = cached.ImageId;
                    result.UploadedAt = cached.UploadedAt;
                    return result;
                }
                var response = await upload(result.SourceUrl);
                result.Error = response.Error;
                if (result.Error == null && string.IsNullOrWhiteSpace(response.ImageId)) result.Error = "图片上传无有效图片 ID";
                if (result.Error != null) return result;
                result.ImageId = response.ImageId;
                result.UploadedAt = DateTime.Now;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝图片上传失败。SourceUrl=" + result.SourceUrl + " " + ex);
                result.Error = "图片上传失败：" + ex.Message;
            }
            return result;
        }

        public static async Task<byte[]> DownloadAsync(string sourceUrl)
        {
            using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
            using (var response = await Http.GetAsync(sourceUrl, HttpCompletionOption.ResponseHeadersRead, timeout.Token))
            {
                response.EnsureSuccessStatusCode();
                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var content = new MemoryStream())
                {
                    var buffer = new byte[8192];
                    int read;
                    while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, timeout.Token)) != 0)
                    {
                        content.Write(buffer, 0, read);
                        if (content.Length > 2 * 1024 * 1024) throw new InvalidOperationException("图片不能超过 2MB");
                    }
                    return content.ToArray();
                }
            }
        }
    }
}
