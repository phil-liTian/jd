using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Models
{
    public class OfflineRefundSearchModel
    {
        public long MallId { get; set; }
        public string RefundId { get; set; }
        public string RefundTranId { get; set; }
        public string OrderId { get; set; }
        public string PosRefundId { get; set; }
        public int Status { get; set; }
        public int RefundType { get; set; }
        public string PosId { get; set; }
        public string ShopId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
