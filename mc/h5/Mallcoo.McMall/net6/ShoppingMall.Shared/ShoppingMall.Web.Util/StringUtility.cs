using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public static class StringUtility
    {
        private static string MallcooDesPrivateKey = "maoku!@#";
        /// <summary>
        /// 按照指定长度分割二维码（中间用空格(&nbsp;)分割）
        /// </summary>
        /// <param name="VRCode">需要分割的二维码</param>
        /// <param name="splitLength">分割长度</param>
        /// <returns></returns>
        public static string SplitVRCode(string VRCode,int splitLength) {
            //分割提货券的验证码
            StringBuilder sb_vc = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(VRCode))
            {
                char[] ch_Array = VRCode.ToCharArray();
                for (int i = 0; i < ch_Array.Length; i++)
                {
                    if (i % splitLength == 0 && i != 0)
                    {
                        sb_vc.Append("&nbsp;");
                        sb_vc.Append(ch_Array[i].ToString());
                    }
                    else
                    {
                        sb_vc.Append(ch_Array[i].ToString());
                    }
                }
            }
            return sb_vc.ToString();
        }

        /// <summary>
        /// 拼接能让猫管家核销的二维码
        /// </summary>
        /// <param name="code">二维码</param>
        /// <param name="qrCodeTypeStr">二维码类型</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public static string QrCodeContent(string code, string qrCodeTypeStr = "mmallcoupon", long mallID = 0) {
            if (string.IsNullOrEmpty(code))
            {
                return string.Empty;
            }
            string verifyCodeUrl = System.Configuration.ConfigurationManager.AppSettings["VerifyCodeUrl"];
            string content = "";
            string encryptedCode = WyDesEncrypt(code, MallcooDesPrivateKey);
            content = string.Format("{0}?t={1}&n={2}", verifyCodeUrl, qrCodeTypeStr, System.Web.HttpUtility.UrlEncode(encryptedCode));
            return content;
        }

        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="value">要加密的字符串。</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>以Base64格式返回的加密字符串。</returns>
        public static string WyDesEncrypt(string value, string key)
        {
            using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
            {
                byte[] inputByteArray = Encoding.UTF8.GetBytes(value);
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
        /// 字符串校验
        /// </summary>
        /// <returns></returns>
        public static string CheckStr(string str) 
        {
            if (string.IsNullOrWhiteSpace(str)) {
                return "";
            }
            var sr = str.ToLower();
            if (sr == "undefined") {
                return "";
            }
            return str;
        }

        /// <summary>
        /// 去除字符串中所有的空格
        /// </summary>
        /// <param name="taxNO"></param>
        /// <returns></returns>
        public static string RemoveBlankSpace(string taxNO)
        {
            if (string.IsNullOrWhiteSpace(taxNO)) { return ""; }
            return Regex.Replace(taxNO, @"\s+", "");
        }

        ///<summary>
        ///字符串指定位置替换成*
        ///</summary>
        ///<param name = "value" ></ param >
        /// <param name="startLen"></param>
        // / < param name="endLen"></param>
        ///<paramname="specialChar"></param>
        /// <returns></returns>
        public static string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }
    }
}
