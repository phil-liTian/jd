using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 券基本信息entity
    /// </summary>
    public class GetInfoGroupCoupon
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidityPeriod { get; set; }

        /// <summary>
        /// 接近过期的描述
        /// </summary>
        public string ValidityPeriodNear { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }
    }
}
