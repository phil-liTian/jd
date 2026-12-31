using Mallcoo.LiteApp.Business;
using System.Security.Cryptography;
using System.Text;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Util
{
    public static class AESUtil
    {
        /// <summary>
        ///解密 
        /// </summary>
        /// <returns>解密后的字符串</returns>
        public static string Decrypt(this string encryptedData)
        {
            try
            {
                byte[] keyBytes = Encoding.UTF8.GetBytes(GlobalConfigContainerUtil.Instance().AES_Key);
                byte[] ivBytes = new byte[16]; // AES block size is 16 bytes
                byte[] encryptedBytes = Convert.FromBase64String(encryptedData);

                using (System.Security.Cryptography.Aes aes = Aes.Create())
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
            catch (Exception ex)
            {
                throw new InvalidOperationException("参数异常", ex);
            }
        }
        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="data"></param>
        /// <returns>解密后的字符串</returns>
        public static string Encrypt(this string data)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(GlobalConfigContainerUtil.Instance().AES_Key);
            byte[] ivBytes = new byte[16]; // AES块大小是16字节，与解密一致
            byte[] plainBytes = Encoding.UTF8.GetBytes(data);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            cs.Write(plainBytes, 0, plainBytes.Length);
                            cs.FlushFinalBlock();

                            // 获取加密后的字节数组并转换为Base64字符串
                            byte[] encryptedBytes = ms.ToArray();
                            return Convert.ToBase64String(encryptedBytes);
                        }
                    }
                }
            }
        }

    }

}
