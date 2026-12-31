using Mc.Custom.Entity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;

namespace Mc.Custom.MP.WebSite.Util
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
        /// des64加密(Mc.Web.Util.Common.DesEncrypt) - 返回16进制结果
        /// </summary>
        /// <param name="message">明文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>16进制密文</returns>
        public static string DES64Encrypt(this string message, string key)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                var desRes = Mc.Web.Util.Common.DesEncrypt(message, key);
                var desBytes = Encoding.UTF8.GetBytes(desRes);
                return BitConverter.ToString(desBytes).Replace("-", "").ToLower();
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
                return Encoding.Default.GetString(result, 0, result.Length);
            }
            return "";
        }
        /// <summary>  
        /// MD5加密（32位）  
        /// </summary>  
        /// <param name="EncryptString">待加密的密文</param>  
        /// <returns>加密的密文</returns>  
        public static string MD5EncryptTo32(this string EncryptString, string encoding = "UTF-8")
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            MD5 m_ClassMD5 = new MD5CryptoServiceProvider();
            string m_strEncrypt = "";
            try
            {
                m_strEncrypt = BitConverter.ToString(m_ClassMD5.ComputeHash(Encoding.GetEncoding(encoding).GetBytes(EncryptString))).Replace("-", "");
            }
            catch (ArgumentException ex) { throw ex; }
            catch (CryptographicException ex) { throw ex; }
            catch (Exception ex) { throw ex; }
            finally { m_ClassMD5.Clear(); }
            return m_strEncrypt;
        }

        /// <summary>  
        /// MD5加密（16位）  
        /// </summary>  
        /// <param name="EncryptString">需要加密的字符串</param>  
        /// <returns></returns>
        public static string MD5EncryptTo16(string EncryptString)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(EncryptString, "MD5");
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt.Substring(8, 16);
            }
        }

        /// <summary>
        /// md5加密（8, 16）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string PasswordEncryption(this string s)
        {
            using (System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider())
            {
                byte[] data = System.Text.Encoding.Default.GetBytes(s);//将字符编码为一个字节序列 
                byte[] md5data = md5.ComputeHash(data);//计算data字节数组的哈希值 
                md5.Clear();
                string str = "";
                for (int i = 0; i < md5data.Length; i++)
                {
                    str += md5data[i].ToString("x").PadLeft(2, '0');
                }

                return str.Substring(8, 16).ToUpper();
            }
        }


        public static IEnumerable<T> DistinctBy<T, TIdentity>(this IEnumerable<T> source, Func<T, TIdentity> identitySelector)
        {
            return source.Distinct(DistinctBy(identitySelector));
        }

        public static IEqualityComparer<TSource> DistinctBy<TSource, TIdentity>(Func<TSource, TIdentity> identitySelector)
        {
            return new DelegateComparer<TSource, TIdentity>(identitySelector);
        }

        private class DelegateComparer<T, TIdentity> : IEqualityComparer<T>
        {
            private readonly Func<T, TIdentity> identitySelector;

            public DelegateComparer(Func<T, TIdentity> identitySelector)
            {
                this.identitySelector = identitySelector;
            }

            public bool Equals(T x, T y)
            {
                return Equals(identitySelector(x), identitySelector(y));
            }

            public int GetHashCode(T obj)
            {
                return identitySelector(obj).GetHashCode();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetJsonString(this string content, string path)
        {
            try
            {
                var arr = path.Split('.').ToList();
                var j = JObject.Parse(content);
                JToken jToken = null;
                foreach (var item in arr)
                {
                    bool hasIndex = item.EndsWith("]");
                    if (hasIndex)
                    {
                        var key = item.TrimEnd(']');
                        var arrp = key.Split(new string[] { "[" }, StringSplitOptions.RemoveEmptyEntries);
                        key = arrp[0];
                        var index = arrp[1].ToInt32();
                        if (jToken != null)
                        {
                            jToken = jToken[index][key];
                        }
                        else
                        {
                            jToken = j[index][key];
                        }
                    }
                    else
                    {
                        if (jToken != null)
                        {
                            jToken = jToken[item];
                        }
                        else
                        {
                            jToken = j[item];
                        }
                    }
                }
                return jToken.ToString();
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 字符串转为整型
        /// （不四舍五入，直接截断）
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static int ToInt32(this object d)
        {
            if (d == null)
            {
                return 0;
            }

            int t = 0;
            //若是带有小数字符串直接截断
            var intStr = d.ToString().Contains(".") ? d.ToString().Split('.')[0] : d.ToString();
            if (Int32.TryParse(intStr, out t))
            {
                return t;
            }

            return 0;
        }

        public static ulong ToUInt64(this object d)
        {
            if (d == null)
            {
                return 0;
            }

            ulong t = 0;
            //若是带有小数字符串直接截断
            var ulongStr = d.ToString().Contains(".") ? d.ToString().Split('.')[0] : d.ToString();
            if (UInt64.TryParse(ulongStr, out t))
            {
                return t;
            }

            return 0;
        }

    }
}