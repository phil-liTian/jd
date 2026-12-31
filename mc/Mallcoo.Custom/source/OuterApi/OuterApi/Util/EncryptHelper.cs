using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace OuterApi.Util
{
    public static class EncryptHelper
    {
        public static string HMAC_SHA256(string key, string param, Encoding encoding)
        {
            byte[] bytes = encoding.GetBytes(param);
            byte[] keyBytes = encoding.GetBytes(key);
            byte[] hashBytes = new HMACSHA256(keyBytes).ComputeHash(bytes);
            string hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            return hashString;
        }

        public static string HMAC_SHA1(string param, Encoding encoding)
        {
            var valBytes = encoding.GetBytes(param);
            byte[] hashedBytes = System.Security.Cryptography.SHA1.Create().ComputeHash(valBytes);
            return BitConverter.ToString(hashedBytes).Replace("-", "");
        }

        public static string HMAC_SHA1(string param)
        {
            return HMAC_SHA1(param, Encoding.UTF8);
        }

        public static string HMAC_SHA256(string key, string param)
        {
            return HMAC_SHA256(key, param, Encoding.UTF8);
        }



        /// <summary>
        /// MD5（32位）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string MD5_32(this string s, Encoding encoding, bool isLower = true)
        {
            if (s == null)
            {
                return string.Empty;
            }
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(s));
            var res = string.Join("", bytes.Select(b => b.ToString("X2")));
            if (isLower)
            {
                return res.ToLower();
            }
            return res;
        }
        /// <summary>
        /// MD5（32位）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string MD5_32(this string s, bool isLower = true)
        {
            return MD5_32(s, Encoding.UTF8, isLower);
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

        #region DES加密

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="EncryptString">待加密密文</param>
        /// <param name="key">密钥</param>
        /// <param name="paddingMode">对称算法中使用的填充模式（有默认值，不需要传入）</</param>
        /// <param name="mode">对称算法的运算模式（有默认值，不需要传入）</</param>
        /// <returns></returns>
        public static string DesEncrypt(string EncryptString, string key, PaddingMode paddingMode = PaddingMode.Zeros, CipherMode mode = CipherMode.ECB)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            if (string.IsNullOrEmpty(key)) { throw (new Exception("密钥不得为空")); }
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] inputByteArray = Encoding.UTF8.GetBytes(EncryptString);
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
                des.Mode = mode;
                des.Padding = paddingMode;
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

        #region DES解密

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="EncryptString">要解密的以Base64</param>
        /// <param name="key">密钥</param>
        /// <param name="paddingMode">对称算法中使用的填充模式（有默认值，不需要传入）</param>
        /// <param name="mode">对称算法的运算模式（有默认值，不需要传入）</</param>
        /// <returns>已解密的字符串。</returns>
        public static string DesDecrypt(string EncryptString, string key, PaddingMode paddingMode = PaddingMode.Zeros, CipherMode mode = CipherMode.ECB)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            if (string.IsNullOrEmpty(key)) { throw (new Exception("密钥不得为空")); }
            EncryptString = EncryptString.Replace(" ", "+");
            byte[] inputByteArray = Convert.FromBase64String(EncryptString);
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
                des.Mode = mode;
                des.Padding = paddingMode;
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

        #endregion

        #region MD5加密（16位）



        #endregion

        #region AES加密
        public static string AES_CBC_Encrypt(string data, string iv, string key)
        {
            try
            {
                byte[] keyByteArray = Encoding.UTF8.GetBytes(key);
                byte[] ivByteArray = Encoding.UTF8.GetBytes(iv);
                byte[] dataByteArray = Encoding.UTF8.GetBytes(data);
                byte[] resultByteArray;
                Aes aes = Aes.Create();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                //aes.BlockSize = 128;
                //aes.KeySize = 256;
                aes.IV = ivByteArray;
                aes.Key = keyByteArray;
                var cTransform = aes.CreateEncryptor(keyByteArray, ivByteArray);
                resultByteArray = cTransform.TransformFinalBlock(dataByteArray, 0, dataByteArray.Length);
                //using (Aes aesAlg = Aes.Create())
                //{
                //    aesAlg.Key = keyByteArray;
                //    aesAlg.IV = ivByteArray;
                //    aesAlg.Mode = CipherMode.CBC;
                //    aesAlg.Padding = PaddingMode.PKCS7;

                //    // Create an encryptor to perform the stream transform.
                //    ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                //    // Create the streams used for encryption.
                //    using (MemoryStream msEncrypt = new MemoryStream())
                //    {
                //        using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                //        {
                //            using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                //            {
                //                //Write all data to the stream.
                //                swEncrypt.Write(dataByteArray);
                //            }
                //            resultByteArray = msEncrypt.ToArray();
                //        }
                //    }
                //}
                return Convert.ToBase64String(resultByteArray, 0, resultByteArray.Length);
            }
            catch (Exception ex)
            {
#if DEBUG
                return ex.Message;
#endif
                return "";
            }
        }
        #endregion

        #region AES解密
        public static string AES_CBC_Decrypt(string data, string iv, string key)
        {
            try
            {
                byte[] keyByteArray = Encoding.UTF8.GetBytes(key);
                byte[] ivByteArray = Encoding.UTF8.GetBytes(iv);
                byte[] dataByteArray = Convert.FromBase64String(data);
                Aes aes = Aes.Create();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                //aes.BlockSize = 128;
                //aes.KeySize = 256;
                aes.IV = ivByteArray;
                aes.Key = keyByteArray;
                var cTransform = aes.CreateDecryptor(keyByteArray, ivByteArray);
                var resultByteArray = cTransform.TransformFinalBlock(dataByteArray, 0, dataByteArray.Length);
                return Encoding.UTF8.GetString(resultByteArray);
                //using (Aes aesAlg = Aes.Create())
                //{
                //    aesAlg.Key = keyByteArray;
                //    aesAlg.IV = ivByteArray;
                //    //aesAlg.BlockSize = 128;
                //    aesAlg.Mode = CipherMode.CBC;
                //    aesAlg.Padding = PaddingMode.PKCS7;

                //    // Create a decryptor to perform the stream transform.
                //    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                //    // Create the streams used for decryption.
                //    using (MemoryStream msDecrypt = new MemoryStream(dataByteArray))
                //    {
                //        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                //        {
                //            using (StreamReader srDecrypt = new StreamReader(csDecrypt, encoding: Encoding.UTF8))
                //            {

                //                // Read the decrypted bytes from the decrypting stream
                //                // and place them in a string.
                //                return srDecrypt.ReadToEnd();
                //            }
                //        }
                //    }
                //}
            }
            //catch (System.Security.Cryptography.CryptographicException ex)
            catch (Exception ex)
            {
#if DEBUG
                return ex.Message;
#endif
                return "";
            }
        }
        #endregion
    }
}