using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.WxPayNew
{
    public class WxPayNewDataBuilder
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
        public static T CreateRequest<T, TOrder>(WxPayNewAccount account, TOrder order)
        {
            var result = default(T);
            return result;
        }

        /// <summary>
        /// 创建签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="signType"></param>
        /// <returns></returns>
        public static string MakeSign<T>(T t, string signType = "MD5") //where T : WxPayModel
        {
            return "";
        }

        public static bool ValidateSign<T>(T t) //where T  : WxPayModel
        {
            return true;
        }


        private static List<PropertyInfo> GetRequestProperties<T>(T t) //where T : WxPayModel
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

        private static SortedDictionary<string, object> GetSignDictionary<T>(T t) //where T : WxPayModel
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

        private static SortedDictionary<string, object> GetRequestDictionary<T>(T t)// where T : WxPayModel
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
    }
}