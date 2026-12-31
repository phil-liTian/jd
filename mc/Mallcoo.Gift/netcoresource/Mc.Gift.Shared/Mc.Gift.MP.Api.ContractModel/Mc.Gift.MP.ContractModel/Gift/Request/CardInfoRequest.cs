using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class CardInfoRequest : BaseMallIDRequest
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
    }
}
