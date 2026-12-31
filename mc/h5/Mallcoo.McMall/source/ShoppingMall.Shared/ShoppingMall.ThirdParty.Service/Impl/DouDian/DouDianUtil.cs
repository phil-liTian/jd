using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖音帮助类
    /// </summary>
    public class DouDianUtil
    {
        #region 转换京东开普勒与抖店的物流公司对照
        /// <summary>
        /// 转换京东开普勒与抖店的物流公司对照
        /// </summary>
        /// <param name="jdcptCompanyID"></param>
        /// <returns></returns>
        public static string GetCompanyCode(string jdcptCompanyID)
        {
            switch (jdcptCompanyID)
            {
                case "jdcpt":
                    return "jd";
                case "1499":
                    return "zhongtong";
                case "1327":
                    return "yunda";
                case "470":
                    return "shentong";
                case "1747":
                    return "youshuwuliu";
                case "2016":
                    return "";
                case "2094":
                    return "";
                case "2465":
                    return "";
                case "2100":
                    return "";
                case "2105":
                    return "suer";
                case "3668":
                    return "yzdsbk";
                case "1409":
                    return "";
                case "2170":
                    return "";
                case "599866":
                    return "kuayue";
                case "467":
                    return "shunfeng";
                case "463":
                    return "yuantong";
                case "3046":
                    return "debangwuliu";
                case "4832":
                    return "annengwuliu";
                case "835370":
                    return "savor";
                case "1255654":
                    return "jtexpress";
                default:
                    return "jd";
            }
        }
        #endregion






        /// <summary>
        /// 获取接口调用入参中的时间戳
        /// </summary>
        /// <returns></returns>
        public static string GetTimestamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }


        #region 计算签名
        /// <summary>
        /// 计算接口调用签名
        /// </summary>
        /// <param name="method"></param>
        /// <param name="timestamp"></param>
        /// <param name="paramJson"></param>
        /// <returns></returns>
        public static string Sign(string method, string timestamp, string paramJson)
        {
            // 按给定规则拼接参数
            var paramPattern = "app_key" + DouDianConfig.AppKey + "method" + method + "param_json" + paramJson + "timestamp" +
                               timestamp + "v2";
            var signPattern = DouDianConfig.AppSecret + paramPattern + DouDianConfig.AppSecret;

            return Hmac(signPattern, DouDianConfig.AppSecret);
        }

        /// <summary>
        /// 计算消息通知签名
        /// </summary>
        /// <param name="dataJson"></param>
        /// <returns></returns>
        public static string SignMsg(string dataJson)
        {
            string signParam = DouDianConfig.AppKey + dataJson + DouDianConfig.AppSecret;
            return Hmac(signParam, DouDianConfig.AppSecret);
        }

        /// <summary>
        /// 计算hmac
        /// </summary>
        /// <param name="plainText"></param>
        /// <param name="appSecret"></param>
        /// <returns></returns>
        private static string Hmac(string plainText, string appSecret)
        {
            var h = new HMACSHA256(Encoding.UTF8.GetBytes(appSecret));
            var sum = h.ComputeHash(Encoding.UTF8.GetBytes(plainText));

            var sb = new StringBuilder();
            foreach (byte b in sum)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
        #endregion

        #region 入参Json序列化
        // 序列化参数
        // 这一步看上去冗余，实际很重要。如果要自己实现，则必须保证这三点：
        // 1、保证JSON所有层级上Key的有序性
        // 2、保证JSON的所有数值不带多余的小数点
        // 3、保证转义逻辑与这段代码一致
        public static string Marshal(object o)
        {
            var raw = JsonConvert.SerializeObject(o);

            // 反序列化为JObject
            var dict = JsonConvert.DeserializeObject(raw);

            // 重新序列化
            var settings = new JsonSerializerSettings();
            settings.Converters = new List<JsonConverter> { new JObjectConverter(), new JValueConverter() };
            return JsonConvert.SerializeObject(dict, Formatting.None, settings);
        }


        #endregion


        #region 获取支付渠道
        /// <summary>
        /// 获取支付渠道
        /// </summary>
        /// <param name="pay_type"></param>
        /// <returns></returns>
        public static int GetPayChannel(long pay_type)
        {
            switch (pay_type)
            {
                case 0:
                    return (int)Mallcoo.Lib.Enum.PayType.OfflineRemit;
                case 1:
                    return (int)Mallcoo.Lib.Enum.PayType.WeixinPay;
                case 2:
                    return (int)Mallcoo.Lib.Enum.PayType.AliPay;
                default:
                    return (int)Mallcoo.Lib.Enum.PayType.Mobile;
            }
        }
        #endregion

        #region long?值处理
        /// <summary>
        /// long?值处理
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static long GetLongNull(long? val)
        {
            return val.HasValue ? val.Value : 0;
        }
        #endregion
    }

    #region 自定义JObject的序列化方法，确保对象的Key按字典序输出
    /// <summary>
    /// 自定义JObject的序列化方法，确保对象的Key按字典序输出
    /// </summary>
    class JObjectConverter : JsonConverter
    {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var val = value as JObject;
            var props = val.Properties().OrderBy(i => i.Name).ToList();
            writer.WriteStartObject();
            foreach (var p in props)
            {
                writer.WritePropertyName(p.Name);
                serializer.Serialize(writer, p.Value);
            }

            writer.WriteEndObject();
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
            JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(JObject);
        }
    }

    // 自定义JValue的序列化方法，确保浮点数输出时移除小数点后多余的零
    class JValueConverter : JsonConverter
    {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var val = value as JValue;
            if (val.Type == JTokenType.Float)
            {
                var d = Convert.ToDouble(val.Value);
                var i = (long)d;
                if (Math.Abs(i - d) == 0) // 针对float，如果小数点后的零是多余的，那么按整数方式输出
                {
                    writer.WriteValue(i);
                    return;
                }
            }
            writer.WriteValue(value); // 否则按原逻辑
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(JValue);
        }
    }
    #endregion
}
