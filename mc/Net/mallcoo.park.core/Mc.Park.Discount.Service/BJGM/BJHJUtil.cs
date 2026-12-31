using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public static class BJHJUtil
    {
        public static string MD5EncryptBJHJ(this string source, int length = 32, string encoding = "UTF-8")//默认参数
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            HashAlgorithm provider = CryptoConfig.CreateFromName("MD5") as HashAlgorithm;
            byte[] bytes = Encoding.GetEncoding(encoding).GetBytes(source);//这里需要区别编码的
            byte[] hashValue = provider.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder();
            switch (length)
            {
                case 16://16位密文是32位密文的9到24位字符
                    for (int i = 4; i < 12; i++)
                    {
                        sb.Append(hashValue[i].ToString("x2"));
                    }
                    break;
                case 32:
                    for (int i = 0; i < 16; i++)
                    {
                        sb.Append(hashValue[i].ToString("x2"));
                    }
                    break;
                default:
                    for (int i = 0; i < hashValue.Length; i++)
                    {
                        sb.Append(hashValue[i].ToString("x2"));
                    }
                    break;
            }
            return sb.ToString();
        }

        public static string ToTimestamp(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000000).ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetJsonString(this string content, string path)
        {
            try
            {
                var arr = path.Split('.').ToList();
                var j = JObject.Parse(content);
                JToken jToken = null;
                foreach (var item in arr)
                {
                    bool hasIndex = item.EndsWith("]");
                    if (hasIndex)
                    {
                        var key = item.TrimEnd(']');
                        var arrp = key.Split(new string[] { "[" }, StringSplitOptions.RemoveEmptyEntries);
                        key = arrp[0];
                        var index = int.Parse(arrp[1]);
                        if (jToken != null)
                        {
                            jToken = jToken[index][key];
                        }
                        else
                        {
                            jToken = j[index][key];
                        }
                    }
                    else
                    {
                        if (jToken != null)
                        {
                            jToken = jToken[item];
                        }
                        else
                        {
                            jToken = j[item];
                        }
                    }
                }
                return jToken.ToString();
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
