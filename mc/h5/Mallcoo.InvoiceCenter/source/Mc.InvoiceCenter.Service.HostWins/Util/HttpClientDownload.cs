using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Util
{
    public class HttpClientRequest
    {
        private const double defalut_timeout = 15;
        private const string defalut_UserAgent = "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/534.30 (KHTML, like Gecko) Chrome/12.0.742.100 Safari/534.30";
        private static Encoding defalut_Encoding => Encoding.UTF8;

        private static HttpClient _httpClient;

        private static readonly object lockRoot = new object();

        private HttpClientRequest() { }

        static HttpClientRequest()
        {
            _httpClient = GetInstance;
        }

        public static HttpClient GetInstance
        {
            get
            {
                if (_httpClient == null)
                {
                    lock (lockRoot)
                    {
                        if (_httpClient == null)
                        {
                            _httpClient = new HttpClient();
                        }
                    }
                }
                var defaultConnectionLimit = Environment.ProcessorCount * 6;
                if (defaultConnectionLimit > System.Net.ServicePointManager.DefaultConnectionLimit)
                {
                    System.Net.ServicePointManager.DefaultConnectionLimit = defaultConnectionLimit;
                }
                _httpClient.Timeout = TimeSpan.FromSeconds(defalut_timeout);
                _httpClient.DefaultRequestHeaders.Connection.Add("keep-alive");
                //_httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue(defalut_UserAgent));
                return _httpClient;
            }
        }

        public static async Task<string> GetAsyncAsString(string url, Dictionary<string, string> header, string responseEncoding = "utf-8")
        {
            if (header != null && header.Any())
            {
                foreach (var item in header)
                {
                    switch (item.Key)
                    {
                        case "Date":
                            _httpClient.DefaultRequestHeaders.Date = DateTime.Parse(item.Value);
                            break;
                        case "Accept":
                            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(item.Value));
                            break;
                        default:
                            _httpClient.DefaultRequestHeaders.Add(item.Key, item.Value);
                            break;
                    }
                }
            }
            try
            {
                var httpResponse = await _httpClient.GetAsync(url);
                var isSuccess = httpResponse.EnsureSuccessStatusCode();
                httpResponse.Content.Headers.ContentEncoding.Add(responseEncoding);
                var result = await httpResponse.Content.ReadAsStringAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<Stream> GetAsyncAsStream(string url, string responseEncoding = "utf-8")
        {
            try
            {
                var httpResponse = await _httpClient.GetAsync(url);
                httpResponse.EnsureSuccessStatusCode();
                httpResponse.Content.Headers.ContentEncoding.Add(responseEncoding);
                return await httpResponse.Content.ReadAsStreamAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<string> PostAsyncAsString(string url, string data, Dictionary<string, string> header, HttpClientContentType contentType, string requestEncoding = "", string responseEncoding = "", string acceptEncoding = "")
        {
            Encoding encodingreq = defalut_Encoding;
            if (!string.IsNullOrWhiteSpace(requestEncoding))
            {
                encodingreq = Encoding.GetEncoding(requestEncoding);
            }
            StringContent content = new StringContent(data, encodingreq, GetContentType(contentType));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetContentType(contentType));
            if (!string.IsNullOrWhiteSpace(acceptEncoding))
            {
                _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue(acceptEncoding));
            }
            if (header != null && header.Any())
            {
                foreach (var item in header)
                {
                    switch (item.Key)
                    {
                        case "Date":
                            _httpClient.DefaultRequestHeaders.Date = DateTime.Parse(item.Value);
                            break;
                        case "Accept":
                            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(item.Value));
                            break;
                        default:
                            _httpClient.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                            break;
                    }
                }
            }
            if (!_httpClient.DefaultRequestHeaders.Date.HasValue)
            {
                _httpClient.DefaultRequestHeaders.Date = DateTime.Now;
            }
            try
            {
                var httpResponse = await _httpClient.PostAsync(url, content);
                httpResponse.EnsureSuccessStatusCode();
                httpResponse.Content.Headers.ContentEncoding.Add(responseEncoding);
                return await httpResponse.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<Stream> PostAsyncAsStream(string url, string data, Dictionary<string, string> header, HttpClientContentType contentType, string requestEncoding = "", string responseEncoding = "", string acceptEncoding = "")
        {
            Encoding encodingreq = defalut_Encoding;
            if (!string.IsNullOrWhiteSpace(requestEncoding))
            {
                encodingreq = Encoding.GetEncoding(requestEncoding);
            }
            StringContent content = new StringContent(data, encodingreq, GetContentType(contentType));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetContentType(contentType));
            if (!string.IsNullOrWhiteSpace(acceptEncoding))
            {
                _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue(acceptEncoding));
            }
            if (header != null && header.Any())
            {
                foreach (var item in header)
                {
                    switch (item.Key)
                    {
                        case "Date":
                            _httpClient.DefaultRequestHeaders.Date = DateTime.Parse(item.Value);
                            break;
                        case "Accept":
                            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(item.Value));
                            break;
                        default:
                            _httpClient.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                            break;
                    }
                }
            }
            if (!_httpClient.DefaultRequestHeaders.Date.HasValue)
            {
                _httpClient.DefaultRequestHeaders.Date = DateTime.Now;
            }
            try
            {
                var httpResponse = await _httpClient.PostAsync(url, content);
                httpResponse.EnsureSuccessStatusCode();
                httpResponse.Content.Headers.ContentEncoding.Add(responseEncoding);
                return await httpResponse.Content.ReadAsStreamAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<string> DeleteAsync(string url, string data, Dictionary<string, object> header, HttpClientContentType contentType, string responseEncoding, string acceptEncoding)
        {

            StringContent content = new StringContent(data, defalut_Encoding, GetContentType(contentType));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetContentType(contentType));
            _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue(acceptEncoding.ToString()));
            if (header != null && header.Any())
            {
                foreach (var item in header)
                {
                    _httpClient.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                }
            }
            try
            {
                var httpResponse = await _httpClient.DeleteAsync(url);
                httpResponse.EnsureSuccessStatusCode();
                return await httpResponse.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public static async Task<string> PutAsync(string url, string data, Dictionary<string, object> header, HttpClientContentType contentType, string responseEncoding, string acceptEncoding)
        {

            StringContent content = new StringContent(data, defalut_Encoding, GetContentType(contentType));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetContentType(contentType));
            _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue(acceptEncoding.ToString()));
            if (header != null && header.Any())
            {
                foreach (var item in header)
                {
                    _httpClient.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                }
            }
            try
            {
                var httpResponse = await _httpClient.PutAsync(url, content);
                httpResponse.EnsureSuccessStatusCode();
                return await httpResponse.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        private static string GetContentType(HttpClientContentType contentType)
        {
            switch (contentType)
            {
                case HttpClientContentType.WebService:
                    return "text/xml";
                case HttpClientContentType.ApplicationJson:
                    return "application/json";
                case HttpClientContentType.Formurlencoded:
                    return "application/x-www-form-urlencoded";
                case HttpClientContentType.Textplain:
                    return "text/plain";
                default:
                    return "application/x-www-form-urlencoded";
            }
        }
    }


    public enum HttpClientContentType
    {
        /// <summary>
        /// text/xml,application/xml
        /// </summary>
        [Description("WebService")]
        WebService = 1,
        /// <summary>
        /// application/json
        /// </summary>
        [Description("ApplicationJson")]
        ApplicationJson = 2,
        /// <summary>
        /// application/x-www-form-urlencoded
        /// </summary>text/plain
        [Description("Formurlencoded")]
        Formurlencoded = 3,
        /// <summary>
        /// text/plain
        /// </summary>text/plain
        [Description("text/plain")]
        Textplain = 4,
    }
}
