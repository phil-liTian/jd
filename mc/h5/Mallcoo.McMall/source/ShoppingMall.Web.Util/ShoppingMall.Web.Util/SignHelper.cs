using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public class SignAndValidateHelper
    {
        /// <summary>
        /// 给请求签名1
        /// </summary>
        /// <param name="parameters">签名字典</param>
        /// <param name="secret">签名密钥</param>
        /// <returns>签名</returns>
        public static string SignRequest(IDictionary<string, object> parameters, string secret)
        {
            string plain;

            return SignRequest(parameters, secret, out plain);
        }

        /// <summary>
        /// 给请求签名2
        /// </summary>
        /// <param name="request">请求入参体</param>
        /// <param name="secret">签名密钥</param>
        /// <returns>签名</returns>
        public static string SignRequest(object request, string secret)
        {
            string plain;

            var parameters = GetParametersDictionary(request);

            return SignRequest(parameters, secret, out plain);
        }
        
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="sign"></param>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public static bool Validate(string sign, IDictionary<string, object> dictionary,string secrectKey)
        {
            string sign1 = SignRequest(dictionary, secrectKey);

            return sign1 == sign;
        }

        /// <summary>
        /// 验证签名 2
        /// </summary>
        /// <param name="sign"></param>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public static bool Validate(string sign, object request, string secrectKey)
        {
            string sign1 = SignRequest(request, secrectKey);

            return sign1 == sign;
        }
        #region 私有方法

        /// <summary>
        /// 给请求签名 -私有方法
        /// </summary>
        /// <param name="parameters">签名字典</param>
        /// <param name="secret">签名密钥</param>
        /// <param name="plain">签名明文</param>
        /// <returns>签名</returns>
        private static string SignRequest(IDictionary<string, object> parameters, string secret, out string plain)
        {
            // 第一步：把字典按Key的字母顺序排序
            IDictionary<string, object> sortedParams = new SortedDictionary<string, object>(parameters, StringComparer.Ordinal);
            IEnumerator<KeyValuePair<string, object>> dem = sortedParams.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder query = new StringBuilder(secret);
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value == null ? "" : dem.Current.Value.ToString();
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    query.Append(key).Append(value);
                }
            }
            query.Append(secret);
            plain = query.ToString();
            // 第三步：使用MD5加密
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(plain));

            // 第四步：把二进制转化为大写的十六进制
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                string hex = bytes[i].ToString("X");
                if (hex.Length == 1)
                {
                    result.Append("0");
                }
                result.Append(hex);
            }

            return result.ToString();
        }
        
        /// <summary>
        /// 获取签名参数
        /// </summary>
        /// <returns></returns>
        private static IDictionary<string, object> GetParametersDictionary(object request)
        {
            string parameters = JsonConvert.SerializeObject(request);
            Dictionary<string, object> dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(parameters);

            dic.Remove("Sign");
            dic.Remove("Header");
            return dic;
        }
        
        #endregion
    }
}
