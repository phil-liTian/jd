using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.AliPay.AliEncrypt;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay
{
    /// <summary>
    /// 支付宝请求参数构造器
    /// </summary>
    public static class AliPayDataBuilder
    {
        /// <summary>
        /// 发起请求字段
        /// </summary>
        private static readonly ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>> RequestParams = new ConcurrentDictionary<RuntimeTypeHandle, List<PropertyInfo>>();
        /// <summary>
        /// 创建请求数据
        /// </summary>
        /// <typeparam name="TData"></typeparam>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static TData CreateRequest<TData, TOrder>(TOrder order, AliPayAccount account) where TData : AliData,new()
        {
            var result = new TData();
            result.Init(order, account);
            return result;
        }

        /// <summary>
        /// 根据请求参数生成签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="isOldVersion"></param>
        /// <param name="signType"></param>
        /// <returns></returns>
        public static string MakeSign<T>(T t,bool isOldVersion=false,string signType="RSA") where T : AliData
        {
            try
            {
                var dic = GetSignDictionary(t);
                var signDic = new SortedDictionary<string, string>();
                foreach (var pair in dic)
                {
                    if (pair.Value == null)
                    {
                        continue;
                    }

                    if (pair.Value is decimal && (decimal) pair.Value == 0)
                    {
                        continue;
                    }
                    if (pair.Value is DateTime && (DateTime) pair.Value == DateTime.MinValue)
                        continue;
                    if (pair.Value is ValueType || pair.Value is string)
                        signDic.Add(pair.Key, pair.Value.ToString());
                    else
                    {
                        var jSetting = new JsonSerializerSettings {NullValueHandling = NullValueHandling.Ignore};
                        signDic.Add(pair.Key, JsonConvert.SerializeObject(pair.Value, Formatting.Indented,jSetting));
                    }
                }
                if (isOldVersion)
                    return RSAFromPkcs8.RsaSign(signDic, t.PrivateKey);
                return AliPaySignature.RSASign(signDic, t.PrivateKey,signType:signType);
            }
            catch
            {
                throw new McPayException(ResponseCode.PrivateKeyError);
            }
        }
        /// <summary>
        /// 获取参数字典
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t">请求参数实体对象</param>
        /// <returns></returns>
        public static IDictionary<string, string> GetParamDic<T>(T t) where T : AliData
        {
            var dic = GetRequestDictionary(t);
            var result=new Dictionary<string,string>();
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
                {
                    var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                    result.Add(pair.Key,JsonConvert.SerializeObject(pair.Value,Formatting.Indented,jSetting));
                }
            }
            return result;
        }
        /// <summary>
        /// 将请求实体改为form表单格式字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static string ToUrlData<T>(T t) where T : AliData
        {
            var dic = GetParamDic(t);
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                    sb.Append($"{pair.Key}={HttpUtility.UrlEncode(pair.Value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="responseStr">通知字符串</param>
        /// <param name="aliPublicKey">支付宝公钥</param>
        /// <returns></returns>
        public static bool ValidateSign(string responseStr,string aliPublicKey)
        {
            string sign = "";
            string charSet = "";
            var signType = "";
            var ary = responseStr.Split('&');
            var dic=new SortedDictionary<string,string>();
            //StringBuilder sb=new StringBuilder();
            foreach (var str in ary)
            {
                var index = str.IndexOf('=');
                if(index<0)
                    continue;
                var key = str.Substring(0, index);
                var value = str.Substring(index+1, str.Length - index - 1);
                //sign需要URL解码后用于后续验证
                if (key == "sign")
                {
                    sign = HttpUtility.UrlDecode(value);
                    continue;
                }
                //sign_type参数不参与签名及验证
                if (key == "sign_type")
                {
                    signType = HttpUtility.UrlDecode(value);
                    continue;
                }
                if (key == "charset")
                    charSet = value;
                dic.Add(key, HttpUtility.UrlDecode(value));
                //sb.Append($"{str}&");
            }
            charSet = string.IsNullOrEmpty(charSet) ? "utf-8" : charSet;
            signType = string.IsNullOrEmpty(signType) ? "RSA" : signType;
            //return AliPaySignature.RsaCheckSign(dic, aliPublicKey, charSet, signType);
            //var signStr = sb.ToString().TrimEnd('&');
            return RSAFromPkcs8.SignCheck(dic, sign, aliPublicKey,signType, charSet);
        }
        /// <summary>
        /// 从支付宝回调的字符串中解析为响应类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static T FromString<T>(string notify) where T : AliData
        {
            var t = Activator.CreateInstance<T>();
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
            var properties = GetRequestProperties(t);
            foreach (var p in properties)
            {
                var name = p.GetCustomAttributes<HttpParamAttribute>(true).FirstOrDefault()?.Name;
                if (string.IsNullOrEmpty(name))
                    continue;
                var value = "";
                if (dic.TryGetValue(name, out value))
                {
                    if (!string.IsNullOrEmpty(value))
                        try
                        {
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
        /// <summary>
        /// 获取请求参数实体类型中需要签名的属性信息列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        private static List<PropertyInfo> GetRequestProperties<T>(T t) where T : AliData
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
        private static SortedDictionary<string, object> GetSignDictionary<T>(T t) where T : AliData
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
                    {
                        var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                        dic.Add(attr.Name, JsonConvert.SerializeObject(o,Formatting.Indented,jSetting));
                    }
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
        private static SortedDictionary<string, object> GetRequestDictionary<T>(T t) where T : AliData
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
