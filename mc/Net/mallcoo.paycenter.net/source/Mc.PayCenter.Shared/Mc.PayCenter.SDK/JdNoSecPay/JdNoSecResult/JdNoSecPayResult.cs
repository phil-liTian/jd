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
    public class JdNoSecPayResult: JdNoSecResultBase
    {
       
        /// <summary>
        /// 二级商户号
        /// </summary>
        [HttpParam("inMerchantNo")]
        [JsonProperty("inMerchantNo")]
        public string InMerchantNo { get; set; }
        /// <summary>
        /// 商户会员号
        /// </summary>
        [HttpParam("inCustomerNo")]
        [JsonProperty("inCustomerNo")]
        public string InCustomerNo { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 交易号
        /// </summary>
        [HttpParam("tradeNo")]
        [JsonProperty("tradeNo")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        [HttpParam("tradeStatus")]
        [JsonProperty("tradeStatus")]
        public string TradeStatus { get; set; }
        /// <summary>
        /// 订单交易金额,单位：分，大于 0
        /// </summary>
        [HttpParam("tradeAmount")]
        [JsonProperty("tradeAmount")]
        public string TradeAmount { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [HttpParam("currency")]
        [JsonProperty("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 订单摘要
        /// </summary>
        [HttpParam("tradeSubject")]
        [JsonProperty("tradeSubject")]
        public string TradeSubject { get; set; }

        /// <summary>
        /// 交 易 完 成 时间
        /// </summary>
        [HttpParam("finishDate")]
        [JsonProperty("finishDate")]
        public string FinishDate { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        [HttpParam("discountAmount")]
        [JsonProperty("discountAmount")]
        public string DiscountAmount { get; set; }

        /// <summary>
        /// 支付工具
        /// </summary>
        [HttpParam("payTool")]
        [JsonProperty("payTool")]
        public string PayTool { get; set; }
        /// <summary>
        /// 业 务 订 单 流水号
        /// </summary>
        [HttpParam("bizTradeNo")]
        [JsonProperty("bizTradeNo")]
        public string BizTradeNo { get; set; }

        /// <summary>
        /// 掩码卡号
        /// </summary>
        [HttpParam("maskCardNo")]
        [JsonProperty("maskCardNo")]
        public string MaskCardNo { get; set; }
        /// <summary>
        /// 银行编码
        /// </summary>
        [HttpParam("bankCode")]
        [JsonProperty("bankCode")]
        public string BankCode { get; set; }
        /// <summary>
        /// 卡类型
        /// </summary>
        [HttpParam("cardType")]
        [JsonProperty("cardType")]
        public string CardType { get; set; }
        /// <summary>
        /// 回传参数
        /// </summary>
        [HttpParam("returnParams")]
        [JsonProperty("returnParams")]
        public string ReturnParams { get; set; }
        /// <summary>
        /// 扩展参数
        /// </summary>
        [HttpParam("extendParams")]
        [JsonProperty("extendParams")]
        public string ExtendParams { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(FinishDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Channel = channel,
                SellerId = InCustomerNo,
                Buyer = "",
                OutTradeNo = OutTradeNo,
                TransactionId =TradeNo,
                TradeState = "0",

            };
        }
    }
}
