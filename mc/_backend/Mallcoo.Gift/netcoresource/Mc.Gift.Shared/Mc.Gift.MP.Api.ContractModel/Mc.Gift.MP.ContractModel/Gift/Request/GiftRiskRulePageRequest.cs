using System;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Risk;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class GiftRiskRulePageRequest : BasePageRequest
    {
        public bool? IsEnabled { get; set; }
    }
}
