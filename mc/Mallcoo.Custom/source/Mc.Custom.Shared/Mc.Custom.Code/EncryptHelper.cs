using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Mc.Custom.Code
{
    /// <summary>
    /// 加密类
    /// </summary>
    public static class EncryptHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <param name="paddingMode"></param>
        /// <returns></returns>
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
        /// 
        /// </summary>
        /// <param name="encrypt"></param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <param name="paddingMode"></param>
        /// <returns></returns>
        public static string DES64Decrypt(this string encrypt, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            if (!string.IsNullOrWhiteSpace(encrypt))
            {
                try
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
                catch
                {

                }
            }
            return "";
        }
        #region 3des解密

        /// <summary>
        /// des 解密
        /// </summary>
        /// <param name="aStrString">加密的字符串</param>
        /// <param name="aStrKey">密钥</param>
        /// <param name="iv">解密矢量：只有在CBC解密模式下才适用</param>
        /// <param name="mode">运算模式</param>
        /// <returns>解密的字符串</returns>
        public static string Decrypt3Des(this string aStrString, string aStrKey, CipherMode mode = CipherMode.ECB, string iv = "12345678")
        {
            try
            {
                var temp = Encoding.UTF8.GetBytes(aStrKey);
                var key = new byte[8];
                temp.CopyTo(key, 0);
                var des = new DESCryptoServiceProvider
                {
                    Key = key,
                    Mode = mode,
                    Padding = PaddingMode.PKCS7
                };
                if (mode == CipherMode.CBC)
                {
                    des.IV = Encoding.UTF8.GetBytes(iv);
                }
                var desDecrypt = des.CreateDecryptor();
                var result = "";
                byte[] buffer = parseHexStr2Byte(aStrString);
                result = Encoding.UTF8.GetString(desDecrypt.TransformFinalBlock(buffer, 0, buffer.Length));
                return result;
            }
            catch (Exception e)
            {
                return string.Empty;
            }
        }

        public static byte[] parseHexStr2Byte(string hexStr)
        {
            if (hexStr.Length < 1)
            {
                return null;
            }
            byte[] result = new byte[hexStr.Length / 2];
            for (int i = 0; i < hexStr.Length / 2; i++)
            {
                int high = int.Parse(hexStr.Substring(i * 2, 1), System.Globalization.NumberStyles.HexNumber);
                int low = int.Parse(hexStr.Substring(i * 2 + 1, 1), System.Globalization.NumberStyles.HexNumber);
                result[i] = (byte)(high * 16 + low);
            }
            return result;
        }
        #endregion

        /// <summary>
        /// SHA256处理字符串
        /// </summary>
        /// <param name="param"></param>
        /// <param name="encoding">编码器</param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string SHA256String(string param, Encoding encoding, bool isLower = true)
        {
            byte[] bytes = encoding.GetBytes(param);
            byte[] hashBytes = SHA256.Create().ComputeHash(bytes);
            string hashString = BitConverter.ToString(hashBytes).Replace("-", "");
            if (true == isLower)
            {
                return hashString.ToLower();
            }
            return hashString;
        }

        /// <summary>
        /// SHA256处理字符串(UTF-8)
        /// </summary>
        /// <param name="param"></param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string SHA256String(string param, bool isLower = false)
        {
            return SHA256String(param, Encoding.UTF8, isLower);
        }

        /// <summary>
        /// MD5处理字符串
        /// </summary>
        /// <param name="param"></param>
        /// <param name="encoding">编码器</param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string MD5String(this string param, Encoding encoding, bool isLower = true)
        {
            byte[] bytes = encoding.GetBytes(param);
            byte[] hashBytes = MD5.Create().ComputeHash(bytes);
            string hashString = BitConverter.ToString(hashBytes).Replace("-", "");
            if (true == isLower)
            {
                return hashString.ToLower();
            }
            return hashString;
        }
        /// <summary>
        /// MD5处理字符串(UTF-8)
        /// </summary>
        /// <param name="param"></param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string MD5String(this string param, bool isLower = false)
        {
            return MD5String(param, Encoding.UTF8, isLower);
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

        #region AES
        /// <summary>
        /// AES-128-ECB加密 返回Base64
        /// </summary>
        /// <param name="s"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string AES128ECBEncryptBase64(string s, string key, string iv = null)
        {
            var aes = AesManaged.Create();
            aes.Mode = CipherMode.ECB;
            aes.BlockSize = 128;
            aes.KeySize = 128;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = Encoding.UTF8.GetBytes(key);
            if (!string.IsNullOrWhiteSpace(iv))
            {
                aes.IV = Encoding.UTF8.GetBytes(iv);
            }

            byte[] valueBytes = Encoding.UTF8.GetBytes(s);
            byte[] encrypted;
            using (ICryptoTransform encryptor = aes.CreateEncryptor())
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream writer = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        writer.Write(valueBytes, 0, valueBytes.Length);
                        writer.FlushFinalBlock();
                        encrypted = ms.ToArray();

                        return Convert.ToBase64String(encrypted);
                    }
                }
            }

        }

        /// <summary>
        /// AES-128-ECB解密 传入Base64
        /// </summary>
        /// <param name="s"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string AES128ECBDecryptBase64(string s, string key, string iv = null)
        {
            var aes = AesManaged.Create();
            aes.Mode = CipherMode.ECB;
            aes.BlockSize = 128;
            aes.KeySize = 128;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = Encoding.UTF8.GetBytes(key);
            if (!string.IsNullOrWhiteSpace(iv))
            {
                aes.IV = Encoding.UTF8.GetBytes(iv);
            }

            byte[] valueBytes = Convert.FromBase64String(s);

            using (ICryptoTransform decryptor = aes.CreateDecryptor())
            {
                using (MemoryStream msDecrypt = new MemoryStream(valueBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

        }
        #endregion

        /// <summary>
        /// Base64编码-UTF8
        /// </summary>
        /// <param name="inData"></param>
        /// <returns></returns>
        public static string Base64Encode(this string inData)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(inData);
            return Convert.ToBase64String(bytes);
        }
        /// <summary>
        /// Base64解码-UTF8
        /// </summary>
        /// <param name="inData"></param>
        /// <returns></returns>
        public static string Base64Decode(this string inData)
        {
            byte[] bytes = Convert.FromBase64String(inData);
            return Encoding.UTF8.GetString(bytes);
        }
    
    }
}
