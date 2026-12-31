using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbNoSecPayResult
    {
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }
        /// <summary>
        /// 处理结果返回码(CMBRECV请求处理成功其他：请求处理失败)
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }

        /// <summary>
        /// 处理结果返回码的描述信息
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 商户交易请求流水号，全局唯一
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }

        /// <summary>
        /// 银行处理该请求的流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        /// 客户签约的协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }

        /// <summary>
        /// 交易金额，以元为单位
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }
        /// <summary>
        /// 交易卡类型,02 本行借记卡,03 本行信用卡,08 他行借记卡09他行信用卡
        /// </summary>
        [HttpParam("card_type")]
        public string card_type { get; set; }

        /// <summary>
        /// 银行账务日期(YYYYMMDD），用于商户与银行对账
        /// </summary>
        [HttpParam("settleDate")]
        public string settleDate { get; set; }

        /// <summary>
        /// 证件类型 1:身份证
        /// </summary>
        [HttpParam("userPidType")]
        public string userPidType { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Buyer = "",
                Channel = channel,
                OutTradeNo = "",
                SellerId = "",
                TradeState = "0",
                TransactionId = bankSerialNo
            };
        }
    }
}
