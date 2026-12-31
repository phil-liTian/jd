using Mc.Custom.ClientApp.Service.McOpenAPI.McOpenAPI10ContractModel;
using Mc.Custom.Entity.MallcooOpenPlatform;
using Mc.Custom.Entity.MallcooOpenPlatform.ContractModel;
using Mc.Custom.Entity.OpenPlatform;
using Mc.Custom.WeiXin.ContractModels;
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

namespace Mc.Custom.ClientApp.Service.McOpenAPI
{
    public partial class McOpenAPI10Client
    {
        public readonly JsonSerializerSettings serializerSettings;

        #region 会员
        /// <summary>
        /// 调用开放平台获取会员卡类型
        /// </summary>
        /// <param name="AppID"></param>
        /// <param name="publicKey"></param>
        /// <param name="privateKey"></param>
        /// <returns></returns>
        public async Task<GetMallCardTypeListResult> GetMallCardTypeList(string AppID, string publicKey, string privateKey)
        {
            return await _instance.PostAsync<GetMallCardTypeListResult>("Mall/Card/v1/Get/CardTypeList", "", AppID, publicKey, privateKey);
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
        /// 手机号直接开通会员卡(支持开卡字段及会员卡类型)
        /// </summary>
        /// <param name="Mobile">手机号</param>
        /// <param name="MallCardTypeID">会员卡类型（不传开卡类型为默认等级）</param>
        /// <param name="UserInfo">开卡字段信息（非标准Json字符串，需UTF-8编码，注意：bool类型全部使用 0，1；多选字段用逗号拼接 “0,1,2”</param>
        /// <returns></returns>
        public async Task<T> OpenUserMallCardByMallCardTypeIDV2<T>(string Mobile, string UserInfo, string AppID, string publicKey, string privateKey, string WXOpenID = null, Mc.Custom.Enum.MallcooOpenPlatform.OpenUserMallCardDataSource? DataSource = null)
        {
            if (!string.IsNullOrEmpty(UserInfo))
            {
                //中文需URL编码
                UserInfo = HttpUtility.UrlEncode(UserInfo);
            }
            return await _instance.PostAsync<T>("User/MallCard/v2/Open/ByMallCardTypeID/", new { Mobile, WXOpenID, UserInfo, DataSource }, AppID, publicKey, privateKey);
        }

        /// <summary>
        /// 根据手机号获取会员信息接口
        /// </summary>
        /// <param name="Mobile">手机号</param>
        /// <returns></returns>
        public async Task<GetUserByMobileResult> GetUserByMobile(string Mobile, string AppID, string publicKey, string privateKey)
        {
            return await _instance.PostAsync<GetUserByMobileResult>("User/AdvancedInfo/v1/Get/ByMobile/", new { Mobile }, AppID, publicKey, privateKey);
        }
        #endregion

        #region 卡券
        /// <summary>
        /// 根据手机号获取会员卡券信息接口
        /// </summary>
        /// <param name="Mobile">手机号</param>
        /// <returns></returns>
        public async Task<BaseOpenPlatformModel<UserCouponsResult>> GetUserCouponsByMobile(string Mobile, string AppID, string publicKey, string privateKey)
        {
            return await _instance.PostAsync<BaseOpenPlatformModel<UserCouponsResult>>(APIUrls.GetUserCouponsByMobile, new { Mobile, MinID = 0 }, AppID, publicKey, privateKey);
        }
        #endregion

        #region BI
        /// <summary>
        /// BI事件数据导入
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appSetting"></param>
        /// <returns></returns>
        public async Task<BIEventResponse> BIEventDataImport(BIEvnetRequest request, AppSetting appSetting)
        {
            return await _instance.PostAsync<BIEventResponse>(APIUrls.BIEventDataImport, request, appSetting.AppId, appSetting.PublicKey, appSetting.PrivateKey);
        }
        /// <summary>
        /// BI事件数据导入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eventData"></param>
        /// <param name="appSetting"></param>
        /// <returns></returns>
        public async Task<BIEventResponse> BIEventDataImport<T>(T eventData, AppSetting appSetting) where T : BIEventData
        {
            var request = new BIEvnetRequest()
            {
                EventType = eventData.GetEventType(),
                EventData = HttpUtility.UrlEncode(JsonConvert.SerializeObject(eventData, serializerSettings))
            };
            return await _instance.PostAsync<BIEventResponse>(APIUrls.BIEventDataImport, request, appSetting.AppId, appSetting.PublicKey, appSetting.PrivateKey);
        }

        /// <summary>
        /// BI事件数据导入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eventData"></param>
        /// <param name="appSetting"></param>
        /// <returns></returns>
        public async Task<BIEventResponse> BIEventDataImport<T>(List<T> eventData, AppSetting appSetting) where T : BIEventData
        {
            if (eventData == null || eventData.Count == 0)
            {
                return new BIEventResponse() { Code = -1, Message = "未发起请求：事件内容为空" };
            }
            var request = new BIEvnetRequest()
            {
                EventType = eventData.First().GetEventType(),
                EventData = HttpUtility.UrlEncode(JsonConvert.SerializeObject(eventData, serializerSettings))
            };
            int tryNum = 0;
        Retry:
            tryNum++;
            try
            {
                return await _instance.PostAsync<BIEventResponse>(APIUrls.BIEventDataImport, request, appSetting.AppId, appSetting.PublicKey, appSetting.PrivateKey);
            }
            catch (Exception ex)
            {
                if (tryNum < 3)
                {
                    goto Retry;
                }
                return new BIEventResponse() { Code = -1, Message = $"请求异常|{ex.Message}" };
            }
        }

        //private void ConvertEventType<T>(BIEvnetRequest request) where T : BIEventData
        //{
        //    switch (typeof(T).Name)
        //    {
        //        case nameof(BIEvent103001):
        //            request.EventType = 103001;
        //            break;
        //        case nameof(BIEvent401002):
        //            request.EventType = 401002;
        //            break;
        //        case nameof(BIEvent909001):
        //            request.EventType = 909001;
        //            break;
        //        case nameof(BIEvent909002):
        //            request.EventType = 909002;
        //            break;
        //        case nameof(BIEvent909003):
        //            request.EventType = 909003;
        //            break;
        //    }
        //}

        #endregion

        #region 内部接口
        /// <summary>
        /// 获取开发者应用列表
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<GetAppListResult> GetAppList(long MallID, string appID, string publicKey, string privateKey)
        {
            return await _instance.PostAsync<GetAppListResult>("Dev/v1/Get/AppList/", new { MallID }, appID, publicKey, privateKey);
        }
        #endregion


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
            string jsonData = JsonConvert.SerializeObject(Data, serializerSettings);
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
        public async Task<string> PostAsync(string APIName, string JsonData, string AppID, string publicKey, string privateKey)
        {
            //时间戳
            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            //待加密字符串（顺序必须一致，大小写必须相同）
            var encryptString = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + JsonData + ",privateKey:" + privateKey + "}";
            //生成[签名字符串](使用MD516位加密)
            var sign = EncryptHelper.MD5EncryptTo16(encryptString);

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
            var sign = EncryptHelper.MD5EncryptTo16(encryptString);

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