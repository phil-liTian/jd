using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Donation
{
    /// <summary>
    /// 创建券转赠 接口入参
    /// </summary>
    public class CreateDonationParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券ID【与“VCode”二选一】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券码【与“CouponID”二选一】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }
    }
}
