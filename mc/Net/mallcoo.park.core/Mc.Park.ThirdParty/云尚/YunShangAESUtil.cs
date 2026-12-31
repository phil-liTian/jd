using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
namespace Mc.Park.ThirdParty
{
    public class YunShangAESUtil
    {
        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <returns></returns>
        public static long getTimeStamp()
        {
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            return timestamp;
        }

        /// <summary>
        /// 生成随机IV
        /// </summary>
        /// <param name="numBytes">随机长度</param>
        /// <returns>随机IV</returns>
        public static string GetRandomNonce(int numBytes)
        {
            byte[] nonce = new byte[numBytes];
            RandomNumberGenerator.Fill(nonce); // 使用推荐的随机数生成器
            return Convert.ToBase64String(nonce);
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="plaintext">明文</param>
        /// <param name="vi">随机加密向量</param>
        /// <param name="secretString">密钥</param>
        /// <returns>密文</returns>
        public static string Encrypt(string plaintext, string ivBase64, string secretString)
        {
            // 模拟Java的VI.getBytes()行为
            byte[] iv = Encoding.UTF8.GetBytes(ivBase64);

            byte[] secretKey = Convert.FromBase64String(secretString);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plaintext);

            using var aesGcm = new AesGcm(secretKey);
            byte[] cipherText = new byte[plainBytes.Length];
            byte[] tag = new byte[16]; // 128位认证标签

            aesGcm.Encrypt(iv, plainBytes, cipherText, tag);

            // 合并密文和认证标签
            byte[] combined = new byte[cipherText.Length + tag.Length];
            Buffer.BlockCopy(cipherText, 0, combined, 0, cipherText.Length);
            Buffer.BlockCopy(tag, 0, combined, cipherText.Length, tag.Length);

            var res = Convert.ToBase64String(combined);
            return res;

        }

        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="secret">密钥</param>
        /// <param name="param">参数</param>
        /// <returns>签名</returns>
        public static string Sign(string secret, SortedDictionary<string, string> param)
        {
            if (param != null && param.Count > 0)
            {
                var sortedParams = param.OrderBy(kv => kv.Key).ToList();
                StringBuilder cont = new StringBuilder();
                for (int i = 0; i < sortedParams.Count; i++)
                {
                    cont.Append(sortedParams[i].Key).Append("=").Append(sortedParams[i].Value);
                    if (i < sortedParams.Count - 1)
                    {
                        cont.Append("&");
                    }
                }
                cont.Append(secret);
                using (var md5 = MD5.Create())
                {
                    byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(cont.ToString()));
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                }
            }
            return null;
        }
    }
}



