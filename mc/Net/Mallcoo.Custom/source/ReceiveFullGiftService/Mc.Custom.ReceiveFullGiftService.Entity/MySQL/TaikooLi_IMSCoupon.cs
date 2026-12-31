using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Entity.MySQL
{
    public class TaikooLi_IMSCoupon
    {
        public string ID { get; set; }
        public long IMSID { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public long PlanID { get; set; }
        public long CouponID { get; set; }
        public string CouponName { get; set; } = "";
        public decimal Money { get; set; }
        public long ConsumeShopID { get; set; }
        public string ConsumeShopName { get; set; } = "";
        public string ConsumeShopArea { get; set; }
        public bool SendCoupon { get; set; }
        public long UseShopID { get; set; }
        public string UseShopName { get; set; } = "";
        public string UseShopArea { get; set; }
        public DateTime TradeTime { get; set; }
        public string TradeID { get; set; }
        public double Bonus { get; set; }
    }
}
