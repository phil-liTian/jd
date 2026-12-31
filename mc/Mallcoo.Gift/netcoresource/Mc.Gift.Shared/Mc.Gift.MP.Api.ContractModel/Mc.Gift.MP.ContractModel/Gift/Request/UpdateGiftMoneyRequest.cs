using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateGiftMoneyRequest : BaseIDRequest
    {
        public double Money { get; set; }
    }
}
