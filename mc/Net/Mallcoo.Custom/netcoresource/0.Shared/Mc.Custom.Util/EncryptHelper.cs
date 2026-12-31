using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Mc.Custom.Util
{
    public class EncryptHelper
    {

        /// <summary>
        /// MD5加密（16位） 猫酷私有crm
        /// </summary>
        /// <param name="EncryptString">需要加密的字符串</param>
        /// <returns></returns>
        public static string MD5EncryptTo16(string EncryptString)
        {
            if (string.IsNullOrEmpty(EncryptString)) { throw (new Exception("密文不得为空")); }
            var tt = GetFormMD5(EncryptString);
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt.Substring(8, 16);
            }
        }

        public static string GetFormMD5(string source)
        {
            using (var md5 = MD5.Create())
            {
                var result = md5.ComputeHash(Encoding.UTF8.GetBytes(source));
                var dest = BitConverter.ToString(result);
                return dest.Replace("-", "").ToUpper();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="encrypt"></param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <param name="paddingMode"></param>
        /// <returns></returns>
        public static string DES64Decrypt(string encrypt, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            if (!string.IsNullOrWhiteSpace(encrypt))
            {
                try
                {
                    byte[] data = Convert.FromBase64String(encrypt);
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
                    return Encoding.Default.GetString(result, 0, result.Length).TrimEnd('\0');
                }
                catch
                {

                }
            }
            return "";
        }
    }
}
