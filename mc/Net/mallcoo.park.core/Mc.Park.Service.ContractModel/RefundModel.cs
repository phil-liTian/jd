using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 退款
    /// </summary>
    public class RefundModel
    {
    }

    public class RefundRequest : RequestModel
    {
        public long RefundID { get; set; }
    }
}
