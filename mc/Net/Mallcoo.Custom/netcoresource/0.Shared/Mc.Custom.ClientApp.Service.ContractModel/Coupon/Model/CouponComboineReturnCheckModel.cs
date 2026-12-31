using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class CouponComboineReturnCheckModel
    {
        /// <summary>
        /// 是否已完成退券
        /// </summary>
        public bool IsReturn { get; set; }
        /// <summary>
        /// 券详情
        /// </summary>
        public List<CouponComboineReturnCheck_CouponInfo> CouponInfoList { get; set; }
        /// <summary>
        /// 总优惠金额
        /// </summary>
        public double ReduceMoney { get; set; }
    }
}
