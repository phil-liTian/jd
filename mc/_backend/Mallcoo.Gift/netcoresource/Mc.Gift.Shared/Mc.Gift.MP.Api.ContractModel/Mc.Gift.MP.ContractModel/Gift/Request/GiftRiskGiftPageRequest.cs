using System;
using Mc.Gift.MP.ContractModel.Base;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class GiftRiskGiftPageRequest : BasePageRequest
    {
        public long? ID { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Keyword { get; set; }
    }
}
