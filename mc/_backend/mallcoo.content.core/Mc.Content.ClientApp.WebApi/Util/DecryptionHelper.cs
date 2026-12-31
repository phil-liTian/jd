using Mc.Content.ClientApp.Service.ContractModel;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace Mc.Content.ClientApp.WebApi.Util
{
    /// <summary>
    /// Controller中请求参数统一解密类
    /// </summary>
    public class DecryptionHelper
    {
        private static readonly string Key = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AESKey"]; // AES key (must be 16, 24, or 32 bytes for AES-128, AES-192, or AES-256),也就是密钥一定要16位、24位、32位。

        public static T DecryptAndParse<T>(EncryptRequest encryptRequest)
        {
            try
            {
                if (string.IsNullOrEmpty(encryptRequest.Data))
                {
                    return default(T);
                }
                string decryptedJson = Decrypt(encryptRequest.Data);
                return DeserializeJson<T>(decryptedJson);
            }
            catch(Exception ex)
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

        private static string Decrypt(string encryptedData)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(Key);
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
    }
}
