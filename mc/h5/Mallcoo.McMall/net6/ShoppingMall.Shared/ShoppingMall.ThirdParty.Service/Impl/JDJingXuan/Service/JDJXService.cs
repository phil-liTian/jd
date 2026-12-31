using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Common;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service
{
    /// <summary>
    /// 京东菁选平台
    /// </summary>
    public abstract class JDJXService<TData, T> where T : JDJXBaseRequest
    {
        /// <summary>
        /// 接口地址
        /// </summary>
        protected abstract string ActionUrl { get; }

        /// <summary>
        /// 接口名称
        /// </summary>
        protected abstract string ApiName { get; }

        private JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };


        /// <summary>
        /// 方法执行
        /// </summary>
        /// <param name="param"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<JDJXBaseResponse<TData>> Execute(T request, long mallId, string searchId = "")
        {

            if (string.IsNullOrEmpty(searchId))
            {
                searchId = ActionUrl;
            }
            request.systemId = JDJingXuanBaseConfig.SystemId;
            request.secOrgNo = JDJingXuanBaseConfig.OrgNo;
            request.orgNo = JDJingXuanBaseConfig.OrgNo;
            request.projectId = JDJingXuanBaseConfig.ProjectId;
            request.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
            string requestStr = JsonConvert.SerializeObject(request);


            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.JDJingXuan, ApiName, JDJingXuanBaseConfig.Base_Url + ActionUrl, searchId);
            var result = new JDJXBaseResponse<TData>();
            string resStr = string.Empty;


            Stopwatch sw = new Stopwatch();
            try
            {
                Dictionary<string, string> requestBodyMap = GetRequestBody(request, requestStr);

                var bizMap = new Dictionary<string, string> { { "bizContent", JsonConvert.SerializeObject(requestBodyMap) } };
                string bizContent = JsonConvert.SerializeObject(bizMap);

                resStr = await HttpHelper.PostAsync(JDJingXuanBaseConfig.Base_Url + ActionUrl, bizContent);

                if (string.IsNullOrEmpty(resStr))
                {
                    throw new Exception("响应为空");
                }

                var baseResponse = JsonConvert.DeserializeObject<JDJXBaseResponse>(resStr, settings);

                if (baseResponse.status != 200)
                {
                    result.status = baseResponse.status;
                    result.message = baseResponse.message;
                    return result;
                }
                string respSignSource = JsonConvert.SerializeObject(baseResponse.data);
                if (string.IsNullOrEmpty(respSignSource))
                {
                    throw new Exception("响应内容为空");
                }

                var bizResponseMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(respSignSource, settings);
                string encBizResponse = bizResponseMap["bizResponse"];

                bool verifyResult = VerifySign(baseResponse, bizResponseMap, encBizResponse);
                if (!verifyResult)
                {
                    result.status = -1;
                    result.message = "签名验证失败";
                    Console.Write("签名验证失败:" + respSignSource);
                    return result;
                }

                resStr = GetDecryptStr(encBizResponse);
                if (string.IsNullOrWhiteSpace(resStr))
                {
                    result.status = -1;
                    result.message = "解密失败，未获取到密文";
                    Console.Write("解密失败，未获取到密文:" + respSignSource);
                    return result;
                }

                log.Response = resStr;
                result = JsonConvert.DeserializeObject<JDJXBaseResponse<TData>>(resStr, settings);
                log.Code = result.status + "";
                log.Desc = result.message;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new JDJXBaseResponse<TData>()
                {
                    status = -1,
                    message = ex.Message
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
        /// 生成请求参数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestStr"></param>
        /// <returns></returns>
        private static Dictionary<string, string> GetRequestBody(T request, string requestStr)
        {
            // 加密请求报文
            byte[] encryptBytes = JDJingXuanBaseConfig.Encrypt(Encoding.UTF8.GetBytes(requestStr), JDJingXuanBaseConfig.JdSM2PublicKey);
            string encryptRequest = Uri.EscapeDataString(Convert.ToBase64String(encryptBytes));

            // 签名
            var headerMap = new Dictionary<string, string>
                {
                    {"data", encryptRequest},
                    {"requestId", request.requestId},
                    {"version", "1.0.0"},
                    {"timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")},
                    {"orgNo", request.orgNo},
                    {"secOrgNo", request.orgNo},
                    {"systemId", request.systemId}
                };

            string signData = JDJingXuanBaseConfig.Build(headerMap);
            byte[] hmacBytes = JDJingXuanBaseConfig.Hmac(Encoding.UTF8.GetBytes(JDJingXuanBaseConfig.JdSM3SecretKey), Encoding.UTF8.GetBytes(signData));
            headerMap["sign"] = BitConverter.ToString(hmacBytes).Replace("-", "").ToLower();
            return headerMap;
        }

        /// <summary>
        /// 解密 
        /// </summary>
        /// <param name="encBizResponse"></param>
        /// <returns></returns>
        private string GetDecryptStr(string encBizResponse)
        {
            if (string.IsNullOrEmpty(encBizResponse))
            {
                return "";
            }
            try
            {
                // 解密
                string decodedResp = Uri.UnescapeDataString(encBizResponse);
                byte[] decryptedBytes = JDJingXuanBaseConfig.Decrypt(Convert.FromBase64String(decodedResp), JDJingXuanBaseConfig.OrgSM2PriKey);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"京东菁选接口解密失败：{encBizResponse}---" + ex.ToString());
                return "";
            }


        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="baseResponse"></param>
        /// <param name="bizResponseMap"></param>
        /// <param name="encBizResponse"></param>
        /// <returns></returns>
        private bool VerifySign(JDJXBaseResponse baseResponse, Dictionary<string, string> bizResponseMap, string encBizResponse)
        {
            // 验签
            var headerRespMap = new Dictionary<string, string>
            {
                {"data", encBizResponse},
                {"requestId", bizResponseMap["requestId"]},
                {"timestamp", bizResponseMap["timestamp"]},
                {"status", baseResponse.status.ToString()},
                {"message", baseResponse.message}
            };

            string sortRespKv = JDJingXuanBaseConfig.Build(headerRespMap);
            byte[] checkSignBytes = JDJingXuanBaseConfig.Hmac(Encoding.UTF8.GetBytes(JDJingXuanBaseConfig.JdSM3SecretKey), Encoding.UTF8.GetBytes(sortRespKv));
            string checkSign = BitConverter.ToString(checkSignBytes).Replace("-", "").ToLower();

            string sign = bizResponseMap["sign"];
            bool verifyResult = sign.Equals(checkSign, StringComparison.OrdinalIgnoreCase);
            return verifyResult;
        }


    }
}
