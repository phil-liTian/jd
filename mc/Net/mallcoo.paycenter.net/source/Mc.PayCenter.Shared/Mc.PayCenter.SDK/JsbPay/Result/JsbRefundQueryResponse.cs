using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行退款查询返回参数
    /// </summary>
    public class JsbRefundQueryResponse: JsbPayResponseBase, IRefundNotify
    {
        /// <summary>
        /// 状态1-成功、2-待查询、3-失败
        /// </summary>
        [HttpParam("orderStatus")]
        [JsonProperty("orderStatus")]
        public string orderStatus { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string outTradeNo { get; set; }
        /// <summary>
        /// 平台订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        [HttpParam("totalFee")]
        [JsonProperty("totalFee")]
        public string totalFee { get; set; }
        /// <summary>
        ///终端编号
        /// </summary>
        [HttpParam("deviceNo")]
        [JsonProperty("deviceNo")]
        public string deviceNo { get; set; }
        /// <summary>
        /// 错误码
        /// </summary>
        [HttpParam("errCode")]
        [JsonProperty("errCode")]
        public string errCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        [HttpParam("errMsg")]
        [JsonProperty("errMsg")]
        public string errMsg { get; set; }


        public RefundNotify ToNotify()
        {
            var notify = new RefundNotify
            {
                AppId = partnerId,
                RefundAmount = Convert.ToDecimal(totalFee),
                RefundNo = outTradeNo,
                TransactionId =orderNo,
                TimeEnd = DateTime.Now,
                Buyer = ""
            };
            return notify;
        }
    }
}
