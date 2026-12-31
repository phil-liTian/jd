using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BJSKP
{
    public class PrepareVipProcPointCouponResponse : ResponseModel<Vip_info_out>
    {

    }

    public class Vip_info_out
    {
        public string Billid { get; set; }
        public string Change_cent { get; set; }
        public string CouponType { get; set; }
        public string Coupon_money { get; set; }
        public string ProcType { get; set; }
        public CentToCouponlist CentToCouponlist { get; set; }
        public string Mobile { get; set; }
    }

    public class CentToCouponlist
    {
        [System.Xml.Serialization.XmlElement("CentToCoupon")]
        public List<CentToCoupon> CentToCoupon { get; set; }
    }

    public class CentToCoupon
    {
        public string CouponType { get; set; }
        public string CouponDate { get; set; }
        public string Couponbalance { get; set; }
        public string CouponName { get; set; }
    }
}
