using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class BatchMsgReadRequest: MessageRequest
    {
        public IEnumerable<string> MsgIds { get; set; }
    }
}
