using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using System.Text;

namespace Mc.PayCenter.Util
{
    public class WxAesGcmUtil
    {
        //private static string ALGORITHM = "AES/GCM/NoPadding";
        //private static int NONCE_LENGTH_BYTE = 12;

        private static int TAG_LENGTH_BIT = 128;
        //服务商apiv3密钥，以后再迁出
        private static string AES_KEY = "jf84odjdnc3sjc48290d89fjvxaqkjgz";

        /// <summary>
        /// apiv3解密
        /// </summary>
        /// <param name="associatedData"></param>
        /// <param name="nonce"></param>
        /// <param name="ciphertext"></param>
        /// <returns></returns>
        public static string AesGcmDecrypt(string associatedData, string nonce, string ciphertext,string apiV3_Key="")
        {
            string key = "";

            if (string.IsNullOrEmpty(apiV3_Key))
            {
                key = AES_KEY;
            }
            else
            {
                key = apiV3_Key;
            }
            GcmBlockCipher gcmBlockCipher = new GcmBlockCipher(new AesEngine());
            AeadParameters aeadParameters = new AeadParameters(
                new KeyParameter(Encoding.UTF8.GetBytes(key)),
                TAG_LENGTH_BIT,
                Encoding.UTF8.GetBytes(nonce),
                Encoding.UTF8.GetBytes(associatedData));
            gcmBlockCipher.Init(false, aeadParameters);

            byte[] data = Convert.FromBase64String(ciphertext);
            byte[] plaintext = new byte[gcmBlockCipher.GetOutputSize(data.Length)];
            int length = gcmBlockCipher.ProcessBytes(data, 0, data.Length, plaintext, 0);
            gcmBlockCipher.DoFinal(plaintext, length);
            return Encoding.UTF8.GetString(plaintext);
        }

        /// <summary>
        /// apiv3解密二进制密文
        /// </summary>
        /// <param name="associatedData"></param>
        /// <param name="nonce"></param>
        /// <param name="cipherByte"></param>
        /// <param name="apiV3_Key"></param>
        /// <returns></returns>
        public static string AesGcmDecryptByte(string associatedData, string nonce, byte[] cipherData, string apiV3_Key = "")
        {
            string key = "";

            if (string.IsNullOrEmpty(apiV3_Key))
            {
                key = AES_KEY;
            }
            else
            {
                key = apiV3_Key;
            }
            GcmBlockCipher gcmBlockCipher = new GcmBlockCipher(new AesEngine());
            AeadParameters aeadParameters = new AeadParameters(
                new KeyParameter(Encoding.UTF8.GetBytes(key)),
                TAG_LENGTH_BIT,
                Encoding.UTF8.GetBytes(nonce),
                Encoding.UTF8.GetBytes(associatedData));
            gcmBlockCipher.Init(false, aeadParameters);

            byte[] plaintext = new byte[gcmBlockCipher.GetOutputSize(cipherData.Length)];
            int length = gcmBlockCipher.ProcessBytes(cipherData, 0, cipherData.Length, plaintext, 0);
            gcmBlockCipher.DoFinal(plaintext, length);
            return Encoding.UTF8.GetString(plaintext);
        }
    }
}
