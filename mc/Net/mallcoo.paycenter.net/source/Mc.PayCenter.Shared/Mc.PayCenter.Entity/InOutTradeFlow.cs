using System;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    public class InOutTradeFlow
    {
        public string TransactionId { get; set; }
        public string PayChannel { get; set; }
        public string OrderNo { get; set; }
        public int PayTarget { get; set; }
        public string SellerId { get; set; }
        public string Buyer { get; set; }
        public DateTime TradeTime { get; set; }
        public TradeType TradeType { get; set; }
        public decimal Amount { get; set; }
        public long MallId { get; set; }
    }
}
