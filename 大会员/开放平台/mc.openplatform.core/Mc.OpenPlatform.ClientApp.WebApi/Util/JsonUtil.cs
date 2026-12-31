using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebApi.Util
{
    /// <summary>
    /// 
    /// </summary>
    public class JsonUtil
    {
        /// <summary>
        /// Json字符串转换为Object
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static Object ParseToObj(string obj)
        {
            Object jObj = JsonConvert.DeserializeObject(obj);

            return jObj;
        }

        /// <summary>
        /// Json字符串转换为Object
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static JObject ParseToJObj(string obj)
        {
            JObject jObj = JObject.Parse(obj);

            return jObj;
        }

        /// <summary>
        /// Json字符串转换为Object
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ParseToStr(Object obj)
        {
            string json = JsonConvert.SerializeObject(obj);

            return json;
        }

        /// <summary>
        /// 添加一个属性
        /// </summary>
        /// <param name="obj">待添加属性的对象</param>
        /// <param name="key">键名</param>
        /// <param name="value">值</param>
        /// <returns>添加属性后的对象</returns>
        public static string Add(string obj, string key, object value)
        {
            JObject jObj = JObject.Parse(obj);
            jObj.Add(new JProperty(key, value));

            return JsonConvert.SerializeObject(jObj);
        }

        /// <summary>
        /// 添加一个属性
        /// </summary>
        /// <param name="obj">待添加属性的对象</param>
        /// <param name="key">键名</param>
        /// <param name="value">值</param>
        /// <returns>添加属性后的对象</returns>
        public static object Add(object obj, string key, object value)
        {
            JObject jObj = JObject.Parse(JsonConvert.SerializeObject(obj));
            jObj.Add(new JProperty(key, value));

            return JsonConvert.DeserializeObject(jObj.ToString());
        }

        /// <summary>
        /// 获取一个属性
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Get(string obj, string key)
        {
            JObject jObj = JObject.Parse(obj);
            foreach (var x in jObj)
            {
                if (x.Key.Equals(key))
                {
                    return x.Value.ToString();
                }
            }
            return "";
        }

        /// <summary>
        /// 获取一个属性
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Get(object obj, string key)
        {
            JObject jObj = JObject.Parse(JsonConvert.SerializeObject(obj));
            foreach (var x in jObj)
            {
                if (x.Key.Equals(key))
                {
                    return x.Value.ToString();
                }
            }
            return "";
        }

        /// <summary>
        /// 删除一个属性
        /// </summary>
        /// <param name="obj">待添加属性的对象</param>
        /// <param name="key">键名</param>
        /// <param name="value">值</param>
        /// <returns>添加属性后的对象</returns>
        public static string Remove(string obj, string key)
        {
            JObject jObj = JObject.Parse(obj);
            jObj.Remove(key);

            return JsonConvert.SerializeObject(jObj);
        }

        /// <summary>
        /// 删除一个属性
        /// </summary>
        /// <param name="obj">待添加属性的对象</param>
        /// <param name="key">键名</param>
        /// <param name="value">值</param>
        /// <returns>添加属性后的对象</returns>
        public static object Remove(object obj, string key)
        {
            JObject jObj = JObject.Parse(JsonConvert.SerializeObject(obj));
            jObj.Remove(key);

            return JsonConvert.DeserializeObject(jObj.ToString());
        }


    }

}