using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Coupon
{
    /// <summary>
    /// 批量核销卡券
    /// </summary>
    public class BatchUseByVCodes_Out
    {
        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销结果代码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 核销结果描述
        /// </summary>
        public string CodeMsg { get; set; }
    }
}
