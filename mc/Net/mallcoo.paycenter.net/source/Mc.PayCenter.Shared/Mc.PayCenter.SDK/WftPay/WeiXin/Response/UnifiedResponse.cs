using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Response
{
    /// <summary>
    /// 预下单响应参数
    /// </summary>
    public class UnifiedResponse : ResponseBase
    {
        /// <summary>
        /// 	服务商公众号APPID
        /// </summary>
        [HttpParam("appid")]
        public string AppId { get; set; }

        /// <summary>
        /// 授权口令
        /// </summary>
        [HttpParam("token_id")]
        public string TokenId { get; set; }

        /// <summary>
        /// 原生态js支付：is_raw为1时返回，json格式的字符串，作用于原生态js支付时的参数
        ///小程序支付：is_minipg为1时返回，json格式的字符串，作用于小程序支付时的参数
        /// </summary>
        [HttpParam("pay_info")]
        public string PayInfo { get; set; }
    }
}
