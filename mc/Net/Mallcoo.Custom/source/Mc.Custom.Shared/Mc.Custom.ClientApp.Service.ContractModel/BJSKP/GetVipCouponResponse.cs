using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.BJSKP
{
    public class GetVipCouponResponse : ResponseModel<VipCouponModel>
    {
    }
    public class VipCouponModel
    {
        [XmlElement("CouponBalance")]
        public string CouponBalance { get; set; }
        [XmlElement("coupons")]
        public VipCoupons Coupons { get; set; }
    }
    public class VipCoupons
    {
        [XmlElement("Coupon")]
        public List<VipCoupon> Coupon { get; set; }
    }
    public class VipCoupon
    {
        public int CouponType { get; set; }
        public string CouponTypeName { get; set; }
        public double Balance { get; set; }
        public string ValidDate { get; set; }
    }
}
