using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 活动用途
    /// </summary>
    public enum PromotionUsedForType
    {
        /// <summary>
        /// 活动|1
        /// </summary>
        [Description("活动")]
        Activity = 1,

        /// <summary>
        /// 优惠|2
        /// </summary>
        [Description("优惠")]
        Promotion = 2,
        /// <summary>
        /// 活动拷贝   作废了
        /// </summary>
        ActivityCopy=3,
    }
}
