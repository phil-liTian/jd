using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace YiJia.Tenant.API.Util
{
    public class HttpRequestClient
    {
        //private static HttpRequestClient _instance = null;

        //static HttpRequestClient()
        //{
        //    _instance = new HttpRequestClient();
        //}
        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <param name="AppID"></param>
        /// <param name="privateKey"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public async Task<string> PostAsync(string url, string JsonData)
        {
            //设置HttpClientHandler的AutomaticDecompression
            var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };

            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync("", content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                //await异步读取最后的JSON（注意此时gzip已经被自动解压缩了，因为上面的AutomaticDecompression = DecompressionMethods.GZip）
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }
    }
}