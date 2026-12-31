using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class MutiVoucherCouponModel: VoucherCouponModel
    {
        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }

        /// <summary>
        /// 锁定库存
        /// </summary>
        public int LockCount { get; set; }


        /// <summary>
        /// 卡券类型
        /// </summary>
        public CouponPlatformType PlatformType { get; set; } = CouponPlatformType.MallcooCoupon;
    }
}
