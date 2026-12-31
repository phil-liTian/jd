using Newtonsoft.Json;
using OuterApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Web;

namespace OuterApi.Util
{
    public static class SignHelper
    {
        /// <summary>
        /// OuterAPI的默认签名实现
        /// </summary>
        /// <param name="paramEntity"></param>
        /// <param name="appSecret"></param>
        /// <returns></returns>
        public static string OuterAPISign(object paramEntity, string appSecret)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();

            BuildSignParam(ref paramList, paramEntity, true);

            paramList = paramList.OrderBy(o => o.Key, StringComparer.Ordinal).ToList();
            string paramString = string.Join(",", paramList.Select(o => $"{o.Key}:{o.Value}"));

            return EncryptHelper.HMAC_SHA256(appSecret, paramString);
        }

        /// <summary>
        /// 微众API签名实现
        /// </summary>
        /// <param name="paramEntity"></param>
        /// <param name="appSecret"></param>
        /// <returns></returns>
        public static string WeBankAPISign(object paramEntity, string appSecret, string body)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();
            BuildSignParam(ref paramList, paramEntity);
            var paramValList = paramList.Select(e => e.Value).ToList();
            paramValList.Add(appSecret);
            paramValList.Add(body);
            paramValList = paramValList.OrderBy(o => o, StringComparer.Ordinal).ToList();
            string paramString = string.Join("", paramValList);

            return EncryptHelper.HMAC_SHA1(paramString);
        }

        /// <summary>
        /// 大悦城签名实现
        /// </summary>
        /// <returns></returns>
        public static string JoyCitySign(object paramEntity, string md5Key)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();
            BuildSignParam(ref paramList, paramEntity);
            paramList.Add(new KeyValuePair<string, string>("key", md5Key));
            string paramString = string.Join("&", paramList.Select(o => $"{o.Key}={o.Value}"));
            return EncryptHelper.MD5_32(paramString);
        }


        /// <summary>
        /// 港汇恒隆签名实现
        /// </summary>
        /// <returns></returns>
        public static string GHHengLongSign(object paramEntity, string md5Key)
        {
            List<KeyValuePair<string, string>> paramList = new List<KeyValuePair<string, string>>();
            BuildSignParam(ref paramList, paramEntity);
            StringBuilder builder = new StringBuilder();
            foreach (var item in paramList.OrderBy(d => d.Key, StringComparer.Ordinal))
            {
                if (item.Value != null && typeof(string).Equals(item.Value.GetType()) && !string.IsNullOrEmpty(item.Value))
                {
                    builder.Append(item.Key + "=" + item.Value + "&");
                }
            }
            builder.Append("key=" + md5Key + "&");
            var signstr = builder.ToString().Trim('&');
            return EncryptHelper.MD5_32(signstr);
            //paramList = paramList.OrderBy(o => o.Key, StringComparer.Ordinal).ToList();
            //paramList.Add(new KeyValuePair<string, string>("key", md5Key));
            //string paramString = string.Join("&", paramList.Select(o => $"{o.Key}={o.Value}"));
            //return EncryptHelper.MD5_32(paramString);
        }



        /// <summary>
        /// 获取签名参数
        /// </summary>
        /// <param name="paramList">参数列表</param>
        /// <param name="entity">待签名实体</param>
        /// <param name="isDefaultLowerKey">未指定参数名时，字段名转换为小写</param>
        private static void BuildSignParam(ref List<KeyValuePair<string, string>> paramList, object entity, bool isDefaultLowerKey = false)
        {
            if (entity == null)
            {
                return;
            }
            Type type = entity.GetType();
            var propertyInfos = type.GetProperties();
            foreach (var propertyInfo in propertyInfos)
            {
                var ignoreAttribute = propertyInfo.GetCustomAttributes(typeof(IgnoreDataMemberAttribute), true);
                if (ignoreAttribute.Length > 0)
                {
                    continue;
                }
                var ignoreAPISignAttribute = propertyInfo.GetCustomAttributes(typeof(IgnoreAPISignAttribute), true);
                if (ignoreAPISignAttribute.Length > 0)
                {
                    continue;
                }
                var apiSignAttribute = propertyInfo.GetCustomAttributes(typeof(APISignAttribute), true);
                //默认使用字段名
                string name = propertyInfo.Name;
                if (isDefaultLowerKey == true)
                {
                    name = name.ToLower();
                }
                //有专属签名参数名，则使用
                if (apiSignAttribute.Length > 0)
                {
                    name = (apiSignAttribute[0] as APISignAttribute).Name;
                }
                else
                {
                    //否则尝试使用JsonProperty
                    var jsonPropertyAttribute = propertyInfo.GetCustomAttributes(typeof(JsonPropertyAttribute), true);
                    if (jsonPropertyAttribute.Length > 0)
                    {
                        name = (jsonPropertyAttribute[0] as JsonPropertyAttribute).PropertyName;
                    }
                }

                if (propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.Name.Equals(typeof(String).Name))
                {
                    string value = propertyInfo.GetMethod.Invoke(entity, null) + "";
                    paramList.Add(new KeyValuePair<string, string>(name, value));
                }
                else
                {
                    string data = JsonConvert.SerializeObject(propertyInfo.GetMethod.Invoke(entity, null));
                    paramList.Add(new KeyValuePair<string, string>(name, data));
                }
            }
        }

        public static bool ParamValid(object entity)
        {
            if (entity == null)
            {
                return false;
            }
            Type type = entity.GetType();
            var propertyInfos = type.GetProperties();
            foreach (var propertyInfo in propertyInfos)
            {
                var ignoreAttribute = propertyInfo.GetCustomAttributes(typeof(IgnoreDataMemberAttribute), true);
                if (ignoreAttribute.Length > 0)
                {
                    continue;
                }
                ignoreAttribute = propertyInfo.GetCustomAttributes(typeof(ParamAllowNullOrWhiteSpaceAttribute), true);
                if (ignoreAttribute.Length > 0)
                {
                    continue;
                }

                if (propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.Name.Equals(typeof(String).Name))
                {
                    string value = propertyInfo.GetMethod.Invoke(entity, null) + "";
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        return false;
                    }
                }
                else
                {
                    object data = propertyInfo.GetMethod.Invoke(entity, null);
                    if (data == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}