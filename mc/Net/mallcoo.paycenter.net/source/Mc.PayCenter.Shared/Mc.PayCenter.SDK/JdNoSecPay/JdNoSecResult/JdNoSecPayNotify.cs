using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecPayNotify
    {
        /// <summary>
        /// 商户会员号
        /// </summary>
        [HttpParam("merId")]
        [JsonProperty("merId")]
        public string MerId { get; set; }

        /// <summary>
        /// 会员类型
        /// </summary>
        [HttpParam("merType")]
        [JsonProperty("merType")]
        public string MerType { get; set; }
        /// <summary>
        /// 字符集，固定值UTF-8
        /// </summary>
        [HttpParam("charset")]
        [JsonProperty("charset")]
        public string Charset { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        [HttpParam("formatType")]
        [JsonProperty("formatType")]
        public string FormatType { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string SignType { get; set; }

        /// <summary>
        /// 签名数据
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }

        /// <summary>
        /// 加密类型
        /// </summary>
        [HttpParam("encType")]
        [JsonProperty("encType")]
        public string EncType { get; set; }
        /// <summary>
        /// 加密数据
        /// </summary>
        [HttpParam("data")]
        [JsonProperty("data")]
        public string Data { get; set; }

    }

    public class JdNoSecPayNotifyEntity : IPayNotify
    {
        /// <summary>
        /// 响应码
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>
        /// 响应描述
        /// </summary>
        [JsonProperty("desc")]
        public string Desc { get; set; }
        /// <summary>
        /// 二级商户号
        /// </summary>
        [JsonProperty("merchantNo")]
        public string MerchantNo { get; set; }
        /// <summary>
        /// 商户会员号
        /// </summary>
        [JsonProperty("customerNo")]
        public string CustomerNo { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 交易号
        /// </summary>
        [JsonProperty("tradeNo")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        [JsonProperty("tradeStatus")]
        public string TradeStatus { get; set; }
        /// <summary>
        /// 订单交易金额,单位：分，大于 0
        /// </summary>
        [JsonProperty("tradeAmount")]
        public string TradeAmount { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [JsonProperty("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 订单摘要
        /// </summary>
        [JsonProperty("tradeSubject")]
        public string TradeSubject { get; set; }

        /// <summary>
        /// 交 易 完 成 时间
        /// </summary>
        [JsonProperty("finishDate")]
        public string FinishDate { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        [JsonProperty("discountAmount")]
        public string DiscountAmount { get; set; }

        /// <summary>
        /// 支付工具
        /// </summary>
        [JsonProperty("payTool")]
        public string PayTool { get; set; }
        /// <summary>
        /// 业 务 订 单 流水号
        /// </summary>
        [JsonProperty("bizTradeNo")]
        public string BizTradeNo { get; set; }

        /// <summary>
        /// 掩码卡号
        /// </summary>
        [JsonProperty("maskCardNo")]
        public string MaskCardNo { get; set; }
        /// <summary>
        /// 银行编码
        /// </summary>
        [JsonProperty("bankCode")]
        public string BankCode { get; set; }
        /// <summary>
        /// 卡类型
        /// </summary>
        [JsonProperty("cardType")]
        public string CardType { get; set; }
        /// <summary>
        /// 回传参数
        /// </summary>
        [JsonProperty("returnParams")]
        public string ReturnParams { get; set; }
        /// <summary>
        /// 扩展参数
        /// </summary>
        [JsonProperty("extendParams")]
        public string ExtendParams { get; set; }




        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(this.FinishDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Buyer = "",
                Channel = channel,
                OutTradeNo = this.OutTradeNo,
                SellerId = "",
                TradeState = "1",
                TransactionId = this.TradeNo,
            };
        }


        public int GetAccountVersion()
        {
            return 0;
        }

        public string GetOutTradeNo()
        {
            return this.OutTradeNo;
        }

        public decimal GetAmount()
        {
            return Convert.ToInt32(this.TradeAmount) / 100.00m;
        }
    }
}
