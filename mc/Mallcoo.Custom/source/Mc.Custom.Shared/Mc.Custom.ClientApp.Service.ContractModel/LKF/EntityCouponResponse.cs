using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.LKF
{
    public class EntityCouponResponse : ResponseModel<List<EntityCouponModel>>
    {
    }
    //public class EntityCouponModel
    //{
    //    //public string VipId { get; set; }
    //    //public string VipCode { get; set; }
    //    public List<Coupon> Coupons { get; set; }

    //}

    public class EntityCouponModel
    {
        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }
        /// <summary>
        /// 券类型名称
        /// </summary>
        public string CouponTypeName { get; set; }
        /// <summary>
        /// 当前账户券余额
        /// </summary>
        public double Balance { get; set; }
        /// <summary>
        /// 券有效期(格式 YYYY-MM-DD)
        /// </summary>
        public string ValidDate { get; set; }
    }
}
