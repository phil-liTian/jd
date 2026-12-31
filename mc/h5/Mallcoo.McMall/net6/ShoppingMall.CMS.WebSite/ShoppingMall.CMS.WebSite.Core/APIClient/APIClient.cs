using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Formatting;

using ShoppingMall.CMS.BusinessModel;

namespace ShoppingMall.CMS.WebSite.Core.APIClient
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class APIClient<RT>
            where RT : class, new()
    {
        private string baseUrl;

        /// <summary>
        /// 默认参数
        /// </summary>
        protected abstract IDictionary<string, string> DefaultParameters { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        protected abstract void ErrorResult<T>(ref T result, string message)
            where T : class, new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseUrl"></param>
        public APIClient(string baseUrl)
        {
            this.baseUrl = baseUrl;
        }

        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求Url</param>
        /// <param name="data">数据</param>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public virtual T Get<T>(string url, IDictionary<string, string> data = null, string mediaType = MediaType.json)
            where T : class, new()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

                string requestUrl = baseUrl + url;
                CreateUrlParams(data, ref requestUrl);

                using (HttpResponseMessage response = client.GetAsync(requestUrl).Result)
                {
                    T result = GetResult<T>(response);
                    return result as T;
                }
            }
        }

        /// <summary>
        /// Post
        /// </summary>
        /// <typeparam name="D">提交数据类型</typeparam>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求Url</param>
        /// <param name="data">数据</param>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public virtual T Post<D, T>(string url, D data, string mediaType = MediaType.json)
            where T : class, new()
        {
            using (HttpClient client = CreateHttpClient(mediaType))
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

                MediaTypeFormatter jsonFormatter = CreateMediaTypeFormatter(mediaType);

                string requestUrl = baseUrl + url;
                CreateUrlParams(null, ref requestUrl);

                using (HttpContent content = new ObjectContent<D>(data, jsonFormatter))
                {
                    using (HttpResponseMessage response = client.PostAsync(requestUrl, content).Result)
                    {
                        T result = GetResult<T>(response);
                        return result as T;
                    }
                }
            }

        }

        /// <summary>
        /// Post
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="data">数据</param>
        /// <param name="url">请求Url</param>
        /// <param name="mediaType"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public virtual T Post<T>(string url, IDictionary<string, string> data, string mediaType = MediaType.json, Encoding encoding = null)
            where T : class, new()
        {
            using (HttpClient client = CreateHttpClient(mediaType))
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

                MediaTypeFormatter mediaTypeFormatter = CreateMediaTypeFormatter(mediaType);

                string requestUrl = baseUrl + url;
                CreateUrlParams(data, ref requestUrl);

                using (HttpContent content = new ObjectContent<IDictionary<string, string>>(data, mediaTypeFormatter))
                {
                    using (HttpResponseMessage response = client.PostAsync(requestUrl, content).Result)
                    {
                        T result = GetResult<T>(response);
                        return result as T;
                    }
                }
            }
        }

        /// <summary>
        /// Put
        /// </summary>
        /// <typeparam name="D">提交数据类型</typeparam>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求Url</param>
        /// <param name="data">数据</param>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public virtual T Put<D, T>(string url, D data, string mediaType = MediaType.json)
            where T : class, new()
        {
            using (HttpClient client = CreateHttpClient(mediaType))
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

                MediaTypeFormatter jsonFormatter = CreateMediaTypeFormatter(mediaType);

                string requestUrl = baseUrl + url;
                CreateUrlParams(null, ref requestUrl);

                using (HttpContent content = new ObjectContent<D>(data, jsonFormatter))
                {
                    using (HttpResponseMessage response = client.PutAsync(requestUrl, content).Result)
                    {
                        T result = GetResult<T>(response);
                        return result as T;
                    }
                }
            }

        }

        /// <summary>
        /// Put
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求Url</param>
        /// <param name="data">数据</param>
        /// <param name="mediaType"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public virtual T Put<T>(string url, IDictionary<string, string> data, string mediaType = MediaType.json, Encoding encoding = null)
            where T : class, new()
        {
            using (HttpClient client = CreateHttpClient(mediaType))
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

                MediaTypeFormatter mediaTypeFormatter = CreateMediaTypeFormatter(mediaType);

                string requestUrl = baseUrl + url;
                CreateUrlParams(data, ref requestUrl);

                using (HttpContent content = new ObjectContent<IDictionary<string, string>>(data, mediaTypeFormatter))
                {
                    using (HttpResponseMessage response = client.PutAsync(requestUrl, content).Result)
                    {
                        T result = GetResult<T>(response);
                        return result as T;
                    }
                }
            }
        }

        /// <summary>
        /// Delete
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求Url</param>
        /// <param name="data">数据</param>
        /// <param name="mediaType"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public virtual T Delete<T>(string url, IDictionary<string, string> data = null, string mediaType = MediaType.json, Encoding encoding = null)
            where T : class, new()
        {
            using (HttpClient client = CreateHttpClient(mediaType))
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

                MediaTypeFormatter jsonFormatter = CreateMediaTypeFormatter(mediaType);

                string requestUrl = baseUrl + url;
                CreateUrlParams(data, ref requestUrl);

                using (HttpResponseMessage response = client.DeleteAsync(requestUrl).Result)
                {
                    T result = GetResult<T>(response);
                    return result as T;
                }
            }
        }

        /// <summary>
        /// 创建参数
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private void CreateUrlParams(IDictionary<string, string> data, ref string baseUrl)
        {
            StringBuilder buffer = new StringBuilder();
            AddDefaultParameters(ref data);

            if (data != null)
            {
                int i = 0;
                foreach (string key in data.Keys)
                {
                    if (i == 0)
                    {
                        buffer.AppendFormat("{0}={1}", key, data[key]);
                        i++;
                    }
                    else
                    {
                        buffer.AppendFormat("&{0}={1}", key, data[key]);
                    }
                }
            }

            int index = baseUrl.IndexOf("?");
            if (index >= 0)
            {
                if (index < baseUrl.Length - 1)
                {
                    baseUrl += "&" + buffer.ToString();
                }
                else
                {
                    baseUrl += buffer.ToString();
                }
            }
            else
            {
                baseUrl += "?" + buffer.ToString();
            }
        }

        /// <summary>
        /// 创建HttpClient
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        private HttpClient CreateHttpClient(string mediaType = MediaType.json)
        {
            HttpClient client = new HttpClient();

            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

            return client;
        }

        /// <summary>
        /// 创建MediaTypeFormatter
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        private MediaTypeFormatter CreateMediaTypeFormatter(string mediaType = MediaType.json)
        {
            MediaTypeFormatter mediaTypeFormatter = null;
            switch (mediaType)
            {
                case MediaType.form:
                    mediaTypeFormatter = new FormUrlEncodedMediaTypeFormatter();
                    break;
                case MediaType.xml:
                    mediaTypeFormatter = new XmlMediaTypeFormatter();
                    break;
                case MediaType.json:
                default:
                    mediaTypeFormatter = new JsonMediaTypeFormatter();
                    break;
            }

            return mediaTypeFormatter;
        }

        /// <summary>
        /// 获取Result对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <returns></returns>
        private T GetResult<T>(HttpResponseMessage response)
            where T : class, new()
        {
            T result;
            if (response.IsSuccessStatusCode)
            {
                result = response.Content.ReadAsAsync<T>().Result;
                return result;
            }
            else
            {
                result = default(T);
                ErrorResult<T>(ref result, response.ReasonPhrase);
                return result;
            }
        }


        /// <summary>
        /// 添加默认参数
        /// </summary>
        /// <param name="data"></param>
        private void AddDefaultParameters(ref IDictionary<string, string> data)
        {
            //系统参数
            if (data == null)
            {
                data = new Dictionary<string, string>();
            }

            if (System.Web.HttpContext.Current != null)
            {
                var dp = DefaultParameters;
                if (dp != null && dp.Count > 0)
                {
                    foreach (var item in dp)
                    {
                        if (data.ContainsKey(item.Key)) continue;
                        data.Add(item);
                    }
                }
            }
        }
    }
}
