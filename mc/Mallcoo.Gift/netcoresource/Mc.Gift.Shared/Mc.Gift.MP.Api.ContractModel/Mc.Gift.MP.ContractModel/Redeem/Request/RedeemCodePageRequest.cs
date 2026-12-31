using Mc.Gift.MP.ContractModel.Base;
using Mc.Redeem.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Request
{
    public class RedeemCodePageRequest : BasePageRequest
    {
        public string Title { get; set; }
        public string Provider { get; set; }
        public ExportCodeStatus? ExportCodeStatus { get; set; }

    }
}
