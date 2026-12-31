using Mc.PayCenter.SDK.PayUtil;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    ///江苏银行数据加载类
    /// </summary>
    public class JsbPayDataBuilder
    {
        /// <summary>
        /// 发起请求字段
        /// </summary>
        private static readonly ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>> RequestParams = new ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>>();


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


        /// <summary>
        /// 创建签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="signType"></param>
        /// <returns></returns>
        public static string MakeSign<T>(T t, string signType = "RSA") where T : JsbPayRequestBase
        {
            var dic = PayUtil.TypeInfoUtil.GetSignDictionary(t);
            StringBuilder signSb = new StringBuilder();
            foreach (var keyValuePair in dic)
            {

                if (keyValuePair.Value is ValueType || keyValuePair.Value is string)
                    signSb.Append($"{keyValuePair.Key}={keyValuePair.Value}&");
                else
                    signSb.Append($"{keyValuePair.Key}={JsonConvert.SerializeObject(keyValuePair.Value)}&");
            }
            //转url格式
            var signString = signSb.ToString().TrimEnd('&');
            return "";
        }

         /// <summary>
        /// 组装提交的html
        /// </summary>
        public static string BuildSubmitForm(string postUrl)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendFormat("<meta http-equiv=\"Content-Type\" content=\"text/html; charset={0}\" />", "UTF-8");
            html.AppendLine("</head>");
            html.AppendLine("<body onload=\"OnLoadSubmit();\">");
            html.AppendFormat("<form id=\"pay_form\" action=\"{0}\" method=\"post\">", postUrl);

            html.AppendLine("</form>");
            html.AppendLine("<script type=\"text/javascript\">");
            html.AppendLine("<!--");
            html.AppendLine("function OnLoadSubmit()");
            html.AppendLine("{");
            html.AppendLine("document.getElementById(\"pay_form\").submit();");
            html.AppendLine("}");
            html.AppendLine("//-->");
            html.AppendLine("</script>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            string result = html.ToString();
            return result;
        }




        /// <summary>
        /// 从报文字符串中解析为响应类型
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static TRequest FromString<TRequest>(string message)
        {
            var t = Activator.CreateInstance<TRequest>();
            //将字符串按&分割 ，并在每一项中以=分割，取出键值对
            var dir = message.Split('&');
            var dic = new Dictionary<string, string>();
            foreach (var d in dir)
            {
                var index = d.IndexOf('=');
                if (index < 0)
                    continue;
                var key = d.Substring(0, index);
                var value = d.Substring(index + 1, d.Length - index - 1);
                if (!string.IsNullOrEmpty(value))
                {
                    if (key == "extendMap")
                    {
                        var extendDir = value.TrimStart('{').TrimEnd('}').Split(',');

                        foreach (var item in extendDir)
                        {
                            var extIndex = item.IndexOf('=');
                            if (extIndex < 0)
                                continue;
                            var extKey = item.Substring(0, extIndex).Trim();
                            var extValue = item.Substring(extIndex + 1, item.Length - extIndex - 1).Trim();
                            if (!string.IsNullOrEmpty(extValue))
                            {
                                dic.Add(extKey, extValue);
                            }
                        }
                    }
                    else
                    {
                        dic.Add(key, value);
                    }
                }
                    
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
