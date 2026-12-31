using Newtonsoft.Json;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.OpenEntity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.ThirdParty.Service.Impl
{
    public class BaseService
    {
        #region 京东商品
        
        /// <summary>
        /// JD API 地址
        /// </summary>
        public readonly string JDdApi = ConfigurationManager.AppSettings["JDAPIBaseUrl"] != null ? ConfigurationManager.AppSettings["JDAPIBaseUrl"].ToString() : "";

        /// <summary>
        /// JD PIN
        /// </summary>
        public readonly string JDProductPin = ConfigurationManager.AppSettings["JDProductPin"] != null ? ConfigurationManager.AppSettings["JDProductPin"].ToString() : "";

        /// <summary>
        /// JDProduct AppId
        /// </summary>
        public readonly string JDProductAppId = ConfigurationManager.AppSettings["JDProductAppId"] != null ? ConfigurationManager.AppSettings["JDProductAppId"].ToString() : "";

        /// <summary>
        /// JDProduct AppSecret
        /// </summary>
        public readonly string JDProductAppSecret = ConfigurationManager.AppSettings["JDProductAppSecret"] != null ? ConfigurationManager.AppSettings["JDProductAppSecret"].ToString() : "";

        /// <summary>
        /// 服务器IP,暂时设置如此，以后京东变更时，需要提前修改
        /// </summary>
        public readonly string JDProductRefer = "http://express.openapi-t.mallcoo.cn/"; // Common.CommonUtil.GetLocalServerInfo().Item2;

        #endregion

        #region JD同城速配

        public readonly string JDSendApi = ConfigurationManager.AppSettings["JDSendUrl"]!=null?ConfigurationManager.AppSettings["JDSendUrl"].ToString():"";

        public readonly string JDSendAccess_Token = ConfigurationManager.AppSettings["JDSendAccess_Token"] != null ? ConfigurationManager.AppSettings["JDSendAccess_Token"].ToString() : "";

        public readonly string JDSendApp_key = ConfigurationManager.AppSettings["JDSendApp_key"] != null ? ConfigurationManager.AppSettings["JDSendApp_key"].ToString() : "";

        public readonly string JDSendApp_Secret = ConfigurationManager.AppSettings["JDSendApp_Secret"] != null ? ConfigurationManager.AppSettings["JDSendApp_Secret"].ToString() : "";

        #endregion

        #region 京东开普勒

        public readonly string JDCPTCustomerID = ConfigurationManager.AppSettings["JDCPTCustomerID"] != null ? ConfigurationManager.AppSettings["JDCPTCustomerID"].ToString() : "";

        public readonly string JDCPTChannelID = ConfigurationManager.AppSettings["JDCPTChannelID"] != null ? ConfigurationManager.AppSettings["JDCPTChannelID"].ToString() : "";

        public readonly string JDCPTUrl = ConfigurationManager.AppSettings["JDCPTUrl"] != null ? ConfigurationManager.AppSettings["JDCPTUrl"].ToString() : "";

        /// <summary>
        /// 应用的app_key
        /// </summary>
        public readonly string JDCPTApp_key = ConfigurationManager.AppSettings["JDCPTApp_key"] != null ? ConfigurationManager.AppSettings["JDCPTApp_key"].ToString() : "";

        public readonly string JDCPTApp_Secret = ConfigurationManager.AppSettings["JDCPTApp_Secret"] != null ? ConfigurationManager.AppSettings["JDCPTApp_Secret"].ToString() : "";

        #region JCQ配置

        public readonly string JCQApp_key = ConfigurationManager.AppSettings["JCQApp_key"] != null ? ConfigurationManager.AppSettings["JCQApp_key"].ToString() : "";

        public readonly string JCQApp_Secret = ConfigurationManager.AppSettings["JCQApp_Secret"] != null ? ConfigurationManager.AppSettings["JCQApp_Secret"].ToString() : "";

        #endregion

        #endregion

        #region 京东开普勒

        public readonly string JDWorldwideCustomerID = ConfigurationManager.AppSettings["JDWorldwideCustomerID"] != null ? ConfigurationManager.AppSettings["JDWorldwideCustomerID"].ToString() : "";

        public readonly string JDWorldwideChannelID = ConfigurationManager.AppSettings["JDWorldwideChannelID"] != null ? ConfigurationManager.AppSettings["JDWorldwideChannelID"].ToString() : "";

        public readonly string JDWorldwideUrl = ConfigurationManager.AppSettings["JDWorldwideUrl"] != null ? ConfigurationManager.AppSettings["JDWorldwideUrl"].ToString() : "";

        /// <summary>
        /// 应用的app_key
        /// </summary>
        public readonly string JDWorldwideApp_key = ConfigurationManager.AppSettings["JDWorldwideApp_key"] != null ? ConfigurationManager.AppSettings["JDWorldwideApp_key"].ToString() : "";

        public readonly string JDWorldwideApp_Secret = ConfigurationManager.AppSettings["JDWorldwideApp_Secret"] != null ? ConfigurationManager.AppSettings["JDWorldwideApp_Secret"].ToString() : "";

        #region JCQ配置

        public readonly string JCQ_Worldwide_App_key = ConfigurationManager.AppSettings["JCQApp_key"] != null ? ConfigurationManager.AppSettings["JCQApp_key"].ToString() : "";

        public readonly string JCQ_Worldwide_App_Secret = ConfigurationManager.AppSettings["JCQApp_Secret"] != null ? ConfigurationManager.AppSettings["JCQApp_Secret"].ToString() : "";

        #endregion

        #endregion



        #region init
        /// <summary>
        /// 京东江湖商品AccessToken获取
        /// </summary>
        public JDAccessTokenRepository JDAccessTokenRepository
        {
            get { return RepositoryContainer.Resolve<JDAccessTokenRepository>(); }
        }

        #endregion

        #region  JD 公共参数Header头处理
        public Dictionary<string, string> GetRequestHeaders()
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();
            
            var AccessToken = JDAccessTokenRepository.GetAccessToken();
            
            headers.Add("accessToken", AccessToken);//需要从数据库获取
            headers.Add("appId", JDProductAppId);

            return headers;
        }

        public Dictionary<string, string> GetRequestHeaders2()
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();
            
            headers.Add("appSecret", JDProductAppSecret);
            headers.Add("appId", JDProductAppId);
            headers.Add("Referer", JDProductRefer);

            return headers;
        }

        public string GetRequestJson(object request,bool isSpecfiedJson=false)
        {
            var dictionary = CommonUtil.JsonToDictionary(CommonUtil.ToJson(request));

            var requestJson = "[" + CommonUtil.ToJson(dictionary) + "]";
            if (isSpecfiedJson)
            {
                var list = new List<object>();
                foreach (var item in dictionary)
                {
                    list.Add(item.Value);
                }
                requestJson = CommonUtil.ToJson(list);
            }

            return requestJson;
        }

        /// <summary>
        /// 获取公用参数
        /// </summary>
        /// <param name="methodName"></param>
        /// <returns></returns>
        public SortedDictionary<string, string> GetCommonParams(string methodName)
        {
            SortedDictionary<string, string> param = new SortedDictionary<string, string>();

            var app_key = "";//配置化处理
            var access_token = "";//配置花处理

            //参数
            param.Add("app_key", app_key);
            param.Add("access_token", access_token);
            param.Add("format", "json");
            param.Add("v", "1.0");
            param.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            param.Add("method", methodName);

            return param;
        }


        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="parameters">组成签名的参数</param>
        /// <param name="appSecret">secret</param>
        /// <param name="accessToken">token</param>
        /// <returns></returns>
        public static string GetSign(SortedDictionary<string, string> parameters, string appSecret, string accessToken = "")
        {
            //参数排序
            var str = new StringBuilder();
            foreach (var kv in parameters)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                {
                    str.Append(kv.Key).Append(kv.Value);
                }
            }
            // 使用MD5加密转大写
            var result = EncryptMD5(str + appSecret).ToUpper();
            return result;
        }

        /// <summary>
        /// 获取签名 - 用于获取AccessToken 和刷新 AccessToken
        /// </summary>
        /// <param name="grantType"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public string GetSignForAccessToken(string grantType, string timestamp)
        {
            var result = EncryptMD5(JDProductAppId + JDProductAppSecret + grantType + timestamp).ToUpper();
            return result;
        }

        ///<summary>
        /// 给一个字符串进行MD5加密
        ///</summary>
        ///<param name="strText">待加密字符串</param>
        ///<returns>加密后的字符串</returns>
        public static string EncryptMD5(string strText)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(strText));

            return string.Join("", hashBytes.Select(i => i.ToString("x2")));
        }

        /// <summary>
        /// 生成请求连接地址
        /// </summary>
        /// <param name="url"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public static string BuildGetUrl(string url, SortedDictionary<string, string> param)
        {
            var strMsg = new StringBuilder();
            foreach (var item in param)
            {
                if (item.Key == "360buy_param_json")
                {
                    strMsg.AppendFormat(@"&{0}={1}",item.Key, HttpUtility.UrlEncode(item.Value, Encoding.UTF8));
                }
                else
                {
                    strMsg.AppendFormat(@"&{0}={1}", HttpUtility.UrlDecode(item.Key, Encoding.UTF8), HttpUtility.UrlDecode(item.Value, Encoding.UTF8));
                }
            }
            //?. 是C#6.0的语法，叫Null-Conditional Operator（null条件运算符）
            // 我们经常需要判断对象是否为null（不判断就会报异常System.NullReferenceException之类的信息）
            if (url?.IndexOf("?") != -1)
            {
                url += "&" + strMsg;
            }
            else
            {
                url += "?" + strMsg;
            }

            url = url.Replace("?&", "?");

            return url.ToString();
        }

        /// <summary>
        /// 生成请求连接地址
        /// </summary>
        /// <param name="url"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public static string BuildGetUrlObject(string url, Dictionary<string, object> param)
        {
            var strMsg = new StringBuilder();
            foreach (var item in param)
            {
                if (item.Key == "360buy_param_json")
                {
                    strMsg.AppendFormat(@"&{0}={1}", item.Key, HttpUtility.UrlEncode(item.Value.ToString(), Encoding.UTF8));
                }
                else
                {
                    strMsg.AppendFormat(@"&{0}={1}", HttpUtility.UrlDecode(item.Key, Encoding.UTF8), HttpUtility.UrlDecode(item.Value.ToString(), Encoding.UTF8));
                }
            }
            //?. 是C#6.0的语法，叫Null-Conditional Operator（null条件运算符）
            // 我们经常需要判断对象是否为null（不判断就会报异常System.NullReferenceException之类的信息）
            if (url?.IndexOf("?") != -1)
            {
                url += "&" + strMsg;
            }
            else
            {
                url += "?" + strMsg;
            }

            url = url.Replace("?&", "?");

            return url.ToString();
        }

        #endregion


        #region  JD京东速递 公共参数Header头处理
        public Dictionary<string, string> GetRequestHeadersJDSend()
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();

            return headers;
        }

        /// <summary>
        /// 获取公用参数
        /// </summary>
        /// <param name="methodName"></param>
        /// <returns></returns>
        public SortedDictionary<string, string> GetCommonParamsJDSend(string methodName,string requestJson)
        {
            SortedDictionary<string, string> param = new SortedDictionary<string, string>();

            //公共参数
            param.Add("access_token", JDSendAccess_Token);
            param.Add("app_key", JDSendApp_key);
            param.Add("method", methodName);
            param.Add("param_json", requestJson);
            param.Add("timestamp",DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss")); //ToString("yyyy-MM-dd HH:mm:ss"));
            param.Add("v", "2.0");

            //生成签名
            string sign = GetSignJDSend(param, JDSendApp_Secret);
            param.Add("sign", sign);

            param.Remove("param_json");//签名成功之后移除掉param_json
            return param;
        }
        
        /// <summary>
        /// 获取签名,京东速配的签名方式
        /// </summary>
        /// <param name="parameters">组成签名的参数</param>
        /// <param name="appSecret">secret</param>
        /// <param name="accessToken">token</param>
        /// <returns></returns>
        public static string GetSignJDSend(SortedDictionary<string, string> parameters, string appSecret, string accessToken = "")
        {
            //参数排序
            var str = new StringBuilder();
            foreach (var kv in parameters)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                {
                    str.Append(kv.Key).Append(kv.Value);
                }
            }
            // 使用MD5加密转大写
            var result = EncryptMD5(appSecret + str + appSecret).ToUpper();
            return result;
        }
        #endregion

        #region JD开普勒 公共参数Header头处理

        public string GetCPTRequestJson(object request)
        {
            var dictionary = CommonUtil.JsonToDictionary(CommonUtil.ToJson(request));

            var requestJson =  CommonUtil.ToJson(request);
           
            return requestJson;
        }

        /// <summary>
        /// 获取公用参数
        /// </summary>
        /// <param name="methodName"></param>
        /// <returns></returns>
        public SortedDictionary<string, string> GetCommonParamsJDCPT(string methodName, string requestJson, bool needAccessToken, string accessToken)
        {
            SortedDictionary<string, string> param = new SortedDictionary<string, string>();

            //公共参数
            if (needAccessToken)
            {
                param.Add("access_token", accessToken);
            }

            param.Add("app_key", JDCPTApp_key);
            param.Add("method", methodName);
            param.Add("360buy_param_json", requestJson);
            param.Add("timestamp", DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"));
            param.Add("v", "2.0");
           
            //生成签名
            string sign = GetSignJDCPT(param, JDCPTApp_Secret);
            param.Add("sign", sign); 

            return param;
        }

        /// <summary>
        /// 获取签名,京东开普勒的签名方式
        /// </summary>
        /// <param name="parameters">组成签名的参数</param>
        /// <param name="appSecret">secret</param>
        /// <param name="accessToken">token</param>
        /// <returns></returns>
        public static string GetSignJDCPT(SortedDictionary<string, string> parameters, string appSecret, string accessToken = "")
        {
            //参数排序
            var str = new StringBuilder();
            foreach (var kv in parameters)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                {
                    str.Append(kv.Key).Append(kv.Value);
                }
            }
            // 使用MD5加密转大写
            var result = EncryptMD5(appSecret + str + appSecret).ToUpper();
            return result;
        }

        #endregion

        #region JCQ MQ 处理
        public Dictionary<string, string> JCQ_GetReqHeaders()
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();

            headers.Add("accessKey", JCQApp_key);
            headers.Add("dateTime", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"));
            return headers;
        }

        /// <summary>
        /// 获取签名源串
        /// </summary>
        /// <param name="headerDic"></param>
        /// <param name="getMsgParasDic"></param>
        /// <returns></returns>
        public SortedDictionary<string, string> JCQ_GetSignResouce(Dictionary<string, string> headerDic, Dictionary<string,object> getMsgParasDic)
        {
            SortedDictionary<string, string> param = new SortedDictionary<string, string>();
            foreach (var item in headerDic)
            {
                param.Add(item.Key, item.Value);
            }

            foreach (var item in getMsgParasDic)
            {
                param.Add(item.Key, item.Value.ToString());
            }
            return param;
        }

        /// <summary>
        /// JCQ签名
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public string JCQ_GetSign(SortedDictionary<string, string> parameters)
        {
            //参数排序
            var str = new StringBuilder();
            int index = 0;
            foreach (var kv in parameters)
            {
                if (index == 0)
                {
                    str.AppendFormat(@"{0}={1}", kv.Key, kv.Value);
                }
                else
                {
                    str.AppendFormat(@"&{0}={1}", kv.Key, kv.Value);
                }
                index++;
            }

            var signStr = HMACSHA1TextNew(str.ToString(), JCQApp_Secret);
            return signStr;
        }

        /// <summary>
        /// HMACSHA1加密 + Base64转码
        /// </summary>
        /// <param name="text"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string HMACSHA1TextNew(string text, string key)
        {
            //HMACSHA1加密
            HMACSHA1 hmacsha1 = new HMACSHA1();
            hmacsha1.Key = Encoding.UTF8.GetBytes(key);
            byte[] dataBuffer = Encoding.UTF8.GetBytes(text);
            byte[] hashBytes = hmacsha1.ComputeHash(dataBuffer);
            return Convert.ToBase64String(hashBytes);
        }


        /// <summary>
        /// HMACSHA1加密
        /// </summary>
        /// <param name="text"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string HMACSHA1Text(string text, string key)
        {
            //HMACSHA1加密
            HMACSHA1 hmacsha1 = new HMACSHA1();
            hmacsha1.Key = System.Text.Encoding.UTF8.GetBytes(key);

            byte[] dataBuffer = System.Text.Encoding.UTF8.GetBytes(text);
            byte[] hashBytes = hmacsha1.ComputeHash(dataBuffer);

            var enText = new StringBuilder();
            foreach (byte iByte in hashBytes)
            {
                enText.AppendFormat("{0:x2}", iByte);
            }
            return enText.ToString();

        }
        /// <summary>
        /// Base64编码
        /// </summary>
        /// <param name="code_type">utf-8</param>
        /// <param name="code"></param>
        /// <returns></returns>
        public string EncodeBase64(string code_type, string code)
        {
            string encode = "";
            byte[] bytes = Encoding.GetEncoding(code_type).GetBytes(code);
            try
            {
                encode = Convert.ToBase64String(bytes);
            }
            catch
            {
                encode = code;
            }
            return encode;
        }
        #endregion
    }
}
