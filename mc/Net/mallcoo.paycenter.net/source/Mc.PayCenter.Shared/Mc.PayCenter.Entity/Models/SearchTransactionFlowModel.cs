using System;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity.Models
{
    public class SearchTransactionFlowModel
    {
        public long MallId { get; set; }
        public int PayTarget { get; set; }
        public string Channel { get; set; }
        public TradeType TradeType { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
