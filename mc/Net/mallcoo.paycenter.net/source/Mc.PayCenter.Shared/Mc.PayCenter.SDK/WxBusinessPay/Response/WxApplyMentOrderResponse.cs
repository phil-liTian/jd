using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay.Response
{
    public class WxApplyMentOrderResponse: WxBusinessResponseBase
    {
        /// <summary>
        /// 微信支付申请单号	
        /// </summary>
        [HttpParam("applyment_id")]
        public string applyment_id { get; set; }
        /// <summary>
        /// 业务申请编号
        /// </summary>
        [HttpParam("out_request_no")]
        public string out_request_no { get; set; }
    }
}
