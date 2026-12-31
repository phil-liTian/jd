using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行退款返回参数
    /// </summary>
    public class JsbRefundResponse: JsbPayResponseBase
    {
        /// <summary>
        /// 状态,1-成功  2-失败3-退款处理中 4-交易关闭
        /// </summary>
        [HttpParam("orderStatus")]
        [JsonProperty("orderStatus")]
        public string orderStatus { get; set; }

        /// <summary>
        /// 商户退款单号
        /// </summary>
        [HttpParam("outRefundNo")]
        [JsonProperty("outRefundNo")]
        public string outRefundNo { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refundAmt")]
        [JsonProperty("refundAmt")]
        public string refundAmt { get; set; }
        /// <summary>
        ///退手续费金额
        /// </summary>
        [HttpParam("fee")]
        [JsonProperty("fee")]
        public string fee { get; set; }
        /// <summary>
        /// 平台退款订单号
        /// </summary>
        [HttpParam("refundNo")]
        [JsonProperty("refundNo")]
        public string refundNo { get; set; }




    }
}
