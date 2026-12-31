using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    public class ReceiversAddRequest
    {
        public string type { get; set; }
        public string account { get; set; }
        public string name { get; set; }

        public string relation_type { get; set; }

    }
}
