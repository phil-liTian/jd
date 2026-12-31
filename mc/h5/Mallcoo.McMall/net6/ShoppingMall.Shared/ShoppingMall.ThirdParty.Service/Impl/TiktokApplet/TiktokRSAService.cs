using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet
{
    /// <summary>
    /// 抖音小程序加签、验签
    /// 参考地址：https://developer.open-douyin.com/docs/resource/zh-CN/mini-app/develop/server/signature-algorithm
    /// </summary>
    public class TiktokRSAService
    {

        /// <summary>
        /// 抖音平台公钥（服务商）
        /// </summary>
        private static string PUBLIC_KEY = ConfigurationManager.AppSettings["Tiktok_PublicKey"];

        /// <summary>
        /// 抖音加签
        /// </summary>
        /// <param name="pemPrivateKey"></param>
        /// <param name="method"></param>
        /// <param name="uri"></param>
        /// <param name="timestamp"></param>
        /// <param name="nonce"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string Signature(string pemPrivateKey, string method, string uri, long timestamp, string nonce, string body)
        {
            //method内容必须大写，如GET、POST，uri不包含域名，必须以'/'开头
            string rawStr = method.ToUpper() + "\n" +
                             uri + "\n" +
                             timestamp + "\n" +
                             nonce + "\n" +
                             body + "\n";

            rawStr = "POST\n/abc\n1680835692\ngjjRNfQlzoDIJtVDOfUe\n{\"eventTime\":1677653869000,\"status\":102}\n";
            try
            {
                //加载私钥  
                RSACryptoServiceProvider rsa = RsaUtil.LoadPrivateKey(pemPrivateKey, "PKCS8");
                var paras = rsa.ExportParameters(true);
                var rsaClear = new RSACryptoServiceProvider();
                rsaClear.ImportParameters(paras); //签名返回

                using (var sha256 = new SHA256CryptoServiceProvider())
                {
                    var signData = rsa.SignData(Encoding.UTF8.GetBytes(rawStr), sha256);
                    return Convert.ToBase64String(signData);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error signing data: " + ex.Message);
            }
        }

        public static bool VerifySignature(string httpBody, Dictionary<string, string> headerDict)
        {
            if (headerDict == null || headerDict.Count == 0)
            {
                return false;
            }
            string signStr = headerDict.ContainsKey("Byte-Signature") ? headerDict["Byte-Signature"] : "";
            string timestamp = headerDict.ContainsKey("Byte-Timestamp") ? headerDict["Byte-Timestamp"] : "";
            string nonce = headerDict.ContainsKey("Byte-Nonce-Str") ? headerDict["Byte-Nonce-Str"] : "";
            if (string.IsNullOrWhiteSpace(signStr) || string.IsNullOrWhiteSpace(timestamp) || string.IsNullOrWhiteSpace(nonce))
            {
                return false;
            }
            return VerifySignature(httpBody, signStr, Convert.ToInt64(timestamp), nonce);
        }

        /// <summary>
        /// 抖音验签
        /// </summary>
        /// <param name="httpBody"></param>
        /// <param name="publicKey"></param>
        /// <param name="signStr"></param>
        /// <param name="timestamp"></param>
        /// <param name="nonce"></param>
        /// <returns></returns>
        public static bool VerifySignature(string httpBody, string signStr, long timestamp, string nonce)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(timestamp).Append("\n");
            stringBuilder.Append(nonce).Append("\n");
            stringBuilder.Append(httpBody).Append("\n");
            string message = stringBuilder.ToString();
            try
            {
                RSACryptoServiceProvider rsa = RsaUtil.LoadPublicKey(PUBLIC_KEY);

                byte[] signature = Convert.FromBase64String(signStr);
                SHA256Managed sha256 = new SHA256Managed();
                RSAPKCS1SignatureDeformatter df = new RSAPKCS1SignatureDeformatter(rsa);
                df.SetHashAlgorithm("SHA256");
                byte[] compareByte = sha256.ComputeHash(Encoding.UTF8.GetBytes(message));

                return df.VerifySignature(compareByte, signature);
            }
            catch (Exception)
            {
                return false;
            }
        }


        public static string GetPhoneNumber(string encryptedData, string sessionKey, string iv)
        {
            byte[] sessionKeyBytes = Convert.FromBase64String(sessionKey);
            byte[] ivBytes = Convert.FromBase64String(iv);
            byte[] encryptedBytes = Convert.FromBase64String(encryptedData);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = sessionKeyBytes;
                aesAlg.IV = ivBytes;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7; // In C#, PKCS7 is equivalent to PKCS5

                // Create a decryptor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(encryptedBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }




    }
}
