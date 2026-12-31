using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 备用字段
    /// </summary>
    public class Remark_Node
    {
        /// <summary>
        /// 原始字段名
        /// </summary>
        public string OriginalName { get; set; }

        /// <summary>
        /// 原始字段值
        /// </summary>
        public string OriginalValue { get; set; }

        /// <summary>
        /// 描述字段名
        /// </summary>
        public string DescName { get; set; }

        /// <summary>
        /// 描述字段值
        /// </summary>
        public string DescValue { get; set; }
    }
}
