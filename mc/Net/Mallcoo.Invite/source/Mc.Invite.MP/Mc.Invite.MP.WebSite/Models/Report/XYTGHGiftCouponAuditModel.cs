using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Models.Report
{
    public class XYTGHGiftCouponAuditModel
    {
        public long ShopID { get; set; }
        public string ShopName { get; set; }
        public long CardVoucherRuleID { get; set; }
        public string CouponName { get; set; }
        public double Cost { get; set; }
        public double Discount { get; set; }
        public double DiscountedPrice { get; set; }
        public int Count { get; set; }
    }
}