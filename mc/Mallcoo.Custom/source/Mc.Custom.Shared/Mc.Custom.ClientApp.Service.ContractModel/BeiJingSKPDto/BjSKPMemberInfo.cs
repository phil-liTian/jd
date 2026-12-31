using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 会员信息
    /// </summary>
    [XmlRoot(ElementName = "vip_info_out")]
    [Serializable]
    public class BjSKPMemberInfo
    {
        public string billid;
        public int? change_cent;
        public int? CouponType;
        public string CouponDate;
        /// <summary>
        /// 金额
        /// </summary>
        [XmlElement(ElementName = "Coupon_money")]
        public double? Money;
    }
}
