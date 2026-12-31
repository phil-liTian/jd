using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class BIGetBatchOrderSendResRequest
    {
        public long mallID { get; set; }
        /// <summary>
        /// 内部订单号
        /// </summary>
        public List<string> tradeIDs { get; set; }
    }
}
