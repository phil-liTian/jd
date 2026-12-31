using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
namespace Mc.Park.DiscountService.WebApi.Util
{
    /// <summary>
    /// Controller中请求参数统一解密类
    /// </summary>
    public class DecryptionHelper
    {
        private static readonly string Key = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AESKey"]; // AES key(s),冒号隔开的密钥;AES key (must be 16, 24, or 32 bytes for AES-128, AES-192, or AES-256),也就是密钥一定要16位、24位、32位。

        public static T DecryptAndParse<T>(EncryptRequest encryptRequest)
        {
            try
            {
                if (encryptRequest == null || string.IsNullOrEmpty(encryptRequest.Data))
                {
                    return default(T);
                }

                string keyToUse = GetKey(encryptRequest.Channel);
                if (string.IsNullOrEmpty(keyToUse))
                {
                    return default(T);
                }

                string decryptedJson = Decrypt(encryptRequest.Data, keyToUse);
                return DeserializeJson<T>(decryptedJson);
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }

        private static T DeserializeJson<T>(string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (JsonException ex)
            {
                return default(T);
            }
        }

        private static string Decrypt(string encryptedData, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // AES block size is 16 bytes
            byte[] encryptedBytes = Convert.FromBase64String(encryptedData);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                {
                    using (MemoryStream ms = new MemoryStream(encryptedBytes))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 获取相应的key
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        private static string GetKey(int channel)
        {
            string[] keys = Key.Split(';');
            if (channel >= 0 && channel < keys.Length)
            {
                return keys[channel];
            }
            return null;
        }
    }
}
