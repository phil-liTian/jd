using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ThirdService.Util
{
    /// <summary>
    /// 微云 http帮助类
    /// </summary>
    public class WecloudxHttpUtil
    {
        #region GetInstance
        private static Lazy<WecloudxHttpUtil> _lazy = new Lazy<WecloudxHttpUtil>(() => { return new WecloudxHttpUtil(); });
        public static WecloudxHttpUtil GetInstance => _lazy.Value;
        private WecloudxHttpUtil() { }
        #endregion

        private const string MEDIA_TYPE_JSON = "application/json";

        private HttpClient client = new HttpClient();

        internal HttpClient _client => client;

        internal HttpContent GetHttpContent<T>(string cert, T request)
        {
            string request_Str = Newtonsoft.Json.JsonConvert.SerializeObject(request); 
            return new StringContent(request_Str, Encoding.UTF8, MEDIA_TYPE_JSON);
        }

        internal async Task<T> ReadAsAsync<T>(HttpContent content)
        {
            string contentStr = await content.ReadAsStringAsync();
            T result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(contentStr);

            return result;
        }
    }
}
