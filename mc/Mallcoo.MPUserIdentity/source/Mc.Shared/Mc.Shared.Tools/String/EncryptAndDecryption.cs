using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Shared.Tools.String
{
    /// <summary>
    /// Class Name：【加密解密处理类】
    /// Powered By：General
    /// Create Date：2015-10-14
    /// </summary>
    public class EncryptAndDecryption
    {
        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="value">要加密的数据。</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>以byte[]格式返回的加密字符串。</returns>
        public static byte[] DesEncrypt(byte[] value, string key)
        {
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];
                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);
                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;
                MemoryStream ms = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(value, 0, value.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                value = ms.ToArray();
                ms.Close();
                return value;
            }
        }

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="value">需要解密的数据</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>已解密的的数据。</returns>
        public static byte[] DesDecrypt(byte[] value, string key)
        {
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];

                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);

                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(value, 0, value.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                value = ms.ToArray();
                ms.Close();
                return value;
            }
        }

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="value">要加密的数据。</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>返回的加密字符串</returns>
        public static string DesEncrypt2(string value, string key)
        {
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];
                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);
                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }

                des.Key = keyByteArray;
                des.IV = keyByteArray;

                byte[] inputByteArray = Encoding.GetEncoding("UTF-8").GetBytes(value);

                MemoryStream ms = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }

                StringBuilder ret = new StringBuilder();
                foreach (byte b in ms.ToArray())
                {
                    ret.AppendFormat("{0:X2}", b);
                }
                ms.Close();
                return ret.ToString();
            }
        }

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="value">需要解密的数据</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>已解密的的数据。</returns>
        public static string DesDecrypt2(string value, string key)
        {
            using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
            {
                byte[] keyByteArray = new byte[8];
                byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);
                for (int i = 0; i < 8; i++)
                {
                    if (inputKeyByteArray.Length > i)
                        keyByteArray[i] = inputKeyByteArray[i];
                    else
                        keyByteArray[i] = 0;
                }
                des.Key = keyByteArray;
                des.IV = keyByteArray;

                byte[] inputByteArray = new byte[value.Length / 2];
                for (int x = 0; x < value.Length / 2; x++)
                {
                    int i = (Convert.ToInt32(value.Substring(x * 2, 2), 16));
                    inputByteArray[x] = (byte)i;
                }

                MemoryStream ms = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                StringBuilder ret = new StringBuilder();
                value = Encoding.Default.GetString(ms.ToArray());
                ms.Close();
                return value;
            }
        }
    }
}
