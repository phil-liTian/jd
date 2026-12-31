using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateGiftStockRequest : BaseIDRequest
    {
        public int Count { get; set; }
    }
}
