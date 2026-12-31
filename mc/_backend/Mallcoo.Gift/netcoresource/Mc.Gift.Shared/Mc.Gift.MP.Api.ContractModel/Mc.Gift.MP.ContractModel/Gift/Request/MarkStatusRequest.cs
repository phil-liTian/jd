using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class MarkStatusRequest : BaseIDRequest
    {
        public string OperationDesc { get; set; }
        public DateTime RefundTime { get; set; }
    }
}
