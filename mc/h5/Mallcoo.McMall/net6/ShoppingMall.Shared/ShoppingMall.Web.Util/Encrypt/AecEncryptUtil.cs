using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util.Encrypt
{
    /// <summary>
    /// AEC加密
    /// </summary>
    public static class AecEncryptUtil
    {

        public static string Encrypt(string data, string key, string encode = "UTF-8")
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] dataBytes = Encoding.GetEncoding(encode).GetBytes(data);

            using (AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider())
            {
                aesProvider.Mode = CipherMode.ECB;
                aesProvider.Padding = PaddingMode.PKCS7;
                aesProvider.Key = keyBytes;

                ICryptoTransform encryptor = aesProvider.CreateEncryptor();

                byte[] encryptedBytes = encryptor.TransformFinalBlock(dataBytes, 0, dataBytes.Length);

                return ParseByte2HexStr(encryptedBytes);
            }
        }

        private static string ParseByte2HexStr(byte[] buf)
        {
            StringBuilder sb = new StringBuilder();

            foreach (byte b in buf)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }

    }
}
