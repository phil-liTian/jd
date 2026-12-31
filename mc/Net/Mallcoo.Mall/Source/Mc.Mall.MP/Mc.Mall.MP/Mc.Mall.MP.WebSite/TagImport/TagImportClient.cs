using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.Mall.MP.WebSite.TagImport
{
    /// <summary>独立的 Service 内网 HTTP JSON 客户端；与 AIGC 的 RPC 协议不同。</summary>
    public sealed class TagImportClient
    {
        private const string ImportPath = "/api/assistant2/advancedConfig/tagImportBatch";
        private static TagImportClient _instance;
        private readonly HttpClient _client;

        private TagImportClient(HttpClient client)
        {
            _client = client;
        }

        public static TagImportClient GetInstance
        {
            get
            {
                if (_instance == null) throw new InvalidOperationException("请先初始化标签导入客户端");
                return _instance;
            }
        }

        public static void Init(HttpClient client)
        {
            if (client == null || client.BaseAddress == null)
                throw new ArgumentException("标签导入客户端及服务地址不能为空", nameof(client));
            _instance = new TagImportClient(client);
        }

        /// <summary>按业务约定，以 HTTP 成功且 code=0 判定本次标签更新成功。</summary>
        public async Task<TagImportResponse> ImportAsync(TagImportRequest request)
        {
            if (request == null || request.MallID <= 0 || request.Shops == null || request.Shops.Count == 0)
                throw new ArgumentException("商场及商户标签列表不能为空", nameof(request));
            foreach (var shop in request.Shops)
            {
                // 允许明确传 tags: ""；不能据 code=0 判断异步清空是否成功。
                if (shop == null || shop.ShopID <= 0 || shop.Tags == null ||
                    (shop.Tags.Length > 0 && string.IsNullOrWhiteSpace(shop.Tags)))
                    throw new ArgumentException("商户ID无效或标签参数未正确设置", nameof(request));
            }
            var json = JsonConvert.SerializeObject(request);
            var diagnostics = new TagImportDiagnostics
            {
                RequestUrl = new Uri(_client.BaseAddress, ImportPath).AbsoluteUri,
                RequestMethod = "POST"
            };
            try
            {
                using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
                using (var response = await _client.PostAsync(ImportPath, content))
                {
                    diagnostics.StatusCode = (int)response.StatusCode;
                    diagnostics.ResponseUrl = response.RequestMessage?.RequestUri?.AbsoluteUri;
                    diagnostics.ContentType = response.Content?.Headers.ContentType?.ToString();
                    var body = response.Content == null ? "" : await response.Content.ReadAsStringAsync();
                    // HTML 等非 JSON 响应只作为诊断文本返回，不拼进页面提示，避免被当作 HTML 渲染。
                    diagnostics.ResponseBodyTruncated = body.Length > 2000;
                    diagnostics.ResponseBodyPreview = body.Length > 2000 ? body.Substring(0, 2000) : body;
                    response.EnsureSuccessStatusCode();
                    var result = JsonConvert.DeserializeObject<TagImportResponse>(body);
                    if (result == null) throw new InvalidOperationException("标签导入服务返回空响应");
                    result.Diagnostics = diagnostics;
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new TagImportException(ex, diagnostics);
            }
        }
    }
}
