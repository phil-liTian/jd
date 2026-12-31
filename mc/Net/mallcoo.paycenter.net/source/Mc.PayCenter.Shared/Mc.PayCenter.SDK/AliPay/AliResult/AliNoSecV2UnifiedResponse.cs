using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝免密支付统一下单返回请求参数(V2版本)
    /// </summary>
    public class AliNoSecV2UnifiedResponse
    {
        /// <summary>
        /// 下单结果
        /// </summary>
        public AliNoSecResult UnifiedResult { get; set; }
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
