using System.Collections.Generic;

namespace Mc.ClientUser.Entity.AliPay
{
    public class AliPayCardUpgradeStatistics
    {
        public string ID { get; set; }
        public long Sequence { get; set; }
        public long Generated { get; set; }
        public long Pushed { get; set; }
        public long Success { get; set; }
        public long Skipped { get; set; }
        public long Fail { get; set; }
        public long Retry { get; set; }
        public long FailureAttempt { get; set; }
    }

    public class AliPayCardUpgradeStatisticsBatch
    {
        public string ID { get; set; }
        public bool Applied { get; set; }
        public List<AliPayCardUpgradeStatistics> Receipts { get; set; } = new List<AliPayCardUpgradeStatistics>();
    }

    public class AliPayCardUpgradeBacklog
    {
        public int Unsent { get; set; }
        public int InFlight { get; set; }
    }
}
