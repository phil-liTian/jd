using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.PayUtil
{
    public static class TypeInfoUtil
    {
        /// <summary>
        /// 发起请求字段
        /// </summary>
        private static readonly ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>> RequestParams = new ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>>();
  
     
        /// <summary>
        /// 获取参数字典
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t">请求参数实体对象</param>
        /// <returns></returns>
        public static IDictionary<string, string> GetParamDic<T>(T t) 
        {
            var dic = GetRequestDictionary(t);
            var result = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in dic)
            {
                //字段值不能为null，会影响后续流程
                if (pair.Value == null)
                {
                    continue;
                }
                //类型为decimal且值为0时不加入
                if (pair.Value is decimal && (decimal)pair.Value == 0)
                {
                    continue;
                }
                //为时间格式且为空值时不加入
                if (pair.Value is DateTime && (DateTime)pair.Value == DateTime.MinValue)
                    continue;
                //如果是值类型或String类型，直接转为字符串后添加，否则直接用json.net序列化
                if (pair.Value is ValueType || pair.Value is string)
                    result.Add(pair.Key, pair.Value.ToString());
                else
                    result.Add(pair.Key, JsonConvert.SerializeObject(pair.Value));
            }
            return result;
        }
  
       
 
        /// <summary>
        /// 获取请求参数实体类型中需要签名的属性信息列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static List<PropertyInfo> GetRequestProperties<T>(T t) 
        {
            List<PropertyInfo> list;
            //取类型的句柄
            var handle = t.GetType().TypeHandle;
            //查找缓存字典中是否已有数据，有就直接返回
            if (RequestParams.TryGetValue(handle, out list))
                return list;
            //取所有标记了 HttpParamAttribute 标签的属性信息
            list =
                t.GetType()
                    .GetProperties()
                    .Where(a => a.GetCustomAttributes(typeof(HttpParamAttribute), true).Any())
                    .ToList();
            //缓存到字典中
            RequestParams[handle] = list;
            return list;
        }
        /// <summary>
        /// 获取请求参数实体中需要签名的字段及值
        /// </summary>
        /// <typeparam name="T">请求参数实体类型</typeparam>
        /// <param name="t">请求参数实体</param>
        /// <returns></returns>
        public static SortedDictionary<string, object> GetSignDictionary<T>(T t) 
        {
            //取请求参数实体类型的需要签名的属性
            var properties = GetRequestProperties(t);
            var dic = new SortedDictionary<string, object>();
            //遍历取到的属性信息
            foreach (var item in properties)
            {
                var o = item.GetValue(t);
                if (o == null)
                    continue;
                //取标记的HttpParam特性
                var attr = item.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault();
                //如果特性标记为需要签名，则将其名字及值添加到返回字典中
                if (attr?.NeedSign == true && !string.IsNullOrEmpty(attr.Name))
                {
                    if (o is string || o is ValueType)
                        dic.Add(attr.Name, o);
                    else
                        dic.Add(attr.Name, JsonConvert.SerializeObject(o));
                }
            }
            return dic;
        }
        /// <summary>
        /// 取请求参数类型所有需要用于请求的参数信息（无论是否需要用于签名）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static SortedDictionary<string, object> GetRequestDictionary<T>(T t) 
        {
            var properties = GetRequestProperties(t);
            var dic = new SortedDictionary<string, object>();
            foreach (var item in properties)
            {
                var o = item.GetValue(t);
                if (o == null)
                    continue;
                var name = item.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault()?.Name;
                if (!string.IsNullOrEmpty(name))
                    dic.Add(name, o);
            }
            return dic;
        }

        public static SortedDictionary<string, string> GetRequestSortedDictionary<T>(T t)
        {
            var properties = GetRequestProperties(t);
            var dic = new SortedDictionary<string, string>();
            foreach (var item in properties)
            {
                var o = item.GetValue(t);
                if (o == null)
                    continue;
                var name = item.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault()?.Name;
                if (!string.IsNullOrEmpty(name))
                    dic.Add(name, o.ToString());
            }
            return dic;
        }

        public static SortedDictionary<string, string> GetRequestStringSignSortedDictionary<T>(T t)
        {
            //取请求参数实体类型的需要签名的属性
            var properties = GetRequestProperties(t);
            var dic = new SortedDictionary<string, string>();
            //遍历取到的属性信息
            foreach (var item in properties)
            {
                var o = item.GetValue(t);
                if (o == null)
                    continue;
                //取标记的HttpParam特性
                var attr = item.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault();
                //如果特性标记为需要签名，则将其名字及值添加到返回字典中
                if (attr?.NeedSign == true && !string.IsNullOrEmpty(attr.Name))
                {
                    dic.Add(attr.Name, o.ToString());
                }
            }
            return dic;
        }
    }
}
