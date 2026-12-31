using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Wechat
{
    /// <summary>
    /// 网络调用实体类
    /// </summary>
    internal class NetUtil
    {
        /// <summary>
        /// 做http或者https请求，返回固定类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public static async Task<T> NetPostRequest<T>(string url, string postData, ILitelog logger = null, string source = "MP", string appId = "")
        {
            T result = default(T);
            DateTime begin = DateTime.Now;
            byte[] bytes = Encoding.UTF8.GetBytes(postData);
            string reponseContent = string.Empty;

            WebRequest client = WebRequest.Create(url);
            client.ContentType = "application/json";

            client.Method = "POST";
            client.Timeout = 20000;//超时5s

            using (Stream newStream = client.GetRequestStream())
            {
                newStream.Write(bytes, 0, bytes.Length);
                newStream.Close();
            }

            HttpWebResponse myResponse = (HttpWebResponse)(await client.GetResponseAsync());
            string content = string.Empty;
            using (StreamReader reader = new StreamReader(myResponse.GetResponseStream(), Encoding.UTF8))
            {
                content = reader.ReadToEnd();
                reader.Close();
            }
            if (logger != null)
            {
                //record message
                logger.LogInfo(new
                {
                    Url = url,
                    RequestData = postData,
                    ResponseData = content,
                    AppId = appId
                }, "Wechat", source);
            }


            result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
            return result;
        }

        /// <summary>
        /// 做http或者https请求，返回固定类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public static async Task<T> NetPostRequestForJob<T>(string url, string postData, ILitelog logger = null, string source = "JOB", string appId = "") where T : BaseResponse
        {
            T result = default(T);
            DateTime begin = DateTime.Now;
            byte[] bytes = Encoding.UTF8.GetBytes(postData);
            string reponseContent = string.Empty;

            WebRequest client = WebRequest.Create(url);
            client.ContentType = "application/json";

            client.Method = "POST";
            client.Timeout = 20000;//超时5s

            using (Stream newStream = client.GetRequestStream())
            {
                newStream.Write(bytes, 0, bytes.Length);
                newStream.Close();
            }

            HttpWebResponse myResponse = (HttpWebResponse)(await client.GetResponseAsync());
            string content = string.Empty;
            using (StreamReader reader = new StreamReader(myResponse.GetResponseStream(), Encoding.UTF8))
            {
                content = reader.ReadToEnd();
                reader.Close();
            }
            result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
            if (logger != null && result.errcode != 1)
            {
                //record message
                logger.LogInfo(new
                {
                    Url = url,
                    RequestData = postData,
                    ResponseData = content,
                    AppId = appId
                }, "Wechat", source);
            }
            return result;
        }

        public static async Task<byte[]> NetPostRequestForByteArray(string url, string postData)
        {
            byte[] postDataBytes = Encoding.UTF8.GetBytes(postData);
            WebRequest client = WebRequest.Create(url);
            client.ContentType = "application/json";
            client.Method = "POST";
            client.Timeout = 20000;//超时5s
            using (var newStream = client.GetRequestStream())
            {
                newStream.Write(postDataBytes, 0, postDataBytes.Length);
                newStream.Close();
            }
            var myResponse = (HttpWebResponse)(await client.GetResponseAsync());
            var responseStream = myResponse.GetResponseStream();
            byte[] responseBytes = StreamToBytes(responseStream);
            return responseBytes;
        }

        /// <summary>
        /// 将数据流转为byte[]
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static byte[] StreamToBytes(Stream stream)
        {
            var bytes = new List<byte>();
            var temp = stream.ReadByte();
            while (temp != -1)
            {
                bytes.Add((byte)temp);
                temp = stream.ReadByte();
            }
            return bytes.ToArray();
        }

        /// <summary>
        /// 做http或者https请求，返回固定类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public async static Task<T> NetGetRequest<T>(string url, ILitelog logger = null, string source = "MP", string appId = "")
        {
            T result = default(T);
            WebRequest client = WebRequest.Create(url);

            client.Timeout = 20000;//超时5s
            string content = string.Empty;
            using (var stream = (await client.GetResponseAsync()).GetResponseStream())
            {
                content = new StreamReader(stream, Encoding.UTF8).ReadToEnd();
            }
            if (logger != null)
            {
                //record message
                logger.LogInfo(new
                {
                    Url = url,
                    ResponseData = content,
                    AppId = appId
                }, "Wechat", source);
            }

            result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
            return result;
        }

        public async static Task<T> NetPostHttpContentRequest<T>(string url, HttpContent httpContent, ILitelog logger = null, string source = "Service", string appId = "")
        {
            var httpResponseMessage = await SingletonProvider<HttpClient>.Instance.PostAsync(url, httpContent);
            var content = await httpResponseMessage.Content.ReadAsStringAsync();
            if (logger != null)
            {
                //record message
                logger.LogInfo(new
                {
                    Url = url,
                    ResponseData = content,
                    AppId = appId
                }, "Wechat", source);
            }
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
            return result;
        }
    }
}
