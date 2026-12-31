using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    public class AuditingOrderCountModel
    {
        public int AuditingOrderCount { get; set; }
        public string RefundOrderListUrl { get; set; }
    }

    public class AuditingOrderCountResponse : ResponseModel<AuditingOrderCountModel>
    {

    }
}
