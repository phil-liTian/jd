using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分下单返回参数
    /// </summary>
    public class WxPointUnifiedResponse
    {
        /// <summary>
        /// 下单结果
        /// </summary>
       public WxPointNoSecResult UnifiedResult { get; set; }
        /// <summary>
        /// 请求参数
        /// </summary>
        public string RequestInfo { get; set; }

        /// <summary>
        /// 请求结果
        /// </summary>
        public string ResponseInfo { get; set; }
    }
}
