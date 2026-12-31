using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.PayCenter.SDK.CcbPay
{
    [XmlRootAttribute("DOCUMENT", Namespace = "", IsNullable = false)]
    public class CCBMinQueryResponse : IPayNotify
    {
        /// <summary>
        /// 交易返回码， 成功时总为 000000
        /// </summary>
        [JsonProperty("RETURN_CODE")]
        public string RETURN_CODE { get; set; }
        /// <summary>
        /// 返回码说明
        /// </summary>
        [JsonProperty("RETURN_MSG")]
        public string RETURN_MSG { get; set; }
        /// <summary>
        /// 当前页
        /// </summary>
        [JsonProperty("CURPAGE")]
        public string CURPAGE { get; set; }
        /// <summary>
        /// 总页数
        /// </summary>
        [JsonProperty("PAGECOUNT")]
        public string PAGECOUNT { get; set; }
        /// <summary>
        /// 总笔数
        /// </summary>
        [JsonProperty("TOTAL")]
        public string TOTAL { get; set; }

        /// <summary>
        /// 支付总金额
        /// </summary>
        [JsonProperty("PAYAMOUNT")]
        public string PAYAMOUNT { get; set; }

        /// <summary>
        /// 退款总金额
        /// </summary>
        [JsonProperty("REFUNDAMOUNT")]
        public string REFUNDAMOUNT { get; set; }


        /// <summary>
        /// 订单信息
        /// </summary>
        public QUERYORDER QUERYORDER { get; set; }


        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(QUERYORDER.ORDERDATE, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Buyer = "",
                Channel = channel,
                OutTradeNo = GetOutTradeNo(),
                SellerId = QUERYORDER.MERCHANTID??"",
                TradeState = "Y",
                TransactionId = QUERYORDER.ORDERID,
            };
        }

        public int GetAccountVersion()
        {
            return 0;
        }

        public string GetOutTradeNo()
        {
            return this.QUERYORDER.ORDERID;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(QUERYORDER.AMOUNT);
        }
    }

    public class QUERYORDER
    {
        /// <summary>
        /// 商户代码
        /// </summary>
        [JsonProperty("MERCHANTID")]
        public string MERCHANTID { get; set; }
        /// <summary>
        /// 商户所在分行
        /// </summary>
        [JsonProperty("BRANCHID")]
        public string BRANCHID { get; set; }
        /// <summary>
        /// 商户的 POS 号
        /// </summary>
        [JsonProperty("POSID")]
        public string POSID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        [JsonProperty("ORDERID")]
        public string ORDERID { get; set; }
        /// <summary>
        /// 支付/退款交易时间
        /// </summary>
        [JsonProperty("ORDERDATE")]
        public string ORDERDATE { get; set; }
        /// <summary>
        /// 记账日期
        /// </summary>
        [JsonProperty("ACCDATE")]
        public string ACCDATE { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        [JsonProperty("AMOUNT")]
        public string AMOUNT { get; set; }
        /// <summary>
        /// 支付/退款状态码
        /// </summary>
        [JsonProperty("STATUSCODE")]
        public string STATUSCODE { get; set; }
        /// <summary>
        /// 支付/退款状态
        /// </summary>
        [JsonProperty("STATUS")]
        public string STATUS { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        [JsonProperty("REFUND")]
        public string REFUND { get; set; }

        /// <summary>
        /// 签名串
        /// </summary>
        [JsonProperty("SIGN")]
        public string SIGN { get; set; }

    }
}
