using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 第三方发券类型
    /// </summary>
    public enum MpPutInCouponType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// BI发券 | 1
        /// </summary>
        [Description("BI")]
        BI = 1,

        /// <summary>
        /// 后台发券 | 2
        /// </summary>
        [Description("后台")]
        MP = 2,

        /// <summary>
        /// 营销计划发券 | 3
        /// </summary>
        [Description("营销计划")]
        Marketing = 3,
    }
}
