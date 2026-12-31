using Mc.Park.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class MallPayChannelOrderModel
    {
        public AuthChannel authChannel { get; set; }

        public long pos { get; set; }
    }
}
