using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 券规则有效期类别
    /// </summary>
    [Description("券规则有效期类别")]
    public enum IndateType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 有效期为空 | 1
        /// </summary>
        [Description("无")]
        Empty = 1,

        /// <summary>
        /// 固定有效期 | 2
        /// </summary>
        [Description("固定有效期")]
        Fixed = 2,

        /// <summary>
        /// 相对有效期【多少天】 | 3
        /// </summary>
        [Description("相对有效期【天数】")]
        RelativeDays = 3,

        /// <summary>
        /// 相对有效期【当年、当月、当周】 | 4
        /// </summary>
        [Description("相对有效期【周期】")]
        RelativeCycle = 4,
    }
}
