using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取当前用户的指定一张卡券详细信息 入参
    /// </summary>
    public class GetCVIDetailByIDAndUserParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券ID【必填】
        /// </summary>
        public long CouponID { get; set; }
    }
}
