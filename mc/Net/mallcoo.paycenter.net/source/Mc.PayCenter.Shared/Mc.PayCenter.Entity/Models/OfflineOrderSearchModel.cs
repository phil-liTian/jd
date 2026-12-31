using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Models
{
    public class OfflineOrderSearchModel
    {
        public long MallId { get; set; }
        public string OrderNo { get; set; }
        public string TransactionId { get; set; }
        public int Status { get; set; }
        public int PayType { get; set; }
        public int PayMethod { get; set; }
        public string DevShopId { get; set; }
        public string PosId { get; set; }
        public string PosOrderId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
