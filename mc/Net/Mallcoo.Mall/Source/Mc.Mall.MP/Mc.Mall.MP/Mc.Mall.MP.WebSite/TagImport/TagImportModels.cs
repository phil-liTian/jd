using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mc.Mall.MP.WebSite.TagImport
{
    /// <summary>mc-assistant-service-host /api/assistant2/advancedConfig/tagImportBatch 的 JSON 协议。</summary>
    public sealed class TagImportRequest
    {
        [JsonProperty("mallID")]
        public long MallID { get; set; }

        [JsonProperty("shops")]
        public List<TagImportShop> Shops { get; set; }
    }

    public sealed class TagImportShop
    {
        [JsonProperty("shopId")]
        public long ShopID { get; set; }

        [JsonProperty("tags")]
        public string Tags { get; set; }

        // null 时不传，由服务保留原有的小程序信息。
        [JsonProperty("appId", NullValueHandling = NullValueHandling.Ignore)]
        public string AppID { get; set; }

        [JsonProperty("path", NullValueHandling = NullValueHandling.Ignore)]
        public string Path { get; set; }
    }

    public sealed class TagImportResponse
    {
        [JsonIgnore]
        public TagImportDiagnostics Diagnostics { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public object Data { get; set; }
    }

    /// <summary>仅在失败响应中返回的调用信息；不包含请求正文或认证头。</summary>
    public sealed class TagImportDiagnostics
    {
        public string RequestUrl { get; set; }
        public string RequestMethod { get; set; }
        public string ResponseUrl { get; set; }
        public int? StatusCode { get; set; }
        public string ContentType { get; set; }
        public string ResponseBodyPreview { get; set; }
        public bool ResponseBodyTruncated { get; set; }
    }

    public sealed class TagImportException : Exception
    {
        public TagImportDiagnostics Diagnostics { get; private set; }

        public TagImportException(Exception innerException, TagImportDiagnostics diagnostics)
            : base(innerException.Message, innerException)
        {
            Diagnostics = diagnostics;
        }
    }
}
