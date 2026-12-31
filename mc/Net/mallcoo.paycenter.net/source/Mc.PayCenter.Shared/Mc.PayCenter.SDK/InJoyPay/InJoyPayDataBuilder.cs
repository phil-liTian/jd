using Mc.PayCenter.SDK.PayUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇
    /// </summary>
    public class InJoyPayDataBuilder
    {
        /// <summary>
        /// 由json转换成对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        public static T ConvertFromJson<T>(string jsonData)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jsonData);
        }


        /// <summary>
        /// 从通知字符串中解析为响应类型
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static TRequest FromString<TRequest>(string notify)
        {
            var t = Activator.CreateInstance<TRequest>();
            //将字符串按&分割 ，并在每一项中以=分割，取出键值对
            var dir = notify.Split('&');
            var dic = new Dictionary<string, string>();
            foreach (var d in dir)
            {
                var index = d.IndexOf('=');
                if (index < 0)
                    continue;
                var key = d.Substring(0, index);
                var value = d.Substring(index + 1, d.Length - index - 1);
                if (!string.IsNullOrEmpty(value))
                    dic.Add(key, HttpUtility.UrlDecode(value));
            }
            //var dic= dir.Select(d => d.Split('=')).Where(keys => keys.Length == 2).ToDictionary(keys => keys[0], keys => keys[1]);
            //通过反射设置实体的属性值，并将结果对象返回
            var properties = TypeInfoUtil.GetRequestProperties(t);
            foreach (var p in properties)
            {
                var name = p.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault()?.Name;
                if (string.IsNullOrEmpty(name))
                    continue;
                var value = "";
                if (dic.TryGetValue(name, out value))
                {
                    if (!string.IsNullOrEmpty(value))
                        p.SetValue(t, Convert.ChangeType(value, p.PropertyType));
                }
            }
            return t;
        }
    }
}
