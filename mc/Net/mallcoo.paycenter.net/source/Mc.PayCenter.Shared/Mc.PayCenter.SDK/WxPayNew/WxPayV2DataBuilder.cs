using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.WxPayNew.WxRequest;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.PayCenter.SDK.WxPayNew
{
    public class WxPayV2DataBuilder
    {
        /// <summary>
        /// 发起请求字段
        /// </summary>
        private static readonly ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>> RequestParams = new ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>>();

        /// <summary>
        /// 构建请求参数
        /// </summary>
        /// <typeparam name="T">请求参数类型</typeparam>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="account">收款账户信息</param>
        /// <param name="order">支付订单数据</param>
        /// <returns></returns>
        public static T CreateRequest<T, TOrder>(WxPayAccount account, TOrder order) where T : WxPayV2Model, new()
        {
            var result = new T();
            result.FromOrder(order, account);
            return result;
        }

        /// <summary>
        /// 创建签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="signType"></param>
        /// <returns></returns>
        public static string MakeSign<T>(T t, string signType = "MD5") where T : WxPayV2Model
        {
            var dic = GetSignDictionary(t);
            StringBuilder sb = new StringBuilder();
            foreach (var keyValuePair in dic)
            {
                if (keyValuePair.Value is int && ((int)keyValuePair.Value < 0 && keyValuePair.Key != "attach"))
                    continue;
                if (keyValuePair.Value is DateTime)
                    sb.Append(keyValuePair.Key + "=" + ((DateTime)keyValuePair.Value).ToString("yyyyMMddHHmmss") + "&");
                else
                    sb.Append(keyValuePair.Key + "=" + keyValuePair.Value + "&");
            }
            //转url格式
            string str = sb.ToString();//HttpUtility.UrlEncode(sb.ToString());
            //在string后加入API KEY
            str += "key=" + t.PayKey;
            switch (signType)
            {
                case "MD5":
                    //MD5加密
                    var md5 = MD5.Create();
                    var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
                    sb = new StringBuilder();
                    foreach (byte b in bs)
                    {
                        sb.Append(b.ToString("x2"));
                    }
                    //所有字符转为大写
                    return sb.ToString().ToUpper();
                case "HMAC-SHA256":
                    return HmacSha256(str, t.PayKey);
                default: throw new NotImplementedException("加密方式");
            }
        }

        public static bool ValidateSign<T>(T t) where T : WxPayV2Model
        {
            var sign = MakeSign(t, t.sign_type);
            return sign.Equals(t.sign);
        }
        public static bool ValidateSign(string notify, string paykey)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(notify);
            var root = xmlDoc.FirstChild;
            var nodes = root.ChildNodes;
            var elms = nodes.Cast<XmlElement>().ToList();
            var dic = new SortedDictionary<string, string>();
            var sign = "";
            var signType = "MD5";
            foreach (var elm in elms)
            {
                dic.Add(elm.Name, elm.InnerText);
            }

            if (dic.ContainsKey("sign"))
            {
                sign = dic["sign"];
                dic.Remove("sign");
            }

            if (dic.ContainsKey("sign_type"))
            {
                signType = dic["sign_type"];
            }
            var sb = new StringBuilder();
            foreach (var kv in dic)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                    sb.Append(kv.Key + "=" + kv.Value + "&");
            }

            sb.Append("key=" + paykey);
            var signStr = sb.ToString();
            var newSign = "";
            switch (signType)
            {
                case "MD5":
                    //MD5加密
                    var md5 = MD5.Create();
                    var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(signStr));
                    sb = new StringBuilder();
                    foreach (byte b in bs)
                    {
                        sb.Append(b.ToString("x2"));
                    }
                    //所有字符转为大写
                    newSign = sb.ToString().ToUpper();
                    break;
                case "HMAC-SHA256":
                    newSign = HmacSha256(signStr, paykey);
                    break;
                default: throw new NotImplementedException("加密方式");
            }

            return newSign == sign;
        }

        public static string ToXml<T>(T t) where T : WxPayV2Model
        {
            //数据为空时不能转化为xml格式
            var dic = GetRequestDictionary(t);

            string xml = "<xml>";
            foreach (KeyValuePair<string, object> pair in dic)
            {
                //字段值不能为null，会影响后续流程
                if (pair.Value == null)
                {
                    throw new McPayException(ResponseCode.InvalidParam, $"WxPayData内部含有值为null的字段!");
                }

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
                    throw new McPayException(ResponseCode.InvalidParam, $"WxPayData字段数据类型错误!");
                }
            }
            xml += "</xml>";
            return xml;
        }

        public static T FromXml<T>(string xml) where T : WxPayV2Model
        {
            var t = Activator.CreateInstance<T>();
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(xml);
            var root = xmlDoc.FirstChild;
            var nodes = root.ChildNodes;
            var properties = GetRequestProperties(t);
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


        private static List<PropertyInfo> GetRequestProperties<T>(T t) where T : WxPayV2Model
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

        private static SortedDictionary<string, object> GetSignDictionary<T>(T t) where T : WxPayV2Model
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

        private static SortedDictionary<string, object> GetRequestDictionary<T>(T t) where T : WxPayV2Model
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
        private static string HmacSha256(string message, string secret = "")
        {
            secret = secret ?? "";
            var encoding = new System.Text.UTF8Encoding();
            byte[] keyByte = encoding.GetBytes(secret);
            byte[] messageBytes = encoding.GetBytes(message);
            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
                StringBuilder displayString = new StringBuilder();
                for (int counter = 0; counter < hashmessage.Length; counter++)
                {
                    displayString.Append(hashmessage[counter].ToString("x2"));
                }

                return displayString.ToString().ToUpper();
            }
        }

        /// <summary>
        /// xml转换字典
        /// </summary>
        /// <param name="xmlContent"></param>
        /// <returns></returns>
        public static SortedDictionary<string, string> ConvertXmlToDic(string xmlContent) 
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(xmlContent);
            var root = xmlDoc.FirstChild;
            var nodes = root.ChildNodes;

            var elms = nodes.Cast<XmlElement>().ToList();
            var dic = new SortedDictionary<string, string>();
            foreach (var elm in elms)
            {
                dic.Add(elm.Name, elm.InnerText);
            }
            return dic;
        }
    }
}
