using System;
using System.Text;
using System.Security.Cryptography;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 3Des加密工具类
    /// </summary>
    public class Encrypt3DesUtil
    {
        /// <summary>
        /// 3DES加密
        /// </summary>
        /// <param name="encryptKey"></param>
        /// <param name="bizContent"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        public static string Encrypt3Des(string encryptKey, string bizContent, CipherMode mode = CipherMode.ECB)
        {
            string result = null;

            if (string.IsNullOrEmpty(bizContent))
            {
                return bizContent;
            }

            using (var des = new TripleDESCryptoServiceProvider())
            {
                des.Mode = mode;
                des.Key = HexToBytes(encryptKey);

                var desEncrypt = des.CreateEncryptor();
                byte[] buffer = Encoding.UTF8.GetBytes(bizContent);
                result = Convert.ToBase64String(desEncrypt.TransformFinalBlock(buffer, 0, buffer.Length));
            }

            return result;
        }

        /// <summary>
        /// 3DES解密
        /// </summary>
        /// <param name="encryptKey"></param>
        /// <param name="bizContent"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        public static string Decrypt3Des(string encryptKey, string bizContent, CipherMode mode = CipherMode.ECB)
        {
            string result = null;

            if (string.IsNullOrEmpty(bizContent))
            {
                return bizContent;
            }

            using (var des = new TripleDESCryptoServiceProvider())
            {
                des.Mode = mode;
                des.Padding = PaddingMode.PKCS7;

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    // rgbKey即用于对称算法的密钥、rgbIV即用于对称算法的初始化向量，这里均使用b_key
                    var rgbKey = HexToBytes(encryptKey);
                    var decryptor = des.CreateDecryptor(rgbKey, rgbKey);

                    using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Write))
                    {
                        var bizBytes = Convert.FromBase64String(bizContent);
                        cryptoStream.Write(bizBytes, 0, bizBytes.Length);
                        cryptoStream.FlushFinalBlock();
                        result = System.Text.Encoding.UTF8.GetString(memoryStream.ToArray());
                    }
                }
            }

            return result;
        }

        private static byte[] HexToBytes(string hex)
        {
            hex = hex.Length % 2 != 0 ? "0" + hex : hex;

            byte[] b = new byte[hex.Length / 2];
            for (int i = 0; i < b.Length; i++)
            {
                int index = i * 2;
                int v = int.Parse(hex.Substring(index, 2), System.Globalization.NumberStyles.HexNumber);
                b[i] = (byte)v;
            }
            return b;
        }
    }
}
