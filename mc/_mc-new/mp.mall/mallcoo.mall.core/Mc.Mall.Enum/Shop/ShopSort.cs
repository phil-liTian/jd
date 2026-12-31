using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 商户排序
    /// </summary>
    public enum ShopSort
    {
        /// <summary>
        /// 默认排序
        /// </summary>
        [Description("默认排序")]
        Default = 1,
        /// <summary>
        /// 点赞最多
        /// </summary>
        [Description("点赞最多")]
        LaudMost = 2,
        /// <summary>
        /// 优惠优先
        /// </summary>
        [Description("优惠优先")]
        DiscountFirst = 3,
        /// <summary>
        /// 团购优先
        /// </summary>
        [Description("团购优先")]
        GrouponFirst = 4,
        /// <summary>
        /// 活动优先
        /// </summary>
        [Description("活动优先")]
        ActivityFirst = 5,
        /// <summary>
        /// 名称A_Z
        /// </summary>
        [Description("名称A~Z")]
        PinYinAscending = 6,
        /// <summary>
        /// 名称Z_A
        /// </summary>
        [Description("名称Z~A")]
        PinYinDescending = 7,
    }
}
