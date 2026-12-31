using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDMiniPay.Request
{
    /// <summary>
    /// 京东融合收银台 预发数据
    /// </summary>
    public class JDMiniPayRequest
    {
        /// <summary>
        /// 应用ID-支付侧分配，同时分配秘钥，此ID不是微信开发者ID
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// 支付请求加密串- 支付请求reqInfo的json加密串,具体加密规则，看底部案例，一般后端加密，前端拿加密串请求
        /// </summary>
        public string payParam { get; set; }

        /// <summary>
        /// 设备ID(暂时用不到)
        /// </summary>
        public string eid { get; set; }

        /// <summary>
        /// 微信token
        /// </summary>
        public string token { get; set; }
    }
}
