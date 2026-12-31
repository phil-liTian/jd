using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace Mc.MPUserIdentity.Helper
{
    public static class Common
    {
        /// <summary>
        /// 
        /// </summary>
        public const int PasswordLength = 16;

        public static string GetToken()
        {
            var guid1 = Guid.NewGuid();
            var guid2 = Guid.NewGuid();
            var token1 = Convert.ToBase64String(guid1.ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");
            var token2 = Convert.ToBase64String(guid2.ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");
            return (token1 + token2).Substring(0, 32);
        }

        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP()
        {
            string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
            if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.UserHostAddress; }
            if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

            return ip;
        }


        /// <summary>
        /// md5加密（8, 16）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string PasswordEncryption(string s)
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

                return str.Substring(8, PasswordLength).ToUpper();
            }
        }


        #region 加密解密

        /// <summary>  
        /// 根据GUID获取19位的唯一数字序列(并发 )
        /// </summary>  
        /// <returns></returns>  
        public static long GuidToLongID()
        {
            byte[] buffer = Guid.NewGuid().ToByteArray();
            return BitConverter.ToInt64(buffer, 0);
        }
        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="message">明文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>密文</returns>
        public static string DesEncrypt(string message, string key)
        {
            return WyDesEncrypt(message, key);
            //byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            //DES des = new DESCryptoServiceProvider();
            //byte[] rgbKey = Encoding.UTF8.GetBytes(key);
            //byte[] inputByteArray = Encoding.UTF8.GetBytes(message);
            ////des.Key = Encoding.UTF8.GetBytes(key);
            //// des.IV = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }; //Encoding.UTF8.GetBytes(key);
            //des.Mode = CipherMode.CBC;

            //byte[] bytes = Encoding.UTF8.GetBytes(message);
            //byte[] resultBytes = des.CreateEncryptor(rgbKey, iv).TransformFinalBlock(bytes, 0, bytes.Length);

            //StringBuilder ret = new StringBuilder();
            //foreach (byte b in resultBytes)
            //{
            //    //Format as hex 
            //    ret.AppendFormat("{0:X2}", b);
            //}
            //string res = Convert.ToBase64String(resultBytes, 0, resultBytes.Length);
            ////string res=UnicodeEncoding.Unicode.GetString(resultBytes);
            //return res;

            ////return ret.ToString();
        }

        /// <summary>
        /// Des解密
        /// </summary>
        /// <param name="message">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public static string DesDecrypt(string message, string key)
        {
            return WyDesDecrypt(message, key);
            //DES des = new DESCryptoServiceProvider();
            //des.Key = Encoding.UTF8.GetBytes(key);
            //des.IV = Encoding.UTF8.GetBytes(key);

            //byte[] bytes = new byte[message.Length / 2];
            //for (int x = 0; x < message.Length / 2; x++)
            //{
            //    int i = (Convert.ToInt32(message.Substring(x * 2, 2), 16));
            //    bytes[x] = (byte)i;
            //}

            //byte[] resultBytes = des.CreateDecryptor().TransformFinalBlock(bytes, 0, bytes.Length);

            //return Encoding.UTF8.GetString(resultBytes.ToArray());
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

        /// <summary>
        /// DES解密
        /// dxj 2013.6.18 10:33AM 新增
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
        /// 有密码的AES加密
        /// </summary>
        /// <param name="toEncrypt"></param>
        /// <returns></returns>
        public static string Encrypt(string toEncrypt, string key, CipherMode cm = CipherMode.ECB, PaddingMode pm = PaddingMode.PKCS7)
        {
            //toEncrypt = "openid=&userid=4059&value=10&type=1";
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = cm;
            rijndaelCipher.Padding = pm;
            rijndaelCipher.KeySize = 128;
            rijndaelCipher.BlockSize = 128;

            byte[] pwdBytes = System.Text.Encoding.UTF8.GetBytes(key);
            byte[] keyBytes = new byte[16];

            int len = pwdBytes.Length;
            if (len > keyBytes.Length)
                len = keyBytes.Length;

            System.Array.Copy(pwdBytes, keyBytes, len);

            rijndaelCipher.Key = keyBytes;

            byte[] ivBytes = System.Text.Encoding.UTF8.GetBytes(key);
            rijndaelCipher.IV = ivBytes;

            ICryptoTransform transform = rijndaelCipher.CreateEncryptor();

            byte[] plainText = Encoding.UTF8.GetBytes(toEncrypt);
            byte[] cipherBytes = transform.TransformFinalBlock(plainText, 0, plainText.Length);

            var result = Convert.ToBase64String(cipherBytes);
            return result;
        }

        public static string Encode(string encryptString, string encryptKey)
        {
            byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            DESCryptoServiceProvider dCSP = new DESCryptoServiceProvider();
            byte[] rgbKey = Encoding.UTF8.GetBytes(encryptKey);
            byte[] inputByteArray = Encoding.UTF8.GetBytes(encryptString);
            MemoryStream mStream = new MemoryStream();
            CryptoStream cStream = new CryptoStream(mStream, dCSP.CreateEncryptor(rgbKey, iv), CryptoStreamMode.Write);
            cStream.Write(inputByteArray, 0, inputByteArray.Length);
            cStream.FlushFinalBlock();
            string result = Convert.ToBase64String(mStream.ToArray());
            return result;
        }


        ///// <summary>
        ///// md5加密（8, 16）
        ///// </summary>
        ///// <param name="s">需要加密的字符串</param>
        ///// <returns></returns>
        //public static string StrToMd5(string s)
        //{
        //    string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
        //    if (tt == "" || tt.Length < 30)
        //    {
        //        return string.Empty;
        //    }
        //    else
        //    {
        //        return tt.Substring(8, 16);
        //    }
        //}

        ///// <summary>
        ///// md5加密
        ///// </summary>
        ///// <param name="s">需要加密的字符串</param>
        ///// <returns></returns>
        //public static string StrToMd5ToLower(string s)
        //{
        //    System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
        //    byte[] data = System.Text.Encoding.Default.GetBytes(s);//将字符编码为一个字节序列 
        //    byte[] md5data = md5.ComputeHash(data);//计算data字节数组的哈希值 
        //    md5.Clear();
        //    string str = "";
        //    for (int i = 0; i < md5data.Length; i++)
        //    {
        //        str += md5data[i].ToString("x").PadLeft(2, '0');
        //    }
        //    return str.ToLower();
        //}

        ///// <summary>
        ///// md5加密
        ///// </summary>
        ///// <param name="s">需要加密的字符串</param>
        ///// <returns></returns>
        //public static string StrToMd5All(string s)
        //{
        //    string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
        //    if (tt == "" || tt.Length < 30)
        //    {
        //        return string.Empty;
        //    }
        //    else
        //    {
        //        return tt;
        //    }
        //}

        ///// <summary>
        ///// 返回SHA1加密后的字符串
        ///// </summary>
        ///// <param name="str">需要加密的字符串</param>
        ///// <returns></returns>
        //public static string StrToSHA1(string str)
        //{
        //    return FormsAuthentication.HashPasswordForStoringInConfigFile(str, "SHA1").ToLower();
        //}

        ///// <summary>
        ///// SHA1加密（3, 30）
        ///// </summary>
        ///// <param name="str">需要加密的字符串</param>
        ///// <returns></returns>
        //public static string StrToSHA1Ex(string str)
        //{
        //    return FormsAuthentication.HashPasswordForStoringInConfigFile(str, "SHA1").ToLower().Substring(3, 30);
        //}
        #endregion


    }
}
