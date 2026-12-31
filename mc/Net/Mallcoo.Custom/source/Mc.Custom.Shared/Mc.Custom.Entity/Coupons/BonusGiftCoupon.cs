using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    public class BonusGiftCoupon
    {
        public long UID { get; set; }
        public string OrderNo { get; set; }
        public string GiftName { get; set; }
        public long GiftID { get; set; }
        public string CouponName { get; set; }
        public string GiftType { get; set; }
        public string Mobile { get; set; }
        public string CardID { get; set; }
        public string CardNo { get; set; }
        public string CardTitle { get; set; }
        public string UserName { get; set; }
        public int RealCount { get; set; }
        public string Time { get; set; }
        public string PayType { get; set; }
        public double Bonus { get; set; }
        public double Amount { get; set; }
        public string PayStatus { get; set; }
        public string ReduceFeeStatus { get; set; }
        public string SendCouponStatus { get; set; }
        public string OrderStatus { get; set; }
        public string CouponStatus { get; set; }
    }
}
