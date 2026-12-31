using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.SDK.WxPay;

namespace Mc.PayCenter.SDK
{
    public static class TypeExtenssions
    {
        /// <summary>
     /// 发起请求字段
     /// </summary>
        private static readonly ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>> RequestParams = new ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>>();

        public static List<PropertyInfo> GetRequestProperties(this object t) 
        {
            List<PropertyInfo> list;
            var handle = t.GetType().TypeHandle;
            if (RequestParams.TryGetValue(handle, out list))
                return list;
            list =
                t.GetType()
                    .GetProperties()
                    .Where(a => a.GetCustomAttributes(typeof(HttpParamAttribute), true).Any())
                    .ToList();
            RequestParams[handle] = list;
            return list;
        }

        public static SortedDictionary<string, object> GetSignDictionary(this object t) 
        {
            var properties = GetRequestProperties(t);
            var dic = new SortedDictionary<string, object>();
            foreach (var item in properties)
            {
                var o = item.GetValue(t);
                if (o == null)
                    continue;
                var attr = item.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault();
                if (attr?.NeedSign == true && !string.IsNullOrEmpty(attr.Name))
                    dic.Add(attr.Name, o);
            }
            return dic;
        }

        public static SortedDictionary<string, object> GetRequestDictionary(this object t)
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
    }
}
