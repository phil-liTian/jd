using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class GetUseCouponsByConsumeModel
    {
        /// <summary>
        /// 是否使用券
        /// </summary>
        public bool IsUseCoupon { get; set; }
        /// <summary>
        /// 总优惠金额【元】
        /// </summary>
        public double ReduceMoney { get; set; }
        /// <summary>
        /// 使用的券信息
        /// </summary>
        public List<GetUseCouponsByConsume_CouponInfo> CouponInfoList { get; set; }
    }
}
