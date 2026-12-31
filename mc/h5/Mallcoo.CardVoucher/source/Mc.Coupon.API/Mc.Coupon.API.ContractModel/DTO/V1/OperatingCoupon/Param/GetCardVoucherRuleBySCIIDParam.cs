using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 通过发券ID查询券模板信息 传入参数
    /// </summary>
    public class GetCardVoucherRuleBySCIIDParam : BaseParam
    {
        /// <summary>
        /// 发券ID
        /// </summary>
        public string SCIID { get; set; }

        /// <summary>
        /// 发券渠道 1：猫管家 2：小票二维码
        /// </summary>
        public int Type { get; set; }
    }
}
