using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.API.HostCore.Util
{
    public class QrEncrypt
    {
        /// <summary>  
        /// MD5加密（32位）  
        /// </summary>  
        /// <param name="EncryptString">待加密的密文</param>  
        /// <returns>加密的密文</returns>  
        public static string MD5EncryptTo32(string EncryptString)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            MD5 m_ClassMD5 = new MD5CryptoServiceProvider();
            string m_strEncrypt = "";
            try
            {
                m_strEncrypt = BitConverter.ToString(m_ClassMD5.ComputeHash(Encoding.Default.GetBytes(EncryptString))).Replace("-", "");
            }
            catch (ArgumentException ex) { throw ex; }
            catch (CryptographicException ex) { throw ex; }
            catch (Exception ex) { throw ex; }
            finally { m_ClassMD5.Clear(); }
            return m_strEncrypt;
        }

        /// <summary>  
        /// MD5加密（16位）  
        /// </summary>  
        /// <param name="EncryptString">需要加密的字符串</param>  
        /// <returns></returns>
        public static string MD5EncryptTo16(string EncryptString)
        {
            var md532 = MD5EncryptTo32(EncryptString);
            if(string.IsNullOrWhiteSpace(md532) || md532.Length < 30)
            {
                return string.Empty;
            }

            return md532.Substring(8, 16);
        }

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="EncryptString">待加密密文</param>
        /// <param name="key">密钥，且必须为8位(若大于8位，则在该方法内部有处理)</param>
        /// <param name="paddingMode">对称算法中使用的填充模式</param>
        /// <param name="mode">对称算法的运算模式</param>
        /// <returns></returns>
        public static string DesEncrypt(string EncryptString, string key, PaddingMode paddingMode = PaddingMode.Zeros, CipherMode mode = CipherMode.ECB)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            if (string.IsNullOrEmpty(key)) { throw (new Exception("密钥不得为空")); }
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] inputByteArray = Encoding.UTF8.GetBytes(EncryptString);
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
                des.Mode = mode;
                des.Padding = paddingMode;
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }
                string str = Convert.ToBase64String(ms.ToArray());
                ms.Close();
                return str;
            }
        }

        /// <summary>
        /// 解密二维码数据
        /// </summary>
        /// <param name="message"></param>
        /// <param name="key"></param>
        /// <param name="paddingMode"></param>
        /// <returns></returns>
        public static string Des64Decrypt(string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            try
            {
                byte[] data = Convert.FromBase64String(message);
                byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.Default.GetString(result, 0, result.Length);
            }
            catch (Exception ex)
            {
                return "";
            }
        }
    }
}
