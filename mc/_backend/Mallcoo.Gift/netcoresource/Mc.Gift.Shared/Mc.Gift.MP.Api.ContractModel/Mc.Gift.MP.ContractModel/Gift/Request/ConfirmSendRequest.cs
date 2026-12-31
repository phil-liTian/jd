using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class ConfirmSendRequest:BaseIDRequest
    {
        public string ExpressCode { get; set; }
        public string ExpressName { get; set; }

        public string TrackingNumber { get; set; }
    }
}
