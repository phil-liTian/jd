using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Content.MP.WebSite.Util
{
    /// <summary>
    /// 二维码
    /// </summary>
    public static class QrCodeBLL
    {
        // <summary>
        /// 猫酷des密钥
        /// </summary>
        private static readonly string MallcooDesPrivateKey = "maoku!@#";

        /// <summary>
        /// 从二维码中获取验证码或卡号
        /// </summary>
        /// <param name="qrContent">二维码内容</param>
        /// <returns></returns>
        public static string GetCodeFromQr(string qrContent, out string type)
        {
            type = string.Empty;
            string vcode = qrContent;

            if (string.IsNullOrEmpty(qrContent))
            {
                return vcode;
            }

            if (qrContent.Contains("?"))
            {
                vcode = RegexMatch(qrContent, "n");
                if (!string.IsNullOrEmpty(vcode))
                {
                    vcode = DesDecrypt(HttpUtility.UrlDecode(vcode), MallcooDesPrivateKey);
                }

                type = RegexMatch(qrContent, "t");
            }

            if (qrContent.Contains("/") && !qrContent.Contains("?"))
            {
                int firstIndex = qrContent.IndexOf("/");

                string typeWithCode = qrContent.Substring(firstIndex + 5);
                var strArray = typeWithCode.Split('/');
                if (strArray != null && strArray.Length >= 2)
                {
                    vcode = strArray[1];
                    type = strArray[0];
                }
            }

            return vcode;
        }

        /// <summary>
        /// 查找关键字
        /// <remarks></remarks>
        /// <param name="querykey">多个QueryKey按优先顺序用'|'分隔</param>
        /// </summary>
        private static string RegexMatch(string input, string querykey, RegexOptions options = RegexOptions.Compiled)
        {
            return Regex.Match(input, string.Format(@"(?<=(\&|\?|^)({0})\=).*?(?=\&|$)", querykey), options).Value.Trim();
        }
        public static string DesDecrypt(string value, string key)
        {
            value = value.Replace(" ", "+");
            byte[] array = Convert.FromBase64String(value);
            using DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
            byte[] array2 = new byte[8];
            byte[] bytes = Encoding.ASCII.GetBytes(key);
            for (int i = 0; i < 8; i++)
            {
                if (bytes.Length > i)
                {
                    array2[i] = bytes[i];
                }
                else
                {
                    array2[i] = 0;
                }
            }

            dESCryptoServiceProvider.Key = array2;
            dESCryptoServiceProvider.IV = array2;
            MemoryStream memoryStream = new MemoryStream();
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateDecryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(array, 0, array.Length);
                cryptoStream.FlushFinalBlock();
                cryptoStream.Close();
            }

            string @string = Encoding.UTF8.GetString(memoryStream.ToArray());
            memoryStream.Close();
            return @string;
        }
    }
}