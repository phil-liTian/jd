using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu
{
    /// <summary>
    /// 福禄卡密解密
    /// </summary>
    public static class FuluAESUtil
    {
        /// <summary>
        /// 获取secret & IV
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static Tuple<byte[], byte[]> GetSecretAndIV(string orderNo, string key)
        {
            var md5 = Md5Hash(orderNo + key).Substring(0, 16);
            var secret = Encoding.UTF8.GetBytes(md5);
            var iv = Encoding.UTF8.GetBytes(md5);
            return new Tuple<byte[], byte[]>(secret, iv);
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Encrypt(string orderNo, string key, string value)
        {
            var secretAndIv = GetSecretAndIV(orderNo, key);
            var aes = new AesManaged()
            {
                Mode = CipherMode.CBC,
                Padding = PaddingMode.Zeros,
                KeySize = 128,
                BlockSize = 128,
                IV = secretAndIv.Item2,
                Key = secretAndIv.Item1
            };
            string encodedString = string.Empty;
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    byte[] input = Encoding.UTF8.GetBytes(value);
                    cs.Write(input, 0, input.Length);
                    cs.FlushFinalBlock();
                    var output = ms.ToArray();
                    encodedString = Convert.ToBase64String(output);
                }
            }
            return encodedString;
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Decrypt(string orderNo, string key, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return "";
            }
            var secretAndIv = GetSecretAndIV(orderNo, key);
            var aes = new AesManaged()
            {
                Mode = CipherMode.CBC,
                Padding = PaddingMode.Zeros,
                KeySize = 128,
                BlockSize = 128,
                IV = secretAndIv.Item2,
                Key = secretAndIv.Item1
            };

            byte[] decryptedBytes;
            using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(value)))
            {
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(aes.Key, aes.IV), CryptoStreamMode.Read))
                {
                    using (MemoryStream decryptedStream = new MemoryStream())
                    {
                        cs.CopyTo(decryptedStream);
                        decryptedBytes = decryptedStream.ToArray();
                    }


                }
            }
            // 移除Zero Padding
            int paddingLength = 0;
            for (int i = decryptedBytes.Length - 1; i >= 0; i--)
            {
                if (decryptedBytes[i] == 0)
                {
                    paddingLength++;
                }
                else
                {
                    break;
                }
            }

            if (paddingLength > decryptedBytes.Length || paddingLength < 1)
            {
                return "";
            }

            byte[] dataWithoutPadding = new byte[decryptedBytes.Length - paddingLength];
            Array.Copy(decryptedBytes, dataWithoutPadding, dataWithoutPadding.Length);

            return Encoding.UTF8.GetString(dataWithoutPadding);
        }

        /// <summary>
        /// 转成md5
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string Md5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
