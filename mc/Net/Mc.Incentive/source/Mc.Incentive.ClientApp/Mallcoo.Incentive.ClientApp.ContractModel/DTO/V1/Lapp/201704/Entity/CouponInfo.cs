using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp._201704
{
    /// <summary>
    /// 券详情
    /// </summary>
    public class CouponInfo
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效时间
        /// </summary>
        public string ValidTime { get; set; }

        /// <summary>
        /// 券类型ID
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券领取状态描述
        /// </summary>
        public string StateMsg { get; set; }
    }
}
