using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 
    /// </summary>
    public static class DictionaryHelper
    {
        #region 扩展方法

        /// <summary>
        /// 根据键获取字典中的值
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns>返回值</returns>
        public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key)
        {
            if (dict.ContainsKey(key))
            {
                return dict[key];
            }
            return default(TValue);
        }

        /// <summary>
        /// 根据键集合返回字典所包含的值集合
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dict"></param>
        /// <param name="keys"></param>
        /// <returns>值数组</returns>
        public static TValue[] GetValues<TKey, TValue>(this IDictionary<TKey, TValue> dict, IEnumerable<TKey> keys)
        {
            if (keys == null)
                return null;
            List<TValue> values = new List<TValue>();
            foreach (var k in keys)
            {
                if (dict.ContainsKey(k))
                {
                    values.Add(dict[k]);
                }
            }
            return values.ToArray();
        }

        /// <summary>
        /// 根据键字符串获取值（如：1，2，3 获取: 售后包租,带租约销售,其它）
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="keys">键值字符串</param>
        /// <param name="nullTip"></param>
        /// <param name="separatorJoin">拼接字符串</param>
        /// <param name="separatorSplit">分隔符</param>
        /// <returns>返回拼接好的字符串</returns>
        public static string GetValueString(this IDictionary<int, string> dict, string keys, string nullTip = null, string separatorJoin = ",", char separatorSplit = ',')
        {
            if (string.IsNullOrEmpty(keys))
                return nullTip;
            return string.Join(separatorJoin, dict.GetValues(keys.Split(separatorSplit).Select(p => Convert.ToInt32(p))));
        }



        /// <summary>
        /// 根据键字符串获取值（如：1，2，3 获取: 售后包租,带租约销售,其它）
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="keys">键值字符串</param>
        /// <param name="nullTip"></param>
        /// <param name="separatorJoin">拼接字符串</param>
        /// <param name="separatorSplit">分隔符</param>
        /// <returns>返回拼接好的字符串</returns>
        public static string GetValueString(this IDictionary<string, string> dict, string keys, string nullTip = null, string separatorJoin = ",", char separatorSplit = ',')
        {
            if (string.IsNullOrEmpty(keys))
                return nullTip;
            return string.Join(separatorJoin, dict.GetValues(keys.Split(separatorSplit)));
        }

        /// <summary>
        /// 获取字符串
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="separatorJoin">拼接字符串</param>
        /// <returns>返回拼接好的字符串</returns>
        public static string GetValueString<T>(this IDictionary<T, string> dict, string separatorJoin = ",")
        {
            return string.Join(separatorJoin, dict.Values);
        }

        /// <summary>
        /// 获取字典JSON格式字符串
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static string ToJsonString<TKey, TValue>(this IDictionary<TKey, TValue> dict)
        {
            StringBuilder result = new StringBuilder("{");

            foreach (var i in dict)
            {
                result.Append(string.Format("\"{0}\":\"{1}\",", i.Key, i.Value));
            }
            result.Replace(',', '}', result.Length - 1, 1);
            return result.ToString();
        }

        /// <summary>
        /// 获取字典JSON格式字符串,用于radio数据
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static string ToRadioString<TKey, TValue>(this IDictionary<TKey, TValue> dict)
        {
            StringBuilder result = new StringBuilder("[");

            foreach (var i in dict)
            {
                result.Append("{" + string.Format("\"val\":\"{0}\",\"txt\":\"{1}\"", Convert.ToInt32(i.Key), i.Value) + "},");
            }
            result.Replace(',', ']', result.Length - 1, 1);
            return result.ToString();
        }

        /// <summary>
        /// 获取字典JSON格式字符串,用于select数据
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dict"></param>
        /// <param name="isHead"></param>
        /// <param name="defaultTxt"></param>
        /// <returns></returns>
        public static string ToSelectString<TKey, TValue>(this IDictionary<TKey, TValue> dict, bool isHead = false, string defaultTxt = null)
        {
            StringBuilder result = new StringBuilder("[");
            if (isHead)
            {
                string content = defaultTxt ?? "请选择";
                result.Append("{" + string.Format("\"val\":\"{0}\",\"txt\":\"{1}\"", "", content) + "},");
            }
            foreach (var i in dict)
            {
                //如果为枚举，则转为int类型
                if (i.Key.GetType().BaseType == typeof(System.Enum))
                {
                    result.Append("{" + string.Format("\"val\":\"{0}\",\"txt\":\"{1}\"", Convert.ToInt32(i.Key), i.Value) + "},");
                }
                else
                {
                    result.Append("{" + string.Format("\"val\":\"{0}\",\"txt\":\"{1}\"", i.Key, i.Value) + "},");
                }

            }
            if (result.Length > 1)
            {
                result.Replace(',', ']', result.Length - 1, 1);
            }
            else
            {
                result.Append(']');
            }
            return result.ToString();
        }

        #endregion
    }
}
