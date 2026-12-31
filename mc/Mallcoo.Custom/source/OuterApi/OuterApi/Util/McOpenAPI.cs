using Newtonsoft.Json;
using OuterApi.Models.OpenAPI;
using OuterApi.Models.OpenAPI.V1.User;
using Raven.Rpc.HttpProtocol;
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
    public class McOpenAPI
    {
        #region 静态单例
        #region 初始化

        private static McOpenAPI _instance = null;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static McOpenAPI GetInstance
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
        private McOpenAPI(string apiUrl)
        {
            this.APIUrl = apiUrl;
        }

        #endregion

        #region 客户端初始化

        /// <summary>
        /// 客户端初始化
        /// </summary>
        /// <param name="apiUrl"> </param>
        public static void Init(string apiUrl)
        {
            _instance = new McOpenAPI(apiUrl);
        }

        #endregion

        #endregion

        /// <summary>
        /// 接口地址
        /// </summary>
        private string APIUrl;

        /// <summary>
        /// 根据手机号获取会员信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<GetUserAdvancedInfoByMobileResponse>> GetUserAdvancedInfoByMobileV1(GetUserAdvancedInfoByMobileParam param, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse<GetUserAdvancedInfoByMobileResponse>>("User/AdvancedInfo/v1/Get/ByMobile/", param, appConfig);
        }

        /// <summary>
        /// 手机号直接开通会员卡
        /// </summary>
        /// <param name="Mobile">手机号</param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<OpenUserModel>> OpenUserMallCardByByMobile(OpenByMobile param, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse<OpenUserModel>>("User/MallCard/v1/Open/ByMobile/", param, appConfig);
        }

        /// <summary>
        /// 根据手机号增加会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse> UserScorePlusByMobile(PlusBonusByMobile param, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse>("User/Score/v1/Plus/ByMobile/", param, appConfig);
        }

        /// <summary>
        /// 根据手机号扣减会员积分
        /// </summary>
        /// <param name="param"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse> UserScoreSubtractByByMobile(SubtractBonusByMobile param, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse>("User/Score/v1/Subtract/ByMobile/", param, appConfig);
        }

        /// <summary>
        /// 手机号直接开通会员卡(支持开卡字段及会员卡类型)
        /// </summary>
        /// <param name="Mobile">手机号</param>
        /// <param name="MallCardTypeID">会员卡类型（不传开卡类型为默认等级）</param>
        /// <param name="UserInfo">开卡字段信息（非标准Json字符串，需UTF-8编码，注意：bool类型全部使用 0，1；多选字段用逗号拼接 “0,1,2”</param>
        /// <returns></returns>
        public async Task<T> OpenUserMallCardByMallCardTypeID<T>(string Mobile, long? MallCardTypeID, string WXOpenID, string UserInfo, string AppID, string publicKey, string privateKey)
        {
            return await _instance.PostAsync<T>("User/MallCard/v2/Open/ByMallCardTypeID/", new { Mobile, MallCardTypeID, WXOpenID, UserInfo }, AppID, publicKey, privateKey);
        }

        /// <summary>
        /// CRM消费积分变更通知V2
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse> ScoreServiceChangeInformV2(Models.OpenAPI.V2.Score.ScoreChangeInformParam request, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse>("Score/v2/Change/Inform/", request, appConfig.AppID, appConfig.PublicKey, appConfig.PrivateKey);
        }

        /// <summary>
        /// 消费数据通知V2 - 会计算积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse> ConsumeDataInformV2(Models.OpenAPI.V2.Consume.ConsumeDataInformParam request, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse>("Consume/v2/Data/Inform/", request, appConfig.AppID, appConfig.PublicKey, appConfig.PrivateKey);
        }

        /// <summary>
        /// 执行退货退积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse> ReturnExecuteV1(Models.OpenAPI.V1.Return.ReturnExecuteParam request, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse>("Return/v1/Execute/", request, appConfig.AppID, appConfig.PublicKey, appConfig.PrivateKey);
        }

        /// <summary>
        /// 用户&会员 - 会员信息变更
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appConfig"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse> UserAdvancedInfoUpdateByThirdPartyCardID(Models.OpenAPI.V1.User.AdvancedInfo.UpdateByThirdPartyCardIDRequest request, OpenAPIAppConfig appConfig)
        {
            return await _instance.PostAsync<OpenAPIResponse>("User/AdvancedInfo/v1/Update/ByThirdPartyCardID/", request, appConfig.AppID, appConfig.PublicKey, appConfig.PrivateKey);
        }

        #region Post提交[异步]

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
            string jsonData = JsonConvert.SerializeObject(Data);
            string jsonResult = await PostAsync(APIName, jsonData, AppID, publicKey, privateKey);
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
        public async Task<T> PostAsync<T>(string APIName, object Data, OpenAPIAppConfig appConfig)
        {
            string jsonData = JsonConvert.SerializeObject(Data);
            string jsonResult = await PostAsync(APIName, jsonData, appConfig.AppID, appConfig.PublicKey, appConfig.PrivateKey);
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
            var sign = EncryptHelper.MD5_16(encryptString, isLower: false);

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
                response.EnsureSuccessStatusCode();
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
            var sign = EncryptHelper.MD5_16(encryptString);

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


    }
}