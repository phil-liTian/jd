using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Entity.MySQL
{
    public class IncentiveOrderDetail_Coupon
    {
        public string DetailID { get; set; }
        public long MallID { get; set; }
        public long IBRID { get; set; }
        public long IARID { get; set; }
        public string IARName { get; set; }
        public long ShopID { get; set; }
        public string ShopName { get; set; }
        public string Area { get; set; }
        public double Money { get; set; }
        public DateTime TradeTime { get; set; }
    }
}
