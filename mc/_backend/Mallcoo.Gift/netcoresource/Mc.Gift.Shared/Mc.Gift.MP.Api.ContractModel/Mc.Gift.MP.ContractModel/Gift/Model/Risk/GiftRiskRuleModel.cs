using System;
using System.Collections.Generic;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Risk
{
    public class GiftRiskRuleModel
    {
        public long? ID { get; set; }
        public long MallID { get; set; }
        public DateTime CreateTime { get; set; }
        public long CreatorID { get; set; }
        public string Creator { get; set; }
        public DateTime UpdateTime { get; set; }
        public long UpdatorID { get; set; }
        public string Updator { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<GiftRiskGiftModel> Gifts { get; set; } = new List<GiftRiskGiftModel>();
        public List<GiftRiskLevelModel> Levels { get; set; } = new List<GiftRiskLevelModel>();
    }

    public class GiftRiskLevelModel
    {
        public int RiskLevel { get; set; }
        public string DisposalType { get; set; }
        public string BlockMessage { get; set; }
    }
}
