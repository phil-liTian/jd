using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券合并返回Model
    /// </summary>
    public class MergeModel
    {
        /// <summary>
        /// 合并的券数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 新用户关联ID【微信OpenID、支付宝OpenID、……】
        /// </summary>
        public string NewUserRefID { get; set; }
    }
}
