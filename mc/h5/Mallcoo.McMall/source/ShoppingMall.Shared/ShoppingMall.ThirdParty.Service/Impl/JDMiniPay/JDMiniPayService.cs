using Repository.IEntity;
using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.ThirdParty.Service.Impl.McMedal;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Service;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Impl.JDMiniPay.Response;
using ShoppingMall.Enum;
using Newtonsoft.Json;
using ShoppingMall.ThirdParty.Service.Impl.JDMiniPay.Request;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Security.Cryptography;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using Org.BouncyCastle.Utilities.Encoders;
using ShoppingMall.Web.Util.Encrypt;
using System.Net.Http;
using System.Net;
using Jd.ACES;

namespace ShoppingMall.ThirdParty.Service.Impl.JDMiniPay
{
    /// <summary>
    /// 京东融合收银台
    /// </summary>
    public class JDMiniPayService
    {
        #region GetInstance

        private static Lazy<JDMiniPayService> _instance = new Lazy<JDMiniPayService>(() => new JDMiniPayService());
        public static JDMiniPayService GetInstance => _instance.Value;
        private JDMiniPayService()
        { }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="openId"></param>
        /// <param name="wxAppId"></param>
        /// <param name="totalAmount"></param>
        /// <param name="expiredTime">过期时间-yyyyMMddHHmmss</param>
        /// <param name="productName"></param>
        /// <param name="mallId"></param>
        /// <param name="searchId"></param>
        /// <returns></returns>
        public async Task<JDMiniPayReponse> Execute(string orderTradeNo, string openId,string wxAppId,decimal totalAmount, string expiredTime, string productName, long mallId,string token, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = orderTradeNo;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.JDMiniPay, "京东融合收银台", JDMiniPayConfig.Service_Url, searchId);
            var result = new JDMiniPayReponse();
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            //接口参数合成
            JDMiniPayRequest request = GetRequest(orderTradeNo, totalAmount, expiredTime, productName, openId, wxAppId, token);

            try
            {
                var httpClient=new HttpClient();
                httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.36 Edge/16.16299");
                var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.ASCII, "application/json");
                var res = httpClient.PostAsync(JDMiniPayConfig.Service_Url,content).Result;
                var resstr=res.Content.ReadAsStringAsync().Result;
                //var httpClientHandler = new HttpClientHandler()
                //{
                //    UseDefaultCredentials=true
                //};
                //var client = new HttpClient(httpClientHandler);
                //var req = new HttpRequestMessage(HttpMethod.Post, JDMiniPayConfig.Service_Url);
                //client.Timeout = new TimeSpan(0,1,30);
                //var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                //req.Content = content;
                //var response =await  client.SendAsync(req);
                //response.EnsureSuccessStatusCode();
                //var res= await response.Content.ReadAsStringAsync();
                sw.Start();
                resStr =await  HttpHelper.PostAsync(JDMiniPayConfig.Service_Url, JsonConvert.SerializeObject(request)).ConfigureAwait(false);
                result = JsonConvert.DeserializeObject<JDMiniPayReponse>(resStr);
                log.Response = resStr;
                log.Code = result.StatusCode;
                log.Desc = $"{result.MessageCode}:{result.MessageInfo}";
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new JDMiniPayReponse()
                {
                    StatusCode = "-1",
                    MessageInfo = ex.Message
                };
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(request);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

        }

        /// <summary>
        /// 组装接口数据
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="totalAmount"></param>
        /// <param name="expiredTime"></param>
        /// <param name="productName"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private JDMiniPayRequest GetRequest(string orderTradeNo, decimal totalAmount, string expiredTime, string productName, string openId, string wxAppId,string token)
        {
            var request = new JDMiniPayRequest();
            request.appId = JDMiniPayConfig.AppID;
            request.token = token;
            JDMiniPayReqInfo reqInfo=new JDMiniPayReqInfo();
            reqInfo.orderType = JDMiniPayConfig.OrderType;
            reqInfo.toType=JDMiniPayConfig.ToType;
            reqInfo.pin = JDMiniPayConfig.Pin;
            reqInfo.orderId = orderTradeNo;
            reqInfo.openId = openId;
            reqInfo.wxAppId = wxAppId;
            reqInfo.productName = productName;
            reqInfo.expiredTime= expiredTime;
            reqInfo.total = totalAmount.ToString();
            Dictionary<string, string> dict = GetDict(reqInfo);

            request.payParam = AecEncryptUtil.Encrypt(JsonConvert.SerializeObject(dict), JDMiniPayConfig.PrivateKey);

            return request;
        }

        /// <summary>
        /// 生成相关数据
        /// </summary>
        /// <param name="reqInfo"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetDict(JDMiniPayReqInfo reqInfo)
        {
            Dictionary<string, string> treeMap = new Dictionary<string, string>();
            treeMap.Add("expiredTime", reqInfo.expiredTime ?? string.Empty);
            treeMap.Add("openId", reqInfo.openId ?? string.Empty);
            treeMap.Add("orderId", reqInfo.orderId ?? string.Empty);
            treeMap.Add("orderType", reqInfo.orderType ?? string.Empty);
            treeMap.Add("pin", reqInfo.pin ?? string.Empty);
            treeMap.Add("productName", reqInfo.productName ?? string.Empty);
            treeMap.Add("skuMerchant", reqInfo.skuMerchant??string.Empty);
            treeMap.Add("toType", reqInfo.toType ?? string.Empty);
            treeMap.Add("total", reqInfo.total ?? string.Empty);
            treeMap.Add("wxAppId", reqInfo.wxAppId ?? string.Empty);
            treeMap.Add("wxAppSecret", reqInfo.wxAppSecret ?? string.Empty);
            //System.Reflection.PropertyInfo[] properties = reqInfo.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            //foreach (var item in properties)
            //{
            //    var value = item.GetValue(reqInfo);
            //    dict.Add(item.Name, value == null ? string.Empty : value.ToString());
            //}
            var jsonStr = JsonConvert.SerializeObject(treeMap);
            byte[] bytes = Encoding.UTF8.GetBytes(jsonStr);
            string base64Param = Convert.ToBase64String(bytes);
            var sign = Md5Hex(string.Concat(JDMiniPayConfig.PrivateKey, base64Param, JDMiniPayConfig.PrivateKey));
            treeMap.Add("sign", sign);
            return treeMap;
        }

        /// <summary>
        /// md5 转换
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public string Md5Hex(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
