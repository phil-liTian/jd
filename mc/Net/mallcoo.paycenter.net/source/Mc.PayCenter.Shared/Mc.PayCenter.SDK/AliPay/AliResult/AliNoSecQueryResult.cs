using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    public class AliNoSecQueryResult:AliResponse,IPayNotify,IRefundNotify
    {
        public AliNoSecQueryResult()
        {
            ResponseName = "alipay_eco_mycar_trade_order_query_response";
        }
        [JsonProperty("buyer_id")]
        public string BuyerId { get; set; }
        [JsonProperty("buyer_logon_id")]
        public string BuyerLogonId { get; set; }
        [JsonProperty("biz_trade_no")]
        public string BizTradeNo { get; set; }
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }                                                      
        [JsonProperty("shop_id")]
        public string ShopId { get; set; }                                                        
        [JsonProperty("trade_type")]
        public string TradeType { get; set; }                                                   
        [JsonProperty("subject")]
        public string Subject { get; set; }                                                        
        [JsonProperty("summary")]
        public string Summary { get; set; }                                                     
        [JsonProperty("total_fee")]
        public decimal TotalFee { get; set; }                                                  
        [JsonProperty("trade_status")]
        public string TradeStatus { get; set; }                                                 
        //[JsonProperty("gmt_payment")]
        //public DateTime GmtPayment { get; set; }                                        
        [JsonProperty("gmt_payment_success")]
        public DateTime GmtPaymentSuccess { get; set; }                            
        [JsonProperty("gmt_refund")]
        public DateTime GmtRefund { get; set; }                                           
        [JsonProperty("gmt_refund_success")]
        public DateTime GmtRefundSuccess { get; set; }                              
        [JsonProperty("send_back_fee")]
        public decimal SendBackFee { get; set; }                                           
        [JsonProperty("gmt_closed")]
        public DateTime GmtClosed { get; set; }                                           
        [JsonProperty("gmt_created")]
        public DateTime GmtCreated { get; set; }                                          
        [JsonProperty("gmt_updated")]
        public DateTime GmtUpdated { get; set; }                                        
        [JsonProperty("out_biz_trade_no")]
        public string OutBizTradeNo { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                AccountVersion = 0,
                Buyer = BuyerId,
                Channel = channel,
                OutTradeNo = OutBizTradeNo,
                SellerId = "",
                TimeEnd = GmtPaymentSuccess,
                TradeState = TradeStatus,
                TransactionId = TradeNo,
            };
        }

        public int GetAccountVersion()
        {
            throw new NotImplementedException();
        }

        public string GetOutTradeNo()
        {
            throw new NotImplementedException();
        }

        public decimal GetAmount()
        {
            throw new NotImplementedException();
        }

        public RefundNotify ToNotify()
        {
            return new RefundNotify
            {
                Buyer = BuyerLogonId,
                RefundNo = TradeNo,
                TimeEnd = GmtRefundSuccess,
                TransactionId = BizTradeNo,
            };
        }
    }
}
