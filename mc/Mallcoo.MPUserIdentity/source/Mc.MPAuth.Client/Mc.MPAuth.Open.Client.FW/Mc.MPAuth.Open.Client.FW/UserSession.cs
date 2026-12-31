using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPAuth.Open.Client.FW
{
    /// <summary>
    /// 用户会话
    /// </summary>
    public class UserSession
    {
        private static byte[] Key = { 61, 237, 93, 239, 54, 30, 173, 214, 153, 161, 198, 237, 17, 34, 211, 36, 218, 167, 121, 186, 208, 230, 202, 216, 166, 163, 186, 233, 166, 251, 168, 134 };
        private static byte[] IV = { 216, 145, 0, 176, 189, 2, 165, 96, 231, 121, 169, 144, 129, 231, 40, 38 };

        /// <summary>
        /// 创建空会话
        /// </summary>
        public UserSession()
        { }
        /// <summary>
        /// 创建已存在会话
        /// </summary>
        /// <param name="encryptSession">会话加密字符串</param>
        public UserSession(string encryptSession)
        {
            Decrypt(encryptSession);
        }

        /// <summary>
        /// 会话标识
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 加密会话
        /// </summary>
        /// <returns></returns>
        public string Encrypt()
        {
            string json = JsonConvert.SerializeObject(this);
            using (Aes aesAlg = Aes.Create())
            {
                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(Key, IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {

                            //Write all data to the stream.
                            swEncrypt.Write(json);
                        }
                        return ToHexString(msEncrypt.ToArray());
                    }
                }
            }
        }
        /// <summary>
        /// 解密会话
        /// </summary>
        /// <param name="encryptSession"></param>
        private void Decrypt(string encryptSession)
        {
            string json = null;
            using (Aes aesAlg = Aes.Create())
            {
                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(Key, IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(FromHexString(encryptSession)))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            json = srDecrypt.ReadToEnd();
                        }
                    }
                }

            }
            UserSession session = JsonConvert.DeserializeObject<UserSession>(json);
            this.Token = session.Token;
        }

        private string ToHexString(byte[] bs)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bs)
            {
                if (b > 0xF)
                {
                    sb.Append(b.ToString("X"));
                }
                else
                {
                    sb.AppendFormat("0{0:X}", b);
                }
            }
            return sb.ToString();
        }

        private byte[] FromHexString(string hexStr)
        {
            byte[] bs = new byte[hexStr.Length / 2];
            for (int i = 0; i < hexStr.Length; i += 2)
            {
                bs[i / 2] = byte.Parse(hexStr.Substring(i, 2), System.Globalization.NumberStyles.HexNumber);
            }
            return bs;
        }
    }
}
