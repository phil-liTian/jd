using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.Config
{
    /// <summary>
    /// 优惠 出参扩展对象
    /// </summary>
    public class ExtendOut
    {
        public List<ExtendOut_Coupons> ExtendOut_Coupons { get; set; }
    }

    /// <summary>
    /// 券信息集合
    /// </summary>
    public class ExtendOut_Coupons
    {
        public long CouponID { get; set; }
        public string RuleNo { get; set; }
        public string VCode { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 优惠折扣
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// 券核销类型
        /// </summary>
        public Enum.CouponVerificationType VerificationType { get; set; }

        /// <summary>
        /// 集团券编号
        /// </summary>
        public string GroupRuleNo { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public int CouponCategory { get; set; }
    }
}
