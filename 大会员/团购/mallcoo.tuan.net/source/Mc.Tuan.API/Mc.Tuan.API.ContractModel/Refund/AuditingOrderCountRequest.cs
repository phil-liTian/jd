using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    public class AuditingOrderCountRequest : RequestModel
    {
        public long MallId { get; set; }
    }
}
