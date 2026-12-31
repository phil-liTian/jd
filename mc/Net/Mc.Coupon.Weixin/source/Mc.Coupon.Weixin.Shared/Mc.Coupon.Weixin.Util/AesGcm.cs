using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using System;
using System.Text;

namespace Mc.Coupon.Weixin.Util
{
    /// <summary>
    /// 微信回调解密服务
    /// </summary>
    public class AesGcm
    {
        /// <summary>
        /// 微信回调解密
        /// </summary>
        /// <param name="key">服务商apiv3密钥</param>
        /// <param name="ciphertext">密文</param>
        /// <param name="nonce">加密随机串</param>
        /// <param name="associatedData">附加数据</param>
        /// <returns>解密后的明文</returns>
        public static string AesGcmDecrypt(string key, string ciphertext, string associatedData, string nonce)
        {

            GcmBlockCipher gcmBlockCipher = new GcmBlockCipher(new AesEngine());
            AeadParameters aeadParameters = new AeadParameters(
                new KeyParameter(Encoding.UTF8.GetBytes(key)),
                128,
                Encoding.UTF8.GetBytes(nonce),
                Encoding.UTF8.GetBytes(associatedData));
            gcmBlockCipher.Init(false, aeadParameters);

            byte[] data = Convert.FromBase64String(ciphertext);
            byte[] plaintext = new byte[gcmBlockCipher.GetOutputSize(data.Length)];
            int length = gcmBlockCipher.ProcessBytes(data, 0, data.Length, plaintext, 0);
            gcmBlockCipher.DoFinal(plaintext, length);
            return Encoding.UTF8.GetString(plaintext);

        }
    }
}