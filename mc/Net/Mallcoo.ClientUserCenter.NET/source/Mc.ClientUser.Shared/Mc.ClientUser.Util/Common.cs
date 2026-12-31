using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.ClientUser.Util
{
    public static class Common
    {
        public static string DesKey = "1f6d6555-b46c-438c-97ee-f4c341949ddb";
        public static string GetToken()
        {
            var guid1 = Guid.NewGuid();
            var guid2 = Guid.NewGuid();
            var token1 = Convert.ToBase64String(guid1.ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");
            var token2 = Convert.ToBase64String(guid2.ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");
            return (token1 + token2).Substring(0, 32);
        }

        #region 根据地址和post数据得到返回值(UTF-8)
        /// <summary>
        /// 根据地址和post数据得到返回值(UTF-8)
        /// </summary>
        /// <param name="url">URL地址</param>
        /// <param name="postString">POST数据</param>
        /// <returns></returns>
        public static string GetReponseByURL(string url, string postString, string method = "GET", string contentType = "application/x-www-form-urlencoded")
        {
            return GetReponseByURL(url, postString, Encoding.GetEncoding("utf-8"), method, contentType);
        }
        /// <summary>
        /// 根据地址和post数据得到返回值
        /// </summary>
        /// <param name="url">URL地址</param>
        /// <param name="postString">POST数据</param>
        /// <param name="encoding">字符串编码</param>
        /// <returns></returns>
        public static string GetReponseByURL(string url, string postString, Encoding encoding, string method = "GET", string contentType = "application/x-www-form-urlencoded")
        {
            try
            {
                WebClient client = new WebClient();
                client.Headers.Add("Content-Type", contentType);

                if (method == "POST")
                {
                    byte[] postData = encoding.GetBytes(postString);
                    client.Headers.Add("ContentLength", postData.Length.ToString());
                    byte[] responseData = client.UploadData(url, "POST", postData);

                    return encoding.GetString(responseData);
                }
                else
                {
                    url += "?" + postString;
                    client.Encoding = encoding;
                    string responseData = client.DownloadString(url);
                    return responseData;
                }


            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private static void Client_UploadFileCompleted(object sender, UploadFileCompletedEventArgs e)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 获取IP地址
        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP()
        {
            try
            {
                string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.UserHostAddress; }
                if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

                return ip;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        #endregion

        #region des 加密 解密
        ///// <summary>
        ///// Des解密
        ///// </summary>
        ///// <param name="message">密文</param>
        ///// <param name="key">密钥(8位长度的字符串)</param>
        ///// <returns>明文</returns>
        //public static string DesDecrypt(string message, string key)
        //{
        //    return WyDesDecrypt(message, key);
        //}
        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="value">要解密的以Base64</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>已解密的字符串。</returns>
        public static string WyDesDecrypt(string value, string key)
        {
            value = value.Replace(" ", "+");
            byte[] inputByteArray = Convert.FromBase64String(value);
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];

                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);

                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                string str = Encoding.UTF8.GetString(ms.ToArray());
                ms.Close();
                return str;
            }
        }

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="value">要加密的字符串。</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>以Base64格式返回的加密字符串。</returns>
        public static string WyDesEncrypt(string value, string key)
        {
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] inputByteArray = Encoding.UTF8.GetBytes(value);
                byte[] keyByteArray = new byte[8];

                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);

                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                string str = Convert.ToBase64String(ms.ToArray());
                ms.Close();
                return str;
            }
        }
        #endregion

        #region md5加密
        /// <summary>
        /// md5加密（8, 16）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        [Obsolete("更换新版MD5加密方式", error: false)]
        public static string StrToMd5(string s)
        {
            using (var md5 = MD5.Create())
            {
                var result = md5.ComputeHash(Encoding.UTF8.GetBytes(s));
                var strResult = BitConverter.ToString(result);
                var tt = strResult.Replace("-", "").ToUpper();
                if (tt == "" || tt.Length < 30)
                {
                    return string.Empty;
                }
                return tt.Substring(8, 16);
            }
        }
        #endregion

        #region 生成字母||数字的随机数
        /// <summary>
        /// 生成字母+数字的随机数
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string GenerationRandomNums(int length)
        {
            char[] Pattern = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            string result = "";
            int n = Pattern.Length;
            System.Random random = new Random(~unchecked((int)DateTime.Now.Ticks));
            for (int i = 0; i < length; i++)
            {
                int rnd = random.Next(0, n);
                result += Pattern[rnd];
            }
            return result;
        }

        /// <summary>
        /// 生成数字的随机数
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string GenerationRandomNum(int length)
        {
            char[] Pattern = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            string result = "";
            int n = Pattern.Length;
            System.Random random = new Random(~unchecked((int)DateTime.Now.Ticks));
            for (int i = 0; i < length; i++)
            {
                int rnd = random.Next(0, n);
                result += Pattern[rnd];
            }
            return result;
        }
        #endregion

        private static string environmentType;
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                if (environmentType == null)
                {
                    environmentType = ConfigurationManager.AppSettings["EnvironmentType"];
                }
                return environmentType;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        public static string DomainFormat(string domain, string environment = null)
        {
            if (string.IsNullOrWhiteSpace(domain))
                return domain;

            //环境
            if (string.IsNullOrWhiteSpace(environment))
            {
                environment = EnvironmentType;
            }

            string placeholder = GetPlaceholder(environment);
            var res = domain.Replace("{env}", placeholder);

            return res;
        }

        /// <summary>
        /// 获取占位符
        /// </summary>
        /// <param name="environment"></param>
        /// <returns></returns>
        public static string GetPlaceholder(string environment)
        {
            string placeholder = null;
            switch (environment)
            {
                //case "0":
                //case "10":
                //    placeholder = "-t";
                //    break;

                case "1":
                    placeholder = "-p";
                    break;

                case "2":
                    placeholder = "";
                    break;

                default:
                    placeholder = "-t";
                    break;
            }

            return placeholder;
        }

        //生成随机用户名，数字和字母组成,  
        public static string GetStringRandom(int length)
        {
            List<int> numlist = new List<int> { 1, 2, 3, 5, 6, 7, 8, 9 };
            String val = "";
            Random random = new Random();

            //参数length，表示生成几位随机数  
            for (int i = 0; i < length; i++)
            {
                String charOrNum = random.Next(2) % 2 == 0 ? "char" : "num";
                //输出字母还是数字  
                if ("char".Equals(charOrNum))
                {
                    //输出是大写字母还是小写字母  
                    int temp = random.Next(2) % 2 == 0 ? 65 : 97;
                    val += (char)(random.Next(26) + temp);
                }
                else if ("num".Equals(charOrNum))
                {

                    val += numlist[random.Next(8)];
                }
            }
            return val;
        }

        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// <returns></returns>
        public static string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }

        #region { AES加解密 }

        
        /// <summary>
        /// AES encrypt
        /// </summary>
        public static string AesEncrypt(string data, string key, string iv)
        {
            if (data == null)
                return null;

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key));
            if (string.IsNullOrWhiteSpace(iv))
                throw new ArgumentNullException(nameof(iv));

            // Create an Aes object, with the specified key and IV.
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = Encoding.UTF8.GetBytes(iv);

            // Create the streams used for encryption.
            using var msEncrypt = new MemoryStream();
            // Create an encryptor to perform the stream transform.
            using var csEncrypt = new CryptoStream(msEncrypt, aes.CreateEncryptor(aes.Key, aes.IV), CryptoStreamMode.Write);
            using (var swEncrypt = new StreamWriter(csEncrypt))
                swEncrypt.Write(data);

            var encrypted = msEncrypt.ToArray();
            return Convert.ToBase64String(encrypted, Base64FormattingOptions.None);
        }

        /// <summary>
        /// AES Decrypt
        /// </summary>
        public static string AesDecrypt(string data, string key, string iv)
        {
            if (data == null)
                return null;

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key));
            if (string.IsNullOrWhiteSpace(iv))
                throw new ArgumentNullException(nameof(iv));

            // Create an Aes object with the specified key and IV.
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = Encoding.UTF8.GetBytes(iv);

            // Create the streams used for decryption.
            using var msDecrypt = new MemoryStream(Convert.FromBase64String(data));
            // Create a decryptor to perform the stream transform.
            using var csDecrypt = new CryptoStream(msDecrypt, aes.CreateDecryptor(aes.Key, aes.IV), CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);
            // Read the decrypted bytes from the decrypting stream and place them in a string.
            return srDecrypt.ReadToEnd();
        }

        #endregion
    }
}
