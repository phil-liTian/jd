using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.Code;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using Mc.MVip.Contract.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Senparc.NeuChar.NeuralSystems;

namespace Mc.Custom.ClientApp.Service.Util
{
    public class FSE8ApiExtend
    {
        #region 无牌车进场

        /// <summary>
        /// 无牌车进场
        /// </summary>
        /// <param name="parkId">车场id</param>
        /// <param name="entranceid">车道id</param>
        /// <param name="userInfo">用户信息</param>
        /// <param name="secret">密钥</param>
        /// <returns>无牌车进场响应结果</returns>
        public static async Task<ApiResult<HttpReturn>> NoPlateFbInAsync(long mallId, string parkId, string entranceid, string userInfo)
        {
            string url = "/api/E8/no-plate/no-plate-fb-in";
            var requestData = new NoPlateFbInRequest
            {
                ParkId = parkId,
                Entranceid = entranceid,
                UserInfo = userInfo
            };
            return await PostWithSignAsync<NoPlateFbInRequest>(mallId, url, requestData, "Sim_EnterEmptyPlate");
        }


        #endregion

        #region 无牌车查询

        /// <summary>
        /// 无牌车进场
        /// </summary>
        /// <param name="parkId">车场id</param>
        /// <param name="entranceid">车道id</param>
        /// <param name="userInfo">用户信息</param>
        /// <param name="secret">密钥</param>
        /// <returns>无牌车进场响应结果</returns>
        public static async Task<ApiResult<HttpReturn>> NoPlateQueryAsync(long mallId, string userInfo)
        {
            string url = "/api/E8/no-plate/no-plate-fb";
            var requestData = new NoPlateQueryRequest
            {
                UserInfo = userInfo
            };
            return await PostWithSignAsync<NoPlateQueryRequest>(mallId, url, requestData, "Sim_QueryEmptyPlate");
        }


        #endregion

        #region 无牌车出场

        /// <summary>
        /// 无牌车出场
        /// </summary>
        /// <param name="parkId">车场id</param>
        /// <param name="entranceid">车道id</param>
        /// <param name="userInfo">用户信息</param>
        /// <param name="secret">密钥</param>
        /// <returns>无牌车出场响应结果</returns>
        public static async Task<ApiResult<HttpReturn>> NoPlateFbOutAsync(long mallId, string parkId, string entranceid, string userInfo)
        {
            string url = "/api/E8/no-plate/no-plate-fb-out";
            var requestData = new NoPlateFbOutRequest
            {
                ParkId = parkId,
                Entranceid = entranceid,
                UserInfo = userInfo
            };
            return await PostWithSignAsync<NoPlateFbOutRequest>(mallId, url, requestData, "Sim_ExitEmptyPlate");
        }

        #endregion

        #region 通用POST请求（带签名）

        /// <summary>
        /// 通用POST请求（带签名）
        /// </summary>
        /// <typeparam name="TRequest">请求类型</typeparam>
        /// <typeparam name="TResponse">响应类型</typeparam>
        /// <param name="url">完整URL</param>
        /// <param name="requestData">请求数据</param>
        /// <param name="secret">密钥</param>
        /// <returns>响应结果</returns>
        public static async Task<ApiResult<HttpReturn>> PostWithSignAsync<TRequest>(long mallId,string url, TRequest requestData, string method)
        {
            FsE8ApiParam fsE8ApiParam = new FsE8ApiParam{
                BaseUrl = "http://125.88.32.27:50014",
                Key = "b24aeb1430d3493884edfe31bfb18652",
                Secret = "nI2a6Tum"
            };
            // 查询配置
            var apiParamCnf = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallId,
                ConfigKey = "FSE8APIPARAM",
            });
            if(apiParamCnf.Code == 1 && apiParamCnf.Data !=null && !string.IsNullOrEmpty(apiParamCnf.Data.ConfigValue))
            {
                fsE8ApiParam = JsonConvert.DeserializeObject<FsE8ApiParam>(apiParamCnf.Data.ConfigValue);
            }

            url = $"{fsE8ApiParam.BaseUrl}{url}";
            string jsonData = JsonConvert.SerializeObject(requestData);
            var (sign, timestamp) = GenerateSign(jsonData, url, fsE8ApiParam.Secret);

            return await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = mallId,
                Method = method,
                Args=new List<string> { url, fsE8ApiParam.Key,timestamp.ToString(),sign, jsonData.Base64Encode() }
            });
        }

        #endregion
        /// <summary>
        /// 生成API请求签名
        /// </summary>
        /// <param name="jsonData">请求的JSON数据</param>
        /// <param name="url">请求URL</param>
        /// <param name="secret">密钥</param>
        /// <returns>签名值和时间戳的元组 (sign, timestamp)</returns>
        public static (string sign, long timestamp) GenerateSign(string jsonData, string url, string secret)
        {
            long timestamp = GetTimestamp();
            string sign = GenerateSign(jsonData, url, secret, timestamp);
            return (sign, timestamp);
        }


        /// <summary>
        /// 生成API请求签名（带自定义时间戳）
        /// </summary>
        /// <param name="jsonData">请求的JSON数据</param>
        /// <param name="url">请求URL</param>
        /// <param name="secret">密钥</param>
        /// <param name="timestamp">毫秒时间戳</param>
        /// <returns>签名值</returns>
        public static string GenerateSign(string jsonData, string url, string secret, long timestamp)
        {
            // 第1步：解析JSON并按key升序排序，拼接字符串
            string sortedParams = BuildSortedParamString(jsonData, timestamp);

            // 第2步：使用请求url拼接第1步数据
            string urlWithParams = url + sortedParams;

            // 第3步：将拼接字符串转换为大写
            string upperString = urlWithParams.ToUpper();

            // 第4步：拼接secret
            string stringToSign = upperString + secret;

            // 第5步：MD5加密
            string md5Hash = ComputeMD5(stringToSign);

            // 第6步：转换大写得到sign值
            return md5Hash.ToUpper();
        }

        /// <summary>
        /// 构建排序后的参数字符串
        /// </summary>
        /// <param name="jsonData">JSON数据</param>
        /// <param name="timestamp">毫秒时间戳</param>
        /// <returns>排序后的参数字符串</returns>
        private static string BuildSortedParamString(string jsonData, long timestamp)
        {
            var paramList = new List<KeyValuePair<string, string>>();

            if (!string.IsNullOrWhiteSpace(jsonData))
            {
                JObject json = JObject.Parse(jsonData);
                ParseJsonToParamList(json, paramList, string.Empty);
            }

            // 按key升序排序
            var sortedParams = paramList.OrderBy(p => p.Key).ToList();

            // 拼接字符串
            var sb = new StringBuilder();
            foreach (var param in sortedParams)
            {
                if (sb.Length > 0)
                {
                    sb.Append("&");
                }
                sb.Append(param.Key).Append("=").Append(param.Value);
            }
            sb.Append("&timestamp").Append("=").Append(timestamp.ToString());

            return sb.ToString();
        }

        /// <summary>
        /// 解析JSON对象到参数列表（支持基本类型：Int、Long、String、DateTime）
        /// </summary>
        /// <param name="json">JSON对象</param>
        /// <param name="paramList">参数列表</param>
        /// <param name="prefix">键前缀（用于嵌套对象）</param>
        private static void ParseJsonToParamList(JObject json, List<KeyValuePair<string, string>> paramList, string prefix)
        {
            foreach (var property in json.Properties())
            {
                string key = string.IsNullOrEmpty(prefix) ? property.Name : prefix + "." + property.Name;
                JToken value = property.Value;

                // 跳过数组和复杂对象（根据文档要求只处理四种基本类型）
                if (value.Type == JTokenType.Array || value.Type == JTokenType.Object)
                {
                    continue;
                }

                // 跳过空值
                if (value.Type == JTokenType.Null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    continue;
                }

                string strValue = value.ToString();

                // 判断是否为支持的类型
                if (IsSupportedType(value.Type, strValue))
                {
                    paramList.Add(new KeyValuePair<string, string>(key, strValue));
                }
            }
        }

        /// <summary>
        /// 判断是否为支持的类型（Int、Long、String、DateTime）
        /// </summary>
        /// <param name="tokenType">JToken类型</param>
        /// <param name="value">值字符串</param>
        /// <returns>是否支持</returns>
        private static bool IsSupportedType(JTokenType tokenType, string value)
        {
            // Integer类型
            if (tokenType == JTokenType.Integer)
            {
                // 判断是Int还是Long
                if (long.TryParse(value, out long longVal))
                {
                    return true;
                }
                return false;
            }

            // String类型
            if (tokenType == JTokenType.String)
            {
                // 检查是否为DateTime格式 yyyy-MM-dd HH:mm:ss
                if (DateTime.TryParseExact(value, "yyyy-MM-dd HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out _))
                {
                    return true;
                }
                // 普通字符串
                return true;
            }

            return false;
        }

        /// <summary>
        /// 获取当前毫秒时间戳
        /// </summary>
        /// <returns>毫秒时间戳</returns>
        private static long GetTimestamp()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        }

        /// <summary>
        /// 计算MD5哈希值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>MD5哈希值（小写）</returns>
        private static string ComputeMD5(string input)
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

    #region 无牌车进场请求

    /// <summary>
    /// 无牌车进场请求参数
    /// </summary>
    public class NoPlateFbInRequest
    {
        /// <summary>
        /// 车场id
        /// </summary>
        [JsonProperty("parkId")]
        public string ParkId { get; set; }

        /// <summary>
        /// 车道id
        /// </summary>
        [JsonProperty("entranceid")]
        public string Entranceid { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        [JsonProperty("userInfo")]
        public string UserInfo { get; set; }
    }
    #endregion


    #region 无牌车查询请求

    /// <summary>
    /// 无牌车进场请求参数
    /// </summary>
    public class NoPlateQueryRequest
    {
        /// <summary>
        /// 用户信息
        /// </summary>
        [JsonProperty("userInfo")]
        public string UserInfo { get; set; }
    }
    #endregion

    #region 无牌车出场请求


    /// <summary>
    /// 无牌车出场请求参数
    /// </summary>
    public class NoPlateFbOutRequest
    {
        /// <summary>
        /// 车场id
        /// </summary>
        [JsonProperty("parkId")]
        public string ParkId { get; set; }

        /// <summary>
        /// 车道id
        /// </summary>
        [JsonProperty("entranceid")]
        public string Entranceid { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        [JsonProperty("userInfo")]
        public string UserInfo { get; set; }
    }
    #endregion

    public class FsE8ApiParam
    {
        /// <summary>
        /// 基础域名
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// key
        public string Key { get; set; }

        /// <summary>
        /// secret
        /// </summary>
        public string Secret { get; set; }
    }
}
