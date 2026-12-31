using Mc.Gift.MP.ContractModel.Base;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateCategoryStatusRequest :BaseIDRequest
    {
        public Status Status { get; set; }
    }
}
