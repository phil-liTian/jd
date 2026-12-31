using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace OuterApi.Util
{
    public static class Tool
    {
        private const string HttpContext = "MS_HttpContext";

        /// <summary>
        /// 获取请求IP
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetRequestIP(HttpRequestMessage request)
        {
            if (request.Properties.ContainsKey(HttpContext))
            {
                dynamic ctx = request.Properties[HttpContext];
                if (ctx != null)
                {
                    return ctx.Request.UserHostAddress == "::1" ? "127.0.0.1" : ctx.Request.UserHostAddress;
                }
            }

            return null;
        }

        /// <summary>
        /// 哈希加密算法
        /// </summary>
        /// <param name="hashAlgorithm"> 所有加密哈希算法实现均必须从中派生的基类 </param>
        /// <param name="input"> 待加密的字符串 </param>
        /// <param name="encoding"> 字符编码 </param>
        /// <returns></returns>
        private static string HashEncrypt(HashAlgorithm hashAlgorithm, string input, Encoding encoding, bool Base64 = false)
        {
            var data = hashAlgorithm.ComputeHash(encoding.GetBytes(input));
            if (Base64 == true)
            {
                return Convert.ToBase64String(data);
            }
            return BitConverter.ToString(data).Replace("-", "");
        }
        public static string HMACSHA256Encrypt(string input, string key, Encoding encoding, bool isBase64 = false)
        {
            return HashEncrypt(new HMACSHA256(encoding.GetBytes(key)), input, encoding, isBase64);
        }

        public static string SHA256Encrypt(string input, Encoding encoding, bool isBase64 = false)
        {
            return HashEncrypt(SHA256.Create(), input, encoding, isBase64);
        }

        public static long Timestamp(DateTime time)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0));
            return (time.Ticks - startTime.Ticks) / 10000; 
        }
    }
}