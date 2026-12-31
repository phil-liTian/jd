using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class NoSecPayQueryResult
    {
        /// <summary>
        /// 处理结果,SUC0000：请求处理成功  其他：请求处理失败(不能仅以该字段判断订单成功)
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }

        /// <summary>
        /// 处理结果返回码的描述信息
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 响应时间,银行返回该数据的时间 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }
        /// <summary>
        /// 客户签约的协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }
        /// <summary>
        /// 交易金额，以元为单位,格式：xxxx.xx
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }
        /// <summary>
        /// 实退金额（退款交易查询）,格式：xxxx.xx
        /// </summary>
        [HttpParam("settleAmount")]
        public string settleAmount { get; set; }
        /// <summary>
        /// 手续费金额，以元为单位,格式：xxxx.xx
        /// </summary>
        [HttpParam("fee_amt")]
        public string fee_amt { get; set; }

        /// <summary>
        /// 卡类型,02：本行借记卡；
        ///     03：本行贷记卡；
        ///     08：他行借记卡；
        ///     09：他行贷记卡
        /// </summary>
        [HttpParam("card_type")]
        public string card_type { get; set; }

        /// <summary>
        /// 优惠金额	
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }

        /// <summary>
        /// 优惠标识（收款交易查询）Y:有优惠；N：无优惠
        /// </summary>
        [HttpParam("discountFlag")]
        public string discountFlag { get; set; }
        /// <summary>
        /// 支付方式（收款交易查询）B：招行垫付C：扣客户卡成功
        /// </summary>
        [HttpParam("payer")]
        public string payer { get; set; }
        /// <summary>
        /// 银行账务日期，格式：yyyyMMdd,用于商户与银行对账
        /// </summary>
        [HttpParam("settleDate")]
        public string settleDate { get; set; }

        /// <summary>
        /// 银行处理原交易请求的流水号
        /// </summary>
        [HttpParam("origBankSerialNo")]
        public string origBankSerialNo { get; set; }

        /// <summary>
        /// 原交易结果，SUC0000为成功，其它为失败错误码
        /// </summary>
        [HttpParam("origRspCode")]
        public string origRspCode { get; set; }

        /// <summary>
        /// 原交易处理结果描述
        /// </summary>
        [HttpParam("origRspMsg")]
        public string origRspMsg { get; set; }


        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Channel = channel,
                SellerId = "",
                Buyer = "",
                OutTradeNo =origBankSerialNo,
                TransactionId = origBankSerialNo,
                TradeState = "0",

            };
        }
    }
}
