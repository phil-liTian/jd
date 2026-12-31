using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon
{
    /// <summary>
    ///  券 冻结/解冻 V2 Entity
    /// </summary>
    public class FreezeAndThawV2_Out
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public CardVoucher.Enum.UseCouponState UseState { get; set; }

        /// <summary>
        /// 冻结/解冻 状态
        /// </summary>
        public CardVoucher.Enum.State State { get; set; }

        /// <summary>
        /// 当前券操作结果
        /// </summary>
        public ClientCode.APIClientCode Code { get; set; }

        /// <summary>
        /// 当前券操作结果描述
        /// </summary>
        public string Message { get; set; }
    }
}
