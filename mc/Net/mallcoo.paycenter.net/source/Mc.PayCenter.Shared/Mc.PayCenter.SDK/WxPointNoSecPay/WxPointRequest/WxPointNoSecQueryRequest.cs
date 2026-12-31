using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 查询订单信息请求参数
    /// </summary>
    public class WxPointNoSecQueryRequest
    {
        /// <summary>
        /// 子商户号
        /// </summary>
        [HttpParam("sub_mchid")]
        public string sub_mchid { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string out_trade_no { get; set; }
    }
}
