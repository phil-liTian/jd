using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbPayNotice : IPayNotify
    {
        /// <summary>
        /// 接口版本号,固定为”1.0”
        /// </summary>
        [HttpParam("version")]
        public string version { get; set; }

        /// <summary>
        /// 	参数编码,固定为UTF-8
        /// </summary>
        [HttpParam("charset")]
        public string charset { get; set; }

        /// <summary>
        /// 	报文签名,使用商户支付密钥对rspData内的数据进行验签
        /// </summary>
        [HttpParam("sign")]
        public string sign { get; set; }

        /// <summary>
        /// 签名算法,固定为”SHA-256”
        /// </summary>
        [HttpParam("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 应答数据
        /// </summary>
        [HttpParam("noticeData")]
        public CmbPayNoticeEntity noticeData { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(noticeData.dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Buyer = "",
                Channel = channel,
                OutTradeNo = noticeData.orderNo,
                SellerId = "",
                TradeState = "1",
                TransactionId = noticeData.bankSerialNo,
            };
        }

        public int GetAccountVersion()
        {
            if (string.IsNullOrEmpty(noticeData.merchantPara))
            {
                return 0;
            }
            return Convert.ToInt32(noticeData.merchantPara.Split('|')[1]);
        }

        public string GetOutTradeNo()
        {
            return this.noticeData.orderNo;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(noticeData.amount);
        }
    }

    public class CmbPayNoticeEntity
    {
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("httpMethod")]
        public string httpMethod { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("noticeType")]
        public string noticeType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("noticeSerialNo")]
        public string noticeSerialNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("date")]
        public string date { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("bankDate")]
        public string bankDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("discountFlag")]
        public string discountFlag { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("merchantPara")]
        public string merchantPara { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("cardType")]
        public string cardType { get; set; }
    }
}
