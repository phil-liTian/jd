using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class PayResultRequest : UserRequestBase
    {
        public string OrderId { get; set; }
    }
}
