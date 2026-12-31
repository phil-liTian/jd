using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.PayCenter.SDK
{
    public static class XmlExtension
    {
        public static string ToXml(this object t) 
        {
            //数据为空时不能转化为xml格式
            var dic = t.GetRequestDictionary();

            string xml = "<xml>";
            foreach (KeyValuePair<string, object> pair in dic)
            {
                //字段值不能为null，会影响后续流程
                if (pair.Value == null)
                {
                    //Log.Error(this.GetType().ToString(), "WxPayData内部含有值为null的字段!");
                    throw new Exception("WxPayData内部含有值为null的字段!");
                }
                if (pair.Value is int && ((int)pair.Value == 0 && pair.Key != "attach"))
                    continue;
                if (pair.Value is int)
                {
                    xml += "<" + pair.Key + ">" + pair.Value + "</" + pair.Key + ">";
                }
                else if (pair.Value is string)
                {
                    xml += "<" + pair.Key + ">" + "<![CDATA[" + pair.Value + "]]></" + pair.Key + ">";
                }
                else//除了string和int类型不能含有其他数据类型
                {
                    //Log.Error(this.GetType().ToString(), "WxPayData字段数据类型错误!");
                    throw new Exception("WxPayData字段数据类型错误!");
                }
            }
            xml += "</xml>";
            return xml;
        }

        public static T FromXml<T>(string xml) 
        {
            var t = Activator.CreateInstance<T>();
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(xml);
            var root = xmlDoc.FirstChild;
            var nodes = root.ChildNodes;
            var properties = t.GetRequestProperties();
            foreach (var p in properties)
            {
                var name = p.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault()?.Name;
                if (string.IsNullOrEmpty(name))
                    continue;
                var value = nodes.Cast<XmlElement>().FirstOrDefault(a => a.Name == name)?.InnerText;
                if (!string.IsNullOrEmpty(value))
                {
                    try
                    {
                        if (p.PropertyType == typeof(DateTime))
                            p.SetValue(t, DateTime.ParseExact(value, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture));
                        else
                            p.SetValue(t, Convert.ChangeType(value, p.PropertyType));
                    }
                    catch (Exception)
                    {
                        //igone
                    }

                }
            }
            return t;
        }
    }
}
