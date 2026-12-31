using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
   public class AllInPayNotify : IPayNotify
    {
        /// <summary>
        /// 平台分配的APPID
        /// </summary>
        [HttpParam("appid")]
        [JsonProperty("appid")]
        public string Appid { get; set; }

        /// <summary>
        /// 第三方交易号
        /// </summary>
        [HttpParam("outtrxid")]
        [JsonProperty("outtrxid")]
        public string Outtrxid { get; set; }

        /// <summary>
        ///交易类型
        /// </summary>
        [HttpParam("trxcode")]
        [JsonProperty("trxcode")]
        public string Trxcode { get; set; }
        /// <summary>
        ///收银宝交易单号
        /// </summary>
        [HttpParam("trxid")]
        [JsonProperty("trxid")]
        public string Trxid { get; set; }
        /// <summary>
        ///交易金额,单位：分
        /// </summary>
        [HttpParam("trxamt")]
        [JsonProperty("trxamt")]
        public long Trxamt { get; set; }
        /// <summary>
        ///交易请求日期,yyyymmdd
        /// </summary>
        [HttpParam("trxdate")]
        [JsonProperty("trxdate")]
        public string Trxdate { get; set; }
        /// <summary>
        ///交易完成时间,yyyymmddhhmmss
        /// </summary>
        [HttpParam("paytime")]
        [JsonProperty("paytime")]
        public string Paytime { get; set; }
        /// <summary>
        ///渠道流水号,如支付宝，微信平台订单号
        /// </summary>
        [HttpParam("chnltrxid")]
        [JsonProperty("chnltrxid")]
        public string Chnltrxid { get; set; }
        /// <summary>
        ///交易结果码
        /// </summary>
        [HttpParam("trxstatus")]
        [JsonProperty("trxstatus")]
        public string Trxstatus { get; set; }
        /// <summary>
        ///商户编号
        /// </summary>
        [HttpParam("cusid")]
        [JsonProperty("cusid")]
        public string Cusid { get; set; }
        /// <summary>
        ///终端编号
        /// </summary>
        [HttpParam("termno")]
        [JsonProperty("termno")]
        public string Termno { get; set; }
        /// <summary>
        ///终端批次号
        /// </summary>
        [HttpParam("termbatchid")]
        [JsonProperty("termbatchid")]
        public string Termbatchid { get; set; }
        /// <summary>
        ///终端流水号
        /// </summary>
        [HttpParam("termtraceno")]
        [JsonProperty("termtraceno")]
        public string Termtraceno { get; set; }
        /// <summary>
        ///	终端参考号
        /// </summary>
        [HttpParam("termrefnum")]
        [JsonProperty("termrefnum")]
        public string Termrefnum { get; set; }
        /// <summary>
        ///业务关联内容
        /// </summary>
        [HttpParam("trxreserved")]
        [JsonProperty("trxreserved")]
        public string Trxreserved { get; set; }
        /// <summary>
        ///原交易流水
        /// </summary>
        [HttpParam("srctrxid")]
        [JsonProperty("srctrxid")]
        public string Srctrxid { get; set; }
        /// <summary>
        ///业务流水,统一下单对应的reqsn订单号
        /// </summary>
        [HttpParam("cusorderid")]
        [JsonProperty("cusorderid")]
        public string Cusorderid { get; set; }
        /// <summary>
        ///交易账号
        /// </summary>
        [HttpParam("acct")]
        [JsonProperty("acct")]
        public string Acct { get; set; }
        /// <summary>
        ///	手续费,单位：分
        /// </summary>
        [HttpParam("fee")]
        [JsonProperty("fee")]
        public string Fee { get; set; }
        /// <summary>
        ///	签名类型,MD5或RSA。为空默认MD5
        /// </summary>
        [HttpParam("signtype")]
        [JsonProperty("signtype")]
        public string Signtype { get; set; }
        /// <summary>
        ///	渠道子商户号
        /// </summary>
        [HttpParam("cmid")]
        [JsonProperty("cmid")]
        public string Cmid { get; set; }
        /// <summary>
        ///渠道号,仅微信交易有效
        /// </summary>
        [HttpParam("chnlid")]
        [JsonProperty("chnlid")]
        public string Chnlid { get; set; }
        /// <summary>
        ///渠道信息，仅返回云闪付/微信/支付宝的渠道信息
        /// </summary>
        [HttpParam("chnldata")]
        [JsonProperty("chnldata")]
        public string Chnldata { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string Sign { get; set; }



        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                AccountVersion = GetAccountVersion(),
                Buyer = Acct,
                Channel = channel,
                OutTradeNo = GetOutTradeNo(),
                SellerId = "",
                TimeEnd = DateTime.ParseExact(Paytime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TransactionId = Trxid,
                TradeState = Trxstatus,
            };
        }


        public int GetAccountVersion()
        {
            var version = 0;
            if (int.TryParse(Trxreserved, out version))
                return version;
            return version;
        }
        /// <summary>
        /// 获取订单号
        /// </summary>
        /// <returns></returns>
        public string GetOutTradeNo()
        {
            return Cusorderid;
        }
        /// <summary>
        /// 获取交易金额
        /// </summary>
        /// <returns></returns>
        public decimal GetAmount()
        {
            return (decimal)(Trxamt / 100.00);
        }
    }
}
