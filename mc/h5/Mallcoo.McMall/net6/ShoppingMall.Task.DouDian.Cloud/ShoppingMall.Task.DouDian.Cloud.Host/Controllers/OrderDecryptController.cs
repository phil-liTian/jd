using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;

namespace ShoppingMall.Task.DouDian.Cloud.Host.Controllers
{
    /// <summary>
    /// 订单数据解密
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class OrderDecryptController : ControllerBase
    {
        private readonly ILogger<OrderDecryptController> _logger;

        private readonly HttpClient _httpClient;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="httpClientFactory"></param>
        public OrderDecryptController(ILogger<OrderDecryptController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient("doudian");
        }

        private const string CONTENT_TYPE = "application/json";

        [Route("{*url}")]
        public async Task<string> CatchAll(string url)
        {
            // 目标服务器的URL
            var targetUri = new Uri("https://openapi-fxg.jinritemai.com/" + url + HttpContext.Request.QueryString);

            using var reader = new StreamReader(Request.Body);
            var bodyString = await reader.ReadToEndAsync();

            _logger.LogInformation($"targetUri：{targetUri}，bodyString：{bodyString}");

            StringContent stringContent = new StringContent(bodyString, System.Text.Encoding.UTF8, CONTENT_TYPE);
            using var responseMessage = await _httpClient.PostAsync(targetUri, stringContent);

            // 复制响应体
            string contentJson = await responseMessage.Content.ReadAsStringAsync();
            _logger.LogInformation($"contentJson：{contentJson}");
            return contentJson;
        }
    }
}
