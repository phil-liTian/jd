using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.Custom.ClientApp.WebSite.Util
{
    public static class ExtendHelper
    {
        /// <summary>
        /// 获取时间戳(精确到秒)
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToSeconds(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000000).ToString();
        }

        /// <summary>
        /// 获取时间戳（精确到毫秒）
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToMilliseconds(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000).ToString();
        }

        /// <summary>
        /// des64加密
        /// </summary>
        /// <param name="message">明文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>密文</returns>
        public static string DES64Encrypt(this string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                DES des = new DESCryptoServiceProvider();
                des.Key = Encoding.Default.GetBytes(key);
                des.IV = Encoding.Default.GetBytes(key);
                des.Mode = CipherMode.ECB;////兼容其他语言的Des加密算法
                des.Padding = paddingMode;//自动补0 
                byte[] bytes = Encoding.Default.GetBytes(message);
                byte[] resultBytes = des.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
                return Convert.ToBase64String(resultBytes);
            }
            return "";
        }

        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="encrypt">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public static string DES64Decrypt(this string encrypt, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            if (!string.IsNullOrWhiteSpace(encrypt))
            {
                byte[] data = Convert.FromBase64String(encrypt);
                byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.Default.GetString(result, 0, result.Length).TrimEnd('\0');
            }
            return "";
        }

        /// <summary>
        /// MD532
        /// </summary>
        /// <param name="s"></param>
        /// <param name="encoder"></param>
        /// <param name="Upper"></param>
        /// <returns></returns>
        public static string ToMd532(this string s, string encoder = "UTF-8", bool Upper = true)
        {
            if (s == null)
            {
                return string.Empty;
            }
            var encoding = Encoding.GetEncoding(encoder);
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(encoding.GetBytes(s));
            string mdsStr = string.Join("", bytes.Select(b => b.ToString("X2")));
            if (Upper == false)
            {
                return mdsStr.ToLower();
            }
            return mdsStr;
        }

    }
}