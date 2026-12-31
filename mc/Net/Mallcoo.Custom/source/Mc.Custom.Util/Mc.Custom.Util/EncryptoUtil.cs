using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Util
{
    public class CryptoUtil
    {
        /// <summary>
        /// HMAC SHA256
        /// </summary>
        /// <param name="data"></param>
        /// <param name="encoding">默认使用UTF-8</param>
        /// <returns></returns>
        public static string HMAC_SHA256(string key, string data, Encoding encoding = null)
        {
            return CommonCrypto(new HMACSHA256(Encoding.UTF8.GetBytes(key)), data, encoding);
        }
        /// <summary>
        /// HMAC SHA1
        /// </summary>
        /// <param name="data"></param>
        /// <param name="encoding">默认使用UTF-8</param>
        /// <returns></returns>
        public static string HMAC_SHA1(string key, string data, Encoding encoding = null)
        {
            return CommonCrypto(new HMACSHA1(Encoding.UTF8.GetBytes(key)), data, encoding);
        }

        /// <summary>
        /// MD5 32
        /// </summary>
        /// <param name="data"></param>
        /// <param name="encoding">默认使用UTF-8</param>
        /// <returns></returns>
        public static string MD5_32(string data, Encoding encoding = null, bool isLower = true)
        {
            return CommonCrypto(MD5.Create(), data, encoding);
        }

        private static string CommonCrypto(HashAlgorithm hashAlgorithm, string data, Encoding encoding = null)
        {
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            byte[] dataBytes = encoding.GetBytes(data);
            var hashData = hashAlgorithm.ComputeHash(dataBytes);
            return BytesToHashString(hashData);
        }

        /// <summary>
        /// MD5（16位）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string MD5_16(string s, Encoding encoding, bool isLower = true)
        {
            string md5 = MD5_32(s, encoding, isLower);
            if (string.IsNullOrEmpty(md5))
            {
                return string.Empty;
            }
            var res = md5.Substring(8, 16);
            if (isLower)
            {
                return res.ToLower();
            }
            return res;
        }

        /// <summary>
        /// MD5（16位）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string MD5_16(string s, bool isLower = true)
        {
            return MD5_16(s, Encoding.UTF8, isLower);
        }

        private static string BytesToHashString(byte[] bytes)
        {
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}
