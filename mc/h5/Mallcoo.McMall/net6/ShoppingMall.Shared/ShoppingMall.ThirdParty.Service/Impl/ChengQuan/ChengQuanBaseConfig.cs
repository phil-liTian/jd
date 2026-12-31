using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using System.Configuration;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan
{
    public static class ChengQuanBaseConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string Base_Url = ConfigurationManager.AppSettings["ChengQuan_Service"];

   

        /// <summary>
        /// 橙券提供的key值
        /// </summary>
        public static string Key = ConfigurationManager.AppSettings["ChengQuan_Key"];

        /// <summary>
        /// 橙券appid
        /// </summary>
        public static string App_Id = ConfigurationManager.AppSettings["ChengQuan_AppId"];


        /// <summary>
        /// 橙券接口通知地址
        /// </summary>
        public static string Notify_Url = ConfigurationManager.AppSettings["ChengQuan_NotifyUrl"] + "chengQuan/notify";


        /// <summary>
        /// 直充订单状态码--成功
        /// </summary>
        public static string Statu_Code_Success = "SUCCESS";


        /// <summary>
        /// 直充订单状态码--失败
        /// </summary>
        public static string Statu_Code_Fail = "FAILURE";


        /// <summary>
        /// 直充订单状态码--充值中
        /// </summary>
        public static string Statu_Code_Recharge = "RECHARGE";


        /// <summary>
        /// 成功码
        /// </summary>
        public static int Success_Code = 7000;


        /// <summary>
        /// 订单不存在
        /// </summary>
        public static int OrderNotExist = 7016;

        /// <summary>
        /// 第三方接口code 转换
        /// </summary>
        public static IReadOnlyDictionary<int, int> CodeMap = new Dictionary<int, int>() {
            {7000,(int) DownstreamApiCode.Success },
            {7007,(int) DownstreamApiCode.MobileError },
            {7009,(int) DownstreamApiCode.ProductNotSale  },
            {7010,(int) DownstreamApiCode.ProductNotSale },
            {7011,(int) DownstreamApiCode.ProductNotSale },
            {7017,(int) DownstreamApiCode.FuelCardNoError },
            {7019,(int) DownstreamApiCode.ProductNotSale },
        };

        /// <summary>
        /// 对应code 描述
        /// </summary>
        public static IReadOnlyDictionary<int, string> CodeMessgaMap = new Dictionary<int, string>()
        {
            { (int) DownstreamApiCode.Success,"成功"},
            { (int) DownstreamApiCode.MobileError,"查询不到手机卡号归属地,请检查手机号是否填写正确"},
            { (int) DownstreamApiCode.ProductNotSale,"商品暂不可销售，详情请咨询客服"},
            { (int) DownstreamApiCode.FuelCardNoError,"加油卡卡号不正确，请使用真实的中石化/中石油加油卡号"},
        };


        /// <summary>
        /// 重试code集合
        /// </summary>
        public static List<int> ReTryCodeList = new List<int>()
        {
            7001,
            7002,
            7003,
            7004,
            7005,
            7006,
            7008,
            7013,
            7014,
            7015,
        };

        /// <summary>
        /// 查询订单
        /// </summary>
        public static List<int> QueryOrderCodeList = new List<int>()
        {
            7012,
            7777,
        };


        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetSign<T>(T request) where T : CQBaseRequest
        {
            string paramString = GetParamString(request);
            //加签
            return GenerateSign(paramString);
        }

        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="parameters">请求参数（包含键值对）</param>
        /// <param name="key">签名密钥</param>
        /// <returns>生成的签名（大写 MD5）</returns>
        public static string GenerateSign(string paramString)
        {
            //Dictionary<string, string> parameters = ToDictionary(req);
            //// 第一步：将请求参数中除 sign 外的键值对按字典序排序
            //var sortedParams = parameters
            //    .Where(p => p.Key != "sign") // 排除 sign
            //    .OrderBy(p => p.Key) // 按键排序
            //    .ToDictionary(p => p.Key, p => p.Value);

            //// 拼接成 "key1=value1&key2=value2..." 格式的字符串
            //var paramString = string.Join("&", sortedParams.Select(p => $"{p.Key}={p.Value}"));

            // 第二步：将 key 拼接到排序后的字符串后面
            var signString = paramString + "&key=" + ChengQuanBaseConfig.Key;

            // 第三步：使用 MD5 加密并转为大写
            using (var md5 = MD5.Create())
            {
                var signBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(signString));
                var sign = BitConverter.ToString(signBytes).Replace("-", "").ToUpper();
                return sign;
            }
        }

        public static string GetParamString<T>(T req) where T : CQBaseRequest
        {
            Dictionary<string, string> parameters = ToDictionary(req);
            // 第一步：将请求参数中除 sign 外的键值对按字典序排序
            var sortedParams = parameters
                .Where(p => p.Key != "sign") // 排除 sign
                .OrderBy(p => p.Key) // 按键排序
                .ToDictionary(p => p.Key, p => p.Value);

            // 拼接成 "key1=value1&key2=value2..." 格式的字符串
            return string.Join("&", sortedParams.Select(p => $"{p.Key}={p.Value.Trim()}"));

        }

        /// <summary>
        /// 将对象的属性转换为字典
        /// </summary>
        /// <param name="obj">要转换的对象</param>
        /// <returns>包含属性名和属性值的字典</returns>
        private static Dictionary<string, string> ToDictionary<T>(T obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), "对象不能为空");
            }

            // 使用反射获取对象的所有属性
            var properties = obj.GetType()
                                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                .Where(p => p.CanRead); // 只获取可读属性

            // 将属性名和属性值存入字典
            var dictionary = new Dictionary<string, string>();
            foreach (var property in properties)
            {
                var value = property.GetValue(obj)?.ToString(); // 获取属性值并转为字符串
                dictionary[property.Name] = value ?? string.Empty; // 如果值为 null，则存储空字符串
            }

            return dictionary;
        }

    }
}
