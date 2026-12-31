using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.pay
{
    public class UnifiedOrderResponse
    {
        /// <summary>
        /// 参数使用类型
        /// </summary>
        public int ParamsUseType { get; set; }
        /// <summary>
        /// 需要提交的文本
        /// </summary>
        public string SubmitHtml { get; set; }
        /// <summary>
        /// 跳转地址
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// 支付宝Sdk支付参数
        /// </summary>
        public AliJsSDKResult AliJsSDKResult { get; set; }
        /// <summary>
        /// 微信Sdk支付参数
        /// </summary>
        public WxJsSDKResult WxJsSDKResult { get; set; }
    }



    /// <summary>
    /// 支付宝JDK
    /// </summary>
    public class AliJsSDKResult
    {
        /// <summary>
        /// app用签名请求字符串，手机网站支付时为html
        /// </summary>
        public string Sn { get; set; }
    }
    /// <summary>
    /// 微信JDK
    /// </summary>
    public class WxJsSDKResult
    {
        /// <summary>
        /// 
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string timeStamp { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string NonceStr { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PackageValue { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SignType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PaySign { get; set; }

        /// <summary>
        /// 预付单Id
        /// </summary>
        public string PrepayId { get; set; }
    }
}
