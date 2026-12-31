using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebApi.Util
{
    internal class WebClientOpen
    {
        private static readonly NLog.ILogger _logger = LogManager.GetCurrentClassLogger();

        #region 初始化

        /// <summary>
        /// 提交地址
        /// </summary>
        private static string PostUrl { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        private static string AppID { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        private static string PublicKey { get; set; }

        /// <summary>
        /// 私钥
        /// </summary>
        private static string PrivateKey { get; set; }

        /// <summary>
        /// 环境类型（测试|0，预生产|1，生产|2，本地|10）
        /// </summary>
        public static int EnvironmentType { get; set; } = 10;


        /// <summary>
        /// 是否为测试
        /// </summary>
        public static bool IsTest { get; set; }

        /// <summary>
        /// 手机号码开头
        /// </summary>
        private static string[] telStarts = "134,135,136,137,138,139,150,151,152,157,158,159,130,131,132,155,156,133,153,180,181,182,183,185,186,176,187,188,189,177,178".Split(',');

        #endregion

        #region PostInit

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="postUrl">提交地址</param>
        /// <param name="appID">应用ID</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="privateKey">私钥</param>
        public static void PostInit(string postUrl = null, string appID = null, string publicKey = null, string privateKey = null)
        {
            switch (EnvironmentType)
            {
                case 0:
                    AppID = string.IsNullOrWhiteSpace(appID) ? "58a269e8697ef662904af887" : appID;
                    PostUrl = string.IsNullOrWhiteSpace(postUrl) ? "https://openapi10-t.mallcoo.cn/" : postUrl;
                    PublicKey = string.IsNullOrWhiteSpace(publicKey) ? "24880904a7906883" : publicKey;
                    PrivateKey = string.IsNullOrWhiteSpace(privateKey) ? "34f47afdeaa8c883" : privateKey;
                    IsTest = true;
                    break;
                case 1:
                    AppID = string.IsNullOrWhiteSpace(appID) ? "58b4eb293ae74f21ac07db5d" : appID;
                    PostUrl = string.IsNullOrWhiteSpace(postUrl) ? "https://openapi10-p.mallcoo.cn/" : postUrl;
                    PublicKey = string.IsNullOrWhiteSpace(publicKey) ? "1fea74bd0b70062c" : publicKey;
                    PrivateKey = string.IsNullOrWhiteSpace(privateKey) ? "3844a3f95aabad6c" : privateKey;
                    IsTest = false;
                    break;
                case 2:
                    AppID = string.IsNullOrWhiteSpace(appID) ? "58b4eb293ae74f21ac07db5d" : appID;
                    PostUrl = string.IsNullOrWhiteSpace(postUrl) ? "https://openapi10.mallcoo.cn/" : postUrl;
                    PublicKey = string.IsNullOrWhiteSpace(publicKey) ? "1fea74bd0b70062c" : publicKey;
                    PrivateKey = string.IsNullOrWhiteSpace(privateKey) ? "3844a3f95aabad6c" : privateKey;
                    IsTest = false;
                    break;
                case 10:
                    AppID = string.IsNullOrWhiteSpace(appID) ? "60a61ac9812f2c43fcaca1a4" : appID;// "58a269e8697ef662904af887" : appID;
                    PostUrl = string.IsNullOrWhiteSpace(postUrl) ? "http://openapi101-t.mallcoo.cn/" : postUrl;//
                    PublicKey = string.IsNullOrWhiteSpace(publicKey) ? "uvQozP" : publicKey;// "24880904a7906883" : publicKey;
                    PrivateKey = string.IsNullOrWhiteSpace(privateKey) ? "886c63b66b478bbf" : privateKey;// "34f47afdeaa8c883" : privateKey;
                    IsTest = true;
                    break;
            }
        }

        #endregion

        #region Post提交

        /// <summary>
        /// Post提交
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">数据</param>
        /// <returns></returns>
        public static async Task<object> Post(string APIName, string JsonData)
        {
            //时间戳
            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            //待加密字符串（顺序必须一致，大小写必须相同）
            var encryptString = "{publicKey:" + PublicKey + ",timeStamp:" + timeStamp + ",data:" + JsonData + ",privateKey:" + PrivateKey + "}";
            //生成[签名字符串](使用MD516位加密)
            var sign = Mc.Web.Util.EncryptHelper.MD5EncryptTo16V2(encryptString);

            //设置HttpClientHandler的AutomaticDecompression
            var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };

            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                http.DefaultRequestHeaders.Add("AppID", AppID);
                http.DefaultRequestHeaders.Add("TimeStamp", timeStamp);
                http.DefaultRequestHeaders.Add("PublicKey", PublicKey);
                http.DefaultRequestHeaders.Add("Sign", sign);
                //http.DefaultRequestHeaders.Add("MallID", "10008");
                try
                {
                    var response = await http.PostAsync(PostUrl + APIName, content);
                    //确保HTTP成功状态值
                    response.EnsureSuccessStatusCode();
                    //await异步读取最后的JSON（注意此时gzip已经被自动解压缩了，因为上面的AutomaticDecompression = DecompressionMethods.GZip）
                    var resultStr = await response.Content.ReadAsStringAsync();

                    var result = JsonUtil.ParseToObj(resultStr);

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "开放平台 Post 请求失败 {0}", APIName);

                    throw;
                }
            }
        }

        /// <summary>
        /// Post提交
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">数据</param>
        /// <returns></returns>
        public static async Task<JObject> Post2(string APIName, string JsonData)
        {
            //设置HttpClientHandler的AutomaticDecompression
            var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };

            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");

                try
                {
                    var response = await http.PostAsync(APIName, content);
                    //确保HTTP成功状态值
                    response.EnsureSuccessStatusCode();
                    //await异步读取最后的JSON（注意此时gzip已经被自动解压缩了，因为上面的AutomaticDecompression = DecompressionMethods.GZip）
                    var resultStr = await response.Content.ReadAsStringAsync();

                    var result = JsonUtil.ParseToJObj(resultStr);

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "开放平台 Post2 请求失败 {0}", APIName);

                    throw;
                }
            }
        }

        #endregion

    }
}