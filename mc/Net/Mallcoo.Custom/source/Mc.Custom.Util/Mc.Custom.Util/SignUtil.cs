using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Util
{
    public class SignUtil
    {
        [System.AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
        public sealed class IgnoreSignAttribute : Attribute
        {

            // This is a positional argument
            public IgnoreSignAttribute()
            {

            }

        }

        private static readonly char[] alphabet;
        private static readonly char[] alphabetUpper;

        static SignUtil()
        {
            alphabet = new char[26];
            alphabetUpper = new char[26];
            for (int i = 0; i < alphabet.Length; i++)
            {

                alphabetUpper[i] = (char)(i + 65);
                alphabet[i] = (char)(i + 65 + 32);
            }
        }

        /// <summary>
        /// 基础的HMAC_SHA256签名实现
        /// </summary>
        /// <param name="paramEntity"></param>
        /// <param name="appSecret"></param>
        /// <returns></returns>
        public static string Simple_HMAC_SHA256_Sign(object paramEntity, string appSecret)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();

            BuildSignParam(ref paramList, paramEntity, true);

            paramList = paramList.OrderBy(o => o.Key, StringComparer.Ordinal).ToList();
            string paramString = string.Join(",", paramList.Select(o => $"{o.Key}:{o.Value}"));

            return CryptoUtil.HMAC_SHA256(appSecret, paramString);
        }

        /// <summary>
        /// 基础的MD5签名实现
        /// </summary>
        /// <param name="paramEntity"></param>
        /// <returns></returns>
        public static string Simple_MD5_32_Sign(object paramEntity)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();

            BuildSignParam(ref paramList, paramEntity, true);

            paramList = paramList.OrderBy(o => o.Key, StringComparer.Ordinal).ToList();
            string paramString = string.Join(",", paramList.Select(o => $"{o.Key}:{o.Value}"));

            return CryptoUtil.MD5_32(paramString);
        }

        /// <summary>
        /// MD5签名实现,默认参数已按Key实现字典排序
        /// </summary>
        /// <param name="paramEntity"></param>
        /// <returns></returns>
        public static string MD5_32_Sign(object paramEntity, Func<List<KeyValuePair<string, string>>, string> paramsFormatFunc, bool isDefaultLowerKey = false, Func<object, Type, string> notValueTypeFunc = null)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();

            BuildSignParam(ref paramList, paramEntity, isDefaultLowerKey: isDefaultLowerKey, notValueTypeFunc: notValueTypeFunc);

            paramList = paramList.OrderBy(o => o.Key, StringComparer.Ordinal).ToList();

            string paramString = paramsFormatFunc(paramList);

            return CryptoUtil.MD5_32(paramString);
        }

        /// <summary>
        /// 随机字符串
        /// </summary>
        /// <param name="length">长度</param>
        /// <param name="useNum">使用数字</param>
        /// <param name="useAlphabet">使用字母</param>
        /// <param name="otherLetters">使用其他字符</param>
        /// <returns></returns>
        public static string GetRandomString(int length, bool useNum = true, bool useAlphabet = false, char[] otherLetters = null)
        {
            List<int> type = new List<int>();
            if (useNum)
            {
                type.Add(0);
            }
            if (useAlphabet)
            {
                type.Add(1);
                type.Add(2);
            }
            if (otherLetters != null)
            {
                type.Add(3);
            }
            Random r = new Random();
            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                switch (r.Next(0, type.Count))
                {
                    case 0:
                        chars[i] = r.Next(0, 10).ToString()[0];
                        break;
                    case 1:
                        chars[i] = alphabet[r.Next(0, alphabet.Length)];
                        break;
                    case 2:
                        chars[i] = alphabetUpper[r.Next(0, alphabetUpper.Length)];
                        break;
                    case 3:
                        chars[i] = otherLetters[r.Next(0, otherLetters.Length)];
                        break;
                }
            }
            return new string(chars);
        }

        /// <summary>
        /// 获取签名参数 单层转换，非值类型(不含String)将转换为json字符串
        /// </summary>
        /// <param name="paramList">参数列表</param>
        /// <param name="entity">待签名实体</param>
        /// <param name="isDefaultLowerKey">未指定参数名时，字段名转换为小写</param>
        /// <param name="notValueTypeFunc">非值类型(不含String)时的处理，默认为转换成json字符串</param>
        public static void BuildSignParam(ref List<KeyValuePair<string, string>> paramList, object entity, bool isDefaultLowerKey = false, Func<object, Type, string> notValueTypeFunc = null)
        {
            if (entity == null)
            {
                return;
            }
            Type type = entity.GetType();
            var propertyInfos = type.GetProperties();
            foreach (var propertyInfo in propertyInfos)
            {
                //默认使用字段名
                string name = propertyInfo.Name;
                if (isDefaultLowerKey)
                {
                    name = name.ToLower();
                }
                var ignoreAttribute = propertyInfo.GetCustomAttributes(typeof(IgnoreSignAttribute), true);
                if (ignoreAttribute.Length > 0)
                {
                    continue;
                }
                //否则尝试使用JsonProperty
                var jsonPropertyAttribute = propertyInfo.GetCustomAttributes(typeof(JsonPropertyAttribute), true);
                if (jsonPropertyAttribute.Length > 0)
                {
                    name = (jsonPropertyAttribute[0] as JsonPropertyAttribute).PropertyName;
                }

                //if (propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.Name.Equals(typeof(String).Name))
                if (propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.Name == "String")
                {
                    string value = propertyInfo.GetValue(entity) + "";
                    paramList.Add(new KeyValuePair<string, string>(name, value));
                }
                else
                {
                    object data = propertyInfo.GetValue(entity);
                    string value;
                    if (notValueTypeFunc == null)
                    {
                        value = JsonConvert.SerializeObject(data);
                    }
                    else
                    {
                        value = notValueTypeFunc(data, propertyInfo.PropertyType);
                    }
                    paramList.Add(new KeyValuePair<string, string>(name, value));
                }
            }
        }

        public static bool ParamValid(object entity)
        {
            if (entity == null)
            {
                return false;
            }
            Type type = entity.GetType();
            var propertyInfos = type.GetProperties();
            foreach (var propertyInfo in propertyInfos)
            {
                //var ignoreAttribute = propertyInfo.GetCustomAttributes(typeof(IgnoreDataMemberAttribute), true);
                //if (ignoreAttribute.Length > 0)
                //{
                //    continue;
                //}
                //ignoreAttribute = propertyInfo.GetCustomAttributes(typeof(ParamAllowNullOrWhiteSpaceAttribute), true);
                //if (ignoreAttribute.Length > 0)
                //{
                //    continue;
                //}

                if (propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.Name.Equals(typeof(String).Name))
                {
                    string value = propertyInfo.GetMethod.Invoke(entity, null) + "";
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        return false;
                    }
                }
                else
                {
                    object data = propertyInfo.GetMethod.Invoke(entity, null);
                    if (data == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
