using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PayUtil;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UnionPay.PayUtils
{
    public class UnionPayDataBuilder 
    {
        public TRequest CreateRequest<TRequest>(object order, UnionPayAccount account) where TRequest : UnionPayRequestBase,new ()
        {
            var result=new TRequest();
            result.InitRequest(order,account);
            return result;
        }
        public string MakeSign<TRequest>(TRequest request) where TRequest : UnionPayRequestBase
        {
            var dic = TypeInfoUtil.GetSignDictionary(request);
            StringBuilder signSb=new StringBuilder();
            foreach (var pair in dic)
            {
                if (pair.Value == null)
                {
                    continue;
                }
                if (pair.Value is decimal && (decimal)pair.Value == 0)
                {
                    continue;
                }
                if (pair.Value is DateTime && (DateTime)pair.Value == DateTime.MinValue)
                    continue;
                if (pair.Value is ValueType || pair.Value is string)
                    signSb.Append($"{pair.Key}={pair.Value}&");
                else
                    signSb.Append($"{pair.Key}={JsonConvert.SerializeObject(pair.Value)}&");
            }
            var signString = signSb.ToString().TrimEnd('&');
            return UnionPaySecurity.Sign(signString, request.Cert.PrivateKey);
        }

        public string ToPostData<TRequest>(TRequest request)
        {
            var dic = TypeInfoUtil.GetParamDic(request);
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                sb.Append($"{pair.Key}={HttpUtility.UrlEncode(pair.Value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }
        public bool ValidateSign(string notify,string publicKey)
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
                //if (key == "signPubKeyCert")
                //{
                //    publicKey = HttpUtility.UrlDecode(value);
                //}
                dic.Add(key, HttpUtility.UrlDecode(value));
            }
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string,string> item in dic)
            {
                sb.Append($"{item.Key}={item.Value}&");
            }
            var signStr = sb.ToString().TrimEnd('&');
            return UnionPaySecurity.ValidateSign(sign, signStr, publicKey);
        }
        /// <summary>
        /// 从通知字符串中解析为响应类型
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="notify"></param>
        /// <returns></returns>
        public TRequest FromString<TRequest>(string notify) 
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

