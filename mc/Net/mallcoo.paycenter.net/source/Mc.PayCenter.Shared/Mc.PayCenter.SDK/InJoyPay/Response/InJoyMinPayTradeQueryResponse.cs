using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇微信小程序支付交易查询返回参数
    /// </summary>
    public class InJoyMinPayTradeQueryResponse : InJoyPayBaseResponse, IPayNotify
    {
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }
        /// <summary>
        /// 金额,分
        /// </summary>
        [HttpParam("orderAmount")]
        [JsonProperty("orderAmount")]
        public int orderAmount { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [HttpParam("orderStatus")]
        [JsonProperty("orderStatus")]
        public string orderStatus { get; set; }
        /// <summary>
        /// 订单状态说明
        /// </summary>
        [HttpParam("orderStatusMsg")]
        [JsonProperty("orderStatusMsg")]
        public string orderStatusMsg { get; set; }

        /// <summary>
        /// 交易时间,yyyyMMddHHmmss
        /// </summary>
        [HttpParam("tranTime")]
        [JsonProperty("tranTime")]
        public string tranTime { get; set; }
        /// <summary>
        /// 完成时间,yyyyMMddHHmmss
        /// </summary>
        [HttpParam("completeDate")]
        [JsonProperty("completeDate")]
        public string completeDate { get; set; }

        /// <summary>
        /// 平台流水号
        /// </summary>
        [HttpParam("trxNo")]
        [JsonProperty("trxNo")]
        public string trxNo { get; set; }

        /// <summary>
        /// 渠道流水号
        /// </summary>
        [HttpParam("channelSerNo")]
        [JsonProperty("channelSerNo")]
        public string channelSerNo { get; set; }

        public int GetAccountVersion()
        {
            var version = 0;
            //if (int.TryParse(AttachedData, out version))
            //    return version;
            return version;
        }

        public decimal GetAmount()
        {
            return orderAmount/100.00m;
        }

        public string GetOutTradeNo()
        {
            return  orderNo;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                Buyer = "",
                Channel = channel,
                AccountVersion = GetAccountVersion(),
                OutTradeNo = GetOutTradeNo(),
                SellerId = merchantNo,
                TimeEnd = DateTime.ParseExact(completeDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TradeState = orderStatus,
                TransactionId = trxNo,
            };
        }
    }
}
