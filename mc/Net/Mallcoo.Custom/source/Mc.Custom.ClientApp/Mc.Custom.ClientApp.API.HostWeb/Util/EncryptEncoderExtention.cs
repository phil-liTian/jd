using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.Custom.ClientApp.API.HostWeb.Util
{
    public static class EncryptEncoderExtention
    {
        public static string UrlEncoder(this string s)
        {
            return HttpUtility.UrlEncode(s);
        }

        public static string Base64(this string s, Encoding encoding)
        {
            return Convert.ToBase64String(encoding.GetBytes(s));
        }

        public static string Base64(this byte[] bytes, Encoding encoding)
        {
            return Convert.ToBase64String(bytes);
        }

        #region Hash实现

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

        /// <summary>
        /// HMAC-SHA1 加密
        /// </summary>
        /// <param name="input"> 要加密的字符串 </param>
        /// <param name="key"> 密钥 </param>
        /// <param name="encoding"> 字符编码 </param>
        /// <returns></returns>
        public static string HMACSHA1Encrypt(this string input, string key, Encoding encoding)
        {
            return HashEncrypt(new HMACSHA1(encoding.GetBytes(key)), input, encoding);
        }

        /// <summary>
        /// HMAC-SHA256 加密
        /// </summary>
        /// <param name="input"> 要加密的字符串 </param>
        /// <param name="key"> 密钥 </param>
        /// <param name="encoding"> 字符编码 </param>
        /// <returns></returns>
        public static string HMACSHA256Encrypt(this string input, string key, Encoding encoding, bool isBase64 = false)
        {
            return HashEncrypt(new HMACSHA256(encoding.GetBytes(key)), input, encoding, isBase64);
        }

        public static string SHA256Encrypt(this string input, Encoding encoding, bool isBase64 = false)
        {
            return HashEncrypt(SHA256.Create(), input, encoding, isBase64);
        }


        #endregion
    }
}