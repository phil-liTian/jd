using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Utils
{
    public class JsonHelper
    {
        static JsonSerializerSettings JsonSerializerSettings = new JsonSerializerSettings
        {
            // NullValueHandling = NullValueHandling.Ignore,
            // ContractResolver = new LittleCamelCasePropertyNamesContractResolver()
        };

        static JsonHelper()
        {
            IsoDateTimeConverter timeConverter = new IsoDateTimeConverter();
            timeConverter.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            JsonSerializerSettings.Converters.Add(timeConverter);
        }

        /// <summary>
        ///  转换对象为json格式字符串
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ToJson(object obj)
        {
            // 设置参数为Formatting.Indented可输出格式化后的json
            return JsonConvert.SerializeObject(obj, Formatting.None, JsonSerializerSettings);
        }
    }
}
