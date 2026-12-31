using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    public class AESHelper
    {
        /// <summary>
        /// 用种子获取密钥字节
        /// </summary>
        /// <param name="strKey">密钥种子</param>
        /// <param name="encoding">编码格式</param>
        /// <param name="nLen">密钥长度</param>
        /// <returns></returns>
        public static byte[] GetKeyBySeed(string strKey, Encoding encoding, int nLen = 16)
        {
            byte[] bySeed = encoding.GetBytes(strKey);
            byte[] byKeyArray = null;
            using (var st = new System.Security.Cryptography.SHA1CryptoServiceProvider())
            {
                using (var nd = new System.Security.Cryptography.SHA1CryptoServiceProvider())
                {
                    var rd = nd.ComputeHash(st.ComputeHash(bySeed));
                    byKeyArray = rd.Take(nLen).ToArray();
                }
            }
            return byKeyArray;
        }

        /// <summary>
        ///  加密 参数：string
        /// </summary>
        /// <param name="strCon">加密内容</param>
        /// <param name="byteKey">密钥字节数组</param>
        /// <param name="strIv">向量(注意目前只研究支持16位长度)</param>
        /// <param name="encoding">编码方式</param>
        /// <returns>string：密文</returns>
        public static string Encrypt(string strCon, string key, byte[] strIv)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strCon))
                {
                    return null;
                }
                var byteKey = GetKeyBySeed(key, Encoding.UTF8);
                byte[] byCon = Encoding.UTF8.GetBytes(strCon);
                var rm = new System.Security.Cryptography.RijndaelManaged
                {
                    Key = byteKey,
                    Mode = System.Security.Cryptography.CipherMode.ECB,
                    Padding = System.Security.Cryptography.PaddingMode.PKCS7
                };
                System.Security.Cryptography.ICryptoTransform cTransform = rm.CreateEncryptor();
                byte[] resultArray = cTransform.TransformFinalBlock(byCon, 0, byCon.Length);
                return Convert.ToBase64String(resultArray, 0, resultArray.Length);
            }
            catch(Exception ex)
            {
                return "";
            }
        }

        public static string Decrypt(string strCon, byte[] byteKey, string strIv, Encoding encoding)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strCon))
                {
                    return null;
                }

                byte[] byCon = Convert.FromBase64String(strCon);
                var rm = new System.Security.Cryptography.RijndaelManaged
                {
                    IV = encoding.GetBytes(strIv),
                    Key = byteKey,
                    Mode = System.Security.Cryptography.CipherMode.CBC,
                    Padding = System.Security.Cryptography.PaddingMode.PKCS7
                };
                System.Security.Cryptography.ICryptoTransform cTransform = rm.CreateDecryptor();
                byte[] resultArray = cTransform.TransformFinalBlock(byCon, 0, byCon.Length);
                return encoding.GetString(resultArray);
            }
            catch
            {
                return "";
            }
        }

    }
}
