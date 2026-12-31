using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PaPay.Models;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.PayCenter.SDK.PaPay.PayUtils
{
    public static class PaPayDataBuilder
    {
        static Log _log=new Log("PaPayDataBuilder");
        public static TRequest CreateRequest<TRequest>(object order, PaPayAccount account) where TRequest : PaPayBase, new()
        {
            var result = new TRequest();
            result.InitRequest(order, account);
            return result;
        }
        public static string MakeSign<TRequest>(TRequest request) where TRequest : PaPayBase
        {
            var dic = TypeInfoUtil.GetSignDictionary(request);
            var keys = dic.Keys.ToArray();
            Array.Sort(keys, (a, b) => string.Compare(a, b, StringComparison.Ordinal));
            StringBuilder signSb = new StringBuilder();
            foreach (var k in keys)
            {

                if (dic[k] == null)
                {
                    continue;
                }
                if (dic[k] is decimal && (decimal)dic[k] == 0)
                {
                    continue;
                }
                if (dic[k] is DateTime && (DateTime)dic[k] == DateTime.MinValue)
                    continue;
                if (dic[k] is ValueType || dic[k] is string)
                {
                    //if (dic[k].ToString().IsChinaString())
                    //    signSb.Append($"{k}={HttpUtility.HtmlEncode(dic[k].ToString())}&");
                    //else
                        signSb.Append($"{k}={dic[k] }&");
                }
                else
                    signSb.Append($"{k}={JsonConvert.SerializeObject(dic[k])}&");
            }
            var signString = signSb.ToString().TrimEnd('&') + request.PayKey;
            _log.Info($"平安付签名原串：{signString}");
            return Sha256Encrypt(signString);
        }

        public static string ToPostData<TRequest>(TRequest request)
        {
            var dic = TypeInfoUtil.GetParamDic(request);
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                if(string.IsNullOrEmpty(pair.Value))
                    continue;

                string value;
                //if (pair.Value.IsChinaString())
                //    value = HttpUtility.HtmlEncode(pair.Value);
                //else
                    value = pair.Value;
                sb.Append($"{pair.Key}={HttpUtility.HtmlEncode(value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }
        public static bool ValidateSign(string notify, string paykey)
        {
            string sign = "";
            var ary = notify.Split('&');
            var dic = new SortedDictionary<string, string>();
            foreach (var str in ary)
            {
                var index = str.IndexOf('=');
                if (index < 0)
                    continue;
                var key = str.Substring(0, index);
                var value = str.Substring(index + 1, str.Length - index - 1);
                //sign需要URL解码后用于后续验证
                if (key == "signature")
                {
                    sign = HttpUtility.UrlDecode(value);
                    continue;
                }
                if (key == "signMethod")
                {
                    continue;
                }
                //if (HttpUtility.UrlDecode(value,Encoding.UTF8).IsChinaString())
                //    dic.Add(key, value);
                //else
                dic.Add(key, HttpUtility.UrlDecode(value, Encoding.UTF8));
            }
            var keys = dic.Keys.ToArray();
            Array.Sort(keys, (a, b) => string.Compare(a, b, StringComparison.Ordinal));
            StringBuilder sb = new StringBuilder();
            foreach (var key in keys)
            {
                sb.Append($"{key}={dic[key]}&");
            }
            var signStr = sb.ToString().TrimEnd('&') + paykey;
            var createSign = Sha256Encrypt(signStr);
            return createSign.Equals(sign);
        }

        public static bool ValidateOffLineSign(string notify, string payKey)
        {
            var dic = new SortedDictionary<string, string>();
            var obj = JObject.Parse(notify);
            string sign = "";
            foreach (var item in obj)
            {
                if (item.Value == null)
                    continue;
                string value = item.Value?.ToString();
                if (item.Key != "signature")
                    dic.Add(item.Key, value);
                else
                    sign = value;
            }
            var keys = dic.Keys.ToArray();
            Array.Sort(keys, (a, b) => string.Compare(a, b, StringComparison.Ordinal));
            StringBuilder sb = new StringBuilder();
            foreach (var key in keys)
            {
                if (!string.IsNullOrEmpty(dic[key]))
                    sb.Append($"{key}={dic[key]}&");
            }
            var signStr = sb.ToString() + payKey;
            var createSign = Sha1(signStr, Encoding.UTF8);
            return createSign.Equals(sign);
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
                    try
                    {
                        if (!string.IsNullOrEmpty(value))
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

        static string Sha256Encrypt(string signStr, string encoding = "UTF-8")
        {
            var coding = Encoding.GetEncoding(encoding);
            var buffer = coding.GetBytes(signStr);
            SHA256 sha256 = new SHA256Managed();
            var result = sha256.ComputeHash(buffer);
            StringBuilder sb = new StringBuilder();
            foreach (var b in result)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
        /// <summary>  
        /// Sha1 加密，返回大写字符串  
        /// </summary>  
        /// <param name="content">需要加密字符串</param>  
        /// <param name="encode">指定加密编码</param>  
        /// <returns>返回40位大写字符串</returns>  
        static string Sha1(string content, Encoding encode)
        {
            try
            {
                SHA1 sha1 = new SHA1CryptoServiceProvider();
                byte[] bytes_in = encode.GetBytes(content);
                byte[] bytes_out = sha1.ComputeHash(bytes_in);
                sha1.Dispose();
                string result = BitConverter.ToString(bytes_out);
                result = result.Replace("-", "");
                return result.ToLower();
            }
            catch (Exception ex)
            {
                throw new Exception("SHA1加密出错：" + ex.Message);
            }
        }
    }
}
