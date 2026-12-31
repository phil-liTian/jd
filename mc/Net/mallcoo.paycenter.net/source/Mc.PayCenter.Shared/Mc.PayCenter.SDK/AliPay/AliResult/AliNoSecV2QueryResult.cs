using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝免密V2版本查询结果
    /// </summary>
    public class AliNoSecV2QueryResult : AliResponse, IPayNotify
    {
        public AliNoSecV2QueryResult()
        {
            ResponseName = "alipay_eco_mycar_parking_pay_query_response";
        }
        /// <summary>
        /// 外部订单号
        /// </summary>
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 支付宝停车平台订单号
        /// </summary>
        [JsonProperty("parking_order_no")]
        public string ParkingOrderNo { get; set; }

        /// <summary>
        /// 成功 失败 处理中 已退款 已撤销
        /// </summary>
        [JsonProperty("order_status")]
        public string OrderStatus { get; set; }
        /// <summary>
        /// 支付宝的唯一交易流水号
        /// </summary>
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        ///扣款时间
        /// </summary>
        [JsonProperty("gmt_pay")]
        public string GmtPay { get; set; }

        public int GetAccountVersion()
        {
            throw new NotImplementedException();
        }

        public decimal GetAmount()
        {
            throw new NotImplementedException();
        }

        public string GetOutTradeNo()
        {
            throw new NotImplementedException();
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                AccountVersion = 0,
                Buyer = "",
                Channel = channel,
                OutTradeNo = OutTradeNo,
                SellerId = "",
                TimeEnd = DateTime.Parse(GmtPay),
                TradeState = OrderStatus,
                TransactionId = TradeNo,
            };
        }
    }
}
