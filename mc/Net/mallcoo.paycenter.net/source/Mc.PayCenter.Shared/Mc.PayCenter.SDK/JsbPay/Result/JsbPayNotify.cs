using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行支付结果通知
    /// </summary>
    public class JsbPayNotify : IPayNotify, IRefundNotify
    {
        /// <summary>
        ///合作商户号
        /// </summary>
        [HttpParam("partnerId")]
        [JsonProperty("partnerId")]
        public string partnerId { get; set; }
        /// <summary>
        /// 状态1-成功、2-待查询、3-失败
        /// </summary>
        [HttpParam("orderStatus")]
        [JsonProperty("orderStatus")]
        public string orderStatus { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [HttpParam("totalFee")]
        [JsonProperty("totalFee")]
        public string totalFee { get; set; }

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
        /// 预留字段1
        /// </summary>
        [HttpParam("field1")]
        [JsonProperty("field1")]
        public string field1 { get; set; }

        /// <summary>
        /// 预留字段2
        /// </summary>
        [HttpParam("field2")]
        [JsonProperty("field2")]
        public string field2 { get; set; }
        /// <summary>
        /// 预留字段3
        /// </summary>
        [HttpParam("field3")]
        [JsonProperty("field3")]
        public string field3 { get; set; }


        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType",false)]
        [JsonProperty("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 签名串
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string sign { get; set; }
        /// <summary>
        /// 支付账号版本
        /// </summary>
        [HttpParam("AccountVersion", false)]
        [JsonIgnore]
        public int AccountVersion { get; set; }
        /// <summary>
        /// 返回支付账号版本
        /// </summary>
        /// <returns></returns>
        public int GetAccountVersion()
        {
            return AccountVersion;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(totalFee);
        }
        /// <summary>
        /// 获取商户订单号
        /// </summary>
        /// <returns></returns>
        public string GetOutTradeNo()
        {
            return outTradeNo;
        }

        public RefundNotify ToNotify()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 转换支付中心报文
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public PaymentNotify ToPaymentNotify(int channel)
        {
            var notify= new PaymentNotify
            {
                AccountVersion = GetAccountVersion(),
                Buyer = "",
                Channel = channel,
                OutTradeNo = GetOutTradeNo(),
                SellerId = partnerId,
                TradeState = orderStatus,
            };

            if (!string.IsNullOrEmpty(field3))
            {
                var data = field3.Split('|');
                var payTime = data[0];
                notify.TransactionId = data[1];

                notify.TimeEnd = DateTime.ParseExact(payTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
            }
            return notify;
        }
    }
}
