using Mc.OpenPlatform.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace OuterApi.Util
{
    /// <summary>
    /// 调用猫酷接口
    /// </summary>
    public class MallcooAPIClient
    {
        public static Dictionary<long, OpenPlatformAppInfo> openPlatformAppInfos;

        #region Post提交[异步]

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="mallID"
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async Task<string> PostAsync(long mallID, string APIName, object JsonData)
        {
            if (openPlatformAppInfos.ContainsKey(mallID))
            {
                var opAppInfo = openPlatformAppInfos[mallID];
                //string jsonData = JsonConvert.SerializeObject(JsonData);
                string jsonResult = await PostAsync(APIName, JsonData.ToString(), opAppInfo.AppID, opAppInfo.PublicKey, opAppInfo.PrivateKey);
                return jsonResult;
            }
            return "开放平台信息未配置";
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <param name="AppID"></param>
        /// <param name="privateKey"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public async Task<T> PostAsync<T>(string APIName, object Data, string AppID, string publicKey, string privateKey)
        {
            //string jsonData = JsonConvert.SerializeObject(Data);
            string jsonResult = await PostAsync(APIName, Data.ToString(), AppID, publicKey, privateKey);
            return JsonConvert.DeserializeObject<T>(jsonResult);
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <param name="AppID"></param>
        /// <param name="privateKey"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public async Task<string> PostAsync(string APIName, string JsonData, string AppID, string publicKey, string privateKey)
        {
            //时间戳
            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            //待加密字符串（顺序必须一致，大小写必须相同）
            var encryptString = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + JsonData + ",privateKey:" + privateKey + "}";
            //生成[签名字符串](使用MD516位加密)
            var sign = Mc.OpenPlatform.Util.EncryptHelper.MD5EncryptTo16(encryptString);

            //设置HttpClientHandler的AutomaticDecompression
            var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            
            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                http.DefaultRequestHeaders.Add("AppID", AppID);
                http.DefaultRequestHeaders.Add("TimeStamp", timeStamp);
                http.DefaultRequestHeaders.Add("PublicKey", publicKey);
                http.DefaultRequestHeaders.Add("Sign", sign);
                
                var response = await http.PostAsync(APIUrl + APIName, content);
                //确保HTTP成功状态值
                //response.EnsureSuccessStatusCode();
                //await异步读取最后的JSON（注意此时gzip已经被自动解压缩了，因为上面的AutomaticDecompression = DecompressionMethods.GZip）
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }

        #endregion

        #region Post提交[同步]

        /// <summary>
        /// Post提交[同步]
        /// </summary>
        /// <param name="APIName">接口名称</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <param name="AppID"></param>
        /// <param name="privateKey"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public string Post(string APIName, string JsonData, string AppID, string publicKey, string privateKey)
        {
            //时间戳
            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            //待加密字符串（顺序必须一致，大小写必须相同）
            var encryptString = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + JsonData + ",privateKey:" + privateKey + "}";
            //生成[签名字符串](使用MD516位加密)
            var sign = Mc.OpenPlatform.Util.EncryptHelper.MD5EncryptTo16(encryptString);

            //设置HttpClientHandler的AutomaticDecompression
            var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };

            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                http.DefaultRequestHeaders.Add("AppID", AppID);
                http.DefaultRequestHeaders.Add("TimeStamp", timeStamp);
                http.DefaultRequestHeaders.Add("PublicKey", publicKey);
                http.DefaultRequestHeaders.Add("Sign", sign);

                var response = http.PostAsync(APIUrl + APIName, content).Result;
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                //await异步读取最后的JSON（注意此时gzip已经被自动解压缩了，因为上面的AutomaticDecompression = DecompressionMethods.GZip）
                var result = response.Content.ReadAsStringAsync().Result;
                return result;
            }
        }

        #endregion

        #region 初始化

        private static MallcooAPIClient _instance = null;

        /// <summary>
        /// 接口地址
        /// </summary>
        private static string APIUrl { get; set; }

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static MallcooAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        /// <param name="apiUrl">接口地址</param>
        private MallcooAPIClient(string apiUrl)
        {
            APIUrl = apiUrl;
        }

        #endregion

        #region 客户端初始化

        /// <summary>
        /// 客户端初始化
        /// </summary>
        /// <param name="apiUrl">接口地址【默认值为：https://openapi10.mallcoo.cn/】 </param>
        public static void Init(string apiUrl = "https://openapi10.mallcoo.cn/")
        {
            _instance = new MallcooAPIClient(apiUrl);
        }

        /// <summary>
        /// 自动初始化
        /// </summary>
        static MallcooAPIClient()
        {
            openPlatformAppInfos = new Dictionary<long, OpenPlatformAppInfo>();
            Init();
        }

        #endregion
    }

    public class OpenPlatformAppInfo
    {
        public string AppID { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
    }
    public class OpenPlatformAppInfoJsonModel
    {
        public long MallID { get; set; }
        public OpenPlatformAppInfo AppInfo { get; set; }
    }
}