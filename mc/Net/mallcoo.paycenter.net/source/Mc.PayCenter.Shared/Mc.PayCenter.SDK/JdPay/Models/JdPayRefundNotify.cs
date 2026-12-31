using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    [XmlRootAttribute("jdpay", Namespace = "", IsNullable = false)]
    public class JdPayRefundNotify : JdPayBaseResponse, IRefundNotify
    {
        public String tradeNum { set; get; }
        public String tradeType { set; get; }
        public String oTradeNum { set; get; }
        // 金额，单位分
        public long amount { set; get; }
        public String currency { set; get; }
        public String tradeTime { set; get; }
        public String note { set; get; }
        public String status { set; get; }

        public RefundNotify ToNotify()
        {
            return new RefundNotify()
            {
                TimeEnd = DateTime.ParseExact(tradeTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                Buyer = "",
                RefundAmount = Convert.ToDecimal(amount),
                RefundNo = tradeNum,
                TransactionId = tradeNum,
            };
        }
    }
}
