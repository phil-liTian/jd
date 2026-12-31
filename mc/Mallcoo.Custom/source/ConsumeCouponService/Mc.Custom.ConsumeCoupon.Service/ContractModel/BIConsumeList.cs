using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ConsumeCoupon.Service.ContractModel
{
    public class BIConsumeList
    {
        public int code { get; set; }
        public string msg { get; set; }
        public List<BIConsumeListItem> result { get; set; }
    }
    public class BIConsumeListItem
    {
        public string Type { get; set; }
        public long PlanID { get; set; }
        public string PlanName { get; set; }
        public string TradeID { get; set; }
        public long CouponID { get; set; }
        public string BussinessID { get; set; }
        public DateTime SendTime { get; set; }
    }
}
