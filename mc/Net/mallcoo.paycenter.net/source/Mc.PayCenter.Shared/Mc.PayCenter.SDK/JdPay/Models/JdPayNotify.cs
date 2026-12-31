using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    [XmlRootAttribute("jdpay", Namespace = "", IsNullable = false)]
    public class JdPayNotify: JdPayBaseResponse, IPayNotify
    {
        /**
     * 交易流水  数字或字母
     */
        public String tradeNum { set; get; }
        /**
         * 交易类型
         */
        public int tradeType { set; get; }
        /** 交易备注
        */
        public String note { set; get; }
        /**
         * 支付总金额
         */
        public long amount { set; get; }
        /**
         * 交易返回状态  成功：2，失败，3
         */
        public String status { set; get; }
        /**
         * 交易列表
         */
        [XmlArrayItem("pay")]
        public List<PayTradeVo> payList { set; get; }

        public int AccountVersion { get; set; }

        public int GetAccountVersion()
        {
            return AccountVersion;
        }

        public decimal GetAmount()
        {
            return (decimal)(amount / 100.00);
        }

        public string GetOutTradeNo()
        {
            return tradeNum;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                SellerId = merchant,
                Buyer = GetByer(),
                OutTradeNo = tradeNum,
                TimeEnd = (payList != null && payList.Count > 0) ? DateTime.ParseExact(payList[0].tradeTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture) : DateTime.Now,
                TransactionId = tradeNum,//待确认
                TradeState = result.desc,//比如"success"
                Channel = channel,
                AppId = "",
                AccountVersion = GetAccountVersion()
            };
        }

        private string GetByer()
        {
            if (payList == null || payList.Count <= 0) return string.Empty;
            var detail = payList[0].detail;
            if (detail == null) return string.Empty;
            return detail.cardHolderName;
        }
    }
}