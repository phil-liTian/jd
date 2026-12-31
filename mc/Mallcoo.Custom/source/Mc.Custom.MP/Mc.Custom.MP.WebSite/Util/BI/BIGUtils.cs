using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util.BI
{
    public static class BIGUtils
    {
        #region 加密

        /// <summary>
        /// Rijndael向量16个字符
        /// </summary>
        public const string RijndaelIV = "1234567890abcdef";

        /// <summary>
        /// AES加密
        /// </summary>
        /// <param name="value"></param>
        /// <param name="key">16或32个字符</param>
        /// <returns></returns>
        public static string RijndaelEncrypt(string value, string key)
        {
            byte[] bytesResult;
            using (var rijAlg = Rijndael.Create())
            {
                var encryptor = rijAlg.CreateEncryptor(Encoding.ASCII.GetBytes(key), Encoding.ASCII.GetBytes(RijndaelIV));
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(value);
                        }
                        bytesResult = msEncrypt.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(bytesResult);
        }

        /// <summary>
        /// AES解密
        /// </summary>
        /// <param name="value"></param>
        /// <param name="key">16或32个字符</param>
        /// <returns></returns>
        public static string RijndaelDecrypt(string value, string key)
        {
            var bytesValue = Convert.FromBase64String(value);
            string result;
            using (var rijAlg = Rijndael.Create())
            {
                var decryptor = rijAlg.CreateDecryptor(Encoding.ASCII.GetBytes(key), Encoding.ASCII.GetBytes(RijndaelIV));
                using (var msDecrypt = new MemoryStream(bytesValue))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            result = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// MD5
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (var md5 = MD5.Create())
            {
                var inputBytes = Encoding.ASCII.GetBytes(input);
                var hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to hexadecimal string
                var sb = new StringBuilder();
                foreach (var b in hashBytes)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// 哈希
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string SHA256(string str)
        {
            var crypt = new SHA256Managed();
            var hash = new StringBuilder();
            var crypto = crypt.ComputeHash(Encoding.UTF8.GetBytes(str));
            foreach (var theByte in crypto)
            {
                hash.Append(theByte.ToString("x2"));
            }
            return hash.ToString();
        }

        /// <summary>
        /// unix时间戳
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static long TimeStamp(DateTime time)
        {
            var unixTimestamp = (long)(time.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            return unixTimestamp;
        }

        /// <summary>
        /// unix时间戳转日期
        /// </summary>
        /// <param name="unixTimeStamp"></param>
        /// <returns></returns>
        public static DateTime TimeStampToDateTime(long unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            var dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }

        #endregion

        #region HTTP请求

        /// <summary>
        /// 向指定接口post数据
        /// </summary>
        /// <typeparam name="ResultType">返回值反序列化类型</typeparam>
        /// <param name="interfaceName">接口地址</param>
        /// <param name="data">数据</param>
        /// <param name="timeout">超时时间(秒)</param>
        /// <returns></returns>
        public static PostResult<ResultType> PostData<ResultType>(string interfaceName, object data, int timeout = 100) where ResultType : class
        {
            ResultType _reqRet;
            var responseString = string.Empty;

            try
            {
                var postData = JsonConvert.SerializeObject(data);
                var bytes = Encoding.UTF8.GetBytes(postData);

                var request = (HttpWebRequest)WebRequest.Create(interfaceName);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.Timeout = timeout * 1000;
                request.ContentLength = bytes.Length;

                request.GetRequestStream().Write(bytes, 0, bytes.Length);
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        responseString = streamReader.ReadToEnd();
                        _reqRet = JsonConvert.DeserializeObject<ResultType>(responseString);
                    }
                }
            }
            catch (Exception e)
            {
                return new PostResult<ResultType>()
                {
                    Exception = e,
                    IsSuccess = false,
                    ResponseString = responseString.Length > 1024 * 3 ? responseString.Substring(0, 1024 * 3) : responseString
                };
            }

            return new PostResult<ResultType>()
            {
                IsSuccess = true,
                Result = _reqRet,
                ResponseString = responseString
            };
        }

        /// <summary>
        /// 用RPC的方式Post
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="baseUrl"></param>
        /// <param name="interfaceUrl"></param>
        /// <param name="data"></param>
        /// <param name="timeout">超时时间(秒)</param>
        /// <param name="extraHeaders"></param>
        /// <returns></returns>
        public static PostResult<TResult> PostData_Rpc<TResult>(string baseUrl, string interfaceUrl, object data, int timeout = 100, Dictionary<string, string> extraHeaders = null)
            where TResult : class
        {
            if (!baseUrl.EndsWith("/") && !interfaceUrl.StartsWith("/"))
            {
                baseUrl = $"{baseUrl}/";
            }

            TResult _reqRet;

            var sw = new Stopwatch();
            sw.Start();
            try
            {
                var request = new Raven.Rpc.HttpProtocol.RpcHttpClient(baseUrl, timeout: timeout * 1000);
                _reqRet = request.Post<object, TResult>(interfaceUrl, data, timeout: timeout * 1000);
            }
            catch (Exception e)
            {
                return new PostResult<TResult>() { Exception = e, IsSuccess = false };
            }

            return new PostResult<TResult>()
            {
                IsSuccess = true,
                Result = _reqRet
            };
        }

        /// <summary>
        /// Get请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static string GetData(string url, Dictionary<string, string> dic)
        {
            try
            {
                string result;
                var builder = new StringBuilder();
                builder.Append(url);
                if (dic != null && dic.Count > 0)
                {
                    builder.Append("?");
                    var i = 0;
                    foreach (var item in dic)
                    {
                        if (i > 0)
                        {
                            builder.Append("&");
                        }
                        builder.AppendFormat("{0}={1}", item.Key, item.Value);
                        i++;
                    }
                }
                var req = (HttpWebRequest)WebRequest.Create(builder.ToString());
                //添加参数
                var resp = (HttpWebResponse)req.GetResponse();
                using (var stream = resp.GetResponseStream())
                {
                    if (stream == null)
                    {
                        return string.Empty;
                    }

                    //获取内容
                    using (var reader = new StreamReader(stream))
                    {
                        result = reader.ReadToEnd();
                    }
                }

                return result;
            }
            catch (Exception e)
            {
                return default;
            }
        }

        public static string GetUrl(string url, Dictionary<string, string> queryString)
        {
            var ret = url;
            if (queryString == null || queryString.Count == 0)
            {
                return ret;
            }

            var parameters = string.Join("&", queryString.Select(x => string.Concat(x.Key, "=", x.Value)));
            ret = string.Concat(url, "?", parameters);

            return ret;
        }

        #endregion

        #region 辅助
        public static int ToIntSafe(this string target)
        {
            if (string.IsNullOrEmpty(target))
                return 0;
            return int.Parse(target);
        }

        public static Dictionary<string, object> ToSafe(this Dictionary<string, object> dic)
        {
            if (dic == null || dic.Count == 0)
                return new Dictionary<string, object>();
            return dic;
        }

        public static string GetString(this Dictionary<string, object> dic,string key)
        {
            if (dic.ContainsKey(key))
                return dic[key].ToString();
            return "";
        }

        public static int GetInt(this Dictionary<string, object> dic, string key)
        {
            if (dic.ContainsKey(key))
                return Convert.ToInt32(dic[key]);
            return 0;
        }
        #endregion
    }

    public class PostResult<ResultType>
    {
        public ResultType Result { get; set; }

        public bool IsSuccess { get; set; }

        public Exception Exception { get; set; }

        public string ResponseString { get; set; }

    }
}