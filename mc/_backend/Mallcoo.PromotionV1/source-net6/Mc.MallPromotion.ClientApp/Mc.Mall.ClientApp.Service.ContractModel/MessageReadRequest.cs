using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 标记消息已读
    /// </summary>
    public class MessageReadRequest:MessageRequest
    {
        public string MessageId { get; set; }
    }
}
