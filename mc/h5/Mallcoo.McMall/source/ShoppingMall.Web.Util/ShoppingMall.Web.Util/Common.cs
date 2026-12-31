using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 通用方法
    /// </summary>
    public class Common
    {
        #region URL添加参数
        /// <summary>
        /// URL添加参数
        /// </summary>
        /// <param name="originUrl"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string AddUrlParams(string originUrl, IDictionary<string, string> data)
        {
            var baseUrl = string.Empty;
            var paramsStr = string.Empty;
            var baseData = GetUrlParams(originUrl, out baseUrl);

            foreach (var d in data)
            {
                baseData[d.Key] = d.Value;
            }

            baseUrl += "?";
            foreach (var d in baseData)
            {
                baseUrl += string.Format("{0}={1}&", d.Key, d.Value);
            }
            return baseUrl.Substring(0, baseUrl.Length - 1);
        }
        #endregion

        #region 获取Url参数
        /// <summary>
        /// 获取Url参数
        /// </summary>
        /// <param name="originUrl"></param>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        public static IDictionary<string, string> GetUrlParams(string originUrl, out string baseUrl)
        {
            baseUrl = string.Empty;
            var paramsStr = string.Empty;
            if (originUrl.IndexOf("?") >= 0)
            {
                var temp = originUrl.Split('?');
                if (temp.Length > 1)
                {
                    paramsStr = temp[1];
                }
                baseUrl = temp[0];
            }
            else
            {
                baseUrl = originUrl;
            }

            var _data = new Dictionary<string, string>();
            string[] paramsArray;
            if (!string.IsNullOrWhiteSpace(paramsStr))
            {
                paramsArray = paramsStr.Split('&');
                for (var i = 0; i < paramsArray.Length; i++)
                {
                    var _temp = paramsArray[i].Split('=');
                    if (_temp.Length == 2)
                    {
                        _data[_temp[0]] = _temp[1];
                    }
                }
            }

            return _data;
        }
        #endregion

        /// <summary>
        /// int转十六进制
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ConvertHex(int value)
        {
            string s = value.ToString("X");
            return s;
        }

        /// <summary>
        /// 获得32位的MD5加密（大写 | 小写）（默认是大写）
        /// </summary>
        /// <param name="str">加密字符串</param>
        /// <param name="isToLower">是否为小写加密（true：小写，默认为false）</param>
        /// <returns>返回值</returns>
        public static string MD5_32(string str, bool isToLower = false)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] t = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            StringBuilder sb = new StringBuilder(32);
            for (int i = 0; i < t.Length; i++)
            {
                sb.Append(t[i].ToString("x").PadLeft(2, '0'));
            }
            if (isToLower)
            {
                return sb.ToString().ToLower();
            }
            else
            {
                return sb.ToString().ToUpper();
            }
        }
        ///   <summary>   
        ///   将指定字符串按指定长度进行剪切，   
        ///   </summary>   
        ///   <param   name= "Str "> 需要截断的字符串 </param>   
        ///   <param   name= "maxLength "> 字符串的最大长度 </param>   
        ///   <param   name= "endWith "> 超过长度的后缀 </param>   
        ///   <returns> 如果超过长度，返回截断后的新字符串加上后缀，否则，返回原字符串 </returns>   
        public static string StringTruncat(string Str, int maxLength, string endWith)
        {
            if (string.IsNullOrEmpty(Str))
            {
                return Str + endWith;
            }
            if (maxLength < 1)
            {
                return Str;
            }
            if (Str.Length > maxLength)
            {
                string strTmp = Str.Substring(0, maxLength);
                if (string.IsNullOrEmpty(endWith))
                    return strTmp;
                else
                    return strTmp + endWith;
            }
            return Str;
        }

        /// <summary>
        /// 将传入的字符串中间部分字符替换成特殊字符
        /// </summary>
        /// <param name="value">需要替换的字符串</param>
        /// <param name="startLen">前保留长度</param>
        /// <param name="endLen">尾保留长度</param>
        /// <param name="replaceChar">特殊字符</param>
        /// <returns>被特殊字符替换的字符串</returns>
        public static string ReplaceWithSpecialChar(string value, int startLen = 4, int endLen = 4, char specialChar = '*')
        {
            try
            {
                if (string.IsNullOrEmpty(value)) {
                    return "";
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth == 0) {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);

                string specialStr = string.Empty;

                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }

                value = value.Replace(replaceStr, specialStr);
            }
            catch (Exception)
            {
                throw;
            }

            return value;
        }


        /// <summary>
        /// md5 转换
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Md5Hex(string data)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            byte[] dataHash = md5.ComputeHash(Encoding.UTF8.GetBytes(data));
            StringBuilder sb = new StringBuilder();
            foreach (byte b in dataHash)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString().ToLower();
        }
    }
}
