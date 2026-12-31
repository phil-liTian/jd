using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 撤销核销 Check 实体
    /// </summary>
    public class CouponInfo_CancelVerifiCheck : CouponInfo_CancelVerifi
    {
        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡券副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 核销时间（如果已核销的话，则有核销时间）
        /// </summary>
        public DateTime OperatorTime { get; set; }
    }
}
