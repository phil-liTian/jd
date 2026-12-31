using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 查询商户进件认证状态结果
    /// </summary>
    public class JdAQueryShopAuthStatusResult
    {
        /// <summary>
        /// 微信实名认证授权状态
        /// </summary>
        [JsonProperty("wxAuthStatus")]
        public List<JdAQueryShopAuthStatusModel> WxAuthStatus { get; set; }
    }

    public class JdAQueryShopAuthStatusModel
    {
        /// <summary>
        /// 商户号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 微信商户号
        /// </summary>
        [JsonProperty("subCustomerNum")]
        public string SubCustomerNum { get; set; }
        /// <summary>
        /// 微信实名认证授权状态
        /// </summary>
        [JsonProperty("authStatus")]
        public string AuthStatus { get; set; }
    }

    



}
