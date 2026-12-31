using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Util
{
    public class ApolloConfigForPassportService
    {
        private static List<long> StrictMallIds = new List<long>();
        private static List<long> LimitMallIds = new List<long>();

        public ApolloConfigForPassportService(IOptionsMonitor<ApolloConfigForPassportVM> options)
        {
            var current = options.CurrentValue;
            StrictMallIds = LoadValue(current?.MallIdForStrict);
            LimitMallIds = LoadValue(current?.MallIdForLimit);
            
            options.OnChange(OnChanged);
        }

        /// <summary>
        /// 判断商场ID是否是严格限制旧版微信登录接口使用
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public bool IsStrictMall(long mallId)
        {
            return StrictMallIds?.Contains(mallId) ?? false;
        }

        /// <summary>
        /// 判断商场ID是否是仅限制旧版微信登录接口部分不安全参数请求使用
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public bool IsWeakLimitMall(long mallId)
        {
            return LimitMallIds?.Contains(mallId) ?? false;
        }

        private static List<long> LoadValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new List<long>();
            }
            try
            {
                return JsonConvert.DeserializeObject<List<long>>(value);
            }
            catch
            {
                return new List<long>();
            }
        }

        private static void OnChanged(ApolloConfigForPassportVM vm)
        {
            try
            {
                StrictMallIds = LoadValue(vm.MallIdForStrict);
                LimitMallIds = LoadValue(vm.MallIdForLimit);
            }
            catch
            {
            }
        }
    }
}