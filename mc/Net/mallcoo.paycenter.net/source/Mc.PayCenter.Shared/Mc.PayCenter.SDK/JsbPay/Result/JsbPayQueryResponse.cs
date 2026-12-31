using Mc.PayCenter.Enum;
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
    /// 订单查询返回参数
    /// </summary>
    public class JsbPayQueryResponse : JsbPayResponseBase,IPayNotify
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

        /// <summary>
        /// 支付订单单号
        /// </summary>
        [HttpParam("orderPayNo")]
        [JsonProperty("orderPayNo")]
        public string OrderPayNo { get; set; }
        /// <summary>
        /// 用户OpenId
        /// </summary>
        [HttpParam("openId")]
        [JsonProperty("openId")]
        public string OpenId { get; set; }
        /// <summary>
        /// 渠道流水号
        /// </summary>
        [HttpParam("payId")]
        [JsonProperty("payId")]
        public string PayId { get; set; }

        public int GetAccountVersion()
        {
            var version = 0;
            return version;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(totalFee);
        }

        public string GetOutTradeNo()
        {
            return outTradeNo;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                Buyer ="",
                Channel = channel,
                AccountVersion = GetAccountVersion(),
                OutTradeNo = GetOutTradeNo(),
                SellerId = partnerId,
                TimeEnd = DateTime.ParseExact(this.field3, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TradeState = orderStatus,
                TransactionId = OrderPayNo,
            };
        }
    }
}
