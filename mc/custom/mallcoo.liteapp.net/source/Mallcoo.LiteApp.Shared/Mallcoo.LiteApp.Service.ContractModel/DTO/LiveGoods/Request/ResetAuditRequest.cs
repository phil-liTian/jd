using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class ResetAuditRequest : RequestBase
    {
        public long GoodsId { get; set; }
        public long AuditId { get; set; }
        public string Operator { get; set; }
    }
}
