using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Code
{
    public static class SignHelper
    {
        /// <summary>
        /// 转换为{string:string}的字典，默认使用ToString，时间格式化为【yyyy-MM-dd HH:mm:ss】,object使用Newtonsoft.Json.JsonConvert.SerializeObject序列化
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="ignoreAttributes">忽略标注有此特性的字段</param>
        /// <param name="isSkipNull">是否跳过值为null的字段</param>
        /// <param name="isSkipNullOrEmptyValue">是否跳过转后为空值的字段</param>
        /// <returns></returns>
        public static Dictionary<string, string> ToStringValueDictionary(this object obj, List<Type> ignoreAttributes = null, bool isSkipNull = true, bool isSkipNullOrEmptyValue = true)
        {
            Func<System.Reflection.PropertyInfo, object, string> convertFunc = (p, v) =>
            {
                string res;
                switch (p.PropertyType.Name)
                {
                    case "Object":
                        res = Newtonsoft.Json.JsonConvert.SerializeObject(v);
                        break;
                    case "DateTime":
                        res = ((DateTime)v).ToString("yyyy-MM-dd HH:mm:ss");
                        break;
                    default:
                        res = v.ToString();
                        break;
                }
                return res;
            };
            return ToStringValueDictionary(obj, convertFunc, ignoreAttributes: ignoreAttributes, isSkipNull: isSkipNull, isSkipNullOrEmptyValue: isSkipNullOrEmptyValue);
        }

        /// <summary>
        /// 转换为{string:string}的字典
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="convertFunc">字段转换委托</param>
        /// <param name="ignoreAttributes">忽略标注有此特性的字段</param>
        /// <param name="isSkipNull">是否跳过值为null的字段</param>
        /// <param name="isSkipNullOrEmptyValue">是否跳过转后为空值的字段</param>
        /// <returns></returns>
        public static Dictionary<string, string> ToStringValueDictionary(this object obj, Func<System.Reflection.PropertyInfo, object, string> convertFunc, List<Type> ignoreAttributes = null, bool isSkipNull = true, bool isSkipNullOrEmptyValue = true)
        {
            var properties = obj.GetType().GetProperties();
            var dic = new Dictionary<string, string>();
            foreach (var property in properties)
            {
                var value = property.GetValue(obj);
                if (value == null && isSkipNull)
                {
                    continue;
                }

                //处理按特性跳过的字段
                bool skipFlag = false;
                var attributes = property.GetCustomAttributes(true);
                foreach (var attribute in attributes)
                {
                    if (ignoreAttributes.Contains(attribute.GetType()))
                    {
                        skipFlag = true;
                        break;
                    }
                }
                if (skipFlag)
                {
                    continue;
                }

                string strValue = convertFunc(property, value);
                if (string.IsNullOrEmpty(strValue) && isSkipNullOrEmptyValue)
                {
                    continue;
                }
                dic.Add(property.Name, strValue);
            }
            return dic;
        }

        /// <summary>
        /// 转换为{string:object}的字典
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="convertFunc">字段转换委托</param>
        /// <param name="ignoreAttributes"></param>
        /// <param name="isSkipNull">是否跳过值为null的字段</param>
        /// <param name="isSkipNullValue">是否跳过转后为null的字段</param>
        /// <returns></returns>
        public static Dictionary<string, object> ToDictionary(this object obj, Func<System.Reflection.PropertyInfo, object, object> convertFunc = null, List<Type> ignoreAttributes = null, bool isSkipNull = true, bool isSkipNullValue = true)
        {
            var properties = obj.GetType().GetProperties();
            var dic = new Dictionary<string, object>();
            foreach (var property in properties)
            {
                object value = property.GetValue(obj);
                if (value == null && isSkipNull)
                {
                    continue;
                }

                //处理按特性跳过的字段
                bool skipFlag = false;
                var attributes = property.GetCustomAttributes(true);
                foreach (var attribute in attributes)
                {
                    if (ignoreAttributes.Contains(attributes.GetType()))
                    {
                        skipFlag = true;
                        break;
                    }
                }
                if (skipFlag)
                {
                    continue;
                }

                if (convertFunc != null)
                {
                    value = convertFunc(property, value);
                }
                if (value == null && isSkipNullValue)
                {
                    continue;
                }
                dic.Add(property.Name, value);
            }
            return dic;
        }

        /// <summary>
        /// 将Key按ASCII值排序
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="asc">是否正序</param>
        /// <returns></returns>
        public static List<KeyValuePair<string, T>> GetListSortByASCII<T>(this Dictionary<string, T> dic, bool asc = true)
        {
            var keys = dic.GetKeysSortByASCII(asc: asc);
            var res = new List<KeyValuePair<string, T>>();
            foreach (var key in keys)
            {
                res.Add(new KeyValuePair<string, T>(key, dic[key]));
            }
            return res;
        }
        /// <summary>
        /// 获取按ASCII排序的Key
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="asc"></param>
        /// <returns></returns>
        public static IEnumerable<string> GetKeysSortByASCII<T>(this Dictionary<string, T> dic, bool asc = true)
        {
            var keys = dic.Keys.ToArray();
            Array.Sort(keys, string.CompareOrdinal);
            if (asc)
            {
                return keys;
            }
            else
            {
                return keys.Reverse();
            }
        }

        /// <summary>
        /// 获取待签名的字符串
        /// </summary>
        /// <param name="keyValues"></param>
        /// <param name="func"></param>
        /// <param name="joinString"></param>
        /// <returns></returns>
        public static string ToSignParamString(this List<KeyValuePair<string, string>> keyValues, Func<KeyValuePair<string, string>, string> func, string joinString)
        {
            var items = new List<string>();
            foreach (var item in keyValues)
            {
                items.Add(func(item));
            }
            return string.Join(joinString, items);
        }
    }
}
